namespace codecrafters.shell
{
    internal class ConsoleUserInterface : IUserInterface
    {
        public string ReadValue(string message = "")
        {
            if (!string.IsNullOrWhiteSpace(message))
                Console.Write(message);
            
            return Console.ReadLine() ?? "";
        }

        public void WriteMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
