using Microsoft.Playwright;
using ERA.D365.Tests.Playwright.Helpers;
using ERA.D365.Tests.Playwright.Pages;
namespace ERA.D365.Tests.Playwright.Tests;
[TestFixture, Category("Business")]
public class CustomerTests : BaseTest
{
    private async Task<string> CreateAsync()
    {
        Api = await BusinessCentralApi.ConnectAsync();
        var name = TestDataGenerator.CustomerName();
        Assert.That(await Api.FindAsync("customers","displayName",name), Is.Empty);
        Cleanup.Register(name, () => Api.DeleteOwnedAsync("customers","displayName",name));
        await NavigateAndLogin();
        await new RoleCenterPage(Page).NavigateToAsync("Customers");
        await new CustomerPage(Page).CreateCustomerAsync(name,"Montreal");
        return name;
    }
    [Test] public async Task TC003_Create_New_Customer()
    {
        var name = await CreateAsync();
        await Expect(Page.GetByText(name,new() { Exact=true }).First).ToBeVisibleAsync();
        Assert.That(await Api!.FindAsync("customers","displayName",name), Has.Length.EqualTo(1));
        await CaptureAsync("customer-created");
    }
    [Test] public async Task TC006_Block_Customer()
    {
        var name = await CreateAsync();
        await new CustomerPage(Page).BlockCustomerAsync();
        var rows = await Api!.FindAsync("customers","displayName",name);
        Assert.That(rows, Has.Length.EqualTo(1));
        Assert.That(rows[0].GetProperty("blocked").GetString(), Is.EqualTo("All").IgnoreCase);
        await CaptureAsync("customer-blocked");
    }
}
