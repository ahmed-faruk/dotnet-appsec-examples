# 01 — Argument Injection in .NET CLI Wrappers (CWE-88)

Companion runnable `.NET 10` example for the article:
**[Argument Injection in .NET CLI Wrappers: Missing Option Terminator Before Positional Arguments](https://dev.to/ahmedfaruk/argument-injection-in-net-cli-wrappers-missing-option-terminator-before-positional-arguments-1jl7)**

- **CWE:** CWE-88 (Improper Neutralization of Argument Delimiters in a Command)
- **OWASP:** A03:2021 Injection
- **Related Advisory:** [GHSA-h4rx-7jm8-fr3g](https://github.com/advisories/GHSA-h4rx-7jm8-fr3g) (`CVE-2026-149199`)

## Files

- `Vulnerable/ToolRunner.cs` — Uses `UseShellExecute = false` and `ProcessStartInfo.ArgumentList`, but omits allowlist validation and `--` before positional arguments.
- `Fixed/ToolRunner.cs` — Validates positional tokens with an explicit length bound + `[GeneratedRegex]`, inserts `--` after wrapper options, and rejects leading-dash or Windows `/` flag prefixes.
- `Program.cs` — Self-contained runtime verification suite that executes both implementations and asserts that `VulnerableDemo` passes `--config=override` as an option while `FixedDemo` blocks all 7 invalid/flag-like inputs and passes exact `deploy --quiet -- Prod release-1.0`.

## Build & Run Verification

```bash
dotnet build
dotnet run --no-build
```
