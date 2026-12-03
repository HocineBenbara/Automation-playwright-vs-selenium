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
            await _page.WaitForTimeoutAsync(500);
            
            var searchBox = _page.Locator("input[aria-label='Search, Tell Me'], input[placeholder='Search']");
            await searchBox.FillAsync(featureName);
            await _page.WaitForTimeoutAsync(1000);
            
            var firstResult = _page.Locator("div[role='menuitem'], li[role='menuitem']").First;
            await firstResult.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}