namespace Codecrafters.Shell;

internal class PwdCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["pwd"];

    internal override void InternalCommand()
        => ui.WriteMessage(Directory.GetCurrentDirectory(), stdout);
}
