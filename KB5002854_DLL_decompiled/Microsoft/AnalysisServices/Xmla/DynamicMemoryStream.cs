using System.IO;

namespace Microsoft.AnalysisServices.Xmla;

internal sealed class DynamicMemoryStream : MemoryStream
{
	private MemoryStream internalMemoryStream;

	public override bool CanRead => internalMemoryStream.CanRead;

	public override bool CanSeek => internalMemoryStream.CanSeek;

	public override bool CanWrite => internalMemoryStream.CanWrite;

	public override long Length => internalMemoryStream.Length;

	public override long Position
	{
		get
		{
			return internalMemoryStream.Position;
		}
		set
		{
			internalMemoryStream.Position = value;
		}
	}

	internal DynamicMemoryStream()
	{
		internalMemoryStream = new MemoryStream();
	}

	public void SignalReadComplete()
	{
		internalMemoryStream.Dispose();
		internalMemoryStream = new MemoryStream();
	}

	public override void Flush()
	{
		internalMemoryStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return internalMemoryStream.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return internalMemoryStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		internalMemoryStream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		internalMemoryStream.Write(buffer, offset, count);
	}

	public override byte[] ToArray()
	{
		return internalMemoryStream.ToArray();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			internalMemoryStream.Dispose();
		}
		base.Dispose(disposing);
	}
}
