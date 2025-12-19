using System;
using System.Net;

class Program
{
    static string roseSkinFolderPath = string.Empty;
    static string directoryPath = "allSkins";
    static string roseDefaultPath = @"Rose\mods\skins";
    static string repoUrl = "https://github.com/Alban1911/LeagueSkins";


    static void Main(string[] args)
    {
        CheckForDIrecotory();
        GitCloneOrPull();
        VerifyRoseSkinFolder();

        // now head to the directory and copy all skins to the rose skin folder
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), directoryPath);
        string skinsPath = Path.Combine(sourcePath, "skins");

        if (Directory.Exists(skinsPath))
        {
            // Get all champion folders (one level down from skinsPath)
            var championFolders = Directory.GetDirectories(skinsPath);
            foreach (var championFolder in championFolders)
            {
                // Get all skin folders inside this champion folder
                var skinFolders = Directory.GetDirectories(championFolder);
                foreach (var skinFolder in skinFolders)
                {
                    var skinIndex = Path.GetFileName(skinFolder);
                    var destinationPath = Path.Combine(roseSkinFolderPath, skinIndex);

                    // Avoid overwriting if it already exists (optional)
                    if (Directory.Exists(destinationPath))
                    {
                        PrintErrorMessage($"Skin already exists, skipping: {skinIndex}");
                        continue;
                    }

                    // Copy the entire skin folder recursively
                    CopyDirectory(skinFolder, destinationPath);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Copied skin: {skinIndex}");
                    Console.ResetColor();
                }
            }

            PrintSuccessMessage("All skins copied successfully!");
        }
        else
        {
            PrintErrorMessage("Skins directory not found: " + skinsPath);
        }

    }

    static void CheckForDIrecotory()
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
            PrintWarningMessage("Directory created: " + directoryPath);
        }
        else
        {
            PrintSuccessMessage("Directory already exists: " + directoryPath);
        }
    }

    static void GitCloneOrPull()
    {
        // Git clone this repo only if the directory is empty, otherwise do git pull
        string current = Directory.GetCurrentDirectory();
        var entries = Directory.GetFileSystemEntries(current);

        string gitArgs = entries.Length == 0 ? $"clone {repoUrl} ." : "pull";
        PrintWarningMessage(entries.Length == 0 ? "Directory empty — cloning repository..." : "Directory not empty — running git pull...");

        var gitProcess = new System.Diagnostics.Process();
        gitProcess.StartInfo.FileName = "git";
        gitProcess.StartInfo.Arguments = gitArgs;
        gitProcess.StartInfo.WorkingDirectory = current;
        gitProcess.StartInfo.RedirectStandardOutput = true;
        gitProcess.StartInfo.RedirectStandardError = true;
        gitProcess.StartInfo.UseShellExecute = false;
        gitProcess.StartInfo.CreateNoWindow = true;
        gitProcess.Start();

        string output = gitProcess.StandardOutput.ReadToEnd();
        string error = gitProcess.StandardError.ReadToEnd();
        gitProcess.WaitForExit();

        if (!string.IsNullOrEmpty(output)) Console.WriteLine(output);
        if (!string.IsNullOrEmpty(error)) Console.WriteLine(error);
        PrintSuccessMessage("git exit code: " + gitProcess.ExitCode);
    }

    private static void VerifyRoseSkinFolder()
    {
        roseSkinFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), roseDefaultPath);
        if (!Directory.Exists(roseSkinFolderPath))
        {
            System.Console.WriteLine();
            Console.Write("Please enter the path to your Rose skin folder container: ");
            roseSkinFolderPath = Console.ReadLine();

            if (string.IsNullOrEmpty(roseSkinFolderPath) || !Directory.Exists(roseSkinFolderPath))
            {
                PrintErrorMessage("Invalid path provided. Exiting.");
                Environment.Exit(1);
            }
        }

        PrintSuccessMessage("Using Rose skin folder path: " + roseSkinFolderPath, ConsoleColor.Green);
    }

    private static void CopyDirectory(string sourceDir, string destinationDir)
    {
        var dir = new DirectoryInfo(sourceDir);

        // Create destination directory if it doesn't exist
        Directory.CreateDirectory(destinationDir);

        // Copy all files
        foreach (var file in dir.GetFiles())
        {
            string targetFilePath = Path.Combine(destinationDir, file.Name);
            file.CopyTo(targetFilePath, true); // true = overwrite
        }

        // Copy all subdirectories recursively
        foreach (var subDir in dir.GetDirectories())
        {
            string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
            CopyDirectory(subDir.FullName, newDestinationDir);
        }
    }

    #region Print

    static void PrintSuccessMessage(string message, ConsoleColor color = ConsoleColor.Green)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        System.Console.WriteLine();
        Console.ResetColor(); // Important! Reset to default to avoid coloring everything after
    }

    static void PrintWarningMessage(string message, ConsoleColor color = ConsoleColor.Yellow)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        System.Console.WriteLine();
        Console.ResetColor(); // I
    }

    static void PrintErrorMessage(string message, ConsoleColor color = ConsoleColor.Red)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        System.Console.WriteLine();
        Console.ResetColor(); // I
    }
    #endregion
}