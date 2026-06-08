using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.AbortStreamUpdateRequest;

internal class AbortStreamUpdateResponseSO : StreamObject
{
	public const uint TypeId = 56u;

	public override uint TheTypeId => 56u;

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
