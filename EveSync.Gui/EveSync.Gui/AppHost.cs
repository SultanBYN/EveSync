using System;
using EveSync.Core.EventListeners;
using EveSync.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EveSync.Gui;

/// <summary>
/// Owns the background-service host (EventMonitorService + IPowerEventListener).
/// Built and started by the real entry point (EveSync.Gui.Desktop) before the UI starts,
/// then shared with the UI through <see cref="Instance"/>.
/// </summary>
public static class AppHost
{
    private static IHost? _host;

    /// <summary>The running host, or null if it hasn't been started.</summary>
    public static IHost? Instance => _host;

    /// <summary>Builds and starts the background host. Safe to call multiple times.</summary>
    public static IHost BuildAndStart()
    {
        if (_host != null)
        {
            return _host;
        }

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Register services
                services.AddHostedService<EventMonitorService>();
#pragma warning disable CA1416 // PowerEventListener is Windows-only, but it self-guards at runtime via OperatingSystem.IsWindows()
                services.AddSingleton<IPowerEventListener, PowerEventListener>();
#pragma warning restore CA1416
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
            })
            .Build();

        _host.Start();
        return _host;
    }

    /// <summary>Stops and disposes the host. Safe to call when no host is running.</summary>
    public static void Stop()
    {
        if (_host == null)
        {
            return;
        }

        _host.StopAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        _host.Dispose();
        _host = null;
    }
}
