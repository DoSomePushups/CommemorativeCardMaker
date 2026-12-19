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
}