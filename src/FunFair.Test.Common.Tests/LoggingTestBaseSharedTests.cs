using System;
using System.Collections.Generic;
using FunFair.Test.Common.Mocks;
using FunFair.Test.Common.Mocks.Extensions;
using FunFair.Test.Infrastructure.Mocks;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Internal;

namespace FunFair.Test.Common.Tests;

internal static class LoggingTestBaseSharedTests
{
    public static void OutputOutputs(ITestOutputHelper output)
    {
        DateTimeOffset now = MockDateTimeSources.Past.GetUtcNow();

        try
        {
            output.WriteLine($"Hello World. It's {now}");
        }
        catch (Exception exception)
        {
            throw new FormatException(message: "Twit", innerException: exception);
        }
    }

    public static void LoggingOutputs<TTest>(ILogger<TTest> logger)
    {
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

    public static void MakeFaker(ITestOutputHelper output, Func<IReadOnlyList<ExampleObject>> makeFake)
    {
        IReadOnlyList<ExampleObject> fake = makeFake();

        Assert.Equal(expected: 10, actual: fake.Count);

        fake.ForEach(item => output.WriteLine($"* {item.Name}"));
    }
}
