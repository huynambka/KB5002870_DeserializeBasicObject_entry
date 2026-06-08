using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(ushort))]
public class UInt16BinarySerializer : IBinarySerializer<ushort>
{
	public static readonly UInt16BinarySerializer Singleton = new UInt16BinarySerializer();

	void IBinarySerializer<ushort>.WriteToBinary(CobaltBinaryWriter writer, ushort value)
	{
		WriteToBinary(writer, value);
	}

	ushort IBinarySerializer<ushort>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<ushort>.GetBinarySerializedSize(ushort value)
	{
		return GetBinarySerializedSize(value);
	}

	public static ushort ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		if (num > 65535)
		{
			throw new ErrorExceptionTag(24383768u, ErrorValue.InvalidSerialization);
		}
		return checked((ushort)num);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ushort value)
	{
		UInt64BinarySerializer.WriteToBinary(writer, value);
	}

	public static ulong GetBinarySerializedSize(ushort value)
	{
		return UInt64BinarySerializer.GetBinarySerializedSize(value);
	}
}
