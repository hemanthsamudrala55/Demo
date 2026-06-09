using D365Comparator.API.Services.Comparison;
using System.Text.Json.Nodes;

namespace D365Comparator.Tests.Unit;

public class FieldNormalizerTests
{
    private readonly FieldNormalizer _sut = new();

    [Theory]
    [InlineData("true", "true")]
    [InlineData("True", "true")]
    [InlineData("1", "true")]
    [InlineData("false", "false")]
    [InlineData("False", "false")]
    [InlineData("0", "false")]
    public void Normalize_Booleans(string input, string expected)
        => Assert.Equal(expected, _sut.Normalize(JsonValue.Create(input)));

    [Fact]
    public void Normalize_Null_ReturnsNull()
        => Assert.Null(_sut.Normalize(null));

    [Fact]
    public void Normalize_Decimal_StripsTrailingZeros()
        => Assert.Equal("10000", _sut.Normalize(JsonValue.Create("10000.00")));

    [Fact]
    public void AreEqual_BothNull_ReturnsTrue()
        => Assert.True(_sut.AreEqual(null, null));

    [Fact]
    public void AreEqual_OneNull_ReturnsFalse()
        => Assert.False(_sut.AreEqual("value", null));
}
