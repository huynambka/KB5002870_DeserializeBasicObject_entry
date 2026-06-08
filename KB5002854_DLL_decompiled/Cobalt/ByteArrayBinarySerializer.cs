using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(byte[]))]
public class ByteArrayBinarySerializer : IBinarySerializer<byte[]>
{
	public static readonly ByteArrayBinarySerializer Singleton = new ByteArrayBinarySerializer();

	void IBinarySerializer<byte[]>.WriteToBinary(CobaltBinaryWriter writer, byte[] value)
	{
		WriteToBinary(writer, value);
	}

	byte[] IBinarySerializer<byte[]>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<byte[]>.GetBinarySerializedSize(byte[] value)
	{
		return GetBinarySerializedSize(value);
	}

	public static byte[] ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		return reader.ReadBytes(checked((int)num));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, byte[] value)
	{
		if (value != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.Length));
			writer.Write(value);
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(writer, 0uL);
		}
	}

	public static ulong GetBinarySerializedSize(byte[] value)
	{
		if (value != null)
		{
			return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.Length) + (ulong)value.Length);
		}
		return UInt64BinarySerializer.GetBinarySerializedSize(0uL);
	}
}
