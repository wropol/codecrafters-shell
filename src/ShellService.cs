using Codecrafters.Shell.Singleton;

namespace Codecrafters.Shell;

internal class ShellService(IUserInterface ui,
    ICommandFactory factory, IHistoryService history) : IShellService
{
    public void Run()
    {
        bool terminate = false;
        while (!terminate)
        {
            string input = ui.ReadValue("$ ");
            if (!string.IsNullOrWhiteSpace(input))
            {
                history.AddCommand(input);
                var cmd = factory.GetCommand(input) ?? throw new ExternalCommandException();
                terminate = cmd.RunCommand();
                cmd.Dispose();
            }
        }
    }
}