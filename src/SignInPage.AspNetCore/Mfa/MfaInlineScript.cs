using System.Text.RegularExpressions;

namespace SignInPage.AspNetCore;

internal static partial class MfaInlineScript
{
    private const string ResourcePrefix = "SignInPage.AspNetCore.login.";

    private static readonly string[] Sources = ["code-digits.js", "code-input.js", "mfa-page.js", "submit-busy.js"];

    private static readonly Lazy<string> Bundle = new(Build);

    public static string Source => Bundle.Value;

    private static string Build()
    {
        var modules = Sources.Select(name => ExportPattern().Replace(ImportPattern().Replace(Read(name), string.Empty), string.Empty));
        var body = string.Join('\n', modules) + """

            document.querySelectorAll('[data-code-input]').forEach((group) => wireCodeInput(group));
            wireMfaPage(document, window);
            document.querySelectorAll('form.card').forEach((card) => wireSubmitBusy(card, window));
            """;
        return body.Contains("</script", StringComparison.OrdinalIgnoreCase)
            ? throw new InvalidOperationException("An inline MFA script source contains a closing script tag.")
            : body;
    }

    private static string Read(string name)
    {
        using var stream = typeof(MfaInlineScript).Assembly.GetManifestResourceStream(ResourcePrefix + name)
            ?? throw new InvalidOperationException($"Embedded script {name} is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [GeneratedRegex(@"^\s*import\s[^\n]*\n", RegexOptions.Multiline)]
    private static partial Regex ImportPattern();

    [GeneratedRegex(@"^export\s+", RegexOptions.Multiline)]
    private static partial Regex ExportPattern();
}
