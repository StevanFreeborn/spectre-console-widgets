using Spectre.Console;
using Spectre.Console.Testing;

using StevanFreeborn.SpectreConsole.Widgets.Modal;
using StevanFreeborn.SpectreConsole.Widgets.ScrollableViewport;
using StevanFreeborn.SpectreConsole.Widgets.SelectionList;
using StevanFreeborn.SpectreConsole.Widgets.TabBar;
using StevanFreeborn.SpectreConsole.Widgets.TextInput;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class WidgetStylingTests
{
  [Fact]
  public void TextInputWidget_AppliesCustomTextCursorAndPlaceholderStyles()
  {
    var style = new TextInputStyle(
      TextStyle: new Style(Color.Green),
      CursorStyle: new Style(Color.Yellow, Color.Blue),
      PlaceholderStyle: new Style(Color.Fuchsia)
    );

    using var console = new TestConsole();
    console.Write(new TextInputWidget(TextInputState.Empty, "custom hint", isFocused: true, style: style));
    Assert.Contains("custom hint", console.Output, StringComparison.Ordinal);

    using var focusedConsole = new TestConsole();
    focusedConsole.Write(new TextInputWidget(new TextInputState("abc", 1), isFocused: true, style: style));
    Assert.Contains("abc", focusedConsole.Output, StringComparison.Ordinal);
  }

  [Fact]
  public void SelectionListWidget_AppliesCustomMarkersAndCustomItemRenderer()
  {
    var customStyle = SelectionListStyle.Default with
    {
      Cursor = "→ ",
      UnfocusedCursor = "  ",
      CheckedMarker = "● ",
      UncheckedMarker = "○ ",
      HighlightStyle = new Style(Color.Yellow, decoration: Decoration.Underline),
    };

    var state = SelectionListState.Empty.ToggleCurrent(2);
    using var console = new TestConsole();
    console.Write(new SelectionListWidget<string>(["Alpha", "Beta"], state, s => s, showCheckboxes: true, style: customStyle));

    Assert.Contains("→ ● Alpha", console.Output, StringComparison.Ordinal);
    Assert.Contains("○ Beta", console.Output, StringComparison.Ordinal);

    using var richConsole = new TestConsole();
    richConsole.Write(new SelectionListWidget<string>(
      ["Alpha", "Beta"],
      state,
      (item, highlighted, selected) => new Markup($"{(highlighted ? "*" : " ")}[bold]{item}[/]({(selected ? "ON" : "OFF")})"))
    );

    Assert.Contains("*Alpha(ON)", richConsole.Output, StringComparison.Ordinal);
    Assert.Contains(" Beta(OFF)", richConsole.Output, StringComparison.Ordinal);
  }

  [Fact]
  public void TabBarWidget_AppliesCustomSeparatorAndLabelFormatters()
  {
    var style = TabBarStyle.Default with
    {
      Separator = " | ",
      ActiveLabelFormatter = label => $"<{label.ToUpperInvariant()}>",
      InactiveLabelFormatter = label => $"({label})",
    };

    var tabs = new[]
    {
      new TabItem("Chat", IsActive: true, ActiveColor: Color.Green, ActiveStyle: new Style(Color.Black, Color.Green)),
      new TabItem("Settings", IsActive: false, ActiveColor: Color.White),
    };

    using var console = new TestConsole();
    console.Write(new TabBarWidget(tabs, hintText: "Q: Quit", style: style));

    Assert.Contains("<CHAT>", console.Output, StringComparison.Ordinal);
    Assert.Contains(" | ", console.Output, StringComparison.Ordinal);
    Assert.Contains("(Settings)", console.Output, StringComparison.Ordinal);
    Assert.Contains("Q: Quit", console.Output, StringComparison.Ordinal);
  }

  [Fact]
  public void ModalWidget_AppliesCustomBorderAndDimensions()
  {
    var style = new ModalStyle(
      Border: BoxBorder.Double,
      BorderStyle: new Style(Color.Yellow),
      Padding: new Padding(2, 0),
      Width: 40
    );

    using var console = new TestConsole();
    console.Write(new ModalWidget("Styled Modal", new Text("Body"), style));

    Assert.Contains("Styled Modal", console.Output, StringComparison.Ordinal);
    Assert.Contains("Body", console.Output, StringComparison.Ordinal);
    Assert.Contains("╔", console.Output, StringComparison.Ordinal);
  }

  [Fact]
  public void ScrollableViewportWidget_RendersOptionalStyledScrollbar()
  {
    var scrollbar = ScrollbarStyle.Default with
    {
      ThumbChar = '#',
      TrackChar = ':',
      AutoHide = false,
    };

    var items = Enumerable.Range(1, 10).Select(i => new Text($"row-{i}")).ToArray();
    using var console = new TestConsole();
    console.Write(new ScrollableViewportWidget(items, ViewportState.Bottom, visibleHeight: 4, scrollbar: scrollbar));

    Assert.Contains("row-10", console.Output, StringComparison.Ordinal);
    Assert.Contains("#", console.Output, StringComparison.Ordinal);
    Assert.Contains(":", console.Output, StringComparison.Ordinal);
  }
}