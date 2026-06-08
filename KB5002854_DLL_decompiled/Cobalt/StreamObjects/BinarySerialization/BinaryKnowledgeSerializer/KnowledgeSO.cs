using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class KnowledgeSO : StreamObject
{
	public const uint TypeId = 16u;

	public override uint TheTypeId => 16u;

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
