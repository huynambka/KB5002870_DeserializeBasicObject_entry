using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetStreamDiffGramRequest;

internal class GetStreamDiffGramResponseSO : StreamObject
{
	public const uint TypeId = 149u;

	public Atom DiffGram { get; set; }

	public override uint TheTypeId => 149u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DiffGram = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, DiffGram);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(DiffGram));
	}
}
