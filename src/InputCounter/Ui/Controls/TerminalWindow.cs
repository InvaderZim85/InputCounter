using System.Windows;
using System.Windows.Input;

namespace InputCounter.Ui.Controls;

/// <summary>
/// Represents the base window of the application (custom title bar, border and dialog overlay).
/// </summary>
/// <remarks>
/// The template of the window is located in <c>Ui/Themes/Terminal.xaml</c>.
/// </remarks>
public class TerminalWindow : Window
{
    /// <summary>
    /// The dependency property of <see cref="Caption"/>
    /// </summary>
    public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
        nameof(Caption),
        typeof(string),
        typeof(TerminalWindow),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// The dependency property of <see cref="SubCaption"/>
    /// </summary>
    public static readonly DependencyProperty SubCaptionProperty = DependencyProperty.Register(
        nameof(SubCaption),
        typeof(string),
        typeof(TerminalWindow),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// Gets or sets the text which is shown in the title bar
    /// </summary>
    public string Caption
    {
        get => (string)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the additional (dimmed) text which is shown in the title bar
    /// </summary>
    public string SubCaption
    {
        get => (string)GetValue(SubCaptionProperty);
        set => SetValue(SubCaptionProperty, value);
    }

    /// <summary>
    /// Creates a new instance of the <see cref="TerminalWindow"/>
    /// </summary>
    public TerminalWindow()
    {
        // An implicit style is not applied to derived windows, so the style has to be set here
        SetResourceReference(StyleProperty, "Terminal.Window");

        CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand,
            (_, _) => SystemCommands.CloseWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand,
            (_, _) => SystemCommands.MinimizeWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand,
            (_, _) => SystemCommands.MaximizeWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand,
            (_, _) => SystemCommands.RestoreWindow(this)));
    }
}
