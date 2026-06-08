using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

internal class StreamChunkSizeSO : StreamObject
{
	public const uint TypeId = 34u;

	public ulong Size { get; set; }

	public override uint TheTypeId => 34u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		BitReader bitReader = new BitReader(reader);
		Size = bitReader.ReadBits(64);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		BitWriter bitWriter = new BitWriter(writer);
		bitWriter.WriteBits(Size, 64);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + 8);
	}
}
