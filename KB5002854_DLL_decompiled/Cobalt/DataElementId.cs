using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[BinarySerializerForThisType(typeof(BinarySerializer))]
[Serializable]
public struct DataElementId : IEquatable<DataElementId>, IComparable<DataElementId>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<DataElementId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, DataElementId value)
		{
			DataElementId.WriteToBinary(writer, value);
		}

		public DataElementId ReadFromBinary(CobaltBinaryReader reader)
		{
			return DataElementId.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(DataElementId value)
		{
			return DataElementId.GetBinarySerializedSize(value);
		}
	}

	public readonly BinaryId Value;

	public static readonly ulong StandardSerializedSize = 20uL;

	public bool IsNil => Value.IsNil;

	public static DataElementId Nil => new DataElementId(ExtendedGuid.Nil);

	[AutoRandomConstructor]
	public DataElementId(BinaryId value)
	{
		Value = value;
	}

	[AutoRandomConstructor]
	public DataElementId(ExtendedGuid value)
	{
		Value = new BinaryId(value);
	}

	public DataElementId(string dataElementId)
	{
		Value = new BinaryId(new ExtendedGuid(dataElementId));
	}

	public DataElementId(byte[] byteArray, int startIndex = 0)
	{
		Value = new BinaryId(new ExtendedGuid(byteArray, startIndex));
	}

	public DataElementId(Atom data)
	{
		Value = new BinaryId(new ExtendedGuid(data));
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((DataElementId)right);
	}

	public bool Equals(DataElementId other)
	{
		return Value.Equals(other.Value);
	}

	public int CompareTo(DataElementId other)
	{
		return Value.CompareTo(other.Value);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DataElementId compare1, DataElementId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(DataElementId compare1, DataElementId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return Value.ToString();
	}

	public static DataElementId New()
	{
		return new DataElementId(ExtendedGuid.New());
	}

	public static DataElementId New(ExtendedGuid.Allocator allocator)
	{
		return new DataElementId(ExtendedGuid.New(allocator));
	}

	public static ExtendedGuid ToExtendedGuid(DataElementId dataElementId)
	{
		return dataElementId.Value.AsExtendedGuid;
	}

	public static DataElementId FromExtendedGuid(ExtendedGuid dataElementId)
	{
		return new DataElementId(dataElementId);
	}

	public static DataElementId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new DataElementId(BinaryId.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, DataElementId value)
	{
		BinaryId.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(DataElementId value)
	{
		return BinaryId.GetBinarySerializedSize(value.Value);
	}
}
