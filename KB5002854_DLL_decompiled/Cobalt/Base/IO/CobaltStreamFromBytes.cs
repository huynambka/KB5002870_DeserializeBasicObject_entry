using System;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class CobaltStreamFromBytes : CobaltStreamOnRandomAccessStorageWithPosition
{
	private readonly Bytes _bytes;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool IsFixedLength => true;

	protected override long InternalPosition { get; set; }

	protected override long InternalLength => _bytes.Length;

	public CobaltStreamFromBytes(Bytes bytes, PositiveInt initialPosition)
	{
		_bytes = bytes;
		InternalPosition = (long)initialPosition;
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _bytes.Read(InternalPosition, buffer, offset, count);
		checked
		{
			InternalPosition += num;
			return num;
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override CobaltStream OnFork(long? position = null)
	{
		return new CobaltStreamFromBytes(_bytes, position ?? InternalPosition);
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		if (length == 0)
		{
			return Atom.Empty;
		}
		Range range = Range.CreateFromFirstAndSize(InternalPosition, length);
		if (readExactLength && !_bytes.DataRange.Contains(range))
		{
			throw new EndOfStreamException();
		}
		Atom atom = Atom.CreateFromBytesCopy(new BytesRange(_bytes, Range.Intersection(_bytes.DataRange, range)));
		checked
		{
			InternalPosition += atom.Length;
			return atom;
		}
	}
}
