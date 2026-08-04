using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EveSync.Core.Services;
using EveSync.Core.EventListeners;
//using EveSync.Core.Notifiers;

namespace EveSync.Core;

class Program
{
    static async Task Main(string[] args)
    {
        using IHost host = CreateHostBuilder(args).Build();
        
        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("🚀 EveSync started successfully!");
        logger.LogInformation("📡 Listening for system events...");
        
        // Keep the application running
        await host.RunAsync();
    }
    
    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Register services
                services.AddHostedService<EventMonitorService>();
                
                // Register event listeners
                services.AddSingleton<IPowerEventListener, PowerEventListener>();
                
                // Register notifiers (these will be implemented later)
                // services.AddSingleton<INotifier, SlackNotifier>();
                // services.AddSingleton<INotifier, WhatsAppNotifier>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
            });
}