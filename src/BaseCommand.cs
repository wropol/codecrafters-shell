namespace codecrafters.shell
{
    internal abstract class BaseCommand
    {
        private readonly bool isTerminatingCommand;
        protected string parameters = string.Empty;
        protected abstract string[] CommandStrings { get; }
        internal BaseCommand(bool commandIsTerminating)
        {
            isTerminatingCommand = commandIsTerminating;
        }
        public virtual bool IsCommandFor(string input) 
            => CommandStrings.Contains(input.ToLower());
        public void SetParameters(string parameters)
            => this.parameters = parameters;
        public bool RunCommand(out bool shouldQuit)
        {
            shouldQuit = isTerminatingCommand;
            return InternalCommand();
        }
        public (bool wasSuccessful, bool shouldQuit) RunCommand()
        {
            return (InternalCommand(), isTerminatingCommand);
        }
        internal abstract bool InternalCommand();
    }
}
