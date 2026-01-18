using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Codecrafters.Shell;

internal class ExternalCommand(IUserInterface ui) : BaseCommand, IExternalCommand
{
    public override bool IsCommandFor(string input) => true;
    protected override string[] CommandStrings => [];

    internal override void InternalCommand()
    {
        if (string.IsNullOrEmpty(command))
            return;

        var path = GetFullPath();
        if (path is null)
            ui.WriteError($"{command}: command not found", stderr);
        else Run();
    }

    private void Run()
    {
        try
        {
            using Process process = new();

            process.StartInfo = new()
            {
                FileName = command,
                Arguments = $"\"{string.Join("\" \"", parameters.Select(a => a.Replace("\"", "\\\"")))}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = false
            };

            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                    ui.WriteMessage(e.Data, stdout);
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    ui.WriteError(e.Data, stderr);
            };

            process.Start();

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            process.WaitForExit();

            if (process.ExitCode != 0)
                ui.WriteServiceMessage($"Script completed with exit code: {process.ExitCode}");
        }
        catch (Exception ex)
        {
            ui.WriteServiceMessage($"Error executing PowerShell script: {ex.Message}");
        }
    }

    public string? GetFullPath()
    {
        var env = Environment.GetEnvironmentVariable("PATH");

        if (env != null)
        {
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

            try
            {
                foreach (var dir in env.Split(Path.PathSeparator))
                {
                    if (!Directory.Exists(dir))
                        continue;

                    foreach (var file in Directory.EnumerateFiles(dir, command))
                    {
                        if (isWindows)
                        {
                            var access = new FileInfo(file).GetAccessControl();
                            var rules = access.GetAccessRules(true, true,
                                     typeof(System.Security.Principal.SecurityIdentifier));

                            foreach (FileSystemAccessRule rule in rules)
                            {
                                if (0 != (rule.FileSystemRights & FileSystemRights.ExecuteFile))
                                    return file;
                            }
                        }
                        else if (0 != (
                            File.GetUnixFileMode(file) & (
                            UnixFileMode.UserExecute |
                            UnixFileMode.GroupExecute |
                            UnixFileMode.OtherExecute)))
                            return file;
                    }
                }
            }
            catch { }
        }

        return null;
    }
}
