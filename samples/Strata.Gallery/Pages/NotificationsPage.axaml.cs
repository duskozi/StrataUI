using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Strata.Gallery.Pages;

public partial class NotificationsPage : UserControl
{
    private static readonly (NotificationType Type, string Title, string Message)[] Samples =
    [
        (NotificationType.Information, "Build started", "Compiling 42 scripts for the web target."),
        (NotificationType.Success, "Published", "Version 1.4.0 is live on staging."),
        (NotificationType.Warning, "Large texture", "hero_diffuse.png is 8192×8192 and will be downscaled."),
        (NotificationType.Error, "Script error", "player.js line 18: cannot read property 'x' of undefined."),
    ];

    private WindowNotificationManager? _manager;

    public NotificationsPage()
    {
        AvaloniaXamlLoader.Load(this);

        string[] cards = ["InfoCard", "SuccessCard", "WarningCard", "ErrorCard"];
        string[] buttons = ["ShowInfo", "ShowSuccess", "ShowWarning", "ShowError"];
        for (var i = 0; i < Samples.Length; i++)
        {
            var sample = Samples[i];
            var card = this.GetControl<NotificationCard>(cards[i]);
            card.Content = new Notification(sample.Title, sample.Message, sample.Type);
            // The inline cards are samples; keep them on screen instead of closing on click.
            card.AddHandler(PointerPressedEvent, (_, e) => e.Handled = true, RoutingStrategies.Tunnel);
            this.GetControl<Button>(buttons[i]).Click += (_, _) => Manager?.Show(new Notification(sample.Title, sample.Message, sample.Type));
        }
    }

    private WindowNotificationManager? Manager =>
        _manager ??= TopLevel.GetTopLevel(this) is { } top
            ? new WindowNotificationManager(top) { Position = NotificationPosition.BottomRight, MaxItems = 4 }
            : null;
}
