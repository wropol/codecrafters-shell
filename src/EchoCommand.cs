namespace codecrafters.shell
{
    internal class EchoCommand(IUserInterface userInterface, 
        string args) : NonTerminatingCommand
    {
        internal override bool InternalCommand()
        {
            userInterface.WriteMessage(args);
            return true;
        }
    }
}
