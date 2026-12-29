using AwesomeAssertions;

using Spectre.Console;
using Spectre.Console.Testing;

using StevanFreeborn.SpectreConsole.Widgets.Modal;
using StevanFreeborn.SpectreConsole.Widgets.TabBar;

namespace StevanFreeborn.SpectreConsole.Widgets.Tests;

public sealed class TabBarAndModalTests
{
  [Fact]
  public void TabBarWidget_RendersTabsAndHint()
  {
    using var console = new TestConsole();
    var tabs = new[]
    {
      new TabItem("Unified", IsActive: true, ActiveColor: Color.White),
      new TabItem("Twitch", IsActive: false, ActiveColor: Color.Purple),
    };
    var widget = new TabBarWidget(tabs, hintText: "[Esc] Back");

    console.Write(widget);

    console.Output.Should().Contain("[Unified]");
    console.Output.Should().Contain("Twitch");
    console.Output.Should().Contain("[Esc] Back");
  }

  [Fact]
  public void TabBarWidget_TruncatesHintAtNarrowWidthWithoutOverflow()
  {
    using var console = new TestConsole();
    console.Profile.Width = 25;
    var tabs = new[]
    {
      new TabItem("Unified", IsActive: true, ActiveColor: Color.White),
      new TabItem("Twitch", IsActive: false, ActiveColor: Color.Purple),
    };
    var widget = new TabBarWidget(tabs, hintText: "[F1/F2 or Alt+1/2] Tabs  [Esc] Quit");

    console.Write(widget);

    var lines = console.Output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    lines.Should().ContainSingle();
    lines[0].Length.Should().BeLessThanOrEqualTo(25);
  }

  [Fact]
  public void ModalWidget_RendersTitleAndContent()
  {
    using var console = new TestConsole();
    var widget = new ModalWidget("Account Details", new Text("Connected as Stevan"));

    console.Write(widget);

    console.Output.Should().Contain("Account Details");
    console.Output.Should().Contain("Connected as Stevan");
  }

  [Fact]
  public void ModalWidget_EscapesUntrustedMarkupInTitle()
  {
    using var console = new TestConsole();
    var widget = new ModalWidget("[red]inject[/] [invalid]", new Text("body content wide enough for title"));

    console.Write(widget);

    console.Output.Should().Contain("[red]inject[/] [invalid]");
    console.Output.Should().Contain("body content wide enough for title");
  }
}