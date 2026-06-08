using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class CellManifestCurrentRevisionSO : StreamObject
{
	public const uint TypeId = 11u;

	public RevisionId CurrentRevisionId { get; set; }

	public override uint TheTypeId => 11u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		CurrentRevisionId = RevisionId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		RevisionId.WriteToBinary(writer, CurrentRevisionId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + RevisionId.GetBinarySerializedSize(CurrentRevisionId));
	}
}
