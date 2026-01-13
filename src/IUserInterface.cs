namespace Codecrafters.Shell;

internal interface IUserInterface
{
    string ReadValue(string message = "");
    void WriteMessage(string message);
}
