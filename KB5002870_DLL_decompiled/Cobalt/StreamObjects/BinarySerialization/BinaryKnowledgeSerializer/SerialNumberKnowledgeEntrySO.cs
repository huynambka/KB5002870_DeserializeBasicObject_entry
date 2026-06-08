using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class SerialNumberKnowledgeEntrySO : StreamObject
{
	public const uint TypeId = 23u;

	public SerialNumber SerialNumber { get; set; }

	public override uint TheTypeId => 23u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		SerialNumber = SerialNumber.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		SerialNumber.WriteToBinary(writer, SerialNumber);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + SerialNumber.GetBinarySerializedSize(SerialNumber));
	}
}
