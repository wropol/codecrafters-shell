using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class HistoryCommand(IUserInterface ui, IHistoryService history) : BaseCommand
{
    protected override string[] CommandStrings => ["history"];

    internal override void InternalCommand()
        => ui.WriteMessage(history.ShowCommands(), stdout);
}
