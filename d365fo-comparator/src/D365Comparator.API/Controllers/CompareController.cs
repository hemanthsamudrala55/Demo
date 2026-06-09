using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Nodes;
using D365Comparator.API.Models;
using D365Comparator.API.Services.Comparison;
using D365Comparator.API.Services.D365;

namespace D365Comparator.API.Controllers;

[ApiController]
[Route("api/v1/compare")]
public class CompareController : ControllerBase
{
    private readonly IComparisonEngine _engine;
    private readonly D365AdapterFactory _factory;

    public CompareController(IComparisonEngine engine, D365AdapterFactory factory)
    {
        _engine = engine;
        _factory = factory;
    }

    [HttpPost]
    public async Task<IActionResult> Compare([FromBody] ComparisonRequest request, CancellationToken ct)
    {
        var runId = $"run_{Guid.NewGuid():N}"[..12];
        var results = new List<object>();

        foreach (var obj in request.Objects)
        {
            var client = _factory.Get(
                obj.Type == "odata_entity" ? D365AccessMode.OData : D365AccessMode.XppRest);

            var env1Records = new List<JsonObject>();
            var env2Records = new List<JsonObject>();

            // Fetch from both envs in parallel
            await Task.WhenAll(
                CollectPages(client, "env1", obj, env1Records, ct),
                CollectPages(client, "env2", obj, env2Records, ct)
            );

            var result = _engine.Compare(
                obj.Name, env1Records, env2Records, obj.KeyField, obj.FieldsToCompare);

            results.Add(new
            {
                objectName      = result.ObjectName,
                totalEnv1       = result.TotalEnv1,
                totalEnv2       = result.TotalEnv2,
                matchedCount    = result.MatchedCount,
                changedCount    = result.ChangedRecords.Count,
                missingInEnv1Count = result.MissingInEnv1.Count,
                missingInEnv2Count = result.MissingInEnv2.Count,
                hasDifferences  = result.HasDifferences,
                changedRecords  = result.ChangedRecords,
                missingInEnv1   = result.MissingInEnv1,
                missingInEnv2   = result.MissingInEnv2
            });
        }

        return Ok(new
        {
            runId,
            status = "completed",
            startedAt = DateTimeOffset.UtcNow,
            completedAt = DateTimeOffset.UtcNow,
            results
        });
    }

    private static async Task CollectPages(
        ID365DataClient client, string envKey, ComparisonObject obj,
        List<JsonObject> output, CancellationToken ct)
    {
        await foreach (var page in client.FetchPagedAsync(
            "", obj.Name, envKey, obj.CompanyId, obj.FieldsToCompare, ct))
        {
            output.AddRange(page);
        }
    }
}
