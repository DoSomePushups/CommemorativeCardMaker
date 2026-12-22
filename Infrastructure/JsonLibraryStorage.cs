using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Infrastructure;

public sealed class JsonLibraryStorage(string filePath)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<LibraryDto> LoadAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (!File.Exists(filePath))
                return LibraryDto.Empty;

            await using var stream = File.OpenRead(filePath);
            return await JsonSerializer.DeserializeAsync<LibraryDto>(stream, Options, ct)
                   ?? LibraryDto.Empty;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new LibraryStorageException(filePath, exception);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(LibraryDto library, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var tempPath = filePath + ".tmp";
            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, library, Options, ct);
            }

            File.Move(tempPath, filePath, overwrite: true);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new LibraryStorageException(filePath, exception);
        }
        finally
        {
            _lock.Release();
        }
    }
}