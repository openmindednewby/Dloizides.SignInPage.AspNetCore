using System.Globalization;
using System.Text.RegularExpressions;

namespace SignInPage.AspNetCore;

public static partial class MfaPages
{
    private const int KeyGroupSize = 4;

    /// <summary>Renders the code step: six boxes posting the code, a recovery link and a way back.</summary>
    public static string Code(SignInPageShell shell, SignInConfig config, MfaCodeStep step, MfaCopy? copy = null)
    {
        ArgumentNullException.ThrowIfNull(step);
        var text = copy ?? new MfaCopy();
        var code = CodeInputMarkup.Render(new CodeInputSpec(text.CodeLabel, text.DigitLabel) { Invalid = step.Error is not null, Autofocus = true });
        var recovery = step.RecoveryHref is null || step.RecoveryAction is not null ? string.Empty : PageLayout.Link("recovery", step.RecoveryHref, text.RecoveryLink);
        return Card(shell, config, text.CodeTitle, $"""
            <form class="card" method="post" action="{Markup.Html(CssValue.Link(nameof(step.Action), step.Action))}" novalidate>
            <!--header-->
            <p class="sub">{Markup.Html(text.CodeHelp)}</p>
            {Who(text, step.Account)}
            {PageLayout.Error(step.Error)}
            {code}
            <p class="hint">{Markup.Html(text.CodeHint)}</p>
            {ReturnUrl(step.ReturnUrl)}
            <button type="submit">{Markup.Html(text.VerifySubmit)}</button>
            {RecoveryEntryMarkup.Entry(step, text)}
            <div class="links">{recovery}{PageLayout.Link("back", step.BackHref, text.BackLink)}</div>
            {Footer(config)}
            </form>
            {RecoveryEntryMarkup.Form(step)}
            """, step.UseInlineScript);
    }

    /// <summary>Renders the set-up step: Scan QR code or Enter key tabs, then the first code.</summary>
    public static string Setup(SignInPageShell shell, SignInConfig config, MfaSetupStep step, MfaCopy? copy = null)
    {
        ArgumentNullException.ThrowIfNull(step);
        var text = copy ?? new MfaCopy();
        var qr = QrImagePattern().IsMatch(step.QrImageSrc)
            ? step.QrImageSrc
            : throw new ArgumentException("QrImageSrc must be a base64 data:image/svg+xml or data:image/png URI.", nameof(step));
        var key = KeyBox(text, step.ManualKey);
        var code = CodeInputMarkup.Render(new CodeInputSpec(text.FirstCodeLabel, text.DigitLabel) { Invalid = step.Error is not null });
        return Card(shell, config, text.SetupTitle, $"""
            <form class="card" method="post" action="{Markup.Html(CssValue.Link(nameof(step.Action), step.Action))}" novalidate>
            <!--header-->
            <p class="sub">{Markup.Html(text.SetupWhy)}</p>
            {Who(text, step.Account)}
            {PageLayout.Error(step.Error)}
            <div class="seg" role="tablist" data-tabs>
            <button type="button" role="tab" id="mfa-tab-scan" aria-controls="mfa-scan" aria-selected="true" class="on">{Markup.Html(text.ScanTab)}</button>
            <button type="button" role="tab" id="mfa-tab-key" aria-controls="mfa-key" aria-selected="false">{Markup.Html(text.KeyTab)}</button>
            </div>
            <div role="tabpanel" id="mfa-scan" aria-labelledby="mfa-tab-scan">
            <div class="qr-box"><img class="qr" src="{Markup.Html(qr)}" alt="{Markup.Html(text.QrAlt)}" width="148" height="148" /></div>
            <p class="hint center">{Markup.Html(text.ManualKeyLabel)}</p>
            {key}
            </div>
            <div role="tabpanel" id="mfa-key" aria-labelledby="mfa-tab-key" hidden>
            <p class="hint">{Markup.Html(text.KeyHint)}</p>
            {key}
            </div>
            {code}
            {ReturnUrl(step.ReturnUrl)}
            <button type="submit">{Markup.Html(text.SetupSubmit)}</button>
            <div class="links">{PageLayout.Link("cancel", step.CancelHref, text.CancelLink)}</div>
            {Footer(config)}
            </form>
            """, step.UseInlineScript);
    }

