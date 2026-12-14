using AcNote.Core;
using Xunit;

namespace AcNote.Core.Tests;

public sealed class JmmmStyleTests
{
    private static ResolvedStyle Style => StyleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "styles")).Get("elsevier-jmmm");

    [Fact]
    public void JournalExampleUsesGivenInitialsFirstAndManualAbbreviation()
    {
        var item = new ReferenceItem { Title = "Hadfield's manganese steel", Authors = AuthorFormatter.ParseList("Weeks, Joseph D."),
            ContainerTitle = "Science full title", Year = "1888", Volume = "12", Issue = "306", Page = "284-286", Doi = "10.1126/science.ns-12.306.284.b" };
        item.Extra["container-title-short"] = "Science";
        Assert.Equal("J. D. Weeks, Hadfield's manganese steel, Science 12 (1888) 284-286. https://doi.org/10.1126/science.ns-12.306.284.b.", BibliographyFormatter.Format(item, Style).Text);
        Assert.Equal("numeric", Style.Layout);
        Assert.False(Style.CitationFormat.Superscript);
        Assert.DoesNotContain("卷号", MissingFieldChecker.Check(item, Style));
    }

    [Fact]
    public void AllAuthorsArePrintedAndFullJournalNameIsNeverAbbreviatedAutomatically()
    {
        var item = new ReferenceItem { Title = "Study", Authors = AuthorFormatter.ParseList("Cui, Yin\nLi, Yang\nCheng, Changgui\nLiu, Liang\nChen, Hao"),
            ContainerTitle = "Journal of Materials Research and Technology", Year = "2025", Volume = "35", Page = "6889-6901" };
        Assert.Equal("Y. Cui, Y. Li, C. Cheng, L. Liu, H. Chen", AuthorFormatter.FormatList(item, Style.EtAl));
        Assert.Contains("期刊缩写（手动填写）", MissingFieldChecker.Check(item, Style));
        Assert.DoesNotContain(item.ContainerTitle, BibliographyFormatter.Format(item, Style).Text);
        item.Extra["container-title-short"] = "J. Mater. Res. Technol.";
        Assert.Contains("J. Mater. Res. Technol. 35 (2025) 6889-6901.", BibliographyFormatter.Format(item, Style).Text);
        Assert.Empty(MissingFieldChecker.Check(item, Style));
        Assert.Equal("Journal of Materials Research and Technology", item.ContainerTitle);
    }

    [Fact]
    public void NameOrderDoesNotChangeChineseAuthorsOrOldStyleDefaults()
    {
        var item = new ReferenceItem { Authors = AuthorFormatter.ParseList("张三\nWeeks, Joseph D.") };
        Assert.Equal("张三, J. D. Weeks", AuthorFormatter.FormatList(item, Style.EtAl));
        Assert.Equal("张三, Weeks J D", AuthorFormatter.FormatList(item, EtAlRule.Default()));
        Assert.Equal("J. D. Weeks", AuthorFormatter.FormatList(new() { Authors = [new() { Literal = "Joseph D. Weeks" }] }, Style.EtAl));
        Assert.Equal("World Health Organization", AuthorFormatter.FormatList(new() { Authors = [new() { Family = "World Health Organization" }] }, Style.EtAl));
    }
}
