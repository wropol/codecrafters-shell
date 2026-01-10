namespace codecrafters.shell
{
    internal interface IUserInterface
    {
        string ReadValue(string message = "");
        void WriteMessage(string message);
    }
}
