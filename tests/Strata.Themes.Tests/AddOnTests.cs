using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Strata.Themes.ColorPicker;
using Strata.Themes.DataGrid;
using Xunit;

namespace Strata.Themes.Tests;

/// <summary>The ColorPicker and DataGrid add-ons must ship their own control themes, and each must template cleanly.</summary>
public class AddOnTests
{
    public static TheoryData<Type> ColorPickerControls => new()
    {
        typeof(ColorView), typeof(Avalonia.Controls.ColorPicker), typeof(ColorSlider),
        typeof(ColorSpectrum), typeof(ColorPreviewer),
    };

    public static TheoryData<Type> DataGridControls => new()
    {
        typeof(Avalonia.Controls.DataGrid), typeof(DataGridCell), typeof(DataGridColumnHeader),
        typeof(DataGridRow), typeof(DataGridRowHeader), typeof(DataGridRowGroupHeader),
    };

    [AvaloniaTheory]
    [MemberData(nameof(ColorPickerControls))]
    public void ColorPicker_addon_ships_its_own_control_theme(Type controlType) =>
        AssertShipsTheme(new StrataColorPickerTheme(), controlType);

    [AvaloniaTheory]
    [MemberData(nameof(DataGridControls))]
    public void DataGrid_addon_ships_its_own_control_theme(Type controlType) =>
        AssertShipsTheme(new StrataDataGridTheme(), controlType);

    [AvaloniaTheory]
    [MemberData(nameof(ColorPickerControls))]
    public void ColorPicker_controls_use_addon_theme_and_template(Type controlType)
    {
        var addOn = Application.Current!.Styles.OfType<StrataColorPickerTheme>().Single();
        var control = (TemplatedControl)Activator.CreateInstance(controlType)!;
        var window = new Window { Width = 600, Height = 600, Content = control };
        window.Show();
        window.UpdateLayout();

        addOn.Resources.TryGetResource(controlType, ThemeVariant.Dark, out var expected);
        Assert.True(control.TryFindResource(controlType, ThemeVariant.Dark, out var actual));
        Assert.Same(expected, actual);
        Assert.NotEmpty(control.GetVisualChildren());
        window.Close();
    }

    [AvaloniaFact]
    public void DataGrid_templates_rows_cells_headers_and_groups()
    {
        var addOn = Application.Current!.Styles.OfType<StrataDataGridTheme>().Single();
        var view = new DataGridCollectionView(new ObservableCollection<Row>
        {
            new("Alpha", "Mesh", true), new("Beta", "Mesh", false), new("Gamma", "Texture", true),
        });
        view.GroupDescriptions.Add(new DataGridPathGroupDescription(nameof(Row.Kind)));
        var grid = new Avalonia.Controls.DataGrid
        {
            ItemsSource = view,
            HeadersVisibility = DataGridHeadersVisibility.All,
            Columns =
            {
                new DataGridTextColumn { Header = "Name", Binding = new Avalonia.Data.Binding(nameof(Row.Name)) },
                new DataGridCheckBoxColumn { Header = "Visible", Binding = new Avalonia.Data.Binding(nameof(Row.Visible)) },
            },
        };
        var window = new Window { Width = 600, Height = 400, Content = grid };
        window.Show();
        window.UpdateLayout();
        grid.SelectedIndex = 1;
        window.UpdateLayout();

        var parts = grid.GetVisualDescendants().ToList();
        AssertUsesAddOn<DataGridRow>(addOn, parts);
        AssertUsesAddOn<DataGridCell>(addOn, parts);
        AssertUsesAddOn<DataGridColumnHeader>(addOn, parts);
        AssertUsesAddOn<DataGridRowHeader>(addOn, parts);
        AssertUsesAddOn<DataGridRowGroupHeader>(addOn, parts);

        // Editing swaps in the cell text box, whose theme is based on Strata's TextBox.
        grid.CurrentColumn = grid.Columns[0];
        Assert.True(grid.BeginEdit());
        window.UpdateLayout();
        var editor = grid.GetVisualDescendants().OfType<TextBox>().Single();
        Assert.NotEmpty(editor.GetVisualChildren());
        Assert.True(grid.CancelEdit());
        window.Close();
    }

    private static void AssertShipsTheme(Styles addOn, Type controlType)
    {
        Assert.True(addOn.Resources.TryGetResource(controlType, ThemeVariant.Dark, out var value),
            $"The add-on has no control theme for {controlType.Name}");
        var controlTheme = Assert.IsType<ControlTheme>(value);
        Assert.Equal(controlType, controlTheme.TargetType);
    }

    private static void AssertUsesAddOn<T>(Styles addOn, IReadOnlyList<Visual> parts) where T : TemplatedControl
    {
        addOn.Resources.TryGetResource(typeof(T), ThemeVariant.Dark, out var expected);
        // Skip parts with an explicit theme, such as the top-left corner header.
        var control = parts.OfType<T>().FirstOrDefault(c => c.Theme is null);
        Assert.True(control is not null, $"No {typeof(T).Name} in the grid");
        Assert.Same(expected, FindTheme(control!, typeof(T)));
        Assert.NotEmpty(control.GetVisualChildren());
    }

    private static object? FindTheme(StyledElement control, Type type) =>
        control.TryFindResource(type, ThemeVariant.Dark, out var theme) ? theme : null;

    private sealed record Row(string Name, string Kind, bool Visible);
}
