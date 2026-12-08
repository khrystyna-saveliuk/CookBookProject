using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> options) : IFileStorage
{
    public async Task UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(options.Value.RootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fileStream = File.Create(fullPath);
        await stream.CopyToAsync(fileStream, cancellationToken);
    }
}