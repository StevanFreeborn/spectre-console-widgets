using Spectre.Console;
using Spectre.Console.Rendering;

namespace StevanFreeborn.SpectreConsole.Widgets.SelectionList;

/// <summary>
/// Styling options for <see cref="SelectionListWidget{T}"/>.
/// </summary>
public sealed record SelectionListStyle(
  Style HighlightStyle,
  Style ItemStyle,
  Style SelectedStyle,
  string Cursor,
  string UnfocusedCursor,
  string CheckedMarker,
  string UncheckedMarker
)
{
  /// <summary>
  /// Gets the default styling for <see cref="SelectionListWidget{T}"/>.
  /// </summary>
  public static SelectionListStyle Default { get; } = new(
    HighlightStyle: new Style(Color.Aqua, decoration: Decoration.Bold),
    ItemStyle: Style.Plain,
    SelectedStyle: Style.Plain,
    Cursor: "> ",
    UnfocusedCursor: "  ",
    CheckedMarker: "[x] ",
    UncheckedMarker: "[ ] "
  );
}

/// <summary>
/// Renders a list of items with highlight and optional multi-select checkboxes.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class SelectionListWidget<T> : Renderable
{
  private readonly IReadOnlyList<T> _items;
  private readonly SelectionListState _state;
  private readonly Func<T, bool, bool, IRenderable> _itemRenderer;

  /// <summary>
  /// Initializes a new instance of the <see cref="SelectionListWidget{T}"/> class using a text label selector.
  /// </summary>
  public SelectionListWidget(
    IReadOnlyList<T> items,
    SelectionListState state,
    Func<T, string> labelSelector,
    bool showCheckboxes = false,
    SelectionListStyle? style = null
  )
  {
    ArgumentNullException.ThrowIfNull(items);
    ArgumentNullException.ThrowIfNull(state);
    ArgumentNullException.ThrowIfNull(labelSelector);

    var resolvedStyle = style ?? SelectionListStyle.Default;

    _items = items;
    _state = state;
    _itemRenderer = (item, isHighlighted, isSelected) =>
    {
      var cursor = isHighlighted ? resolvedStyle.Cursor : resolvedStyle.UnfocusedCursor;
      var checkbox = showCheckboxes
        ? (isSelected ? resolvedStyle.CheckedMarker : resolvedStyle.UncheckedMarker)
        : string.Empty;

      var label = labelSelector(item);
      var rowStyle = isHighlighted
        ? resolvedStyle.HighlightStyle
        : (isSelected ? resolvedStyle.SelectedStyle : resolvedStyle.ItemStyle);

      return new Text($"{cursor}{checkbox}{label}", rowStyle);
    };
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="SelectionListWidget{T}"/> class using a custom item renderer.
  /// </summary>
  public SelectionListWidget(
    IReadOnlyList<T> items,
    SelectionListState state,
    Func<T, bool, bool, IRenderable> itemRenderer
  )
  {
    ArgumentNullException.ThrowIfNull(items);
    ArgumentNullException.ThrowIfNull(state);
    ArgumentNullException.ThrowIfNull(itemRenderer);

    _items = items;
    _state = state;
    _itemRenderer = itemRenderer;
  }

  /// <inheritdoc />
  protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
  {
    var rows = new List<IRenderable>(_items.Count);

    for (var i = 0; i < _items.Count; i++)
    {
      var isHighlighted = i == _state.HighlightedIndex;
      var isSelected = _state.SelectedIndices.Contains(i);

      rows.Add(_itemRenderer(_items[i], isHighlighted, isSelected));
    }

    foreach (var segment in ((IRenderable)new Rows(rows)).Render(options, maxWidth))
    {
      yield return segment;
    }
  }
}