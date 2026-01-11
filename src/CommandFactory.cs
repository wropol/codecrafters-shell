using Microsoft.Extensions.DependencyInjection;

namespace codecrafters.shell
{
    internal class CommandFactory(IServiceProvider services) : ICommandFactory
    {
        public BaseCommand GetCommand(string input)
        {
            input = input.Trim();
            var cmdLen = input.IndexOf(' ');
            
            if (cmdLen == -1)
                cmdLen = input.Length;
            
            var command = services.GetServices<BaseCommand>().First(svc =>
                svc.IsCommandFor(input[..cmdLen]));

            command.SetParameters(input[cmdLen..].TrimStart());
            
            return command;
        }
    }
}
