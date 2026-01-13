namespace Codecrafters.Shell;

internal class CdCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["cd"];

    internal override void InternalCommand()
    {
        var path = Parameters;

        if (!path.EndsWith(Path.DirectorySeparatorChar))
            path += Path.DirectorySeparatorChar;

        if (Directory.Exists(Parameters))
            Directory.SetCurrentDirectory(path);
        else ui.WriteMessage($"{Command}: {Parameters}: No such file or directory");
    }
}
