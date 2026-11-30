# StrataUI.Themes

Strata is a compact, dark theme for [Avalonia](https://avaloniaui.net/) 12, built for editors, inspectors
and other dense developer tools. It has slate-teal surfaces, a single orange accent, 24px controls and
monospaced inputs.

- Restyles 50+ built-in Avalonia controls, from buttons and inputs to menus, date pickers and the CommandBar
- Ships dark only
- Works with any Avalonia 12.x app on .NET 8 or .NET 10
- Optional add-ons for ColorPicker and DataGrid
- Every color and size is a resource you can override

![Strata inspector](https://raw.githubusercontent.com/duskozi/StrataUI/main/docs/screenshots/inspector.png)

Source, gallery app and screenshots of every control: [github.com/duskozi/StrataUI](https://github.com/duskozi/StrataUI)

## Install

```sh
dotnet add package StrataUI.Themes
dotnet add package Avalonia.Fonts.Inter
```

**App.axaml**: Strata replaces `<FluentTheme />`.

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:strata="using:Strata.Themes"
             x:Class="MyApp.App"
             RequestedThemeVariant="Dark">
  <Application.Styles>
    <strata:StrataTheme />
  </Application.Styles>
</Application>
```

**Program.cs**: Inter is the font Strata is designed for.

```csharp
public static AppBuilder BuildAvaloniaApp() =>
    AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .WithInterFont();
```

Don't add `FluentTheme` yourself. Strata includes a recolored copy of it as a fallback for the few
controls it doesn't restyle, such as window chrome and carousels.

## Add-ons

ColorPicker and DataGrid come from separate Avalonia packages, so their styles ship separately too.
That keeps this package free of those dependencies.

| Package | Styles | Add after `StrataTheme` |
|---|---|---|
| `StrataUI.Themes.ColorPicker` | ColorView, ColorPicker and their parts | `<stratacp:StrataColorPickerTheme />` with `xmlns:stratacp="using:Strata.Themes.ColorPicker"` |
| `StrataUI.Themes.DataGrid` | DataGrid, its cells, headers, rows and groups | `<stratadg:StrataDataGridTheme />` with `xmlns:stratadg="using:Strata.Themes.DataGrid"` |

## What's styled

- **Buttons:** Button, RepeatButton, ToggleButton, SplitButton, ToggleSplitButton, DropDownButton, HyperlinkButton
- **Toggles:** CheckBox, RadioButton, ToggleSwitch
- **Text and numbers:** TextBox, AutoCompleteBox, NumericUpDown, ButtonSpinner, validation errors
- **Selection:** ComboBox, Slider, ProgressBar
- **Lists:** ListBox, TreeView, ScrollViewer, ScrollBar
- **Panels:** Expander, TabControl, SplitView, GridSplitter
- **Menus and popups:** Menu, MenuItem, ContextMenu, MenuFlyoutPresenter, FlyoutPresenter, ToolTip, Separator
- **Dates:** Calendar, CalendarDatePicker, DatePicker, TimePicker
- **Commands:** CommandBar, CommandBarButton, CommandBarToggleButton, CommandBarSeparator, PipsPager
- **Notifications:** WindowNotificationManager, NotificationCard

## Classes

| Control | Classes |
|---|---|
| `Button`, `DropDownButton` | `accent`, `small`, `flat`, `danger` |
| `SplitButton`, `ToggleSplitButton` | `accent`, `small` |
| `ProgressBar` | `success`, `danger` |
| `TextBox` | `clearButton` |
| `TextBlock` | `title`, `subtitle`, `muted`, `caption`, `mono`, `error` |
| `Border` | `panel`, `header`, `infobox`, `divider` |

```xml
<Button Classes="accent" Content="Apply" />
<TextBlock Classes="muted" Text="Dense property panels for an editor." />
```

`Expander` is Strata's panel: a darker header with an orange chevron over a lighter body. Stack them
to build an inspector.

## Customizing

Every value is a resource you can override in your app's `Resources`:

- **Colors:** the `Strata.Color.*` roles, such as `Strata.Color.Accent` and `Strata.Color.Surface`
- **Sizes:** `Strata.ControlHeight` (24), `Strata.ButtonHeight` (28), `Strata.PanelHeaderHeight` (32),
  `Strata.ScrollBarThickness` (8), `Strata.SplitterThickness` (4), and the `Strata.FontSize.*` scale
- **Input font:** `Strata.InputFontFamily`

```xml
<Application.Resources>
  <Color x:Key="Strata.Color.Accent">#3D9BE0</Color>
</Application.Resources>
```

## License

MIT. The package also contains THIRD-PARTY-NOTICES.md, with the design credit and the Avalonia template credit.
