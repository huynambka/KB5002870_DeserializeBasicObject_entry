using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class PropertyValueSO : StreamObject
{
	public const uint TypeId = 166u;

	public override uint TheTypeId => 166u;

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
