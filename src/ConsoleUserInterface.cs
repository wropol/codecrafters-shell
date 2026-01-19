namespace Codecrafters.Shell;

internal class ConsoleUserInterface(IReadLineService input) : IUserInterface
{
    public string ReadValue(string message = "")
    {
        List<string> commands = ["echo ", "exit"];
        if (!string.IsNullOrWhiteSpace(message))
            Console.Write(message);
        return input.Read(commands);
    }

    public void WriteMessage(string message, StreamWriter? writer)
    {
        if (writer != null)
            writer.WriteLine(message);
        else Console.WriteLine(message);
    }

    public void WriteError(string message, StreamWriter? writer)
    {
        if (writer != null)
            writer.WriteLine(message);
        else Console.WriteLine(message);
    }

    public void WriteServiceMessage(string message)
    {
    }
}