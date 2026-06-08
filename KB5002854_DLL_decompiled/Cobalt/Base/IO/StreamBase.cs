using System;
using System.IO;

namespace Cobalt.Base.IO;

public abstract class StreamBase : Stream
{
	private long _seekPosition;

	public override bool CanSeek => true;

	public sealed override long Position
	{
		get
		{
			return _seekPosition;
		}
		set
		{
			if (!CanSeek)
			{
				throw new NotSupportedException("The stream does not support seeking");
			}
			_seekPosition = value;
		}
	}

	protected StreamBase()
	{
	}

	protected StreamBase(PositiveInt seekPosition)
	{
		_seekPosition = (long)seekPosition;
	}

	protected abstract int OnRead(Range rangeToRead, byte[] buffer, int offset);

	protected abstract void OnWrite(Range rangeToWrite, byte[] buffer, int offset);

	public sealed override long Seek(long offset, SeekOrigin origin)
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
			return _seekPosition;
		}
	}

	public sealed override int Read(byte[] buffer, int offset, int count)
	{
		if (count == 0)
		{
			return 0;
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is larger than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			int num = 0;
			int num2;
			do
			{
				num2 = OnRead(Range.CreateFromFirstAndSize((ulong)_seekPosition, (ulong)(count - num)), buffer, offset);
				num += num2;
				offset += num2;
				_seekPosition += num2;
			}
			while (num2 > 0 && num < count);
			return num;
		}
	}

	public sealed override void Write(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is larger than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			if (count != 0)
			{
				OnWrite(Range.CreateFromFirstAndSize((ulong)_seekPosition, (ulong)count), buffer, offset);
				_seekPosition += count;
			}
		}
	}
}
