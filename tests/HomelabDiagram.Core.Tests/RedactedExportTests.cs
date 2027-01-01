using HomelabDiagram.Core.Commands;
using HomelabDiagram.Core.Export;
using HomelabDiagram.Core.Model;
using HomelabDiagram.Core.Rendering;

namespace HomelabDiagram.Core.Tests;

/// <summary>What a redacted export must not carry in places nobody looks at, and what a file can't bring into the page.</summary>
public class RedactedExportTests
{
    private const string Lab = """
        {"schemaVersion":3,"meta":{"title":"Lab","domain":"secret-home.org"},
         "vlans":[{"id":"lan","name":"LAN","color":"red;background:url(https://evil.example/x)"}],
         "linkTypes":[{"id":"hdmi","name":"HDMI","color":"#fff\"><script>"}],
         "nodes":[
          {"kind":"device","id":"pp","role":"switch","template":"patch-panel","name":"Patch panel","showPortRow":true,
           "ports":[{"id":"s01","label":"01S"},{"id":"d01","label":"01D"}]},
          {"kind":"device","id":"nas","role":"nas","name":"nas.secret-home.org","vlan":"lan","ports":[{"id":"eth0"}],
           "ssids":[{"name":"Smith Family","redactedName":"Home","vlan":"lan"}]},
          {"kind":"device","id":"phone","role":"other","name":"phone"},
          {"kind":"device","id":"tablet","role":"other","name":"tablet"}],
         "links":[
          {"id":"nas-secret-home-org","kind":"cable","a":{"node":"pp","port":"d01"},"b":{"node":"nas","port":"eth0"}},
          {"id":"w1","kind":"wireless","a":{"node":"nas"},"b":{"node":"phone"},"label":"Smith Family"},
          {"id":"w2","kind":"wireless","a":{"node":"nas"},"b":{"node":"tablet"},"label":"Smith Family 5 GHz"}]}
        """;

    [Fact]
    public void A_redacted_svg_hides_the_domain_in_tooltips_and_link_keys_and_the_ssid_in_a_longer_label()
    {
        var p = ProjectJson.Deserialize(Lab);
        var svg = SvgExporter.Export(p, new ExportOptions { Redacted = true });
        Assert.DoesNotContain("secret-home", svg);     // a patch panel jack's tooltip names the device at its other end
        Assert.DoesNotContain("data-cable", svg);      // a link's key is the editor's, and can hold a host name
        Assert.DoesNotContain("Smith Family", svg);
        var redacted = new RenderContext(p, new RenderOptions { Redacted = true });
        Assert.Equal("Home", redacted.LinkLabel(p.Links[1]));
        Assert.Equal("Home 5 GHz", redacted.LinkLabel(p.Links[2]));
        Assert.Equal("Smith Family 5 GHz", new RenderContext(p, new RenderOptions { Redacted = false }).LinkLabel(p.Links[2]));
    }

    [Fact]
    public void A_colour_from_a_file_is_a_colour_or_the_default()
    {
        var p = ProjectJson.Deserialize(Lab);
        Assert.Equal("#58a6ff", p.Vlans[0].Color);
        Assert.Equal("#8d9aab", p.LinkTypes[0].Color);
        Assert.False(new SetVlan { Id = "lan", Props = new() { ["color"] = "url(https://evil.example/x)" } }.Apply(p).Ok);
        Assert.True(new SetVlan { Id = "lan", Props = new() { ["color"] = "#ff0000" } }.Apply(p).Ok);
    }
}
