using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Strata.Themes;

namespace Strata.Gallery.Pages;

public partial class TokensPage : UserControl
{
    public TokensPage()
    {
        AvaloniaXamlLoader.Load(this);
        var panel = this.GetControl<WrapPanel>("Swatches");
        foreach (var colorKey in StrataKeys.Color.All)
        {
            var chip = new Border
            {
                Height = 40,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
            };
            chip.Bind(Border.BackgroundProperty, chip.GetResourceObservable(StrataKeys.BrushFor(colorKey)));
            chip.Bind(Border.BorderBrushProperty, chip.GetResourceObservable(StrataKeys.BrushFor(StrataKeys.Color.Border)));

            var hex = new TextBlock { Classes = { "caption", "mono" } };
            hex.Bind(TextBlock.TextProperty, hex.GetResourceObservable(colorKey, c => c is Color col ? col.ToString().ToUpperInvariant() : ""));

            panel.Children.Add(new StackPanel
            {
                Width = 128,
                Margin = new Thickness(0, 0, 12, 14),
                Spacing = 3,
                Children = { chip, new TextBlock { Text = colorKey.Replace("Strata.Color.", "") }, hex },
            });
        }
    }
}
