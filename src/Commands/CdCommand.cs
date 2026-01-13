namespace Codecrafters.Shell;

internal class CdCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["cd"];

    internal override void InternalCommand()
    {
        string path = Parameters.Equals("~") ?
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) :
            !Parameters.EndsWith(Path.DirectorySeparatorChar) ?
            Parameters + Path.DirectorySeparatorChar :
            Parameters;

        if (Directory.Exists(path))
            Directory.SetCurrentDirectory(path);
        else ui.WriteMessage($"{Command}: {Parameters}: No such file or directory");
    }
}
