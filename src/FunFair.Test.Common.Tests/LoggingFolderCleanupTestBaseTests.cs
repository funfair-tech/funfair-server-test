using System;
using System.Collections.Generic;
using System.IO;
using FunFair.Test.Common.Mocks;
using FunFair.Test.Common.Mocks.Extensions;
using FunFair.Test.Infrastructure.Mocks;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Internal;

namespace FunFair.Test.Common.Tests;

public sealed class LoggingFolderCleanupTestBaseTests : LoggingFolderCleanupTestBase
{
    public LoggingFolderCleanupTestBaseTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public void OutputOutputs()
    {
        LoggingTestBaseSharedTests.OutputOutputs(this.Output);
    }

    [Fact]
    public void LoggingOutputs()
    {
        LoggingTestBaseSharedTests.LoggingOutputs(this.GetTypedLogger<LoggingFolderCleanupTestBaseTests>());
    }

    [Fact]
    public void MakeFaker()
    {
        LoggingTestBaseSharedTests.MakeFaker(output: this.Output, makeFake: () =>
            MakeFake<ExampleObject>(
                rules: rules => rules.RuleFor(property: x => x.Name, setter: (f, _) => f.Company.Bs()),
                itemCount: 10
            )
        );
    }

    [Fact]
    public void CanWriteToFolder()
    {
        string directory = this.CreateFolderInTempFolder(Guid.NewGuid().ToString());

        string filename = Path.Combine(path1: directory, path2: "temp-file.bin");

        byte[] source = "Hello World"u8.ToArray();
        Assert.False(File.Exists(filename), $"File {filename} already exists before creation");
        File.WriteAllBytes(path: filename, bytes: source);
        Assert.True(File.Exists(filename), $"File {filename} doesn't exist when it has just been written");
        byte[] written = File.ReadAllBytes(filename);

        Assert.Equal(expected: source, actual: written);
    }

    [Fact]
    public void DisposeDeletesTempFolder()
    {
        string tempFolder;

        using (TempFolderProbe probe = new(this.Output))
        {
            tempFolder = probe.ExposedTempFolder;
            Assert.True(Directory.Exists(tempFolder), $"Temp folder {tempFolder} doesn't exist before dispose");
        }

        Assert.False(Directory.Exists(tempFolder), $"Temp folder {tempFolder} still exists after dispose");
    }

    private sealed class TempFolderProbe : LoggingFolderCleanupTestBase
    {
        public TempFolderProbe(ITestOutputHelper output)
            : base(output) { }

        public string ExposedTempFolder => this.TempFolder;
    }
}
