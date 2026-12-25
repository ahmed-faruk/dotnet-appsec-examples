# .NET AppSec Code Examples

[![Build Examples](https://github.com/ahmed-faruk/dotnet-appsec-examples/actions/workflows/build.yml/badge.svg)](https://github.com/ahmed-faruk/dotnet-appsec-examples/actions/workflows/build.yml)

Self-contained, compilable **.NET 10** security examples showing real-world ASP.NET Core and C# vulnerabilities side-by-side with their defensive fixes.

Every example compiles cleanly with `dotnet build` and pairs directly with a technical deep-dive article on [dev.to](https://dev.to/ahmedfaruk).

## Examples

| # | Topic | CWE / OWASP | Folder | Article |
| :- | :--- | :--- | :--- | :--- |
| 01 | Argument Injection in .NET CLI Wrappers (`ArgumentList` & `--`) | CWE-88 / OWASP A03:2021 | [`01-cwe-88-cli-argument-injection`](./01-cwe-88-cli-argument-injection) | [Read on dev.to](https://dev.to/ahmedfaruk/argument-injection-in-net-cli-wrappers-missing-option-terminator-before-positional-arguments-1jl7) |

## Usage

Each folder contains an independent `.csproj` targeting `net10.0` with both `Vulnerable/` and `Fixed/` implementations compiled side-by-side in separate namespaces:

```bash
cd 01-cwe-88-cli-argument-injection
dotnet build
```

> All examples are strictly defensive and intended for secure code review, education, and hardening .NET applications.
