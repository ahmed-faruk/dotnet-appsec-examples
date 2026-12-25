using System.Diagnostics;
using System.Text.RegularExpressions;

namespace FixedDemo;

public sealed record CliResult(int ExitCode, string StandardOutput, string StandardError);

public sealed partial class ToolRunner
{
    [GeneratedRegex(@"\A[A-Za-z0-9]+(?:[._-][A-Za-z0-9]+)*\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex AllowedTokenRegex();

    private readonly string _executablePath;

    public ToolRunner(string executablePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executablePath);
        _executablePath = executablePath;
    }

    public async Task<CliResult> DeployAsync(string profile, string outputName, CancellationToken cancellationToken = default)
    {
        if (!IsAllowedToken(profile) || !IsAllowedToken(outputName))
            throw new ArgumentException("Profile or output name is outside the allowlist.");

        var startInfo = new ProcessStartInfo(_executablePath)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add("deploy");
        startInfo.ArgumentList.Add("--quiet");
        startInfo.ArgumentList.Add("--"); // Stop option parsing; following values are positional data.
        startInfo.ArgumentList.Add(profile);
        startInfo.ArgumentList.Add(outputName);

        using var process = new Process { StartInfo = startInfo };
        if (!process.Start()) throw new InvalidOperationException("Unable to start the CLI process.");

        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        Task<string> standardError = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        await Task.WhenAll(standardOutput, standardError);

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }

    private static bool IsAllowedToken(string? value) =>
        value is { Length: >= 1 and <= 64 } && AllowedTokenRegex().IsMatch(value);
}
