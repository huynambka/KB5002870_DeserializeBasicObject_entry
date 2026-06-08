using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(int))]
public class Int32BinarySerializer : IBinarySerializer<int>
{
	public static readonly Int32BinarySerializer Singleton = new Int32BinarySerializer();

	void IBinarySerializer<int>.WriteToBinary(CobaltBinaryWriter writer, int value)
	{
		WriteToBinary(writer, value);
	}

	int IBinarySerializer<int>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<int>.GetBinarySerializedSize(int value)
	{
		return GetBinarySerializedSize(value);
	}

	public static int ReadFromBinary(CobaltBinaryReader reader)
	{
		long num = Int64BinarySerializer.ReadFromBinary(reader);
		if (num > int.MaxValue || num < int.MinValue)
		{
			throw new ErrorExceptionTag(23621710u, ErrorValue.InvalidSerialization);
		}
		return checked((int)num);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, int value)
	{
		Int64BinarySerializer.WriteToBinary(writer, value);
	}

	public static ulong GetBinarySerializedSize(int value)
	{
		return Int64BinarySerializer.GetBinarySerializedSize(value);
	}
}
