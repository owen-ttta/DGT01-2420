namespace InventoryApi.Models;

public sealed record AttachmentActor(int UserId, bool IsAdmin);
public sealed record AttachmentUploadInput(string FileName, long Length, Stream Content);
public sealed record AttachmentResponse(
    int Id, int ProductId, int? UploadedByUserId,
    string OriginalName, string ContentType, long SizeBytes, DateTime CreatedAtUtc);
public sealed record AttachmentDownload(Stream Content, string ContentType, string FileName);

public enum AttachmentServiceStatus
{
    Success, ProductNotFound, AttachmentNotFound, Forbidden, InvalidFile, StorageMissing
}

public sealed record AttachmentOperationResult<T>(
    AttachmentServiceStatus Status, T? Value = default, string? ErrorMessage = null)
{
    public static AttachmentOperationResult<T> Ok(T value) => new(AttachmentServiceStatus.Success, value);
    public static AttachmentOperationResult<T> Fail(AttachmentServiceStatus status, string? msg = null) => new(status, default, msg);
}
