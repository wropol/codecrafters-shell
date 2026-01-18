namespace Codecrafters.Shell;

internal interface IUserInterface
{
    string ReadValue(string message = "");
    void WriteMessage(string message, StreamWriter? writer);
    void WriteError(string message);
    void WriteServiceMessage(string message);
}
