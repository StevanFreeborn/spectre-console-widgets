using Spectre.Console;
using Spectre.Console.Rendering;

namespace StevanFreeborn.SpectreConsole.Widgets.TextInput;

/// <summary>
/// Styling options for <see cref="TextInputWidget"/>.
/// </summary>
public sealed record TextInputStyle(
  Style TextStyle,
  Style CursorStyle,
  Style PlaceholderStyle
)
{
  /// <summary>
  /// Gets the default styling for <see cref="TextInputWidget"/>.
  /// </summary>
  public static TextInputStyle Default { get; } = new(
    TextStyle: Style.Plain,
    CursorStyle: new Style(Color.Black, Color.White),
    PlaceholderStyle: new Style(Color.Grey)
  );
}

/// <summary>
/// Renders a <see cref="TextInputState"/> as a single-line horizontally scrolling Spectre.Console <see cref="IRenderable"/>.
/// </summary>
public sealed class TextInputWidget : Renderable
{
  private readonly TextInputState _state;
  private readonly string _placeholder;
  private readonly bool _isFocused;
  private readonly TextInputStyle _style;

  /// <summary>
  /// Initializes a new instance of the <see cref="TextInputWidget"/> class.
  /// </summary>
  public TextInputWidget(
    TextInputState state,
    string placeholder = "",
    bool isFocused = true,
    TextInputStyle? style = null
  )
  {
    ArgumentNullException.ThrowIfNull(state);

    _state = state;
    _placeholder = placeholder;
    _isFocused = isFocused;
    _style = style ?? TextInputStyle.Default;
  }

  /// <inheritdoc />
  protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
  {
    var width = Math.Max(1, maxWidth);

    if (string.IsNullOrEmpty(_state.Text))
    {
      var remaining = width;

      if (_isFocused)
      {
        yield return new Segment(" ", _style.CursorStyle);

        remaining--;
      }

      if (string.IsNullOrEmpty(_placeholder) is false && remaining > 0)
      {
        var text = _placeholder.Length > remaining ? _placeholder[..remaining] : _placeholder;

        yield return new Segment(text, _style.PlaceholderStyle);
      }

      yield break;
    }

    var pos = Math.Clamp(_state.CursorPosition, 0, _state.Text.Length);
    var scrollOffset = pos >= width ? pos - width + 1 : 0;
    var visibleLength = Math.Min(_state.Text.Length - scrollOffset, width);
    var visibleText = _state.Text.Substring(scrollOffset, visibleLength);
    var relativeCursor = pos - scrollOffset;

    var before = visibleText[..Math.Min(relativeCursor, visibleText.Length)];
    var cursorChar = relativeCursor < visibleText.Length ? visibleText[relativeCursor].ToString() : " ";
    var after = relativeCursor < visibleText.Length ? visibleText[(relativeCursor + 1)..] : string.Empty;

    if (string.IsNullOrEmpty(before) is false)
    {
      yield return new Segment(before, _style.TextStyle);
    }

    if (_isFocused && relativeCursor < width)
    {
      yield return new Segment(cursorChar, _style.CursorStyle);
    }
    else if (relativeCursor < visibleText.Length)
    {
      yield return new Segment(cursorChar, _style.TextStyle);
    }

    if (string.IsNullOrEmpty(after) is false)
    {
      yield return new Segment(after, _style.TextStyle);
    }
  }
}