namespace SignInPage.AspNetCore;

internal static class PageLayout
{
    public static string Document(SignInPageShell shell, SignInTheme theme, string body, string extraStyles = "", string? inlineScript = null) => $$"""
        <!DOCTYPE html>
        <html lang="en"><head><meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <meta name="robots" content="noindex, nofollow" />
        <title>{{Markup.Html(shell.Title)}}</title>
        <style>
        {{SignInStyles.Page(theme, shell.FontCssUrl)}}
        {{extraStyles}}
        </style></head>
        <body>
        {{body}}
          {{Script(inlineScript)}}
        </body></html>
        """;

    public static string Header(SignInPageShell shell, SignInMotion? motion) =>
        $"""
            {LogoMarkup.Slot(shell.Logo, motion)}{Brand(shell.Brand)}
            """;

    public static string Error(string? error) =>
        error is null ? string.Empty : $"""<div class="err" role="alert">{Markup.Html(error)}</div>""";

    public static string Notice(string text) => $"""<p class="notice" role="status">{Markup.Html(text)}</p>""";

    public static string Link(string cssClass, string href, string? text) =>
        text is null ? string.Empty : $"""<a class="{cssClass}" href="{Markup.Html(CssValue.Link(nameof(href), href))}">{Markup.Html(text)}</a>""";

    private static string Script(string? inlineScript) =>
        inlineScript is null
            ? $"""<script type="module" src="{SignInPageAssets.EntryScript}"></script>"""
            : $"""<script type="module">{inlineScript}</script>""";

    private static string Brand(SignInBrand? brand)
    {
        if (string.IsNullOrWhiteSpace(brand?.Name))
            return string.Empty;

        var accent = string.IsNullOrWhiteSpace(brand.Accent) ? string.Empty : $" <b>{Markup.Html(brand.Accent)}</b>";
        var tagline = string.IsNullOrWhiteSpace(brand.Tagline) ? string.Empty : $"<span>{Markup.Html(brand.Tagline)}</span>";
        return $"""

                <div class="brand">
                  <span class="brand-name">{Markup.Html(brand.Name)}{accent}</span>{tagline}
                </div>
            """;
    }
}
