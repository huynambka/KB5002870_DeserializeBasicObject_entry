using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class FilterArgCellIdSO : StreamObject
{
	public const uint TypeId = 92u;

	public CellId ScopeToCellId { get; set; }

	public override uint TheTypeId => 92u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ScopeToCellId = CellId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		CellId.WriteToBinary(writer, ScopeToCellId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + CellId.GetBinarySerializedSize(ScopeToCellId));
	}
}