    /// <summary>Renders the recovery codes shown once, with copy, download and a tick that unlocks Continue.</summary>
    public static string RecoveryCodes(SignInPageShell shell, SignInConfig config, MfaRecoveryCodesStep step, MfaCopy? copy = null)
    {
        ArgumentNullException.ThrowIfNull(step);
        if (step.Codes.Count == 0)
            throw new ArgumentException("Codes must hold at least one recovery code.", nameof(step));

        var text = copy ?? new MfaCopy();
        var joined = Markup.Html(string.Join('\n', step.Codes));
        var items = string.Concat(step.Codes.Select((code, index) => $"<li><small>{(index + 1).ToString(CultureInfo.InvariantCulture)}</small>{Markup.Html(code)}</li>"));
        return Card(shell, config, text.RecoveryTitle, $"""
            <form class="card" method="post" action="{Markup.Html(CssValue.Link(nameof(step.ContinueAction), step.ContinueAction))}" novalidate>
            <!--header-->
            {PageLayout.Error(step.Error)}
            <p class="callout"><b>{Markup.Html(text.RecoveryOnceLead)}</b> {Markup.Html(text.RecoveryOnce)}</p>
            <ol class="codes mono" aria-label="{Markup.Html(text.RecoveryListLabel)}">{items}</ol>
            <div class="row2">
            <button type="button" class="ghost" data-copy="{joined}">{Markup.Html(text.CopyCodes)}</button>
            <button type="button" class="ghost" data-download="{joined}" data-download-name="{Markup.Html(step.DownloadFileName)}">{Markup.Html(text.DownloadCodes)}</button>
            </div>
            <label class="check" for="mfa-saved"><input id="mfa-saved" type="checkbox" data-unlocks="mfa-continue" /> {Markup.Html(text.SavedCheck)}</label>
            {ReturnUrl(step.ReturnUrl)}
            <button type="submit" id="mfa-continue">{Markup.Html(text.ContinueSubmit)}</button>
            {Footer(config)}
            </form>
            """, step.UseInlineScript);
    }

    private static string Card(SignInPageShell shell, SignInConfig config, string title, string body, bool useInlineScript)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(config);
        var header = $"""{PageLayout.Header(shell, config.Motion)}<h1 class="title">{Markup.Html(title)}</h1>""";
        var titled = shell with { Title = string.IsNullOrWhiteSpace(shell.Brand?.Name) ? title : $"{title} · {shell.Brand.Name}" };
        return PageLayout.Document(titled, config.Theme, body.Replace("<!--header-->", header, StringComparison.Ordinal), MfaStyles.Css, useInlineScript ? MfaInlineScript.Source : null);
    }

    private static string Who(MfaCopy text, string? account) =>
        string.IsNullOrWhiteSpace(account) ? string.Empty : $"""<p class="who">{Markup.Html(text.AccountLead)} <b>{Markup.Html(account)}</b></p>""";

    private static string KeyBox(MfaCopy text, string manualKey)
    {
        var raw = string.Concat((manualKey ?? string.Empty).Where(char.IsLetterOrDigit)).ToUpperInvariant();
        var grouped = string.Join(' ', raw.Chunk(KeyGroupSize).Select(chunk => new string(chunk)));
        return $"""<div class="key mono"><span>{Markup.Html(grouped)}</span><button type="button" class="ghost" data-copy="{Markup.Html(raw)}">{Markup.Html(text.CopyKey)}</button></div>""";
    }

    private static string ReturnUrl(string? returnUrl) =>
        returnUrl is null ? string.Empty : $"""<input type="hidden" name="returnUrl" value="{Markup.Html(returnUrl)}" />""";

    private static string Footer(SignInConfig config) =>
        string.IsNullOrWhiteSpace(config.Copy.Footer) ? string.Empty : $"""<div class="foot">{Markup.Html(config.Copy.Footer)}</div>""";

    [GeneratedRegex(@"^data:image/(svg\+xml|png);base64,[A-Za-z0-9+/]+=*$")]
    private static partial Regex QrImagePattern();
}
