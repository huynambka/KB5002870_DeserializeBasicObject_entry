using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class QueryChangesFilterSO : StreamObject
{
	public const uint TypeId = 71u;

	public ulong PersistedFilterType { get; set; }

	public ulong FilterOperation { get; set; }

	public override uint TheTypeId => 71u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		PersistedFilterType = bitReader.ReadBits(8);
		FilterOperation = bitReader.ReadBits(8);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(PersistedFilterType, 8);
		bitWriter.WriteBits(FilterOperation, 8);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 2);
	}
}
