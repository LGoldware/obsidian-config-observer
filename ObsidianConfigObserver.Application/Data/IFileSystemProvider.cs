namespace ObsidianConfigObserver.Application.Data;

public interface IFileSystemProvider<TEntity>
{
    public Task<TEntity?> Read();
    public Task Save(TEntity config);
}