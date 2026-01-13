namespace Codecrafters.Shell;

internal class EchoCommand(IUserInterface userInterface) : BaseCommand
{
    protected override string[] CommandStrings => ["echo"];

    internal override void InternalCommand()
        => userInterface.WriteMessage(parameters);
}
