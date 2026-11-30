namespace CoFranceTests;

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using Loupedeck;
using Loupedeck.CoFrancePlugin;

public static class Checks
{
    private static int failures;

    /// <param name="args">Optional: Stream Deck sources to compare with, output folder for the rendered buttons.</param>
    public static int Run(string[] args)
    {
        var actions = CoFranceActions.All;
        Check("unique ids", actions.Select(a => a.Id).Distinct().Count() == actions.Count);
        Check("unique paths", actions.Select(a => a.Path).Distinct().Count() == actions.Count);

        var images = actions.Select(a => CoFranceCommand.Draw(a, null, false, 90, 90)).ToList();
        images.Add(CoFranceCommand.Draw(actions[0], "EUROSCOPE ?", true, 90, 90));
        images.Add(CoFranceCommand.Draw(actions[0], "COFRANCE ?", true, 90, 90));
        images.Add(CoFranceCommand.Draw(actions[0], "PORT 8080 ?", true, 90, 90));
        images.Add(CoFranceCommand.Draw(actions[0], "ERREUR", true, 90, 90));
        images.Add(CoFranceCommand.Draw(actions[0], "AUTRE FENETRE", false, 90, 90));
        Check("nothing open", ApiOwner.Judge(null, []) == ApiState.NoEuroScope);
        Check("CoFrance not loaded", ApiOwner.Judge(null, [7]) == ApiState.NoApi);
        Check("port taken by another program", ApiOwner.Judge(9, [7]) == ApiState.OtherProgram);
        Check("one EuroScope", ApiOwner.Judge(7, [7]) == ApiState.Ready);
        Check("two, the first has the port", ApiOwner.Judge(7, [8, 7]) == ApiState.OtherWindow);
        Check("sent to the other window, with a notice", CoFranceCommand.Notice(ApiState.OtherWindow, null) == ("AUTRE FENETRE", false) && CoFranceCommand.Notice(ApiState.Ready, null) is null && CoFranceCommand.Notice(ApiState.Ready, "x") == ("ERREUR", true));
        var listening = new TcpListener(IPAddress.Loopback, 0);
        listening.Start();
        var ownPort = ((IPEndPoint)listening.LocalEndpoint).Port;
        Check("finds who listens", ApiOwner.Listener(ownPort) == Environment.ProcessId);
        listening.Stop();
        Check("nobody listens", ApiOwner.Listener(ownPort) is null);
        Check("every icon draws", images.All(i => i.Width == 90 && i.Height == 90));

        if (args.Length > 0)
        {
            var original = Directory.GetFiles(args[0], "*.ts")
                .SelectMany(f => Regex.Matches(File.ReadAllText(f), "127.0.0.1:8080/api/([^`]+)`").Select(m => m.Groups[1].Value))
                .SelectMany(p => p.Contains("${length}") ? Enumerable.Range(0, 7).Select(n => p.Replace("${length}", $"{n}")) : [p])
                .ToHashSet();
            Check($"same {original.Count} requests as Stream Deck", original.SetEquals(actions.Select(a => a.Path)));
        }

        if (args.Length > 1)
        {
            using var sheet = new BitmapBuilder(900, 90 * ((images.Count + 9) / 10));

            for (var i = 0; i < images.Count; i++)
            {
                sheet.DrawImage(images[i], 90 * (i % 10), 90 * (i / 10));
            }

            File.WriteAllBytes(Path.Combine(args[1], "cofrance.png"), sheet.ToArray(BitmapImageFormat.Png));
        }

        TimerChecks(args.Length > 1 ? args[1] : null);
        ClientChecks().GetAwaiter().GetResult();
        Console.WriteLine(failures == 0 ? "ALL OK" : $"{failures} FAILED");
        return failures;
    }

    private static void Check(string name, bool ok)
    {
        failures += ok ? 0 : 1;
        Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}");
    }

    private static void TimerChecks(string? folder)
    {
        var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var timer = new CountdownTimer(TimeSpan.FromMinutes(2));
        Check("idle", timer.Remaining(now) is null);
        timer.Press(now);
        Check("counts down", timer.Remaining(now.AddSeconds(30)) == TimeSpan.FromSeconds(90));
        timer.Press(now.AddSeconds(30));
        Check("a press while running goes back to idle", timer.Remaining(now.AddSeconds(30)) is null);
        timer.Press(now);
        Check("over", timer.Remaining(now.AddSeconds(125)) == TimeSpan.FromSeconds(-5));
        timer.Press(now.AddSeconds(125));
        Check("a press when over goes back to idle", timer.Remaining(now.AddSeconds(125)) is null);
        timer.Press(now);
        Check("idle by itself later", timer.Remaining(now.AddSeconds(155)) is null);
        timer.Press(now.AddSeconds(200));
        Check("starts again", timer.Remaining(now.AddSeconds(200)) == TimeSpan.FromMinutes(2));
        timer.Press(now.AddSeconds(200));

        var command = new TimerCommand();
        var images = new List<BitmapImage> { TimerCommand.Draw(timer, now, 90, 90) };
        timer.Press(now);
        images.AddRange(new[] { 0.0, 47, 113, 121, 121.7 }.Select(t => TimerCommand.Draw(timer, now.AddSeconds(t), 90, 90)));
        Check("timers draw", command is not null && images.All(i => i.Width == 90));

        if (folder is not null)
        {
            using var sheet = new BitmapBuilder(90 * images.Count, 90);

            for (var i = 0; i < images.Count; i++)
            {
                sheet.DrawImage(images[i], 90 * i, 0);
            }

            File.WriteAllBytes(Path.Combine(folder, "timers.png"), sheet.ToArray(BitmapImageFormat.Png));
        }
    }

    // Like CoFrance, the fake server reads once, answers and closes the connection.
    private static async Task ClientChecks()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var client = new CoFranceClient($"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/api/");

        async Task<(string Request, string? Error)> Exchange(string status, string body)
        {
            var post = client.PostAsync("filters/altitude/update?lower=1&increase=0");
            using var socket = await listener.AcceptTcpClientAsync();
            var buffer = new byte[4096];
            var read = await socket.GetStream().ReadAsync(buffer);
            await socket.GetStream().WriteAsync(Encoding.ASCII.GetBytes(
                $"HTTP/1.1 {status}\r\nContent-Type: application/json\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}"));
            socket.Close();
            return (Encoding.ASCII.GetString(buffer, 0, read), await post);
        }

        var (request, error) = await Exchange("200 OK", """{"status":"success"}""");
        Check("request line", request.StartsWith("POST /api/filters/altitude/update?lower=1&increase=0 HTTP/1.1\r\n"));
        Check("complete in one read", request.EndsWith("\r\n\r\n") && request.Contains("Content-Length: 0") && request.Contains("application/json"));
        Check("success", error is null);
        Check("tolerates a body that isn't JSON", (await Exchange("200 OK", "ok")).Error is null);
        Check("explicit refusal", (await Exchange("200 OK", """{"success":false}""")).Error is not null);
        Check("error status", (await Exchange("404 Not Found", """{"error":"Not found"}""")).Error?.Contains("404") == true);
        listener.Stop();
        Check("CoFrance not running", (await client.PostAsync("qdm/activate"))?.Contains("EuroScope") == true);
    }
}
