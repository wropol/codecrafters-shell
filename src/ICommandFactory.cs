namespace codecrafters.shell
{
    internal interface ICommandFactory
    {
        BaseCommand GetCommand(string input);
    }
}
