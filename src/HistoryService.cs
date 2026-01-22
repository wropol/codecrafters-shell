using System.Text;

namespace Codecrafters.Shell.Singleton;

internal class HistoryService : IHistoryService
{
    private int appendedCount;
    private readonly List<string> commands = [];

    public HistoryService()
    {
        var filePath = Environment.GetEnvironmentVariable("HISTFILE");
        if (filePath != null)
        {
            try
            {
                string? cmd;
                using var sr = new StreamReader(filePath);
                while (!string.IsNullOrEmpty(cmd = sr.ReadLine()))
                    AddCommand(cmd);
                appendedCount = commands.Count;
            }
            catch (DirectoryNotFoundException) { }
            catch (FileNotFoundException) { }
        }
    }

    public IEnumerable<string> Commands => commands;
    public IEnumerable<string> InMemoryCommands
    {
        get
        {
            (int count, appendedCount) = (appendedCount, commands.Count);
            return commands.Skip(count);
        }
    }

    public void AddCommand(string input) => commands.Add(input);
    public string ShowCommands(int? count)
    {
        StringBuilder sb = new();
        int start = count is null ? 0 : Math.Max(0, commands.Count - count.Value);
        for (int i = start; i < commands.Count; i++)
        {
            sb.Append($"{i + 1}  ".PadLeft(7));
            sb.AppendLine(commands[i]);
        }
        sb.Length--;
        return sb.ToString();
    }
}