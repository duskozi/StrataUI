using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Strata.Gallery.Pages;

public partial class ButtonsPage : UserControl
{
    public ButtonsPage()
    {
        AvaloniaXamlLoader.Load(this);
        var count = 0;
        var label = this.GetControl<TextBlock>("RepeatCount");
        this.GetControl<RepeatButton>("Repeat").Click += (_, _) => label.Text = (++count).ToString();
    }
}
