namespace Loupedeck.CoFrancePlugin;

using System.Collections.Concurrent;

/// <summary>
/// One command for the whole API: every entry of <see cref="CoFranceActions"/> is one of its
/// parameters, shown by the Loupedeck software as a separate action. A button tells for a
/// moment, in a frame, that its action failed or went to another EuroScope.
/// </summary>
public class CoFranceCommand : PluginDynamicCommand
{
    private static readonly TimeSpan NoticeDuration = TimeSpan.FromSeconds(3);

    private readonly Dictionary<String, CoFranceAction> _actions = CoFranceActions.All.ToDictionary(action => action.Id);
    private readonly ConcurrentDictionary<String, (String Text, Boolean IsError, Int64 Number)> _notices = new();
    private Int64 _number;

    private readonly ImageKeeper _images;

    public CoFranceCommand()
    {
        this._images = new ImageKeeper(this.ActionImageChanged, (exception, message) => this.Plugin.Log.Warning(exception, message));

        // Only the image: without this, the name is written over it.
        this.IsWidget = true;
        foreach (var action in CoFranceActions.All)
        {
            this.AddParameter(action.Id, action.Name, action.Group);
        }
    }

    /// <param name="notice">Shown in a frame, red for an error and else orange.</param>
    public static BitmapImage Draw(CoFranceAction action, String? notice, Boolean isError, Int32 width, Int32 height)
    {
        using var builder = new BitmapBuilder(width, height);
        using var icon = BitmapImage.FromArray(ReadIcon(action.Icon));
        builder.Clear(BitmapColor.Black);
        builder.DrawImage(icon, 0, 0, width, height);

        if (notice is not null)
        {
            var color = isError ? new BitmapColor(215, 25, 25) : new BitmapColor(240, 130, 0);
            var thickness = Math.Max(3, width / 14);
            builder.FillRectangle(0, 0, width, thickness, color);
            builder.FillRectangle(0, 0, thickness, height, color);
            builder.FillRectangle(width - thickness, 0, thickness, height, color);
            builder.FillRectangle(0, height * 62 / 100, width, height, color);
            builder.DrawText(notice, 2, height * 64 / 100, width - 4, height * 32 / 100, BitmapColor.White, Math.Max(8, Math.Min(height / 6, width * 14 / 10 / Math.Max(1, notice.Length))));
        }

        return builder.ToImage();
    }

    /// <summary>What the button says, null when all is well.</summary>
    public static (String Text, Boolean IsError)? Notice(ApiState state, String? error) => (state, error) switch
    {
        (ApiState.NoEuroScope, _) => ("EUROSCOPE ?", true),
        (ApiState.NoApi, _) => ("COFRANCE ?", true),
        (ApiState.OtherProgram, _) => ("PORT 8080 ?", true),
        (_, not null) => ("ERREUR", true),
        (ApiState.OtherWindow, _) => ("AUTRE FENETRE", false),
        _ => null,
    };

    protected override Boolean OnUnload()
    {
        this._images.Stop();
        return true;
    }

    protected override Boolean OnLoad()
    {
        this._images.Start();
        this.Plugin.Log.Info($"{this._actions.Count} CoFrance actions loaded.");
        return true;
    }

    protected override void RunCommand(String actionParameter)
    {
        if (this._actions.TryGetValue(actionParameter ?? "", out var action))
        {
            // Never wait for EuroScope on the thread of the service.
            _ = Task.Run(() => this.RunAsync(action));
        }
    }

    protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
        this._actions.TryGetValue(actionParameter ?? "", out var action) ? action.Name : "CoFrance";

    protected override BitmapImage? GetCommandImage(String actionParameter, PluginImageSize imageSize) =>
        this._images.Get(actionParameter, () => this.Draw(actionParameter, imageSize));

    private BitmapImage? Draw(String? actionParameter, PluginImageSize imageSize)
    {
        if (!this._actions.TryGetValue(actionParameter ?? "", out var action))
        {
            return null;
        }

        using var size = new BitmapBuilder(imageSize);
        return this._notices.TryGetValue(action.Id, out var notice)
            ? Draw(action, notice.Text, notice.IsError, size.Width, size.Height)
            : Draw(action, null, false, size.Width, size.Height);
    }

    private static Byte[] ReadIcon(String name)
    {
        using var stream = typeof(CoFranceCommand).Assembly.GetManifestResourceStream($"Icons.{name}.png")
            ?? throw new InvalidOperationException($"Missing icon {name}.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private async Task RunAsync(CoFranceAction action)
    {
        try
        {
            var state = ApiOwner.Find();
            var error = state is ApiState.Ready or ApiState.OtherWindow
                ? await ((CoFrancePlugin)this.Plugin).Client.PostAsync(action.Path).ConfigureAwait(false)
                : state.ToString();

            // Each action is in the log: CoFrance doesn't tell what it did with it.
            this.Plugin.Log.Info($"{action.Name}: {state}, {error ?? "accepted by CoFrance"}");

            if (Notice(state, error) is not { } notice)
            {
                return;
            }

            var shown = (notice.Text, notice.IsError, Interlocked.Increment(ref this._number));
            this._notices[action.Id] = shown;
            this.ActionImageChanged(action.Id);
            await Task.Delay(NoticeDuration).ConfigureAwait(false);

            // Unless another one came since.
            if (this._notices.TryRemove(new KeyValuePair<String, (String, Boolean, Int64)>(action.Id, shown)))
            {
                this.ActionImageChanged(action.Id);
            }
        }
        catch (Exception ex)
        {
            this.Plugin.Log.Error(ex, $"{action.Name} failed.");
        }
    }
}
