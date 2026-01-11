namespace codecrafters.shell
{
    internal class CommandFactory(IUserInterface userInterface) : ICommandFactory
    {
        public BaseCommand GetCommand(string input)
        {
            string args = string.Empty;
            var cmd = input.Trim();
            var cmdLen = cmd.IndexOf(' ');
            
            if (cmdLen > 0)
            {
                args = cmd[cmdLen..].TrimStart();
                cmd = cmd[..cmdLen];
            }
            
            return cmd.ToLower() switch
            {
                "echo" => new EchoCommand(userInterface, args),
                "exit" => new ExitCommand(),
                _ => new UnknownCommand()
            };
        }
    }
}
