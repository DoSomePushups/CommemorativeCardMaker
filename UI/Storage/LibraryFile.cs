namespace UI;

public static class LibraryFile
{
    private const string FileName = "library.json";

    public static string GetPath() => Path.Combine(FileSystem.AppDataDirectory, FileName);

    public static async Task EnsureCreatedAsync()
    {
        var path = GetPath();
        if (File.Exists(path))
            return;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var source = await FileSystem.OpenAppPackageFileAsync(FileName);
        await using var target = File.Create(path);
        await source.CopyToAsync(target);
    }
}
