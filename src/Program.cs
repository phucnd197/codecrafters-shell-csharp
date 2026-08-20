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
        }
        else
        {
            Console.WriteLine($"{commandInQuestion}: not found");
        }
    }
}
