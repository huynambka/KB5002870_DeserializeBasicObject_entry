using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class RevisionManifestRootObjectSO : StreamObject
{
	public const uint TypeId = 10u;

	public RootId RootId { get; set; }

	public ObjectId ObjectId { get; set; }

	public override uint TheTypeId => 10u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		RootId = RootId.ReadFromBinary(reader);
		ObjectId = ObjectId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		RootId.WriteToBinary(writer, RootId);
		ObjectId.WriteToBinary(writer, ObjectId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += RootId.GetBinarySerializedSize(RootId);
			return num + ObjectId.GetBinarySerializedSize(ObjectId);
		}
	}
}
