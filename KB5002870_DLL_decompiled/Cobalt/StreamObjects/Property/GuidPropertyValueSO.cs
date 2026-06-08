using System;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.Property;

internal class GuidPropertyValueSO : StreamObject
{
	public const uint TypeId = 173u;

	public Guid Value { get; set; }

	public override uint TheTypeId => 173u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		Value = GuidBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		GuidBinarySerializer.WriteToBinary(writer, Value);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		return checked(num + GuidBinarySerializer.GetBinarySerializedSize(Value));
	}
}
