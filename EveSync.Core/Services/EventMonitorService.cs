using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EveSync.Core.EventListeners;

namespace EveSync.Core.Services;

public class EventMonitorService : BackgroundService
{
    private readonly ILogger<EventMonitorService> _logger;
    private readonly IPowerEventListener _powerEventListener;
    
    public EventMonitorService(
        ILogger<EventMonitorService> logger,
        IPowerEventListener powerEventListener)
    {
        _logger = logger;
        _powerEventListener = powerEventListener;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🔄 EventMonitorService is running");
        
        // Subscribe to power events
        _powerEventListener.PowerStatusChanged += OnPowerStatusChanged;
        
        // Start listening
        await _powerEventListener.StartListeningAsync(stoppingToken);
        
        // Keep the service running
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
        
        // Cleanup
        _powerEventListener.StopListening();
        _powerEventListener.PowerStatusChanged -= OnPowerStatusChanged;
        _logger.LogInformation("🛑 EventMonitorService is stopping");
    }
    
    private void OnPowerStatusChanged(object? sender, PowerEventArgs e)
    {
        _logger.LogInformation($"📨 Power Event Received: {e.EventType}");
        _logger.LogInformation($"   🔋 Battery: {e.BatteryPercentage}%");
        _logger.LogInformation($"   ⚡ Source: {e.PowerSource}");
        _logger.LogInformation($"   🔌 Charging: {e.IsCharging}");
        
        // TODO: This is where we'll trigger notifications
        // Example: if (e.EventType == "ChargerPluggedIn") { SendNotification(); }
    }
}