using Xunit;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Strata.Themes;

namespace Strata.Themes.Tests;

/// <summary>
/// Every theme must honour the core contract: each color role resolved for each variant it claims to support.
/// Add new themes to <see cref="Themes"/>.
/// </summary>
public class ThemeContractTests
{
    public static TheoryData<string> Themes => new() { nameof(StrataTheme) };

    private static StrataThemeBase Create(string name) => name switch
    {
        nameof(StrataTheme) => new StrataTheme(),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, null),
    };

    [AvaloniaTheory]
    [MemberData(nameof(Themes))]
    public void Declares_at_least_one_variant(string name)
    {
        var theme = Create(name);
        Assert.NotEmpty(theme.SupportedVariants);
        Assert.Contains(theme.DefaultVariant, theme.SupportedVariants);
        Assert.False(string.IsNullOrWhiteSpace(theme.DisplayName));
    }

    [AvaloniaTheory]
    [MemberData(nameof(Themes))]
    public void Defines_every_color_role_for_each_supported_variant(string name)
    {
        var theme = Create(name);
        foreach (var variant in theme.SupportedVariants)
        {
            var missing = StrataKeys.Color.All
                .Where(key => !theme.TryGetResource(key, variant, out var v) || v is not Color)
                .ToList();
            Assert.True(missing.Count == 0, $"{name} ({variant}) is missing: {string.Join(", ", missing)}");
        }
    }

    [AvaloniaTheory]
    [MemberData(nameof(Themes))]
    public void Brushes_follow_the_variant_palette(string name)
    {
        var theme = Create(name);
        foreach (var variant in theme.SupportedVariants)
        {
            var window = new Window { RequestedThemeVariant = variant };
            window.Styles.Add(theme);
            window.Show();

            Assert.True(window.TryFindResource(StrataKeys.Color.Accent, variant, out var color));
            Assert.True(window.TryFindResource(StrataKeys.BrushFor(StrataKeys.Color.Accent), variant, out var brush));
            Assert.Equal((Color)color!, ((ISolidColorBrush)brush!).Color);

            window.Close();
        }
    }

    [AvaloniaFact]
    public void Core_tokens_are_present()
    {
        var tokens = new StrataTokens();
        Assert.True(tokens.TryGetResource(StrataKeys.Space.M, ThemeVariant.Default, out _));
        Assert.True(tokens.TryGetResource(StrataKeys.Typography.FontSizeBody, ThemeVariant.Default, out _));
        Assert.True(tokens.TryGetResource(StrataKeys.Shape.CornerRadiusMedium, ThemeVariant.Default, out _));
    }
}
