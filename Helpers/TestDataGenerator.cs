namespace ERA.D365.Tests.Playwright.Helpers;
public static class TestDataGenerator
{
    public static string CustomerName() => $"QA_{Guid.NewGuid():N}";
}
