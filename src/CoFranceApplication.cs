namespace Loupedeck.CoFrancePlugin;

/// <summary>
/// The service requires a client application class. This plugin only talks to the local CoFrance
/// API and works whatever application has the focus, so it targets none.
/// </summary>
public class CoFranceApplication : ClientApplication
{
    protected override String GetProcessName() => "";

    protected override String GetBundleName() => "";
}
