namespace Codecrafters.Shell;

internal interface IReadLineService
{
    string Read(List<string> autoCompleteCommands);
}