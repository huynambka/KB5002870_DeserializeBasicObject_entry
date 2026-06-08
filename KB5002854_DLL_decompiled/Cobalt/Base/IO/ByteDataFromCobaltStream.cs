namespace Cobalt.Base.IO;

public class ByteDataFromCobaltStream : ByteData
{
	public CobaltStream Stream { get; private set; }

	public override long? Length => checked(Stream.Length - Stream.Position);

	public ByteDataFromCobaltStream(CobaltStream stream)
	{
		Stream = stream;
	}

	protected override CobaltStream OnGetAsStream()
	{
		return Stream;
	}

	protected override Bytes OnGetAsBytes()
	{
		return Stream.ReadAtom(checked(Stream.Length - Stream.Position));
	}

	protected override Atom OnGetAsAtom()
	{
		return Stream.ReadAtom(checked(Stream.Length - Stream.Position));
	}
}
