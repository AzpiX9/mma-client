using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Microsoft.CodeAnalysis;
using Mma.Client.Views;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private static string PREFIX = @"../../../";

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
                        return;
                    }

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
        Console.WriteLine(path+" "+roomId);

        return Path.Exists(PREFIX + path);

    }
}
