using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class ObjectGroupObjectMetaDataSO : StreamObject
{
	public const uint TypeId = 120u;

	public ulong ChangeFrequency { get; set; }

	public override uint TheTypeId => 120u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ChangeFrequency = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		UInt64BinarySerializer.WriteToBinary(writer, ChangeFrequency);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(ChangeFrequency));
	}
}
