using System.Text.Json.Nodes;

namespace D365Comparator.API.Services.Comparison;

public interface IComparisonEngine
{
    ComparisonResult Compare(
        string objectName,
        List<JsonObject> env1Records,
        List<JsonObject> env2Records,
        string keyField,
        string[] fieldsToCompare);
}
