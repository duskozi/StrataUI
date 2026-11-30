using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using Strata.Gallery;

var outDir = Path.GetFullPath(args.Length > 0 ? args[0] : "screenshots");
Directory.CreateDirectory(outDir);

using var session = HeadlessUnitTestSession.StartNew(typeof(Entry));
await session.Dispatch(() =>
{
    var window = new MainWindow { Width = 1180, Height = 900 };
    window.Show();
    foreach (var title in MainWindow.PageTitles)
    {
        window.ShowPage(title);
        Dispatcher.UIThread.RunJobs();
        // Let animations (e.g. indeterminate progress) advance into view before capturing.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(30);
        var frame = window.CaptureRenderedFrame();
        var slug = System.Text.RegularExpressions.Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        var path = Path.Combine(outDir, $"{slug}.png");
#pragma warning disable CS0618 // the replacement overload is not in every 12.x release
        frame!.Save(path);
#pragma warning restore CS0618
        Console.WriteLine(path);
    }
    window.Close();
    return 0;
}, CancellationToken.None);

// The headless session can wait forever on running animations (e.g. indeterminate progress) at shutdown.
Environment.Exit(0);

internal static class Entry
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseSkia()
            .WithInterFont()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
