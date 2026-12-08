using Microsoft.Playwright;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace ERA.D365.Tests.Playwright.Tests;

[TestFixture]
[Category("Authentication")]
public class LoginTests : BaseTest
{
    private ILocator SearchButton => Page.GetByRole(
        AriaRole.Button,
        new()
        {
            NameRegex = new Regex(
                "^(Search|Rechercher)$",
                RegexOptions.IgnoreCase)
        });

    private ILocator AccountButton => Page.GetByRole(
        AriaRole.Button,
        new()
        {
            NameRegex = new Regex(
                "Account manager|Responsable de compte",
                RegexOptions.IgnoreCase)
        });

    private ILocator LogoutButton => Page.GetByText(
        new Regex(
            "^(Sign out|Se déconnecter)$",
            RegexOptions.IgnoreCase));

    [Test]
    public async Task TC001_Login()
    {
        await NavigateAndLogin();

        await Expect(SearchButton).ToBeVisibleAsync(
            new() { Timeout = 60000 });

        await Expect(AccountButton).ToBeVisibleAsync();

        await CaptureAsync("login_success");
    }

    [Test]
    public async Task TC002_Logout()
    {
        await NavigateAndLogin();

        await Expect(AccountButton).ToBeVisibleAsync(
            new() { Timeout = 60000 });

        await AccountButton.ClickAsync();

        await Expect(LogoutButton).ToBeVisibleAsync(
            new() { Timeout = 15000 });

        await CaptureAsync("before_logout");

        await LogoutButton.ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            new Regex(
                @"^https://login\.(microsoftonline|windows)\.com/"),
            new() { Timeout = 60000 });

        await Expect(AccountButton).Not.ToBeVisibleAsync();

        await CaptureAsync("logout_success");
    }
}