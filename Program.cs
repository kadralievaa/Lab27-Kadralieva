using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

string dataDirectory = "data";
string damagedPath = Path.Combine(dataDirectory, "damaged-example.json");

Directory.CreateDirectory(dataDirectory);

try
{
    Dictionary<string, int> loaded = LoadResults(damagedPath);
    Console.WriteLine($"Загружено записей: {loaded.Count}");
}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: журнал не изменён");
    return;
}
catch (InvalidDataException)
{
    Console.WriteLine("Недопустимые данные журнала: проверьте имена и диапазон 0–100");
    return;
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
    return;
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
    return;
}

void SaveResults(string path, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string path)
{
    string json = File.ReadAllText(path, Encoding.UTF8);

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