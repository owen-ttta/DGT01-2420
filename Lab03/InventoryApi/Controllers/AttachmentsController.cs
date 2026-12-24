using System.Security.Claims;
using InventoryApi.Models;
using InventoryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/products/{productId:int}/attachments")]
[Authorize(Policy = "ManageInventory")]
public sealed class AttachmentsController : ControllerBase
{
    private readonly AttachmentService _service;

    public AttachmentsController(AttachmentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<AttachmentResponse>> Upload(
        int productId, [FromForm] IFormFile? file, CancellationToken ct)
    {
        var actor = GetCurrentActor();
        if (actor is null)
        {
            return Unauthorized();
        }

        if (file is null)
        {
            return BadRequest(new { message = "File field 'file' is required." });
        }

        await using var stream = file.OpenReadStream();
        var input = new AttachmentUploadInput(file.FileName, file.Length, stream);
        var result = await _service.AttachAsync(productId, actor, input, ct);

        return result.Status switch
        {
            AttachmentServiceStatus.Success => CreatedAtAction(
                nameof(Download),
                new { productId, attachmentId = result.Value!.Id },
                result.Value),
            AttachmentServiceStatus.ProductNotFound => NotFound(new { message = result.ErrorMessage ?? "Product not found." }),
            AttachmentServiceStatus.Forbidden => Forbid(),
            AttachmentServiceStatus.InvalidFile => BadRequest(new { message = result.ErrorMessage ?? "Invalid file." }),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Attachment upload failed.",
                detail: result.ErrorMessage)
        };
    }

    private AttachmentActor? GetCurrentActor()
    {
        var sub = User.FindFirstValue("sub");
        if (!int.TryParse(sub, out var userId))
        {
            return null;
        }

        return new AttachmentActor(userId, User.IsInRole("Admin"));
    }

    [HttpGet("{attachmentId:int}")]
    public async Task<IActionResult> Download(
        int productId, int attachmentId, CancellationToken ct)
    {
        var actor = GetCurrentActor();
        if (actor is null)
        {
            return Unauthorized();
        }

        var result = await _service.OpenAsync(productId, attachmentId, actor, ct);

        return result.Status switch
        {
            AttachmentServiceStatus.Success => File(
                result.Value!.Content,
                result.Value.ContentType,
                result.Value.FileName),
            AttachmentServiceStatus.ProductNotFound or AttachmentServiceStatus.AttachmentNotFound =>
                NotFound(new { message = result.ErrorMessage ?? "Attachment not found." }),
            AttachmentServiceStatus.Forbidden => Forbid(),
            AttachmentServiceStatus.StorageMissing => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Attachment file is missing from storage.",
                detail: result.ErrorMessage),
            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Attachment download failed.",
                detail: result.ErrorMessage)
        };
    }
}
