namespace ObsidianConfigObserver.Application.Data;

public interface IInMemoryProvider<TEntity>
{
    public ValueTask<TEntity?> GetAsync();
    public ValueTask SetAsync(TEntity obj);
}