namespace Codecrafters.Shell;

internal abstract class BaseCommand
{
    private readonly bool isTerminatingCommand;
    public string Command { get; private set; } = string.Empty;
    public string Parameters { get; private set; } = string.Empty;
    protected abstract string[] CommandStrings { get; }
    internal BaseCommand(bool commandIsTerminating = false)
    {
        isTerminatingCommand = commandIsTerminating;
    }
    public virtual bool IsCommandFor(string input)
        => CommandStrings.Contains(input.ToLower());
    public void SetArguments(string command, string parameters)
    {
        Command = command;
        Parameters = parameters;
    }
    public bool RunCommand()
    {
        InternalCommand();
        return isTerminatingCommand;
    }
    internal abstract void InternalCommand();
}
