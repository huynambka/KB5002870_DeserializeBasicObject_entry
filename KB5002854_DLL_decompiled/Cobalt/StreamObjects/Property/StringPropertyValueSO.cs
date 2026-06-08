using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class StringPropertyValueSO : StreamObject
{
	public const uint TypeId = 169u;

	public string Value { get; set; }

	public override uint TheTypeId => 169u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = StringBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		StringBinarySerializer.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + StringBinarySerializer.GetBinarySerializedSize(Value));
	}
}
