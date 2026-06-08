namespace Cobalt.Base.IO;

public class ByteDataFromAtom : ByteData
{
	public Atom Atom { get; private set; }

	public override long? Length => Atom.Length;

	public ByteDataFromAtom(Atom atom)
	{
		Atom = atom;
	}

	protected override CobaltStream OnGetAsStream()
	{
		return CobaltStream.Get(Atom);
	}

	protected override Bytes OnGetAsBytes()
	{
		return Atom;
	}

	protected override Atom OnGetAsAtom()
	{
		return Atom;
	}
}
