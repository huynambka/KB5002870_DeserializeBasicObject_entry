using System;
using System.IO;

namespace Microsoft.Office.Web.Common.IO;

public class BufferedReadingStream : Stream
{
	private Stream _internalStream;

	private bool _fDisposed;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			VerifyNotDisposed();
			return _internalStream.Length;
		}
	}

	public override long Position
	{
		get
		{
			VerifyNotDisposed();
			return _internalStream.Position;
		}
		set
		{
			VerifyNotDisposed();
			_internalStream.Position = value;
		}
	}

	public BufferedReadingStream(Stream internalStream)
	{
		if (internalStream == null)
		{
			throw new ArgumentNullException();
		}
		_internalStream = internalStream;
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		VerifyNotDisposed();
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (Position >= Length || count == 0)
			{
				return 0;
			}
			count = (int)Math.Min(_internalStream.Length - Position, count);
			int num = count;
			while (num > 0)
			{
				int num2 = _internalStream.Read(buffer, offset, num);
				if (num2 > num)
				{
					throw new InvalidOperationException("Stream read more than we requested");
				}
				num -= num2;
				offset += num2;
			}
			return count;
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		VerifyNotDisposed();
		return _internalStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (!_fDisposed)
		{
			_fDisposed = true;
			_internalStream.Dispose();
			_internalStream = null;
		}
	}

	private void VerifyNotDisposed()
	{
		if (_fDisposed)
		{
			throw new ObjectDisposedException("BufferedReadingStream");
		}
	}
}
