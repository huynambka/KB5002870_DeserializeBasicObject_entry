using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryErrorSerializer;

internal class Win32ErrorSO : StreamObject
{
	public const uint TypeId = 73u;

	public ulong Win32ErrorCode { get; set; }

	public override uint TheTypeId => 73u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		Win32ErrorCode = bitReader.ReadBits(32);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(Win32ErrorCode, 32);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 4);
	}
}
