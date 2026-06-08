using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.AllocateExtendedGuidRangeRequest;

internal class AllocateExtendedGuidRangeRequestSO : StreamObject
{
	public const uint TypeId = 128u;

	public ulong RequestedIdCount { get; set; }

	public bool OpportunisticallyReserve { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 128u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		RequestedIdCount = UInt64BinarySerializer.ReadFromBinary(reader);
		OpportunisticallyReserve = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		UInt64BinarySerializer.WriteToBinary(writer, RequestedIdCount);
		bitWriter.WriteBits((ulong)(OpportunisticallyReserve ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestedIdCount);
			return num + 1;
		}
	}
}
