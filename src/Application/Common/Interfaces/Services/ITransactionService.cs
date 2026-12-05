namespace Application.Common.Interfaces.Services;

public interface ITransactionService
{
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}
public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
    Task RollbackAsync(CancellationToken cancellationToken);
}