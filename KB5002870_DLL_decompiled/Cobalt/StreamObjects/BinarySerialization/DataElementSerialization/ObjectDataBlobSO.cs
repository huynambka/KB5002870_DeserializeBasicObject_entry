using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class ObjectDataBlobSO : StreamObject
{
	public const uint TypeId = 2u;

	public Atom BinaryData { get; set; }

	public override uint TheTypeId => 2u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BinaryData = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, BinaryData);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(BinaryData));
	}
}
