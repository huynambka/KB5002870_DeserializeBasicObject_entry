using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class RevisionManifestIdsSO : StreamObject
{
	public const uint TypeId = 26u;

	public RevisionId RevisionId { get; set; }

	public RevisionId BaseRevisionId { get; set; }

	public override uint TheTypeId => 26u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		RevisionId = RevisionId.ReadFromBinary(reader);
		BaseRevisionId = RevisionId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		RevisionId.WriteToBinary(writer, RevisionId);
		RevisionId.WriteToBinary(writer, BaseRevisionId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += RevisionId.GetBinarySerializedSize(RevisionId);
			return num + RevisionId.GetBinarySerializedSize(BaseRevisionId);
		}
	}
}
