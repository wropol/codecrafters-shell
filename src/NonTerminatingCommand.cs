namespace Codecrafters.Shell;

internal abstract class NonTerminatingCommand : BaseCommand
{
    protected NonTerminatingCommand() : base(false)
    {
    }
}
