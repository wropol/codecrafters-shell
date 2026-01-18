using System.Runtime.InteropServices;

namespace Codecrafters.Shell;

internal class CdCommand(IUserInterface ui) : BaseCommand
{
    protected override string[] CommandStrings => ["cd"];

    internal override void InternalCommand()
    {
        if (1 != parameters.Length)
            return;

        string path = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) &&
            !parameters[0].EndsWith(Path.DirectorySeparatorChar) ?
            parameters[0] + Path.DirectorySeparatorChar :
            parameters[0];

        if (Directory.Exists(path))
            try
            {
                Directory.SetCurrentDirectory(path);
            }
            catch (UnauthorizedAccessException)
            {
                ui.WriteMessage($"{command}: {parameters[0]}: Permission denied");
            }
        else ui.WriteMessage($"{command}: {parameters[0]}: No such file or directory");
    }
}
