# StrataUI.Themes.ColorPicker

Optional add-on for [StrataUI.Themes](https://www.nuget.org/packages/StrataUI.Themes): Strata styles
for the controls in `Avalonia.Controls.ColorPicker` (`ColorView`, `ColorPicker`, `ColorSpectrum`,
`ColorSlider`, `ColorPreviewer`). The main Strata package doesn't depend on the ColorPicker package; install
this only if your app uses it.

## Install

```sh
dotnet add package StrataUI.Themes.ColorPicker
```

```xml
<Application xmlns:strata="using:Strata.Themes"
             xmlns:stratacp="using:Strata.Themes.ColorPicker"
             RequestedThemeVariant="Dark">
  <Application.Styles>
    <strata:StrataTheme />
    <stratacp:StrataColorPickerTheme />
  </Application.Styles>
</Application>
```

Don't add Avalonia's own ColorPicker theme (`avares://Avalonia.Controls.ColorPicker/Themes/Fluent/Fluent.xaml`)
as well; this package replaces it.

The picker's text boxes, numeric inputs, tabs and buttons use Strata's own control themes, so it matches
the rest of a Strata app. The templates are adapted from Avalonia's Fluent ColorPicker theme (MIT License).
