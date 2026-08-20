class Program
{
    private static HashSet<string> Commands = ["echo", "type", "exit"];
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
            if (!Commands.Contains(command))
            {
                Console.WriteLine($"{input}: command not found");
                continue;
            }

            if (command == "echo")
            {
                Console.WriteLine(components[1]);
            }
            else if (command == "type")
            {
                var commandInQuestion = components[1];
                if (Commands.Contains(commandInQuestion))
                {
                    Console.WriteLine($"{commandInQuestion} is a shell builtin");
                }
                else
                {
                    Console.WriteLine($"{commandInQuestion}: not found");
                }
            }
            else if (command == "exit")
            {
                break;
            }
        }
    }
}
