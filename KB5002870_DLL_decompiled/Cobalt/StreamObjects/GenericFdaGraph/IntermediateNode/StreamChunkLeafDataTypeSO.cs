using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

internal class StreamChunkLeafDataTypeSO : StreamObject
{
	public const uint TypeId = 31u;

	public override uint TheTypeId => 31u;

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
