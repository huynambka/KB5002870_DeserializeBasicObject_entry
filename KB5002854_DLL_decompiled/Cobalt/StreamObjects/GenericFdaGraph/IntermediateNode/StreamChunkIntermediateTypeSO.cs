using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

internal class StreamChunkIntermediateTypeSO : StreamObject
{
	public const uint TypeId = 32u;

	public override uint TheTypeId => 32u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
	}

	public override ulong SizeItems()
	{
		return 0uL;
	}
}
