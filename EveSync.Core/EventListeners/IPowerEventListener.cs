namespace EveSync.Core.EventListeners;

public interface IPowerEventListener
{
    Task StartListeningAsync(CancellationToken cancellationToken);
    void StopListening();
    event EventHandler<PowerEventArgs> PowerStatusChanged;
}

public class PowerEventArgs : EventArgs
{
    public bool IsCharging { get; set; }
    public int BatteryPercentage { get; set; }
    public string? PowerSource { get; set; }
    public string? EventType { get; set; } // "ChargerPluggedIn" or "ChargerUnplugged"
}