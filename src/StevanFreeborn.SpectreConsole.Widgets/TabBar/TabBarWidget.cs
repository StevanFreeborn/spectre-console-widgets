using Spectre.Console;
using Spectre.Console.Rendering;

namespace StevanFreeborn.SpectreConsole.Widgets.TabBar;

/// <summary>
/// Represents a single tab in a <see cref="TabBarWidget"/>.
/// </summary>
public sealed record TabItem(string Label, bool IsActive, Color ActiveColor, Style? ActiveStyle = null);

/// <summary>
/// Styling options for <see cref="TabBarWidget"/>.
/// </summary>
public sealed record TabBarStyle(
  Style InactiveStyle,
  Style HintStyle,
  string Separator,
  Func<string, string> ActiveLabelFormatter,
  Func<string, string> InactiveLabelFormatter
)
{
  /// <summary>
  /// Gets the default styling for <see cref="TabBarWidget"/>.
  /// </summary>
  public static TabBarStyle Default { get; } = new(
    InactiveStyle: new Style(Color.Grey),
    HintStyle: new Style(Color.Grey),
    Separator: " ",
    ActiveLabelFormatter: static label => $"[{label}]",
    InactiveLabelFormatter: static label => $" {label} "
  );
}

/// <summary>
/// Renders a horizontal bar of tabs with an optional right-aligned hint string.
/// </summary>
public sealed class TabBarWidget : Renderable
{
  private readonly IReadOnlyList<TabItem> _tabs;
  private readonly string? _hintText;
  private readonly TabBarStyle _style;

  /// <summary>
  /// Initializes a new instance of the <see cref="TabBarWidget"/> class.
  /// </summary>
  public TabBarWidget(IReadOnlyList<TabItem> tabs, string? hintText = null, TabBarStyle? style = null)
  {
    ArgumentNullException.ThrowIfNull(tabs);

    _tabs = tabs;
    _hintText = hintText;
    _style = style ?? TabBarStyle.Default;
  }

  /// <inheritdoc />
  protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
  {
    var usedWidth = 0;

    for (var i = 0; i < _tabs.Count; i++)
    {
      var tab = _tabs[i];
      var text = tab.IsActive
        ? _style.ActiveLabelFormatter(tab.Label)
        : _style.InactiveLabelFormatter(tab.Label);

      var style = tab.IsActive
        ? (tab.ActiveStyle ?? new Style(tab.ActiveColor, decoration: Decoration.Bold))
        : _style.InactiveStyle;

      yield return new Segment(text, style);

      usedWidth += text.Length;

      if (i < _tabs.Count - 1 && string.IsNullOrEmpty(_style.Separator) is false)
      {
        yield return new Segment(_style.Separator, _style.InactiveStyle);

        usedWidth += _style.Separator.Length;
      }
    }

    if (string.IsNullOrEmpty(_hintText) is false)
    {
      var available = maxWidth - usedWidth - 1;

      if (available > 0)
      {
        var hint = _hintText.Length > available ? _hintText[..available] : _hintText;
        var padding = Math.Max(1, maxWidth - usedWidth - hint.Length);

        yield return new Segment(new string(' ', padding));
        yield return new Segment(hint, _style.HintStyle);
      }
    }
  }
}