using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Mocks;
using Xunit;

namespace FunFair.Test.Infrastructure.Tests.Mocks;

public sealed class SpyHttpContentTests : TestBase
{
    private static readonly byte[] Data = [10, 20, 30, 40];

    [Fact]
    public async Task ReadAsStreamAsync_ReturnsBackingStreamAsync()
    {
        await using MemoryStream backing = new(Data);
        using SpyHttpContent content = new(backing);

        Stream result = await content.ReadAsStreamAsync(this.CancellationToken());

        Assert.Same(expected: backing, actual: result);
    }

    [Fact]
    public void ReadAsStream_ReturnsBackingStream()
    {
        using MemoryStream backing = new(Data);
        using SpyHttpContent content = new(backing);

        Stream result = content.ReadAsStream(this.CancellationToken());

        Assert.Same(expected: backing, actual: result);
    }

    [Fact]
    public async Task ReadAsByteArrayAsync_ReturnsBackingStreamContentAsync()
    {
        await using MemoryStream backing = new(Data);
        using SpyHttpContent content = new(backing);

        byte[] result = await content.ReadAsByteArrayAsync(this.CancellationToken());

        Assert.Equal(expected: Data, actual: result);
    }

    [Fact]
    public void ContentLength_IsBackingStreamLength_WhenSeekable()
    {
        using MemoryStream backing = new(Data);
        using SpyHttpContent content = new(backing);

        Assert.Equal(expected: Data.Length, actual: content.Headers.ContentLength);
    }

    [Fact]
    public void ContentLength_IsUnknown_WhenNotSeekable()
    {
        using MemoryStream compressed = new();
        using GZipStream backing = new(stream: compressed, mode: CompressionMode.Decompress);
        using SpyHttpContent content = new(backing);

        Assert.Null(content.Headers.ContentLength);
    }

    [Fact]
    public async Task Dispose_OfReadStream_IsObservableThroughDisposeCountingStreamAsync()
    {
        DisposeCountingStream backing = new(new MemoryStream(Data));
        using SpyHttpContent content = new(backing);

        Stream result = await content.ReadAsStreamAsync(this.CancellationToken());
        await result.DisposeAsync();

        Assert.Equal(expected: 1, actual: backing.DisposeAsyncCount);
    }

    [Fact]
    public void Dispose_DisposesBackingStream()
    {
        DisposeCountingStream backing = new(new MemoryStream(Data));
        SpyHttpContent content = new(backing);

        content.Dispose();

        Assert.Equal(expected: 1, actual: backing.DisposeCount);
    }
}
