using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace OliveGameStudio;

public abstract class HostedGame : Game
{
    IHost? _host;

    protected GraphicsDeviceManager Graphics { get; }
    
    protected IHost Host =>
        _host ?? throw new InvalidOperationException("Host is not available until Initialize has run.");

    protected HostedGame()
    {
        Graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }
    
    protected abstract void ConfigureServices(IServiceCollection services);

    protected override void Initialize()
    {
        HostApplicationBuilderSettings settings = new();
        HostApplicationBuilder builder = Microsoft.Extensions.Hosting.Host.CreateEmptyApplicationBuilder(settings);

        builder.Services.AddSingleton<Game>(this);
        builder.Services.AddSingleton<GraphicsDevice>(GraphicsDevice);
        builder.Services.AddSingleton<GraphicsDeviceManager>(Graphics);
        builder.Services.AddSingleton<IGraphicsDeviceService>(Graphics);
        builder.Services.AddSingleton<ContentManager>(Content);
        builder.Services.AddSingleton<GameWindow>(Window);

        ConfigureServices(builder.Services);

        _host = builder.Build();
        _host.Start();

        base.Initialize();
    }
    
    protected override void Dispose(bool disposing)
    {
        if (disposing && _host is not null)
        {
            _host.StopAsync().GetAwaiter().GetResult();
            _host.Dispose();
            _host = null;
        }

        base.Dispose(disposing);
    }
}
