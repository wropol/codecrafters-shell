using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class ExitCommand(IHistoryService history) : TerminatingCommand
{
    protected override string[] CommandStrings => ["exit"];

    internal override void InternalCommand()
    {
        var filePath = Environment.GetEnvironmentVariable("HISTFILE");
        if (filePath != null)
        {
            using var sw = new StreamWriter(filePath, true);
            foreach (var cmd in history.InMemoryCommands)
                sw.WriteLine(cmd);
        }
    }
}