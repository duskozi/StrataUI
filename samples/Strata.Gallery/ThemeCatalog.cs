using Strata.Themes;
using Avalonia.Styling;
using Strata.Themes.ColorPicker;
using Strata.Themes.DataGrid;

namespace Strata.Gallery;

/// <summary>Every theme the gallery can show. Add new theme packages here.</summary>
internal static class ThemeCatalog
{
    public static IReadOnlyList<Func<StrataThemeBase>> Factories { get; } =
    [
        () => new StrataTheme(),
    ];

    /// <summary>Optional add-on styles that go after a theme, such as Strata's ColorPicker and DataGrid packages.</summary>
    public static IReadOnlyList<IStyle> AddOnsFor(StrataThemeBase theme) => theme switch
    {
        StrataTheme => [new StrataColorPickerTheme(), new StrataDataGridTheme()],
        _ => [],
    };
}
