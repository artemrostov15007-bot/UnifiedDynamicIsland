using System.Windows;
using System.Windows.Media;
using DynamicIsland.Services;

namespace DynamicIsland;

public partial class MainWindow
{
    private void InitBuadiveUi()
    {
        if (App.Buadive is not { } bridge) return;
        bridge.EventReceived += evt => Dispatcher.BeginInvoke(() => OnBuadiveEvent(evt));
    }

    private void OnBuadiveEvent(BuadiveEvent evt)
    {
        var title = string.IsNullOrWhiteSpace(evt.Title) ? "Buadive" : evt.Title;
        var body = evt.Message;
        var type = evt.Type.ToLowerInvariant();
        if (type is "permission" or "approval" or "confirm")
        {
            ShowToast("◎", title, body ?? "Требуется разрешение", () => OpenClaudeFromBridge(evt), (Brush)FindResource("Accent"), ms: 15000, keep: true);
            return;
        }
        ShowToast("◈", title, body, null, (Brush)FindResource("AccentBlue"), ms: 6000, keep: true);
    }

    private void OpenClaudeFromBridge(BuadiveEvent evt)
    {
        ShowToast("◎", evt.Title ?? "Buadive", evt.Message ?? "Откройте панель агента для ответа", null, (Brush)FindResource("Accent"), ms: 8000, keep: true);
    }
}
