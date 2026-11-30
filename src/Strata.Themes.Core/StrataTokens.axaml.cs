using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Strata.Themes;

/// <summary>All core tokens (typography, spacing, shape, brushes) as one dictionary.</summary>
public partial class StrataTokens : ResourceDictionary
{
    /// <summary>Creates the token dictionary.</summary>
    public StrataTokens() => AvaloniaXamlLoader.Load(this);
}
