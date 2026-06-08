using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.CommitStreamUpdateRequest;

internal class CommitStreamUpdateResponseSO : StreamObject
{
	public const uint TypeId = 54u;

	public override uint TheTypeId => 54u;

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
