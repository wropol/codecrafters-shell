using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class HistoryCommand(IUserInterface ui, IHistoryService history) : BaseCommand
{
    protected override string[] CommandStrings => ["history"];

    internal override void InternalCommand()
    {
        if (parameters.Length < 1)
            ui.WriteMessage(history.ShowCommands(), stdout);
        else if (parameters.Length > 1)
        {
            if (2 == parameters.Length)
            {
                if ("-r" == parameters[0])
                {
                    try
                    {
                        string? cmd;
                        using var sr = new StreamReader(parameters[1]);
                        while (!string.IsNullOrEmpty(cmd = sr.ReadLine()))
                            history.AddCommand(cmd);
                    }
                    catch (DirectoryNotFoundException)
                    {
                        ui.WriteError($"{command}: directory not found", stderr);
                    }
                    catch (FileNotFoundException)
                    {
                        ui.WriteError($"{command}: {parameters[1]}: file not found", stderr);
                    }
                }
                else if ("-w" == parameters[0])
                {
                    using var sw = new StreamWriter(parameters[1]);
                    foreach (var cmd in history.Commands)
                        sw.WriteLine(cmd);
                }
                else if ("-a" == parameters[0])
                {
                    using var sw = new StreamWriter(parameters[1], true);
                    foreach (var cmd in history.InMemoryCommands)
                        sw.WriteLine(cmd);
                }
                else ui.WriteError($"{command}: {parameters[0]}: bad argument", stderr);
            }
            else ui.WriteError($"{command}: too many arguments", stderr);
        }
        else if (int.TryParse(parameters?[0], out var count))
            ui.WriteMessage(history.ShowCommands(count), stdout);
        else ui.WriteError($"{command}: {parameters?[0]}: numeric argument required", stderr);
    }
}