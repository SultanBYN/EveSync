using Avalonia.Controls;
using Avalonia.Threading;
using Microsoft.Extensions.Logging;
using EveSync.Core.EventListeners;

namespace EveSync.Gui.Views;

public partial class MainWindow : Window
{
    private ILogger<MainWindow>? _logger;
    private IPowerEventListener? _powerListener;
    //private bool _isInitialized;

    public MainWindow()
    {
        InitializeComponent();
        AddLogMessage("🚀 EveSync UI started successfully!");
        AddLogMessage("📡 Waiting for events...");
    }

    public void InitializeServices(ILogger<MainWindow>? logger, IPowerEventListener? powerListener)
    {
        _logger = logger;
        _powerListener = powerListener;
        // _isInitialized = true;

        if (_powerListener != null)
        {
            _powerListener.PowerStatusChanged += OnPowerStatusChanged;
            AddLogMessage("✅ Power event listener connected!");
        }
        else
        {
            AddLogMessage("⚠️ Power event listener not available!");
        }

        // Log current status
        _logger?.LogInformation("🔄 EventMonitorService is running");
    }

    private void OnPowerStatusChanged(object? sender, PowerEventArgs e)
    {
        // Update UI on the UI thread
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            var statusText = e.EventType == "ChargerPluggedIn" 
                ? "🔌 Charger Plugged In ✅" 
                : "🔋 Charger Unplugged ❌";
            
            StatusText.Text = statusText;
            
            AddLogMessage($"⚡ {e.EventType}");
            AddLogMessage($"   🔋 Battery: {e.BatteryPercentage}%");
            AddLogMessage($"   ⚡ Source: {e.PowerSource}");
            AddLogMessage($"   🔌 Charging: {e.IsCharging}");
            AddLogMessage("---");
        });
    }

    private void AddLogMessage(string message)
    {
        if (LogPanel == null) return;
        
        var textBlock = new TextBlock
        {
            Text = message,
            Margin = new Avalonia.Thickness(0, 2, 0, 2)
        };
        LogPanel.Children.Add(textBlock);
        
        if (LogPanel.Parent is ScrollViewer scrollViewer)
        {
            scrollViewer.ScrollToEnd();
        }
    }
}