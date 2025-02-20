using ObsidianConfigObserver.Application.Extensions;
using ObsidianConfigObserver.Desktop.Daemon.Extensions;
using ObsidianConfigObserver.Infrastructure.Extensions;

var builder = Host.CreateDefaultBuilder(args);
builder.UseSystemd();
builder.ConfigureServices(x =>
{
    x.AddApplicationLayer();
    x.AddInfrastructureLayer();
    x.AddDaemonLayer();
});

var app = builder.Build();
app.Run();