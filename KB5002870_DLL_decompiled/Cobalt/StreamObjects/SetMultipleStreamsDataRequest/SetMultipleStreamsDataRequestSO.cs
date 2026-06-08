using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.SetMultipleStreamsDataRequest;

internal class SetMultipleStreamsDataRequestSO : StreamObject
{
	public const uint TypeId = 150u;

	public override uint TheTypeId => 150u;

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
