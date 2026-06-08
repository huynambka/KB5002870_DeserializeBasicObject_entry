using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class ExtendedGuidPropertyValueSO : StreamObject
{
	public const uint TypeId = 174u;

	public ExtendedGuid Value { get; set; }

	public override uint TheTypeId => 174u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = ExtendedGuid.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ExtendedGuid.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + ExtendedGuid.GetBinarySerializedSize(Value));
	}
}
