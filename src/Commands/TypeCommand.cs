namespace Codecrafters.Shell;

internal class TypeCommand(IUserInterface ui, ICommandFactory factory) : BaseCommand
{
    protected override string[] CommandStrings => ["type"];

    internal override void InternalCommand()
    {
        var cmd = factory.GetCommand(Parameters) ?? throw new ExternalCommandException();
        string answer = cmd.Command;
        if (cmd is IExternalCommand ecmd)
        {
            var path = ecmd.GetFullPath();
            if (path is null)
                answer += ": not found";
            else answer += $" is {path}";
        }
        else answer += " is a shell builtin";
        ui.WriteMessage(answer);
    }
}
