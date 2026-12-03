using Microsoft.Playwright;
using NUnit.Framework;
using System.IO;
using System.Threading.Tasks;
using ERA.D365.Tests.Playwright.Pages;
using DotNetEnv;

namespace ERA.D365.Tests.Playwright.Tests
{
    [TestFixture]
    public class CustomerTests : BaseTest
    {
        private RoleCenterPage _roleCenter;
        private CustomerPage _customerPage;

        [SetUp]
        public void SetUp()
        {
            _roleCenter = new RoleCenterPage(Page);
            _customerPage = new CustomerPage(Page);
        }

        [Test]
        public async Task TC003_Create_New_Customer()
        {
            await NavigateAndLogin();
            await _roleCenter.NavigateToAsync("Customers");
            
            await _customerPage.CreateCustomerAsync("Test Customer Automation", "Montreal");
            
            await Page.ScreenshotAsync(new PageScreenshotOptions { 
                Path = Path.Combine(ScreenshotsFolder, "tc003-create-customer.png"), FullPage = true 
            });
            
            Assert.That(await _customerPage.IsCustomerVisibleAsync("Test Customer Automation"), Is.True);
        }

        [Test]
        public async Task TC006_Block_Customer()
        {
            await NavigateAndLogin();
            await _roleCenter.NavigateToAsync("Customers");
            await _customerPage.CreateCustomerAsync("Block Test Customer", "Quebec");
            
            await _customerPage.BlockCustomerAsync();
            
            await Page.ScreenshotAsync(new PageScreenshotOptions { 
                Path = Path.Combine(ScreenshotsFolder, "tc006-block-customer.png"), FullPage = true 
            });
        }

        private async Task NavigateAndLogin()
        {
            string url = Env.GetString("D365_URL");
            string user = Env.GetString("D365_USERNAME");
            string pass = Env.GetString("D365_PASSWORD");
            
            await Page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 30000 });
            await new AzureADLoginPage(Page).LoginAsync(user, pass);
        }
    }
}