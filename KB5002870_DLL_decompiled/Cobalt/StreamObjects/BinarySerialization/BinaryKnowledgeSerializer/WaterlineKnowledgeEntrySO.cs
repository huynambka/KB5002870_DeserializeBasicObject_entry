using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class WaterlineKnowledgeEntrySO : StreamObject
{
	public const uint TypeId = 4u;

	public ExtendedGuid WaterlineId { get; set; }

	public ulong WaterlineValue { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 4u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		WaterlineId = ExtendedGuid.ReadFromBinary(reader);
		WaterlineValue = UInt64BinarySerializer.ReadFromBinary(reader);
		ReservedMustBeZero = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ExtendedGuid.WriteToBinary(writer, WaterlineId);
		UInt64BinarySerializer.WriteToBinary(writer, WaterlineValue);
		UInt64BinarySerializer.WriteToBinary(writer, ReservedMustBeZero);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ExtendedGuid.GetBinarySerializedSize(WaterlineId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(WaterlineValue);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(ReservedMustBeZero);
		}
	}
}
