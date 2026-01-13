namespace Codecrafters.Shell;

internal interface ICommandFactory
{
    BaseCommand? GetCommand(string input);
}
