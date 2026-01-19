using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class HistoryCommand(IUserInterface ui, IHistoryService history) : BaseCommand
{
    protected override string[] CommandStrings => ["history"];

    internal override void InternalCommand()
    {
        if (parameters.Length < 1)
            ui.WriteMessage(history.ShowCommands(), stdout);
        else if (parameters.Length > 1)
            ui.WriteError($"{command}: too many arguments", stderr);
        else if (int.TryParse(parameters?[0], out var count))
            ui.WriteMessage(history.ShowCommands(count), stdout);
        else ui.WriteError($"{command}: {parameters?[0]}: numeric argument required", stderr);
    }
}
