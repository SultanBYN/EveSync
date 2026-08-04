using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace EveSync.Core.EventListeners;

[SupportedOSPlatform("windows")]
public class PowerEventListener : IPowerEventListener, IDisposable
{
    private readonly ILogger<PowerEventListener> _logger;
    private bool _isDisposed;
    private PowerStatus _currentPowerStatus = new();

    public event EventHandler<PowerEventArgs>? PowerStatusChanged;

    public PowerEventListener(ILogger<PowerEventListener> logger)
    {
        _logger = logger;
    }

    public async Task StartListeningAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("🔌 Starting power event monitoring...");

        // Check if running on Windows
        if (!OperatingSystem.IsWindows())
        {
            _logger.LogWarning("⚠️ Power event monitoring is only supported on Windows");
            return;
        }

        await Task.Run(() =>
        {
            // Get initial status (assign it so the first poll doesn't fire a false change event)
            _currentPowerStatus = GetCurrentPowerStatus();
            _logger.LogInformation($"📊 Initial battery status: {_currentPowerStatus.BatteryPercentage}%, Charging: {_currentPowerStatus.IsCharging}");

            // Listen for power changes by polling GetSystemPowerStatus.
            // Unlike WMI events, this works on every Windows machine - laptops AND
            // desktops (ACLineStatus reflects the AC cable even when no battery is present).
            Task.Run(async () =>
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Check power status every 2 seconds
                        await Task.Delay(2000, cancellationToken);

                        if (!cancellationToken.IsCancellationRequested)
                        {
                            CheckPowerStatus();
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Error in power monitoring loop");
                    }
                }
            }, cancellationToken);

            _logger.LogInformation("✅ Power event monitoring started successfully");
        }, cancellationToken);
    }

    private void CheckPowerStatus()
    {
        try
        {
            var status = GetCurrentPowerStatus();

            // Check if AC/charger status changed
            if (status.IsCharging != _currentPowerStatus.IsCharging)
            {
                var eventArgs = new PowerEventArgs
                {
                    IsCharging = status.IsCharging,
                    BatteryPercentage = status.BatteryPercentage,
                    PowerSource = status.PowerSource,
                    EventType = status.IsCharging ? "ChargerPluggedIn" : "ChargerUnplugged"
                };

                _logger.LogInformation($"🔌 Charger {(status.IsCharging ? "plugged in" : "unplugged")} - Battery: {status.BatteryPercentage}%");

                // Fire the event
                PowerStatusChanged?.Invoke(this, eventArgs);

                // Update current status
                _currentPowerStatus = status;
            }
            else if (Math.Abs(status.BatteryPercentage - _currentPowerStatus.BatteryPercentage) >= 5)
            {
                // Battery percentage changed significantly
                _logger.LogInformation($"🔋 Battery changed to {status.BatteryPercentage}%");
                _currentPowerStatus.BatteryPercentage = status.BatteryPercentage;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error checking power status");
        }
    }

    private PowerStatus GetCurrentPowerStatus()
    {
        try
        {
            if (!NativeMethods.GetSystemPowerStatus(out var powerStatus))
            {
                _logger.LogWarning("⚠️ GetSystemPowerStatus failed");
                return _currentPowerStatus;
            }

            // ACLineStatus: 1 = online (AC plugged in), 0 = offline (battery), 255 = unknown
            bool isCharging = powerStatus.ACLineStatus == 1;

            // BatteryLifePercent: 0-100, 255 = unknown (e.g. desktops have no battery)
            int batteryPercent = powerStatus.BatteryLifePercent == 255
                ? -1
                : powerStatus.BatteryLifePercent;

            var powerSource = isCharging
                ? "AC Power (Charging)"
                : "Battery Power (Discharging)";

            return new PowerStatus
            {
                IsCharging = isCharging,
                BatteryPercentage = batteryPercent,
                PowerSource = powerSource
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error getting power status");
            return _currentPowerStatus;
        }
    }

    public void StopListening()
    {
        _logger.LogInformation("🛑 Stopping power event monitoring...");
        _logger.LogInformation("✅ Power event monitoring stopped");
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

    private static class NativeMethods
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct SystemPowerStatus
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public uint BatteryLifeTime;
            public uint BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSystemPowerStatus(out SystemPowerStatus lpSystemPowerStatus);
    }
}

public class PowerStatus
{
    public bool IsCharging { get; set; }
    public int BatteryPercentage { get; set; }
    public string? PowerSource { get; set; }
}
