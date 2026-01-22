using Codecrafters.Shell.Singleton;
using System.Diagnostics;

namespace Codecrafters.Shell;

internal class ExternalCommand(IUserInterface ui, IPathService files) : BaseCommand, IExternalCommand
{
    public override bool IsCommandFor(string input) => true;
    protected override string[] CommandStrings => [];

    internal override void InternalCommand()
    {
        if (string.IsNullOrEmpty(command))
            return;

        var path = files.Find(command);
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
}
