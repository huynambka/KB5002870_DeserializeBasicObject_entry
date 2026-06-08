using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryExpectedAccessRequest;

internal class QueryExpectedAccessOnReviewWriteResponseSO : StreamObject
{
	public const uint TypeId = 164u;

	public override uint TheTypeId => 164u;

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
