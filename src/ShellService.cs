namespace Codecrafters.Shell;

internal class ShellService(IUserInterface ui, ICommandFactory factory) : IShellService
{
    public void Run()
    {
        bool terminate = false;
        while (!terminate)
        {
            var cmd = factory.GetCommand(
                ui.ReadValue("$ ")) ?? throw new ExternalCommandException();
            terminate = cmd.RunCommand();
            cmd.Dispose();
        }
    }
}