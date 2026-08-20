using CodeCrafters.Shell.src;

class Program
{
    private static readonly HashSet<string> CommandRegistry = ["echo", "type", "exit"];
    static void Main()
    {
        // TODO: Uncomment the code below to pass the first stage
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
                Console.WriteLine($"{input}: command not found");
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
            else if (command == "exit")
            {
                break;
            }
        }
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
            var files = Directory.GetFiles(actualPath, $"{commandInQuestion}", new EnumerationOptions { MaxRecursionDepth = 0 });
            //Console.WriteLine("Files: " + string.Join(";", files.Select(x => Path.GetFileNameWithoutExtension(x))));
            var filePath = files.FirstOrDefault(x => commandInQuestion == Path.GetFileNameWithoutExtension(x));
            Console.WriteLine("Found: " + filePath);
            if (filePath is null)
            {
                continue;
            }

            if (!ExecutableCheck.CheckIsExecutable(filePath))
            {
                Console.WriteLine("Is not executable");
                continue;
            }
            Console.WriteLine($"{commandInQuestion} is {filePath}");
            return;
        }


        Console.WriteLine($"{commandInQuestion}: not found");
    }
}
