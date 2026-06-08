using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(byte))]
public class ByteBinarySerializer : IBinarySerializer<byte>
{
	public static readonly ByteBinarySerializer Singleton = new ByteBinarySerializer();

	void IBinarySerializer<byte>.WriteToBinary(CobaltBinaryWriter writer, byte value)
	{
		WriteToBinary(writer, value);
	}

	byte IBinarySerializer<byte>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<byte>.GetBinarySerializedSize(byte value)
	{
		return GetBinarySerializedSize(value);
	}

	public static byte ReadFromBinary(CobaltBinaryReader reader)
	{
		return reader.ReadByte();
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, byte value)
	{
		writer.Write(value);
	}

	public static ulong GetBinarySerializedSize(byte value)
	{
		return 1uL;
	}
}
