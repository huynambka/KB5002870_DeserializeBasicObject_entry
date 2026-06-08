using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class CsiErrorSO : StreamObject
{
	public const uint TypeId = 75u;

	public ulong CsiErrorCode { get; set; }

	public override uint TheTypeId => 75u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		CsiErrorCode = bitReader.ReadBits(32);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(CsiErrorCode, 32);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 4);
	}
}
