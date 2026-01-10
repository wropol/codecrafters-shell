namespace codecrafters.shell
{
    internal abstract class BaseCommand
    {
        private readonly bool _isTerminatingCommand;
        internal BaseCommand(bool commandIsTerminating)
        {
            _isTerminatingCommand = commandIsTerminating;
        }
        public bool RunCommand(out bool shouldQuit)
        {
            shouldQuit = _isTerminatingCommand;
            return InternalCommand();
        }
        public (bool wasSuccessful, bool shouldQuit) RunCommand()
        {
            return (InternalCommand(), _isTerminatingCommand);
        }
        internal abstract bool InternalCommand();
    }
}
