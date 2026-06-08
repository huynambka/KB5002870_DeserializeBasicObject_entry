using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class PutChangesRequestSO : StreamObject
{
	public const uint TypeId = 90u;

	public DataElementId StorageIndexId { get; set; }

	public DataElementId StorageIndexIdExpected { get; set; }

	public bool ImplyNullExpectedIfNoMapping { get; set; }

	public bool Partial { get; set; }

	public bool PartialLast { get; set; }

	public bool FavorCoherencyFailureOverNotFound { get; set; }

	public bool ExecuteSequentiallyAndAbortOnFailure { get; set; }

	public bool MultiRequestPutHint { get; set; }

	public bool ReturnCompleteKnowledgeIfPossibleDeprecated { get; set; }

	public bool ExtendedCoherencyUpdate { get; set; }

	public override uint TheTypeId => 90u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		StorageIndexId = DataElementId.ReadFromBinary(reader);
		StorageIndexIdExpected = DataElementId.ReadFromBinary(reader);
		ImplyNullExpectedIfNoMapping = bitReader.ReadBits(1) != 0;
		Partial = bitReader.ReadBits(1) != 0;
		PartialLast = bitReader.ReadBits(1) != 0;
		FavorCoherencyFailureOverNotFound = bitReader.ReadBits(1) != 0;
		ExecuteSequentiallyAndAbortOnFailure = bitReader.ReadBits(1) != 0;
		MultiRequestPutHint = bitReader.ReadBits(1) != 0;
		ReturnCompleteKnowledgeIfPossibleDeprecated = bitReader.ReadBits(1) != 0;
		ExtendedCoherencyUpdate = bitReader.ReadBits(1) != 0;
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		DataElementId.WriteToBinary(writer, StorageIndexId);
		DataElementId.WriteToBinary(writer, StorageIndexIdExpected);
		bitWriter.WriteBits((ulong)(ImplyNullExpectedIfNoMapping ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(Partial ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(PartialLast ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FavorCoherencyFailureOverNotFound ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ExecuteSequentiallyAndAbortOnFailure ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(MultiRequestPutHint ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnCompleteKnowledgeIfPossibleDeprecated ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ExtendedCoherencyUpdate ? 1 : 0), 1);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += DataElementId.GetBinarySerializedSize(StorageIndexId);
			num += DataElementId.GetBinarySerializedSize(StorageIndexIdExpected);
			return num + 1;
		}
	}
}
