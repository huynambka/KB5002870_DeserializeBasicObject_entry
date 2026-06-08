using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.SetStreamDataRequest;

internal class SetStreamDataResponseSO : StreamObject
{
	public const uint TypeId = 60u;

	public override uint TheTypeId => 60u;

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
