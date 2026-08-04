using Microsoft.Extensions.Logging;
using System.Management;

namespace EveSync.Core.EventListeners;

public class PowerEventListener : IPowerEventListener, IDisposable
{
    private readonly ILogger<PowerEventListener> _logger;
    private ManagementEventWatcher? _watcher;
    private bool _isDisposed;
    
    public event EventHandler<PowerEventArgs>? PowerStatusChanged;
    
    public PowerEventListener(ILogger<PowerEventListener> logger)
    {
        _logger = logger;
    }
    
    public async Task StartListeningAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("🔌 Starting power event monitoring...");
        
        try
        {
            // This will be implemented with actual WMI event handling
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting power event monitoring");
        }
    }
    
    public void StopListening()
    {
        _logger.LogInformation("🔌 Stopping power event monitoring...");
        _watcher?.Stop();
        _watcher?.Dispose();
        _watcher = null;
    }
    
    public void Dispose()
    {
        if (!_isDisposed)
        {
            StopListening();
            _isDisposed = true;
        }
        GC.SuppressFinalize(this);
    }
}