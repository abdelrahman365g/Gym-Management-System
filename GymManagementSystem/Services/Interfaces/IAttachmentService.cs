namespace GymManagementSystem.Services.Interfaces;

public interface IAttachmentService
{
        Task<string?> UploadAsync(Stream fileStream, string fileName, string directoryName, CancellationToken token = default);
        bool Delete(string fileName, string directoryName);
        (Stream stream, string contentType)? GetFile(string fileName, string directoryName);
}