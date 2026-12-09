using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    public static void Main(string[] args)
    {
        if (File.Exists("event_server.log"))
        {
            string[] lines = File.ReadAllLines("event_server.log");
            LogEntry[] entries = ParseLog(lines);
            Console.WriteLine(GetServerStatus(entries));
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        if (lines == null)
        {
            return Array.Empty<LogEntry>();
        }

        LogEntry[] entries = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            entries[i] = ParseLine(lines[i]);
        }

        return entries;
    }

    private static LogEntry ParseLine(string line)
    {
        int firstOpen = line.IndexOf('[');
        int firstClose = line.IndexOf(']', firstOpen);
        int secondOpen = line.IndexOf('[', firstClose);
        int secondClose = line.IndexOf(']', secondOpen);

        return new LogEntry
        {
            Timestamp = DateTime.ParseExact(line.Substring(0, 23), "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
            Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1),
            Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1),
            Message = line.Substring(secondClose + 2)
        };
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entries[i].Level == "Error")
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        string[] lines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry e = entries[i];
            lines[i] = $"{e.Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{e.Level}][{e.Category}] {e.Message}";
        }

        File.WriteAllLines(path, lines);
    }
}
