using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.SetMultipleStreamsDataRequest;

internal class SetMultipleStreamsDataResponseSO : StreamObject
{
	public const uint TypeId = 152u;

	public override uint TheTypeId => 152u;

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
