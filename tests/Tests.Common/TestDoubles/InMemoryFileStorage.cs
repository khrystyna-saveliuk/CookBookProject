using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

public class InMemoryFileStorage : IFileStorage
{
    public ConcurrentBag<string> UploadedPaths { get; } = [];

    public Task UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
    {
        UploadedPaths.Add(path);
        return Task.CompletedTask;
    }
}