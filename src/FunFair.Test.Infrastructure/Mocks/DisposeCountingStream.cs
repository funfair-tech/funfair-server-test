using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FunFair.Test.Infrastructure.Mocks;

public sealed class DisposeCountingStream : Stream
{
    private readonly Stream _inner;
    private int _disposeAsyncCount;
    private int _disposeCount;

    public DisposeCountingStream(Stream inner)
    {
        this._inner = inner;
    }

    public int DisposeCount => Volatile.Read(ref this._disposeCount);

    public int DisposeAsyncCount => Volatile.Read(ref this._disposeAsyncCount);

    public override bool CanRead => this._inner.CanRead;

    public override bool CanSeek => this._inner.CanSeek;

    public override bool CanWrite => this._inner.CanWrite;

    public override long Length => this._inner.Length;

    public override long Position
    {
        get => this._inner.Position;
        set => this._inner.Position = value;
    }

    public override void Flush()
    {
        this._inner.Flush();
    }

    public override Task FlushAsync(CancellationToken cancellationToken)
    {
        return this._inner.FlushAsync(cancellationToken);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return this._inner.Read(buffer: buffer, offset: offset, count: count);
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        return this._inner.ReadAsync(buffer: buffer, cancellationToken: cancellationToken);
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        return this._inner.Seek(offset: offset, origin: origin);
    }

    public override void SetLength(long value)
    {
        this._inner.SetLength(value);
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        this._inner.Write(buffer: buffer, offset: offset, count: count);
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        return this._inner.WriteAsync(buffer: buffer, cancellationToken: cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        Interlocked.Increment(ref this._disposeCount);
        this._inner.Dispose();

        base.Dispose(disposing);
    }

    // Stream.DisposeAsync completes through Dispose(bool), so an async dispose is counted in both totals.
    public override async ValueTask DisposeAsync()
    {
        Interlocked.Increment(ref this._disposeAsyncCount);
        await this._inner.DisposeAsync().ConfigureAwait(false);
        await base.DisposeAsync().ConfigureAwait(false);
    }
}
