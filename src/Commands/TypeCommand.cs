using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class TypeCommand(IUserInterface ui, ICommandFactory factory, IPathService files) : BaseCommand
{
    protected override string[] CommandStrings => ["type"];

    internal override void InternalCommand()
    {
        if (0 == parameters.Length)
        {
            ui.WriteError($"{command}: Argument not found", stderr);
            return;
        }

        var cmd = factory.GetCommand(parameters[0]) ?? throw new ExternalCommandException();
        string answer = parameters[0];

        if (cmd is IExternalCommand ecmd)
        {
            var path = files.Find(answer);
            if (path is null)
                answer += ": not found";
            else answer += $" is {path}";
        }
        else answer += " is a shell builtin";

        ui.WriteMessage(answer, stdout);
    }
}
