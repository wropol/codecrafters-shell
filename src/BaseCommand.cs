namespace Codecrafters.Shell;

internal abstract class BaseCommand : IDisposable
{
    private readonly bool isTerminatingCommand;
    protected abstract string[] CommandStrings { get; }
    protected string command = string.Empty;
    protected string[] parameters = [];
    protected StreamWriter? stdout = null;
    protected StreamWriter? stderr = null;
    private bool disposed = false;
    internal BaseCommand(bool commandIsTerminating = false)
    {
        isTerminatingCommand = commandIsTerminating;
    }
    public virtual bool IsCommandFor(string input)
        => CommandStrings.Contains(input.ToLower());
    public void Init(string command, IEnumerable<string> parameters,
        string? outFile = null, bool appendOut = true, string? errFile = null, bool appendErr = true)
    {
        this.command = command;
        this.parameters = [.. parameters];

        if (outFile != null)
        {
            try
            {
                stdout = new StreamWriter(outFile, appendOut);
            }
            catch (Exception)
            {
            }
        }

        if (errFile != null)
        {
            try
            {
                stderr = new StreamWriter(errFile, appendErr);
            }
            catch (Exception)
            {
            }
        }
    }
    public bool RunCommand()
    {
        InternalCommand();
        return isTerminatingCommand;
    }
    internal abstract void InternalCommand();
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                stdout?.Close();
                stdout?.Dispose();
                stderr?.Close();
                stderr?.Dispose();
            }
            disposed = true;
        }
    }
}
