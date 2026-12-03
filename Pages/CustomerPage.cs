using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ERA.D365.Tests.Playwright.Pages
{
    public class CustomerPage
    {
        private readonly IPage _page;

        public CustomerPage(IPage page) { _page = page; }

        public async Task CreateCustomerAsync(string name, string city)
        {
            await _page.GetByRole(AriaRole.Button, new() { Name = "New" }).ClickAsync();
            await _page.GetByLabel("Name").FillAsync(name);
            await _page.GetByLabel("City").FillAsync(city);
            await _page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();
        }

        public async Task<bool> IsCustomerVisibleAsync(string name)
        {
            return await _page.GetByText(name).First.IsVisibleAsync();
        }

        public async Task BlockCustomerAsync()
        {
            await _page.GetByLabel("Blocked").ClickAsync();
            await _page.GetByRole(AriaRole.Menuitem, new() { Name = "All" }).ClickAsync();
            await _page.GetByRole(AriaRole.Button, new() { Name = "Yes" }).ClickAsync();
        }
    }
}