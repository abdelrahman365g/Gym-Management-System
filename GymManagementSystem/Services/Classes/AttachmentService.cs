using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Services.Classes;

public class AttachmentService : IAttachmentService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ILogger<AttachmentService> _logger;

    public AttachmentService(IWebHostEnvironment webHostEnvironment, ILogger<AttachmentService> logger)
    {
        _webHostEnvironment = webHostEnvironment;
        _logger = logger;
    }

    public async Task<string?> UploadAsync(Stream fileStream, string fileName, string directoryName,
        CancellationToken token = default)
    {
        if (fileStream is null || !fileStream.CanRead) return null;
        if (fileStream.Length == 0) return null;
        if (fileStream.Length > MaxFileSize)
        {
            _logger.LogWarning("File size exceeds the maximum limit of {MaxFileSize} bytes.", MaxFileSize);
            return null;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            _logger.LogWarning("File extension {Extension} is not allowed.", extension);
            return null;
        }

        var uploadsDirectory = GetDirectoryPath(directoryName);
        Directory.CreateDirectory(uploadsDirectory);

        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsDirectory, storedFileName);

        try
        {
            await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await fileStream.CopyToAsync(fs, token);
            return storedFileName;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while uploading the file {FileName} to {DirectoryName}.", fileName,
                directoryName);
            return null;
        }
    }

    public bool Delete(string fileName, string directoryName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(directoryName)) return false;

        try
        {
            var filePath = Path.Combine(GetDirectoryPath(directoryName), Path.GetFileName(fileName));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }

            return false;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while deleting the file {FileName} from {DirectoryName}.", fileName,
                directoryName);
            return false;
        }
    }

    public (Stream stream, string contentType)? GetFile(string fileName, string directoryName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(directoryName)) return null;

        try
        {
            var filePath = Path.Combine(GetDirectoryPath(directoryName), Path.GetFileName(fileName));
            if (!File.Exists(filePath)) return null;

            var contentType = Path.GetExtension(fileName).ToLowerInvariant()switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while retrieving the file {FileName} from {DirectoryName}.",
                fileName, directoryName);
            return null;
        }
    }

    private string GetDirectoryPath(string directoryName)
    {
        return Path.Combine(_webHostEnvironment.ContentRootPath, directoryName);
    }
}