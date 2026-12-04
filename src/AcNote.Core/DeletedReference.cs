namespace AcNote.Core;

public sealed record DeletedReference(ReferenceItem Item, DateTimeOffset DeletedAt)
{
    public string Id => Item.Id;
    public string Title => Item.Title;
    public string Year => Item.Year;
    public string Authors => AuthorFormatter.ToEditorText(Item.Authors).Replace(Environment.NewLine, "; ");
    public string DeletedTime => DeletedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}
