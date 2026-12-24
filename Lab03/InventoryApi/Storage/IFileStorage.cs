namespace InventoryApi.Storage;

public interface IFileStorage
{
    Task SaveAsync(string key, Stream data, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string key, CancellationToken cancellationToken = default);
    Task DeleteIfExistsAsync(string key, CancellationToken cancellationToken = default);
}
