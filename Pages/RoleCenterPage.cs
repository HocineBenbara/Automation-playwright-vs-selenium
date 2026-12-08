using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ERA.D365.Tests.Playwright.Pages
{
    public class RoleCenterPage
    {
        private readonly IPage _page;

        public RoleCenterPage(IPage page) { _page = page; }

        // Uses the "Tell Me" (Alt+Q) feature for robust navigation
        public async Task NavigateToAsync(string featureName)
        {
            await _page.Keyboard.PressAsync("Alt+Q");
            
            var searchBox = _page.Locator("input[aria-label='Search, Tell Me'], input[placeholder='Search']");
            await searchBox.FillAsync(featureName);
            
            var firstResult = _page.GetByRole(AriaRole.Menuitem, new() { Name = featureName, Exact = true });
            await firstResult.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        }
    }
}