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

        [SetUp]
        public void BaseSetUp()
        {
            Env.Load();
            ScreenshotsFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\screenshots\"));
            ReportGenerator = new TestReportGenerator(ScreenshotsFolder);
            Stopwatch = Stopwatch.StartNew();

            if (!Directory.Exists(ScreenshotsFolder))
                Directory.CreateDirectory(ScreenshotsFolder);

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
        }
    }
}