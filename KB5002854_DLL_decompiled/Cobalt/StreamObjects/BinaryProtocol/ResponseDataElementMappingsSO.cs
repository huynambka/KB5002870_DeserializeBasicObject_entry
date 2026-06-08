using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol;

internal class ResponseDataElementMappingsSO : StreamObject
{
	public const uint TypeId = 126u;

	public override uint TheTypeId => 126u;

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
