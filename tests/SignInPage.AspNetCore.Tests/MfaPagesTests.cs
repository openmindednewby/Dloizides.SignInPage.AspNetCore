using System.Text.RegularExpressions;
using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed class MfaPagesTests
{
    private const string QrSource = "data:image/svg+xml;base64,PHN2Zy8+";

    private static readonly string[] TenCodes = ["4F7K-92QD", "M3XP-7T2A", "Q9WE-5LKD", "B2NH-8RVC", "T6YU-3JMZ", "H8DS-1QPX", "Z5CV-6NBE", "R1LK-4WFG", "P7AJ-9SMT", "E4GQ-2HYU"];

    [Fact]
    public void Code_WithStep_PostsSixBoxesToTheActionWithRecoveryAndBackLinks()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryHref = "/login/recovery", Account = "ops@acme.test" };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<form class=\"card\" method=\"post\" action=\"/login/code\" novalidate>", page, StringComparison.Ordinal);
        Assert.Equal(6, Regex.Count(page, "data-code-digit"));
        Assert.Contains("href=\"/login/recovery\">Use a recovery code</a>", page, StringComparison.Ordinal);
        Assert.Contains("href=\"/login\">Back to sign in</a>", page, StringComparison.Ordinal);
        Assert.Contains("Signing in as <b>ops@acme.test</b>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithError_ShowsTheAlertAndMarksTheBoxesInvalid()
    {
        var step = new MfaCodeStep("/login/code", "/login") { Error = "That code did not work." };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<div class=\"err\" role=\"alert\">That code did not work.</div>", page, StringComparison.Ordinal);
        Assert.Equal(6, Regex.Count(page, "<input[^>]*data-code-digit aria-invalid=\"true\""));
    }

    [Fact]
    public void Code_WithMarkupInAccount_EncodesIt()
    {
        var step = new MfaCodeStep("/login/code", "/login") { Account = "<script>x</script>" };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("&lt;script&gt;x&lt;/script&gt;", page, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>x</script>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithoutBrand_RendersNoProductText()
    {
        var shell = new SignInPageShell("Sign in", null);
        var step = new MfaCodeStep("/login/code", "/login");

        var page = MfaPages.Code(shell, SignInPageSamples.Config() with { Copy = SignInPageSamples.Copy() with { Footer = null } }, step);

        Assert.DoesNotContain("class=\"brand\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("AML", page, StringComparison.Ordinal);
        Assert.DoesNotContain("console", page, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Setup_WithLowerCaseKey_ShowsTheKeyInGroupsOfFour()
    {
        var step = new MfaSetupStep("/login/setup", QrSource, "k7qf2mxaqltrp4we", "/logout");

        var page = MfaPages.Setup(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<span>K7QF 2MXA QLTR P4WE</span>", page, StringComparison.Ordinal);
        Assert.Contains("data-copy=\"K7QF2MXAQLTRP4WE\"", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Setup_WithStep_SelectsTheScanTabAndHidesTheKeyPanel()
    {
        var step = new MfaSetupStep("/login/setup", QrSource, "K7QF2MXA", "/logout");

        var page = MfaPages.Setup(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("role=\"tab\" id=\"mfa-tab-scan\" aria-controls=\"mfa-scan\" aria-selected=\"true\"", page, StringComparison.Ordinal);
        Assert.Contains("role=\"tab\" id=\"mfa-tab-key\" aria-controls=\"mfa-key\" aria-selected=\"false\"", page, StringComparison.Ordinal);
        Assert.Contains("<div role=\"tabpanel\" id=\"mfa-key\" aria-labelledby=\"mfa-tab-key\" hidden>", page, StringComparison.Ordinal);
        Assert.Contains($"<img class=\"qr\" src=\"{QrSource}\"", page, StringComparison.Ordinal);
        Assert.Contains("action=\"/login/setup\"", page, StringComparison.Ordinal);
        Assert.Contains("href=\"/logout\">Cancel and sign out</a>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Setup_WithNonDataQrSource_Throws()
    {
        var step = new MfaSetupStep("/login/setup", "javascript:alert(1)", "K7QF2MXA", "/logout");

        var render = () => MfaPages.Setup(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Throws<ArgumentException>(render);
    }

    [Fact]
    public void RecoveryCodes_WithTenCodes_ListsEachWithCopyDownloadAndSavedTick()
    {
        var step = new MfaRecoveryCodesStep("/login/continue", TenCodes);

        var page = MfaPages.RecoveryCodes(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.All(TenCodes, code => Assert.Contains($"{code}</li>", page, StringComparison.Ordinal));
        Assert.Contains("<li><small>10</small>E4GQ-2HYU</li>", page, StringComparison.Ordinal);
        Assert.Contains($"data-copy=\"{string.Join('\n', TenCodes)}\"", page, StringComparison.Ordinal);
        Assert.Contains("data-download-name=\"recovery-codes.txt\"", page, StringComparison.Ordinal);
        Assert.Contains("data-unlocks=\"mfa-continue\"", page, StringComparison.Ordinal);
        Assert.Contains("<button type=\"submit\" id=\"mfa-continue\">Continue</button>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void RecoveryCodes_WithoutCodes_Throws()
    {
        var step = new MfaRecoveryCodesStep("/login/continue", []);

        var render = () => MfaPages.RecoveryCodes(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Throws<ArgumentException>(render);
    }
}
