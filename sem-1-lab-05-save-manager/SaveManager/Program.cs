using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("file")]
    public string FileName { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }
}

public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; }

    [JsonProperty("map")]
    public string Map { get; set; }

    [JsonProperty("position")]
    public Position Position { get; set; }

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        string indexPath = "index.json";
        string savesDir = "saves";
        string backupsDir = "backups";

        Directory.CreateDirectory(savesDir);
        Directory.CreateDirectory(backupsDir);

        List<SaveEntry> entries = LoadIndex(indexPath);
        if (entries == null)
        {
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные персонажа");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выйти");
            Console.Write("Выберите пункт меню: ");

            string choice = Console.ReadLine();

            if (choice == "7")
            {
                break;
            }
            else if (choice == "1")
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    Console.WriteLine($"{entries[i].Name} ({entries[i].FileName}) — {entries[i].UpdatedAt:yyyy-MM-ddTHH:mm:ss}");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Введите имя сохранения: ");
                SaveEntry entry = FindByName(entries, Console.ReadLine());
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено.");
                    continue;
                }

                SaveData save = LoadSave(savesDir, entry);
                if (save != null)
                {
                    PrintSave(entry, save);
                }
            }
            else if (choice == "3")
            {
                Console.Write("Введите имя сохранения: ");
                SaveEntry entry = FindByName(entries, Console.ReadLine());
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено.");
                    continue;
                }

                EditSave(indexPath, savesDir, entries, entry);
            }
            else if (choice == "4")
            {
                Console.Write("Введите имя сохранения: ");
                SaveEntry entry = FindByName(entries, Console.ReadLine());
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено.");
                    continue;
                }

                CreateBackup(savesDir, backupsDir, entry);
            }
            else if (choice == "5")
            {
                Console.Write("Введите имя сохранения: ");
                SaveEntry entry = FindByName(entries, Console.ReadLine());
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено.");
                    continue;
                }

                RestoreBackup(savesDir, backupsDir, entry);
            }
            else if (choice == "6")
            {
                Console.Write("Введите имя сохранения: ");
                SaveEntry entry = FindByName(entries, Console.ReadLine());
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено.");
                    continue;
                }

                DeleteSave(savesDir, indexPath, entries, entry);
            }
            else
            {
                Console.WriteLine("Неверный пункт меню.");
            }
        }
    }

    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Файл индекса не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath, Encoding.UTF8);
            List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            if (entries == null)
            {
                Console.WriteLine("Ошибка чтения индекса.");
                return null;
            }
            return entries;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при чтении index.json: " + ex.Message);
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сохранения не найден: " + path);
            return null;
        }

        try
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            SaveData save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null)
            {
                Console.WriteLine("Некорректный формат файла сохранения.");
                return null;
            }
            return save;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при чтении сохранения: " + ex.Message);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("Сохранение: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        if (save.Position != null)
        {
            Console.WriteLine($"Координаты: ({save.Position.X}, {save.Position.Y})");
        }
        Console.WriteLine("Здоровье: " + save.Health);

        if (save.Inventory != null && save.Inventory.Count > 0)
        {
            Console.WriteLine("Инвентарь: " + string.Join(", ", save.Inventory));
        }
        else
        {
            Console.WriteLine("Инвентарь: пусто");
        }
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        if (entries == null || name == null)
        {
            return null;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return entries[i];
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json, new UTF8Encoding(false));
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.Formatting = Formatting.Indented;
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        string json = JsonConvert.SerializeObject(entries, settings);
        File.WriteAllText(indexPath, json, new UTF8Encoding(false));
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(backupsDirectory);
        string sourcePath = Path.Combine(savesDirectory, entry.FileName);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);

        if (!File.Exists(sourcePath))
        {
            Console.WriteLine("Файл сохранения не найден.");
            return;
        }

        File.Copy(sourcePath, backupPath, true);
        Console.WriteLine("Резервная копия создана.");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(savesDirectory);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        string targetPath = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(backupPath))
        {
            Console.WriteLine("Резервная копия не найдена.");
            return;
        }

        File.Copy(backupPath, targetPath, true);
        Console.WriteLine("Сохранение восстановлено из копии.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            Console.WriteLine("Файл сохранения отсутствует на диске.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
    }

    private static void EditSave(string indexPath, string savesDir, List<SaveEntry> entries, SaveEntry entry)
    {
        SaveData save = LoadSave(savesDir, entry);
        if (save == null)
        {
            return;
        }

        Console.Write($"Новая карта (текущая {save.Map}, Enter — пропустить): ");
        string newMap = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newMap))
        {
            save.Map = newMap;
        }

        if (save.Position == null)
        {
            save.Position = new Position();
        }

        Console.Write($"Новая координата X (текущая {save.Position.X}, Enter — пропустить): ");
        string newX = Console.ReadLine();
        if (int.TryParse(newX, out int x))
        {
            save.Position.X = x;
        }

        Console.Write($"Новая координата Y (текущая {save.Position.Y}, Enter — пропустить): ");
        string newY = Console.ReadLine();
        if (int.TryParse(newY, out int y))
        {
            save.Position.Y = y;
        }

        Console.Write($"Новое здоровье (текущее {save.Health}, Enter — пропустить): ");
        string newHealth = Console.ReadLine();
        if (int.TryParse(newHealth, out int hp))
        {
            save.Health = hp;
        }

        Console.Write("Новый инвентарь через запятую (Enter — пропустить): ");
        string newInv = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newInv))
        {
            string[] items = newInv.Split(',');
            save.Inventory = new List<string>();
            for (int i = 0; i < items.Length; i++)
            {
                string trimmed = items[i].Trim();
                if (trimmed != "")
                {
                    save.Inventory.Add(trimmed);
                }
            }
        }

        SaveGame(savesDir, entry, save);
        entry.UpdatedAt = DateTime.Now;
        SaveIndex(indexPath, entries);
        Console.WriteLine("Сохранение обновлено.");
    }
}
