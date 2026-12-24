using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed class SubmitLoadingStateTests
{
    private const string BusyRule = "button[aria-busy=\"true\"]";

    [Fact]
    public void Render_WithLoginForm_StylesTheBusySubmitButton()
    {
        var model = SignInPageSamples.Acme();

        var page = SignInPage.Render(model);

        Assert.Contains(BusyRule, page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithInlineScript_WiresTheBusyStateOnEveryCardForm()
    {
        var step = new MfaCodeStep("/login/code", "/login") { UseInlineScript = true };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("function wireSubmitBusy(", page, StringComparison.Ordinal);
        Assert.Contains("document.querySelectorAll('form.card').forEach((card) => wireSubmitBusy(card, window));", page, StringComparison.Ordinal);
        Assert.Contains(BusyRule, page, StringComparison.Ordinal);
    }
}
