namespace Loupedeck.CoFrancePlugin;

public class CoFrancePlugin : Plugin
{
    /// <summary>Universal plugin: usable from any profile, not only when EuroScope has focus.</summary>
    public override Boolean HasNoApplication => true;

    public override Boolean UsesApplicationApiOnly => true;

    internal CoFranceClient Client { get; } = new();
}
