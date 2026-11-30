namespace Loupedeck.CoFrancePlugin;

/// <summary>
/// A timer with three states. A press starts it, the next one brings it back to idle, whether it
/// is running or over, without starting it again.
/// </summary>
public sealed class CountdownTimer(TimeSpan duration)
{
    /// <summary>How long it shows that it is over, if nobody presses it.</summary>
    public static readonly TimeSpan OverDuration = TimeSpan.FromSeconds(30);

    private readonly Lock _lock = new();
    private DateTime? _end;

    public TimeSpan Duration { get; } = duration;

    public void Press(DateTime now)
    {
        lock (this._lock)
        {
            this._end = this.Remaining(now) is null ? now + this.Duration : null;
        }
    }

    /// <summary>Null when idle, zero or less when over.</summary>
    public TimeSpan? Remaining(DateTime now)
    {
        lock (this._lock)
        {
            if (this._end is { } end && now - end >= OverDuration)
            {
                this._end = null;
            }

            return this._end - now;
        }
    }
}

/// <summary>Timers of 1, 2 and 3 minutes. CoFrance offers no way to start its own one.</summary>
public class TimerCommand : PluginDynamicCommand
{
    private const Int32 TickMs = 250;

    private readonly Dictionary<String, CountdownTimer> _timers = [];
    private readonly Timer _tick;
    private Int32 _isTicking;
    private readonly ImageKeeper _images;

    public TimerCommand()
    {
        this._images = new ImageKeeper(this.ActionImageChanged, (exception, message) => this.Plugin.Log.Warning(exception, message));

        // Only the image: without this, the name is written over it.
        this.IsWidget = true;
        this._tick = new Timer(_ => this.OnTick());

        foreach (var minutes in new[] { 1, 2, 3 })
        {
            this._timers[$"{minutes}"] = new CountdownTimer(TimeSpan.FromMinutes(minutes));
            this.AddParameter($"{minutes}", $"Timer {minutes} min", "Timers");
        }
    }

    public static BitmapImage Draw(CountdownTimer timer, DateTime now, Int32 width, Int32 height)
    {
        using var builder = new BitmapBuilder(width, height);
        var remaining = timer.Remaining(now);

        if (remaining is null)
        {
            builder.Clear(new BitmapColor(112, 163, 203));
            builder.DrawText($"{timer.Duration.TotalMinutes:0}'", 0, height / 10, width, height / 2, new BitmapColor(25, 35, 45), height * 4 / 10);
            builder.DrawText("TIMER", 0, height * 6 / 10, width, height * 3 / 10, new BitmapColor(25, 35, 45), height * 17 / 100);
            return builder.ToImage();
        }

        var left = remaining.Value;

        if (left <= TimeSpan.Zero)
        {
            var isLit = now.Millisecond < 500;
            builder.Clear(isLit ? new BitmapColor(220, 25, 35) : new BitmapColor(255, 205, 0));
            builder.DrawText("0:00", 0, 0, width, height, isLit ? BitmapColor.White : BitmapColor.Black, height * 34 / 100);
            return builder.ToImage();
        }

        // Rounded up, so that it starts at the full time and ends on zero.
        var seconds = (Int32)Math.Ceiling(left.TotalSeconds);
        builder.Clear(seconds <= 10 ? new BitmapColor(240, 112, 0) : new BitmapColor(11, 125, 54));
        builder.DrawText($"{seconds / 60}:{seconds % 60:00}", 0, 0, width, height * 8 / 10, BitmapColor.White, height * 34 / 100);
        builder.FillRectangle(width / 10, height * 8 / 10, width * 8 / 10, height / 14, new BitmapColor(0, 0, 0, 110));
        builder.FillRectangle(width / 10, height * 8 / 10, (Int32)(width * 8 / 10 * (left / timer.Duration)), height / 14, BitmapColor.White);
        return builder.ToImage();
    }

    protected override Boolean OnLoad()
    {
        this._images.Start();
        return true;
    }

    protected override Boolean OnUnload()
    {
        this._images.Stop();
        this._tick.Change(Timeout.Infinite, Timeout.Infinite);
        Interlocked.Exchange(ref this._isTicking, 0);
        return true;
    }

    protected override void RunCommand(String actionParameter)
    {
        if (!this._timers.TryGetValue(actionParameter ?? "", out var timer))
        {
            return;
        }

        timer.Press(DateTime.UtcNow);
        this.ActionImageChanged(actionParameter);

        if (Interlocked.Exchange(ref this._isTicking, 1) == 0)
        {
            this._tick.Change(TickMs, TickMs);
        }
    }

    protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) => $"Timer {actionParameter} min";

    protected override BitmapImage? GetCommandImage(String actionParameter, PluginImageSize imageSize) =>
        this._images.Get(actionParameter, () => this.Draw(actionParameter, imageSize));

    private BitmapImage? Draw(String? actionParameter, PluginImageSize imageSize)
    {
        if (!this._timers.TryGetValue(actionParameter ?? "", out var timer))
        {
            return null;
        }

        using var size = new BitmapBuilder(imageSize);
        return Draw(timer, DateTime.UtcNow, size.Width, size.Height);
    }

    private void OnTick()
    {
        var now = DateTime.UtcNow;

        if (this._timers.Values.All(timer => timer.Remaining(now) is null))
        {
            this._tick.Change(Timeout.Infinite, Timeout.Infinite);
            Interlocked.Exchange(ref this._isTicking, 0);
        }

        foreach (var id in this._timers.Keys)
        {
            this.ActionImageChanged(id);
        }
    }
}
