using InputCounter.Common.Enums;

using System;
using System.Windows;
using System.Windows.Media;

namespace InputCounter.Ui.Themes;

/// <summary>
/// Provides the brushes of the "terminal" theme. The brushes are replaced when the <see cref="Theme"/> is changed.
/// </summary>
/// <remarks>
/// The brushes have to be referenced with <c>DynamicResource</c>, otherwise the change has no effect.
/// </remarks>
public sealed class PaletteDictionary : ResourceDictionary
{
    /// <summary>
    /// The slanted segments of the progress bar. The two shapes form one seamless tile
    /// </summary>
    private const string SegmentShape = "F1 M 11,0 L 11,14.545 L 8,20 L 0,20 Z M 0,0 L 8,0 L 0,14.545 Z";

    /// <summary>
    /// The hazard stripes of the divider. The two shapes form one seamless tile
    /// </summary>
    private const string HazardShape = "F1 M 12,0 L 20,0 L 20,2 L 10,12 L 0,12 Z M 0,0 L 2,0 L 0,2 Z";

    /// <summary>
    /// Gets or sets the theme
    /// </summary>
    public TerminalTheme Theme
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            LoadBrushes();
        }
    }

    /// <summary>
    /// Creates a new instance of the <see cref="PaletteDictionary"/>
    /// </summary>
    public PaletteDictionary()
    {
        LoadBrushes();
    }

    /// <summary>
    /// Gets the base colors of the theme. All other colors are derived from them
    /// </summary>
    /// <param name="theme">The theme</param>
    /// <returns>The text color, the background color and the strength of the dimmed text (0 = background, 1 = text color)</returns>
    private static (Color Ink, Color Background, double DimStrength) GetBaseColors(TerminalTheme theme)
    {
        return theme switch
        {
            TerminalTheme.Green => (Color.FromRgb(0x33, 0xFF, 0x66), Color.FromRgb(0x03, 0x11, 0x0A), 0.74),
            // Red is darker than the other colors, so the dimmed text has to be a bit stronger to stay readable
            TerminalTheme.Red or TerminalTheme.Doom => (Color.FromRgb(0xFF, 0x45, 0x38), Color.FromRgb(0x14, 0x05, 0x04), 0.86),
            _ => (Color.FromRgb(0xFF, 0xB6, 0x27), Color.FromRgb(0x11, 0x0C, 0x03), 0.74)
        };
    }

    /// <summary>
    /// Creates the brushes of the current theme
    /// </summary>
    private void LoadBrushes()
    {
        var (ink, background, dimStrength) = GetBaseColors(Theme);
        var track = Mix(background, Colors.White, 0.15);

        this["Terminal.Brush.Ink"] = CreateBrush(ink);
        this["Terminal.Brush.InkDim"] = CreateBrush(Mix(background, ink, dimStrength));
        this["Terminal.Brush.Background"] = CreateBrush(background);
        this["Terminal.Brush.Track"] = CreateBrush(track);
        this["Terminal.Brush.Surface"] = CreateBrush(Mix(background, Colors.White, 0.12));
        this["Terminal.Brush.SurfaceHover"] = CreateBrush(Mix(background, Colors.White, 0.26));
        this["Terminal.Brush.Overlay"] = CreateBrush(background, 0.8);
        this["Terminal.Brush.SegmentsInk"] = CreateTileBrush(ink, SegmentShape, new Size(8, 14));
        this["Terminal.Brush.SegmentsTrack"] = CreateTileBrush(track, SegmentShape, new Size(8, 14));
        this["Terminal.Brush.Hazard"] = CreateTileBrush(ink, HazardShape, new Size(14, 8));
        this["Terminal.Brush.Logo"] = LogoFactory.Create(Theme, ink);
    }

    /// <summary>
    /// Mixes two colors
    /// </summary>
    /// <param name="from">The first color</param>
    /// <param name="to">The second color</param>
    /// <param name="amount">The amount of the second color (0 - 1)</param>
    /// <returns>The mixed color</returns>
    private static Color Mix(Color from, Color to, double amount)
    {
        return Color.FromRgb(MixChannel(from.R, to.R), MixChannel(from.G, to.G), MixChannel(from.B, to.B));

        byte MixChannel(byte first, byte second) => (byte)Math.Round(first + (second - first) * amount);
    }

    /// <summary>
    /// Creates a solid brush
    /// </summary>
    /// <param name="color">The color</param>
    /// <param name="opacity">The opacity (optional)</param>
    /// <returns>The brush</returns>
    private static SolidColorBrush CreateBrush(Color color, double opacity = 1)
    {
        var brush = new SolidColorBrush(color) { Opacity = opacity };
        brush.Freeze();

        return brush;
    }

    /// <summary>
    /// Creates a brush which repeats the shape
    /// </summary>
    /// <param name="color">The color</param>
    /// <param name="shape">The shape of one tile</param>
    /// <param name="tileSize">The size of one tile. The shape is scaled to this size</param>
    /// <returns>The brush</returns>
    private static DrawingBrush CreateTileBrush(Color color, string shape, Size tileSize)
    {
        var brush = new DrawingBrush(new GeometryDrawing(CreateBrush(color), null, Geometry.Parse(shape)))
        {
            TileMode = TileMode.Tile,
            Viewport = new Rect(tileSize),
            ViewportUnits = BrushMappingMode.Absolute
        };
        brush.Freeze();

        return brush;
    }
}
