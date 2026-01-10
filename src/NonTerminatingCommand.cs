namespace codecrafters.shell
{
    internal abstract class NonTerminatingCommand : BaseCommand
    {
        protected NonTerminatingCommand() : base(commandIsTerminating: false)
        {
        }
    }
}
