namespace ERA.D365.Tests.Playwright.Helpers;
public sealed class TestDataCleanup
{
    private readonly Stack<(string Name, Func<Task> Action)> actions = new();
    public void Register(string name, Func<Task> action) => actions.Push((name, action));
    public async Task<List<string>> RunAsync()
    {
        var errors = new List<string>();
        while (actions.TryPop(out var entry))
        {
            try { await entry.Action(); TestContext.Progress.WriteLine($"Cleanup OK: {entry.Name}"); }
            catch (Exception ex) { errors.Add($"{entry.Name}: {ex.Message}"); }
        }
        return errors;
    }
}
