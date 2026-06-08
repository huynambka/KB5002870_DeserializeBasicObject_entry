using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

internal class SerialNumberKnowledgeSO : StreamObject
{
	public const uint TypeId = 20u;

	public override uint TheTypeId => 20u;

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
