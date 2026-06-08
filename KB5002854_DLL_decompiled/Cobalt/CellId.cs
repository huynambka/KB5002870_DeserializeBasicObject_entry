using System;
using System.Text.RegularExpressions;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Serializable]
public struct CellId : IEquatable<CellId>, IComparable<CellId>, IBinaryPrimitive
{
	public readonly ExtendedGuid Context;

	public readonly ExtendedGuid Value;

	public static readonly ulong StandardSerializedSize = 40uL;

	private static readonly Regex ParseRegEx = new Regex("^\\s*{\\s*({.*,\\s*\\d+\\s*})\\s*,\\s*({.*,\\s*\\d+\\s*})\\s*}\\s*$");

	public bool IsNil
	{
		get
		{
			if (Context.IsNil)
			{
				return Value.IsNil;
			}
			return false;
		}
	}

	public static CellId Nil => new CellId(ExtendedGuid.Nil, ExtendedGuid.Nil);

	[AutoRandomConstructor]
	public CellId(ExtendedGuid context, ExtendedGuid value)
	{
		Context = context;
		Value = value;
	}

	public CellId(string input)
	{
		if (!TryParse(input, out Context, out Value))
		{
			throw new FormatException("CellId format invalid");
		}
	}

	public static bool TryParse(string input, out CellId cellId)
	{
		if (!TryParse(input, out var context, out var value))
		{
			cellId = Nil;
			return false;
		}
		cellId = new CellId(context, value);
		return true;
	}

	public CellId(byte[] byteArray, int startIndex)
	{
		Context = new ExtendedGuid(byteArray, startIndex);
		Value = new ExtendedGuid(byteArray, checked(startIndex + 20));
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
		return Equals((CellId)right);
	}

	public bool Equals(CellId other)
	{
		if (Context.Equals(other.Context))
		{
			return Value.Equals(other.Value);
		}
		return false;
	}

	public int CompareTo(CellId other)
	{
		int num = Value.CompareTo(other.Value);
		if (num != 0)
		{
			return num;
		}
		return Context.CompareTo(other.Context);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Context.GetHashCode(), Value.GetHashCode());
	}

	public static bool operator ==(CellId compare1, CellId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(CellId compare1, CellId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		if (Context == StaticGuids.GenericFdaRootCell1 && Value == StaticGuids.GenericFdaRootCell2)
		{
			return "GenericFdaRootCellId";
		}
		return string.Concat("{", Context, ",", Value, "}");
	}

	public byte[] ToByteArray()
	{
		byte[] array = Context.ToByteArray();
		byte[] array2 = Value.ToByteArray();
		byte[] array3 = new byte[checked(array.Length + array2.Length)];
		array.CopyTo(array3, 0);
		array2.CopyTo(array3, array.Length);
		return array3;
	}

	public void ToByteArray(byte[] destArray, int destIndex)
	{
		Value.ToByteArray(destArray, destIndex);
	}

	public static CellId New()
	{
		return new CellId(ExtendedGuid.New(), ExtendedGuid.Nil);
	}

	public static CellId New(ExtendedGuid.Allocator allocator)
	{
		return new CellId(ExtendedGuid.New(allocator), ExtendedGuid.Nil);
	}

	public static CellId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new CellId(ExtendedGuid.ReadFromBinary(reader), ExtendedGuid.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, CellId value)
	{
		ExtendedGuid.WriteToBinary(writer, value.Context);
		ExtendedGuid.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(CellId value)
	{
		return checked(ExtendedGuid.GetBinarySerializedSize(value.Context) + ExtendedGuid.GetBinarySerializedSize(value.Value));
	}

	private static bool TryParse(string input, out ExtendedGuid context, out ExtendedGuid value)
	{
		Match match = ParseRegEx.Match(input);
		if (match.Groups.Count != 3 || match.Groups[1].Captures.Count != 1 || match.Groups[2].Captures.Count != 1)
		{
			if (ExtendedGuid.TryParse(input, out var extendedGuid))
			{
				context = ExtendedGuid.Nil;
				value = extendedGuid;
				return true;
			}
			context = ExtendedGuid.Nil;
			value = ExtendedGuid.Nil;
			return false;
		}
		if (!ExtendedGuid.TryParse(match.Groups[1].Captures[0].Value, out context) || !ExtendedGuid.TryParse(match.Groups[2].Captures[0].Value, out value))
		{
			context = ExtendedGuid.Nil;
			value = ExtendedGuid.Nil;
			return false;
		}
		return true;
	}
}
