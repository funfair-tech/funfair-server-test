using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace FunFair.Test.Infrastructure.Mocks;

public sealed class SpyHttpContent : HttpContent
{
    private readonly Stream _stream;

    public SpyHttpContent(Stream stream)
    {
        this._stream = stream;
    }

    protected override Task<Stream> CreateContentReadStreamAsync()
    {
        return Task.FromResult(this._stream);
    }

    protected override Stream CreateContentReadStream(CancellationToken cancellationToken)
    {
        return this._stream;
    }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
    {
        return this._stream.CopyToAsync(stream);
    }

    protected override bool TryComputeLength(out long length)
    {
        if (this._stream.CanSeek)
        {
            length = this._stream.Length;

            return true;
        }

        length = 0;

        return false;
    }

    protected override void Dispose(bool disposing)
    {
        this._stream.Dispose();

        base.Dispose(disposing);
    }
}
