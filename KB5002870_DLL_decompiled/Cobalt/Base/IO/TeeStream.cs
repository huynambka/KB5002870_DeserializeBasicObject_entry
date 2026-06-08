using System;
using System.IO;

namespace Cobalt.Base.IO;

public class TeeStream : Stream
{
	private readonly Stream _source;

	private readonly Stream _destination;

	private long _furthestPositionCopied;

	public override bool CanRead => _source.CanRead;

	public override bool CanSeek => _source.CanSeek;

	public override bool CanWrite => false;

	public override long Length => _source.Length;

	public override long Position
	{
		get
		{
			return _source.Position;
		}
		set
		{
			Seek(value, SeekOrigin.Current);
		}
	}

	public TeeStream(Stream source, Stream destination)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!source.CanRead)
		{
			throw new ArgumentException("The source stream must be readable.", "source");
		}
		if (!destination.CanWrite)
		{
			throw new ArgumentException("The destination stream must be writeable.", "destination");
		}
		_source = source;
		_destination = destination;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		if (_source.CanSeek)
		{
			_source.Position = 0L;
			if (_destination.Position != 0)
			{
				throw new CatastrophicBugException("TeeStream should not have moved the position of the destination stream if the source stream supports seeking.");
			}
		}
		_source.CopyTo(_destination);
		_destination.Flush();
		_source.Dispose();
		_destination.Dispose();
	}

	public override void Flush()
	{
		_source.Flush();
		_destination.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return _source.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException("TeeStream presently only supports read-only operations.");
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _source.Read(buffer, offset, count);
		checked
		{
			if (!_source.CanSeek)
			{
				_destination.Write(buffer, offset, num);
				_furthestPositionCopied += num;
				if (_destination.Position != _furthestPositionCopied)
				{
					throw new IOException("TeeStream could not write to the destination stream all that was read from the source stream.");
				}
			}
			return num;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException("TeeStream presently does not support writing.");
	}
}
