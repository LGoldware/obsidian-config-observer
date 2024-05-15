namespace ObsidianConfigWatcherService.Providers.Interfaces;

public interface IProvider<T>
{
    T Load();
    void Save(T value);
}