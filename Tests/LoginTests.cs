using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using ERA.D365.Tests.Playwright.Pages;
using DotNetEnv;

namespace ERA.D365.Tests.Playwright.Tests
{
    [TestFixture]
    public class LoginTests : PageTest
    {
        private AzureADLoginPage _loginPage;
        private TestReportGenerator _reportGenerator;
        private Stopwatch _stopwatch;
        
        private readonly string _screenshotsFolder = Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\screenshots\"));

        [SetUp]
        public void SetUp()
        {
            Env.Load();
            _loginPage = new AzureADLoginPage(Page);
            _reportGenerator = new TestReportGenerator(_screenshotsFolder);
            _stopwatch = Stopwatch.StartNew();
            
            if (!Directory.Exists(_screenshotsFolder))
            {
                Directory.CreateDirectory(_screenshotsFolder);
            }
            
            foreach (string file in Directory.GetFiles(_screenshotsFolder, "*.png"))
            {
                File.Delete(file);
            }
        }

        [TearDown]
        public void TearDown()
        {
            _stopwatch.Stop();
            string duration = $"{_stopwatch.Elapsed.TotalSeconds:F1}s";
            
            _reportGenerator.GenerateReport(
                testName: "Test_AzureAD_Login_And_Logout_Flow",
                isPassed: TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed,
                duration: duration,
                errorMessage: TestContext.CurrentContext.Result.Message
            );
        }

        [Test]
        public async Task Test_AzureAD_Login_And_Logout_Flow()
        {
            string username = Env.GetString("D365_USERNAME");
            string password = Env.GetString("D365_PASSWORD");
            string targetUrl = Env.GetString("D365_URL");

            Assert.That(username, Is.Not.Null.And.Not.Empty, "D365_USERNAME is missing in .env");
            Assert.That(password, Is.Not.Null.And.Not.Empty, "D365_PASSWORD is missing in .env");

            try
            {
                // STEP 1: Login
                await Page.GotoAsync(targetUrl, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle,
                    Timeout = 30000
                });

                await _loginPage.LoginAsync(username, password);

                bool isLoggedIn = _loginPage.IsLoggedIn();
                Assert.That(isLoggedIn, Is.True, "User should be successfully logged into D365");
                
                await Page.WaitForURLAsync("**/*businesscentral.dynamics.com/**", new() { Timeout = 10000 });
                await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Page.WaitForTimeoutAsync(2000);
                
                await Page.ScreenshotAsync(new PageScreenshotOptions 
                { 
                    Path = Path.Combine(_screenshotsFolder, "01-login-success.png"), 
                    FullPage = true 
                });

                Console.WriteLine("Login screenshot captured - Dashboard fully loaded");

                // STEP 2: Logout - Force complete session destruction
                // 2a. Trigger logout URL
                await Page.GotoAsync("https://businesscentral.dynamics.com/?logout=true", new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.Load, 
                    Timeout = 15000
                });
                await Page.WaitForTimeoutAsync(2000);
                
                // 2b. Clear all cookies to destroy session
                await Context.ClearCookiesAsync();
                
                // 2c. Navigate back to D365 - this should force Azure AD login page
                await Page.GotoAsync(targetUrl, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.Load,
                    Timeout = 15000
                });
                
                // 2d. Wait for Azure AD login page to appear (field #i0116)
                await Page.WaitForSelectorAsync("#i0116", new() { Timeout = 10000 });
                await Page.WaitForTimeoutAsync(1500);
                
                // 2e. Capture screenshot of the login page
                await Page.ScreenshotAsync(new PageScreenshotOptions 
                { 
                    Path = Path.Combine(_screenshotsFolder, "02-logout-success.png"), 
                    FullPage = true 
                });

                Console.WriteLine("Logout screenshot captured - Login page visible");
                Console.WriteLine($"Current URL: {Page.Url}");
            }
            catch (System.Exception) 
            {
                await Page.ScreenshotAsync(new PageScreenshotOptions 
                { 
                    Path = Path.Combine(_screenshotsFolder, "99-test-failed-debug.png"), 
                    FullPage = true 
                });
                throw; 
            }
        }
    }
}