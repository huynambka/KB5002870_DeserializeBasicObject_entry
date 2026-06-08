namespace Cobalt.Base.IO;

public class ByteDataFromBytes : ByteData
{
	private Atom _cachedAtom;

	public Bytes Bytes { get; private set; }

	public override long? Length => Bytes.Length;

	public ByteDataFromBytes(Bytes bytes)
	{
		Bytes = bytes;
	}

	protected override CobaltStream OnGetAsStream()
	{
		return CobaltStream.Get(Bytes);
	}

	protected override Bytes OnGetAsBytes()
	{
		return Bytes;
	}

	protected override Atom OnGetAsAtom()
	{
		if (_cachedAtom == null)
		{
			_cachedAtom = Atom.CreateFromBytesCopy(Bytes);
		}
		return _cachedAtom;
	}
}
