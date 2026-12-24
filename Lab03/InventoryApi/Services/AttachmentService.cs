using InventoryApi.Data;
using InventoryApi.Models;
using InventoryApi.Storage;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Services;

public sealed class AttachmentService
{
    private const long MaxFileSizeBytes = 2L * 1024 * 1024; // 2 MiB (2,097,152 bytes)
    private const int MaxFileNameLength = 255;
    private const string PngContentType = "image/png";
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly AppDbContext _context;
    private readonly IFileStorage _storage;

    public AttachmentService(AppDbContext context, IFileStorage fileStorage)
    {
        _context = context;
        _storage = fileStorage;
    }

    public async Task<AttachmentOperationResult<AttachmentResponse>> AttachAsync(
        int productId, AttachmentActor actor, AttachmentUploadInput input,
        CancellationToken ct = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, ct);

        if (product is null)
        {
            return AttachmentOperationResult<AttachmentResponse>.Fail(
                AttachmentServiceStatus.ProductNotFound,
                "Product not found.");
        }

        if (!actor.IsAdmin && product.CreatedByUserId != actor.UserId)
        {
            return AttachmentOperationResult<AttachmentResponse>.Fail(
                AttachmentServiceStatus.Forbidden,
                "You do not have permission to attach files to this product.");
        }

        var originalName = Path.GetFileName(input.FileName?.Trim() ?? string.Empty);
        if (string.IsNullOrWhiteSpace(originalName) ||
            originalName.Length > MaxFileNameLength ||
            !originalName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(originalName)))
        {
            return AttachmentOperationResult<AttachmentResponse>.Fail(
                AttachmentServiceStatus.InvalidFile,
                "File name must be a non-empty .png filename up to 255 characters.");
        }

        if (input.Length <= 0 || input.Length > MaxFileSizeBytes)
        {
            return AttachmentOperationResult<AttachmentResponse>.Fail(
                AttachmentServiceStatus.InvalidFile,
                $"File size must be between 1 and {MaxFileSizeBytes} bytes.");
        }

        Stream streamToSave;
        MemoryStream? bufferedStream = null;
        long actualSize;

        try
        {
            if (input.Content.CanSeek)
            {
                input.Content.Position = 0;
                actualSize = input.Content.Length;
                if (actualSize <= 0 || actualSize > MaxFileSizeBytes)
                {
                    return AttachmentOperationResult<AttachmentResponse>.Fail(
                        AttachmentServiceStatus.InvalidFile,
                        $"File size must be between 1 and {MaxFileSizeBytes} bytes.");
                }

                if (!await HasValidPngSignatureAsync(input.Content, ct))
                {
                    return AttachmentOperationResult<AttachmentResponse>.Fail(
                        AttachmentServiceStatus.InvalidFile,
                        "File content does not match the PNG signature.");
                }

                input.Content.Position = 0;
                streamToSave = input.Content;
            }
            else
            {
                bufferedStream = new MemoryStream();
                var buffer = new byte[81920];
                long totalRead = 0;
                int bytesRead;

                while ((bytesRead = await input.Content.ReadAsync(buffer, ct)) > 0)
                {
                    totalRead += bytesRead;
                    if (totalRead > MaxFileSizeBytes)
                    {
                        return AttachmentOperationResult<AttachmentResponse>.Fail(
                            AttachmentServiceStatus.InvalidFile,
                            $"File size must not exceed {MaxFileSizeBytes} bytes.");
                    }

                    await bufferedStream.WriteAsync(buffer.AsMemory(0, bytesRead), ct);
                }

                actualSize = totalRead;
                if (actualSize <= 0)
                {
                    return AttachmentOperationResult<AttachmentResponse>.Fail(
                        AttachmentServiceStatus.InvalidFile,
                        "File must not be empty.");
                }

                bufferedStream.Position = 0;
                if (!await HasValidPngSignatureAsync(bufferedStream, ct))
                {
                    return AttachmentOperationResult<AttachmentResponse>.Fail(
                        AttachmentServiceStatus.InvalidFile,
                        "File content does not match the PNG signature.");
                }

                bufferedStream.Position = 0;
                streamToSave = bufferedStream;
            }

            var storageKey = $"{Guid.NewGuid():N}.png";
            await _storage.SaveAsync(storageKey, streamToSave, ct);

            var attachment = new ProductAttachment
            {
                ProductId = productId,
                UploadedByUserId = actor.UserId,
                OriginalName = originalName,
                StorageKey = storageKey,
                ContentType = PngContentType,
                SizeBytes = actualSize,
                CreatedAtUtc = DateTime.UtcNow
            };

            try
            {
                _context.ProductAttachments.Add(attachment);
                await _context.SaveChangesAsync(ct);
            }
            catch
            {
                await _storage.DeleteIfExistsAsync(storageKey, CancellationToken.None);
                throw;
            }

            var response = new AttachmentResponse(
                attachment.Id,
                attachment.ProductId,
                attachment.UploadedByUserId,
                attachment.OriginalName,
                attachment.ContentType,
                attachment.SizeBytes,
                attachment.CreatedAtUtc);

            return AttachmentOperationResult<AttachmentResponse>.Ok(response);
        }
        finally
        {
            if (bufferedStream is not null)
            {
                await bufferedStream.DisposeAsync();
            }
        }
    }

    public async Task<AttachmentOperationResult<AttachmentDownload>> OpenAsync(
        int productId, int attachmentId, AttachmentActor actor,
        CancellationToken ct = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, ct);

        if (product is null)
        {
            return AttachmentOperationResult<AttachmentDownload>.Fail(
                AttachmentServiceStatus.ProductNotFound,
                "Product not found.");
        }

        if (!actor.IsAdmin && product.CreatedByUserId != actor.UserId)
        {
            return AttachmentOperationResult<AttachmentDownload>.Fail(
                AttachmentServiceStatus.Forbidden,
                "You do not have permission to access attachments for this product.");
        }

        var attachment = await _context.ProductAttachments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == attachmentId && a.ProductId == productId, ct);

        if (attachment is null)
        {
            return AttachmentOperationResult<AttachmentDownload>.Fail(
                AttachmentServiceStatus.AttachmentNotFound,
                "Attachment not found.");
        }

        var contentStream = await _storage.OpenReadAsync(attachment.StorageKey, ct);
        if (contentStream is null)
        {
            return AttachmentOperationResult<AttachmentDownload>.Fail(
                AttachmentServiceStatus.StorageMissing,
                "Attachment file is missing from storage.");
        }

        return AttachmentOperationResult<AttachmentDownload>.Ok(
            new AttachmentDownload(contentStream, attachment.ContentType, attachment.OriginalName));
    }

    private static async Task<bool> HasValidPngSignatureAsync(Stream stream, CancellationToken ct)
    {
        var header = new byte[PngSignature.Length];
        var totalRead = 0;

        while (totalRead < header.Length)
        {
            var read = await stream.ReadAsync(header.AsMemory(totalRead, header.Length - totalRead), ct);
            if (read == 0)
            {
                return false;
            }

            totalRead += read;
        }

        return header.AsSpan().SequenceEqual(PngSignature);
    }
}
