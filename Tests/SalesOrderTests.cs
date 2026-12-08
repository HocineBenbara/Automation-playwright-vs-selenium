using Microsoft.Playwright;
using ERA.D365.Tests.Playwright.Helpers;
using ERA.D365.Tests.Playwright.Pages;
namespace ERA.D365.Tests.Playwright.Tests;
[TestFixture, Category("Business")]
public class SalesOrderTests : BaseTest
{
    [Test] public async Task TC007_To_TC009_Create_Release_Sales_Order()
    {
        Api = await BusinessCentralApi.ConnectAsync();
        var name = TestDataGenerator.CustomerName();
        Assert.That(await Api.FindAsync("customers","displayName",name), Is.Empty);
        Cleanup.Register(name, () => Api.DeleteOwnedAsync("customers","displayName",name));
        await NavigateAndLogin();
        var role = new RoleCenterPage(Page);
        await role.NavigateToAsync("Customers");
        await new CustomerPage(Page).CreateCustomerAsync(name,"Montreal");
        await role.NavigateToAsync("Sales Orders");
        var order = new SalesOrderPage(Page);
        // Dedicated customer uniquely identifies this test's single order.
        Cleanup.Register("Order for " + name, () => Api.DeleteOwnedAsync("salesOrders","customerName",name));
        await order.CreateOrderAsync(name);
        await order.AddLineAsync(BusinessCentralApi.Required("D365_ITEM_NO"),5);
        await order.ReleaseOrderAsync();
        await Expect(Page.GetByLabel("Status",new() { Exact=true })).ToHaveValueAsync("Released");
        Assert.That(await Api.FindAsync("salesOrders","customerName",name), Has.Length.EqualTo(1));
        await CaptureAsync("order-released");
    }
}
