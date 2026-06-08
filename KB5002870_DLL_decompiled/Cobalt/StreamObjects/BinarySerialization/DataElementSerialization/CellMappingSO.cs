using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class CellMappingSO : StreamObject
{
	public const uint TypeId = 14u;

	public CellId CellId { get; set; }

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public override uint TheTypeId => 14u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		CellId = CellId.ReadFromBinary(reader);
		DataElementId = DataElementId.ReadFromBinary(reader);
		SerialNumber = SerialNumber.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		CellId.WriteToBinary(writer, CellId);
		DataElementId.WriteToBinary(writer, DataElementId);
		SerialNumber.WriteToBinary(writer, SerialNumber);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += CellId.GetBinarySerializedSize(CellId);
			num += DataElementId.GetBinarySerializedSize(DataElementId);
			return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
		}
	}
}
