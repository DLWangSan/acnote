using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using AcNote.App;
using AcNote.Core;
using AcNote.Word;

internal static class WordAnchorChecks
{
    public static void Run()
    {
        var root = Directory.CreateTempSubdirectory("acnote-anchor-check-").FullName;
        dynamic word = Activator.CreateInstance(Type.GetTypeFromProgID("Word.Application")!)!;
        dynamic? doc = null;
        MainWindow? window = null;
        try
        {
            word.Visible = false; word.DisplayAlerts = 0;
            doc = word.Documents.Add();
            var store = new LibraryStore(Path.Combine(root, "test.acnote"));
            store.Save(new ReferenceItem { Id = "test-paper", Title = "Anchor integration test", Authors = [new() { Family = "Smith", Given = "John" }], Year = "2020", ContainerTitle = "Journal", Volume = "1", Page = "1–9" });
            var session = new Session(store, StyleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "styles")), Path.Combine(root, "test.acnote"));
            window = new MainWindow(session);
            var proxy = new AnchorWordProxy { ActiveDocument = doc };
            using var server = new ControlServer(session, window, () => proxy);
            JsonElement Call(object request)
            {
                var response = (string)typeof(ControlServer).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(server, [JsonSerializer.Serialize(request)])!;
                return JsonDocument.Parse(response).RootElement.Clone();
            }
            JsonElement Insert(string anchor, string placement = "after", int occurrence = 0) => Call(new { cmd = "ai-insert-citation", ids = new[] { "test-paper" }, form = "parenthetical", placement, anchor, occurrence });
            void Ok(JsonElement result, string message)
            {
                Check(result.GetProperty("ok").GetBoolean(), message + " " + result);
            }

            var empty = Call(new { cmd = "ai-word-context", radius = 500 });
            Ok(empty, "Empty new document and absent Selection return context");
            Check(!empty.GetProperty("selection").GetProperty("available").GetBoolean(), "Absent Selection is explicitly unavailable");
            var unchanged = (string)doc.Content.Text;
            Check(!Insert("", "selection").GetProperty("ok").GetBoolean() && (string)doc.Content.Text == unchanged, "Unavailable caret cannot silently insert at document start");

            const string original = "First anchor.\rSecond anchor.\rThird anchor.\rRepeated anchor.\rRepeated anchor.\rLiteral ^p marker.\rLiteral [x]*? marker.\r😀 Supplementary character.\rFinal paragraph.";
            doc.Content.Text = original;
            foreach (var anchor in new[] { "First anchor.", "Second anchor.", "Third anchor." })
            {
                Ok(Insert(anchor), "Insert in forward order after " + anchor);
                AssertAdjacent((object)doc, anchor, "after");
            }
            var matches = WordAnchors.Find((object)doc, "Third anchor.");
            var stringOffset = ((string)doc.Content.Text).IndexOf("Third anchor.", StringComparison.Ordinal);
            Check(matches.Single().Start > stringOffset, "Regression fixture includes different visible-text and Word coordinates");
            unchanged = (string)doc.Content.Text;
            Check(!Insert("Repeated anchor.").GetProperty("ok").GetBoolean() && (string)doc.Content.Text == unchanged, "Ambiguous anchor is rejected without modifying prose");
            Check(!Insert("Repeated anchor.", occurrence: -1).GetProperty("ok").GetBoolean(), "Negative occurrence rejected");
            Ok(Insert("Repeated anchor.", occurrence: 2), "Explicit second occurrence is accepted");
            AssertAdjacent((object)doc, "Repeated anchor.", "after", 2);
            Ok(Insert("Literal ^p marker."), "Caret sequences are matched literally");
            Ok(Insert("Literal [x]*? marker."), "Wildcard-looking punctuation is matched literally");
            Ok(Insert("😀 Supplementary character.", "before"), "Before placement uses native start with supplementary characters");
            AssertAdjacent((object)doc, "😀 Supplementary character.", "before");
            Check(!Insert(new string('x', 256)).GetProperty("ok").GetBoolean(), "Overlong anchor fails clearly");
            Check(!Insert("No such anchor").GetProperty("ok").GetBoolean(), "Missing anchor is rejected");
            Check(WordAnchors.Find((object)doc, "Anchor integration test").Count == 0, "Generated bibliography is excluded from anchor search");

