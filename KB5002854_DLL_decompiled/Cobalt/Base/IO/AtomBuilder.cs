using System;
using System.Collections.Generic;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class AtomBuilder : Stream
{
	private Bytes _pendingWrites;

	private Stream _pendingWriteStream;

	private List<Atom> _atoms = new List<Atom>();

	private long _atomsLength;

	private Stream PendingWriteStream
	{
		get
		{
			if (_pendingWriteStream == null)
			{
				_pendingWrites = Bytes.TemporaryBytes();
				_pendingWriteStream = new StreamFromBytes(_pendingWrites);
			}
			return _pendingWriteStream;
		}
	}

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length
	{
		get
		{
			throw new NotSupportedException("Stream only supports appends");
		}
	}

	public override long Position
	{
		get
		{
			return checked(_atomsLength + ((_pendingWrites != null) ? _pendingWrites.Length : 0));
		}
		set
		{
			throw new NotSupportedException("Stream only supports appends");
		}
	}

	public AtomBuilder(PositiveInt sizeHint = default(PositiveInt))
	{
	}

	public void WriteBytes(byte[] buffer, int offset, int count)
	{
		PendingWriteStream.Write(buffer, offset, count);
	}

	public void AppendAtom(Atom atom)
	{
		if (atom.Length == 0)
		{
			return;
		}
		checked
		{
			if (!(atom is INoCopyAtom) && !(atom is IVirtualAtom) && atom.Length < 1024)
			{
				if (atom is IComposedAtom composedAtom)
				{
					{
						foreach (Atom constituentAtom in composedAtom.GetConstituentAtoms())
						{
							AppendAtom(constituentAtom);
						}
						return;
					}
				}
				new StreamFromBytes(atom).OurCopyTo(PendingWriteStream);
			}
			else
			{
				FlushPendingWrites();
				_atoms.Add(atom);
				_atomsLength += atom.Length;
			}
		}
	}

	public long AppendStream(Stream source, long countOfBytesToCopy = long.MaxValue, bool mustCopyExactCountOfBytes = false)
	{
		return source.OurCopyTo(PendingWriteStream, countOfBytesToCopy, mustCopyExactCountOfBytes);
	}

	public long AppendStream(Bytes source)
	{
		return source.CopyTo(PendingWriteStream);
	}

	public Atom FinishBuild(Action<Atom, Range> onAtomAndRange = null)
	{
		FlushPendingWrites();
		List<Atom> atoms = _atoms;
		_atoms = null;
		if (atoms.Count == 0)
		{
			return Atom.Empty;
		}
		if (atoms.Count == 1)
		{
			return atoms[0];
		}
		checked
		{
			if (onAtomAndRange != null)
			{
				ulong num = 0uL;
				foreach (Atom item in atoms)
				{
					onAtomAndRange(item, Range.CreateFromFirstAndSize(num, (ulong)item.Length));
					num += (ulong)item.Length;
				}
			}
			return Atom.CreateFromAtoms(atoms);
		}
	}

	private void FlushPendingWrites()
	{
		checked
		{
			if (_pendingWriteStream != null)
			{
				_pendingWriteStream.Flush();
				MemoryAtom memoryAtom = new MemoryAtom(_pendingWrites);
				_atoms.Add(memoryAtom);
				_atomsLength += memoryAtom.Length;
				_pendingWrites = null;
				_pendingWriteStream = null;
			}
		}
	}

	public override void Flush()
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("Stream only supports appends");
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException("Stream only supports appends");
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException("Stream only supports appends");
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		WriteBytes(buffer, offset, count);
	}
}
