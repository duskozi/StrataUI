using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Strata.Themes;
using Xunit;

namespace Strata.Themes.Tests;

/// <summary>Strata must ship its own control theme for each core control, and each must template cleanly.</summary>
public class StrataControlTests
{
    public static TheoryData<Type> CoreControls => new()
    {
        typeof(Button), typeof(RepeatButton), typeof(ToggleButton),
        typeof(SplitButton), typeof(DropDownButton), typeof(HyperlinkButton),
        typeof(CheckBox), typeof(RadioButton), typeof(ToggleSwitch),
        typeof(TextBox), typeof(AutoCompleteBox), typeof(NumericUpDown), typeof(ButtonSpinner), typeof(DataValidationErrors),
        typeof(ComboBox), typeof(ComboBoxItem),
        typeof(Slider), typeof(ProgressBar),
        typeof(ScrollBar), typeof(ScrollViewer),
        typeof(ListBox), typeof(ListBoxItem), typeof(TreeView), typeof(TreeViewItem),
        typeof(Expander), typeof(TabControl), typeof(TabItem),
        typeof(Menu), typeof(MenuItem), typeof(ContextMenu), typeof(MenuFlyoutPresenter),
        typeof(FlyoutPresenter), typeof(ToolTip), typeof(Separator), typeof(GridSplitter), typeof(SplitView),
        typeof(NotificationCard), typeof(WindowNotificationManager),
        typeof(Calendar), typeof(CalendarItem), typeof(CalendarDayButton), typeof(CalendarButton),
        typeof(CalendarDatePicker), typeof(DatePicker), typeof(DatePickerPresenter),
        typeof(TimePicker), typeof(TimePickerPresenter),
        typeof(CommandBar), typeof(CommandBarButton), typeof(CommandBarToggleButton), typeof(CommandBarSeparator),
        typeof(PipsPager),
    };

    [AvaloniaTheory]
    [MemberData(nameof(CoreControls))]
    public void Ships_its_own_control_theme(Type controlType)
    {
        var theme = new StrataTheme();
        // Look only in Strata's own resources, not the Fluent fallback it contains.
        Assert.True(theme.Resources.TryGetResource(controlType, ThemeVariant.Dark, out var value),
            $"Strata has no control theme for {controlType.Name}");
        var controlTheme = Assert.IsType<ControlTheme>(value);
        Assert.Equal(controlType, controlTheme.TargetType);
    }

    [AvaloniaTheory]
    [MemberData(nameof(CoreControls))]
    public void Control_uses_forge_theme_and_templates(Type controlType)
    {
        if (!typeof(TemplatedControl).IsAssignableFrom(controlType) || controlType == typeof(ContextMenu))
        {
            return; // ContextMenu only templates inside a popup.
        }

        var strata = Application.Current!.Styles.OfType<StrataTheme>().Single();
        var control = (TemplatedControl)Activator.CreateInstance(controlType)!;
        var window = new Window { Content = control };
        window.Show();
        window.UpdateLayout();

        strata.Resources.TryGetResource(controlType, ThemeVariant.Dark, out var expected);
        // The theme the control resolves by its type is Strata's, not Fluent's.
        Assert.True(control.TryFindResource(controlType, ThemeVariant.Dark, out var actual));
        Assert.Same(expected, actual);
        Assert.NotEmpty(control.GetVisualChildren());
        window.Close();
    }

    [AvaloniaFact]
    public void ToggleSplitButton_uses_forge_split_button_theme()
    {
        var strata = Application.Current!.Styles.OfType<StrataTheme>().Single();
        strata.Resources.TryGetResource("Strata.SplitButtonPart", ThemeVariant.Dark, out var partTheme);
        var button = new ToggleSplitButton { Content = "Snap", IsChecked = true };
        var window = new Window { Content = button };
        window.Show();
        window.UpdateLayout();

        // ToggleSplitButton styles itself as a SplitButton, so it must get Strata's template, not Fluent's.
        var secondary = button.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_SecondaryButton");
        Assert.NotNull(partTheme);
        Assert.Same(partTheme, secondary.Theme);
        window.Close();
    }

    [AvaloniaFact]
    public void Inherits_fluent_for_controls_it_does_not_restyle()
    {
        var carousel = new Carousel();
        var window = new Window { Content = carousel };
        window.Show();

        var strata = Application.Current!.Styles.OfType<StrataTheme>().Single();
        Assert.False(strata.Resources.TryGetResource(typeof(Carousel), ThemeVariant.Dark, out _));
        Assert.NotEmpty(carousel.GetVisualChildren());
        window.Close();
    }
}
