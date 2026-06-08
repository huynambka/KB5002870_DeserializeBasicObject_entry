using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(bool))]
public class BoolBinarySerializer : IBinarySerializer<bool>
{
	public static readonly BoolBinarySerializer Singleton = new BoolBinarySerializer();

	void IBinarySerializer<bool>.WriteToBinary(CobaltBinaryWriter writer, bool value)
	{
		WriteToBinary(writer, value);
	}

	bool IBinarySerializer<bool>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<bool>.GetBinarySerializedSize(bool value)
	{
		return GetBinarySerializedSize(value);
	}

	public static bool ReadFromBinary(CobaltBinaryReader reader)
	{
		return reader.ReadByte() > 0;
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, bool value)
	{
		writer.Write((byte)(value ? 1 : 0));
	}

	public static ulong GetBinarySerializedSize(bool value)
	{
		return 1uL;
	}
}
