using System.Diagnostics;

namespace VulnerableDemo;

public sealed record CliResult(int ExitCode, string StandardOutput, string StandardError);

public sealed class ToolRunner
{
    private readonly string _executablePath;
    public ToolRunner(string executablePath) => _executablePath = executablePath;

    public async Task<CliResult> DeployAsync(string profile, string outputName, CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo(_executablePath)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        // Non-shell launch path: missing "--", so leading-dash values are exposed to option parsing.
        startInfo.ArgumentList.Add("deploy");
        startInfo.ArgumentList.Add("--quiet");
        startInfo.ArgumentList.Add(profile);
        startInfo.ArgumentList.Add(outputName);

        using var process = new Process { StartInfo = startInfo };
        if (!process.Start()) throw new InvalidOperationException("Unable to start the CLI process.");

        var standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardError = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }
}
