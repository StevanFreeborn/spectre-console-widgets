using Spectre.Console;
using Spectre.Console.Rendering;

namespace StevanFreeborn.SpectreConsole.Widgets.ScrollableViewport;

/// <summary>
/// Styling options for an optional scrollbar in <see cref="ScrollableViewportWidget"/>.
/// </summary>
public sealed record ScrollbarStyle(
  char ThumbChar,
  char TrackChar,
  Style ThumbStyle,
  Style TrackStyle,
  bool AutoHide = true
)
{
  /// <summary>
  /// Gets the default styling for a viewport scrollbar.
  /// </summary>
  public static ScrollbarStyle Default { get; } = new(
    ThumbChar: '█',
    TrackChar: '│',
    ThumbStyle: new Style(Color.White),
    TrackStyle: new Style(Color.Grey),
    AutoHide: true
  );
}

/// <summary>
/// Renders a visible slice of visual lines from <see cref="IRenderable"/> items according to a <see cref="ViewportState"/>.
/// Walks backwards from the end so rendering stays proportional to the visible window rather than total item count.
/// </summary>
public sealed class ScrollableViewportWidget : Renderable
{
  private readonly IReadOnlyList<IRenderable> _items;
  private readonly ViewportState _state;
  private readonly int _visibleHeight;
  private readonly ScrollbarStyle? _scrollbar;

  /// <summary>
  /// Initializes a new instance of the <see cref="ScrollableViewportWidget"/> class.
  /// </summary>
  public ScrollableViewportWidget(
    IReadOnlyList<IRenderable> items,
    ViewportState state,
    int visibleHeight,
    ScrollbarStyle? scrollbar = null
  )
  {
    ArgumentNullException.ThrowIfNull(items);
    ArgumentNullException.ThrowIfNull(state);

    _items = items;
    _state = state;
    _visibleHeight = Math.Max(1, visibleHeight);
    _scrollbar = scrollbar;
  }

  /// <inheritdoc />
  protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
  {
    if (_items.Count is 0)
    {
      yield break;
    }

    var showScrollbar = _scrollbar is not null && (_scrollbar.AutoHide is false || _items.Count > _visibleHeight) && maxWidth > 2;
    var contentWidth = showScrollbar ? maxWidth - 2 : maxWidth;

    var offset = _state.FollowBottom ? 0 : Math.Max(0, _state.OffsetFromBottom);
    var targetLineCount = _visibleHeight + offset;
    var collectedReverse = new List<SegmentLine>(targetLineCount);

    for (var i = _items.Count - 1; i >= 0 && collectedReverse.Count < targetLineCount; i--)
    {
      var itemLines = Segment.SplitLines(_items[i].Render(options, contentWidth));

      for (var j = itemLines.Count - 1; j >= 0 && collectedReverse.Count < targetLineCount; j--)
      {
        collectedReverse.Add(itemLines[j]);
      }
    }

    if (collectedReverse.Count == 0)
    {
      yield break;
    }

    collectedReverse.Reverse();

    var maxOffset = Math.Max(0, collectedReverse.Count - _visibleHeight);
    var clampedOffset = _state.FollowBottom ? 0 : Math.Clamp(offset, 0, maxOffset);
    var endExclusive = collectedReverse.Count - clampedOffset;
    var start = Math.Max(0, endExclusive - _visibleHeight);
    var sliceCount = endExclusive - start;

    var thumbRow = 0;

    if (showScrollbar)
    {
      var estimatedMaxOffset = Math.Max(clampedOffset, Math.Max(0, _items.Count - _visibleHeight));

      thumbRow = estimatedMaxOffset == 0
        ? Math.Max(0, sliceCount - 1)
        : (int)Math.Round((double)(estimatedMaxOffset - clampedOffset) / estimatedMaxOffset * Math.Max(0, sliceCount - 1));
    }

    for (var i = start; i < endExclusive; i++)
    {
      var lineWidth = 0;

      foreach (var segment in collectedReverse[i])
      {
        if (segment.IsLineBreak is false)
        {
          yield return segment;
          lineWidth += segment.CellCount();
        }
      }

      if (showScrollbar)
      {
        var bar = _scrollbar!;
        var padding = Math.Max(1, maxWidth - 1 - lineWidth);

        yield return new Segment(new string(' ', padding));

        var isThumb = (i - start) == thumbRow;

        yield return new Segment(
          (isThumb ? bar.ThumbChar : bar.TrackChar).ToString(),
          isThumb ? bar.ThumbStyle : bar.TrackStyle
        );
      }

      if (i < endExclusive - 1)
      {
        yield return Segment.LineBreak;
      }
    }
  }
}