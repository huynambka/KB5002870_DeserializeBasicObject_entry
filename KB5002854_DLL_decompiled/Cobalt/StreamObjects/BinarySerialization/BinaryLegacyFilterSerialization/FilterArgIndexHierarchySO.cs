using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

internal class FilterArgIndexHierarchySO : StreamObject
{
	public const uint TypeId = 96u;

	public ulong QueryDepth { get; set; }

	public byte[] RootIndexKey { get; set; }

	public override uint TheTypeId => 96u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		QueryDepth = bitReader.ReadBits(8);
		RootIndexKey = ByteArrayBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(QueryDepth, 8);
		ByteArrayBinarySerializer.WriteToBinary(writer, RootIndexKey);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ByteArrayBinarySerializer.GetBinarySerializedSize(RootIndexKey);
			return num + 1;
		}
	}
}
