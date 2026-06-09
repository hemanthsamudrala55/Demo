using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.D365;

public interface ID365DataClient
{
    IAsyncEnumerable<List<JsonObject>> FetchPagedAsync(
        string baseUrl,
        string entityName,
        string environmentKey,
        string companyId,
        string[] fields,
        CancellationToken ct = default);
}
