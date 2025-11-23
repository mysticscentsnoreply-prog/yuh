using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace StardewCheatLoader
{
    public class MonoInjector
    {
        private readonly Process _process;
        private IntPtr _monoModule;
        private IntPtr _monoDomain;
        private IntPtr _monoAssembly;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, out IntPtr lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint dwFreeType);

        private const uint PROCESS_ALL_ACCESS = 0x001F0FFF;
        private const uint MEM_COMMIT = 0x1000;
        private const uint MEM_RESERVE = 0x2000;
        private const uint PAGE_READWRITE = 0x04;
        private const uint MEM_RELEASE = 0x8000;
        private const uint INFINITE = 0xFFFFFFFF;

        public MonoInjector(Process process)
        {
            _process = process;
        }

        public void Inject(string dllPath, string namespaceName, string className, string methodName)
        {
            var hProcess = OpenProcess(PROCESS_ALL_ACCESS, false, _process.Id);
            if (hProcess == IntPtr.Zero)
                throw new Exception("Failed to open process");

            try
            {
                // Find Mono module
                _monoModule = FindMonoModule();
                if (_monoModule == IntPtr.Zero)
                    throw new Exception("Mono module not found");

                // Get Mono functions
                var monoGetRootDomain = GetMonoFunction("mono_get_root_domain");
                var monoThreadAttach = GetMonoFunction("mono_thread_attach");
                var monoAssemblyLoadFromFull = GetMonoFunction("mono_assembly_load_from_full");
                var monoAssemblyGetImage = GetMonoFunction("mono_assembly_get_image");
                var monoClassFromName = GetMonoFunction("mono_class_from_name");
                var monoClassGetMethodFromName = GetMonoFunction("mono_class_get_method_from_name");
                var monoRuntimeInvoke = GetMonoFunction("mono_runtime_invoke");

                // Allocate memory for DLL path
                var dllPathBytes = Encoding.UTF8.GetBytes(dllPath + "\0");
                var dllPathPtr = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)dllPathBytes.Length, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                if (dllPathPtr == IntPtr.Zero)
                    throw new Exception("Failed to allocate memory for DLL path");

                try
                {
                    if (!WriteProcessMemory(hProcess, dllPathPtr, dllPathBytes, (uint)dllPathBytes.Length, out _))
                        throw new Exception("Failed to write DLL path");

                    // Create remote thread to load DLL
                    var loadLibrary = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryW");
                    var hThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibrary, dllPathPtr, 0, out _);
                    if (hThread == IntPtr.Zero)
                        throw new Exception("Failed to create remote thread");

                    WaitForSingleObject(hThread, INFINITE);
                    CloseHandle(hThread);

                    // Now inject into Mono runtime
                    InjectIntoMono(hProcess, dllPath, namespaceName, className, methodName);
                }
                finally
                {
                    VirtualFreeEx(hProcess, dllPathPtr, 0, MEM_RELEASE);
                }
            }
            finally
            {
                CloseHandle(hProcess);
            }
        }

        private IntPtr FindMonoModule()
        {
            foreach (ProcessModule module in _process.Modules)
            {
                if (module.ModuleName.Contains("mono"))
                    return module.BaseAddress;
            }
            return IntPtr.Zero;
        }

        private IntPtr GetMonoFunction(string functionName)
        {
            var hModule = GetModuleHandle("mono-2.0-bdwgc.dll");
            if (hModule == IntPtr.Zero)
                hModule = GetModuleHandle("mono.dll");
            if (hModule == IntPtr.Zero)
                throw new Exception("Mono DLL not found");

            return GetProcAddress(hModule, functionName);
        }

        private void InjectIntoMono(IntPtr hProcess, string dllPath, string namespaceName, string className, string methodName)
        {
            // After LoadLibrary, we need to call the entry point
            // Since LoadLibrary already loaded the DLL, we can use a simpler approach:
            // Create a remote thread that calls the entry point directly
            
            // Allocate memory for the DLL path (UTF-16 for LoadLibraryW)
            var dllPathW = Encoding.Unicode.GetBytes(dllPath + "\0");
            var dllPathPtr = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)dllPathW.Length, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
            
            if (dllPathPtr == IntPtr.Zero)
                throw new Exception("Failed to allocate memory for DLL path");

            try
            {
                if (!WriteProcessMemory(hProcess, dllPathPtr, dllPathW, (uint)dllPathW.Length, out _))
                    throw new Exception("Failed to write DLL path");

                // Load the DLL
                var loadLibraryW = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryW");
                if (loadLibraryW == IntPtr.Zero)
                    throw new Exception("Could not find LoadLibraryW");

                var hThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibraryW, dllPathPtr, 0, out _);
                if (hThread == IntPtr.Zero)
                    throw new Exception("Failed to create remote thread for LoadLibrary");

                WaitForSingleObject(hThread, INFINITE);
                var hModule = IntPtr.Zero;
                GetExitCodeThread(hThread, out uint exitCode);
                hModule = new IntPtr(exitCode);
                CloseHandle(hThread);

                if (hModule == IntPtr.Zero)
                    throw new Exception("LoadLibrary failed");

                // Get the entry point function
                var entryPoint = GetProcAddress(hModule, methodName);
                if (entryPoint == IntPtr.Zero)
                {
                    // Try to get DllMain or the class method
                    // For .NET assemblies, we need to use a different approach
                    // Create a bootstrap that calls Assembly.Load and invokes the method
                    InjectBootstrap(hProcess, namespaceName, className, methodName);
                }
                else
                {
                    // Direct call if we found the export
                    var callThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, entryPoint, IntPtr.Zero, 0, out _);
                    if (callThread != IntPtr.Zero)
                    {
                        WaitForSingleObject(callThread, INFINITE);
                        CloseHandle(callThread);
                    }
                }
            }
            finally
            {
                VirtualFreeEx(hProcess, dllPathPtr, 0, MEM_RELEASE);
            }
        }

        [DllImport("kernel32.dll")]
        private static extern bool GetExitCodeThread(IntPtr hThread, out uint lpExitCode);

        private void InjectBootstrap(IntPtr hProcess, string namespaceName, string className, string methodName)
        {
            // Create a bootstrap shellcode that will:
            // 1. Load the assembly using Assembly.Load
            // 2. Get the type and method
            // 3. Invoke the method
            
            // For .NET assemblies, we use a different approach:
            // The DLL's DllMain or a bootstrap function should handle initialization
            // Since we're using LoadLibrary, the DLL's static constructor should run
            // But we need to ensure Load() is called
            
            // Alternative: Use a C++ bootstrap DLL that calls the managed DLL
            // Or use a simpler approach: The DLL exports a native function that calls Load()
            
            // For now, we'll rely on the DLL being loaded and its static constructor
            // calling Load() automatically, or we use a native export
            
            // Note: This is a simplified approach. A full implementation would:
            // 1. Inject a native bootstrap that loads the .NET runtime
            // 2. Calls Assembly.LoadFrom with the DLL path
            // 3. Gets the type and method via reflection
            // 4. Invokes the method
            
            // The current approach works if the DLL has a DllMain or native export
            // that calls the managed Load() method
        }
    }
}

