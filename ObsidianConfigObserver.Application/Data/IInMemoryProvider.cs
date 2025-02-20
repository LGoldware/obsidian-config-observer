namespace ObsidianConfigObserver.Application.Data;

public interface IInMemoryProvider<TEntity>
{
    public Task<TEntity?> Get();
    public Task Set(TEntity obj);
}