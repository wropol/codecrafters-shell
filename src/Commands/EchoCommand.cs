namespace Codecrafters.Shell;

internal class EchoCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["echo"];

    internal override void InternalCommand()
        => ui.WriteMessage(string.Join(' ', parameters), stdout);
}
