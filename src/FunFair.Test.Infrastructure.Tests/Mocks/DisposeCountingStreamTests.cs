using System;
using System.IO;
using System.Threading.Tasks;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Mocks;
using Xunit;

namespace FunFair.Test.Infrastructure.Tests.Mocks;

public sealed class DisposeCountingStreamTests : TestBase
{
    private static readonly byte[] Data = [1, 2, 3, 4, 5];

    [Fact]
    public void Capabilities_AreForwardedFromInnerStream()
    {
        using MemoryStream readOnly = new(buffer: Data, writable: false);
        using DisposeCountingStream stream = new(readOnly);

        Assert.True(condition: stream.CanRead, userMessage: "Should be readable");
        Assert.True(condition: stream.CanSeek, userMessage: "Should be seekable");
        Assert.False(condition: stream.CanWrite, userMessage: "Should not be writable");
        Assert.Equal(expected: Data.Length, actual: stream.Length);
    }

    [Fact]
    public void Read_ReturnsInnerStreamContent()
    {
        using MemoryStream inner = new(Data);
        using DisposeCountingStream stream = new(inner);

        byte[] buffer = new byte[Data.Length];
        int read = stream.Read(buffer: buffer, offset: 0, count: buffer.Length);

        Assert.Equal(expected: Data.Length, actual: read);
        Assert.Equal(expected: Data, actual: buffer);
        Assert.Equal(expected: Data.Length, actual: inner.Position);
    }

    [Fact]
    public async Task ReadAsync_Memory_ReturnsInnerStreamContentAsync()
    {
        await using MemoryStream inner = new(Data);
        await using DisposeCountingStream stream = new(inner);

        byte[] buffer = new byte[Data.Length];
        int read = await stream.ReadAsync(buffer: buffer.AsMemory(), cancellationToken: this.CancellationToken());

        Assert.Equal(expected: Data.Length, actual: read);
        Assert.Equal(expected: Data, actual: buffer);
    }

    [Fact]
    public void Write_WritesToInnerStream()
    {
        using MemoryStream inner = new();
        using DisposeCountingStream stream = new(inner);

        stream.Write(buffer: Data, offset: 0, count: Data.Length);

        Assert.Equal(expected: Data, actual: inner.ToArray());
    }

    [Fact]
    public void Flush_IsForwardedToInnerStream()
    {
        using MemoryStream target = new();
        using BufferedStream inner = new(target);
        using DisposeCountingStream stream = new(inner);

        stream.Write(buffer: Data, offset: 0, count: Data.Length);
        Assert.Empty(target.ToArray());

        stream.Flush();

        Assert.Equal(expected: Data, actual: target.ToArray());
    }

    [Fact]
    public async Task FlushAsync_IsForwardedToInnerStreamAsync()
    {
        await using MemoryStream target = new();
        await using BufferedStream inner = new(target);
        await using DisposeCountingStream stream = new(inner);

        await stream.WriteAsync(buffer: Data.AsMemory(), cancellationToken: this.CancellationToken());
        Assert.Empty(target.ToArray());

        await stream.FlushAsync(this.CancellationToken());

        Assert.Equal(expected: Data, actual: target.ToArray());
    }

    [Fact]
    public async Task WriteAsync_Memory_WritesToInnerStreamAsync()
    {
        await using MemoryStream inner = new();
        await using DisposeCountingStream stream = new(inner);

        await stream.WriteAsync(buffer: Data.AsMemory(), cancellationToken: this.CancellationToken());

        Assert.Equal(expected: Data, actual: inner.ToArray());
    }

    [Fact]
    public void Seek_And_Position_AreForwardedToInnerStream()
    {
        using MemoryStream inner = new(Data);
        using DisposeCountingStream stream = new(inner);

        long sought = stream.Seek(offset: 2, origin: SeekOrigin.Begin);

        Assert.Equal(expected: 2, actual: sought);
        Assert.Equal(expected: 2, actual: inner.Position);

        stream.Position = 4;

        Assert.Equal(expected: 4, actual: inner.Position);
        Assert.Equal(expected: 4, actual: stream.Position);
    }

    [Fact]
    public void SetLength_IsForwardedToInnerStream()
    {
        using MemoryStream inner = new();
        using DisposeCountingStream stream = new(inner);

        stream.SetLength(7);

        Assert.Equal(expected: 7, actual: inner.Length);
    }

    [Fact]
    public void Dispose_CountsEachCall_AndDisposesInnerStream()
    {
        MemoryStream inner = new(Data);
        DisposeCountingStream stream = new(inner);

        stream.Dispose();
        stream.Dispose();

        Assert.Equal(expected: 2, actual: stream.DisposeCount);
        Assert.Equal(expected: 0, actual: stream.DisposeAsyncCount);
        Assert.False(condition: inner.CanRead, userMessage: "Inner stream should be disposed");
    }

    [Fact]
    public async Task DisposeAsync_CountsEachCallInBothTotals_AndDisposesInnerStreamAsync()
    {
        MemoryStream inner = new(Data);
        DisposeCountingStream stream = new(inner);

        await stream.DisposeAsync();
        await stream.DisposeAsync();

        Assert.Equal(expected: 2, actual: stream.DisposeAsyncCount);
        Assert.Equal(expected: 2, actual: stream.DisposeCount);
        Assert.False(condition: inner.CanRead, userMessage: "Inner stream should be disposed");
    }
}
