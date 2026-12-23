# Changelog

## 3.3.0
- `MfaCodeStep.RecoveryAction`: an inline recovery-code entry (`<details>` with one `recoveryCode` field) posts to its own form at that action, beside the code form; the code form still posts `code` once. `RecoveryError` opens it with an alert. `ReturnUrl` is posted by both forms. The action must be root-relative or https.
- `MfaRecoveryCodesStep.Error`: an alert slot on the recovery-codes page; Continue posts to `ContinueAction` with `ReturnUrl`.
- `UseInlineScript` on every MFA step: the page carries `code-digits.js`, `code-input.js` and `mfa-page.js` in one inline module and loads nothing from `/_content/`. A host with a CSP that blocks inline scripts keeps it off.
- `MfaCopy.RecoveryCodeLabel` and `MfaCopy.RecoverySubmit`, generic defaults.

## 3.2.0
- Second-factor pages: `MfaPages.Code` (six code boxes, recovery link, back link), `MfaPages.Setup` (Scan QR code / Enter key tabs, key in groups of four with Copy, first code) and `MfaPages.RecoveryCodes` (codes shown once, Copy, Download .txt, a tick that unlocks Continue). All text in `MfaCopy` with generic defaults; no brand.
- `CodeInputMarkup.Render(CodeInputSpec)`: one box per digit (`inputmode="numeric"`, first box `autocomplete="one-time-code"`, each named `Digit N of L`) plus one hidden `code` field; `code-input.js` ports the ui-forms CodeInput rules (digits only, focus moves on, Backspace in an empty box goes back, paste and autofill fill every box, the full code submits once).
- `mfa-page.js` wires tabs, copy, download and the saved tick; `sign-in.js` loads both.

## 3.1.0
- Embedded @dloizides/sign-in-config 1.1.0 schema: `links` (up to 6 `{ label, url }`, url root-relative or https) render under the submit button in `.links`.
- `SignInConfigParseOptions.Links`: per-environment links from host configuration replace the file's links and pass the same schema checks, so a shipped sign-in.json carries no host URLs.

## 3.0.4
- Sign-in: a username with no `kind` is checked as an email (it already rendered `type="email"`), so a bad address shows the format message on blur and submit, inline and server side.
- Email format message is `copy.emailInvalidMessage`, else `{field} is not a valid email address`; it never reuses `requiredMessage`. The forgot-password email is always required, so empty and bad input get separate messages.
- Page links (`.links a`) have a 44x44 minimum hit box.

## 3.0.3
- Embedded schema: idle `durationMs` is the logo-kit raster loop range, 6000-8000 ms (was max 600, below every idle loop).

## 3.0.2
- Embedded @dloizides/sign-in-config 1.0.0 schema: motion names are exactly the logo-kit 0.6.0 raster presets (intro `fade-up` ... `tilt-sweep`, micro `pulse`/`glint`/`nudge`/`underline-draw`, idle `slow-glint` ... `twin-shimmer`); every configured name now renders. The old names (`stagger-rise`, `sweep`, `breath`, ...) fail config load.

## 3.0.1
- `SignInPageShell.Brand` is optional: `null` or a blank `Name` renders a logo-only page with no `.brand` element, and reset pages drop the ` · <brand>` title suffix. Existing callers are unchanged.
- Known gap (tests/js/motion-presets.test.mjs, todo): 20 of the 21 schema motion names are not raster presets in the vendored logo-kit 0.6.0 runtime (only micro `pulse` resolves), so configured motion is skipped.

## 3.0.0
- Security (breaking): `IPasswordResetHost.FindUserAsync` returns `PasswordResetUser(UserId, Email)` and `SendResetLinkAsync` receives that user, so only the stored address is mailed, never the submitted text. Reset links are built from the required `PasswordResetPaths.PublicOrigin`, never the Host header.
- Security: forgot-password requests go to a bounded `PasswordResetQueue` drained by `PasswordResetWorker`; known and unknown emails return on the same path. Hosts must rate-limit: `app.MapSignInPasswordReset().RequireRateLimiting("policy")`.
- 2.0.0 has both issues; do not use it.

## 2.0.0
- Breaking: `SignInPageModel(SignInPageShell, SignInConfig, SignInForm)`; theme, copy, motion and features come from a validated `SignInConfig`; `SignInTheme.Colors` adds the `success` token; demo copy uses `{label}`; the old `SignInMotion(Intro, Micro, Idle)` record is replaced by config motion.
- `SignInConfigParser.Parse/Load` and `services.AddSignInConfig(path)`: the embedded @dloizides/sign-in-config 1.0.0 schema, colour and 4.5:1 contrast checks, pattern and range checks, remember-me session cap; an invalid file fails at startup with every field path.
- Remember me: `RememberMe.Properties(config, checked, now, sessionMaxHours)`.
- Forgot password: `IPasswordResetHost`, `PasswordResetService`, `PasswordResetFlow`, `services.AddSignInPasswordReset(shell)`, `app.MapSignInPasswordReset(publicOrigin)`; single-use expiring hashed tokens, same answer for unknown emails.
- Field validation inline (field-validation.js, aria-live) and on the server (`SignInFieldValidator`).
- Inputs use autocomplete username / current-password; protocol-relative (//host) URLs are rejected.

## 1.0.0
- First release: `SignInPage.Render(SignInPageModel)`, theme tokens, demo accounts, logo slot with logo-kit 0.6.0 raster motion, 44px demo toggle.
