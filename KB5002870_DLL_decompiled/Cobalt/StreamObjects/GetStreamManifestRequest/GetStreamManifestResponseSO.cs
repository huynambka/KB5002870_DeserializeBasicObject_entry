using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamManifestRequest;

internal class GetStreamManifestResponseSO : StreamObject
{
	public const uint TypeId = 147u;

	public Atom Manifest { get; set; }

	public override uint TheTypeId => 147u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Manifest = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, Manifest);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(Manifest));
	}
}
