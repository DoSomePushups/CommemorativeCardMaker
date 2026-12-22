namespace Infrastructure;

public sealed class LibraryStorageException(string filePath, Exception inner)
    : Exception($"Library file '{filePath}' is unavailable or corrupted", inner);