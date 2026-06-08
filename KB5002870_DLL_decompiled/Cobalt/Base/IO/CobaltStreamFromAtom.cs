using System;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class CobaltStreamFromAtom : CobaltStreamOnRandomAccessStorageWithPosition
{
	private readonly Atom _atom;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool IsFixedLength => true;

	protected override long InternalPosition { get; set; }

	protected override long InternalLength => _atom.Length;

	public CobaltStreamFromAtom(Atom atom, PositiveInt initialPosition)
	{
		_atom = atom;
		InternalPosition = (long)initialPosition;
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _atom.Read(InternalPosition, buffer, offset, count);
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
		return new CobaltStreamFromAtom(_atom, position ?? InternalPosition);
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		if (length == 0)
		{
			return Atom.Empty;
		}
		Range range = Range.CreateFromFirstAndSize(InternalPosition, length);
		if (readExactLength && !_atom.DataRange.Contains(range))
		{
			throw new EndOfStreamException();
		}
		Atom atom = _atom.MakeAtom(Range.Intersection(_atom.DataRange, range));
		checked
		{
			InternalPosition += atom.Length;
			return atom;
		}
	}
}
