using System.Diagnostics;

namespace UI;

public static class PhotoFile
{
    private const string FolderName = "photos";

    public static string GetDirectory() => Path.Combine(FileSystem.AppDataDirectory, FolderName);

    public static string GetPath(string? fileName)
        => fileName is null ? string.Empty : Path.Combine(GetDirectory(), fileName);

    public static async Task<string> SaveAsync(Stream source, string originalName)
    {
        var directory = GetDirectory();
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalName)}";

        await using var target = File.Create(Path.Combine(directory, fileName));
        await source.CopyToAsync(target);

        return fileName;
    }

    public static async Task EnsureSeededAsync(string assetName)
    {
        var path = GetPath(assetName);

        if (File.Exists(path))
            return;

        Directory.CreateDirectory(GetDirectory());

        await using var source = await FileSystem.OpenAppPackageFileAsync(assetName);
        await using var target = File.Create(path);
        await source.CopyToAsync(target);
    }

    public static bool Exists(string? fileName)
        => fileName is not null && File.Exists(GetPath(fileName));

    public static void DeleteUnused(IEnumerable<string> usedFileNames)
    {
        var directory = GetDirectory();

        if (!Directory.Exists(directory))
            return;

        var used = usedFileNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var path in Directory.EnumerateFiles(directory))
        {
            if (!used.Contains(Path.GetFileName(path)))
                TryDelete(path);
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"Photo '{path}' is locked and was not deleted.");
        }
    }
}