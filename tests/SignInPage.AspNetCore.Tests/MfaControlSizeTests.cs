using System.Globalization;
using System.Text.RegularExpressions;
using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed partial class MfaControlSizeTests
{
    private const int MinTarget = 44;

    private const int NarrowViewport = 360;

    private const int BoxCount = 6;

    private static readonly string[] Controls = [".boxes input", ".recovery input[type=\"text\"]", "button[type=\"submit\"]", ".recovery button.ghost"];

    [Fact]
    public void Code_WithRecoveryAction_GivesBoxesVerifyAndRecoveryControlsOneHeightOfAtLeast44()
    {
        var page = CodePage();

        var heights = Controls.Select(selector => Declarations(page, selector, HeightPattern()).Distinct().ToList()).ToList();

        Assert.All(heights, found => Assert.Single(found));
        Assert.Single(heights.Select(found => found[0]).Distinct());
        Assert.True(heights[0][0] >= MinTarget);
    }

    [Fact]
    public void Code_WithSixBoxes_FitsEveryBoxOfAtLeast44WideIntoA360Viewport()
    {
        var page = CodePage();

        var boxWidth = Declarations(page, ".boxes input", MinWidthPattern()).Single();
        var gap = Declarations(page, ".boxes", GapPattern()).Single();
        var divider = Declarations(page, ".boxes i", FlexBasisPattern()).Single();
        var bodyPadding = Declarations(page, "body", PaddingPattern()).Single();
        var narrowCard = NarrowCardPadding().Match(page);
        var content = NarrowViewport - (2 * bodyPadding) - (2 * int.Parse(narrowCard.Groups["pad"].Value, CultureInfo.InvariantCulture));
        Assert.True(boxWidth >= MinTarget);
        Assert.True(int.Parse(narrowCard.Groups["max"].Value, CultureInfo.InvariantCulture) >= NarrowViewport);
        Assert.True((BoxCount * boxWidth) + (BoxCount * gap) + divider <= content);
    }

    [Fact]
    public void Code_WithRecoveryAction_NamesTheRecoveryInputByItsLabel()
    {
        var page = CodePage();

        var input = Regex.Match(page, "<input[^>]*id=\"mfa-recovery-code\"[^>]*>").Value;

        Assert.Contains("<label id=\"mfa-recovery-code-label\" for=\"mfa-recovery-code\">Recovery code</label>", page, StringComparison.Ordinal);
        Assert.Contains("aria-labelledby=\"mfa-recovery-code-label\"", input, StringComparison.Ordinal);
    }

    private static string CodePage() =>
        MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), new MfaCodeStep("/login/code", "/login") { RecoveryAction = "/login/recovery" });

    private static List<int> Declarations(string page, string selector, Regex declaration) =>
        RulePattern().Matches(page)
            .Where(rule => rule.Groups["selectors"].Value.Split(',').Any(part => part.Trim() == selector))
            .SelectMany(rule => declaration.Matches(rule.Groups["body"].Value))
            .Select(match => int.Parse(match.Groups["px"].Value, CultureInfo.InvariantCulture))
            .ToList();

    [GeneratedRegex("(?<selectors>[^{}@;]+)\\{(?<body>[^{}]*)\\}")]
    private static partial Regex RulePattern();

    [GeneratedRegex("(?<![-\\w])height:(?<px>\\d+)px")]
    private static partial Regex HeightPattern();

    [GeneratedRegex("(?<![-\\w])min-width:(?<px>\\d+)px")]
    private static partial Regex MinWidthPattern();

    [GeneratedRegex("(?<![-\\w])gap:(?<px>\\d+)px")]
    private static partial Regex GapPattern();

    [GeneratedRegex("(?<![-\\w])flex:0 0 (?<px>\\d+)px")]
    private static partial Regex FlexBasisPattern();

    [GeneratedRegex("(?<![-\\w])padding:(?<px>\\d+)px;")]
    private static partial Regex PaddingPattern();

    [GeneratedRegex("@media \\(max-width:(?<max>\\d+)px\\) \\{ \\.card \\{ padding:(?<pad>\\d+)px; \\} \\}")]
    private static partial Regex NarrowCardPadding();
}
