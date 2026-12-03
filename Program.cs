using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

string dataDirectory = "data";
string path = Path.Combine(dataDirectory, "results.json");

try
{
    Directory.CreateDirectory(dataDirectory);
    Dictionary<string, int> results;

    try
    {
        results = LoadResults(path);
    }
    catch (FileNotFoundException)
    {
        results = new Dictionary<string, int>();
        Console.WriteLine("Файл журнала отсутствует. Создан новый журнал в памяти");
    }

    Console.WriteLine($"Загружено участников: {results.Count}");
    PrintResults(results);

    Console.Write("Введите имя для добавления или обновления: ");
    string targetName = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    int score = ReadScore();

    if (results.ContainsKey(targetName))
    {
        results[targetName] = score;
        Console.WriteLine("Результат обновлён");
    }
    else
    {
        results[targetName] = score;
        Console.WriteLine("Участник добавлен");
    }

    Console.Write("Введите имя для удаления: ");
    string removeName = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (results.Remove(removeName))
    {
        Console.WriteLine("Участник удалён");
    }
    else
    {
        Console.WriteLine("Участник не найден");
    }

    Console.Write("Введите имя для поиска: ");
    string searchName = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (results.TryGetValue(searchName, out int foundScore))
    {
        Console.WriteLine($"Результат: {foundScore}");
    }
    else
    {
        Console.WriteLine("Участник не найден");
    }

    SaveResults(path, results);
    Dictionary<string, int> restored = LoadResults(path);

    Console.WriteLine(">>> Журнал после чтения из файла <<<");
    Console.WriteLine($"Количество участников: {restored.Count}");
    PrintResults(restored);
    Console.WriteLine($"Журнал сохранён: {Path.GetFullPath(path)}");
}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: проверьте содержимое журнала");
}
catch (InvalidDataException)
{
    Console.WriteLine("Недопустимые данные журнала: проверьте имена и диапазон 0–100");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл не найден при повторном чтении журнала");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

int ReadScore()
{
    while (true)
    {
        Console.Write("Введите результат (0–100): ");
        string input = (Console.ReadLine() ?? "").Trim();

        if (int.TryParse(input, out int value) && value >= 0 && value <= 100)
        {
            return value;
        }

        Console.WriteLine("Введите целое число от 0 до 100");
    }
}

void PrintResults(Dictionary<string, int> results)
{
    if (results.Count == 0)
    {
        Console.WriteLine("Журнал пуст");
        return;
    }

    foreach (KeyValuePair<string, int> entry in results)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

void SaveResults(string filePath, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(filePath, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string filePath)
{
    string json = File.ReadAllText(filePath, Encoding.UTF8);

    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");

    foreach (KeyValuePair<string, int> entry in results)
    {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100)
        {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        } 
    }

    return results;
}