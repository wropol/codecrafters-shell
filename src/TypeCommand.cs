using Microsoft.Extensions.DependencyInjection;
using Mono.Unix;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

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

            if (command is not UnknownCommand)
            {
                userInterface.WriteMessage($"{parameters} is a shell builtin");
                return true;
            }

            userInterface.WriteMessage(GetAnswer());
            return true;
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
                        else
                        {
                            var fi = new UnixFileInfo(file);
                            if (0 != (fi.FileAccessPermissions &
                                (FileAccessPermissions.UserExecute | 
                                FileAccessPermissions.GroupExecute |
                                FileAccessPermissions.OtherExecute)))
                                return $"{parameters} is {file}";
                        }
                    }
                }
            }

            return $"{parameters}: not found";
        }
    }
}
