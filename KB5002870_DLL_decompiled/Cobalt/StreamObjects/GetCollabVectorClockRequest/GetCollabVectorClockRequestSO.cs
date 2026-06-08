using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.GetCollabVectorClockRequest;

internal class GetCollabVectorClockRequestSO : StreamObject
{
	public const uint TypeId = 160u;

	public override uint TheTypeId => 160u;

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
