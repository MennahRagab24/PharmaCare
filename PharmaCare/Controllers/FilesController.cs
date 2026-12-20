using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.Services;

namespace PharmaCare.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly FileStorage _storage;

    public FilesController(AppDbContext context, FileStorage storage)
    {
        _context = context;
        _storage = storage;
    }

    [HttpGet("files/{folder}/{name}")]
    public async Task<IActionResult> Get(string folder, string name)
    {
        var path = _storage.GetPath(folder, name);
        if (path is null)
            return NotFound();

        var userId = User.GetUserId();
        var isUploader = name.StartsWith(userId.ToString("N") + "_");
        var allowed = isUploader || User.IsInRole("admin");

        if (!allowed && folder == "prescriptions" && User.IsInRole("pharmacist"))
        {
            var url = $"/api/v1/files/{folder}/{name}";
            allowed = await _context.RequestBroadcasts
                .AsNoTracking()
                .AnyAsync(b => b.Pharmacy.OwnerUserId == userId && b.Request.PrescriptionImageUrl == url);
        }

        if (!allowed)
            return Forbid();

        new FileExtensionContentTypeProvider().TryGetContentType(path, out var contentType);
        return PhysicalFile(path, contentType ?? "application/octet-stream");
    }
}
