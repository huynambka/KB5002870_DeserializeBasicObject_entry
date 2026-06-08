using System.Text;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(string))]
public class StringBinarySerializer : IBinarySerializer<string>
{
	public static readonly StringBinarySerializer Singleton = new StringBinarySerializer();

	void IBinarySerializer<string>.WriteToBinary(CobaltBinaryWriter writer, string value)
	{
		WriteToBinary(writer, value);
	}

	string IBinarySerializer<string>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<string>.GetBinarySerializedSize(string value)
	{
		return GetBinarySerializedSize(value);
	}

	public static string ReadFromBinary(CobaltBinaryReader reader)
	{
		checked
		{
			int num = (int)UInt64BinarySerializer.ReadFromBinary(reader);
			return Encoding.Unicode.GetString(reader.ReadBytes(2 * num));
		}
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, string value)
	{
		ulong value2 = ((value != null) ? checked((ulong)value.Length) : 0);
		UInt64BinarySerializer.WriteToBinary(writer, value2);
		if (value != null)
		{
			writer.Write(Encoding.Unicode.GetBytes(value));
		}
	}

	public static ulong GetBinarySerializedSize(string value)
	{
		checked
		{
			ulong num = ((value != null) ? ((ulong)value.Length) : 0);
			return UInt64BinarySerializer.GetBinarySerializedSize(num) + 2 * num;
		}
	}
}
