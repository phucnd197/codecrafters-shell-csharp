using CodeCrafters.Shell.src;
using System.Diagnostics;

class Program
{
    private static readonly HashSet<string> CommandRegistry = [
        "echo",
        "type",
        "exit",
        "pwd",
        "cd",
    ];
    private static string CurrentWorkingDirectory = Environment.CurrentDirectory;
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please input some command");
                continue;
            }

            var components = input.Split(' ', 2);
            var command = components[0].ToLower();
            if (!CommandRegistry.Contains(command))
            {
                HandleNonBuiltinCommand(input, components, command);
                continue;
            }

            if (command == "echo")
            {
                HandleEcho(components[1]);
            }
            else if (command == "type")
            {
                HandleType(components[1]);
            }
            else if (command == "pwd")
            {
                HandlePrintWorkingDirectory();
            }
            else if (command == "cd")
            {
                HandleChangeDirectory(components[1]);
            }
            else if (command == "exit")
            {
                break;
            }
        }
    }

    private static void HandleNonBuiltinCommand(string input, string[] components, string command)
    {
        if (!GetExecutablePath(command, out var path))
        {
            Console.WriteLine($"{input}: command not found");
            return;
        }

        using var process = Process.Start(Path.GetFileNameWithoutExtension(path), components.Length > 1 ? components[1] : string.Empty);
        process.WaitForExit();
    }

    static void HandleEcho(string input)
    {
        Console.WriteLine(input);
    }

    static void HandleType(string commandInQuestion)
    {
        if (CommandRegistry.Contains(commandInQuestion))
        {
            Console.WriteLine($"{commandInQuestion} is a shell builtin");
            return;
        }

        if (GetExecutablePath(commandInQuestion, out var filePath))
        {
            Console.WriteLine($"{commandInQuestion} is {filePath}");
            return;
        }

        Console.WriteLine($"{commandInQuestion}: not found");
    }


    static void HandlePrintWorkingDirectory()
    {
        Console.WriteLine(CurrentWorkingDirectory);
    }

    static void HandleChangeDirectory(string path)
    {
        if (Directory.Exists(path))
        {
            CurrentWorkingDirectory = path;
        }
        else
        {
            Console.WriteLine($"{path}: No such file or directory");
        }
    }


    static bool GetExecutablePath(string executable, out string filePath)
    {
        var envVars = Environment.GetEnvironmentVariables();
        var pathKey = OperatingSystem.IsWindows() ? "Path" : "PATH";
        var separator = OperatingSystem.IsWindows() ? ';' : ':';
        var paths = (envVars[pathKey] as string)?.Split(separator) ?? [];
        foreach (var path in paths)
        {
            var actualPath = Environment.ExpandEnvironmentVariables(path);
            if (!Directory.Exists(path))
            {
                continue;
            }
            var files = Directory.GetFiles(actualPath, "*", new EnumerationOptions { MaxRecursionDepth = 0 });
            filePath = files.FirstOrDefault(x => executable == Path.GetFileNameWithoutExtension(x)) ?? string.Empty;
            if (string.IsNullOrEmpty(filePath))
            {
                continue;
            }

            if (!ExecutableCheck.CheckIsExecutable(filePath))
            {
                continue;
            }
            return true;
        }

        filePath = string.Empty;
        return false;
    }
}
