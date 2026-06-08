using System;
using System.IO;

namespace Cobalt.Base.IO;

public class CobaltRandomAccessBinaryReader : CobaltBinaryReaderBase
{
	private readonly Bytes _data;

	private Stream _stream;

	private long _logicalPosition;

	public long Length => _data.Length;

	public long Position
	{
		get
		{
			return LogicalPosition;
		}
		set
		{
			ClearBuffer();
			_logicalPosition = value;
		}
	}

	public override long LogicalPosition => _logicalPosition;

	public CobaltRandomAccessBinaryReader(Bytes bytes, long initialPosition = 0L, int bufferSize = 4096)
		: base(bufferSize)
	{
		_data = bytes;
		_logicalPosition = initialPosition;
	}

	public CobaltRandomAccessBinaryReader(Atom atom, long initialPosition = 0L, int bufferSize = 4096)
		: base(bufferSize)
	{
		_data = atom;
		_logicalPosition = initialPosition;
	}

	protected override int ReadBytesInternal(byte[] buffer, int offset, int count)
	{
		int num = _data.Read(_logicalPosition, buffer, offset, count);
		checked
		{
			_logicalPosition += num;
			return num;
		}
	}

	protected override Atom ReadAtomInternal(PositiveInt length, bool readExactLength)
	{
		if (!(_data is Atom atom))
		{
			throw new ArgumentException("reader must be based on an atom based stream");
		}
		checked
		{
			Range range = Range.CreateFromFirstAndSize((ulong)_logicalPosition, length);
			if (readExactLength && !atom.DataRange.Contains(range))
			{
				throw new EndOfStreamException();
			}
			Atom atom2 = atom.MakeAtom(Range.Intersection(atom.DataRange, Range.CreateFromFirstAndSize((ulong)_logicalPosition, length)));
			_logicalPosition += atom2.Length;
			return atom2;
		}
	}

	protected override long MoveLogicalPositionForward(long amount)
	{
		checked
		{
			long num = Math.Min(amount, Math.Max(0L, _data.Length - _logicalPosition));
			_logicalPosition += num;
			return num;
		}
	}

	protected override void StartBufferingRead()
	{
		if (_stream != null)
		{
			throw new ShipAssertFailedException();
		}
		_stream = new StreamFromBytes(_data, _logicalPosition);
	}

	protected override int ReadBytesForBuffer(byte[] buffer, int offset, int count)
	{
		return _stream.Read(buffer, offset, count);
	}

	protected override void FinishBufferingRead()
	{
		if (_stream == null)
		{
			throw new ShipAssertFailedException();
		}
		_stream = null;
	}
}
