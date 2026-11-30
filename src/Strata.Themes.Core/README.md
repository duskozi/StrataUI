# StrataUI.Themes.Core

Shared foundation for Strata themes for Avalonia 12.

It defines:

- **Color roles** (`Strata.Color.*`, 19 of them): names only. Every theme must supply a value for each role, for each variant it supports (light, dark, or both).
- **Brushes** (`Strata.Brush.*`): one per color role, already wired to the role with `DynamicResource`, so they follow the active theme and variant.
- **Typography** (`Strata.FontFamily`, `Strata.FontSize.*`, `Strata.FontWeight.*`).
- **Spacing** (`Strata.Space.*` as `double`, `Strata.Padding.*` as `Thickness`).
- **Shape** (`Strata.CornerRadius.*`, `Strata.BorderThickness`).

Key names are also available as constants on `Strata.Themes.StrataKeys`.

Apps don't reference this package directly; install a theme package instead.
