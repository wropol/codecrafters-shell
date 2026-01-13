namespace Codecrafters.Shell;

internal class ShellService(IUserInterface userInterface,
    ICommandFactory commandFactory) : IShellService
{
    public void Run()
    {
        var shouldQuit = false;
        while (!shouldQuit)
        {
            var input = userInterface.ReadValue("$ ");
            var command = commandFactory.GetCommand(input);
            if (command is null)
                userInterface.WriteMessage($"{input.Trim()}: command not found");
            else shouldQuit = command.RunCommand();
        }
    }
}