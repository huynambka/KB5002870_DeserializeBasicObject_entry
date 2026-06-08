using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt;

[Serializable]
public struct ExtendedGuid : IEquatable<ExtendedGuid>, IComparable<ExtendedGuid>, IBinaryPrimitive
{
	public enum ExtendedGuidStringFormat
	{
		UseCurlyBraces,
		UseQuotesWithAllCaps
	}

	public class Allocator
	{
		private ArrayGuid _currentGuid;

		private uint _nextIntegerForGuid;

		private uint _maxIntegerForGuid;

		private readonly ArrayGuid _preAllocatedGuid;

		private readonly Range _preAllocatedIntegerRange;

		private readonly ReaderWriterLockSlim _readerWriterLock;

		public ArrayGuid PreAllocatedGuid => _preAllocatedGuid;

		public Range PreAllocatedIntegerRangeUsed
		{
			get
			{
				if (_preAllocatedIntegerRange.IsNil)
				{
					return Range.Nil;
				}
				if (_currentGuid == _preAllocatedGuid)
				{
					return Range.CreateFromMinMax(_preAllocatedIntegerRange.Min, _nextIntegerForGuid);
				}
				return Range.CreateFromMinMax(_preAllocatedIntegerRange.Min, uint.MaxValue);
			}
		}

		public Range PreAllocatedIntegerRangeLeft
		{
			get
			{
				if (_currentGuid == _preAllocatedGuid)
				{
					return Range.CreateFromMinMax(_nextIntegerForGuid, _preAllocatedIntegerRange.Max);
				}
				return Range.Nil;
			}
		}

		public bool WerePreallocatedIntegersUsed
		{
			get
			{
				if (_preAllocatedIntegerRange.IsNil)
				{
					return false;
				}
				if (_currentGuid != _preAllocatedGuid)
				{
					return true;
				}
				return _preAllocatedIntegerRange.Min == _nextIntegerForGuid;
			}
		}

		public bool IsSynchronized => _readerWriterLock != null;

		public Allocator(bool synchronize)
		{
			if (synchronize)
			{
				_readerWriterLock = new ReaderWriterLockSlim();
			}
		}

		public Allocator(ExtendedGuidRange reservedRange)
			: this(reservedRange.Guid, reservedRange.IntegerRange)
		{
		}

		public Allocator(ArrayGuid guidComponent, Range integerRange)
		{
			if (guidComponent.IsEmpty)
			{
				throw new ArgumentException("guidComponent");
			}
			checked
			{
				if (!integerRange.IsNil)
				{
					_currentGuid = guidComponent;
					_nextIntegerForGuid = (uint)integerRange.Min;
					_maxIntegerForGuid = (uint)integerRange.Max;
					_preAllocatedGuid = guidComponent;
					_preAllocatedIntegerRange = integerRange;
				}
			}
		}

		public Allocator(ArrayGuid guidComponent)
			: this(guidComponent, Range.CreateFromMinMax(0, uint.MaxValue))
		{
		}

		public ExtendedGuid Allocate()
		{
			if (_readerWriterLock != null)
			{
				_readerWriterLock.EnterWriteLock();
			}
			try
			{
				if (_currentGuid.IsEmpty || _nextIntegerForGuid >= _maxIntegerForGuid)
				{
					_currentGuid = ArrayGuid.NewGuid(cacheToString: true);
					_nextIntegerForGuid = 1u;
					_maxIntegerForGuid = uint.MaxValue;
				}
				return new ExtendedGuid(_currentGuid, checked(_nextIntegerForGuid++));
			}
			finally
			{
				if (_readerWriterLock != null)
				{
					_readerWriterLock.ExitWriteLock();
				}
			}
		}

		public void ForceNewGuid()
		{
			_currentGuid = ArrayGuid.Empty;
		}
	}

	public const ulong StandardSerializedSize = 20uL;

	private static readonly Regex ParseRegEx = new Regex("^\\s*[{\"](.*),\\s*(\\d+)\\s*[}\"]\\s*$");

	private readonly ArrayGuid _guid;

	private readonly uint _integer;

	public ArrayGuid Guid => _guid;

	public uint Integer => _integer;

	public bool IsNil
	{
		get
		{
			if (Guid.IsEmpty)
			{
				return _integer == 0;
			}
			return false;
		}
	}

	public static ExtendedGuid Nil => default(ExtendedGuid);

	public ExtendedGuid(Guid guid, uint integer)
		: this(new ArrayGuid(guid), integer)
	{
	}

	public ExtendedGuid(ArrayGuid guid, uint integer)
	{
		_guid = guid;
		_integer = integer;
	}

	public ExtendedGuid(string input)
	{
		if (!TryParse(input, out _guid, out _integer))
		{
			throw new FormatException("ExtendedGuid format invalid");
		}
	}

	public static bool TryParse(string input, out ExtendedGuid extendedGuid)
	{
		if (!TryParse(input, out var guid, out var integer))
		{
			extendedGuid = Nil;
			return false;
		}
		extendedGuid = new ExtendedGuid(guid, integer);
		return true;
	}

