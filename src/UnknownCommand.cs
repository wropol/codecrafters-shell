namespace codecrafters.shell
{
    internal class UnknownCommand : NonTerminatingCommand
    {
        internal override bool InternalCommand() => false;
    }
}
