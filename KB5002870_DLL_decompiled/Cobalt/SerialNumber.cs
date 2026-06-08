using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt;

[Serializable]
public struct SerialNumber : IEquatable<SerialNumber>, IBinaryPrimitive
{
	public static readonly ulong StandardSerializedSize = 24uL;

	private static readonly Regex ParseRegEx = new Regex("^\\s*{\\s*([\\-0-9a-fA-FxX,{}\\s]*)\\s*,\\s*(\\d+)\\s*}\\s*$");

	private readonly ArrayGuid _guid;

	private readonly ulong _sequential;

	public ArrayGuid Guid => _guid;

	public ulong Sequential => _sequential;

	public bool IsNil
	{
		get
		{
			if (Guid.IsEmpty)
			{
				return _sequential == 0;
			}
			return false;
		}
	}

	public static SerialNumber Nil => default(SerialNumber);

	public SerialNumber(Guid guid, ulong sequential)
		: this(new ArrayGuid(guid), sequential)
	{
	}

	public SerialNumber(ArrayGuid guid, ulong sequential)
	{
		if (guid.IsEmpty && sequential != 0)
		{
			throw new ArgumentException("Only the nil SerialNumber can have an empty Guid");
		}
		_guid = guid;
		_sequential = sequential;
	}

	public SerialNumber(string serialNumber)
	{
		if (!TryParse(serialNumber, out _guid, out _sequential))
		{
			throw new FormatException("SerialNumber format invalid");
		}
		if (Guid.IsEmpty && _sequential != 0)
		{
			throw new ArgumentException("Only the nil SerialNumber can have an empty Guid");
		}
	}

	public static bool TryParse(string input, out SerialNumber serialNumber)
	{
		if (!TryParse(input, out var hashedGuid, out var sequential))
		{
			serialNumber = Nil;
			return false;
		}
		serialNumber = new SerialNumber(hashedGuid, sequential);
		return true;
	}

	public SerialNumber(byte[] byteArray, int startIndex)
	{
		checked
		{
			if (byteArray == null || startIndex + 24 > byteArray.Length)
			{
				throw new ArgumentException("byteArray is null or startIndex is out of range");
			}
			byte[] array = new byte[16];
			Array.Copy(byteArray, 0, array, 0, 16);
			_guid = new ArrayGuid(array);
			_sequential = BitConverter.ToUInt64(byteArray, startIndex + 16);
		}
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
		return (SerialNumber)right == this;
	}

