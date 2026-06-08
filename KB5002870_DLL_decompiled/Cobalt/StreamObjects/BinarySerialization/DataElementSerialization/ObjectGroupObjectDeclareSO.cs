using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class ObjectGroupObjectDeclareSO : StreamObject
{
	public const uint TypeId = 24u;

	public ObjectId ObjectId { get; set; }

	public ulong PartitionId { get; set; }

	public ulong SizeOfObjectData { get; set; }

	public ulong CountOfObjectRefs { get; set; }

	public ulong CountOfCellRefs { get; set; }

	public override uint TheTypeId => 24u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ObjectId = ObjectId.ReadFromBinary(reader);
		PartitionId = UInt64BinarySerializer.ReadFromBinary(reader);
		SizeOfObjectData = UInt64BinarySerializer.ReadFromBinary(reader);
		CountOfObjectRefs = UInt64BinarySerializer.ReadFromBinary(reader);
		CountOfCellRefs = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ObjectId.WriteToBinary(writer, ObjectId);
		UInt64BinarySerializer.WriteToBinary(writer, PartitionId);
		UInt64BinarySerializer.WriteToBinary(writer, SizeOfObjectData);
		UInt64BinarySerializer.WriteToBinary(writer, CountOfObjectRefs);
		UInt64BinarySerializer.WriteToBinary(writer, CountOfCellRefs);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ObjectId.GetBinarySerializedSize(ObjectId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(PartitionId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(SizeOfObjectData);
			num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfObjectRefs);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(CountOfCellRefs);
		}
	}
}
