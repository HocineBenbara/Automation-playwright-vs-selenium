using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
namespace ERA.D365.Tests.Playwright.Helpers;
public sealed class BusinessCentralApi : IDisposable
{
    private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private readonly string root;
    private BusinessCentralApi(string root) => this.root = root;
    public static string Required(string key) => Environment.GetEnvironmentVariable(key) is { Length: > 0 } v ? v : throw new InvalidOperationException($"Missing {key}");
    public static async Task<BusinessCentralApi> ConnectAsync()
    {
        if (Environment.GetEnvironmentVariable("D365_ALLOW_MUTATION") != "true")
            Assert.Ignore("Mutation disabled: configure an authorized sandbox first.");
        var url = new Uri(Required("D365_API_URL"));
        var ui = new Uri(Required("D365_URL"));
        if (url.Scheme != "https" || url.Host != "api.businesscentral.dynamics.com" || ui.Scheme != "https" || ui.Host != "businesscentral.dynamics.com" || !url.AbsolutePath.Split('/').Any(x => x.Contains("sandbox", StringComparison.OrdinalIgnoreCase)) || !ui.AbsolutePath.Split('/').Any(x => x.Contains("sandbox", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Only explicitly named sandbox environments are supported.");
        var company = Guid.Parse(Required("D365_COMPANY_ID"));
        var tenant = Guid.Parse(Required("D365_TENANT_ID"));
        var api = new BusinessCentralApi($"{url.AbsoluteUri.TrimEnd('/')}/companies({company})");
        try {
            using var form = new FormUrlEncodedContent(new Dictionary<string,string> {
                ["grant_type"]="client_credentials", ["client_id"]=Required("D365_CLIENT_ID"), ["client_secret"]=Required("D365_CLIENT_SECRET"), ["scope"]="https://api.businesscentral.dynamics.com/.default" });
            using var response = await api.http.PostAsync($"https://login.microsoftonline.com/{tenant}/oauth2/v2.0/token", form);
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            api.http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", json.RootElement.GetProperty("access_token").GetString());
            return api;
        } catch { api.Dispose(); throw; }
    }
    public async Task<JsonElement[]> FindAsync(string collection, string field, string value)
    {
        var filter = Uri.EscapeDataString($"{field} eq '{value.Replace("'", "''")}'");
        using var response = await http.GetAsync($"{root}/{collection}?$filter={filter}&$top=2");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("value").EnumerateArray().Select(x => x.Clone()).ToArray();
    }
    public async Task DeleteOwnedAsync(string collection, string field, string value)
    {
        var rows = await FindAsync(collection, field, value);
        if (rows.Length == 0) return;
        if (rows.Length != 1) throw new InvalidOperationException("Ambiguous ownership: deletion refused.");
        var id = rows[0].GetProperty("id").GetGuid();
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{root}/{collection}({id})");
        request.Headers.TryAddWithoutValidation("If-Match", rows[0].GetProperty("@odata.etag").GetString());
        using var response = await http.SendAsync(request);
        if (response.StatusCode != HttpStatusCode.NotFound) response.EnsureSuccessStatusCode();
        if ((await FindAsync(collection, field, value)).Length != 0) throw new InvalidOperationException("Deletion not verified.");
    }
    public void Dispose() => http.Dispose();
}
