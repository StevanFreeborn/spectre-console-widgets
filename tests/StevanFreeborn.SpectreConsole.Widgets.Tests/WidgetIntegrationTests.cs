using AwesomeAssertions;

using Spectre.Console;
using Spectre.Console.Rendering;

using StevanFreeborn.SpectreConsole.Widgets.Modal;
using StevanFreeborn.SpectreConsole.Widgets.ScrollableViewport;
using StevanFreeborn.SpectreConsole.Widgets.SelectionList;
using StevanFreeborn.SpectreConsole.Widgets.TabBar;
using StevanFreeborn.SpectreConsole.Widgets.TextInput;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class WidgetIntegrationTests
{
  private static (IAnsiConsole Console, StringWriter Output) CreateAnsiConsole(int width, int height)
  {
    var writer = new StringWriter();
    var console = AnsiConsole.Create(new AnsiConsoleSettings
    {
      Ansi = AnsiSupport.Yes,
      ColorSystem = ColorSystemSupport.TrueColor,
      Interactive = InteractionSupport.Yes,
      Out = new AnsiConsoleOutput(writer),
    });

    console.Profile.Width = width;
    console.Profile.Height = height;

    return (console, writer);
  }

  [Theory]
  [InlineData(80, 24)]
  [InlineData(120, 40)]
  public void FullTuiLayout_ComposesAllWidgetsCleanlyAtRealTerminalSizes(int width, int height)
  {
    var (console, writer) = CreateAnsiConsole(width, height);

    var tabs = new[]
    {
      new TabItem("Unified", IsActive: true, ActiveColor: Color.White),
      new TabItem("Twitch", IsActive: false, ActiveColor: Color.Purple),
      new TabItem("YouTube", IsActive: false, ActiveColor: Color.Red),
    };

    var messages = Enumerable.Range(1, 50)
      .Select(i => (IRenderable)new Markup($"[grey]12:{i:00}[/] [bold green]user{i}[/]: hello {i}"))
      .ToArray();

    var viewportState = ViewportState.Bottom.ScrollUp(5, messages.Length, visibleHeight: 10);
    var inputState = new TextInputState("hello world", 5);

    var layout = new Layout("Root")
      .SplitRows(
        new Layout("Tabs", new TabBarWidget(tabs, "[Tab] Scroll [Esc] Back")).Size(1),
        new Layout("Body", new Panel(new ScrollableViewportWidget(messages, viewportState, visibleHeight: 10)).Header("Chat").Expand()),
        new Layout("Input", new Panel(new TextInputWidget(inputState, "Type a message...", isFocused: true)).Header("Message")).Size(3)
      );

    console.Write(layout);

    var output = writer.ToString();
    output.Should().Contain("[Unified]");
    output.Should().Contain("[Tab] Scroll [Esc] Back");
    output.Should().Contain("hello 45");
    output.Should().NotContain("hello 50");
    output.Should().Contain("hello");
    output.Should().Contain("world");
  }

  [Fact]
  public void SelectionListAndModal_RenderAnsiHighlightAndCenteredOverlay()
  {
    var (console, writer) = CreateAnsiConsole(80, 24);

    var listState = SelectionListState.Empty
      .ToggleCurrent(3)
      .MoveNext(3);

    var list = new SelectionListWidget<string>(["Twitch", "YouTube", "Kick"], listState, s => s, showCheckboxes: true);
    var modal = new ModalWidget("Select Platforms", list, Color.Aqua);

    console.Write(modal);

    var output = writer.ToString();
    output.Should().Contain("Select Platforms");
    output.Should().Contain("[x] Twitch");
    output.Should().Contain("> [ ] YouTube");
    output.Should().Contain("[ ] Kick");
    output.Should().Contain("\e[");
  }
}