namespace StevanFreeborn.SpectreConsole.Widgets.ScrollableViewport;

/// <summary>
/// Immutable scroll state for a bottom-anchored scrollable viewport.
/// </summary>
public sealed record ViewportState(int OffsetFromBottom, bool FollowBottom)
{
  /// <summary>
  /// Gets a viewport state anchored to the bottom.
  /// </summary>
  public static ViewportState Bottom { get; } = new(0, true);

  /// <summary>
  /// Scrolls upward by <paramref name="lines"/>, detaching from auto-follow.
  /// </summary>
  public ViewportState ScrollUp(int lines, int totalItems, int visibleHeight)
  {
    var maxOffset = Math.Max(0, totalItems - Math.Max(1, visibleHeight));
    var next = Math.Clamp(OffsetFromBottom + Math.Max(0, lines), 0, maxOffset);
    return new(next, next == 0);
  }

  /// <summary>
  /// Scrolls downward by <paramref name="lines"/>, re-attaching to the bottom if offset reaches zero.
  /// </summary>
  public ViewportState ScrollDown(int lines)
  {
    var next = Math.Max(0, OffsetFromBottom - Math.Max(0, lines));
    return new(next, next == 0);
  }

  /// <summary>
  /// Scrolls to the very top of the viewport.
  /// </summary>
  public ViewportState ScrollToTop(int totalItems, int visibleHeight)
  {
    var maxOffset = Math.Max(0, totalItems - Math.Max(1, visibleHeight));
    return this with { OffsetFromBottom = maxOffset, FollowBottom = maxOffset == 0 };
  }

  /// <summary>
  /// Scrolls to the bottom and re-enables auto-follow.
  /// </summary>
  public ViewportState ScrollToBottom() => this with { OffsetFromBottom = 0, FollowBottom = true };
}