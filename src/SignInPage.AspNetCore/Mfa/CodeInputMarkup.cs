using System.Globalization;

namespace SignInPage.AspNetCore;

public sealed record CodeInputSpec(string Label, string DigitLabel)
{
    public int Length { get; init; } = CodeInputMarkup.DefaultLength;

    public bool Invalid { get; init; }

    public bool Autofocus { get; init; }

    public string Id { get; init; } = CodeInputMarkup.FieldName;
}

public static class CodeInputMarkup
{
    public const string FieldName = "code";

    public const int DefaultLength = 6;

    private const int MinSplitLength = 4;

    /// <summary>Renders one box per digit plus the hidden field the form posts; code-input.js wires the boxes.</summary>
    public static string Render(CodeInputSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentOutOfRangeException.ThrowIfLessThan(spec.Length, 1, nameof(spec));
        var id = Markup.Html(spec.Id);
        var split = spec.Length >= MinSplitLength && spec.Length % 2 == 0 ? spec.Length / 2 : -1;
        var boxes = string.Concat(Enumerable.Range(0, spec.Length).Select(index => (index == split ? "<i aria-hidden=\"true\"></i>" : string.Empty) + Box(spec, index)));
        return $"""
            <label id="{id}-label">{Markup.Html(spec.Label)}</label>
            <div class="boxes mono" role="group" aria-labelledby="{id}-label" data-code-input>{boxes}<input type="hidden" id="{id}" name="{FieldName}" value="" data-code-value /></div>
            """;
    }

    private static string Box(CodeInputSpec spec, int index)
    {
        var label = spec.DigitLabel
            .Replace("{position}", (index + 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{length}", spec.Length.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        var autocomplete = index == 0 ? "one-time-code" : "off";
        var invalid = spec.Invalid ? " aria-invalid=\"true\"" : string.Empty;
        var autofocus = spec.Autofocus && index == 0 ? " autofocus" : string.Empty;
        return $"""<input type="text" inputmode="numeric" autocomplete="{autocomplete}" aria-label="{Markup.Html(label)}" data-code-digit{invalid}{autofocus} />""";
    }
}
