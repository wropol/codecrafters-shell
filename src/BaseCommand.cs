namespace Codecrafters.Shell;

internal abstract class BaseCommand
{
    private readonly bool isTerminatingCommand;
    public string Command { get; private set; } = string.Empty;
    public string Parameters { get; private set; } = string.Empty;
    protected abstract string[] CommandStrings { get; }
    protected string[] arguments;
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
        arguments = ParseParameters(parameters);
    }
    public bool RunCommand()
    {
        InternalCommand();
        return isTerminatingCommand;
    }
    internal abstract void InternalCommand();

    private static string[] ParseParameters(string input)
    {
        bool quoted = false;
        bool doubleQuoted = false;
        bool escaped = false;

        List<List<char>> args = [];
        args.Add([]);

        for (int i = 0; i < input.Length; i++)
        {
            escaped = i > 0 && '\\' == input[i - 1] && !escaped && !quoted;

            if (!escaped)
            {
                if (!doubleQuoted && '\'' == input[i])
                {
                    quoted = !quoted;
                    continue;
                }

                if (!quoted && '\"' == input[i])
                {
                    doubleQuoted = !doubleQuoted;
                    continue;
                }

                if (!quoted)
                {
                    if ('\\' == input[i])
                        continue;

                    if (!doubleQuoted)
                    {
                        if (' ' == input[i])
                        {
                            args.Add([]);
                            continue;
                        }

                        if ('~' == input[i])
                        {
                            args[^1].AddRange(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
                            continue;
                        }
                    }
                }
            }
            else if (doubleQuoted)
            {
                if ('\\' != input[i] && '\"' != input[i])
                    args[^1].Add('\\');
            }

            args[^1].Add(input[i]);
        }

        if (quoted || doubleQuoted)
            return [];

        return [.. args
            .Where(a => a.Count != 0)
            .Select(a => string.Join("", a))];
    }
}
