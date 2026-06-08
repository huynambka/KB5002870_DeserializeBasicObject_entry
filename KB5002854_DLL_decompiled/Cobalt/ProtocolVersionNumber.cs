using System;
using System.Globalization;
using Cobalt.Base.IO;

namespace Cobalt;

public class ProtocolVersionNumber : IBinaryPrimitive, ICloneable
{
	public static readonly ProtocolVersionNumber Current = new ProtocolVersionNumber(2, 3);

	public int MajorVersion { get; private set; }

	public int MinorVersion { get; private set; }

	public ProtocolVersionNumber(int major, int minor)
	{
		MajorVersion = major;
		MinorVersion = minor;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { MajorVersion, MinorVersion });
	}

	public object Clone()
	{
		return this;
	}

	public static ProtocolVersionNumber ReadFromBinary(CobaltBinaryReader reader)
	{
		return checked(new ProtocolVersionNumber((int)UInt64BinarySerializer.ReadFromBinary(reader), (int)UInt64BinarySerializer.ReadFromBinary(reader)));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ProtocolVersionNumber value)
	{
		checked
		{
			UInt64BinarySerializer.WriteToBinary(writer, (ulong)value.MajorVersion);
			UInt64BinarySerializer.WriteToBinary(writer, (ulong)value.MinorVersion);
		}
	}

	public static ulong GetBinarySerializedSize(ProtocolVersionNumber value)
	{
		return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.MajorVersion) + UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.MinorVersion));
	}
}
