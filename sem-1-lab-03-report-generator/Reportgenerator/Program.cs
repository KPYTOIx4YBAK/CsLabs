using System;
using System.IO;

namespace sem_1_lab_03_report_generator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (File.Exists("event_server.log"))
            {
                string[] lines = File.ReadAllLines("event_server.log");
                Console.WriteLine(BuildReport(lines));
            }
        }

        public static string BuildReport(string[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                return string.Empty;
            }

            string eventName = ExtractTextAfter(lines, "Событие началось: ");
            DateTime eventDate = ExtractDate(lines);
            string winner = ExtractWinner(lines);
            int winnerPoints = ExtractNumber(lines, $"{winner} получили ", " очков события");
            string eventItem = ExtractTextAfter(lines, "получили ивентовый предмет: ");
            
            string runnerUp = ExtractRunnerUp(lines).Replace("ые ", "ых ").Replace("волки", "волков");
            int consolationPoints = ExtractNumber(lines, "утешительную награду: ", " очков");
            
            int warnings = CountMatches(lines, "[Warning]");
            int errors = CountMatches(lines, "[Error]");
            string bestPlayer = ExtractBestPlayer(lines);

            string report =
                $"# Итоги события: {eventName}\n" +
                $"Дата: {eventDate:dd.MM.yyyy}\n" +
                $"Победитель: {winner}\n" +
                $"Очки победителя: {winnerPoints}\n" +
                $"Ивентовый предмет: {eventItem}\n" +
                $"Утешительная награда {runnerUp}: {consolationPoints} очков\n" +
                $"Предупреждений во время события: {warnings}\n" +
                $"Ошибок во время события: {errors}";

            if (!string.IsNullOrEmpty(bestPlayer))
            {
                report += $"\n{bestPlayer}";
            }

            return report;
        }

        private static DateTime ExtractDate(string[] lines)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("Событие началось:"))
                {
                    return DateTime.ParseExact(lines[i].Substring(0, 10), "yyyy-MM-dd", null);
                }
            }

            return DateTime.MinValue;
        }

        private static string ExtractWinner(string[] lines)
        {
            bool isRunning = false;
            const string marker = " объявлены победителями события";

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains(marker))
                {
                    int start = lines[i].LastIndexOf("] ") + 2;
                    int end = lines[i].IndexOf(marker);
                    return lines[i].Substring(start, end - start);
                }
            }

            return string.Empty;
        }

        private static string ExtractRunnerUp(string[] lines)
        {
            bool isRunning = false;
            const string marker = " получили утешительную награду:";

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains(marker))
                {
                    int start = lines[i].LastIndexOf("] ") + 2;
                    int end = lines[i].IndexOf(marker);
                    return lines[i].Substring(start, end - start);
                }
            }

            return string.Empty;
        }

        private static string ExtractTextAfter(string[] lines, string marker)
        {
            bool isRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains(marker))
                {
                    int start = lines[i].IndexOf(marker) + marker.Length;
                    return lines[i].Substring(start).Trim();
                }
            }

            return string.Empty;
        }

        private static int ExtractNumber(string[] lines, string startMarker, string endMarker)
        {
            bool isRunning = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains(startMarker) && lines[i].Contains(endMarker))
                {
                    int start = lines[i].IndexOf(startMarker) + startMarker.Length;
                    int end = lines[i].IndexOf(endMarker, start);
                    return int.Parse(lines[i].Substring(start, end - start));
                }
            }

            return 0;
        }

        private static int CountMatches(string[] lines, string marker)
        {
            bool isRunning = false;
            int count = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains(marker))
                {
                    count++;
                }
            }

            return count;
        }

        private static string ExtractBestPlayer(string[] lines)
        {
            bool isRunning = false;
            string bestPlayer = string.Empty;
            int maxKills = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (IsInsideEvent(lines[i], ref isRunning) && lines[i].Contains("Игрок ") && lines[i].Contains(" победил "))
                {
                    int nameStart = lines[i].IndexOf("Игрок ") + 6;
                    int middle = lines[i].IndexOf(" победил ");
                    int end = lines[i].IndexOf(" врагов");

                    string player = lines[i].Substring(nameStart, middle - nameStart);
                    int kills = int.Parse(lines[i].Substring(middle + 9, end - (middle + 9)));

                    if (kills > maxKills)
                    {
                        maxKills = kills;
                        bestPlayer = player;
                    }
                }
            }

            return maxKills >= 0 ? $"Лучший игрок: {bestPlayer} (побеждено врагов: {maxKills})" : string.Empty;
        }

        private static bool IsInsideEvent(string line, ref bool isRunning)
        {
            if (line.Contains("Событие началось:"))
            {
                isRunning = true;
                return true;
            }

            if (isRunning && line.Contains("Событие \"") && line.Contains("\" закрыто"))
            {
                isRunning = false;
                return true;
            }

            return isRunning;
        }
    }
}
