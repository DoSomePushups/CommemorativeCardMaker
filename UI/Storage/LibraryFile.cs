namespace UI;

public static class LibraryFile
{
    private const string FileName = "library.json";

    public static string GetPath() => Path.Combine(FileSystem.AppDataDirectory, FileName);
}
