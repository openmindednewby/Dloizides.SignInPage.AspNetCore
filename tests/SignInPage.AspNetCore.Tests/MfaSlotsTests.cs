using System.Diagnostics;
using System.Text.RegularExpressions;
using SignInPage.AspNetCore;

namespace SignInPage.AspNetCore.Tests;

public sealed class MfaSlotsTests
{
    private const string QrSource = "data:image/svg+xml;base64,PHN2Zy8+";

    private static readonly string[] TwoCodes = ["4F7K-92QD", "M3XP-7T2A"];

    [Fact]
    public void Code_WithRecoveryAction_RendersARecoveryFormBesideTheCodeForm()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryAction = "/login/recovery" };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<form id=\"mfa-recovery-form\" method=\"post\" action=\"/login/recovery\"></form>", page, StringComparison.Ordinal);
        Assert.Contains("name=\"recoveryCode\" form=\"mfa-recovery-form\"", page, StringComparison.Ordinal);
        Assert.Contains("<button type=\"submit\" class=\"ghost\" form=\"mfa-recovery-form\">Use recovery code</button>", page, StringComparison.Ordinal);
        Assert.Contains("<summary>Use a recovery code</summary>", page, StringComparison.Ordinal);
        Assert.Equal(1, Regex.Count(page, "name=\"code\""));
        Assert.DoesNotContain("href=\"/login/recovery\"", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithoutRecoveryAction_RendersNoRecoveryForm()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryHref = "/login/recovery" };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.DoesNotContain("id=\"mfa-recovery-form\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("recoveryCode", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithRecoveryError_OpensTheRecoveryEntryWithTheAlert()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryAction = "/login/recovery", RecoveryError = "That recovery code did not work." };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<details class=\"recovery\" open>", page, StringComparison.Ordinal);
        Assert.Contains("<div class=\"err\" role=\"alert\">That recovery code did not work.</div>", page, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\" name=\"recoveryCode\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("data-code-digit aria-invalid", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithReturnUrlAndRecoveryAction_PostsTheReturnUrlWithBothForms()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryAction = "/login/recovery", ReturnUrl = "/connect/authorize?a=1&b=2" };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<input type=\"hidden\" name=\"returnUrl\" value=\"/connect/authorize?a=1&amp;b=2\" />", page, StringComparison.Ordinal);
        Assert.Contains("<input type=\"hidden\" name=\"returnUrl\" value=\"/connect/authorize?a=1&amp;b=2\" form=\"mfa-recovery-form\" />", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithUnsafeRecoveryAction_Throws()
    {
        var step = new MfaCodeStep("/login/code", "/login") { RecoveryAction = "javascript:alert(1)" };

        var render = () => MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.ThrowsAny<ArgumentException>(render);
    }

    [Fact]
    public void Code_WithInlineScript_LoadsNoPackageAsset()
    {
        var step = new MfaCodeStep("/login/code", "/login") { UseInlineScript = true };

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.DoesNotContain("/_content/", page, StringComparison.Ordinal);
        Assert.Contains("<script type=\"module\">", page, StringComparison.Ordinal);
        Assert.Contains("function wireCodeInput(", page, StringComparison.Ordinal);
        Assert.Contains("function applyEntry(", page, StringComparison.Ordinal);
        Assert.Contains("function wireMfaPage(", page, StringComparison.Ordinal);
        Assert.DoesNotMatch(new Regex("^\\s*(import|export)\\s", RegexOptions.Multiline), InlineScriptOf(page));
    }

    [Fact]
    public void Code_WithoutInlineScript_LoadsTheEntryScript()
    {
        var step = new MfaCodeStep("/login/code", "/login");

        var page = MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains($"<script type=\"module\" src=\"{SignInPageAssets.EntryScript}\"></script>", page, StringComparison.Ordinal);
        Assert.DoesNotContain("function wireCodeInput(", page, StringComparison.Ordinal);
    }

    [Fact]
    public void Code_WithInlineScript_ScriptParsesAsAModule()
    {
        var step = new MfaCodeStep("/login/code", "/login") { UseInlineScript = true };
        var file = Path.Combine(Path.GetTempPath(), $"mfa-inline-{Guid.NewGuid():N}.mjs");
        File.WriteAllText(file, InlineScriptOf(MfaPages.Code(SignInPageSamples.Shell(), SignInPageSamples.Config(), step)));

        var exitCode = NodeCheck(file);

        File.Delete(file);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void Setup_WithInlineScript_LoadsNoPackageAsset()
    {
        var step = new MfaSetupStep("/login/setup", QrSource, "K7QF2MXA", "/logout") { UseInlineScript = true };

        var page = MfaPages.Setup(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.DoesNotContain("/_content/", page, StringComparison.Ordinal);
        Assert.Contains("function wireTabs(", page, StringComparison.Ordinal);
    }

    [Fact]
    public void RecoveryCodes_WithError_ShowsTheAlert()
    {
        var step = new MfaRecoveryCodesStep("/login/continue", TwoCodes) { Error = "Something went wrong. Try again." };

        var page = MfaPages.RecoveryCodes(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<div class=\"err\" role=\"alert\">Something went wrong. Try again.</div>", page, StringComparison.Ordinal);
    }

    [Fact]
    public void RecoveryCodes_WithReturnUrl_PostsContinueWithTheReturnUrl()
    {
        var step = new MfaRecoveryCodesStep("/login/continue", TwoCodes) { ReturnUrl = "/connect/authorize" };

        var page = MfaPages.RecoveryCodes(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.Contains("<form class=\"card\" method=\"post\" action=\"/login/continue\" novalidate>", page, StringComparison.Ordinal);
        Assert.Contains("<input type=\"hidden\" name=\"returnUrl\" value=\"/connect/authorize\" />", page, StringComparison.Ordinal);
    }

    [Fact]
    public void RecoveryCodes_WithInlineScript_LoadsNoPackageAsset()
    {
        var step = new MfaRecoveryCodesStep("/login/continue", TwoCodes) { UseInlineScript = true };

        var page = MfaPages.RecoveryCodes(SignInPageSamples.Shell(), SignInPageSamples.Config(), step);

        Assert.DoesNotContain("/_content/", page, StringComparison.Ordinal);
        Assert.Contains("function wireSavedGates(", page, StringComparison.Ordinal);
    }

    private static string InlineScriptOf(string page) =>
        Regex.Match(page, "<script type=\"module\">(?<body>.*?)</script>", RegexOptions.Singleline).Groups["body"].Value;

    private static int NodeCheck(string file)
    {
        using var node = Process.Start(new ProcessStartInfo("node", ["--check", file]) { RedirectStandardError = true, UseShellExecute = false });
        Assert.NotNull(node);
        node.WaitForExit(TimeSpan.FromSeconds(30));
        return node.ExitCode;
    }
}
