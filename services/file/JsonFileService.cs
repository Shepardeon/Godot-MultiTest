using System.Text.Json;
using Godot;
using MultiTest.scripts.extensions;

namespace MultiTest.services.file;

public class JsonFileService : IFileService
{
    public bool SaveToFile<T>(string filePath, T data, FileConflictStrategy conflictStrategy = FileConflictStrategy.Skip) where T : class
    {
        var path = $"user://{filePath}";

        if (FileAccess.FileExists(path))
        {
            switch (conflictStrategy)
            {
                case FileConflictStrategy.Skip:
                    return false;
                case FileConflictStrategy.Override:
                    return OverrideFile(path, data);
                case FileConflictStrategy.Merge:
                    return MergeFile(path, data);
            }
        }

        return OverrideFile(path, data);
    }

    public T? ReadFromFile<T>(string filePath) where T : class
    {
        using var file = FileAccess.Open($"user://{filePath}", FileAccess.ModeFlags.Read);
        return JsonSerializer.Deserialize<T>(file.GetAsText());
    }

    public bool TryReadFromFile<T>(string filePath, out T? data) where T : class
    {
        if (!FileAccess.FileExists($"user://{filePath}"))
        {
            data = null;
            return false;
        }

        using var file = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
        data = JsonSerializer.Deserialize<T>(file.GetAsText());

        return data != null;
    }

    private static bool OverrideFile<T>(string filePath, T data) where T : class
    {
        using var file = FileAccess.Open(filePath, FileAccess.ModeFlags.Write);
        var serialized = JsonSerializer.Serialize(data);

        return file.StoreString(serialized);
    }

    private static bool MergeFile<T>(string filePath, T data) where T : class
    {
        using var file = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
        var oldData = JsonSerializer.Deserialize<T>(file.GetAsText());
        oldData?.MergeWith(data);

        return OverrideFile(filePath, oldData ?? data);
    }
}
