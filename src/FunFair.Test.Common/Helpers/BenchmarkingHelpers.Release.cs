#if !DEBUG
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Xunit;

namespace FunFair.Test.Common.Helpers;

// Must stay behaviourally compatible with BenchmarkingHelpers.Debug.cs's BenchmarkAsync<T>() (same signature, fake result).
internal static class BenchmarkingHelpers
{
    private const string BENCHMARK_BUILD_TIMEOUT_SECONDS_ENVIRONMENT_VARIABLE =
        "FUNFAIR_TEST_BENCHMARK_BUILD_TIMEOUT_SECONDS";

    private static readonly TimeSpan DefaultBenchmarkBuildTimeout = TimeSpan.FromMinutes(10);

    public static ValueTask<(Summary summary, AccumulationLogger logger)> BenchmarkAsync<T>(
        CancellationToken cancellationToken
    )
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return ValueTask.FromCanceled<(Summary summary, AccumulationLogger logger)>(cancellationToken);
        }

        AccumulationLogger logger = new();

        ManualConfig config = ManualConfig
            .Create(DefaultConfig.Instance)
            .AddLogger(logger)
            // In-process because BenchmarkDotNet 0.15.8 cannot build or validate net11.0 out of process; remove on BenchmarkDotNet 0.16+.
            .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance))
            .AddDiagnoser(new MemoryDiagnoser(new(displayGenColumns: false)))
            .WithOptions(ConfigOptions.StopOnFirstError)
            .WithBuildTimeout(GetBenchmarkBuildTimeout());

        // Synchronous because BenchmarkDotNet 0.15.8 has no RunAsync; switch back to RunAsync on BenchmarkDotNet 0.16+.
        Summary summary = BenchmarkRunner.Run<T>(config: config);

        Assert.False(condition: summary.HasCriticalValidationErrors, logger.GetLog());

        return ValueTask.FromResult((summary, logger));
    }

    [SuppressMessage(
        category: "FunFair.CodeAnalysis",
        checkId: "FFS0041:Use ITestOutputHelper rather than System.Console in test projects",
        Justification = "Static helper with no ITestOutputHelper available"
    )]
    private static TimeSpan GetBenchmarkBuildTimeout()
    {
        string? value = Environment.GetEnvironmentVariable(BENCHMARK_BUILD_TIMEOUT_SECONDS_ENVIRONMENT_VARIABLE);

        if (string.IsNullOrEmpty(value))
        {
            return DefaultBenchmarkBuildTimeout;
        }

        if (
            int.TryParse(value, style: NumberStyles.Integer, provider: CultureInfo.InvariantCulture, out int seconds)
            && seconds > 0
        )
        {
            return TimeSpan.FromSeconds(seconds);
        }

        Console.Error.WriteLine(
            $"Ignoring invalid {BENCHMARK_BUILD_TIMEOUT_SECONDS_ENVIRONMENT_VARIABLE} value '{value}': expected a positive integer number of seconds. Using default of {DefaultBenchmarkBuildTimeout}."
        );

        return DefaultBenchmarkBuildTimeout;
    }
}
#endif
