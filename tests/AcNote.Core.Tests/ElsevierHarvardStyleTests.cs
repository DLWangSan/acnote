using AcNote.Core;
using Xunit;

namespace AcNote.Core.Tests;

public sealed class ElsevierHarvardStyleTests
{
    private static ResolvedStyle Style => StyleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "styles")).Get("elsevier-harvard");
    private static ReferenceItem Item(string type, string title, string authors, string year) => new()
    {
        Id = title, Type = type, Title = title, Authors = AuthorFormatter.ParseList(authors), Year = year, Language = "en",
    };

    [Fact]
    public void OfficialElsevierJournalExampleKeepsAllInitialsAndCommas()
    {
        var item = Item("article-journal", "Mobile schwannoma of the cauda equina", "Hollin, S A\nDrapkin, A J\nWancier, J\nHuang, Y P", "1978");
        item.ContainerTitle = "J. Neurosurg."; item.Volume = "48"; item.Issue = "2"; item.Page = "135–137";
        var result = BibliographyFormatter.Format(item, Style);
        Assert.Equal("Hollin, S.A., Drapkin, A.J., Wancier, J., Huang, Y.P., 1978. Mobile schwannoma of the cauda equina. J. Neurosurg. 48, 135–137.", result.Text);
        Assert.Empty(result.Missing); Assert.Empty(result.Spans);
        Assert.DoesNotContain("[J]", result.Text); Assert.DoesNotContain("et al.", result.Text);
    }

    [Fact]
    public void ArticleNumberAndDoiArePrintedWithoutIssueOrDuplicatePunctuation()
    {
        var item = Item("article-journal", "An article", "Smith, John\nJones, Alice", "2020");
        item.ContainerTitle = "Heliyon"; item.Volume = "19"; item.Issue = "8"; item.Page = "e00205"; item.Doi = "https://doi.org/10.1016/j.heliyon.2018.e00205";
        Assert.Equal("Smith, J., Jones, A., 2020. An article. Heliyon 19, e00205. https://doi.org/10.1016/j.heliyon.2018.e00205", BibliographyFormatter.Format(item, Style).Text);
    }

    [Theory]
    [InlineData("Mendoza, A", "(Mendoza, 1990)", "Mendoza (1990)")]
    [InlineData("Knebel, A\nMecke, B", "(Knebel and Mecke, 1990)", "Knebel and Mecke (1990)")]
    [InlineData("Mendoza, A\nJones, B\nSmith, C", "(Mendoza et al., 1990)", "Mendoza et al. (1990)")]
    public void CitationFormsMatchElsevierExamples(string authors, string parenthetical, string narrative)
    {
        var item = Item("article-journal", "Example", authors, "1990"); var style = Style;
        Assert.Equal(parenthetical, InTextFormatter.Format([item], style.CitationEtAl, punctuation: style.CitationPunctuation));
        Assert.Equal(narrative, InTextFormatter.Format([item], style.CitationEtAl, narrative: true, punctuation: style.CitationPunctuation));
    }

    [Fact]
    public void BooksChaptersAndWebsitesUseTheirOwnTemplates()
    {
        var book = Item("book", "Immunocytochemistry", "Sternberger, L A", "1986");
        book.Publisher = "Wiley"; book.PublisherPlace = "New York"; book.Extra["edition"] = "third edition";
        Assert.Equal("Sternberger, L.A., 1986. Immunocytochemistry, third edition. Wiley, New York.", BibliographyFormatter.Format(book, Style).Text);
        var chapter = Item("chapter", "An example chapter", "Smith, John", "2020");
        chapter.Extra["editors"] = "Jones, B.S., Brown, R.Z. (Eds.)"; chapter.ContainerTitle = "Collected Studies";
        chapter.Publisher = "Example Press"; chapter.PublisherPlace = "London"; chapter.Page = "10–20";
        Assert.Equal("Smith, J., 2020. An example chapter, in: Jones, B.S., Brown, R.Z. (Eds.), Collected Studies. Example Press, London, pp. 10–20.", BibliographyFormatter.Format(chapter, Style).Text);
        var web = Item("webpage", "Example website", "Example Organisation", "2024");
        web.Authors = [new() { Family = "Example Organisation" }];
        web.Url = "https://example.org"; web.Extra["accessed"] = "12.7.26";
        Assert.Equal("Example Organisation, 2024. Example website [WWW Document]. URL https://example.org (accessed 12.7.26).", BibliographyFormatter.Format(web, Style).Text);
    }

    [Fact]
    public void SameYearLabelsMatchBetweenCitationAndBibliographyAndListIsUnnumbered()
    {
        var a = Item("book", "Alpha", "Smith, John", "2020");
        var b = Item("book", "Beta", "Smith, John", "2020");
        var style = Style; var years = YearDisambiguator.Resolve([b, a], style.CitationEtAl);
        Assert.Equal("(Smith, 2020a; Smith, 2020b)", InTextFormatter.Format([a, b], style.CitationEtAl, years: years, punctuation: style.CitationPunctuation));
        Assert.Contains("2020a.", BibliographyFormatter.Format(a, style, years[a.Id]).Text);
        Assert.Contains("2020b.", BibliographyFormatter.Format(b, style, years[b.Id]).Text);
        Assert.False(style.BibliographyOptions.NumberAuthorYear); Assert.False(style.CitationFormat.Superscript);
        Assert.Equal(1.5, style.BibliographyFormat.LineSpacing); Assert.Equal(21, style.BibliographyFormat.HangingIndent);
        Assert.Equal("Times New Roman", style.BibliographyFormat.FontFamily);
        Assert.Equal("Times New Roman", style.BibliographyFormat.EastAsiaFontFamily);
        Assert.Equal(10.5, style.BibliographyFormat.FontSize);
        Assert.Equal("justify", style.BibliographyFormat.Alignment);
    }

    [Fact]
    public void StandaloneFileInstallsWithoutParentStyles()
    {
        var directory = Directory.CreateTempSubdirectory("acnote-harvard-").FullName;
        try
        {
            var style = Style;
            var id = StyleCatalog.Install(File.ReadAllText(style.FilePath!), directory);
            Assert.Equal("elsevier-harvard", id);
            Assert.Equal("Elsevier - Harvard", StyleCatalog.Load(directory).Get(id).Name);
            Assert.All(ReferenceTypes.All, type => Assert.True(style.Templates.ContainsKey(type.Id), type.Id));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Theory]
    [InlineData("Smith, J., Jones, A.B., 2020.", "Smith, J., Jones, A.B., 2020.")]
    [InlineData("A title. , Journal, , 2020. .", "A title. Journal, 2020.")]
    public void CleanupPreservesInitialCommasButStillRepairsRedundantPunctuation(string input, string expected)
        => Assert.Equal(expected, BibliographyFormatter.Tidy(input));
}
