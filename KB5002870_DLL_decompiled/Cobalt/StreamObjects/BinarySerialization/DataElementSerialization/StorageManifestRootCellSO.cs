using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

internal class StorageManifestRootCellSO : StreamObject
{
	public const uint TypeId = 7u;

	public RootId Rootid { get; set; }

	public CellId CellId { get; set; }

	public override uint TheTypeId => 7u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Rootid = RootId.ReadFromBinary(reader);
		CellId = CellId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		RootId.WriteToBinary(writer, Rootid);
		CellId.WriteToBinary(writer, CellId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += RootId.GetBinarySerializedSize(Rootid);
			return num + CellId.GetBinarySerializedSize(CellId);
		}
	}
}
