using System.IO;

namespace Cobalt.Base.IO;

public sealed class CobaltBinaryWriter : BinaryWriter
{
	public long Position
	{
		get
		{
			Flush();
			return BaseStream.Position;
		}
		set
		{
			Flush();
			BaseStream.Position = value;
		}
	}

	public CobaltBinaryWriter(Stream stream)
		: base(stream)
	{
	}

	public CobaltBinaryWriter(Bytes bytes)
		: this(new StreamFromBytes(bytes))
	{
	}

	public CobaltBinaryWriter(Bytes bytes, long position)
		: this(new StreamFromBytes(bytes, checked((ulong)position)))
	{
	}

	public void WriteAtom(Atom atom)
	{
		if (atom != null)
		{
			if (BaseStream is AtomBuilder atomBuilder)
			{
				atomBuilder.AppendAtom(atom);
				return;
			}
			Flush();
			new StreamFromBytes(atom).CopyTo(BaseStream);
		}
	}

	public void WriteBytes(Bytes bytes)
	{
		if (bytes != null)
		{
			Flush();
			new StreamFromBytes(bytes).CopyTo(BaseStream);
		}
	}

	public void Write(ArrayGuid guid)
	{
		Write(guid.ByteArray);
	}

	public void Seek(long offset, SeekOrigin seekOrigin)
	{
		Flush();
		BaseStream.Seek(offset, seekOrigin);
	}
}
