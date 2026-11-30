using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Strata.Gallery.Pages;

namespace Strata.Gallery;

public partial class MainWindow : Window
{
    /// <summary>Gallery pages, in navigation order.</summary>
    private static readonly (string Title, Func<Control> Create)[] Pages =
    [
        ("Inspector", () => new InspectorPage()),
        ("Colors & type", () => new TokensPage()),
        ("Buttons", () => new ButtonsPage()),
        ("Toggles", () => new TogglesPage()),
        ("Text & numbers", () => new InputsPage()),
        ("Selection", () => new SelectionPage()),
        ("Lists & trees", () => new ListsPage()),
        ("Panels & tabs", () => new ContainersPage()),
        ("Menus & tooltips", () => new MenusPage()),
        ("Dates & times", () => new DatesPage()),
        ("Notifications", () => new NotificationsPage()),
        ("Color & data", () => new AddOnsPage()),
        ("Progress", () => new ProgressPage()),
    ];

    private readonly Dictionary<int, Control> _pageCache = new();
    private bool _updating;

    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);

        var themePicker = this.GetControl<ComboBox>("ThemePicker");
        var variantPicker = this.GetControl<ComboBox>("VariantPicker");
        var nav = this.GetControl<ListBox>("Nav");
        var host = this.GetControl<ContentControl>("PageHost");
        var disable = this.GetControl<CheckBox>("DisableToggle");

        themePicker.ItemsSource = App.Themes.Select(t => t.DisplayName).ToList();
        themePicker.SelectionChanged += (_, _) =>
        {
            if (_updating || themePicker.SelectedIndex < 0) return;
            App.SetTheme(App.Themes[themePicker.SelectedIndex], Application.Current!.RequestedThemeVariant);
            RefreshVariants(variantPicker);
        };
        variantPicker.SelectionChanged += (_, _) =>
        {
            if (_updating || variantPicker.SelectedItem is not ThemeVariant v) return;
            Application.Current!.RequestedThemeVariant = v;
        };

        nav.ItemsSource = Pages.Select(p => p.Title).ToList();
        nav.SelectionChanged += (_, _) =>
        {
            var i = nav.SelectedIndex;
            if (i < 0) return;
            if (!_pageCache.TryGetValue(i, out var page))
            {
                page = Pages[i].Create();
                _pageCache[i] = page;
            }
            host.Content = page;
            host.IsEnabled = disable.IsChecked != true;
        };
        disable.IsCheckedChanged += (_, _) => host.IsEnabled = disable.IsChecked != true;

        _updating = true;
        themePicker.SelectedIndex = App.Themes.ToList().IndexOf(App.CurrentTheme!);
        _updating = false;
        RefreshVariants(variantPicker);
        nav.SelectedIndex = 0;
    }

    /// <summary>Selects a page by title. Used by the screenshot tool.</summary>
    public void ShowPage(string title)
    {
        var nav = this.GetControl<ListBox>("Nav");
        nav.SelectedIndex = Array.FindIndex(Pages, p => p.Title == title);
    }

    public static IReadOnlyList<string> PageTitles => Pages.Select(p => p.Title).ToList();

    private static App App => (App)Application.Current!;

    private void RefreshVariants(ComboBox picker)
    {
        _updating = true;
        var theme = App.CurrentTheme!;
        picker.ItemsSource = theme.SupportedVariants;
        picker.SelectedItem = theme.Resolve(Application.Current!.RequestedThemeVariant);
        picker.IsEnabled = theme.SupportedVariants.Count > 1;
        _updating = false;
    }
}
