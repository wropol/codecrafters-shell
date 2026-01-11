using Microsoft.Extensions.DependencyInjection;

namespace codecrafters.shell
{
    internal class TypeCommand(IUserInterface userInterface, 
        IServiceProvider services) : NonTerminatingCommand
    {
        protected override string[] CommandStrings => ["type"];

        internal override bool InternalCommand()
        {
            var command = services.GetServices<BaseCommand>().First(svc =>
                svc.IsCommandFor(parameters.ToLower()));

            userInterface.WriteMessage(command is UnknownCommand
                ? $"{parameters}: not found" : $"{parameters} is a shell builtin");

            return true;
        }
    }
}
