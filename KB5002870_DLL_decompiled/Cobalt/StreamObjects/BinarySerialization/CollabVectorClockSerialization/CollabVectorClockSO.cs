using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.CollabVectorClockSerialization;

internal class CollabVectorClockSO : StreamObject
{
	public const uint TypeId = 162u;

	public override uint TheTypeId => 162u;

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
