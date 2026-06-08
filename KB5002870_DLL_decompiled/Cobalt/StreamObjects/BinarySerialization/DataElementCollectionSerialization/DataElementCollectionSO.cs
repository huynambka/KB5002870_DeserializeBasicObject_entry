using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.DataElementCollectionSerialization;

internal class DataElementCollectionSO : StreamObject
{
	public const uint TypeId = 21u;

	public bool ContainsDataElementFragments { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public override uint TheTypeId => 21u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		ContainsDataElementFragments = bitReader.ReadBits(1) != 0;
		ReservedMustBeZero = bitReader.ReadBits(7);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits((ulong)(ContainsDataElementFragments ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 1);
	}
}
