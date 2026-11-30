using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Strata.Themes;

namespace Strata.Gallery;

public partial class App : Application
{
    /// <summary>One instance of every theme in the catalog.</summary>
    public IReadOnlyList<StrataThemeBase> Themes { get; } = ThemeCatalog.Factories.Select(f => f()).ToList();

    public StrataThemeBase? CurrentTheme { get; private set; }

    private IReadOnlyList<IStyle> _addOns = [];

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        SetTheme(Themes[0], null);
    }

    /// <summary>Swaps the active Strata theme and picks a variant it supports.</summary>
    public void SetTheme(StrataThemeBase theme, ThemeVariant? requested)
    {
        if (CurrentTheme is not null)
        {
            Styles.Remove(CurrentTheme);
        }

        foreach (var addOn in _addOns)
        {
            Styles.Remove(addOn);
        }

        Styles.Add(theme);
        // Add-ons (ColorPicker, DataGrid) go after the theme they extend.
        _addOns = ThemeCatalog.AddOnsFor(theme);
        Styles.AddRange(_addOns);
        CurrentTheme = theme;
        RequestedThemeVariant = theme.Resolve(requested ?? RequestedThemeVariant);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
