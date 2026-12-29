using AwesomeAssertions;

using Spectre.Console.Testing;

using StevanFreeborn.SpectreConsole.Widgets.SelectionList;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class SelectionListTests
{
  [Fact]
  public void MoveNextAndPrevious_ClampsToItemCount()
  {
    var state = SelectionListState.Empty
      .MoveNext(itemCount: 3)
      .MoveNext(itemCount: 3)
      .MoveNext(itemCount: 3);

    state.HighlightedIndex.Should().Be(2);
    state.MovePrevious().MovePrevious().MovePrevious().HighlightedIndex.Should().Be(0);
  }

  [Fact]
  public void ToggleSelected_AddsAndRemovesIndex()
  {
    var state = SelectionListState.Empty.ToggleCurrent(itemCount: 3);
    state.SelectedIndices.Should().Contain(0);

    var toggledOff = state.ToggleCurrent(itemCount: 3);
    toggledOff.SelectedIndices.Should().NotContain(0);
  }

  [Fact]
  public void Widget_RendersItemsWithMarkers()
  {
    using var console = new TestConsole();
    var state = SelectionListState.Empty.ToggleCurrent(itemCount: 2);
    var widget = new SelectionListWidget<string>(["Twitch", "YouTube"], state, s => s, showCheckboxes: true);

    console.Write(widget);

    console.Output.Should().Contain("[x] Twitch");
    console.Output.Should().Contain("[ ] YouTube");
  }
}