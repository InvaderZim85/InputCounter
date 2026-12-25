using InputCounter.Common.Enums;

using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace InputCounter.Ui.Themes;

/// <summary>
/// Creates the logos which are shown in the background of the main window. Every theme has its own logo.
/// </summary>
internal static class LogoFactory
{
    /// <summary>
    /// The lines of the amber logo (reactor core)
    /// </summary>
    private const string AmberLines =
        "M 100.0,5.0 L 182.3,52.5 L 182.3,147.5 L 100.0,195.0 L 17.7,147.5 L 17.7,52.5 Z " +
        "M 100.0,20.0 L 169.3,60.0 L 169.3,140.0 L 100.0,180.0 L 30.7,140.0 L 30.7,60.0 Z " +
        "M 100,79 A 21,21 0 1 1 100,121 A 21,21 0 1 1 100,79 Z";

    /// <summary>
    /// The filled shapes of the amber logo (reactor core)
    /// </summary>
    private const string AmberShapes =
        "F1 M 94,89 H 106 V 111 H 94 Z " +
        "M 117.0,129.4 L 133.0,157.2 A 66,66 0 0 1 67.0,157.2 L 83.0,129.4 A 34,34 0 0 0 117.0,129.4 Z " +
        "M 66.0,100.0 L 34.0,100.0 A 66,66 0 0 1 67.0,42.8 L 83.0,70.6 A 34,34 0 0 0 66.0,100.0 Z " +
        "M 117.0,70.6 L 133.0,42.8 A 66,66 0 0 1 166.0,100.0 L 134.0,100.0 A 34,34 0 0 0 117.0,70.6 Z";

    /// <summary>
    /// The lines of the green logo (old terminal)
    /// </summary>
    private const string GreenLines =
        "M 30,8 H 170 L 182,20 V 124 L 170,136 H 30 L 18,124 V 20 Z " +
        "M 44,27 Q 100,20 156,27 Q 164,72 156,117 Q 100,124 44,117 Q 36,72 44,27 Z " +
        "M 62,52 L 84,72 L 62,92 " +
        "M 78,136 V 150 M 122,136 V 150 " +
        "M 34,150 H 166 L 184,192 H 16 Z";

    /// <summary>
    /// The filled shapes of the green logo (old terminal)
    /// </summary>
    private const string GreenShapes =
        "F1 M 96,50 H 120 V 94 H 96 Z " +
        "M 45,160 H 55 V 167 H 45 Z M 59,160 H 69 V 167 H 59 Z M 73,160 H 83 V 167 H 73 Z M 87,160 H 97 V 167 H 87 Z M 101,160 H 111 V 167 H 101 Z M 115,160 H 125 V 167 H 115 Z M 129,160 H 139 V 167 H 129 Z M 143,160 H 153 V 167 H 143 Z " +
        "M 38,175 H 52 V 182 H 38 Z M 56,175 H 144 V 182 H 56 Z M 148,175 H 162 V 182 H 148 Z";

    /// <summary>
    /// The lines of the red logo (eye)
    /// </summary>
    private const string RedLines =
        "M 40,6 H 194 V 160 L 160,194 H 6 V 40 Z " +
        "M 22,100 L 70,56 H 130 L 178,100 L 130,144 H 70 Z " +
        "M 100,70 A 30,30 0 1 1 100,130 A 30,30 0 1 1 100,70 Z " +
        "M 100,40 V 22 M 66,42 L 54,28 M 134,42 L 146,28";

    /// <summary>
    /// The filled shapes of the red logo (eye)
    /// </summary>
    private const string RedShapes =
        "F1 M 91,84 H 109 V 116 H 91 Z " +
        "M 58,158 H 68 L 60,176 H 50 Z M 76,158 H 86 L 78,176 H 68 Z M 94,158 H 104 L 96,176 H 86 Z " +
        "M 112,158 H 122 L 114,176 H 104 Z M 130,158 H 140 L 132,176 H 122 Z";

    /// <summary>
    /// Creates the brush with the logo of the theme
    /// </summary>
    /// <param name="theme">The theme</param>
    /// <param name="color">The color of the logo (not used for images)</param>
    /// <returns>The brush</returns>
    public static Brush Create(TerminalTheme theme, Color color)
    {
        return theme switch
        {
            TerminalTheme.Green => CreateDrawing(GreenLines, GreenShapes, color, 0.1),
            TerminalTheme.Red => CreateDrawing(RedLines, RedShapes, color, 0.12),
            // The image has very thin lines, so it needs a higher opacity
            TerminalTheme.Doom => CreateImage("Assets/Images/Doom.png", 0.3),
            _ => CreateDrawing(AmberLines, AmberShapes, color, 0.1)
        };
    }

    /// <summary>
    /// Creates a logo based on geometries
    /// </summary>
    /// <param name="lines">The lines</param>
    /// <param name="shapes">The filled shapes</param>
    /// <param name="color">The color</param>
    /// <param name="opacity">The opacity</param>
    /// <returns>The brush</returns>
    private static DrawingBrush CreateDrawing(string lines, string shapes, Color color, double opacity)
    {
        var colorBrush = new SolidColorBrush(color);

        var drawing = new DrawingGroup();
        drawing.Children.Add(new GeometryDrawing(null, new Pen(colorBrush, 6), Geometry.Parse(lines)));
        drawing.Children.Add(new GeometryDrawing(colorBrush, null, Geometry.Parse(shapes)));

        // The opacity is set for the complete brush, otherwise overlapping shapes would be brighter
        var brush = new DrawingBrush(drawing)
        {
            Opacity = opacity,
            Stretch = Stretch.Uniform
        };
        brush.Freeze();

        return brush;
    }

    /// <summary>
    /// Creates a logo based on an image
    /// </summary>
    /// <param name="path">The path of the image (has to be included as "Resource")</param>
    /// <param name="opacity">The opacity</param>
    /// <returns>The brush</returns>
    private static ImageBrush CreateImage(string path, double opacity)
    {
        var brush = new ImageBrush(new BitmapImage(new Uri($"pack://application:,,,/{path}")))
        {
            Opacity = opacity,
            Stretch = Stretch.Uniform
        };
        brush.Freeze();

        return brush;
    }
}
