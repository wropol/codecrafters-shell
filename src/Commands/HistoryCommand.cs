namespace Codecrafters.Shell;

internal class HistoryCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["history"];

    internal override void InternalCommand()
        => ui.WriteMessage("1 history", stdout);
}
