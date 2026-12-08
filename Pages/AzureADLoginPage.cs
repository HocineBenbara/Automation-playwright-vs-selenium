using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ERA.D365.Tests.Playwright.Pages
{
    /// <summary>
    /// Page Object Model for Microsoft Entra ID (Azure AD) Login.
    /// Handles the authentication flow for Dynamics 365.
    /// </summary>
    public class AzureADLoginPage
    {
        private readonly IPage _page;

        // Azure AD Login Selectors
        private ILocator UsernameInput => _page.Locator("#i0116");
        private ILocator NextButton => _page.Locator("#idSIButton9");
        private ILocator PasswordInput => _page.Locator("#i0118");
        private ILocator SignInButton => _page.Locator("#idSIButton9");
        private ILocator StaySignedInButton => _page.Locator("#idSIButton9");

        public AzureADLoginPage(IPage page)
        {
            _page = page;
        }

        public async Task LoginAsync(string username, string password)
        {
            // 1. Wait for the username field to be visible
            await UsernameInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
            
            // 2. Fill username and click Next
            await UsernameInput.FillAsync(username);
            await NextButton.ClickAsync();

            // 3. Wait for password field, fill it, and click Sign In
            await PasswordInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            await PasswordInput.FillAsync(password);
            await SignInButton.ClickAsync();

            // 4. Handle the optional "Stay signed in?" prompt
            try
            {
                await _page.GetByText("Stay signed in?", new() { Exact = true }).WaitForAsync(new() 
                { 
                    State = WaitForSelectorState.Visible,
                    Timeout = 3000
                });
                await StaySignedInButton.ClickAsync();
            }
            catch (System.TimeoutException)
            {
                // Prompt did not appear, which is expected behavior
            }

            // 5. Wait for the D365 application to load.
            // IMPORTANT: Use 'Load' instead of 'NetworkIdle' to avoid telemetry timeout issues.
            await _page.WaitForLoadStateAsync(LoadState.Load);
        }

        public bool IsLoggedIn()
        {
            return _page.Url.Contains("dynamics.com") || _page.Url.Contains("businesscentral");
        }
    }
}