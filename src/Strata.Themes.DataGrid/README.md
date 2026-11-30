# StrataUI.Themes.DataGrid

Optional add-on for [StrataUI.Themes](https://www.nuget.org/packages/StrataUI.Themes): Strata styles
for the controls in `Avalonia.Controls.DataGrid` (`DataGrid`, cells, column and row headers, rows and row
group headers). The main Strata package doesn't depend on the DataGrid package; install this only if your
app uses it.

## Install

```sh
dotnet add package StrataUI.Themes.DataGrid
```

```xml
<Application xmlns:strata="using:Strata.Themes"
             xmlns:stratadg="using:Strata.Themes.DataGrid"
             RequestedThemeVariant="Dark">
  <Application.Styles>
    <strata:StrataTheme />
    <stratadg:StrataDataGridTheme />
  </Application.Styles>
</Application>
```

Don't add Avalonia's own DataGrid theme (`avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml`) as well;
this package replaces it.

## Look

- 24px rows and 28px semibold column headers, with horizontal grid lines only.
- The selected row gets the darkest surface and a 2px orange marker on its left edge.
- The sorted column shows an orange chevron.
- Cell editors use Strata's own TextBox, CheckBox and ComboBox themes.

`Avalonia.Controls.DataGrid` is no longer developed by the Avalonia team but is still published on NuGet;
this package works with its 12.x releases. The templates are adapted from its Fluent theme (MIT License).
