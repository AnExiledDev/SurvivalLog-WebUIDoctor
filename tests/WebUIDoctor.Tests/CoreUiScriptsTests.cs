using Jint;
using WebUIDoctor.Core;
using Xunit;

namespace WebUIDoctor.Tests;

/// <summary>
/// The clock read runs in Jint against a fake Root page holding a CoreUI1 frame. Since 1.2 CoreUI1.html draws an
/// animal care panel under the trap panel with the same .trap-panel class, so the log's panel=1 has to mean the trap
/// panel itself is up.
/// </summary>
public class CoreUiScriptsTests
{
    private const string FakeRootPage = """
        var state = { clockHour: 8, clockMinute: 25, trapsActive: false, traps: [], i18n_trapHeader: 'Home Traps' };
        var panels = [];
        function openPanel(label) {
          panels.push({ querySelector: function (selector) { return selector === '.trap-toggle-label' ? { textContent: ' ' + label + ' ' } : null; } });
        }
        var hud = {
          location: 'https://game.local/UI/CoreUI1/CoreUI1.html',
          eval: function () { return state; },
          document: {
            querySelectorAll: function (selector) { return selector === '.trap-panel' ? panels : []; },
            querySelector: function (selector) { return hud.document.querySelectorAll(selector)[0] || null; }
          }
        };
        var document = { querySelectorAll: function (selector) { return selector === 'iframe' ? [{ contentWindow: hud }] : []; } };
        """;

    private static string ReadClock(string setup)
    {
        var engine = new Engine();

        engine.Execute(FakeRootPage);
        engine.Execute(setup);

        return engine.Evaluate(CoreUiScripts.ReadClock).AsString();
    }

    [Fact]
    public void The_animal_care_panel_alone_does_not_count_as_the_trap_panel()
    {
        Assert.Equal("ok|08:20|active=0 traps=0 panel=0", ReadClock("openPanel('Animal Care')"));
    }

    [Fact]
    public void The_trap_panel_counts_with_or_without_the_animal_care_panel_under_it()
    {
        const string traps = "state.trapsActive = true; state.traps = [{}, {}]; openPanel('Home Traps');";

        Assert.Equal("ok|08:20|active=1 traps=2 panel=1", ReadClock(traps));
        Assert.Equal("ok|08:20|active=1 traps=2 panel=1", ReadClock(traps + "openPanel('Animal Care')"));
    }
}
