using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(DateTime))]
public class DateTimeBinarySerializer : IBinarySerializer<DateTime>
{
	public static readonly DateTimeBinarySerializer Singleton = new DateTimeBinarySerializer();

	void IBinarySerializer<DateTime>.WriteToBinary(CobaltBinaryWriter writer, DateTime value)
	{
		WriteToBinary(writer, value);
	}

	DateTime IBinarySerializer<DateTime>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<DateTime>.GetBinarySerializedSize(DateTime value)
	{
		return GetBinarySerializedSize(value);
	}

	public static DateTime ReadFromBinary(CobaltBinaryReader reader)
	{
		return DateTime.FromBinary(reader.ReadInt64()).ToUniversalTime();
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, DateTime value)
	{
		writer.Write(value.ToUniversalTime().ToBinary());
	}

	public static ulong GetBinarySerializedSize(DateTime value)
	{
		return 8uL;
	}
}
