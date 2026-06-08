using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(TimeSpan))]
public class TimeSpanBinarySerializer : IBinarySerializer<TimeSpan>
{
	public static readonly TimeSpanBinarySerializer Singleton = new TimeSpanBinarySerializer();

	void IBinarySerializer<TimeSpan>.WriteToBinary(CobaltBinaryWriter writer, TimeSpan value)
	{
		WriteToBinary(writer, value);
	}

	TimeSpan IBinarySerializer<TimeSpan>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<TimeSpan>.GetBinarySerializedSize(TimeSpan value)
	{
		return GetBinarySerializedSize(value);
	}

	public static TimeSpan ReadFromBinary(CobaltBinaryReader reader)
	{
		return TimeSpan.FromTicks(checked((long)UInt64BinarySerializer.ReadFromBinary(reader)));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, TimeSpan value)
	{
		UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.Ticks));
	}

	public static ulong GetBinarySerializedSize(TimeSpan value)
	{
		return UInt64BinarySerializer.GetBinarySerializedSize(checked((ulong)value.Ticks));
	}
}
