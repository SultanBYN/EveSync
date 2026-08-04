using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EveSync.Core.Services;

public class EventMonitorService : BackgroundService
{
    private readonly ILogger<EventMonitorService> _logger;
    
    public EventMonitorService(ILogger<EventMonitorService> logger)
    {
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🔄 EventMonitorService is running");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            // This will be replaced with actual event listening logic
            _logger.LogDebug("⏳ Monitoring for events...");
            
            await Task.Delay(5000, stoppingToken); // Check every 5 seconds
        }
        
        _logger.LogInformation("🛑 EventMonitorService is stopping");
    }
}