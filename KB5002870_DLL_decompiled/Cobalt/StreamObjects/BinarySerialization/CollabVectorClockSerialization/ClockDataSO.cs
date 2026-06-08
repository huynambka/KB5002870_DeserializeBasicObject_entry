using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects.BinarySerialization.CollabVectorClockSerialization;

internal class ClockDataSO : StreamObject
{
	public const uint TypeId = 163u;

	public ArrayGuid ClientId { get; set; }

	public ArrayGuid ClockPrefix { get; set; }

	public uint ClockValue { get; set; }

	public DateTime LastModified { get; set; }

	public override uint TheTypeId => 163u;

	public override void ReadItems(CobaltBinaryReader reader, long positionEndOfItems)
	{
		ClientId = ArrayGuid.ReadFromBinary(reader);
		ClockPrefix = ArrayGuid.ReadFromBinary(reader);
		ClockValue = UInt32BinarySerializer.ReadFromBinary(reader);
		LastModified = DateTimeBinarySerializer.ReadFromBinary(reader);
	}

	public override void WriteItems(CobaltBinaryWriter writer)
	{
		ArrayGuid.WriteToBinary(writer, ClientId);
		ArrayGuid.WriteToBinary(writer, ClockPrefix);
		UInt32BinarySerializer.WriteToBinary(writer, ClockValue);
		DateTimeBinarySerializer.WriteToBinary(writer, LastModified);
	}

	public override ulong SizeItems()
	{
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(ClientId);
			num += ArrayGuid.GetBinarySerializedSize(ClockPrefix);
			num += UInt32BinarySerializer.GetBinarySerializedSize(ClockValue);
			return num + DateTimeBinarySerializer.GetBinarySerializedSize(LastModified);
		}
	}
}
