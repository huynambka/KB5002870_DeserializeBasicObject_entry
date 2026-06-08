using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class BinaryPropertyValueSO : StreamObject
{
	public const uint TypeId = 170u;

	public Atom Value { get; set; }

	public override uint TheTypeId => 170u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = Atom.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Atom.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Atom.GetBinarySerializedSize(Value));
	}
}
