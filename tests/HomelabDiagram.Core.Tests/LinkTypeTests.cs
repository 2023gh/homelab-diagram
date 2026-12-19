using HomelabDiagram.Core.Commands;
using HomelabDiagram.Core.Model;
using HomelabDiagram.Core.Templates;

namespace HomelabDiagram.Core.Tests;

/// <summary>Link types are stored in project and template files: they must survive saving, sharing and deleting.</summary>
public class LinkTypeTests
{
    private static readonly LinkType Hdmi = new() { Id = "hdmi", Name = "HDMI", Color = "#c678dd", Pattern = LinePattern.Solid, Width = 1.6, End = LinkEndMark.Arrow };

    private static Project Desk() => new()
    {
        Nodes =
        [
            new DeviceNode { Id = "pc", Name = "pc" },
            new DeviceNode { Id = "screen", Name = "screen" },
        ],
        LinkTypes = [Hdmi],
        HiddenLinkTypes = ["hdmi"],
        Links = [new Link { Id = "pc-screen", Kind = LinkKind.Console, Type = "hdmi", A = new PortRef("pc"), B = new PortRef("screen"), Label = "DP 1.4" }],
    };

    [Fact]
    public void A_project_keeps_its_link_types_and_their_links_through_saving()
    {
        var json = ProjectJson.Serialize(Desk());
        var back = ProjectJson.Deserialize(json);
        Assert.Equal([Hdmi], back.LinkTypes);
        Assert.Equal(["hdmi"], back.HiddenLinkTypes!);
        Assert.Equal(("hdmi", LinkKind.Console), (back.Links[0].Type, back.Links[0].Kind));
        Assert.False(back.Shows(back.Links[0]));
        // a project without link types writes no key for them
        Assert.DoesNotContain("linkTypes", ProjectJson.Serialize(new Project()));
    }

    [Fact]
    public void Deleting_a_link_type_keeps_its_links_as_console_links()
    {
        var r = new RemoveLinkType { Id = "hdmi" }.Apply(Desk());
        Assert.True(r.Ok);
        var link = Assert.Single(r.Project!.Links);
        Assert.Equal((LinkKind.Console, null, "DP 1.4"), (link.Kind, link.Type, link.Label));
        Assert.Empty(r.Project.LinkTypes);
        Assert.Null(r.Project.HiddenLinkTypes);
    }

    [Fact]
    public void Shared_link_types_read_back_and_bad_ones_are_refused_with_a_reason()
    {
        var shared = TemplateFile.Read(TemplateFile.WriteLinkTypes([Hdmi]));
        Assert.True(shared.Ok);
        Assert.Equal([Hdmi], shared.File!.LinkTypes);

        var read = TemplateFile.Read("""
            { "schemaVersion": 1, "linkTypes": [
                { "id": "usb", "name": "USB" },
                { "id": "thick", "name": "Thick", "width": 9 },
                { "id": "usb", "name": "USB again" },
                { "id": "odd", "name": "Odd", "pattern": "zigzag" }
            ] }
            """);
        Assert.Equal(["usb"], read.File!.LinkTypes.Select(t => t.Id));
        Assert.Equal(
        [
            "Link type “{0}” is not valid: {1}",
            "Link type “{0}” has the key “{1}” of a link type before it; kept the first.",
            "Link type “{0}” can't be read: {1}",
        ], read.Problems.Select(p => p.Text));
    }

    [Fact]
    public void Importing_keeps_the_projects_own_link_types_and_gives_a_taken_key_a_new_one()
    {
        var p = Desk();
        var restyled = new LinkType { Id = "video", Name = "hdmi", Color = "#e06c75" };   // the project's HDMI, another look
        var monitor = new LinkType { Id = "hdmi", Name = "Monitor cable" };                            // the project's key, another name
        var usb = new LinkType { Id = "usb", Name = "USB" };
        var result = LinkTypeImport.Into(p, [Hdmi with { Id = "copy" }, restyled, monitor, usb]);
        Assert.Equal((2, 1), (result.Added, result.Same));
        Assert.Equal(["hdmi"], result.Kept);
        Assert.Equal(["Monitor cable"], result.Renamed);
        var after = result.Command!.Apply(p).Project!;
        Assert.Equal(["hdmi", "hdmi-2", "usb"], after.LinkTypes.Select(t => t.Id));
        Assert.Equal(Hdmi, after.FindLinkType("hdmi"));
    }
}
