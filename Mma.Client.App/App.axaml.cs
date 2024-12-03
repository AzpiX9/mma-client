using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.Domains;
using Mma.Client.Infrastructures;
using Mma.Client.Presentations;
using Mma.Client.Views;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private Room _room;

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
                    Logger.Error("Errors in command-line args detected");
                    desktop.MainWindow = new Window();
                    desktop.MainWindow.Loaded += (o, e) => desktop.MainWindow.Close();
                })
                .WithParsed(options =>
                {
                    if(!Check(options.PathArg, options.RoomArg)){
                        desktop.MainWindow = new Window();
                        desktop.MainWindow.Loaded += (o, e) => desktop.MainWindow.Close();
                        Logger.Error("Les arguments reçus sont invalides");
                        return;
                    }

                    var userRepo = new UserCsvRepo(options.PathArg+"users.csv");
                    ICalendarRepo calRepo = new EvsCalRepo(options.PathArg+"Event.ics",options.RoomArg);
                    IEventManagerService manager = new EventManagerService(calRepo,_room);

                    Logger.Information("Launching app");
                    _mainWindow = new MainWindow();
                    desktop.MainWindow = _mainWindow;

                    var presenter = new MainPresenter(_mainWindow,manager,userRepo);
                    desktop.MainWindow.Opened += (sender, args) => presenter.Launch(name:$"{_room.IdRoom} - {_room.Nom}",dateLaunch:DateTime.Now);
                });
        }

        base.OnFrameworkInitializationCompleted();
    }

    private bool Check(string? path, string? roomId)
    {
        IRepo<Room> roomRepo = new RoomCsvRepo( path + "rooms.csv");
        try
        {
            _room = roomRepo[roomId];
        }
        catch (Exception e) //TODO: Utiliser une exception personnalisée
        {
            Logger.Warning(e.Message);
        }

        return Path.Exists(path) && roomRepo.RetrieveAll().Contains(_room);
    }
}
