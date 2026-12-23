using System.Text.RegularExpressions;
using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed class CodeInputMarkupTests
{
    private const string DigitLabel = "Digit {position} of {length}";

    [Fact]
    public void Render_WithDefaultLength_RendersSixNumericBoxesLabelledByPosition()
    {
        var spec = new CodeInputSpec("6-digit code", DigitLabel);

        var markup = CodeInputMarkup.Render(spec);

        Assert.Equal(6, Regex.Count(markup, "data-code-digit"));
        Assert.Equal(6, Regex.Count(markup, "inputmode=\"numeric\""));
        Assert.All(Enumerable.Range(1, 6), position => Assert.Contains($"aria-label=\"Digit {position} of 6\"", markup, StringComparison.Ordinal));
    }

    [Fact]
    public void Render_WithDefaultLength_OffersOneTimeCodeAutofillOnTheFirstBoxOnly()
    {
        var spec = new CodeInputSpec("6-digit code", DigitLabel);

        var markup = CodeInputMarkup.Render(spec);

        var boxes = Regex.Matches(markup, "<input[^>]*data-code-digit[^>]*>").Select(match => match.Value).ToList();
        Assert.Contains("autocomplete=\"one-time-code\"", boxes[0], StringComparison.Ordinal);
        Assert.All(boxes.Skip(1), box => Assert.Contains("autocomplete=\"off\"", box, StringComparison.Ordinal));
    }

    [Fact]
    public void Render_WithDefaultLength_PostsOneHiddenCodeFieldAndNoBoxNames()
    {
        var spec = new CodeInputSpec("6-digit code", DigitLabel);

        var markup = CodeInputMarkup.Render(spec);

        Assert.Equal(1, Regex.Count(markup, "name=\"code\""));
        Assert.Contains("type=\"hidden\" id=\"code\" name=\"code\"", markup, StringComparison.Ordinal);
        Assert.DoesNotMatch("<input[^>]*data-code-digit[^>]*name=", markup);
    }

    [Fact]
    public void Render_WithInvalid_MarksEveryBoxInvalid()
    {
        var spec = new CodeInputSpec("6-digit code", DigitLabel) { Invalid = true };

        var markup = CodeInputMarkup.Render(spec);

        Assert.Equal(6, Regex.Count(markup, "aria-invalid=\"true\""));
    }

    [Fact]
    public void Render_WithLengthFour_SplitsTheBoxesInTwoHalves()
    {
        var spec = new CodeInputSpec("Code", DigitLabel) { Length = 4 };

        var markup = CodeInputMarkup.Render(spec);

        Assert.Equal(4, Regex.Count(markup, "data-code-digit"));
        Assert.Matches("Digit 2 of 4\"[^>]*>\\s*<i aria-hidden=\"true\"></i>\\s*<input[^>]*Digit 3 of 4", markup);
    }

    [Fact]
    public void Render_WithLabel_NamesTheGroupByItsLabel()
    {
        var spec = new CodeInputSpec("Code from the app", DigitLabel) { Id = "first-code" };

        var markup = CodeInputMarkup.Render(spec);

        Assert.Contains("<label id=\"first-code-label\">Code from the app</label>", markup, StringComparison.Ordinal);
        Assert.Contains("role=\"group\" aria-labelledby=\"first-code-label\"", markup, StringComparison.Ordinal);
    }
}
