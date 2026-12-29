using Spectre.Console;
using Spectre.Console.Rendering;

namespace StevanFreeborn.SpectreConsole.Widgets.Modal;

/// <summary>
/// Styling options for <see cref="ModalWidget"/>.
/// </summary>
public sealed record ModalStyle(
  BoxBorder Border,
  Style BorderStyle,
  Padding Padding,
  int? Width = null,
  int? Height = null
)
{
  /// <summary>
  /// Gets the default styling for <see cref="ModalWidget"/>.
  /// </summary>
  public static ModalStyle Default { get; } = new(
    Border: BoxBorder.Rounded,
    BorderStyle: new Style(Color.Grey),
    Padding: new Padding(1, 1)
  );
}

/// <summary>
/// Renders a centered modal panel with a title and body content.
/// </summary>
public sealed class ModalWidget : Renderable
{
  private readonly string _title;
  private readonly IRenderable _content;
  private readonly ModalStyle _style;

  /// <summary>
  /// Initializes a new instance of the <see cref="ModalWidget"/> class.
  /// </summary>
  public ModalWidget(string title, IRenderable content, Color? borderColor = null)
    : this(
        title,
        content,
        ModalStyle.Default with { BorderStyle = new Style(borderColor ?? Color.Grey) }
      )
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ModalWidget"/> class with custom styling.
  /// </summary>
  public ModalWidget(string title, IRenderable content, ModalStyle style)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(title);
    ArgumentNullException.ThrowIfNull(content);
    ArgumentNullException.ThrowIfNull(style);

    _title = title;
    _content = content;
    _style = style;
  }

  /// <inheritdoc />
  protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
  {
    var panel = new Panel(_content)
      .Header($" {Markup.Escape(_title)} ")
      .Border(_style.Border)
      .BorderStyle(_style.BorderStyle)
      .Padding(_style.Padding);

    if (_style.Width.HasValue)
    {
      panel.Width = _style.Width.Value;
    }

    if (_style.Height.HasValue)
    {
      panel.Height = _style.Height.Value;
    }

    var centered = Align.Center(panel, VerticalAlignment.Middle);

    foreach (var segment in ((IRenderable)centered).Render(options, maxWidth))
    {
      yield return segment;
    }
  }
}