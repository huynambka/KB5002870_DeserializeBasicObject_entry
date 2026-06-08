using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.RemoveStreamsRequest;

internal class RemoveStreamsResponseSO : StreamObject
{
	public const uint TypeId = 157u;

	public override uint TheTypeId => 157u;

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
