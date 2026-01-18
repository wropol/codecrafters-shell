namespace Codecrafters.Shell;

internal abstract class BaseCommand
{
    private readonly bool isTerminatingCommand;
    protected abstract string[] CommandStrings { get; }
    protected string command = string.Empty;
    protected string[] parameters = [];
    internal BaseCommand(bool commandIsTerminating = false)
    {
        isTerminatingCommand = commandIsTerminating;
    }
    public virtual bool IsCommandFor(string input)
        => CommandStrings.Contains(input.ToLower());
    public void Init(string command, IEnumerable<string> parameters)
    {
        this.command = command;
        this.parameters = [.. parameters];
    }
    public bool RunCommand()
    {
        InternalCommand();
        return isTerminatingCommand;
    }
    internal abstract void InternalCommand();
}
