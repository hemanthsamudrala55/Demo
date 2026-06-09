using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using D365Comparator.API.Services.Auth;

namespace D365Comparator.API.Services.D365;

public record ODataPageResponse(List<JsonObject>? Value, string? NextLink);

public class ODataClient : ID365DataClient
{
    private readonly HttpClient _http;
    private readonly ITokenService _tokens;
    private const int PageSize = 1000;

    public ODataClient(HttpClient http, ITokenService tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    public async IAsyncEnumerable<List<JsonObject>> FetchPagedAsync(
        string baseUrl,
        string entityName,
        string environmentKey,
        string companyId,
        string[] fields,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var token = await _tokens.GetTokenAsync(environmentKey, ct);
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var fieldParam   = fields.Length > 0 ? $"$select={string.Join(",", fields)}&" : "";
        var companyParam = !string.IsNullOrEmpty(companyId)
            ? $"cross-company=true&$filter=dataAreaId eq '{companyId}'&" : "";
        string? url = $"{baseUrl}/data/{entityName}?{fieldParam}{companyParam}$top={PageSize}";

        while (!string.IsNullOrEmpty(url))
        {
            ct.ThrowIfCancellationRequested();

            var response = await _http.GetFromJsonAsync<ODataPageResponse>(url, ct);
            if (response?.Value == null) yield break;

            yield return response.Value;
            url = response.NextLink;
        }
    }
}
