using ERA.D365.Tests.Playwright.Helpers;
namespace ERA.D365.Tests.Playwright.Tests;
[TestFixture, Category("Unit")]
public class CleanupTests
{
    [Test] public async Task Cleanup_Continues_In_Reverse_Order()
    {
        var cleanup = new TestDataCleanup(); var order = new List<int>();
        cleanup.Register("first", () => { order.Add(1); return Task.CompletedTask; });
        cleanup.Register("second", () => { order.Add(2); throw new InvalidOperationException("expected"); });
        Assert.That(await cleanup.RunAsync(), Has.Count.EqualTo(1));
        Assert.That(order, Is.EqualTo(new[] {2,1}));
    }
    [Test] public void UniqueNames()
    {
        var first = TestDataGenerator.CustomerName();
        var second = TestDataGenerator.CustomerName();
        Assert.That(first, Is.Not.EqualTo(second));
    }
}
