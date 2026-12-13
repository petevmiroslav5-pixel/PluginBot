namespace PluginBot.Exceptions;

/// <summary>
/// Проблем при запис/четене на файла с данни.
/// „Опакова“ техническите грешки (IOException, JsonException) в понятно съобщение,
/// като пази оригиналната грешка в InnerException.
/// </summary>
public class StorageException : Exception
{
    public StorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
