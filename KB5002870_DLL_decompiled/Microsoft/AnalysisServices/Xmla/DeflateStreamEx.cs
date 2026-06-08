using System;
using System.IO;
using System.IO.Compression;

namespace Microsoft.AnalysisServices.Xmla;

internal sealed class DeflateStreamEx : Stream
{
	private Stream baseStream;

	private DynamicMemoryStream memoryStream;

	private DeflateStream deflateStream;

	private bool disposed;

	public override bool CanRead => baseStream.CanRead;

	public override bool CanSeek => baseStream.CanSeek;

	public override bool CanWrite => baseStream.CanWrite;

	public override long Length => baseStream.Length;

	public override long Position
	{
		get
		{
			return baseStream.Position;
		}
		set
		{
			baseStream.Position = value;
		}
	}

	public DeflateStreamEx(Stream baseStream)
	{
		this.baseStream = baseStream;
		memoryStream = new DynamicMemoryStream();
		deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
	}

	public override void Flush()
	{
		baseStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return baseStream.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return baseStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		baseStream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		deflateStream.Write(buffer, offset, count);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		baseStream.Write(memoryStream.ToArray(), 0, Convert.ToInt32(memoryStream.Length));
		memoryStream.SignalReadComplete();
	}

	public override void Close()
	{
		InternalClose();
		baseStream.Close();
		disposed = true;
		base.Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			InternalClose();
			baseStream.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InternalClose()
	{
		deflateStream.Dispose();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		baseStream.Write(memoryStream.ToArray(), 0, Convert.ToInt32(memoryStream.Length));
		baseStream.Flush();
		memoryStream.Dispose();
	}
}
