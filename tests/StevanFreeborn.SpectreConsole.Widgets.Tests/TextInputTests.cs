using AwesomeAssertions;

using Spectre.Console.Testing;

using StevanFreeborn.SpectreConsole.Widgets.TextInput;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class TextInputTests
{
  [Fact]
  public void Insert_AppendsAndAdvancesCursor()
  {
    var state = TextInputState.Empty.Insert('a').Insert('b');

    state.Text.Should().Be("ab");
    state.CursorPosition.Should().Be(2);
  }

  [Fact]
  public void Backspace_RemovesCharacterBeforeCursor()
  {
    var state = new TextInputState("abc", 2).Backspace();

    state.Text.Should().Be("ac");
    state.CursorPosition.Should().Be(1);
  }

  [Fact]
  public void Delete_RemovesCharacterAtCursor()
  {
    var state = new TextInputState("abc", 1).Delete();

    state.Text.Should().Be("ac");
    state.CursorPosition.Should().Be(1);
  }

  [Fact]
  public void CursorMovement_ClampsToBounds()
  {
    var state = new TextInputState("hi", 1);

    state.MoveLeft().MoveLeft().CursorPosition.Should().Be(0);
    state.MoveRight().MoveRight().CursorPosition.Should().Be(2);
    state.MoveHome().CursorPosition.Should().Be(0);
    state.MoveEnd().CursorPosition.Should().Be(2);
  }

  [Fact]
  public void Widget_RendersPlaceholderWhenEmpty()
  {
    using var console = new TestConsole();
    var widget = new TextInputWidget(TextInputState.Empty, placeholder: "Type here...", isFocused: false);

    console.Write(widget);

    console.Output.Should().Contain("Type here...");
  }

  [Fact]
  public void Widget_RendersTextWhenNonEmpty()
  {
    using var console = new TestConsole();
    var widget = new TextInputWidget(new TextInputState("hello", 5), placeholder: "Type here...", isFocused: true);

    console.Write(widget);

    console.Output.Should().Contain("hello");
  }

  [Fact]
  public void Widget_ScrollsHorizontallyWhenTextExceedsWidth()
  {
    using var console = new TestConsole();
    console.Profile.Width = 20;
    var longText = new string('a', 95) + "END!!";
    var widget = new TextInputWidget(new TextInputState(longText, longText.Length), placeholder: "", isFocused: true);

    console.Write(widget);

    var lines = console.Output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    lines.Should().ContainSingle();
    console.Output.Should().Contain("END!!");
  }
}