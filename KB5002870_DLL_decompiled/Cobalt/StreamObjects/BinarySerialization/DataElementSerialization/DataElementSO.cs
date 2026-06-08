using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class DataElementSO : StreamObject
{
	public const uint TypeId = 1u;

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public ulong DataElementType { get; set; }

	public override uint TheTypeId => 1u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DataElementId = DataElementId.ReadFromBinary(reader);
		SerialNumber = SerialNumber.ReadFromBinary(reader);
		DataElementType = UInt64BinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, DataElementId);
		SerialNumber.WriteToBinary(writer, SerialNumber);
		UInt64BinarySerializer.WriteToBinary(writer, DataElementType);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(DataElementId);
			num += SerialNumber.GetBinarySerializedSize(SerialNumber);
			return num + UInt64BinarySerializer.GetBinarySerializedSize(DataElementType);
		}
	}
}
