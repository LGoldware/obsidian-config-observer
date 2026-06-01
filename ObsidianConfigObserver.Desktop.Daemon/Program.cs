using ObsidianConfigObserver.Application.Extensions;
using ObsidianConfigObserver.Desktop.Daemon.Extensions;
using ObsidianConfigObserver.Infrastructure.Extensions;

IHostBuilder builder = Host.CreateDefaultBuilder(args);
builder.UseSystemd();
builder.ConfigureServices(x =>
{
    x.AddApplicationLayer();
    x.AddInfrastructureLayer();
    x.AddDaemonLayer();
});

IHost app = builder.Build();
app.Run();