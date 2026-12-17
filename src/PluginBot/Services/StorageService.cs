using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using PluginBot.Exceptions;
using PluginBot.Models;

namespace PluginBot.Services;

/// <summary>Записва и зарежда данните на бота в JSON файл.</summary>
public class StorageService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                                   // красиво форматиран файл
        Converters = { new JsonStringEnumConverter() },         // "User" вместо 0
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // кирилицата остава четима
    };

    public StorageService(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Трябва път до файл.", nameof(filePath));

        FilePath = filePath;
    }

    public string FilePath { get; }

    public bool HasSavedData => File.Exists(FilePath);

    public void Save(BotData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        try
        {
            string? directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(FilePath, JsonSerializer.Serialize(data, Options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"Не успях да запиша „{FilePath}“.", ex);
        }
    }

    public BotData Load() => LoadFrom(FilePath);

    /// <summary>Зарежда от произволен файл (използва се и за примерните данни).</summary>
    public BotData LoadFrom(string path)
    {
        if (!File.Exists(path))
            return new BotData();

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<BotData>(json, Options) ?? new BotData();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new StorageException($"Файлът „{path}“ е повреден и не може да се прочете.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"Нямам достъп до „{path}“.", ex);
        }
    }
}
