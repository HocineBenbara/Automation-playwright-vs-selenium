using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using ERA.D365.Tests.Playwright.Helpers;
using ERA.D365.Tests.Playwright.Pages;
using System.Diagnostics;
using System.Net;
namespace ERA.D365.Tests.Playwright.Tests;
[NonParallelizable]
public class BaseTest : PageTest
{
    protected TestDataCleanup Cleanup = null!;
    protected BusinessCentralApi? Api;
    protected string ScreenshotsFolder = null!;
    private Stopwatch timer = null!;
    private string evidenceId = null!;
    private static string ResultsRoot => Path.Combine(FindProjectRoot(), "Test_Results");
    private static string FindProjectRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            for (DirectoryInfo? dir = new(start); dir != null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "ERA.D365.Tests.Playwright.csproj")))
                    return dir.FullName;
        throw new DirectoryNotFoundException("Cannot locate ERA.D365.Tests.Playwright.csproj.");
    }
    private static string SafeName(string name) => string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        RecordVideoDir = Path.Combine(ResultsRoot, "Videos", "_pending"),
        RecordVideoSize = new() { Width = 1280, Height = 720 }
    };
    [SetUp]
    public void BaseSetUp()
    {
        Cleanup = new(); Api = null; timer = Stopwatch.StartNew();
        evidenceId = $"{SafeName(TestContext.CurrentContext.Test.Name)}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}_{Guid.NewGuid().ToString("N")[..8]}";
        ScreenshotsFolder = Path.Combine(ResultsRoot, "Screenshots", evidenceId);
        Directory.CreateDirectory(ScreenshotsFolder);
        Directory.CreateDirectory(Path.Combine(ResultsRoot, "Reports"));
        DotNetEnv.Env.NoClobber().TraversePath().Load();
    }
    protected async Task NavigateAndLogin()
    {
        await Page.GotoAsync(BusinessCentralApi.Required("D365_URL"), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await new AzureADLoginPage(Page).LoginAsync(BusinessCentralApi.Required("D365_USERNAME"), BusinessCentralApi.Required("D365_PASSWORD"));
        await Page.WaitForURLAsync("https://businesscentral.dynamics.com/**");
    }
    protected Task CaptureAsync(string name) => Page.ScreenshotAsync(new() { Path = Path.Combine(ScreenshotsFolder, $"{evidenceId}_{SafeName(name)}.png"), FullPage = true });
    [TearDown]
    public async Task BaseTearDown()
    {
        var result = TestContext.CurrentContext.Result;
        var errors = new List<string>();
        if (result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            try { await CaptureAsync("failure"); } catch (Exception ex) { errors.Add("Screenshot: " + ex.Message); }
        try { errors.AddRange(await Cleanup.RunAsync()); } catch (Exception ex) { errors.Add("Cleanup: " + ex.Message); }
        finally { Api?.Dispose(); }
        var savedVideos = new List<string>();
        try
        {
            var videos = Page.Context.Pages.Select(p => p.Video).Where(v => v != null).ToArray();
            await Page.Context.CloseAsync();
            for (int i = 0; i < videos.Length; i++)
            {
                var path = Path.Combine(ResultsRoot, "Videos", $"{evidenceId}_page{i+1}.webm");
                await videos[i]!.SaveAsAsync(path);
                savedVideos.Add(path);
                await videos[i]!.DeleteAsync();
            }
        }
        catch (Exception ex) { errors.Add("Video: " + ex.Message); }
        timer.Stop();
        var status = errors.Count == 0 ? result.Outcome.Status.ToString() : "Failed";
        var finalVideos = new List<string>();
        foreach (var path in savedVideos)
        {
            var finalPath = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path) + $"_{status}.webm");
            File.Move(path, finalPath);
            finalVideos.Add(finalPath);
            TestContext.AddTestAttachment(finalPath);
        }
        string E(string? s) => WebUtility.HtmlEncode(s ?? "");
        var report = Path.Combine(ResultsRoot, "Reports", $"{evidenceId}_{status}.html");
        string Relative(string path) => E(Path.GetRelativePath(Path.GetDirectoryName(report)!, path).Replace('\\', '/'));
        var images = string.Join("", Directory.GetFiles(ScreenshotsFolder, "*.png").Select(x => $"<p><img style='max-width:100%' src='{Relative(x)}'></p>"));
        var links = string.Join("", finalVideos.Select(x => $"<p><a href='{Relative(x)}'>{E(Path.GetFileName(x))}</a></p>"));
        File.WriteAllText(report, $"<!doctype html><meta charset='utf-8'><h1>{E(TestContext.CurrentContext.Test.Name)}</h1><p>{E(status)} | {timer.Elapsed.TotalSeconds:F1}s</p><pre>{E(result.Message)}\n{E(string.Join("\n", errors))}</pre>{links}{images}");
        TestContext.AddTestAttachment(report);
        if (errors.Count > 0) Assert.Fail(string.Join("\n", errors));
    }
}
