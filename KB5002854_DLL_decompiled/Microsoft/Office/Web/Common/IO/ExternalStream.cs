using System;
using System.IO;

namespace Microsoft.Office.Web.Common.IO;

public class ExternalStream : Stream
{
	private readonly string _id = Guid.NewGuid().ToString();

	private IExternalStreamSource _source;

	private long _position;

	private bool _fDisposed;

	private long? _size;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			VerifyNotDisposed();
			if (!_size.HasValue)
			{
				_size = checked((long)_source.GetSize());
				Log.TraceTag(18419735u, (LogCategory)445, Log.Level.Spam, "ExternalStream - retrieving length from external source. id: {0} size: {1}", _id, _size);
			}
			return _size.Value;
		}
	}

	public override long Position
	{
		get
		{
			VerifyNotDisposed();
			return _position;
		}
		set
		{
			VerifyNotDisposed();
			Seek(value, SeekOrigin.Begin);
		}
	}

	public ExternalStream(IExternalStreamSource source)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		_source = source;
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
			Log.TraceTag(18419736u, (LogCategory)445, Log.Level.Spam, "ExternalStream - reading from external source. id: {0} position: {1} count: {2}", _id, _position, count);
			byte[] array = _source.ReadAt((ulong)_position, (uint)count);
			if (array == null || array.Length == 0)
			{
				return 0;
			}
			Log.TraceTag(18419737u, (LogCategory)445, Log.Level.Spam, "ExternalStream - read from external source. id: {0} amount: {1}", _id, array.Length);
			Seek(array.Length, SeekOrigin.Current);
			Array.Copy(array, 0, buffer, offset, array.Length);
			return array.Length;
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		VerifyNotDisposed();
		long num = 0L;
		checked
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				num = offset;
				break;
			case SeekOrigin.Current:
				num = Position + offset;
				break;
			case SeekOrigin.End:
				num = Length - offset;
				break;
			}
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			_position = num;
			return _position;
		}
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
			_source = null;
		}
	}

	private void VerifyNotDisposed()
	{
		if (_fDisposed)
		{
			throw new ObjectDisposedException("ExternalStream");
		}
	}
}
