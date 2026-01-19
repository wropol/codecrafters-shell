using System.Text;

namespace Codecrafters.Shell.Singleton;

internal class HistoryService : IHistoryService
{
    private readonly List<string> commands = [];
    public IEnumerable<string> Commands => commands;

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
        return sb.Remove(sb.Length - 1, 1).ToString();
    }
}
