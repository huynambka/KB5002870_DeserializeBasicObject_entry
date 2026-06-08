using System;
using System.IO;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class StreamWithOffset : Stream
{
	private Stream _baseStream;

	private long _offset;

	private long _size;

	private long _position;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => _size;

	public override long Position
	{
		get
		{
			return _position;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	internal StreamWithOffset(Stream baseStream, int offset, int size)
	{
		if (!baseStream.CanSeek || !baseStream.CanRead)
		{
			throw new InvalidOperationException();
		}
		if (offset < 0 || size < 0 || baseStream.Length < offset + size)
		{
			throw new InvalidOperationException();
		}
		_baseStream = baseStream;
		_offset = offset;
		_size = size;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		_baseStream = null;
	}

	public override void Flush()
	{
		throw new InvalidOperationException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new InvalidOperationException();
	}

	public override void SetLength(long value)
	{
		throw new InvalidOperationException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (count < 0)
		{
			throw OMExceptionManager.CreateOMArgumentException("count");
		}
		int num = (int)Math.Min(_size - _position, count);
		int num2 = num;
		long position = _baseStream.Position;
		try
		{
			_baseStream.Position = _offset + _position;
			num2 = _baseStream.Read(buffer, offset, num);
			_position += num2;
			return num2;
		}
		finally
		{
			_baseStream.Position = position;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new InvalidOperationException();
	}
}
