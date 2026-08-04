using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EveSync.Gui.Views;
using EveSync.Core.EventListeners;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EveSync.Gui;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Get the host from AppHost (started by the Desktop entry point)
            var host = AppHost.Instance;

            // Create MainWindow with services from host
            var mainWindow = new MainWindow();

            // Set the main window
            desktop.MainWindow = mainWindow;

            // Now initialize the MainWindow with services
            if (host != null)
            {
                var logger = host.Services.GetService<ILogger<MainWindow>>();
                var powerListener = host.Services.GetService<IPowerEventListener>();
                mainWindow.InitializeServices(logger, powerListener);
            }
            else
            {
                mainWindow.InitializeServices(null, null);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
