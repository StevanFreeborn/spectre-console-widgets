namespace StevanFreeborn.SpectreConsole.Widgets.TextInput;

/// <summary>
/// Immutable state for a single-line text input widget.
/// </summary>
public sealed record TextInputState(string Text, int CursorPosition)
{
  /// <summary>
  /// Gets an empty <see cref="TextInputState"/>.
  /// </summary>
  public static TextInputState Empty { get; } = new(string.Empty, 0);

  /// <summary>
  /// Inserts a character at the current cursor position.
  /// </summary>
  public TextInputState Insert(char ch)
  {
    var pos = Math.Clamp(CursorPosition, 0, Text.Length);
    return new(Text.Insert(pos, ch.ToString()), pos + 1);
  }

  /// <summary>
  /// Removes the character immediately before the cursor.
  /// </summary>
  public TextInputState Backspace()
  {
    var pos = Math.Clamp(CursorPosition, 0, Text.Length);

    if (pos is 0)
    {
      return this;
    }

    return new(Text.Remove(pos - 1, 1), pos - 1);
  }

  /// <summary>
  /// Removes the character at the current cursor position.
  /// </summary>
  public TextInputState Delete()
  {
    var pos = Math.Clamp(CursorPosition, 0, Text.Length);

    if (pos >= Text.Length)
    {
      return this;
    }

    return new(Text.Remove(pos, 1), pos);
  }

  /// <summary>
  /// Moves the cursor one character to the left.
  /// </summary>
  public TextInputState MoveLeft() =>
    this with { CursorPosition = Math.Max(0, CursorPosition - 1) };

  /// <summary>
  /// Moves the cursor one character to the right.
  /// </summary>
  public TextInputState MoveRight() =>
    this with { CursorPosition = Math.Min(Text.Length, CursorPosition + 1) };

  /// <summary>
  /// Moves the cursor to the start of the text.
  /// </summary>
  public TextInputState MoveHome() => this with { CursorPosition = 0 };

  /// <summary>
  /// Moves the cursor to the end of the text.
  /// </summary>
  public TextInputState MoveEnd() => this with { CursorPosition = Text.Length };

  /// <summary>
  /// Clears the text and resets the cursor to zero.
  /// </summary>
  public TextInputState Clear() => this with { Text = string.Empty, CursorPosition = 0 };
}