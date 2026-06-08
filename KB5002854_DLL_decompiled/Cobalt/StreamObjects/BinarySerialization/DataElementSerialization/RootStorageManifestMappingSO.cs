using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class RootStorageManifestMappingSO : StreamObject
{
	public const uint TypeId = 17u;

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public override uint TheTypeId => 17u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		DataElementId = DataElementId.ReadFromBinary(reader);
		SerialNumber = SerialNumber.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, DataElementId);
		SerialNumber.WriteToBinary(writer, SerialNumber);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(DataElementId);
			return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
		}
	}
}
