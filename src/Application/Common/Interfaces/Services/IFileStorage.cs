namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task UploadAsync(Stream stream, string path, CancellationToken cancellationToken);
}