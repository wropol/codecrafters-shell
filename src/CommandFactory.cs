using Microsoft.Extensions.DependencyInjection;

namespace Codecrafters.Shell;

internal class CommandFactory(IServiceProvider services) : ICommandFactory
{
    public BaseCommand? GetCommand(string input)
    {
        input = input.Trim();
        var cmdLen = input.IndexOf(' ');

        if (cmdLen == -1)
            cmdLen = input.Length;

        var command = services.GetServices<BaseCommand>().FirstOrDefault(svc =>
            svc.IsCommandFor(input[..cmdLen]));

        command?.SetArguments(input[..cmdLen], input[cmdLen..].TrimStart());

        return command;
    }
}
