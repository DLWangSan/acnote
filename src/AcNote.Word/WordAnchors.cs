namespace AcNote.Word;

public sealed record WordAnchorMatch(int Start, int End);

public static class WordAnchors
{
    // Content.Text omits field codes/control boundaries; its string offsets are
    // never valid Word coordinates. Search without changing the live Selection.
    public static IReadOnlyList<WordAnchorMatch> Find(object document, string anchor)
    {
        anchor = anchor.Replace("\r\n", "\r").Replace('\n', '\r');
        if (string.IsNullOrWhiteSpace(anchor)) throw new InvalidOperationException("anchor 不能为空。");
        // Word Find has a short search-text limit. Fail explicitly rather than
        // silently matching a shortened fragment and inserting at a wrong place.
        var findText = anchor.Replace("^", "^^").Replace("\r", "^p").Replace("\t", "^t");
        if (findText.Length > 255) throw new InvalidOperationException("anchor 超出 Word 查找长度限制，请选用更短且唯一的正文片段（最多 255 个查找字符）。");
        dynamic doc = document;
        var start = (int)doc.Content.Start;
        var end = (int)doc.Content.End;
        for (var i = 1; i <= (int)doc.ContentControls.Count; i++)
        {
            dynamic control = doc.ContentControls[i];
            if ((string)(control.Tag ?? "") == CitationDocument.BibliographyTag)
                end = Math.Min(end, Math.Max(start, (int)control.Range.Start - 1));
        }
        var matches = new List<WordAnchorMatch>();
        while (start < end)
        {
            dynamic range = doc.Range(start, end);
            dynamic find = range.Find;
            find.ClearFormatting();
            find.Text = findText;
            find.Forward = true;
            find.Wrap = 0; // wdFindStop; never wrap and rediscover an old match.
            find.Format = false;
            find.MatchCase = true;
            find.MatchWholeWord = false;
            find.MatchWildcards = false;
            find.MatchSoundsLike = false;
            find.MatchAllWordForms = false;
            try { find.IgnorePunct = false; find.IgnoreSpace = false; } catch { /* WPS may omit these properties. */ }
            if (!(bool)find.Execute()) break;
            var foundStart = (int)range.Start;
            var foundEnd = (int)range.End;
            if (foundEnd <= start || foundStart < start || foundEnd > end) break;
            // Word can treat punctuation variants as equivalent; the MCP anchor
            // contract requires an exact visible-text match.
            if (string.Equals(VisibleText((object)range), anchor, StringComparison.Ordinal))
                matches.Add(new(foundStart, foundEnd));
            start = foundEnd;
        }
        return matches;
    }

    public static string VisibleText(object range)
    {
        dynamic copy = ((dynamic)range).Duplicate;
        copy.TextRetrievalMode.IncludeFieldCodes = false;
        copy.TextRetrievalMode.IncludeHiddenText = false;
        return (string?)copy.Text ?? "";
    }
}

// A document-owned range can drive citation insertion even when Word exposes no
// live Selection (e.g. a new/background document). Never fall back to cursor 0.
public sealed class WordRangeSelection(object range)
{
    public object Range { get; } = range;
    public object Font => ((dynamic)Range).Font;
    public void SetRange(int start, int end) => ((dynamic)Range).SetRange(start, end);
}
