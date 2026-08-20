class Program
{
    static void Main()
    {
        // TODO: Uncomment the code below to pass the first stage
        while (true)
        {
            Console.Write("$ ");
            var command = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(command))
            {
                Console.WriteLine("Please input some command");
                continue;
            }
            command = command.ToLower();
            if (command == "exit")
            {
                break;
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }
}
