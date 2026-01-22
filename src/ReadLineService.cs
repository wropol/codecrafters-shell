using Codecrafters.Shell.Singleton;
using System.Text;

namespace Codecrafters.Shell;

internal class ReadLineService(IHistoryService history, IPathService files) : IReadLineService
{
    public string Read(List<string> autoCompleteCommands)
    {
        int top = Console.CursorTop;
        int left = Console.CursorLeft;

        string[] historyCommands = [.. history.Commands];
        int historyCommandIndex = historyCommands.Length;

        var sb = new StringBuilder();
        string backup = string.Empty;

        bool secondTab = false;

        while (true)
        {
            var k = Console.ReadKey(true);
            if (k.Key != ConsoleKey.Tab)
                secondTab = false;

            if (k.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return sb.ToString();
            }
            else if (k.Key == ConsoleKey.Backspace)
            {
                if (sb.Length > 0)
                {
                    Console.SetCursorPosition(left + --sb.Length, top);
                    Console.Write(" ");
                    Console.SetCursorPosition(left + sb.Length, top);
                }
            }
            else if (k.Key == ConsoleKey.Tab)
            {
                int index = 0;
                string candidate = sb.ToString();
                for (int i = (sb.Length - 1); i >= 0; i--)
                {
                    if (sb[i] == ' ')
                    {
                        index = i + 1;
                        candidate = sb.ToString()[index..];
                        break;
                    }
                }
                if (candidate != "")
                {
                    string? command = autoCompleteCommands
                        .FirstOrDefault(cmd => cmd.StartsWith(candidate));

                    bool ring = false;

                    if (command is null)
                    {
                        var commands = files.Filter(candidate).ToArray();
                        if (commands.Length == 1)
                            command = commands[0] + ' ';
                        else if (commands.Length > 1)
                        {
                            var prefix = GetLongestCommonPrefix(candidate, commands);
                            if (!prefix.Equals(candidate))
                            {
                                command = prefix;
                                ring = true;
                            }
                            else if (secondTab)
                            {
                                Console.WriteLine();
                                Console.WriteLine(string.Join("  ", commands.Order()));
                                Console.Write("$ ");
                                command = candidate;
                                top = Console.CursorTop;
                            }
                            else secondTab = true;
                        }
                    }

                    if (command != null)
                    {
                        sb.Length = index;
                        sb.Append(command);
                        top = Math.Min(Console.WindowTop + Console.WindowHeight - 1, top);
                        Console.SetCursorPosition(left, top);
                        Console.Write(sb.ToString());
                        if (!ring) continue;
                    }
                }
                Console.Write((char)7);
            }
            else if (k.Key == ConsoleKey.UpArrow)
            {
                if (historyCommandIndex > 0)
                {
                    if (historyCommands.Length == historyCommandIndex)
                        backup = sb.ToString();
                    int cursorPosition = Console.CursorLeft;
                    var historyCommand = historyCommands[--historyCommandIndex];
                    if (cursorPosition - historyCommand.Length > left)
                    {
                        Console.SetCursorPosition(left + historyCommand.Length, top);
                        Console.Write("".PadLeft(cursorPosition - historyCommand.Length - left));
                    }
                    Console.SetCursorPosition(left, top);
                    Console.Write(historyCommand);
                    sb = new(historyCommand);
                }
            }
            else if (k.Key == ConsoleKey.DownArrow)
            {
                if (historyCommandIndex < historyCommands.Length)
                {
                    int cursorPosition = Console.CursorLeft;
                    string historyCommand =
                        ++historyCommandIndex == historyCommands.Length ? backup :
                        historyCommands[historyCommandIndex];
                    if (cursorPosition - historyCommand.Length > left)
                    {
                        Console.SetCursorPosition(left + historyCommand.Length, top);
                        Console.Write("".PadLeft(cursorPosition - historyCommand.Length - left));
                    }
                    Console.SetCursorPosition(left, top);
                    Console.Write(historyCommand);
                    sb = new(historyCommand);
                }
            }
            else if (k.KeyChar != '\0')
            {
                sb.Append(k.KeyChar);
                Console.SetCursorPosition(left + sb.Length - 1, top);
                Console.Write(k.KeyChar);
            }
        }
    }

    private string GetLongestCommonPrefix(string input, string[] files)
    {
        string prefix = input;
        for (int i = input.Length; i < files[0].Length; i++)
        {
            foreach (string file in files.Skip(1))
            {
                if (files.Select(f => f[i]).Any(c => c != files[0][i]))
                    return prefix;
            }
            prefix += files[0][i];
        }
        return prefix;
    }
}