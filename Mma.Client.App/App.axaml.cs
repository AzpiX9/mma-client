using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.Domains;
using Mma.Client.Domains.eventManager;
using Mma.Client.Domains.objects;
using Mma.Client.Infrastructures.filesManager;
using Mma.Client.Presentations;
using Mma.Client.Views;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private static string _prefix = @"..\..\..\"; //TODO: Peut être adapter en chemin absolu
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
                        Logger.Warning("Invalid given args");
                        return;
                    }


                    //var userRepo = new UserCsvRepo();
                    var calRepo = new EvsCalRepo(_prefix+options.PathArg+"Event.ics",options.RoomArg);
                    calRepo.Read();
                    var manager = new EventManager(calRepo.RetrieveAll());

                    Logger.Information("Launching app");
                    _mainWindow = new MainWindow();
                    desktop.MainWindow = _mainWindow;

                    var presenter = new MainPresenter(_mainWindow,manager);
                    desktop.MainWindow.Opened += (sender, args) => presenter.Launch(_room.IdRoom);
                });

        }

        base.OnFrameworkInitializationCompleted();
    }

    private bool Check(string? path, string? roomId)
    {
        IRepo<Room> roomRepo = new RoomCsvRepo(_prefix + path + "rooms.csv");
        try
        {
            _room = roomRepo[roomId];
        }
        catch (Exception e) //TODO: Utiliser une exception personnalisée
        {
            Logger.Error("Room does not exist");
        }

        return Path.Exists(_prefix + path) && roomRepo.RetrieveAll().Contains(_room);
    }
}
