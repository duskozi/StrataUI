using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(Strata.Themes.Tests.TestApp))]

namespace Strata.Themes.Tests;

/// <summary>Hosts Strata (and its add-ons) at application level, the way a real app uses a theme.</summary>
public sealed class TestApp : Application
{
    public override void Initialize()
    {
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
        Styles.Add(new Strata.Themes.StrataTheme());
        // The optional add-ons go after Strata, as the add-on READMEs say.
        Styles.Add(new Strata.Themes.ColorPicker.StrataColorPickerTheme());
        Styles.Add(new Strata.Themes.DataGrid.StrataDataGridTheme());
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<TestApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
