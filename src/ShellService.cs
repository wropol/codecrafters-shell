namespace codecrafters.shell
{
    internal class ShellService(IUserInterface userInterface,
        ICommandFactory commandFactory) : IShellService
    {
        public void Run()
        {
            var shouldQuit = false;
            while (!shouldQuit)
            {
                var input = userInterface.ReadValue("$ ").ToLower();
                var command = commandFactory.GetCommand(input);
                (var wasSuccessful, shouldQuit) = command.RunCommand();
                if (!wasSuccessful)
                    userInterface.WriteMessage($"{input}: command not found");
            }
        }
    }
}