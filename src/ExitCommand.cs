namespace codecrafters.shell
{
    internal class ExitCommand : BaseCommand
    {
        public ExitCommand() : base(true)
        {
        }

        protected override string[] CommandStrings => ["exit"];
        internal override bool InternalCommand() => true;
    }
}
