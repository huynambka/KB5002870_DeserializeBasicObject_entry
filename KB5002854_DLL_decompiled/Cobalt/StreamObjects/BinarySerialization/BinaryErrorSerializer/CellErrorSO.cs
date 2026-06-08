using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class CellErrorSO : StreamObject
{
	public const uint TypeId = 102u;

	public ulong CellErrorCode { get; set; }

	public override uint TheTypeId => 102u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		CellErrorCode = bitReader.ReadBits(32);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(CellErrorCode, 32);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 4);
	}
}
