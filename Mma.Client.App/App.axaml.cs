using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.Domains;
using Mma.Client.Infrastructures;
using Mma.Client.Presentations;
using Mma.Client.Views;
using MySql.Data.MySqlClient;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private IRoom? _room;
    private const string _provider = "MySql.Data.MySqlClient";

    private static readonly ILogger Logger = new LoggerConfiguration()
        .WriteTo
        .Console()
        .WriteTo.File("log.txt")
        .CreateLogger();
    private MainWindow? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Parser.Default.ParseArguments<Options>(desktop.Args)
                .WithNotParsed(errors =>
                {
                    ClosingProcess(desktop);
                })
                .WithParsed(options =>
                {
                    DbProviderFactories.RegisterFactory(_provider,MySqlClientFactory.Instance);
                    if(!Check(options.DbArg, options.RoomArg)){
                        ClosingProcess(desktop);
                        Console.WriteLine("closing..");
                        return;
                    }
                    var connectionString = options.DbArg.Split(';');
                    var ipPort = connectionString[0].Split(':');
                    var ids = ipPort[0].Split('@');
                    var mySqlConnectionString = $"Server={ids[1]};Port={int.Parse(ipPort[1])};Database={ids[0]};User ID={connectionString[1].Split('=')[1]};Password={connectionString[2].Split('=')[1]}";

                    var userRepo = new UserDbRepo(mySqlConnectionString,_provider);

                    //var userRepo = new UserCsvRepo(options.PathArg+"users.csv");
                    //ICalendarRepo calRepo = new EvsCalRepo(options.PathArg+"Event.ics",options.RoomArg);
                    var calRepo = new EvsDbRepo(mySqlConnectionString,_provider,_room.IdRoom);
                    IEventManagerService manager = new EventManagerService(calRepo.RetrieveAll(),_room);
                    IServiceRepo servicesRepo = new ServiceDbRepo(mySqlConnectionString,_provider);

                    Logger.Information("Launching app");
                    _mainWindow = new MainWindow();
                    desktop.MainWindow = _mainWindow;
                    var repoManager = new RepoManager(calRepo, servicesRepo,userRepo,_provider);
                    var presenter = new MainPresenter(_mainWindow,manager,repoManager);
                    desktop.MainWindow.Opened += (sender, args) => presenter.Launch(name:$"{_room.IdRoom}",dateLaunch:DateTime.Now);
                });
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ClosingProcess(IClassicDesktopStyleApplicationLifetime desktop)
    {
        desktop.MainWindow = new Window();
        desktop.MainWindow.Loaded += (o, e) => desktop.MainWindow.Close();
        Logger.Error("Les arguments reçus sont invalides");
    }

    private bool Check(string? path, string? roomId)
    {
        //IRepo<Room> roomRepo = new RoomCsvRepo( path + "rooms.csv");
        if (roomId == null || path == null || !path.Contains(':') || !path.Contains(';'))
        {
            return false;
        }

        var connectionString = path.Split(';');
        var ipPort = connectionString[0].Split(':');
        var ids = ipPort[0].Split('@');

        if (!MyRegex().IsMatch(ids[1]) || int.Parse(ipPort[1]) > 65535)
        {
            return false;
        }

        try
        {
            var mySqlConnectionString = $"Server={ids[1]};Port={int.Parse(ipPort[1])};Database={ids[0]};User ID={connectionString[1].Split('=')[1]};Password={connectionString[2].Split('=')[1]}";
            IRepo<IRoom> roomRepo = new RoomDbRepo(mySqlConnectionString,_provider);
            _room = roomRepo[roomId];
            return roomRepo.RetrieveAll().Contains(_room);
        }
        catch(MySqlException e)
        {
            Logger.Warning("Addresse de BD invalide");
            Logger.Error(e.Message);
            return false;
        }

    }

    [GeneratedRegex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$")]
    private static partial Regex MyRegex();
}
