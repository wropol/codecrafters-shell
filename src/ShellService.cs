namespace Codecrafters.Shell;

internal class ShellService(IUserInterface ui, ICommandFactory factory) : IShellService
{
    public void Run()
    {
        while (!(factory.GetCommand(
                    ui.ReadValue("$ ")) ?? throw new ExternalCommandException())
                .RunCommand()) { }
    }
}