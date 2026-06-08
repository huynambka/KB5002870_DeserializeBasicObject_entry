using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.QueryChangesRequest;

internal class QueryChangesResponseSO : StreamObject
{
	public const uint TypeId = 95u;

	public DataElementId StorageIndexId { get; set; }

	public bool PartialResult { get; set; }

	public bool UserContentEquivalentVersionReturned { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 95u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StorageIndexId = DataElementId.ReadFromBinary(reader);
		PartialResult = bitReader.ReadBits(1) != 0;
		UserContentEquivalentVersionReturned = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(6);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		DataElementId.WriteToBinary(writer, StorageIndexId);
		bitWriter.WriteBits((ulong)(PartialResult ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UserContentEquivalentVersionReturned ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 6);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(StorageIndexId);
			return num + 1;
		}
	}
}
