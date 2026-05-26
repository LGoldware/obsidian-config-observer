namespace ObsidianConfigObserver.Application.Data;

public interface IFileSystemProvider<TEntity>
{
    public Task<TEntity?> ReadAsync(CancellationToken cancellationToken = default);
    public Task SaveAsync(TEntity config, CancellationToken cancellationToken = default);
}