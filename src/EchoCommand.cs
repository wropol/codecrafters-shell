namespace codecrafters.shell
{
    internal class EchoCommand(IUserInterface userInterface) : NonTerminatingCommand
    {
        protected override string[] CommandStrings => ["echo"];

        internal override bool InternalCommand()
        {
            userInterface.WriteMessage(parameters);
            return true;
        }
    }
}
