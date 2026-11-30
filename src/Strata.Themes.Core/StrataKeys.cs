// Key constants are self-describing; the class-level docs explain the groups.
#pragma warning disable CS1591

namespace Strata.Themes;

/// <summary>Resource keys for every token in the Strata contract.</summary>
public static class StrataKeys
{
    /// <summary>Color roles. Each theme must define all of these for every supported variant.</summary>
    public static class Color
    {
        public const string Background = "Strata.Color.Background";
        public const string Surface = "Strata.Color.Surface";
        public const string SurfaceRaised = "Strata.Color.SurfaceRaised";
        public const string SurfaceSunken = "Strata.Color.SurfaceSunken";
        public const string Border = "Strata.Color.Border";
        public const string BorderStrong = "Strata.Color.BorderStrong";
        public const string Foreground = "Strata.Color.Foreground";
        public const string ForegroundStrong = "Strata.Color.ForegroundStrong";
        public const string ForegroundMuted = "Strata.Color.ForegroundMuted";
        public const string ForegroundDisabled = "Strata.Color.ForegroundDisabled";
        public const string Accent = "Strata.Color.Accent";
        public const string AccentHover = "Strata.Color.AccentHover";
        public const string AccentPressed = "Strata.Color.AccentPressed";
        public const string AccentForeground = "Strata.Color.AccentForeground";
        public const string Focus = "Strata.Color.Focus";
        public const string Success = "Strata.Color.Success";
        public const string Warning = "Strata.Color.Warning";
        public const string Danger = "Strata.Color.Danger";
        public const string Info = "Strata.Color.Info";

        /// <summary>All color roles, for validation.</summary>
        public static IReadOnlyList<string> All { get; } =
        [
            Background, Surface, SurfaceRaised, SurfaceSunken, Border, BorderStrong,
            Foreground, ForegroundStrong, ForegroundMuted, ForegroundDisabled,
            Accent, AccentHover, AccentPressed, AccentForeground, Focus,
            Success, Warning, Danger, Info,
        ];
    }

    /// <summary>Returns the brush key for a color role key (Strata.Color.X → Strata.Brush.X).</summary>
    public static string BrushFor(string colorKey) =>
        colorKey.Replace("Strata.Color.", "Strata.Brush.", StringComparison.Ordinal);

    public static class Typography
    {
        public const string FontFamily = "Strata.FontFamily";
        public const string FontFamilyMono = "Strata.FontFamilyMono";
        public const string FontSizeCaption = "Strata.FontSize.Caption";
        public const string FontSizeBody = "Strata.FontSize.Body";
        public const string FontSizeSubtitle = "Strata.FontSize.Subtitle";
        public const string FontSizeTitle = "Strata.FontSize.Title";
        public const string FontSizeDisplay = "Strata.FontSize.Display";
        public const string FontWeightRegular = "Strata.FontWeight.Regular";
        public const string FontWeightMedium = "Strata.FontWeight.Medium";
        public const string FontWeightBold = "Strata.FontWeight.Bold";
    }

    public static class Space
    {
        public const string XXS = "Strata.Space.XXS";
        public const string XS = "Strata.Space.XS";
        public const string S = "Strata.Space.S";
        public const string M = "Strata.Space.M";
        public const string L = "Strata.Space.L";
        public const string XL = "Strata.Space.XL";
        public const string XXL = "Strata.Space.XXL";
    }

    public static class Shape
    {
        public const string CornerRadiusSmall = "Strata.CornerRadius.Small";
        public const string CornerRadiusMedium = "Strata.CornerRadius.Medium";
        public const string CornerRadiusLarge = "Strata.CornerRadius.Large";
        public const string BorderThickness = "Strata.BorderThickness";
    }
}
