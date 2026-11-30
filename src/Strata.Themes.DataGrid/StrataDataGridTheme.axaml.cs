using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace Strata.Themes.DataGrid;

/// <summary>
/// Strata styles for the controls in <c>Avalonia.Controls.DataGrid</c>.
/// Add it to your application styles after <see cref="StrataTheme"/>.
/// </summary>
public class StrataDataGridTheme : Styles
{
    /// <summary>Creates the styles.</summary>
    public StrataDataGridTheme() => AvaloniaXamlLoader.Load(this);
}
