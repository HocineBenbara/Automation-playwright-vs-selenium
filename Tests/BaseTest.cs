using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Diagnostics;
using System.IO;
using ERA.D365.Tests.Playwright.Pages;
using DotNetEnv;

namespace ERA.D365.Tests.Playwright.Tests
{
    public class BaseTest : PageTest
    {
        protected TestReportGenerator ReportGenerator;
        protected Stopwatch Stopwatch;
        protected string ScreenshotsFolder;
        protected string VideosFolder;

        // 1. Configuration du contexte : Enregistrement vidéo de TOUS les tests
        // Cette méthode PEUT être surchargée dans Playwright NUnit
        public override BrowserNewContextOptions ContextOptions() => new()
        {
            RecordVideoDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "videos"),
            RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 }
        };

        [SetUp]
        public void BaseSetUp()
        {
            Env.Load();
            ScreenshotsFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\screenshots\"));
            VideosFolder = Path.Combine(TestContext.CurrentContext.TestDirectory, "videos");
            
            ReportGenerator = new TestReportGenerator(ScreenshotsFolder);
            Stopwatch = Stopwatch.StartNew();

            if (!Directory.Exists(ScreenshotsFolder))
                Directory.CreateDirectory(ScreenshotsFolder);
            
            if (!Directory.Exists(VideosFolder))
                Directory.CreateDirectory(VideosFolder);

            foreach (string file in Directory.GetFiles(ScreenshotsFolder, "*.png"))
                File.Delete(file);
        }

        [TearDown]
        public void BaseTearDown()
        {
            Stopwatch.Stop();
            ReportGenerator.GenerateReport(
                TestContext.CurrentContext.Test.Name,
                TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed,
                $"{Stopwatch.Elapsed.TotalSeconds:F1}s",
                TestContext.CurrentContext.Result.Message
            );

            TestContext.Out.WriteLine($"💾 Vidéo enregistrée dans : {VideosFolder}");
        }
    }
}