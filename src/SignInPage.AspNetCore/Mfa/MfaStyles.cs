namespace SignInPage.AspNetCore;

internal static class MfaStyles
{
    public const string Css = """
        .sub { color:var(--muted); font-size:.85rem; margin:0 0 4px; line-height:1.45; }
        .who { font-size:.8rem; color:var(--muted); margin:8px 0 0; overflow-wrap:anywhere; } .who b { color:var(--ink); font-weight:600; }
        .mono { font-family:ui-monospace,SFMono-Regular,Consolas,monospace; font-variant-numeric:tabular-nums; }
        .boxes { display:flex; align-items:center; gap:3px; }
        .boxes input { flex:1 1 0; min-width:44px; text-align:center; font-size:1.4rem; padding:0; }
        .boxes i { flex:0 0 8px; height:2px; background:var(--line); }
        .boxes input, .recovery input[type="text"], button[type="submit"], .recovery button.ghost { height:48px; padding-top:0; padding-bottom:0; }
        @media (max-width:400px) { .card { padding:20px; } }
        .hint { font-size:.78rem; color:var(--muted); margin:6px 0 0; line-height:1.4; } .hint.center { text-align:center; }
        .seg { display:grid; grid-template-columns:1fr 1fr; border:1px solid var(--line); border-radius:var(--radius-input); padding:3px; gap:3px; margin:12px 0 0; }
        .seg button { margin:0; padding:0 6px; min-height:44px; border-radius:7px; background:transparent; color:var(--label); font-size:.82rem; }
        .seg button:hover { background:var(--row-hover); } .seg button.on { background:var(--ink); color:var(--card); }
        .qr-box { display:grid; place-items:center; margin-top:12px; }
        .qr { display:block; width:148px; height:148px; border:1px solid var(--line); border-radius:8px; padding:6px; background:var(--card); }
        .key { display:flex; align-items:center; justify-content:space-between; gap:8px; background:var(--row-bg); border:1px solid var(--line);
          border-radius:var(--radius-input); padding:6px 6px 6px 12px; font-size:.92rem; letter-spacing:.04em; margin-top:6px; }
        .key span { overflow-wrap:anywhere; }
        button.ghost { width:auto; margin:0; padding:0 14px; background:var(--card); color:var(--brand-on-light); border:1px solid var(--line); font-size:.85rem; white-space:nowrap; }
        button.ghost:hover { background:var(--row-hover); }
        .row2 { display:grid; grid-template-columns:1fr 1fr; gap:8px; margin-top:10px; } .row2 button { width:100%; }
        .callout { border-left:3px solid var(--brand-on-light); background:var(--row-bg); padding:9px 12px; font-size:.83rem; line-height:1.45; margin:10px 0 0;
          border-radius:0 var(--radius-input) var(--radius-input) 0; }
        .codes { list-style:none; margin:10px 0 0; padding:12px 14px; display:grid; grid-template-columns:1fr 1fr; gap:6px 16px; background:var(--row-bg);
          border:1px solid var(--line); border-radius:var(--radius-input); font-size:.95rem; }
        .codes li { white-space:nowrap; } .codes li small { color:var(--muted); font-size:.7rem; margin-right:6px; display:inline-block; width:16px; text-align:right; }
        .check { display:flex; align-items:center; gap:10px; min-height:44px; font-weight:400; color:var(--ink); font-size:.85rem; margin:8px 0 0; }
        .check input { width:20px; height:20px; margin:0; flex:none; }
        .recovery { margin-top:10px; } .recovery summary { min-height:44px; display:flex; align-items:center; cursor:pointer; color:var(--brand-on-light); font-size:.85rem; }
        .recovery button.ghost { margin-top:8px; } #mfa-recovery-form { display:none; }
        button[disabled] { background:var(--line); color:var(--muted); cursor:not-allowed; }
        """;
}
