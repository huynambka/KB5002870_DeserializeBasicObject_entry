using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.PutChangesRequest;

internal class PutChangesRequestAdditionalFlagsSO : StreamObject
{
	public const uint TypeId = 134u;

	public bool ReturnAppliedStorageIndexIdEntries { get; set; }

	public bool ReturnDataElementsAdded { get; set; }

	public bool CheckForIdReuse { get; set; }

	public bool CoherencyCheckOnlyAppliedIndexEntries { get; set; }

	public bool FullFileReplacePut { get; set; }

	public bool RequireStorageMappingsRooted { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public uint RequestedVersioningBehavior { get; set; }

	public override uint TheTypeId => 134u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		ReturnAppliedStorageIndexIdEntries = bitReader.ReadBits(1) != 0;
		ReturnDataElementsAdded = bitReader.ReadBits(1) != 0;
		CheckForIdReuse = bitReader.ReadBits(1) != 0;
		CoherencyCheckOnlyAppliedIndexEntries = bitReader.ReadBits(1) != 0;
		FullFileReplacePut = bitReader.ReadBits(1) != 0;
		RequireStorageMappingsRooted = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(10);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			RequestedVersioningBehavior = UInt32BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(ReturnAppliedStorageIndexIdEntries ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnDataElementsAdded ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CheckForIdReuse ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CoherencyCheckOnlyAppliedIndexEntries ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FullFileReplacePut ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(RequireStorageMappingsRooted ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 10);
		UInt32BinarySerializer.WriteToBinary(writer, RequestedVersioningBehavior);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt32BinarySerializer.GetBinarySerializedSize(RequestedVersioningBehavior);
			return num + 2;
		}
	}
}
