using System.Collections.Immutable;

namespace StevanFreeborn.SpectreConsole.Widgets.SelectionList;

/// <summary>
/// Immutable navigation and selection state for a list widget.
/// </summary>
public sealed record SelectionListState(int HighlightedIndex, ImmutableHashSet<int> SelectedIndices)
{
  /// <summary>
  /// Gets an initial empty <see cref="SelectionListState"/>.
  /// </summary>
  public static SelectionListState Empty { get; } = new(0, ImmutableHashSet<int>.Empty);

  /// <summary>
  /// Moves the highlight down by one item, clamped to <paramref name="itemCount"/>.
  /// </summary>
  public SelectionListState MoveNext(int itemCount)
  {
    if (itemCount <= 0)
    {
      return this with { HighlightedIndex = 0 };
    }

    return this with { HighlightedIndex = Math.Min(itemCount - 1, HighlightedIndex + 1) };
  }

  /// <summary>
  /// Moves the highlight up by one item, clamped to zero.
  /// </summary>
  public SelectionListState MovePrevious() =>
    this with { HighlightedIndex = Math.Max(0, HighlightedIndex - 1) };

  /// <summary>
  /// Toggles selection of the currently highlighted item.
  /// </summary>
  public SelectionListState ToggleCurrent(int itemCount)
  {
    if (itemCount <= 0 || HighlightedIndex < 0 || HighlightedIndex >= itemCount)
    {
      return this;
    }

    var updated = SelectedIndices.Contains(HighlightedIndex)
      ? SelectedIndices.Remove(HighlightedIndex)
      : SelectedIndices.Add(HighlightedIndex);

    return this with { SelectedIndices = updated };
  }
}