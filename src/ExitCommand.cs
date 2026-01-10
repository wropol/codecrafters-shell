namespace codecrafters.shell
{
    internal class ExitCommand : BaseCommand
    {
        public ExitCommand() : base(true)
        {
        }

        internal override bool InternalCommand() => true;
    }
}
