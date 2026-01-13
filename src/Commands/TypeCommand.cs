using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Codecrafters.Shell;

internal class TypeCommand(IUserInterface userInterface,
    IServiceProvider services) : BaseCommand
{
    protected override string[] CommandStrings => ["type"];

    internal override void InternalCommand()
    {
        var command = services.GetServices<BaseCommand>().FirstOrDefault(svc =>
            svc.IsCommandFor(parameters.ToLower()));

        if (command != null)
        {
            userInterface.WriteMessage($"{parameters} is a shell builtin");
            return;
        }

        userInterface.WriteMessage(GetAnswer());
    }

    private string GetAnswer()
    {
        var env = Environment.GetEnvironmentVariable("PATH");

        if (env != null)
        {
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

            foreach (var dir in env.Split(Path.PathSeparator))
            {
                if (!Directory.Exists(dir))
                    continue;

                foreach (var file in Directory.EnumerateFiles(dir, parameters))
                {
                    if (isWindows)
                    {
                        var access = new FileInfo(file).GetAccessControl();
                        var rules = access.GetAccessRules(true, true,
                                 typeof(System.Security.Principal.SecurityIdentifier));

                        foreach (FileSystemAccessRule rule in rules)
                        {
                            if (0 != (rule.FileSystemRights & FileSystemRights.ExecuteFile))
                                return $"{parameters} is {file}";
                        }
                    }
                    else if (0 != (
                        File.GetUnixFileMode(file) & (
                        UnixFileMode.UserExecute |
                        UnixFileMode.GroupExecute |
                        UnixFileMode.OtherExecute)))
                        return $"{parameters} is {file}";
                }
            }
        }

        return $"{parameters}: not found";
    }
}
