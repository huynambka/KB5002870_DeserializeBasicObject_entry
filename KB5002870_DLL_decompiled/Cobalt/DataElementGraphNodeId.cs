using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[BinarySerializerForThisType(typeof(BinarySerializer))]
[Serializable]
public struct DataElementGraphNodeId : IEquatable<DataElementGraphNodeId>, IComparable<DataElementGraphNodeId>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<DataElementGraphNodeId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, DataElementGraphNodeId value)
		{
			DataElementGraphNodeId.WriteToBinary(writer, value);
		}

		public DataElementGraphNodeId ReadFromBinary(CobaltBinaryReader reader)
		{
			return DataElementGraphNodeId.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(DataElementGraphNodeId value)
		{
			return DataElementGraphNodeId.GetBinarySerializedSize(value);
		}
	}

	public readonly BinaryId Value;

	public static readonly DataElementGraphNodeId Root = new DataElementGraphNodeId(IndexNodeId.RootKeyExtendedGuid);

	public static readonly ulong StandardSerializedSize = 20uL;

	public bool IsIndexNodeId
	{
		get
		{
			if (Value.IsNil)
			{
				return true;
			}
			if (Value.IsExtendedGuid && Value == IndexNodeId.RootKeyExtendedGuid)
			{
				return true;
			}
			if (Value.IsExtendedGuid)
			{
				return true;
			}
			if (!Value.UIntPostfix.HasValue && Value.ByteArrayComponent.Length == 40)
			{
				return true;
			}
			return false;
		}
	}

	public IndexNodeId AsIndexNodeId
	{
		get
		{
			if (Value.IsNil)
			{
				return IndexNodeId.Nil;
			}
			if (Value.IsExtendedGuid && Value == IndexNodeId.RootKeyExtendedGuid)
			{
				return IndexNodeId.Root;
			}
			if (Value.IsExtendedGuid)
			{
				return new IndexNodeId(new RevisionId(Value.AsExtendedGuid));
			}
			if (!Value.UIntPostfix.HasValue && Value.ByteArrayComponent.Length == 40)
			{
				return new IndexNodeId(new CellId(Value.ByteArrayComponent, 0));
			}
			throw new InvalidOperationException();
		}
	}

	public IndexNodeType IndexNodeType
	{
		get
		{
			if (Value.IsNil)
			{
				return IndexNodeType.Nil;
			}
			if (Value.IsExtendedGuid && Value == IndexNodeId.RootKeyExtendedGuid)
			{
				return IndexNodeType.Root;
			}
			if (Value.IsExtendedGuid)
			{
				return IndexNodeType.RevisionId;
			}
			if (!Value.UIntPostfix.HasValue && Value.ByteArrayComponent.Length == 40)
			{
				return IndexNodeType.CellId;
			}
			throw new InvalidOperationException();
		}
	}

	public bool IsDataElementId => Value.IsExtendedGuid;

	public DataElementId AsDataElementId => new DataElementId(Value.AsExtendedGuid);

	public bool IsNil => Value.IsNil;

	public static DataElementGraphNodeId Nil => default(DataElementGraphNodeId);

	[AutoRandomConstructor]
	public DataElementGraphNodeId(BinaryId value)
	{
		Value = value;
	}

	[AutoRandomConstructor]
	public DataElementGraphNodeId(ExtendedGuid value)
	{
		Value = new BinaryId(value);
	}

	public DataElementGraphNodeId(string dataElementGraphNodeId)
	{
		Value = new BinaryId(new ExtendedGuid(dataElementGraphNodeId));
	}

	public DataElementGraphNodeId(byte[] byteArray, int startIndex = 0)
	{
		Value = new BinaryId(new ExtendedGuid(byteArray, startIndex));
	}

	public DataElementGraphNodeId(Atom data)
	{
		Value = new BinaryId(new ExtendedGuid(data));
	}

	public DataElementGraphNodeId(DataElementId dataElementId)
	{
		Value = dataElementId.Value;
	}

	public DataElementGraphNodeId(IndexNodeId indexNodeId)
	{
		Value = indexNodeId.ToBinaryId;
	}

	public DataElementGraphNodeId(RevisionId revisionId)
	{
		Value = new BinaryId(revisionId.Value);
	}

	public DataElementGraphNodeId(CellId cellId)
	{
		Value = new BinaryId(cellId.Context, cellId.Value);
	}

	public int CompareTo(DataElementGraphNodeId other)
	{
		return Value.CompareTo(other.Value);
	}

	public bool Equals(DataElementGraphNodeId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is DataElementGraphNodeId)
		{
			return Equals((DataElementGraphNodeId)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DataElementGraphNodeId left, DataElementGraphNodeId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(DataElementGraphNodeId left, DataElementGraphNodeId right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		if (!Value.UIntPostfix.HasValue && Value.ByteArrayComponent.Length == 40)
		{
			return "CellId:" + new CellId(Value.ByteArrayComponent, 0).ToString();
		}
		if (Value.IsExtendedGuid && Value == IndexNodeId.RootKeyExtendedGuid)
		{
			return "Root";
		}
		return Value.ToString();
	}

	public static DataElementGraphNodeId New()
	{
		return new DataElementGraphNodeId(ExtendedGuid.New());
	}

	public static DataElementGraphNodeId New(ExtendedGuid.Allocator allocator)
	{
		return new DataElementGraphNodeId(ExtendedGuid.New(allocator));
	}

	public static ExtendedGuid ToExtendedGuid(DataElementGraphNodeId dataElementGraphNodeId)
	{
		return dataElementGraphNodeId.Value.AsExtendedGuid;
	}

	public static DataElementGraphNodeId FromExtendedGuid(ExtendedGuid dataElementGraphNodeId)
	{
		return new DataElementGraphNodeId(dataElementGraphNodeId);
	}

	public static DataElementGraphNodeId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new DataElementGraphNodeId(BinaryId.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, DataElementGraphNodeId value)
	{
		BinaryId.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(DataElementGraphNodeId value)
	{
		return BinaryId.GetBinarySerializedSize(value.Value);
	}
}
