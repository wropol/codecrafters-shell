namespace codecrafters.shell
{
    internal class UnknownCommand : NonTerminatingCommand
    {
        protected override string[] CommandStrings => [];
        public override bool IsCommandFor(string input) => true;
        internal override bool InternalCommand() => false;
    }
}
