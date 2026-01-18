using System.Runtime.InteropServices;

namespace Codecrafters.Shell;

internal class CdCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["cd"];

    internal override void InternalCommand()
    {
        if (string.IsNullOrWhiteSpace(Parameters))
            return;

        string parameters = string.Join(' ', arguments);

        string path = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) &&
            !parameters.EndsWith(Path.DirectorySeparatorChar) ?
            parameters + Path.DirectorySeparatorChar :
            parameters;

        if (Directory.Exists(path))
            try
            {
                Directory.SetCurrentDirectory(path);
            }
            catch (UnauthorizedAccessException)
            {
                ui.WriteMessage($"{Command}: {parameters}: Permission denied");
            }
        else ui.WriteMessage($"{Command}: {parameters}: No such file or directory");
    }
}
