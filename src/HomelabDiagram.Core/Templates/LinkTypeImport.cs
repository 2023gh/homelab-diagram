using System.Collections.Immutable;
using HomelabDiagram.Core.Commands;
using HomelabDiagram.Core.Model;

namespace HomelabDiagram.Core.Templates;

/// <summary>New link types, and link types from a template file added to a project.</summary>
public static class LinkTypeImport
{
    /// <summary>A new link type called <paramref name="name"/>, with a key made from the name that the project doesn't use yet.</summary>
    public static LinkType New(Project p, string name) =>
        new() { Id = Ids.Unique(name, id => p.FindLinkType(id) is not null), Name = name };

    /// <param name="Command">One undo step that adds the new ones; null when there is nothing to add.</param>
    /// <param name="Added">How many are added.</param>
    /// <param name="Same">How many the project has already, with the same name and look.</param>
    /// <param name="Kept">Names of those the project has under the same name with another look: the project's own stay.</param>
    /// <param name="Renamed">Names of those added under another key, because the project uses theirs for a link type of another name.</param>
    public sealed record Result(Command? Command, int Added, int Same, ImmutableList<string> Kept, ImmutableList<string> Renamed);

    /// <summary>
    /// The link types of a template file, added to the project in one undo step. One the project has already (the same name
    /// and look, under any key) is left out; one with the name of a different one of the project is left out too, so the
    /// project's own stays and no two have one name; one whose key the project uses for another name gets a key of its own.
    /// </summary>
    public static Result Into(Project p, IEnumerable<LinkType> types)
    {
        var taken = p.LinkTypes.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        var have = p.LinkTypes.ToList();
        var commands = new List<Command>();
        var kept = ImmutableList.CreateBuilder<string>();
        var renamed = ImmutableList.CreateBuilder<string>();
        var same = 0;
        foreach (var t in types)
        {
            if (have.Any(h => h with { Id = t.Id } == t))
            {
                same++;
                continue;
            }
            if (have.Any(h => h.Name.Equals(t.Name, StringComparison.CurrentCultureIgnoreCase)))
            {
                kept.Add(t.Name);
                continue;
            }
            var id = taken.Contains(t.Id) ? Ids.Unique(t.Id, taken.Contains) : t.Id;
            if (id != t.Id) renamed.Add(t.Name);
            var add = t with { Id = id };
            taken.Add(id);
            have.Add(add);
            commands.Add(new AddLinkType { LinkType = add });
        }
        var command = commands.Count == 0 ? null : new Batch { Commands = [.. commands], Name = "Import link types" };
        return new(command, commands.Count, same, kept.ToImmutable(), renamed.ToImmutable());
    }
}
