namespace Codecrafters.Shell;

internal class ExitCommand : TerminatingCommand
{
    protected override string[] CommandStrings => ["exit"];

    internal override void InternalCommand()
    {
    }
}
