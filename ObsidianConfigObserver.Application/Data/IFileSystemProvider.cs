namespace ObsidianConfigObserver.Application.Data;

public interface IFileSystemProvider<TEntity>
{
    public Task<TEntity?> ReadAsync();
    public Task SaveAsync(TEntity config);
}