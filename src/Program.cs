using CodeCrafters.Shell.src;
using System.Diagnostics;
using System.Text;

class Program
{
    private static readonly HashSet<string> CommandRegistry = [
        "echo",
        "type",
        "exit",
        "pwd",
        "cd",
        "dir",
    ];
    static void Main()
    {
        var currentWorkingDirectory = Environment.CurrentDirectory;
        while (true)
        {
            Console.Write("$ ");

            var input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please input some command");
                continue;
            }
            var components = input.Split(' ', 2);
            var command = components[0];

            if (string.IsNullOrWhiteSpace(command))
            {
                Console.WriteLine("Please input some command");
                continue;
            }

            var args = components.Length > 1 ? components[1] : string.Empty;

            if (!CommandRegistry.Contains(command))
            {
                HandleNonBuiltinCommand(command, args);
                continue;
            }

            if (command == "echo")
            {
                HandleEcho(args);
            }
            else if (command == "type")
            {
                HandleType(args);
            }
            else if (command == "pwd")
            {
                HandlePrintWorkingDirectory(currentWorkingDirectory);
            }
            else if (command == "cd")
            {
                HandleChangeDirectory(ref currentWorkingDirectory, args);
            }
            else if (command == "dir")
            {
                HandleDirectory(currentWorkingDirectory);
            }
            else if (command == "exit")
            {
                break;
            }
        }
    }

    private static void HandleNonBuiltinCommand(string command, string args)
    {
        if (!Helper.GetExecutablePath(command, out var path))
        {
            Console.WriteLine($"{command}: command not found");
            return;
        }

        using var process = Process.Start(Path.GetFileNameWithoutExtension(path), args);
        process.WaitForExit();
    }

    static void HandleEcho(string input)
    {
        Console.WriteLine(input);
    }

    static void HandleType(string commandInQuestion)
    {
        if (string.IsNullOrEmpty(commandInQuestion))
        {
            Console.WriteLine("Missing second parameter");
            return;
        }

        if (CommandRegistry.Contains(commandInQuestion))
        {
            Console.WriteLine($"{commandInQuestion} is a shell builtin");
            return;
        }

        if (Helper.GetExecutablePath(commandInQuestion, out var filePath))
        {
            Console.WriteLine($"{commandInQuestion} is {filePath}");
            return;
        }

        Console.WriteLine($"{commandInQuestion}: not found");
    }


    static void HandlePrintWorkingDirectory(string currentWorkingDirectory)
    {
        Console.WriteLine(currentWorkingDirectory);
    }

    static void HandleChangeDirectory(ref string currentWorkingDirectory, string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            Console.WriteLine("Missing path");
            return;
        }

        var isRoot = IsPathRooted(path);
        if (!isRoot)
        {
            path = GetFullPath(currentWorkingDirectory, path);
        }

        if (OperatingSystem.IsWindows() && path[^1] == ':')
        {
            path += Path.DirectorySeparatorChar;
        }
        else if (OperatingSystem.IsLinux() && path[0] != Path.DirectorySeparatorChar)
        {
            path = Path.DirectorySeparatorChar + path;
        }

        if (!Directory.Exists(path))
        {
            Console.WriteLine($"{path}: No such file or directory");
            return;
        }

        currentWorkingDirectory = path;
    }

    static void HandleDirectory(string currentWorkingDirectory)
    {
        foreach (var directory in Directory.GetDirectories(currentWorkingDirectory, "*", new EnumerationOptions { MaxRecursionDepth = 0 }))
        {
            var lastSeparator = directory.LastIndexOf(Path.DirectorySeparatorChar);
            var name = lastSeparator != -1 ? directory.AsSpan()[(lastSeparator + 1)..].ToString() : directory;
            Console.WriteLine(name + Path.DirectorySeparatorChar);
        }
        foreach (var file in Directory.GetFiles(currentWorkingDirectory, "*", new EnumerationOptions { MaxRecursionDepth = 0 }))
        {
            var lastSeparator = file.LastIndexOf(Path.DirectorySeparatorChar);
            var name = lastSeparator != -1 ? file.AsSpan()[(lastSeparator + 1)..] : file;
            Console.WriteLine(name);
        }
    }

    static bool IsPathRooted(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            return path.Contains(':', StringComparison.CurrentCulture);
        }

        return path[0] == '/';
    }

    static string GetFullPath(string workingDir, string path)
    {
        var dirComponents = workingDir.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries).ToList();
        var current = new StringBuilder();
        foreach (var ch in path)
        {
            if (ch != Path.DirectorySeparatorChar)
            {
                current.Append(ch);
                continue;
            }

            var curPath = current.ToString();
            ProcessPathComponent(dirComponents, curPath);
            current.Clear();
        }
        ProcessPathComponent(dirComponents, current.ToString());

        return string.Join(Path.DirectorySeparatorChar, dirComponents);
    }

    static void ProcessPathComponent(List<string> dirComponents, string curPath)
    {
        if (string.IsNullOrEmpty(curPath))
        {
            return;
        }

        if (curPath == "..")
        {
            if (dirComponents.Count > 1)
            {
                dirComponents.RemoveAt(dirComponents.Count - 1);
            }
        }
        else if (curPath == "~")
        {
            dirComponents.Clear();
            dirComponents.AddRange(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile).Split(Path.DirectorySeparatorChar));
        }
        else if (curPath != ".")
        {
            dirComponents.Add(curPath);
        }
    }

    static void ReadKey()
    {
        var commandBuilder = new StringBuilder();
        var argsBuilder = new StringBuilder();
        var commandAssembled = false;
        var currentPos = Console.GetCursorPosition();
        var originalPos = currentPos;
        while (true)
        {
            var input = Console.ReadKey();

            if (input.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (input.Key == ConsoleKey.Spacebar && !commandAssembled)
            {
                commandAssembled = true;
                continue;
            }

            var builder = commandAssembled ? argsBuilder : commandBuilder;
            if (input.Key != ConsoleKey.Backspace)
            {
                builder.Append(input.KeyChar);
                currentPos = Console.GetCursorPosition();
                continue;
            }

            if (currentPos.Left <= originalPos.Left)
            {
                Console.SetCursorPosition(currentPos.Left, currentPos.Top);
                continue;
            }

            if (builder.Length > 0)
            {
                builder.Remove(builder.Length - 1, 1);
            }
            else if (commandAssembled)
            {
                // if args buffer length is 0, switch back to using command in the next loop
                // because command and args will be separated by 1 space
                commandAssembled = false;
            }
            else
            {
                throw new InvalidProgramException("Position and string buffer out of sync");
            }
            Console.Write(" \b");
            currentPos = Console.GetCursorPosition();
        }
    }
}
