using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class RevisionMappingSO : StreamObject
{
	public const uint TypeId = 13u;

	public RevisionId RevisionId { get; set; }

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public override uint TheTypeId => 13u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		RevisionId = RevisionId.ReadFromBinary(reader);
		DataElementId = DataElementId.ReadFromBinary(reader);
		SerialNumber = SerialNumber.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		RevisionId.WriteToBinary(writer, RevisionId);
		DataElementId.WriteToBinary(writer, DataElementId);
		SerialNumber.WriteToBinary(writer, SerialNumber);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += RevisionId.GetBinarySerializedSize(RevisionId);
			num += DataElementId.GetBinarySerializedSize(DataElementId);
			return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
		}
	}
}
