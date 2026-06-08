using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(double))]
public class DoubleBinarySerializer : IBinarySerializer<double>
{
	public static readonly DoubleBinarySerializer Singleton = new DoubleBinarySerializer();

	void IBinarySerializer<double>.WriteToBinary(CobaltBinaryWriter writer, double value)
	{
		WriteToBinary(writer, value);
	}

	double IBinarySerializer<double>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<double>.GetBinarySerializedSize(double value)
	{
		return GetBinarySerializedSize(value);
	}

	public static double ReadFromBinary(CobaltBinaryReader reader)
	{
		return reader.ReadDouble();
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, double value)
	{
		writer.Write(value);
	}

	public static ulong GetBinarySerializedSize(double value)
	{
		return 8uL;
	}
}
