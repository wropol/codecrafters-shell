using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Codecrafters.Shell.Singleton;

internal class PathService() : IPathService
{
    private Dictionary<string, List<string>>? map;

    private static readonly bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    private static readonly string[] extensions = [".exe", ".com", ".bat", ".cmd", ".scr", ".dll", ".ocx", ".sys"/*, ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh"*/];

    public string? Find(string fileName)
    {
        Initialize();

        if (map!.TryGetValue(fileName, out var pathes))
            return pathes[0] + Path.DirectorySeparatorChar + fileName;

        if (isWindows && Path.GetExtension(fileName) == "")
        {
            foreach (var ext in extensions)
            {
                if (map!.TryGetValue(fileName + ext, out pathes))
                    return pathes[0] + Path.DirectorySeparatorChar + fileName + ext;
            }
        }

        return null;
    }

    public IEnumerable<string> Filter(string startsFrom)
    {
        Initialize();

        foreach (var file in map!.Keys)
        {
            if (file.StartsWith(startsFrom))
                yield return file;
        }
    }

    private void Initialize()
    {
        if (map != null)
            return;

        map = [];

        var env = Environment.GetEnvironmentVariable("PATH");

        if (env != null)
        {
            try
            {
                foreach (var dir in env.Split(Path.PathSeparator))
                {
                    if (!Directory.Exists(dir))
                        continue;

                    foreach (var file in Directory.EnumerateFiles(dir)
                        .Where(f => extensions.Any(e => f.EndsWith(e))))
                    {
                        if (isWindows)
                        {
                            var access = new FileInfo(file).GetAccessControl();

                            var rules = access?.GetAccessRules(true, true,
                                typeof(System.Security.Principal.SecurityIdentifier));

                            bool executable = false;
                            foreach (FileSystemAccessRule rule in rules)
                            {
                                if (0 != (rule.FileSystemRights & FileSystemRights.ExecuteFile))
                                {
                                    executable = true;
                                    break;
                                }
                            }

                            if (executable)
                            {
                                Add(file, dir);
                                continue;
                            }
                        }
                        else if (0 != (
                            File.GetUnixFileMode(file) & (
                            UnixFileMode.UserExecute |
                            UnixFileMode.GroupExecute |
                            UnixFileMode.OtherExecute)))
                        {
                            Add(file, dir);
                            continue;
                        }
                    }
                }
            }
            catch { }
        }
    }

    private void Add(string key, string value)
    {
        var fileName = Path.GetFileName(key);

        if (map != null)
        {
            if (map.ContainsKey(fileName))
                map[fileName].Add(value);
            else map[fileName] = [value];
        }
    }
}