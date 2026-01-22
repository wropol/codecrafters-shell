namespace Codecrafters.Shell.Singleton;

internal interface IHistoryService
{
    IEnumerable<string> Commands { get; }
    IEnumerable<string> InMemoryCommands { get; }
    void AddCommand(string input);
    string ShowCommands(int? count = null);
}