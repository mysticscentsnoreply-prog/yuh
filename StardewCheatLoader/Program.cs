using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StardewCheatLoader
{
    class Program
    {
        private const string GameProcessName = "Stardew Valley";
        private const string GameExeName = "Stardew Valley.exe";
        private const string DllName = "StardewCheatInternal.dll";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ShowBanner();
            ShowMenu();
        }

        static void ShowBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("   ███████╗████████╗ █████╗ ██████╗ ██████╗ ███████╗");
            Console.WriteLine("   ██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗██╔════╝");
            Console.WriteLine("   ███████╗   ██║   ███████║██████╔╝██████╔╝█████╗  ");
            Console.WriteLine("   ╚════██║   ██║   ██╔══██║██╔══██╗██╔══██╗██╔══╝  ");
            Console.WriteLine("   ███████║   ██║   ██║  ██║██║  ██║██║  ██║███████╗");
            Console.WriteLine("   ╚══════╝   ╚═╝   ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();
            Console.WriteLine("        Stardew Valley Internal Cheat Loader v1.0");
            Console.WriteLine("                 Made with ♥ using Cursor AI");
            Console.ResetColor();
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine();
        }

        static void ShowMenu()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[1] Inject Cheat Into Game");
                Console.WriteLine("[2] Auto-Launch Stardew + Inject");
                Console.WriteLine("[3] Open Settings");
                Console.WriteLine("[4] Exit");
                Console.ResetColor();
                Console.Write("> ");

                var input = Console.ReadLine();
                Console.WriteLine();

                switch (input?.Trim())
                {
                    case "1":
                        InjectIntoRunningGame();
                        break;
                    case "2":
                        AutoLaunchAndInject();
                        break;
                    case "3":
                        ShowSettings();
                        break;
                    case "4":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option. Please try again.");
                        Console.ResetColor();
                        Console.WriteLine();
                        break;
                }
            }
        }

        static void InjectIntoRunningGame()
        {
            var process = FindGameProcess();
            if (process == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Stardew Valley is not running!");
                Console.WriteLine("Please launch the game first or use option [2] to auto-launch.");
                Console.ResetColor();
                Console.WriteLine();
                return;
            }

            InjectDll(process);
        }

        static void AutoLaunchAndInject()
        {
            var process = FindGameProcess();
            if (process != null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Game is already running. Injecting...");
                Console.ResetColor();
                InjectDll(process);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Launching Stardew Valley...");
            Console.ResetColor();

            var gamePath = FindGamePath();
            if (string.IsNullOrEmpty(gamePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Could not find Stardew Valley installation.");
                Console.WriteLine("Please enter the path to Stardew Valley.exe:");
                Console.ResetColor();
                gamePath = Console.ReadLine();
            }

            if (!File.Exists(gamePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid path. Aborting.");
                Console.ResetColor();
                Console.WriteLine();
                return;
            }

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = gamePath,
                    WorkingDirectory = Path.GetDirectoryName(gamePath)
                };
                Process.Start(startInfo);

                Console.WriteLine("Waiting for game to start...");
                for (int i = 0; i < 30; i++)
                {
                    Thread.Sleep(1000);
                    process = FindGameProcess();
                    if (process != null)
                    {
                        Console.WriteLine("Game detected! Waiting for Mono to initialize...");
                        Thread.Sleep(3000);
                        InjectDll(process);
                        return;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Game did not start in time.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error launching game: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static void ShowSettings()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Settings (Coming soon)");
            Console.ResetColor();
            Console.WriteLine();
        }

        static Process? FindGameProcess()
        {
            return Process.GetProcessesByName(GameProcessName)
                .FirstOrDefault(p => !p.HasExited);
        }

        static string? FindGamePath()
        {
            var commonPaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam", "steamapps", "common", "Stardew Valley", GameExeName),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Steam", "steamapps", "common", "Stardew Valley", GameExeName),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Stardew Valley", GameExeName)
            };

            return commonPaths.FirstOrDefault(File.Exists);
        }

        static void InjectDll(Process process)
        {
            var dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DllName);
            if (!File.Exists(dllPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Could not find {DllName}!");
                Console.WriteLine($"Expected location: {dllPath}");
                Console.ResetColor();
                Console.WriteLine();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Injecting...");
            Console.ResetColor();

            try
            {
                var injector = new MonoInjector(process);
                ShowInjectionProgress();
                injector.Inject(dllPath, "StardewCheatInternal", "Loader", "Load");
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("SUCCESS!");
                Console.WriteLine("Press [INS] in-game to toggle menu.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Injection failed: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static void ShowInjectionProgress()
        {
            var steps = new[] { "Attaching to Mono...", "Loading assembly...", "Calling entrypoint..." };
            for (int i = 0; i < steps.Length; i++)
            {
                Thread.Sleep(500);
                var progress = (int)((i + 1) / (double)steps.Length * 100);
                var barLength = (int)(progress / 10.0);
                var bar = new string('█', barLength) + new string('-', 10 - barLength);
                
                Console.Write($"\r[{bar}] {progress}%");
                Console.Write($"\n - {steps[i]}");
                Thread.Sleep(500);
            }
            Console.WriteLine();
        }
    }
}

