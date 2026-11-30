using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace Strata.Themes;

/// <summary>The Strata theme. Dark only.</summary>
public partial class StrataTheme : StrataThemeBase
{
    /// <summary>Creates the theme.</summary>
    public StrataTheme() => AvaloniaXamlLoader.Load(this);

    /// <inheritdoc />
    public override string DisplayName => "Strata";

    /// <inheritdoc />
    public override IReadOnlyList<ThemeVariant> SupportedVariants { get; } = [ThemeVariant.Dark];
}
