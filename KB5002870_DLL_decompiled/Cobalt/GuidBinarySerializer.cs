using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(Guid))]
public class GuidBinarySerializer : IBinarySerializer<Guid>
{
	public static readonly GuidBinarySerializer Singleton = new GuidBinarySerializer();

	void IBinarySerializer<Guid>.WriteToBinary(CobaltBinaryWriter writer, Guid value)
	{
		WriteToBinary(writer, value);
	}

	Guid IBinarySerializer<Guid>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<Guid>.GetBinarySerializedSize(Guid value)
	{
		return GetBinarySerializedSize(value);
	}

	public static Guid ReadFromBinary(CobaltBinaryReader reader)
	{
		return new Guid(reader.ReadBytes(16));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, Guid value)
	{
		writer.Write(value.ToByteArray());
	}

	public static ulong GetBinarySerializedSize(Guid value)
	{
		return 16uL;
	}
}
