using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class SerialNumberKnowledgeRangeEntrySO : StreamObject
{
	public const uint TypeId = 15u;

	public ArrayGuid SerialNumberGuidComponent { get; set; }

	public ulong IntegerFirst { get; set; }

	public ulong IntegerLast { get; set; }

	public override uint TheTypeId => 15u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		SerialNumberGuidComponent = ArrayGuid.ReadFromBinary(reader);
		IntegerFirst = UInt64BinarySerializer.ReadFromBinary(reader);
		IntegerLast = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, SerialNumberGuidComponent);
		UInt64BinarySerializer.WriteToBinary(writer, IntegerFirst);
		UInt64BinarySerializer.WriteToBinary(writer, IntegerLast);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(SerialNumberGuidComponent);
			num += UInt64BinarySerializer.GetBinarySerializedSize(IntegerFirst);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(IntegerLast);
		}
	}
}
