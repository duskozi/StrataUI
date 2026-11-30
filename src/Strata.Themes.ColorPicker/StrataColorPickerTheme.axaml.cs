using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace Strata.Themes.ColorPicker;

/// <summary>
/// Strata styles for the controls in <c>Avalonia.Controls.ColorPicker</c>.
/// Add it to your application styles after <see cref="StrataTheme"/>.
/// </summary>
public class StrataColorPickerTheme : Styles
{
    /// <summary>Creates the styles.</summary>
    public StrataColorPickerTheme() => AvaloniaXamlLoader.Load(this);
}
