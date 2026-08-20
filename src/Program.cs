class Program
{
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
            if (command == "echo")
            {
                Console.WriteLine(components[1]);
            }
            else if (command == "exit")
            {
                break;
            }
            else
            {
                Console.WriteLine($"{input}: command not found");
            }
        }
    }
}
