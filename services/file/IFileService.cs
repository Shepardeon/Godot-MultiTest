namespace MultiTest.services.file;

/// <summary>
/// Différentes stratégies de résolution de conflits quand un fichier existe
/// déjà à l'endroit où il doit être écrit
/// </summary>
public enum FileConflictStrategy
{
    /// <summary>
    /// Le fichier à écrire est ignoré
    /// </summary>
    Skip = 0,

    /// <summary>
    /// Le fichier existant est écrasé
    /// </summary>
    Override,

    /// <summary>
    /// Les deux fichiers sont mergés :
    /// Les valeurs présentes dans le nouveau fichier remplacent les anciennes
    /// valeurs du fichier existant
    /// </summary>
    Merge,
}

public interface IFileService
{
    /// <summary>
    /// Serializes and save an object to a file relative to the "user://" directory
    /// </summary>
    /// <typeparam name="T">Object type to serialize</typeparam>
    /// <param name="filePath">Relative path to the "user://" directory</param>
    /// <param name="data">The object to be serialized</param>
    /// <param name="conflictStrategy">Optional - Strategy to apply when the file already exists</param>
    /// <returns>True if the file was written and false otherwise</returns>
    public bool SaveToFile<T>(string filePath, T data, FileConflictStrategy conflictStrategy = FileConflictStrategy.Skip) where T : class;

    /// <summary>
    /// Reads a file and deserializes its content into a C# object
    /// </summary>
    /// <typeparam name="T">Object type to deserialize to</typeparam>
    /// <param name="filePath">Relative path to the "user://" directory</param>
    /// <returns>The object read or null in case it was not read</returns>
    public T? ReadFromFile<T>(string filePath) where T : class;

    /// <summary>
    /// Tries to read a file and deserialize its content into a C# object
    /// </summary>
    /// <typeparam name="T">Object type to deserialize to</typeparam>
    /// <param name="filePath">Relative path to the "user://" directory</param>
    /// <param name="data">The deserialized object if the file could be read</param>
    /// <returns>True if the file could be read and false otherwise</returns>
    public bool TryReadFromFile<T>(string filePath, out T? data) where T : class;
}
