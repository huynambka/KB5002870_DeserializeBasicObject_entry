using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(uint))]
public class UInt32BinarySerializer : IBinarySerializer<uint>
{
	public static readonly UInt32BinarySerializer Singleton = new UInt32BinarySerializer();

	void IBinarySerializer<uint>.WriteToBinary(CobaltBinaryWriter writer, uint value)
	{
		WriteToBinary(writer, value);
	}

	uint IBinarySerializer<uint>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<uint>.GetBinarySerializedSize(uint value)
	{
		return GetBinarySerializedSize(value);
	}

	public static uint ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		if (num > uint.MaxValue)
		{
			throw new ErrorExceptionTag(23621708u, ErrorValue.InvalidSerialization);
		}
		return checked((uint)num);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, uint value)
	{
		UInt64BinarySerializer.WriteToBinary(writer, value);
	}

	public static ulong GetBinarySerializedSize(uint value)
	{
		return UInt64BinarySerializer.GetBinarySerializedSize(value);
	}
}
