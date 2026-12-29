using AwesomeAssertions;

using Spectre.Console;
using Spectre.Console.Rendering;
using Spectre.Console.Testing;

using StevanFreeborn.SpectreConsole.Widgets.ScrollableViewport;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class ScrollableViewportTests
{
  private sealed class CountingRenderable(string text, Action onRender) : Renderable
  {
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
      onRender();

      yield return new Segment(text);
    }
  }

  [Fact]
  public void ScrollUp_DetachesFromBottomAndClamps()
  {
    var state = ViewportState.Bottom.ScrollUp(3, totalItems: 10, visibleHeight: 5);

    state.FollowBottom.Should().BeFalse();
    state.OffsetFromBottom.Should().Be(3);

    var clamped = state.ScrollUp(100, totalItems: 10, visibleHeight: 5);
    clamped.OffsetFromBottom.Should().Be(5);
  }

  [Fact]
  public void ScrollDown_ReattachesToBottomAtZero()
  {
    var state = ViewportState.Bottom
      .ScrollUp(2, totalItems: 10, visibleHeight: 5)
      .ScrollDown(5);

    state.FollowBottom.Should().BeTrue();
    state.OffsetFromBottom.Should().Be(0);
  }

  [Fact]
  public void Widget_RendersVisibleSliceFromBottom()
  {
    using var console = new TestConsole();
    var items = Enumerable.Range(1, 10).Select(i => new Text($"line-{i}")).ToArray();
    var widget = new ScrollableViewportWidget(items, ViewportState.Bottom, visibleHeight: 3);

    console.Write(widget);

    console.Output.Should().NotContain("line-7");
    console.Output.Should().Contain("line-8");
    console.Output.Should().Contain("line-9");
    console.Output.Should().Contain("line-10");
  }

  [Fact]
  public void Widget_WrappedEarlierItemDoesNotCutOffBottomItem()
  {
    using var console = new TestConsole();
    console.Profile.Width = 20;
    var items = new IRenderable[]
    {
      new Text("this is a very long wrapping line that spans multiple visual rows"),
      new Text("LAST_LINE"),
    };
    var widget = new ScrollableViewportWidget(items, ViewportState.Bottom, visibleHeight: 3);

    console.Write(widget);

    console.Output.Should().Contain("LAST_LINE");
  }

  [Fact]
  public void Widget_StopsEarlyWhenWalkingBackwardsOverLargeCollection()
  {
    using var console = new TestConsole();
    var renderCount = 0;
    var items = Enumerable.Range(0, 10_000)
      .Select(i => (IRenderable)new CountingRenderable($"row-{i}", () => renderCount++))
      .ToArray();

    var widget = new ScrollableViewportWidget(items, ViewportState.Bottom, visibleHeight: 5);
    console.Write(widget);

    renderCount.Should().BeLessThan(20);
    console.Output.Should().Contain("row-9999");
  }
}