using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.Comparison;

public class ComparisonEngine : IComparisonEngine
{
    private readonly FieldNormalizer _normalizer;
    private readonly KeyMatcher _keyMatcher;

    public ComparisonEngine(FieldNormalizer normalizer, KeyMatcher keyMatcher)
    {
        _normalizer = normalizer;
        _keyMatcher = keyMatcher;
    }

    public ComparisonResult Compare(
        string objectName,
        List<JsonObject> env1Records,
        List<JsonObject> env2Records,
        string keyField,
        string[] fieldsToCompare)
    {
        var result = new ComparisonResult { ObjectName = objectName };

        var env1Dict = _keyMatcher.IndexByKey(env1Records, keyField);
        var env2Dict = _keyMatcher.IndexByKey(env2Records, keyField);

        var allKeys = env1Dict.Keys.Union(env2Dict.Keys).ToHashSet();

        foreach (var key in allKeys)
        {
            bool inEnv1 = env1Dict.TryGetValue(key, out var rec1);
            bool inEnv2 = env2Dict.TryGetValue(key, out var rec2);

            if (!inEnv1) { result.MissingInEnv1.Add(new MissingRecord(key, rec2!)); continue; }
            if (!inEnv2) { result.MissingInEnv2.Add(new MissingRecord(key, rec1!)); continue; }

            var fieldDiffs = fieldsToCompare
                .Select(field => new
                {
                    field,
                    val1 = _normalizer.Normalize(rec1![field]),
                    val2 = _normalizer.Normalize(rec2![field])
                })
                .Where(x => !_normalizer.AreEqual(x.val1, x.val2))
                .Select(x => new FieldDiff(x.field, x.val1, x.val2))
                .ToList();

            if (fieldDiffs.Count > 0)
                result.ChangedRecords.Add(new ChangedRecord(key, fieldDiffs));
            else
                result.MatchedCount++;
        }

        result.TotalEnv1 = env1Records.Count;
        result.TotalEnv2 = env2Records.Count;
        result.ComparedAt = DateTimeOffset.UtcNow;
        return result;
    }
}
