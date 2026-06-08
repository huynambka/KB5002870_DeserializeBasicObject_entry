using System;
using System.Collections.Concurrent;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public struct DataElementGraphNodeType : IEquatable<DataElementGraphNodeType>, IBinaryPrimitive
{
	public static readonly DataElementGraphNodeType Nil;

	public readonly uint Integer;

	private static readonly ConcurrentDictionary<IdSpace, Type> IdSpaceToEnumTypeForDiagnostics;

	public bool IsNil => Integer == 0;

	public DataElementGraphNodeType(IdSpace idSpace, uint idSpaceSpecificInteger)
	{
		if (idSpaceSpecificInteger == 0)
		{
			throw new ArgumentOutOfRangeException("idSpaceSpecificInteger");
		}
		Integer = IdSpaceUtils.CombineWithInteger32(idSpace, idSpaceSpecificInteger);
	}

	private DataElementGraphNodeType(uint value)
	{
		Integer = value;
	}

	public uint GetIdSpaceSpecificInteger(IdSpace idSpace)
	{
		return IdSpaceUtils.GetIntegerIfIdSpaceEquals(Integer, idSpace);
	}

	public override string ToString()
	{
		IdSpace idSpaceFromCombinedValue = IdSpaceUtils.GetIdSpaceFromCombinedValue(Integer);
		if (IdSpaceToEnumTypeForDiagnostics.TryGetValue(idSpaceFromCombinedValue, out var value))
		{
			string name = Enum.GetName(value, IdSpaceUtils.GetIntegerFromCombinedValue(Integer));
			if (name != null)
			{
				return name;
			}
		}
		return $"IdSpace:{IdSpaceUtils.GetIdSpaceFromCombinedValue(Integer)},ModuleValue:{IdSpaceUtils.GetIntegerFromCombinedValue(Integer)}";
	}

	public bool Equals(DataElementGraphNodeType other)
	{
		return Integer == other.Integer;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is DataElementGraphNodeType)
		{
			return Equals((DataElementGraphNodeType)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.Hash(Integer);
	}

	public static bool operator ==(DataElementGraphNodeType compare1, DataElementGraphNodeType compare2)
	{
		return compare1.Integer == compare2.Integer;
	}

	public static bool operator !=(DataElementGraphNodeType compare1, DataElementGraphNodeType compare2)
	{
		return compare1.Integer != compare2.Integer;
	}

	public static DataElementGraphNodeType ReadFromBinary(CobaltBinaryReader reader)
	{
		return new DataElementGraphNodeType(UInt32BinarySerializer.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, DataElementGraphNodeType value)
	{
		UInt32BinarySerializer.WriteToBinary(writer, value.Integer);
	}

	public static ulong GetBinarySerializedSize(DataElementGraphNodeType value)
	{
		return UInt32BinarySerializer.GetBinarySerializedSize(value.Integer);
	}

	public static explicit operator uint(DataElementGraphNodeType dataElementGraphNodeType)
	{
		return dataElementGraphNodeType.Integer;
	}

	public static void RegisterIdSpaceEnumForDiagnostics<TEnum>(IdSpace idSpace)
	{
		if (!typeof(TEnum).IsEnum)
		{
			throw new ArgumentOutOfRangeException();
		}
		IdSpaceToEnumTypeForDiagnostics[idSpace] = typeof(TEnum);
	}

	static DataElementGraphNodeType()
	{
		Nil = default(DataElementGraphNodeType);
		IdSpaceToEnumTypeForDiagnostics = new ConcurrentDictionary<IdSpace, Type>();
		RegisterIdSpaceEnumForDiagnostics<CoreDataElementGraphNodeType>(IdSpace.Core);
	}
}
