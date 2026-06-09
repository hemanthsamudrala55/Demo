using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.Comparison;

public class FieldNormalizer
{
    public string? Normalize(JsonNode? value)
    {
        if (value is null || value.GetValueKind() == JsonValueKind.Null)
            return null;

        var raw = value.ToString().Trim();

        if (raw.Equals("true",  StringComparison.OrdinalIgnoreCase) || raw == "1") return "true";
        if (raw.Equals("false", StringComparison.OrdinalIgnoreCase) || raw == "0") return "false";

        if (DateTimeOffset.TryParse(raw, out var dt))
            return dt.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");

        if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var dec))
            return dec.ToString("G29", CultureInfo.InvariantCulture);

        return raw;
    }

    public bool AreEqual(string? a, string? b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
