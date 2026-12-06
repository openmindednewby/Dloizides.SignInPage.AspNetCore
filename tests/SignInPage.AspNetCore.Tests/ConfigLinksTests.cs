using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed class ConfigLinksTests
{
    [Fact]
    public void Render_WithConfigLinks_ShowsEachLinkUnderTheSubmitButton()
    {
        var config = SignInPageSamples.Config() with { Links = [new SignInLink("Guide", "/help"), new SignInLink("How to test", "https://console.example.com/help?article=how-to-test")] };
        var model = SignInPageSamples.Acme() with { Config = config };

        var page = SignInPage.Render(model);

        var submit = page.IndexOf("<button type=\"submit\">", StringComparison.Ordinal);
        Assert.True(page.IndexOf("<a class=\"page-link\" href=\"/help\">Guide</a>", StringComparison.Ordinal) > submit);
        Assert.Contains("<a class=\"page-link\" href=\"https://console.example.com/help?article=how-to-test\">How to test</a>", page);
    }

    [Fact]
    public void Render_WithMarkupInLinkLabel_EncodesTheLabel()
    {
        var config = SignInPageSamples.Config() with { Links = [new SignInLink("<b>Guide</b>", "/help")] };
        var model = SignInPageSamples.Acme() with { Config = config };

        var page = SignInPage.Render(model);

        Assert.Contains("&lt;b&gt;Guide&lt;/b&gt;", page);
        Assert.DoesNotContain("<b>Guide</b>", page);
    }

    [Fact]
    public void Parse_WithLinksInOptions_UsesTheOptionLinks()
    {
        var json = SharedFixtures.Json("valid/minimal.json");
        var options = new SignInConfigParseOptions { Links = [new SignInLink("Guide", "https://console.example.com/help")] };

        var result = SignInConfigParser.Parse(json, options);

        Assert.Empty(result.Errors);
        Assert.Equal([new SignInLink("Guide", "https://console.example.com/help")], result.Config?.Links);
    }

    [Fact]
    public void Parse_WithUnsafeOptionLink_ReturnsTheUrlPatternError()
    {
        var json = SharedFixtures.Json("valid/minimal.json");
        var options = new SignInConfigParseOptions { Links = [new SignInLink("Guide", "javascript:alert(1)")] };

        var result = SignInConfigParser.Parse(json, options);

        Assert.Equal(["/links/0/url:pattern"], result.Errors.Select(error => $"{error.Path}:{error.Keyword}"));
        Assert.Null(result.Config);
    }
}
