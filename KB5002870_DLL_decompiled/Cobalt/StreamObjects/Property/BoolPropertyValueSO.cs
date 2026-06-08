using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.Property;

internal class BoolPropertyValueSO : StreamObject
{
	public const uint TypeId = 171u;

	public bool Value { get; set; }

	public ulong ReservedMustbeZero { get; set; }

	public override uint TheTypeId => 171u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		Value = bitReader.ReadBits(1) != 0;
		ReservedMustbeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(Value ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustbeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 1);
	}
}
