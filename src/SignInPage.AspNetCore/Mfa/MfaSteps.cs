namespace SignInPage.AspNetCore;

public sealed record MfaCodeStep(string Action, string BackHref)
{
    public string? Account { get; init; }

    public string? RecoveryHref { get; init; }

    public string? RecoveryAction { get; init; }

    public string? RecoveryError { get; init; }

    public string? ReturnUrl { get; init; }

    public string? Error { get; init; }

    public bool UseInlineScript { get; init; }
}

public sealed record MfaSetupStep(string Action, string QrImageSrc, string ManualKey, string CancelHref)
{
    public string? Account { get; init; }

    public string? ReturnUrl { get; init; }

    public string? Error { get; init; }

    public bool UseInlineScript { get; init; }
}

public sealed record MfaRecoveryCodesStep(string ContinueAction, IReadOnlyList<string> Codes)
{
    public string? ReturnUrl { get; init; }

    public string? Error { get; init; }

    public string DownloadFileName { get; init; } = "recovery-codes.txt";

    public bool UseInlineScript { get; init; }
}

public sealed record MfaCopy
{
    public string CodeTitle { get; init; } = "Enter your code";

    public string CodeHelp { get; init; } = "Open your authenticator app and type the 6-digit code it shows for this account.";

    public string CodeLabel { get; init; } = "6-digit code";

    public string DigitLabel { get; init; } = "Digit {position} of {length}";

    public string CodeHint { get; init; } = "Paste fills all six boxes. Enter checks it.";

    public string VerifySubmit { get; init; } = "Verify code";

    public string RecoveryLink { get; init; } = "Use a recovery code";

    public string RecoveryCodeLabel { get; init; } = "Recovery code";

    public string RecoverySubmit { get; init; } = "Use recovery code";

    public string BackLink { get; init; } = "Back to sign in";

    public string AccountLead { get; init; } = "Signing in as";

    public string SetupTitle { get; init; } = "Set up a second factor";

    public string SetupWhy { get; init; } = "Your organisation asks for a code from an authenticator app at every sign-in.";

    public string ScanTab { get; init; } = "Scan QR code";

    public string KeyTab { get; init; } = "Enter key";

    public string QrAlt { get; init; } = "QR code for your authenticator app";

    public string ManualKeyLabel { get; init; } = "Key for manual entry:";

    public string KeyHint { get; init; } = "Open your authenticator app, choose to enter a setup key, and type this key.";

    public string CopyKey { get; init; } = "Copy key";

    public string FirstCodeLabel { get; init; } = "6-digit code from the app";

    public string SetupSubmit { get; init; } = "Turn on and continue";

    public string CancelLink { get; init; } = "Cancel and sign out";

    public string RecoveryTitle { get; init; } = "Save your recovery codes";

    public string RecoveryOnceLead { get; init; } = "Shown once.";

    public string RecoveryOnce { get; init; } = "Each code works one time. Use one if you lose your phone.";

    public string RecoveryListLabel { get; init; } = "Recovery codes";

    public string CopyCodes { get; init; } = "Copy codes";

    public string DownloadCodes { get; init; } = "Download .txt";

    public string SavedCheck { get; init; } = "I have saved these codes";

    public string ContinueSubmit { get; init; } = "Continue";
}
