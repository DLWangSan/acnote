using System.Text;
using System.Text.RegularExpressions;

namespace AcNote.Core;

public sealed record ReferenceImportResult(ReferenceItem Item, bool Added);

// Content matching supplements source IDs: moving a BibTeX/EndNote file must
// not create a new copy of every paper. Existing IDs are never removed.
public sealed class LibraryImportSession
{
    private readonly LibraryStore _store;
    private readonly Dictionary<string, List<ReferenceItem>> _dois = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<ReferenceItem>> _titles = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<ReferenceItem>> _origins = new(StringComparer.Ordinal);

    public LibraryImportSession(LibraryStore store)
    {
        _store = store;
        foreach (var item in store.List()) Index(item);
    }

    public ReferenceImportResult Import(ReferenceItem incoming)
    {
        var doi = DoiKey(incoming.Doi);
        var title = TextKey(incoming.Title);
        ReferenceItem? existing = null;
        if (doi.Length > 0 && _dois.TryGetValue(doi, out var byDoi))
            existing = byDoi.OrderBy(x => x.Id, StringComparer.Ordinal).First();
        var origin = OriginKey(incoming.SourceKey);
        if (existing is null && origin.Length > 0 && title.Length > 0 && _origins.TryGetValue(origin, out var byOrigin))
            existing = byOrigin.Where(x => TextKey(x.Title) == title
                    && (AuthorKey(x).Length == 0 || AuthorKey(incoming).Length == 0 || AuthorKey(x) == AuthorKey(incoming)) && CompatibleSource(x, incoming)
                    && CompatiblePublication(x, incoming))
                .OrderBy(x => x.Id, StringComparer.Ordinal).FirstOrDefault();
        if (existing is null && title.Length > 0 && _titles.TryGetValue(title, out var byTitle))
        {
            var matches = byTitle.Where(x => SameWorkWithoutDoi(x, incoming)).ToList();
            // A DOI-less version already stored separately is safe to reuse;
            // do not guess which of several DOI-bearing versions it represents.
            if (doi.Length == 0 && matches.Any(x => DoiKey(x.Doi).Length == 0))
                matches = matches.Where(x => DoiKey(x.Doi).Length == 0).ToList();
            // An incoming record without a DOI cannot choose between editions
            // or versions with different DOIs that happen to have the same title.
            if (matches.Select(x => DoiKey(x.Doi)).Where(x => x.Length > 0).Distinct().Count() <= 1)
                existing = matches.OrderBy(x => x.Id, StringComparer.Ordinal).FirstOrDefault();
        }
        var source = _store.FindBySource(incoming.SourceKey);
        if (existing is null && source is not null && CompatibleSource(source, incoming)) existing = source;
        if (existing is null)
        {
            incoming.Id = Guid.NewGuid().ToString("N");
            _store.Save(incoming);
            _store.RememberImportSource(incoming.SourceKey, incoming.Id);
            Index(incoming);
            return new(incoming, true);
        }

        // Reimports enrich empty fields rather than erasing manual corrections.
        foreach (var property in typeof(ReferenceItem).GetProperties().Where(p => p.PropertyType == typeof(string)
                     && p.Name is not nameof(ReferenceItem.Id) and not nameof(ReferenceItem.SourceKey)))
            if (string.IsNullOrWhiteSpace((string?)property.GetValue(existing)))
                property.SetValue(existing, property.GetValue(incoming));
        if (existing.Type == "document" && incoming.Type != "document") existing.Type = incoming.Type;
        if (existing.Authors.Count == 0) existing.Authors = incoming.Authors;
        foreach (var pair in incoming.Extra)
            if (!existing.Extra.TryGetValue(pair.Key, out var value) || string.IsNullOrWhiteSpace(value)) existing.Extra[pair.Key] = pair.Value;
        _store.Save(existing);
        _store.RememberImportSource(incoming.SourceKey, existing.Id);
        Index(existing);
        return new(existing, false);
    }

    public static string DoiKey(string value)
    {
        var key = Regex.Replace(value.Trim(), @"^(?:https?://(?:dx\.)?doi\.org/|doi\s*:\s*)", "", RegexOptions.IgnoreCase).ToLowerInvariant();
        return Regex.IsMatch(key, @"^10\.\d{4,9}/\S+$") ? key : "";
    }

    private static string TextKey(string value) => string.Concat(value.Normalize(NormalizationForm.FormKC).ToLowerInvariant().Where(char.IsLetterOrDigit));
    private static string OriginKey(string source) => Regex.IsMatch(source, @"^import:[0-9A-Fa-f]{20}:") ? source[28..] : "";
    private static bool Conflict(string a, string b) => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) && TextKey(a) != TextKey(b);
    private static string AuthorKey(ReferenceItem item) => string.Join("|", item.Authors.Select(a => TextKey(string.IsNullOrWhiteSpace(a.Literal) ? a.Family : a.Literal)));
    private static bool SameWorkWithoutDoi(ReferenceItem a, ReferenceItem b) =>
        !(DoiKey(a.Doi).Length > 0 && DoiKey(b.Doi).Length > 0 && DoiKey(a.Doi) != DoiKey(b.Doi))
        && a.Year.Length > 0 && a.Year == b.Year && AuthorKey(a).Length > 0 && AuthorKey(a) == AuthorKey(b)
        && CompatiblePublication(a, b);

    private static bool CompatiblePublication(ReferenceItem a, ReferenceItem b) =>
        (a.Type == b.Type || a.Type == "document" || b.Type == "document")
        && !Conflict(a.ContainerTitle, b.ContainerTitle) && !Conflict(a.Volume, b.Volume)
        && !Conflict(a.Page, b.Page) && !Conflict(a.Extra.GetValueOrDefault("edition", ""), b.Extra.GetValueOrDefault("edition", ""));

    private static bool CompatibleSource(ReferenceItem a, ReferenceItem b) =>
        !(DoiKey(a.Doi).Length > 0 && DoiKey(b.Doi).Length > 0 && DoiKey(a.Doi) != DoiKey(b.Doi))
        && !Conflict(a.Title, b.Title) && !Conflict(a.Year, b.Year) && CompatiblePublication(a, b)
        && (AuthorKey(a).Length == 0 || AuthorKey(b).Length == 0 || AuthorKey(a) == AuthorKey(b))
        && (TextKey(a.Title).Length > 0 || DoiKey(a.Doi).Length > 0);

    private void Index(ReferenceItem item)
    {
        Add(_dois, DoiKey(item.Doi), item);
        Add(_titles, TextKey(item.Title), item);
        Add(_origins, OriginKey(item.SourceKey), item);
    }

    private static void Add(Dictionary<string, List<ReferenceItem>> index, string key, ReferenceItem item)
    {
        if (key.Length == 0) return;
        if (!index.TryGetValue(key, out var items)) index[key] = items = [];
        if (items.All(x => x.Id != item.Id)) items.Add(item);
    }
}
