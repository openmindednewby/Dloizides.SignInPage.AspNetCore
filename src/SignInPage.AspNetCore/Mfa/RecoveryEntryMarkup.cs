namespace SignInPage.AspNetCore;

internal static class RecoveryEntryMarkup
{
    public const string FormId = "mfa-recovery-form";

    public const string FieldName = "recoveryCode";

    public static string Entry(MfaCodeStep step, MfaCopy text)
    {
        if (step.RecoveryAction is null)
            return string.Empty;

        var open = step.RecoveryError is null ? string.Empty : " open";
        var invalid = step.RecoveryError is null ? string.Empty : " aria-invalid=\"true\"";
        var returnUrl = step.ReturnUrl is null
            ? string.Empty
            : $"""<input type="hidden" name="returnUrl" value="{Markup.Html(step.ReturnUrl)}" form="{FormId}" />""";
        return $"""
            <details class="recovery"{open}><summary>{Markup.Html(text.RecoveryLink)}</summary>
            {PageLayout.Error(step.RecoveryError)}
            <label id="mfa-recovery-code-label" for="mfa-recovery-code">{Markup.Html(text.RecoveryCodeLabel)}</label>
            <input type="text" id="mfa-recovery-code" aria-labelledby="mfa-recovery-code-label" class="mono" autocomplete="off" autocapitalize="characters" spellcheck="false"{invalid} name="{FieldName}" form="{FormId}" />
            {returnUrl}
            <button type="submit" class="ghost" form="{FormId}">{Markup.Html(text.RecoverySubmit)}</button>
            </details>
            """;
    }

    public static string Form(MfaCodeStep step) =>
        step.RecoveryAction is null
            ? string.Empty
            : $"""<form id="{FormId}" method="post" action="{Markup.Html(CssValue.Link(nameof(step.RecoveryAction), step.RecoveryAction))}"></form>""";
}
