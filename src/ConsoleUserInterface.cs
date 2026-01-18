namespace Codecrafters.Shell;

internal class ConsoleUserInterface : IUserInterface
{
    public string ReadValue(string message = "")
    {
        if (!string.IsNullOrWhiteSpace(message))
            Console.Write(message);

        return Console.ReadLine() ?? "";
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
