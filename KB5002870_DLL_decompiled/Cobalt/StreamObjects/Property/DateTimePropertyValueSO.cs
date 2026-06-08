using System;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class DateTimePropertyValueSO : StreamObject
{
	public const uint TypeId = 172u;

	public DateTime Value { get; set; }

	public override uint TheTypeId => 172u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = DateTimeBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		DateTimeBinarySerializer.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + DateTimeBinarySerializer.GetBinarySerializedSize(Value));
	}
}
