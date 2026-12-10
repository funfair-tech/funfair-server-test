using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FunFair.Test.Common.Mocks;
using FunFair.Test.Common.Mocks.Extensions;
using FunFair.Test.Infrastructure.Mocks;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;
using Xunit.Internal;

namespace FunFair.Test.Common.Tests;

public sealed class LoggingTestBaseTests : LoggingTestBase
{
    public LoggingTestBaseTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public void OutputOutputs()
    {
        DateTimeOffset now = MockDateTimeSources.Past.GetUtcNow();

        try
        {
            this.Output.WriteLine($"Hello World. It's {now}");
        }
        catch (Exception exception)
        {
            throw new FormatException(message: "Twit", innerException: exception);
        }
    }

    [Fact]
    public void LoggingOutputs()
    {
        ILogger<LoggingTestBaseTests> logger = this.GetTypedLogger<LoggingTestBaseTests>();

        DateTimeOffset now = MockDateTimeSources.Past.GetUtcNow();

        try
        {
            logger.LogHelloWorld(now);
        }
        catch (Exception exception)
        {
            throw new FormatException(message: "Twit", innerException: exception);
        }
    }

    [Fact]
    public void LoggingWithExceptionOutputs()
    {
        ILogger<LoggingTestBaseTests> logger = this.GetTypedLogger<LoggingTestBaseTests>();

        DateTimeOffset now = MockDateTimeSources.Past.GetUtcNow();

        try
        {
            logger.LogHelloWorldFailed(now, new InvalidOperationException("Boom"));
        }
        catch (Exception exception)
        {
            throw new FormatException(message: "Twit", innerException: exception);
        }
    }

    [Fact]
    public void MakeFaker()
    {
        IReadOnlyList<ExampleObject> fake = MakeFake<ExampleObject>(
            rules: rules => rules.RuleFor(property: x => x.Name, setter: (f, _) => f.Company.Bs()),
            itemCount: 10
        );

        Assert.Equal(expected: 10, actual: fake.Count);

        fake.ForEach(item => this.Output.WriteLine($"* {item.Name}"));
    }

    [Fact]
    public void DisposingTwiceDoesNotThrow()
    {
        DisposeProbe probe = new(this.Output);
        probe.Dispose();
        probe.Dispose();
    }

    [Fact]
    public void ReportUnhandledExceptionDoesNotThrowWhenNoTestIsActive()
    {
        ITestOutputHelper output = GetSubstitute<ITestOutputHelper>();
        output
            .When(x => x.WriteLine(Arg.Any<string>()))
            .Do(_ => throw new InvalidOperationException("There is no currently active test."));

        using DisposeProbe probe = new(output);

        probe.RaiseUnobservedTaskException(
            new UnobservedTaskExceptionEventArgs(new AggregateException(new InvalidOperationException("Boom")))
        );

        output.Received(1).WriteLine(Arg.Any<string>());
    }

    private sealed class DisposeProbe : LoggingTestBase
    {
        public DisposeProbe(ITestOutputHelper output)
            : base(output) { }

        public void RaiseUnobservedTaskException(UnobservedTaskExceptionEventArgs args)
        {
            this.ReportUnhandledException(sender: null, args: args);
        }
    }
}
