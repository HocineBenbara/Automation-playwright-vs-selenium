using Microsoft.Playwright;
using NUnit.Framework;
using System.IO;
using System.Threading.Tasks;
using ERA.D365.Tests.Playwright.Pages;
using DotNetEnv;

namespace ERA.D365.Tests.Playwright.Tests
{
    [TestFixture]
    public class SalesOrderTests : BaseTest
    {
        private RoleCenterPage _roleCenter;
        private SalesOrderPage _salesOrderPage;

        [SetUp]
        public void SetUp()
        {
            _roleCenter = new RoleCenterPage(Page);
            _salesOrderPage = new SalesOrderPage(Page);
        }

        [Test]
        public async Task TC007_To_TC010_Create_Release_Sales_Order()
        {
            await NavigateAndLogin();
            await _roleCenter.NavigateToAsync("Sales Orders");
            
            // TC007: Create Order
            await _salesOrderPage.CreateOrderAsync("Adatum Corporation"); // Use existing demo customer
            
            // TC008: Add Line
            await _salesOrderPage.AddLineAsync("1000", 5); // Item 1000, Qty 5
            
            await Page.ScreenshotAsync(new PageScreenshotOptions { 
                Path = Path.Combine(ScreenshotsFolder, "tc008-add-line.png"), FullPage = true 
            });

            // TC009: Release
            await _salesOrderPage.ReleaseOrderAsync();
            
            string status = await _salesOrderPage.GetStatusAsync();
            
            await Page.ScreenshotAsync(new PageScreenshotOptions { 
                Path = Path.Combine(ScreenshotsFolder, "tc010-released-order.png"), FullPage = true 
            });

            // Assertion
            Assert.That(status, Is.EqualTo("Released"), "Order status should be Released");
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