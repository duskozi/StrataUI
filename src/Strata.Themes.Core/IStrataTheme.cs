using Avalonia.Styling;

namespace Strata.Themes;

/// <summary>
/// Implemented by every Strata theme. Lets apps and the gallery discover a theme's
/// display name and which theme variants (light, dark) it ships.
/// </summary>
public interface IStrataTheme
{
    /// <summary>Human-readable theme name, e.g. "Strata".</summary>
    string DisplayName { get; }

    /// <summary>
    /// The variants this theme provides palettes for. A theme may ship only
    /// <see cref="ThemeVariant.Dark"/>, only <see cref="ThemeVariant.Light"/>, or both.
    /// </summary>
    IReadOnlyList<ThemeVariant> SupportedVariants { get; }

    /// <summary>The variant to use when the app asks for one this theme doesn't ship.</summary>
    ThemeVariant DefaultVariant { get; }
}
