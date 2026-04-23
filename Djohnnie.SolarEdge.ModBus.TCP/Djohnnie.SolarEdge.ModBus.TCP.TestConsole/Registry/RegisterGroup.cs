namespace Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Registry;

/// <summary>
/// A named, thematically-grouped collection of MODBUS register entries shown as a submenu.
/// </summary>
public sealed class RegisterGroup
{
    public string Name { get; }
    public string Description { get; }
    public IReadOnlyList<RegisterEntry> Entries { get; }
    public bool HasWritable => Entries.Any(e => e.Writable);

    public RegisterGroup(string name, string description, IEnumerable<RegisterEntry> entries)
    {
        Name = name;
        Description = description;
        Entries = entries.ToList();
    }
}
