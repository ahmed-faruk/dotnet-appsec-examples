using System.Diagnostics;

// Child-probe mode: when this executable invokes itself with "deploy",
// echo the exact argv received by the OS process so the tests verify real execution.
if (args.Length > 0 && args[0] == "deploy")
{
    for (int i = 0; i < args.Length; i++)
    {
        Console.WriteLine($"argv[{i}]={args[i]}");
    }
    return 0;
}

string selfExe = Environment.ProcessPath
    ?? throw new InvalidOperationException("Unable to determine current executable path.");

Console.WriteLine("Running live runtime verification for CWE-88 (Argument Injection)...");

// 1. Prove VulnerableDemo passes a leading-dash value straight into option parsing without "--"
var vulnerableRunner = new VulnerableDemo.ToolRunner(selfExe);
var vulnResult = await vulnerableRunner.DeployAsync("--config=override", "artifact");
if (vulnResult.ExitCode != 0
    || !vulnResult.StandardOutput.Contains("argv[2]=--config=override", StringComparison.Ordinal)
    || vulnResult.StandardOutput.Contains("=--" + Environment.NewLine, StringComparison.Ordinal))
{
    Console.Error.WriteLine($"FAIL: VulnerableDemo did not reproduce missing terminator:\n{vulnResult.StandardOutput}");
    return 1;
}
Console.WriteLine("[PASS] VulnerableDemo reproduced missing '--': child process received argv[2]=--config=override as an option.");

// 2. Prove FixedDemo rejects dangerous inputs before launching any process
var fixedRunner = new FixedDemo.ToolRunner(selfExe);
string[] rejectedInputs =
[
    "--config=override",
    "-v",
    "/config",
    "prod\n",
    "",
    new string('a', 65),
    "bad value"
];

foreach (string bad in rejectedInputs)
{
    try
    {
        await fixedRunner.DeployAsync(bad, "artifact");
        Console.Error.WriteLine($"FAIL: FixedDemo unexpectedly accepted input: {bad}");
        return 1;
    }
    catch (ArgumentException)
    {
        // Expected
    }
}
Console.WriteLine($"[PASS] FixedDemo rejected all {rejectedInputs.Length} invalid/flag-like inputs with ArgumentException.");

// 3. Prove FixedDemo executes cleanly on valid tokens and inserts "--" before positional args
var fixedResult = await fixedRunner.DeployAsync("Prod", "release-1.0");
string[] expectedLines =
[
    "argv[0]=deploy",
    "argv[1]=--quiet",
    "argv[2]=--",
    "argv[3]=Prod",
    "argv[4]=release-1.0"
];

foreach (string expected in expectedLines)
{
    if (!fixedResult.StandardOutput.Contains(expected, StringComparison.Ordinal))
    {
        Console.Error.WriteLine($"FAIL: FixedDemo output missing '{expected}':\n{fixedResult.StandardOutput}");
        return 1;
    }
}
Console.WriteLine("[PASS] FixedDemo launched child process cleanly with exact argv: deploy --quiet -- Prod release-1.0");
Console.WriteLine("ALL RUNTIME TESTS PASSED.");
return 0;
