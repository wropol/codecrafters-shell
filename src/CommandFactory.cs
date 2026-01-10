namespace codecrafters.shell
{
    internal class CommandFactory() : ICommandFactory
    {
        public BaseCommand GetCommand(string input)
        {
            return input.ToLower() switch
            {
                _ => new UnknownCommand()
            };
        }
    }
}