	public ExtendedGuid(byte[] byteArray, int startIndex = 0)
	{
		checked
		{
			if (byteArray == null || startIndex + 20 > byteArray.Length)
			{
				throw new ArgumentException("byteArray is null or startIndex is out of range");
			}
			_guid = new ArrayGuid(byteArray, startIndex);
			_integer = BitConverter.ToUInt32(byteArray, startIndex + 16);
		}
	}

	public ExtendedGuid(Atom atom)
	{
		if (atom == null || atom.Length != 20)
		{
			throw new ArgumentException("byteArray is null or startIndex is out of range");
		}
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		byte[] array = cobaltBinaryReader.ReadBytes(20);
		byte[] array2 = new byte[16];
		Array.Copy(array, 0, array2, 0, 16);
		_guid = new ArrayGuid(array2);
		_integer = BitConverter.ToUInt32(array, 16);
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
		return Equals((ExtendedGuid)right);
	}

	public bool Equals(ExtendedGuid other)
	{
		if (_integer == other._integer)
		{
			return Guid.Equals(other.Guid);
		}
		return false;
	}

	public int CompareTo(ExtendedGuid other)
	{
		if (Integer < other.Integer)
		{
			return -1;
		}
		if (Integer > other.Integer)
		{
			return 1;
		}
		return Guid.CompareTo(other.Guid);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Guid.GetHashCode(), Hashing.Hash(_integer));
	}

	public static bool operator ==(ExtendedGuid compare1, ExtendedGuid compare2)
	{
		if (compare1._integer == compare2._integer)
		{
			return compare1.Guid.Equals(compare2.Guid);
		}
		return false;
	}

	public static bool operator !=(ExtendedGuid compare1, ExtendedGuid compare2)
	{
		if (compare1._integer == compare2._integer)
		{
			return !compare1.Guid.Equals(compare2.Guid);
		}
		return true;
	}

	public override string ToString()
	{
		return ToString(ExtendedGuidStringFormat.UseCurlyBraces);
	}

	public string ToString(ExtendedGuidStringFormat stringFormat)
	{
		string text = ((stringFormat == ExtendedGuidStringFormat.UseCurlyBraces) ? "{" : "\"");
		string text2 = ((stringFormat == ExtendedGuidStringFormat.UseCurlyBraces) ? "}" : "\"");
		string text3 = text + "{" + Guid.ToString() + "}," + Integer.ToString(CultureInfo.InvariantCulture) + text2;
		if (stringFormat == ExtendedGuidStringFormat.UseQuotesWithAllCaps)
		{
			text3 = text3.ToUpper();
		}
		return text3;
	}

	public byte[] ToByteArray()
	{
		byte[] array = new byte[20];
		ToByteArray(array, 0);
		return array;
	}

	public void ToByteArray(byte[] destArray, int indexDest)
	{
		byte[] byteArray = Guid.ByteArray;
		byte[] bytes = BitConverter.GetBytes(Integer);
		byteArray.CopyTo(destArray, indexDest);
		bytes.CopyTo(destArray, checked(indexDest + byteArray.Length));
	}

	public static ExtendedGuid ReadFromBinary(CobaltBinaryReader reader)
	{
		BitVector64 first8Bits = reader.ReadBits(8);
		if (first8Bits.Value == 0)
		{
			return Nil;
		}
		byte b = 1;
		while ((b & first8Bits.Value) == 0)
		{
			b = checked((byte)(b << 1));
		}
		return ReadFromBinary(reader, first8Bits, b);
	}

	public static ExtendedGuid ReadFromBinary(CobaltBinaryReader reader, BitVector64 first8Bits, int nType)
	{
		uint integer;
		ArrayGuid hashedGuid;
		switch (nType)
		{
		case 1:
		{
			ExtendedGuidBinaryLayout.ExtendedGuid1_16.Read(first8Bits, reader, out integer, out var guidIndex3, out var isLocal3);
			hashedGuid = (isLocal3 ? PushLocalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex3) : PushGlobalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex3));
			break;
		}
		case 2:
		{
			ExtendedGuidBinaryLayout.ExtendedGuid2_32.Read(first8Bits, reader, out integer, out var guidIndex2, out var isLocal2);
			hashedGuid = (isLocal2 ? PushLocalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex2) : PushGlobalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex2));
			break;
		}
		case 4:
			ExtendedGuidBinaryLayout.ExtendedGuid3_136.Read(first8Bits, reader, out integer, out hashedGuid);
			break;
		case 8:
		{
			ExtendedGuidBinaryLayout.ExtendedGuid4_48.Read(first8Bits, reader, out integer, out var guidIndex, out var isLocal);
			hashedGuid = (isLocal ? PushLocalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex) : PushGlobalGuidTable.CurrentThrow.IndexToGuidHash(guidIndex));
			break;
		}
		case 32:
			ExtendedGuidBinaryLayout.ExtendedGuid6_144.Read(first8Bits, reader, out integer, out hashedGuid);
			break;
		case 64:
			ExtendedGuidBinaryLayout.ExtendedGuid7_152.Read(first8Bits, reader, out integer, out hashedGuid);
			break;
		case 128:
			ExtendedGuidBinaryLayout.ExtendedGuid8_168.Read(first8Bits, reader, out integer, out hashedGuid);
			break;
		default:
			throw new ErrorExceptionTag(21561490u, ErrorValue.InvalidSerialization);
		}
		return new ExtendedGuid(hashedGuid, integer);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ExtendedGuid value)
	{
		if (value == Nil)
		{
			writer.Write((byte)0);
			return;
		}
		bool flag = false;
		uint num = uint.MaxValue;
		GuidTable current = PushGlobalGuidTable.Current;
		if (current != null)
		{
			num = current.GuidHashToIndex(value.Guid);
			flag = false;
		}
		else
		{
			GuidTable current2 = PushLocalGuidTable.Current;
			if (current2 != null)
			{
				num = current2.GuidHashToIndex(value.Guid);
				flag = true;
			}
		}
		if (num != uint.MaxValue)
		{
			if ((ulong)value.Integer <= 1023uL && (ulong)num <= 31uL && flag)
			{
				ExtendedGuidBinaryLayout.ExtendedGuid1_16.Write(writer, value.Integer, num, flag);
				return;
			}
			if ((ulong)value.Integer <= 67108863uL && (ulong)num <= 15uL && !flag)
			{
				ExtendedGuidBinaryLayout.ExtendedGuid2_32.Write(writer, value.Integer, num, flag);
				return;
			}
			if ((ulong)value.Integer <= 4294967295uL && (ulong)num <= 2047uL && (flag || !flag))
			{
				ExtendedGuidBinaryLayout.ExtendedGuid4_48.Write(writer, value.Integer, num, flag);
				return;
			}
		}
		if ((ulong)value.Integer <= 31uL)
		{
			ExtendedGuidBinaryLayout.ExtendedGuid3_136.Write(writer, value.Integer, value.Guid);
		}
		else if ((ulong)value.Integer <= 1023uL)
		{
			ExtendedGuidBinaryLayout.ExtendedGuid6_144.Write(writer, value.Integer, value.Guid);
		}
		else if ((ulong)value.Integer <= 131071uL)
		{
			ExtendedGuidBinaryLayout.ExtendedGuid7_152.Write(writer, value.Integer, value.Guid);
		}
		else
		{
			ExtendedGuidBinaryLayout.ExtendedGuid8_168.Write(writer, value.Integer, value.Guid);
		}
	}

	public static ulong GetBinarySerializedSize(ExtendedGuid value)
	{
		if (value == Nil)
		{
			return 1uL;
		}
		bool flag = false;
		uint num = uint.MaxValue;
		GuidTable current = PushGlobalGuidTable.Current;
		if (current != null)
		{
			num = current.GuidHashToIndex(value.Guid);
			flag = false;
		}
		else
		{
			GuidTable current2 = PushLocalGuidTable.Current;
			if (current2 != null)
			{
				num = current2.GuidHashToIndex(value.Guid);
				flag = true;
			}
		}
		if (num != uint.MaxValue)
		{
			if ((ulong)value.Integer <= 1023uL && (ulong)num <= 31uL && flag)
			{
				return 2uL;
			}
			if ((ulong)value.Integer <= 67108863uL && (ulong)num <= 15uL && !flag)
			{
				return 4uL;
			}
			if ((ulong)value.Integer <= 4294967295uL && (ulong)num <= 2047uL && (flag || !flag))
			{
				return 6uL;
			}
		}
		if ((ulong)value.Integer <= 31uL)
		{
			return 17uL;
		}
		if ((ulong)value.Integer <= 1023uL)
		{
			return 18uL;
		}
		if ((ulong)value.Integer <= 131071uL)
		{
			return 19uL;
		}
		return 21uL;
	}

	public static ExtendedGuid New()
	{
		return PushExtendedGuidAllocator.Current?.Allocate() ?? PushContext.Current.ExtendedGuidAllocator.Allocate();
	}

	public static ExtendedGuid New(Allocator allocator)
	{
		return allocator?.Allocate() ?? PushContext.Current.ExtendedGuidAllocator.Allocate();
	}

	private static bool TryParse(string input, out ArrayGuid guid, out uint integer)
	{
		Match match = ParseRegEx.Match(input);
		if (match.Groups.Count != 3 || match.Groups[1].Captures.Count != 1 || match.Groups[2].Captures.Count != 1)
		{
			guid = ArrayGuid.Empty;
			integer = 0u;
			return false;
		}
		bool flag = ArrayGuid.TryParse(match.Groups[1].Captures[0].Value, out guid);
		bool result = uint.TryParse(match.Groups[2].Captures[0].Value, out integer);
		if (flag)
		{
			return result;
		}
		return false;
	}
}
