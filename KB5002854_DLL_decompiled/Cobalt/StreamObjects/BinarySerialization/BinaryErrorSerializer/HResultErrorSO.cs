using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class HResultErrorSO : StreamObject
{
	public const uint TypeId = 82u;

	public ulong HResultErrorCode { get; set; }

	public override uint TheTypeId => 82u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		HResultErrorCode = bitReader.ReadBits(32);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(HResultErrorCode, 32);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 4);
	}
}
