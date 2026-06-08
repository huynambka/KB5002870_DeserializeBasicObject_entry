using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.QueryExpectedAccessRequest;

internal class QueryExpectedAccessOnWriteResponseSO : StreamObject
{
	public const uint TypeId = 70u;

	public override uint TheTypeId => 70u;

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
