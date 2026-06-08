using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class TopLevelResponseSO : StreamObject
{
	public const uint TypeId = 98u;

	public bool RequestFailed { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 98u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		RequestFailed = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(RequestFailed ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 1);
	}
}
