using System;
using Godot;

namespace MultiTest.services.logger;

public class GodotLogger : ILogger
{
    public LogLevel EnabledLevels { get; set; } = LogLevel.All;

    public void Log(LogMessage logMessage)
    {
        if (!EnabledLevels.HasFlag(logMessage.Level)) return;

        var color = logMessage.Level switch
        {
            LogLevel.Debug => Colors.Gray,
            LogLevel.Information => Colors.White,
            LogLevel.Warning => Colors.Yellow,
            LogLevel.Error => Colors.Red,
            _ => Colors.White
        };

        GD.PrintRich($"[color=#{color.ToHtml(false)}]{logMessage}[/color]");

        if (logMessage.Level == LogLevel.Warning)
        {
            GD.PushWarning(logMessage.ToString());
        }
        else if (logMessage.Level == LogLevel.Error)
        {
            GD.PushError(logMessage.ToString());
        }
    }

    public void LogDebug(string message, Exception? innerException = null)
    {
        Log(new LogMessage
        {
            Level = LogLevel.Debug,
            Message = message,
            InnerException = innerException,
        });
    }

    public void LogError(string message, Exception? innerException = null)
    {
        Log(new LogMessage
        {
            Level = LogLevel.Error,
            Message = message,
            InnerException = innerException,
        });
    }

    public void LogInformation(string message, Exception? innerException = null)
    {
        Log(new LogMessage
        {
            Level = LogLevel.Information,
            Message = message,
            InnerException = innerException,
        });
    }

    public void LogWarning(string message, Exception? innerException = null)
    {
        Log(new LogMessage
        {
            Level = LogLevel.Warning,
            Message = message,
            InnerException = innerException,
        });
    }
}
