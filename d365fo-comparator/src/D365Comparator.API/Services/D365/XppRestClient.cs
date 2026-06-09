using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using D365Comparator.API.Models;
using D365Comparator.API.Services.Auth;

namespace D365Comparator.API.Services.D365;

public record XppDataPage(List<JsonObject>? Records, string? NextSkipToken, bool HasMore, int TotalFetched);

public class XppRestClient : ID365DataClient
{
    private readonly HttpClient _http;
    private readonly ITokenService _tokens;

    public XppRestClient(HttpClient http, ITokenService tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    public async Task<MetadataResult> GetTableMetadataAsync(
        string baseUrl,
        string tableName,
        string environmentKey,
        CancellationToken ct = default)
    {
        var token = await _tokens.GetTokenAsync(environmentKey, ct);
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var url = $"{baseUrl}/api/services/ComparatorService/ComparatorServiceGroup"
                + $"/getMetadata?tableName={Uri.EscapeDataString(tableName)}";

        return await _http.GetFromJsonAsync<MetadataResult>(url, ct)
            ?? throw new InvalidOperationException($"No metadata returned for table '{tableName}'");
    }

    public async IAsyncEnumerable<List<JsonObject>> FetchPagedAsync(
        string baseUrl,
        string tableName,
        string environmentKey,
        string companyId,
        string[] fields,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var token = await _tokens.GetTokenAsync(environmentKey, ct);
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        string? skipToken = null;
        var url = $"{baseUrl}/api/services/ComparatorService/ComparatorServiceGroup/getData";

        do
        {
            ct.ThrowIfCancellationRequested();

            var body = new { tableName, companyId, fields, pageSize = 500, skipToken };
            var resp = await _http.PostAsJsonAsync(url, body, ct);
            resp.EnsureSuccessStatusCode();

            var page = await resp.Content.ReadFromJsonAsync<XppDataPage>(ct);
            if (page?.Records == null) yield break;

            yield return page.Records;
            skipToken = page.NextSkipToken;

        } while (!string.IsNullOrEmpty(skipToken));
    }
}
