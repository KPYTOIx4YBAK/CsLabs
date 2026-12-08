using System;

public class Program
{
    public static string CheckConfiguration(int players, int memoryGb, bool isPublic, bool hasPassword)
    {
        if (players <= 0)
            return "Запуск невозможен: количество игроков должно быть больше нуля.";

        if (memoryGb < 2)
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";

        if (isPublic && hasPassword)
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";

        if (players > 100 && memoryGb < 8)
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";

        return "Сервер готов к запуску.";
    }

    public static void Main()
    {
        Console.WriteLine("Введите количество игроков:");
        int players = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите объём оперативной памяти (ГБ):");
        int memoryGb = int.Parse(Console.ReadLine());

        Console.WriteLine("Сервер публичный? (true/false):");
        bool isPublic = bool.Parse(Console.ReadLine());

        Console.WriteLine("Установлен пароль? (true/false):");
        bool hasPassword = bool.Parse(Console.ReadLine());

        Console.WriteLine(CheckConfiguration(players, memoryGb, isPublic, hasPassword));
    }
}