using Avalonia.Styling;

namespace Strata.Themes;

/// <summary>
/// Convenience base for theme classes defined in XAML as <c>&lt;Styles x:Class="..."&gt;</c>.
/// Subclasses declare their name and supported variants; the XAML holds the palette and control styles.
/// </summary>
public abstract class StrataThemeBase : Styles, IStrataTheme
{
    /// <inheritdoc />
    public abstract string DisplayName { get; }

    /// <inheritdoc />
    public abstract IReadOnlyList<ThemeVariant> SupportedVariants { get; }

    /// <inheritdoc />
    public virtual ThemeVariant DefaultVariant => SupportedVariants[0];

    /// <summary>
    /// Maps a requested variant to one this theme ships, falling back to <see cref="DefaultVariant"/>.
    /// Useful for a single-variant theme when the OS asks for the other one.
    /// </summary>
    public ThemeVariant Resolve(ThemeVariant? requested)
    {
        if (requested is not null)
        {
            foreach (var v in SupportedVariants)
            {
                if (v == requested || (requested.InheritVariant is { } parent && v == parent))
                {
                    return v;
                }
            }
        }

        return DefaultVariant;
    }
}
