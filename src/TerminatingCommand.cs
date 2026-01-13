namespace Codecrafters.Shell;

internal abstract class TerminatingCommand : BaseCommand
{
    protected TerminatingCommand() : base(true)
    {
    }
}
