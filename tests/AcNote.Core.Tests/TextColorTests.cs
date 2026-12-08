using System.Text.Json;
using AcNote.Core;
using Xunit;

namespace AcNote.Core.Tests;

public sealed class TextColorTests
{
    [Fact]
    public void DocumentColorSurvivesSerializationAndOverridesStyle()
    {
        var original = new DocumentTypography { Citation = new() { Color = "#0070C0" } };
        var restored = JsonSerializer.Deserialize<DocumentTypography>(JsonSerializer.Serialize(original))!;
        restored.Validate();
        Assert.Equal("#0070C0", DocumentTypography.Resolve(new() { Color = "#000000" }, restored.Citation).Color);
        Assert.Equal("auto", DocumentTypography.Resolve(restored.Citation, new() { Color = "auto" }).Color);
        Assert.Equal("#0070C0", DocumentTypography.Resolve(restored.Citation, new()).Color);
        Assert.Null(JsonSerializer.Deserialize<DocumentTypography>("{}")!.Citation.Color);
    }

    [Theory]
    [InlineData("red")]
    [InlineData("#0070")]
    [InlineData("#GG0000")]
    public void RejectsInvalidColors(string color)
        => Assert.Throws<InvalidOperationException>(() => new TextLayout { Color = color }.Validate());
}
