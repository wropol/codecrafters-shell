namespace Codecrafters.Shell;

internal abstract class BaseCommand
{
    private readonly bool isTerminatingCommand;
    protected string parameters = string.Empty;
    protected abstract string[] CommandStrings { get; }
    internal BaseCommand(bool commandIsTerminating = false)
    {
        isTerminatingCommand = commandIsTerminating;
    }
    public virtual bool IsCommandFor(string input)
        => CommandStrings.Contains(input.ToLower());
    public void SetParameters(string parameters)
        => this.parameters = parameters;
    public bool RunCommand()
    {
        InternalCommand();
        return isTerminatingCommand;
    }
    internal abstract void InternalCommand();
}
