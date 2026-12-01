# StrataUI

A dark, compact theme for [Avalonia](https://avaloniaui.net/) 12.

I wanted my Avalonia tools to look like a proper editor: dense panels, small controls, and not much
chrome taking up space. Fluent is great for apps, but it felt too roomy for that. Strata is what came out
of it. It has slate-teal surfaces, a single orange accent, 24px controls and monospaced inputs.

![Strata inspector](docs/screenshots/inspector.png)

There are screenshots of every control in [docs/screenshots](docs/screenshots). If you'd rather click
around yourself, grab the gallery app for Windows, macOS or Linux from the
[latest release](https://github.com/duskozi/StrataUI/releases/latest). It's a single file, no install needed.

## Getting started

```sh
dotnet add package StrataUI.Themes
dotnet add package Avalonia.Fonts.Inter
```

Swap `<FluentTheme />` for Strata in your `App.axaml`:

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

Then add `.WithInterFont()` to your `AppBuilder` in `Program.cs`. That's it.

Strata needs Avalonia 12. If `dotnet add package` fails with a "package downgrade" error (NU1605), your
project is still on Avalonia 11, which older project templates create. Update the templates with
`dotnet new install Avalonia.Templates`, or bump the Avalonia packages in your project to 12.x.

Strata is dark only for now. Anything it doesn't style itself, such as window chrome, falls back to a
recolored Fluent theme, so you don't need to add Fluent yourself.

## Packages

| Package | What it's for |
|---|---|
| `StrataUI.Themes` | The theme itself. Start here. |
| `StrataUI.Themes.ColorPicker` | Styles for `Avalonia.Controls.ColorPicker`, if you use it. |
| `StrataUI.Themes.DataGrid` | Styles for `Avalonia.Controls.DataGrid`, if you use it. |
| `StrataUI.Themes.Core` | Shared tokens. The theme pulls it in, so you don't need to install it. |

ColorPicker and DataGrid ship separately so the main package doesn't drag in dependencies you might not
need. If you use them, add their styles after the theme:

```xml
<Application.Styles>
  <strata:StrataTheme />
  <stratacp:StrataColorPickerTheme />  <!-- xmlns:stratacp="using:Strata.Themes.ColorPicker" -->
  <stratadg:StrataDataGridTheme />     <!-- xmlns:stratadg="using:Strata.Themes.DataGrid" -->
</Application.Styles>
```

The NuGet IDs start with `StrataUI.` because the `Strata.` prefix is taken on nuget.org. In code,
everything is just `Strata`.

## Using it

A few classes cover most of what you need:

```xml
<Button Classes="accent" Content="Apply" />
<Button Classes="danger" Content="Delete" />
<TextBlock Classes="muted" Text="Some secondary text" />
```

`Expander` doubles as a panel with a header. Stack a few of them and you've got an inspector. The full
list of classes is in the [theme's README](src/Strata.Themes/README.md).

Colors and sizes are all plain resources, so you can override them in your app:

```xml
<Application.Resources>
  <Color x:Key="Strata.Color.Accent">#3D9BE0</Color>
</Application.Resources>
```

## Working on it

You'll need the .NET 10 SDK.

```sh
dotnet build
dotnet test
dotnet run --project samples/Strata.Gallery
```

The gallery has a page for every group of controls, and it's the quickest way to see what a change
does. To refresh the screenshots, run
`dotnet run --project tools/Strata.Gallery.Screenshots -- docs/screenshots`.

How the code is laid out:

- `src/Strata.Themes.Core`: the tokens every theme shares (color roles, font sizes, spacing, corner radii)
- `src/Strata.Themes`: the theme. Control styles live in `Controls/`, one file per group.
- `src/Strata.Themes.ColorPicker` and `src/Strata.Themes.DataGrid`: the add-ons
- `samples/Strata.Gallery`: the gallery app
- `tests/Strata.Themes.Tests`: headless tests that check every control gets its Strata style and renders

The packages build against Avalonia 12.0.0, so they work in any 12.x app. The gallery and tests run on
the latest release.

Releases go out through GitHub Actions: push a tag like `v0.1.1` and the packages are published to NuGet.
See [docs/PUBLISHING.md](docs/PUBLISHING.md).

## License

MIT. See [LICENSE](LICENSE). Credits for the design inspiration and the Avalonia templates are in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
