using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base;

[BinarySerializerForThisType(typeof(BinarySerializer))]
public struct ArrayGuid : IEquatable<ArrayGuid>, IComparable<ArrayGuid>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<ArrayGuid>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, ArrayGuid value)
		{
			ArrayGuid.WriteToBinary(writer, value);
		}

		public ArrayGuid ReadFromBinary(CobaltBinaryReader reader)
		{
			return ArrayGuid.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(ArrayGuid value)
		{
			return ArrayGuid.GetBinarySerializedSize(value);
		}
	}

	public static readonly ArrayGuid Empty = default(ArrayGuid);

	private readonly byte[] _arrayUsePropertyToRead;

	private static readonly byte[] EmptyGuidArray = new byte[16];

	public unsafe bool IsEmpty
	{
		get
		{
			if (_arrayUsePropertyToRead == null)
			{
				return true;
			}
			fixed (byte* arrayUsePropertyToRead = _arrayUsePropertyToRead)
			{
				return *(long*)arrayUsePropertyToRead == 0 && *(long*)checked(unchecked((nuint)arrayUsePropertyToRead) + (nuint)8u) == 0;
			}
		}
	}

	public byte[] ByteArray => _arrayUsePropertyToRead ?? EmptyGuidArray;

	public ArrayGuid(byte[] array, bool cacheToString = false, GuidInternTable internTable = null)
	{
		internTable = internTable ?? PushContext.Current.GuidInternTable;
		_arrayUsePropertyToRead = ((internTable != null) ? internTable.ByteArrayInternTable.AddByteArray(array) : array);
		if (cacheToString)
		{
			internTable?.GuidStringInternTable.Add(_arrayUsePropertyToRead, new Guid(_arrayUsePropertyToRead).ToString());
		}
	}

	public ArrayGuid(byte[] array, int offset, bool cacheToString = false, GuidInternTable internTable = null)
		: this(ByteArrayUtils.SubsetCopy(array, offset, 16), cacheToString, internTable)
	{
	}

	public ArrayGuid(Guid guid, bool cacheToString = false, GuidInternTable internTable = null)
		: this(guid.ToByteArray(), cacheToString, internTable)
	{
	}

	public ArrayGuid(string value, bool cacheToString = false, GuidInternTable internTable = null)
		: this(new Guid(value).ToByteArray(), cacheToString, internTable)
	{
	}

	public static ArrayGuid NewGuid(bool cacheToString = false)
	{
		return new ArrayGuid(Guid.NewGuid(), cacheToString);
	}

	[RandomFactory]
	public static ArrayGuid CreateRandom(Random random)
	{
		if (random.Next(0, 9) <= 0)
		{
			return Empty;
		}
		return NewGuid();
	}

	public static bool TryParse(string input, out ArrayGuid result)
	{
		if (!Guid.TryParse(input, out var result2))
		{
			result = Empty;
			return false;
		}
		result = new ArrayGuid(result2);
		return true;
	}

	public static ArrayGuid Parse(string input)
	{
		return new ArrayGuid(Guid.Parse(input));
	}

	public static implicit operator ArrayGuid(Guid guid)
	{
		return new ArrayGuid(guid);
	}

	public static implicit operator Guid(ArrayGuid guid)
	{
		return guid.ToGuid();
	}

	public Guid ToGuid()
	{
		return new Guid(ByteArray);
	}

	public static ArrayGuid XorGuid(ArrayGuid guid1, ArrayGuid guid2)
	{
		byte[] array = new byte[16];
		checked
		{
			for (int i = 0; i < 16; i++)
			{
				array[i] = (byte)(guid1.ByteArray[i] ^ guid2.ByteArray[i]);
			}
			return new ArrayGuid(array);
		}
	}

	public ArrayGuid NotGuid()
	{
		byte[] array = new byte[16];
		checked
		{
			for (int i = 0; i < 16; i++)
			{
				array[i] = (byte)(ByteArray[i] ^ 0xFF);
			}
			return new ArrayGuid(array);
		}
	}

	public override string ToString()
	{
		if (Context.Current != null)
		{
			string text = Context.Current.GuidInternTable.GuidStringInternTable.TryGet(ByteArray);
			if (text != null)
			{
				return text;
			}
		}
		return new Guid(ByteArray).ToString();
	}

	public string ToString(string format)
	{
		return new Guid(ByteArray).ToString(format);
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return new Guid(ByteArray).ToString(format, provider);
	}

	public unsafe int CompareTo(ArrayGuid other)
	{
		if (_arrayUsePropertyToRead == null)
		{
			if (other._arrayUsePropertyToRead != null)
			{
				return -1;
			}
			return 0;
		}
		if (other._arrayUsePropertyToRead == null)
		{
			return 1;
		}
		if (_arrayUsePropertyToRead.Length != 16 || other._arrayUsePropertyToRead.Length != 16)
		{
			throw new ShipAssertFailedException();
		}
		fixed (byte* arrayUsePropertyToRead = _arrayUsePropertyToRead)
		{
			fixed (byte* arrayUsePropertyToRead2 = other._arrayUsePropertyToRead)
			{
				int* ptr = (int*)arrayUsePropertyToRead;
				int* ptr2 = (int*)arrayUsePropertyToRead2;
				if (*ptr != *ptr2)
				{
					return GetResult((uint)(*ptr), (uint)(*ptr2));
				}
				short* ptr3 = (short*)arrayUsePropertyToRead + 2;
				short* ptr4 = (short*)arrayUsePropertyToRead2 + 2;
				if (*ptr3 != *ptr4)
				{
					return GetResult((uint)(*ptr3), (uint)(*ptr4));
				}
				short* ptr5 = (short*)(arrayUsePropertyToRead + 4) + 1;
				short* ptr6 = (short*)(arrayUsePropertyToRead2 + 4) + 1;
				if (*ptr5 != *ptr6)
				{
					return GetResult((uint)(*ptr5), (uint)(*ptr6));
				}
				byte* ptr7 = arrayUsePropertyToRead + 4 + 2 + 2;
				byte* ptr8 = arrayUsePropertyToRead2 + 4 + 2 + 2;
				if (*ptr7 != *ptr8)
				{
					return GetResult(*ptr7, *ptr8);
				}
				byte* ptr9 = arrayUsePropertyToRead + 4 + 2 + 2 + 1;
				byte* ptr10 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 1;
				if (*ptr9 != *ptr10)
				{
					return GetResult(*ptr9, *ptr10);
				}
				byte* ptr11 = arrayUsePropertyToRead + 4 + 2 + 2 + 2;
				byte* ptr12 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 2;
				if (*ptr11 != *ptr12)
				{
					return GetResult(*ptr11, *ptr12);
				}
				byte* ptr13 = arrayUsePropertyToRead + 4 + 2 + 2 + 3;
				byte* ptr14 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 3;
				if (*ptr13 != *ptr14)
				{
					return GetResult(*ptr13, *ptr14);
				}
				byte* ptr15 = arrayUsePropertyToRead + 4 + 2 + 2 + 4;
				byte* ptr16 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 4;
				if (*ptr15 != *ptr16)
				{
					return GetResult(*ptr15, *ptr16);
				}
				byte* ptr17 = arrayUsePropertyToRead + 4 + 2 + 2 + 5;
				byte* ptr18 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 5;
				if (*ptr17 != *ptr18)
				{
					return GetResult(*ptr17, *ptr18);
				}
				byte* ptr19 = arrayUsePropertyToRead + 4 + 2 + 2 + 6;
				byte* ptr20 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 6;
				if (*ptr19 != *ptr20)
				{
					return GetResult(*ptr19, *ptr20);
				}
				byte* ptr21 = arrayUsePropertyToRead + 4 + 2 + 2 + 7;
				byte* ptr22 = arrayUsePropertyToRead2 + 4 + 2 + 2 + 7;
				if (*ptr21 != *ptr22)
				{
					return GetResult(*ptr21, *ptr22);
				}
				return 0;
			}
		}
	}

	public unsafe int CompareToFaster(ArrayGuid other)
	{
		if (_arrayUsePropertyToRead == null)
		{
			if (other._arrayUsePropertyToRead != null)
			{
				return -1;
			}
			return 0;
		}
		if (other._arrayUsePropertyToRead == null)
		{
			return 1;
		}
		if (_arrayUsePropertyToRead.Length != 16 || other._arrayUsePropertyToRead.Length != 16)
		{
			throw new ShipAssertFailedException();
		}
		fixed (byte* arrayUsePropertyToRead = _arrayUsePropertyToRead)
		{
			fixed (byte* arrayUsePropertyToRead2 = other._arrayUsePropertyToRead)
			{
				ulong num = *(ulong*)arrayUsePropertyToRead;
				ulong num2 = *(ulong*)arrayUsePropertyToRead2;
				if (num != num2)
				{
					return GetResult(num, num2);
				}
				ulong num3 = *(ulong*)checked(unchecked((nuint)arrayUsePropertyToRead) + (nuint)8u);
				ulong num4 = *(ulong*)checked(unchecked((nuint)arrayUsePropertyToRead2) + (nuint)8u);
				if (num3 != num4)
				{
					return GetResult(num3, num4);
				}
				return 0;
			}
		}
	}

	private int GetResult(uint me, uint them)
	{
		if (me < them)
		{
			return -1;
		}
		return 1;
	}

	private int GetResult(ulong me, ulong them)
	{
		if (me < them)
		{
			return -1;
		}
		return 1;
	}

	public bool Equals(ArrayGuid other)
	{
		return ByteArrayUtils.AreEqualBytes(ByteArray, other.ByteArray);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is ArrayGuid)
		{
			return Equals((ArrayGuid)obj);
		}
		if (obj is Guid guid)
		{
			return guid.Equals(ToGuid());
		}
		return false;
	}

	public unsafe override int GetHashCode()
	{
		if (_arrayUsePropertyToRead == null || _arrayUsePropertyToRead.Length != 16)
		{
			return 0;
		}
		fixed (byte* arrayUsePropertyToRead = _arrayUsePropertyToRead)
		{
			int num = *(int*)arrayUsePropertyToRead;
			short num2 = ((short*)arrayUsePropertyToRead)[2];
			short num3 = ((short*)(arrayUsePropertyToRead + 4))[1];
			byte b = (arrayUsePropertyToRead + 4 + 2 + 2)[2];
			byte b2 = (arrayUsePropertyToRead + 4 + 2 + 2)[7];
			return num ^ ((num2 << 16) | (ushort)num3) ^ ((b << 24) | b2);
		}
	}

	public static bool operator ==(ArrayGuid left, ArrayGuid right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ArrayGuid left, ArrayGuid right)
	{
		return !left.Equals(right);
	}

	public static bool operator ==(ArrayGuid left, Guid right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ArrayGuid left, Guid right)
	{
		return !left.Equals(right);
	}

	public static bool operator ==(Guid left, ArrayGuid right)
	{
		return left == right.ToGuid();
	}

	public static bool operator !=(Guid left, ArrayGuid right)
	{
		return left != right.ToGuid();
	}

	public static ArrayGuid ReadFromBinary(CobaltBinaryReader reader)
	{
		return new ArrayGuid(reader.ReadBytes(16));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ArrayGuid value)
	{
		writer.Write(value.ByteArray);
	}

	public static ulong GetBinarySerializedSize(ArrayGuid value)
	{
		return 16uL;
	}

	public byte[] ToByteArrayCopy()
	{
		byte[] array = new byte[16];
		Array.Copy(ByteArray, array, 16);
		return array;
	}

	public ulong StandardSerializedSize()
	{
		return 16uL;
	}
}
