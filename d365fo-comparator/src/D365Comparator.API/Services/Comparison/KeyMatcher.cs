using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.Comparison;

public class KeyMatcher
{
    private readonly ILogger<KeyMatcher> _logger;

    public KeyMatcher(ILogger<KeyMatcher> logger)
    {
        _logger = logger;
    }

    public Dictionary<string, JsonObject> IndexByKey(List<JsonObject> records, string keyField)
    {
        var dict = new Dictionary<string, JsonObject>(StringComparer.OrdinalIgnoreCase);
        foreach (var rec in records)
        {
            var keyVal = rec[keyField]?.ToString() ?? "__null__";
            if (dict.ContainsKey(keyVal))
                _logger.LogWarning("Duplicate key '{Key}' found for field '{Field}'", keyVal, keyField);
            dict[keyVal] = rec;
        }
        return dict;
    }

    public Dictionary<string, JsonObject> IndexByCompositeKey(
        List<JsonObject> records, string[] keyFields)
    {
        return records.ToDictionary(
            rec => string.Join("|", keyFields.Select(k => rec[k]?.ToString() ?? "")),
            rec => rec,
            StringComparer.OrdinalIgnoreCase);
    }
}
