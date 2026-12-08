namespace AcNote.Core;

public sealed class TextLayout
{
    /// <summary>Null follows the style; "auto" restores automatic text color.</summary>
    public string? Color { get; set; }
    public string? FontFamily { get; set; }
    public string? EastAsiaFontFamily { get; set; }
    public double? FontSize { get; set; }
    public bool? Superscript { get; set; }
    public bool? Bold { get; set; }
    public bool? PageBreakBefore { get; set; }
    public double? SpaceAfterLines { get; set; }
    public double? LineSpacing { get; set; }
    public double? LineSpacingPoints { get; set; }
    public double? SpaceBefore { get; set; }
    public double? SpaceAfter { get; set; }
    public double? HangingIndent { get; set; }
    public string? Alignment { get; set; }

    public void Merge(TextLayout other)
    {
        Color = other.Color ?? Color;
        FontFamily = other.FontFamily ?? FontFamily;
        EastAsiaFontFamily = other.EastAsiaFontFamily ?? EastAsiaFontFamily;
        FontSize = other.FontSize ?? FontSize;
        Superscript = other.Superscript ?? Superscript;
        Bold = other.Bold ?? Bold;
        PageBreakBefore = other.PageBreakBefore ?? PageBreakBefore;
        SpaceAfterLines = other.SpaceAfterLines ?? SpaceAfterLines;
        if (other.LineSpacing is not null) { LineSpacing = other.LineSpacing; LineSpacingPoints = null; }
        if (other.LineSpacingPoints is not null) { LineSpacingPoints = other.LineSpacingPoints; LineSpacing = null; }
        SpaceBefore = other.SpaceBefore ?? SpaceBefore;
        SpaceAfter = other.SpaceAfter ?? SpaceAfter;
        HangingIndent = other.HangingIndent ?? HangingIndent;
        Alignment = other.Alignment ?? Alignment;
    }

    public void Validate()
    {
        if (Color is not null && Color != "auto" && !System.Text.RegularExpressions.Regex.IsMatch(Color, "^#[0-9a-fA-F]{6}$"))
            throw new InvalidOperationException("文字颜色必须为 auto 或 #RRGGBB。");
        if (FontSize is double size && (!double.IsFinite(size) || size < 5 || size > 96))
            throw new InvalidOperationException("字号必须为 5–96 磅。");
        if (LineSpacing is double line && (!double.IsFinite(line) || line < 0.5 || line > 5))
            throw new InvalidOperationException("行距倍数必须为 0.5–5。");
        if (LineSpacingPoints is double points && (!double.IsFinite(points) || points < 5 || points > 144))
            throw new InvalidOperationException("固定行距必须为 5–144 磅。");
        foreach (var value in new[] { SpaceBefore, SpaceAfter, HangingIndent })
            if (value is double number && (!double.IsFinite(number) || number < 0 || number > 144))
                throw new InvalidOperationException("段落间距和悬挂缩进必须为 0–144 磅。");
        if (SpaceAfterLines is double lines && (!double.IsFinite(lines) || lines < 0 || lines > 10))
            throw new InvalidOperationException("段后行数必须为 0–10。");
        if (Alignment is not null && Alignment is not ("left" or "justify" or "center" or "right"))
            throw new InvalidOperationException("不支持的段落对齐方式。");
    }
}
