using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryChangesRequestDeprecatedArgsSO : StreamObject
{
	public const uint TypeId = 91u;

	public bool IncludeStorageManifest { get; set; }

	public bool IncludeCellChanges { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public CellId ScopeToCellId { get; set; }

	public override uint TheTypeId => 91u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		IncludeStorageManifest = bitReader.ReadBits(1) != 0;
		IncludeCellChanges = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(6);
		ScopeToCellId = CellId.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(IncludeStorageManifest ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IncludeCellChanges ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 6);
		CellId.WriteToBinary(writer, ScopeToCellId);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += CellId.GetBinarySerializedSize(ScopeToCellId);
			return num + 1;
		}
	}
}
