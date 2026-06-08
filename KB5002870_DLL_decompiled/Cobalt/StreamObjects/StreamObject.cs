using Cobalt.Base.IO;

namespace Cobalt.StreamObjects;

public abstract class StreamObject
{
	public abstract uint TheTypeId { get; }

	public abstract void ReadItems(CobaltBinaryReader reader, long positionEndOfItems);

	public abstract void WriteItems(CobaltBinaryWriter writer);

	public abstract ulong SizeItems();
}
