using Microsoft.Extensions.DependencyInjection;

namespace Codecrafters.Shell;

internal class CommandFactory(IServiceProvider services) : ICommandFactory
{
    public BaseCommand? GetCommand(string input)
    {
        var args = GetParameters(input.Trim());

        var command = 0 == args.Length ? string.Empty : args[0];

        var cmd = services.GetServices<BaseCommand>().FirstOrDefault(svc =>
            svc.IsCommandFor(command));

        var stdoutIndex = Array.FindIndex(args, a => a == "1>" || a == ">");

        if (-1 == stdoutIndex)
            cmd?.Init(command, args.Skip(1));
        else cmd?.Init(command, args.Skip(1).Take(stdoutIndex - 1).Union(args.Skip(stdoutIndex + 2)),
            stdoutIndex < args.Length - 1 ? args[stdoutIndex + 1] : null);

        return cmd;
    }

    private static string[] GetParameters(string input)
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