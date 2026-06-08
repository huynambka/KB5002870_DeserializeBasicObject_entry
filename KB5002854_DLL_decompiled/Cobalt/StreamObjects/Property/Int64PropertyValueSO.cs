using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt.StreamObjects.Property;

internal class Int64PropertyValueSO : StreamObject
{
	public const uint TypeId = 168u;

	public long Value { get; set; }

	public override uint TheTypeId => 168u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = Primitives.ReadInt64(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		Primitives.WriteInt64(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + Primitives.SerializedSizeOfInt64(Value));
	}
}
