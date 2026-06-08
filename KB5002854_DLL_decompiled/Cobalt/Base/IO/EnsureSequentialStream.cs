using System;
using System.IO;

namespace Cobalt.Base.IO;

public class EnsureSequentialStream : Stream
{
	private readonly Stream _stream;

	public override bool CanRead => _stream.CanRead;

	public override bool CanSeek => false;

	public override bool CanWrite => _stream.CanWrite;

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public EnsureSequentialStream(Stream stream)
	{
		_stream = stream;
	}

	public override void Flush()
	{
		_stream.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (origin == SeekOrigin.Current)
		{
			return _stream.Seek(offset, origin);
		}
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return _stream.Read(buffer, offset, count);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		_stream.Write(buffer, offset, count);
	}
}
