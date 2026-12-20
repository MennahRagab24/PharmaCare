namespace PharmaCare.Services;

public class FileStorage
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
    public static readonly string[] Folders = { "prescriptions", "pharmacy-documents" };

    private readonly string _root;

    public FileStorage(IWebHostEnvironment environment)
    {
        _root = Path.Combine(environment.ContentRootPath, "uploads");
    }

    public async Task<(string? Url, string? Error)> SaveAsync(IFormFile file, string folder, Guid uploaderId)
    {
        if (file.Length == 0)
            return (null, "File is empty.");

        if (file.Length > MaxBytes)
            return (null, "File is larger than 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Extensions.Contains(extension))
            return (null, "File type is not allowed. Use jpg, png, webp or pdf.");

        var header = new byte[12];
        await using (var stream = file.OpenReadStream())
        {
            var read = await stream.ReadAsync(header, 0, header.Length);
            if (read < header.Length)
                return (null, "File is not valid.");
        }

        if (!MatchesSignature(header, extension))
            return (null, "File content does not match its type.");

        var directory = Path.Combine(_root, folder);
        Directory.CreateDirectory(directory);

        var name = $"{uploaderId:N}_{Guid.NewGuid():N}{extension}";
        await using (var output = File.Create(Path.Combine(directory, name)))
        {
            await file.CopyToAsync(output);
        }

        return ($"/api/v1/files/{folder}/{name}", null);
    }

    public string? GetPath(string folder, string name)
    {
        if (!Folders.Contains(folder))
            return null;

        if (name != Path.GetFileName(name))
            return null;

        var path = Path.Combine(_root, folder, name);
        return File.Exists(path) ? path : null;
    }

    private static bool MatchesSignature(byte[] h, string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" => h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
            ".png" => h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
            ".pdf" => h[0] == 0x25 && h[1] == 0x50 && h[2] == 0x44 && h[3] == 0x46,
            ".webp" => h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                       && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50,
            _ => false
        };
    }
}
