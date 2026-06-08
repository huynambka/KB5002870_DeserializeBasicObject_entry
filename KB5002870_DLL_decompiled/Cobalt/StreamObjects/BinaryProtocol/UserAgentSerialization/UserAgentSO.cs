using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinaryProtocol.UserAgentSerialization;

internal class UserAgentSO : StreamObject
{
	public const uint TypeId = 93u;

	public override uint TheTypeId => 93u;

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
