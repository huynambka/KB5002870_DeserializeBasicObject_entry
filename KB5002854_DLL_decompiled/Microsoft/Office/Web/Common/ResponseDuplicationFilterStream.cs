using System;
using System.IO;

namespace Microsoft.Office.Web.Common;

public class ResponseDuplicationFilterStream : Stream
{
	private readonly Stream _innerStream;

	private readonly MemoryStream _copyStream;

	public override bool CanRead => _innerStream.CanRead;

	public override bool CanSeek => _innerStream.CanSeek;

	public override bool CanWrite => _innerStream.CanWrite;

	public override long Length => _copyStream.Length;

	public override long Position
	{
		get
		{
			return _innerStream.Position;
		}
		set
		{
			_copyStream.Position = value;
			_innerStream.Position = value;
		}
	}

	public ResponseDuplicationFilterStream(Stream inner)
	{
		_innerStream = inner;
		_copyStream = new MemoryStream();
	}

	public override void Flush()
	{
		_innerStream.Flush();
		_copyStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (!CanRead)
		{
			throw new NotSupportedException("Read() not supported by the ResponseDuplicationFilter.");
		}
		byte[] buffer2 = new byte[buffer.Length];
		_innerStream.Read(buffer2, offset, count);
		return _copyStream.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (!CanSeek)
		{
			throw new NotSupportedException("Seek() not supported by the ResponseDuplicationFilter.");
		}
		long num = _copyStream.Seek(offset, origin);
		long num2 = _innerStream.Seek(offset, origin);
		Log.ShipAssertTag(2885411u, (LogCategory)670, num == num2, "Seek() returned different results for the [copyStream: {0}] and [innerStream: {1}]", num, num2);
		return num2;
	}

	public override void SetLength(long value)
	{
		_copyStream.SetLength(value);
		_innerStream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (!CanWrite)
		{
			throw new NotSupportedException("Write() not supported by the ResponseDuplicationFilter.");
		}
		_copyStream.Write(buffer, offset, count);
		_innerStream.Write(buffer, offset, count);
	}

	public MemoryStream GetCopiedStream()
	{
		return _copyStream;
	}
}
