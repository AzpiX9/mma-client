using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Microsoft.CodeAnalysis;
using Mma.Client.Infrastructures;
using Mma.Client.Views;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private static string PREFIX = @"..\..\..\";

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

                    var roomRepo = new RoomCsvRepo(PREFIX+options.PathArg+"rooms.csv");
                    var room = roomRepo.RetrieveAll();

                    var userRepo = new UserCsvRepo();
                    var calRepo = new EvsCalRepo();
                    Logger.Information("Launching app");
                    _mainWindow = new MainWindow();
                    desktop.MainWindow = _mainWindow;
                    _mainWindow.DoSomething();
                });

        }

        base.OnFrameworkInitializationCompleted();
    }

    private bool Check(string? path, string? roomId)
    {
        //TODO: Vérifier aussi l'id de la room si elle existe
        return Path.Exists(PREFIX + path);
    }
}
