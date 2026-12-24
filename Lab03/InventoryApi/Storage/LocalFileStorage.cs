namespace InventoryApi.Storage;

public sealed class LocalFileStorage(
    IConfiguration configuration, IHostEnvironment environment) : IFileStorage
{
    private readonly string _rootPath = ResolveRootPath(configuration, environment);

    public async Task SaveAsync(string key, Stream data,
        CancellationToken cancellationToken = default)
    {
        var fullPath = GetSafeFullPath(key);
        Directory.CreateDirectory(_rootPath);

        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await data.CopyToAsync(fileStream, cancellationToken);
    }

    public Task<Stream?> OpenReadAsync(string key,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = GetSafeFullPath(key);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        try
        {
            Stream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 81920,
                useAsync: true);

            return Task.FromResult<Stream?>(stream);
        }
        catch (FileNotFoundException)
        {
            return Task.FromResult<Stream?>(null);
        }
        catch (DirectoryNotFoundException)
        {
            return Task.FromResult<Stream?>(null);
        }
    }

    public Task DeleteIfExistsAsync(string key,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = GetSafeFullPath(key);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    // ตัวช่วยตรวจขอบเขตโฟลเดอร์ ใช้กับทุกเมธอดด้านบน
    private string GetSafeFullPath(string key)
    {
        var safeKey = Path.GetFileName(key);
        if (string.IsNullOrWhiteSpace(safeKey) || safeKey != key)
            throw new ArgumentException("Invalid storage key.", nameof(key));

        var combined = Path.GetFullPath(Path.Combine(_rootPath, safeKey));
        var rootWithSep = _rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? _rootPath : _rootPath + Path.DirectorySeparatorChar;
        if (!combined.StartsWith(rootWithSep, StringComparison.Ordinal))
            throw new ArgumentException("Storage key escaped the root directory.", nameof(key));
        return combined;
    }

    private static string ResolveRootPath(IConfiguration configuration, IHostEnvironment environment)
    {
        var raw = configuration["FileStorage:RootPath"];
        var target = string.IsNullOrWhiteSpace(raw) ? "../InventoryUploads" : raw;
        return Path.IsPathRooted(target)
            ? Path.GetFullPath(target)
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, target));
    }
}
