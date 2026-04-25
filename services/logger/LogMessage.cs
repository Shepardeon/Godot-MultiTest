using System;

namespace MultiTest.services.logger;


/// <summary>
/// Représente le niveau de notification activé pour le logger
/// </summary>
[Flags]
public enum LogLevel
{
    Debug = 1 << 0,
    Information = 1 << 1,
    Warning = 1 << 2,
    Error = 1 << 3,
    All = Debug | Information | Warning | Error
}

/// <summary>
/// Représente un message de log qui peut être affiché ou non
/// </summary>
public class LogMessage
{
    /// <summary>
    /// Niveau associé au message de log
    /// </summary>
    public required LogLevel Level { get; set; }

    /// <summary>
    /// Message associé au log
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// Exception pouvant être associé au message
    /// </summary>
    public Exception? InnerException { get; set; }

    public override string ToString()
    {
        return InnerException != null
            ? $"[{DateTime.Now:s}] [{Level}] {Message}\nException: {InnerException}"
            : $"[{DateTime.Now:s}] [{Level}] {Message}";
    }
}