	public bool Equals(SerialNumber other)
	{
		if (_sequential == other._sequential)
		{
			return Guid.Equals(other.Guid);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _guid.GetHashCode() + (int)Sequential;
	}

	public static bool operator ==(SerialNumber compare1, SerialNumber compare2)
	{
		if (compare1._sequential == compare2._sequential)
		{
			return compare1.Guid.Equals(compare2.Guid);
		}
		return false;
	}

	public static bool operator !=(SerialNumber compare1, SerialNumber compare2)
	{
		if (compare1._sequential == compare2._sequential)
		{
			return !compare1.Guid.Equals(compare2.Guid);
		}
		return true;
	}

	public override string ToString()
	{
		return "{{" + Guid.ToString() + "}," + Sequential.ToString(CultureInfo.InvariantCulture) + "}";
	}

	public byte[] ToByteArray()
	{
		byte[] array = new byte[24];
		ToByteArray(array, 0);
		return array;
	}

	public void ToByteArray(byte[] destArray, int indexDest)
	{
		byte[] bytes = BitConverter.GetBytes(Sequential);
		Guid.ByteArray.CopyTo(destArray, indexDest);
		bytes.CopyTo(destArray, checked(indexDest + Guid.ByteArray.Length));
	}

	public static SerialNumber New()
	{
		ExtendedGuid extendedGuid = PushContext.Current.ExtendedGuidAllocator.Allocate();
		return new SerialNumber(extendedGuid.Guid, extendedGuid.Integer);
	}

	public static SerialNumber ReadFromBinary(CobaltBinaryReader reader)
	{
		BitVector64 bits = reader.ReadBits(8);
		if (bits.Value == 0)
		{
			return Nil;
		}
		byte b = 1;
		while ((b & bits.Value) == 0)
		{
			b = checked((byte)(b << 1));
		}
		ulong sequential;
		ArrayGuid hashedGuid;
		switch (b)
		{
		case 1:
		{
			SerialNumberBinaryLayout.SerialNumber1_32.Read(bits, reader, out sequential, out var guidIndex2, out var isLocal2);
			hashedGuid = (isLocal2 ? PushLocalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex2) : PushGlobalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex2));
			break;
		}
		case 2:
		{
			SerialNumberBinaryLayout.SerialNumber2_48.Read(bits, reader, out sequential, out var guidIndex, out var isLocal);
			hashedGuid = (isLocal ? PushLocalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex) : PushGlobalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex));
			break;
		}
		case 128:
			SerialNumberBinaryLayout.SerialNumber8_200.Read(bits, reader, out sequential, out hashedGuid);
			break;
		default:
			throw new ErrorExceptionTag(23660319u, ErrorValue.InvalidSerialization);
		}
		return new SerialNumber(hashedGuid, sequential);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, SerialNumber value)
	{
		if (value == Nil)
		{
			writer.Write((byte)0);
			return;
		}
		bool isLocal = false;
		uint num = uint.MaxValue;
		GuidTable current = PushGlobalGuidTable.Current;
		if (current != null)
		{
			num = current.GuidHashToIndex(value.Guid);
			isLocal = false;
		}
		else
		{
			GuidTable current2 = PushLocalGuidTable.Current;
			if (current2 != null)
			{
				num = current2.GuidHashToIndex(value.Guid);
				isLocal = true;
			}
		}
		if (num != uint.MaxValue)
		{
			if (value.Sequential <= Utils.MaxValueForBitCount(26) && num <= Utils.MaxValueForBitCount(4))
			{
				SerialNumberBinaryLayout.SerialNumber1_32.Write(writer, value.Sequential, num, isLocal);
				return;
			}
			if (value.Sequential <= Utils.MaxValueForBitCount(35) && num <= Utils.MaxValueForBitCount(10))
			{
				SerialNumberBinaryLayout.SerialNumber2_48.Write(writer, value.Sequential, num, isLocal);
				return;
			}
		}
		SerialNumberBinaryLayout.SerialNumber8_200.Write(writer, value.Sequential, value.Guid);
	}

	public static ulong GetBinarySerializedSize(SerialNumber value)
	{
		if (value == Nil)
		{
			return 1uL;
		}
		uint num = uint.MaxValue;
		GuidTable current = PushGlobalGuidTable.Current;
		if (current != null)
		{
			num = current.GuidHashToIndex(value.Guid);
		}
		else
		{
			GuidTable current2 = PushLocalGuidTable.Current;
			if (current2 != null)
			{
				num = current2.GuidHashToIndex(value.Guid);
			}
		}
		if (num != uint.MaxValue)
		{
			if (value.Sequential <= Utils.MaxValueForBitCount(26) && num <= Utils.MaxValueForBitCount(4))
			{
				return 4uL;
			}
			if (value.Sequential <= Utils.MaxValueForBitCount(35) && num <= Utils.MaxValueForBitCount(10))
			{
				return 6uL;
			}
		}
		return 25uL;
	}

	private static bool TryParse(string input, out ArrayGuid hashedGuid, out ulong sequential)
	{
		Match match = ParseRegEx.Match(input);
		if (match.Groups.Count != 3 || match.Groups[1].Captures.Count != 1 || match.Groups[2].Captures.Count != 1)
		{
			hashedGuid = ArrayGuid.Empty;
			sequential = 0uL;
			return false;
		}
		bool flag = ArrayGuid.TryParse(match.Groups[1].Captures[0].Value, out hashedGuid);
		bool result = ulong.TryParse(match.Groups[2].Captures[0].Value, out sequential);
		if (flag)
		{
			return result;
		}
		return false;
	}
}
