using System.IO;

namespace Cobalt.Base.IO;

public class ByteDataFromStream : ByteData
{
	public Stream Stream { get; private set; }

	public override long? Length
	{
		get
		{
			if (!Stream.CanSeek)
			{
				return null;
			}
			return checked(Stream.Length - Stream.Position);
		}
	}

	public ByteDataFromStream(Stream stream)
	{
		Stream = stream;
	}

	protected override CobaltStream OnGetAsStream()
	{
		return CobaltStream.Get(Stream);
	}

	protected override Bytes OnGetAsBytes()
	{
		return new BytesFromStream(Stream);
	}

	protected override Atom OnGetAsAtom()
	{
		return Atom.CreateFromStreamCopy(Stream);
	}
}
