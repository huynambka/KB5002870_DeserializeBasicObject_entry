using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class NonDisposingStream : Stream
{
	private readonly Stream innerStream;

	public override bool CanRead => innerStream.CanRead;

	public override bool CanSeek => innerStream.CanSeek;

	public override bool CanWrite => innerStream.CanWrite;

	public override long Length => innerStream.Length;

	public override long Position
	{
		get
		{
			return innerStream.Position;
		}
		set
		{
			innerStream.Position = value;
		}
	}

	internal NonDisposingStream(Stream innerStream)
	{
		this.innerStream = innerStream;
	}

	public override void Flush()
	{
		innerStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return innerStream.Read(buffer, offset, count);
	}

	public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return await innerStream.ReadAsync(buffer, offset, count, cancellationToken);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return innerStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		innerStream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		innerStream.Write(buffer, offset, count);
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return innerStream.WriteAsync(buffer, offset, count, cancellationToken);
	}
}
