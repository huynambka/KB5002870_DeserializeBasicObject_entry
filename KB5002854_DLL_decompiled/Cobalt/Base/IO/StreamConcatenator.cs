using System;
using System.IO;

namespace Cobalt.Base.IO;

public class StreamConcatenator : Stream
{
	private readonly Stream _stream1;

	private readonly Stream _stream2;

	private long _seekPosition;

	public override bool CanRead => true;

	public override bool CanSeek
	{
		get
		{
			if (_stream1.CanSeek)
			{
				return _stream2.CanSeek;
			}
			return false;
		}
	}

	public override bool CanWrite => false;

	public override long Length => checked(_stream1.Length + _stream2.Length);

	public override long Position
	{
		get
		{
			return _seekPosition;
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public StreamConcatenator(Stream stream1, Stream stream2)
	{
		if (!stream1.CanRead || !stream2.CanRead)
		{
			throw new ArgumentException("Streams must be readable");
		}
		_stream1 = stream1;
		_stream2 = stream2;
		if (stream1.CanSeek)
		{
			_stream1.Position = 0L;
		}
		if (stream2.CanSeek)
		{
			_stream2.Position = 0L;
		}
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (!CanSeek)
		{
			throw new NotSupportedException("The stream does not support seeking");
		}
		checked
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				_seekPosition = offset;
				break;
			case SeekOrigin.End:
				_seekPosition = Length + offset;
				break;
			case SeekOrigin.Current:
				_seekPosition += offset;
				break;
			default:
				throw new ArgumentException("Unknown SeekOrigin value");
			}
			if (_seekPosition < 0)
			{
				throw new IOException("Seeking is attempted before beginning of the stream.");
			}
			_stream1.Position = offset;
			_stream2.Position = Math.Max(0L, offset - _stream1.Length);
			return _seekPosition;
		}
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		checked
		{
			int num = ((_seekPosition >= _stream1.Length) ? _stream2.Read(buffer, offset, count) : _stream1.Read(buffer, offset, (int)Math.Min(count, _stream1.Length - _seekPosition)));
			_seekPosition += num;
			return num;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
