using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ERA.D365.Tests.Playwright.Pages
{
    public class SalesOrderPage
    {
        private readonly IPage _page;

        public SalesOrderPage(IPage page) { _page = page; }

        public async Task CreateOrderAsync(string customerName)
        {
            await _page.GetByRole(AriaRole.Button, new() { Name = "New" }).ClickAsync();
            await _page.GetByLabel("Sell-to Customer Name").FillAsync(customerName);
            await _page.Keyboard.PressAsync("Tab"); // Trigger lookup
            await _page.WaitForTimeoutAsync(1000);
        }

        public async Task AddLineAsync(string itemNo, int quantity)
        {
            await _page.GetByLabel("No.", new() { Exact = true }).First.FillAsync(itemNo);
            await _page.Keyboard.PressAsync("Tab");
            await _page.WaitForTimeoutAsync(500);
            await _page.GetByLabel("Quantity").First.FillAsync(quantity.ToString());
            await _page.Keyboard.PressAsync("Tab");
        }

        public async Task ReleaseOrderAsync()
        {
            await _page.GetByRole(AriaRole.Button, new() { Name = "Release" }).ClickAsync();
            await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Release" }).ClickAsync();
            await _page.WaitForTimeoutAsync(1000);
        }

        public async Task<string> GetStatusAsync()
        {
            return await _page.GetByLabel("Status").InputValueAsync();
        }
    }
}