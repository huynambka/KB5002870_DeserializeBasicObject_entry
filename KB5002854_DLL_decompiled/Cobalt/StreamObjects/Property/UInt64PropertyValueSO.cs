using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class UInt64PropertyValueSO : StreamObject
{
	public const uint TypeId = 167u;

	public ulong Value { get; set; }

	public override uint TheTypeId => 167u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Value));
	}
}
