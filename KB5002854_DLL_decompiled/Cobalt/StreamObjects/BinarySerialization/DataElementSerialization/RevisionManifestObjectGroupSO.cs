using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class RevisionManifestObjectGroupSO : StreamObject
{
	public const uint TypeId = 25u;

	public DataElementId ObjectGroupId { get; set; }

	public override uint TheTypeId => 25u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ObjectGroupId = DataElementId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DataElementId.WriteToBinary(writer, ObjectGroupId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + DataElementId.GetBinarySerializedSize(ObjectGroupId));
	}
}
