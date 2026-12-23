namespace Lyt.Avalonia.Tetris;

using Microsoft.Extensions.Logging.Abstractions;

public partial class App : ApplicationBase
{
    public const string Organization = "Lyt";
    public const string Application = "Tetris";
    public const string RootNamespace = "Lyt.Avalonia.Tetris";
    public const string AssemblyName = "Lyt.Avalonia.Tetris";
    public const string AssetsFolder = "Assets";

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public App() : base(
        App.Organization,
        App.Application,
        App.RootNamespace,
        InitializeHosting, 
        GetModelTypes,
        singleInstanceRequested:false,
        splashImageUri: null,
        appSplashWindow: null)
    {
        // This should be empty, use the OnStartup override
        Instance = this;
        Debug.WriteLine("App Instance created");
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public static App Instance { get; private set; }
#pragma warning restore CS8618 

    private static Tuple<Type, Type> LoggerService =>
            Debugger.IsAttached ?
                new Tuple<Type, Type>(typeof(ILogger), typeof(LogViewerWindow)) :
                new Tuple<Type, Type>(typeof(ILogger), typeof(Logger));

    public bool RestartRequired { get; set; }

    public static List<Type> GetModelTypes()
        => [typeof(TetrisModel)];

    public static IHost InitializeHosting()
    {
        IServiceCollection? registeredServices = null;
        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((_0, services) =>
            {
                // Register the app
                _ = services.AddSingleton<IApplicationBase>(App.Instance);

                // Always Main Window 
                _ = services.AddSingleton<Window, MainWindow>();

                // The Application Model, also  a singleton, no need here to also add it without the inferface  
                _ = services.AddSingleton<IApplicationModel, ApplicationModelBase>(); // Top level model

                // Models 
                _ = services.AddSingleton<TetrisModel>();
                _ = services.AddSingleton<GameViewModel>();
                // Logging Services, pick one 
#if DEBUG
                if (Debugger.IsAttached)
                {
                    _ = services.AddSingleton<ILogger, BasicLogger>();
                }
                else
                {
                    _ = services.AddSingleton<ILogger, LogViewerWindow>();
                }
#else
                _ = services.AddSingleton<ILogger, BasicLogger>();
#endif

                // Services, all must comply to a specific interface 
                _ = services.AddSingleton<IDialogService, DialogService>();
                _ = services.AddSingleton<IDispatch, Dispatch>();
                _ = services.AddSingleton<IProfiler, Profiler>();
                _ = services.AddSingleton<IRandomizer, Randomizer>();

                registeredServices = services;
            }).Build();

        return host;
    }

    protected override Task OnStartupBegin()
    {
        var logger = GetRequiredService<ILogger>();
#if DEBUG
        logger.BreakOnError = true;
#else
        logger.BreakOnError = false;
#endif
        return Task.CompletedTask; 
    }
}
