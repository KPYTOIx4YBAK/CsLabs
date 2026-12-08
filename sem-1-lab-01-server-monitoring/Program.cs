using System;

namespace ServerMonitoring
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- Мониторинг игрового сервера ---");

            Console.Write("Название сервера: ");
            string name = Console.ReadLine() ?? "Без имени";

            Console.Write("Максимум игроков: ");
            int maxPlayers = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Текущий онлайн: ");
            int online = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Всего ОЗУ на хостинге (ГБ): ");
            double maxRam = double.Parse(Console.ReadLine() ?? "0.0");

            Console.Write("Занято ОЗУ сервером (ГБ): ");
            double usedRam = double.Parse(Console.ReadLine() ?? "0.0");

            Console.Write("Текущий пинг (мс): ");
            int ping = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Это тестовый запуск? (true/false): ");
            bool isTest = bool.Parse(Console.ReadLine() ?? "false");

            double onlinePercent = ((double)online / maxPlayers) * 100;
            double freeRam = maxRam - usedRam;

            bool isOverloaded = (onlinePercent > 90.0) || (ping > 150);
            bool isRamLow = (freeRam < 2.0) && (isTest == false);
            bool isOk = (isOverloaded == false) && (isRamLow == false);

            Console.WriteLine("\n=== ОТЧЕТ ДЛЯ АДМИНА ===");
            Console.WriteLine("Сервер: " + name);
            Console.WriteLine("Загрузка слотов: " + onlinePercent + "%");
            Console.WriteLine("Свободная память: " + freeRam + " ГБ");
            Console.WriteLine("Проблемы с нагрузкой или пингом: " + isOverloaded);
            Console.WriteLine("Критический дефицит памяти: " + isRamLow);
            Console.WriteLine("Можно запускать игроков: " + isOk);
            Console.WriteLine("========================");

            Console.ReadLine();
        }
    }
}