            CitationDocument.SetStyleId((object)doc, "elsevier-harvard");
            Ok(Insert("Final paragraph."), "Author-year citations also use native anchor coordinates");
            AssertAdjacent((object)doc, "Final paragraph.", "after");

            proxy.Selection = new AnchorSelectionProxy { Range = doc.Range(0, 0) };
            var collapsed = Call(new { cmd = "ai-word-context", radius = 500 });
            Ok(collapsed, "Collapsed real Word range returns context");
            Check(collapsed.GetProperty("selection").GetProperty("available").GetBoolean(), "Collapsed caret remains a valid selection");
            var visibleContext = collapsed.GetProperty("context").GetProperty("text").GetString()!;
            Check(!visibleContext.Contains("HYPERLINK", StringComparison.Ordinal), "Context omits field codes without using text offsets as coordinates");
            proxy.Selection = new WordRangeSelection((object)doc.Range(0, 5));
            unchanged = (string)doc.Content.Text;
            Check(!Insert("", "selection").GetProperty("ok").GetBoolean() && (string)doc.Content.Text == unchanged, "Noncollapsed selection cannot overwrite prose");
            proxy.Selection = new WordRangeSelection((object)doc.Range(0, 0));
            Ok(Insert("", "selection"), "Valid collapsed main-story range can insert a citation");
            proxy.ActiveDocument = null;
            var noDocument = Call(new { cmd = "ai-word-context", radius = 500 });
            Check(!noDocument.GetProperty("ok").GetBoolean() && noDocument.GetProperty("error").GetString()!.Contains("活动文档"), "No active document returns an actionable error");
            proxy.ActiveDocument = doc;

            string prose = (string)doc.Content.Text;
            dynamic bibliography = doc.SelectContentControlsByTag(CitationDocument.BibliographyTag)[1];
            prose = prose.Replace((string)bibliography.Range.Text, "");
            for (var i = 1; i <= (int)doc.ContentControls.Count; i++)
            {
                dynamic control = doc.ContentControls[i];
                if (CitationDocument.IsCitationTag((string)(control.Tag ?? "")))
                    prose = prose.Replace(WordAnchors.VisibleText((object)control.Range), "");
            }
            Check(Regex.Replace(prose, @"\s", "") == Regex.Replace(original, @"\s", ""), "All original prose preserved after serial anchored insertions");
        }
        finally
        {
            window?.Close();
            if (doc is not null) doc.Close(0);
            word.Quit(0);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            Directory.Delete(root, true);
        }
    }

    private static void AssertAdjacent(object document, string anchor, string placement, int occurrence = 1)
    {
        dynamic doc = document;
        var match = WordAnchors.Find(document, anchor)[occurrence - 1];
        var adjacent = false;
        for (var i = 1; i <= (int)doc.ContentControls.Count; i++)
        {
            dynamic control = doc.ContentControls[i];
            if (!CitationDocument.IsCitationTag((string)(control.Tag ?? ""))) continue;
            if (placement == "after" && (int)control.Range.Start - 1 == match.End) adjacent = true;
            if (placement == "before" && (int)control.Range.End + 1 == match.Start) adjacent = true;
        }
        Check(adjacent, $"Citation is immediately {placement} native anchor {anchor}");
    }

    private static void Check(bool pass, string message)
    {
        if (!pass) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}

public sealed class AnchorWordProxy
{
    public object? ActiveDocument { get; set; }
    public object? Selection { get; set; }
}

public sealed class AnchorSelectionProxy
{
    public object Range { get; init; } = null!;
}
