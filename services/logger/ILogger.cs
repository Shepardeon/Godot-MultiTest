using System;

namespace MultiTest.services.logger;

public interface ILogger
{
    LogLevel EnabledLevels { get; set; }

    /// <summary>
    /// Logs a LogMessage depending on the logger implementation
    /// </summary>
    /// <param name="logMessage">The message to be logged</param>
    public void Log(LogMessage logMessage);

    /// <summary>
    /// Helper function to log a debug message
    /// </summary>
    /// <param name="message">Message to log</param>
    /// <param name="innerException">Eventual exception to log with the message</param>
    public void LogDebug(string message, Exception? innerException = null);

    /// <summary>
    /// Helper function to log an information message
    /// </summary>
    /// <param name="message">Message to log</param>
    /// <param name="innerException">Eventual exception to log with the message</param>
    public void LogInformation(string message, Exception? innerException = null);

    /// <summary>
    /// Helper function to log a warning message
    /// </summary>
    /// <param name="message">Message to log</param>
    /// <param name="innerException">Eventual exception to log with the message</param>
    public void LogWarning(string message, Exception? innerException = null);

    /// <summary>
    /// Helper function to log an error message
    /// </summary>
    /// <param name="message">Message to log</param>
    /// <param name="innerException">Eventual exception to log with the message</param>
    public void LogError(string message, Exception? innerException = null);
}
