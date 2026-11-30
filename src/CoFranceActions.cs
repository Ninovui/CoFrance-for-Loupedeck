namespace Loupedeck.CoFrancePlugin;

/// <param name="Path">Path of the CoFrance API.</param>
/// <param name="Icon">Name of the embedded icon.</param>
public sealed record CoFranceAction(String Id, String Name, String Group, String Path, String Icon);

/// <summary>The actions of the Stream Deck plugin, with one speed vector action per length.</summary>
public static class CoFranceActions
{
    private const String Tools = "Tools";
    private const String Vectors = "Speed Vector";
    private const String Rings = "Range Rings";
    private const String Filters = "Filters";
    private const String Windows = "Windows";

    public static IReadOnlyList<CoFranceAction> All { get; } =
    [
        new("qdm", "Activate QDM", Tools, "qdm/activate", "qdm"),
        new("sep", "Activate SEP", Tools, "sep/activate", "sep"),
        new("clearscreen", "Clear Screen Objects", Tools, "screen/clear", "clearscreen"),
        new("clearconflictgroup", "Clear Conflict Group", Tools, "conflict/clear", "clearconflictgroup"),
        new("centerscreen", "Center View", Tools, "screen/center", "centerscreen"),
        new("configstd", "Conf STD", Tools, "conf/std", "config-std"),

        new("speedvector0", "Speed Vector On/Off", Vectors, "speedvector/set?length=0", "speedvector"),
        new("speedvector1", "Speed Vector 1'", Vectors, "speedvector/set?length=1", "speedvector-1"),
        new("speedvector2", "Speed Vector 2'", Vectors, "speedvector/set?length=2", "speedvector-2"),
        new("speedvector3", "Speed Vector 3'", Vectors, "speedvector/set?length=3", "speedvector-3"),
        new("speedvector4", "Speed Vector 4'", Vectors, "speedvector/set?length=4", "speedvector-4"),
        new("speedvector5", "Speed Vector 5'", Vectors, "speedvector/set?length=5", "speedvector-5"),
        new("speedvector6", "Speed Vector 6'", Vectors, "speedvector/set?length=6", "speedvector-6"),

        new("rangeringstoggle", "Toggle Range Rings", Rings, "rangerings/toggle", "rangerings-toggle"),
        new("rangeringsadd", "Add Range Ring", Rings, "rangerings/add", "rangerings-add"),
        new("rangeringsremove", "Remove Range Ring", Rings, "rangerings/remove", "rangerings-remove"),

        new("quicklook", "Quick Look", Filters, "filters/quicklook", "filters-quicklook"),
        new("toggleupperalt", "Toggle Upper Alt Filter", Filters, "filters/altitude/toggleupper", "filters-toggleupperalt"),
        new("increaseupperalt", "Increase Upper Alt Filter", Filters, "filters/altitude/update?lower=0&increase=1", "filters-increaseupperalt"),
        new("decreaseupperalt", "Decrease Upper Alt Filter", Filters, "filters/altitude/update?lower=0&increase=0", "filters-decreaseupperalt"),
        new("toggleloweralt", "Toggle Lower Alt Filter", Filters, "filters/altitude/togglelower", "filters-toggleloweralt"),
        new("increaseloweralt", "Increase Lower Alt Filter", Filters, "filters/altitude/update?lower=1&increase=1", "filters-increaseloweralt"),
        new("decreaseloweralt", "Decrease Lower Alt Filter", Filters, "filters/altitude/update?lower=1&increase=0", "filters-decreaseloweralt"),

        new("find", "Find", Windows, "find/open", "windows-find"),
        new("agenda", "Agenda", Windows, "agenda/open", "windows-agenda"),
        new("settings", "Settings", Windows, "settings/open", "windows-settings"),
        new("sectorlist", "Sector List", Windows, "sector/open", "windows-sectorlist"),
        new("cpdlclist", "CPDLC List", Windows, "cpdlc/open", "windows-cpdlclist"),
        new("holdinglist", "Holding List", Windows, "holding/open", "windows-holdinglist"),
        new("departurelist", "Departure List", Windows, "departure/open", "windows-departurelist"),
    ];
}
