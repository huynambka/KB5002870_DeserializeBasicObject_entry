using System;
using System.IO;

namespace Cobalt.Base.IO;

public class BufferedSequentialStream : CobaltStream
{
	private Stream _sourceStream;

	private readonly int? _bufferSegmentSize;

	private StreamBuffer _buffer;

	private long _position;

	private long _pinnedPosition = -1L;

	public long BufferMemory
	{
		get
		{
			if (_buffer == null)
			{
				return 0L;
			}
			return _buffer.TotalMemory;
		}
	}

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool IsFixedLength => false;

	public override long LogicalPosition => _position;

	protected StreamBuffer Buffer
	{
		get
		{
			EnsureUsingBuffer();
			return _buffer;
		}
	}

	public BufferedSequentialStream(Stream sourceStream, int? bufferSegmentSize = null, bool useBufferImmediately = false)
	{
		_sourceStream = sourceStream;
		_bufferSegmentSize = bufferSegmentSize;
		if (useBufferImmediately)
		{
			EnsureUsingBuffer();
		}
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		checked
		{
			if (_sourceStream != null)
			{
				int num = _sourceStream.Read(buffer, offset, count);
				_position += num;
				return num;
			}
			EnsureBuffered(count);
			int num2 = Buffer.Read(_position, buffer, offset, count);
			_position += num2;
			return num2;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			if (_buffer != null)
			{
				_buffer.EnsureBuffered(this, Range.Nil);
			}
			_buffer = null;
			_sourceStream = null;
			_position = -1L;
			_pinnedPosition = -1L;
		}
	}

	protected override void OnPin()
	{
		EnsureUsingBuffer();
		_pinnedPosition = _position;
	}

	protected override void OnUnpin()
	{
		_pinnedPosition = -1L;
	}

	protected override CobaltStream OnFork(long? position = null)
	{
		return new BufferedSequentialStream(this, Buffer, position ?? _position);
	}

	private BufferedSequentialStream(BufferedSequentialStream source, StreamBuffer streamBuffer, long position)
	{
		_buffer = streamBuffer;
		_buffer.CloneOwnership(source, this);
		_position = position;
	}

	protected override void OnPinnedSeek(long position)
	{
		if (_pinnedPosition < 0 || position < _pinnedPosition || position > _position)
		{
			throw new ArgumentOutOfRangeException();
		}
		_position = position;
	}

	public override long SeekForward(long amount)
	{
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount");
		}
		long num = amount;
		long num2 = 0L;
		if (_sourceStream != null)
		{
			return base.SeekForward(amount);
		}
		checked
		{
			while (true)
			{
				int countOfBytes = ((num < int.MaxValue) ? Math.Min((int)num, Buffer.BufferSegmentSize) : Buffer.BufferSegmentSize);
				int num3 = EnsureBuffered(countOfBytes);
				if (num3 == 0)
				{
					break;
				}
				num2 += num3;
				num -= num3;
				_position += num3;
			}
			if (num2 > amount)
			{
				throw new ShipAssertFailedException();
			}
			return num2;
		}
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		if (length == 0)
		{
			return Atom.Empty;
		}
		checked
		{
			Atom atom;
			if (_sourceStream != null)
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				_sourceStream.OurCopyTo(atomBuilder, length, readExactLength);
				atom = atomBuilder.FinishBuild();
				_position += atom.Length;
				return atom;
			}
			Range range = Range.CreateFromFirstLast((_pinnedPosition >= 0) ? _pinnedPosition : _position, _position);
			Range range2 = Range.CreateFromFirstAndSize(_position, length);
			atom = Buffer.ReadAtom(this, Range.Union(range, range2), range2, readExactLength);
			_position += length;
			return atom;
		}
	}

	private int EnsureBuffered(int countOfBytes)
	{
		checked
		{
			Range range = Range.CreateFromMinMax((_pinnedPosition >= 0) ? _pinnedPosition : _position, _position + countOfBytes);
			return (int)((long)Buffer.EnsureBuffered(this, range).Max - _position);
		}
	}

	public void EnsureUsingBuffer()
	{
		if (_buffer == null)
		{
			_buffer = new StreamBuffer(_sourceStream, _bufferSegmentSize, _position);
			_buffer.EnsureBuffered(this, Range.CreateFromFirstAndSize(_position, 0), allowNilRange: true);
			_sourceStream = null;
		}
	}
}
