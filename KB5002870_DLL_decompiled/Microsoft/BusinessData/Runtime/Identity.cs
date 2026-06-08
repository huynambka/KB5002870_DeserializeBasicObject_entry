using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.BusinessData.Runtime;

public class Identity : MarshalByRefObject
{
	private readonly object[] subIdentifierValues;

	private Guid tempid;

	private bool istemp;

	public int IdentifierCount => subIdentifierValues.Length;

	public bool IsTemporary => istemp;

	public Guid TemporaryId => tempid;

	public object this[int identifierIndex] => subIdentifierValues[identifierIndex];

	public Identity(object[] identifierValues)
	{
		if (identifierValues == null)
		{
			throw new ArgumentNullException("identifierValues");
		}
		foreach (object obj in identifierValues)
		{
			if (obj == null)
			{
				throw new ArgumentOutOfRangeException("identifierValues");
			}
			if (!IsOfSupportedType(obj))
			{
				throw new ArgumentOutOfRangeException("identifierValues");
			}
		}
		subIdentifierValues = new object[identifierValues.Length];
		identifierValues.CopyTo(subIdentifierValues, 0);
		istemp = false;
	}

	public Identity(object identifierValue)
	{
		if (identifierValue == null)
		{
			throw new ArgumentNullException("identifierValue");
		}
		if (!IsOfSupportedType(identifierValue))
		{
			throw new ArgumentOutOfRangeException("identifierValue");
		}
		subIdentifierValues = new object[1] { identifierValue };
		istemp = false;
	}

	protected Identity(Guid tempid)
	{
		this.tempid = tempid;
		subIdentifierValues = new object[0];
		istemp = true;
	}

	protected Identity(Guid tempid, object[] identifierValues)
		: this(identifierValues)
	{
		this.tempid = tempid;
		istemp = false;
	}

	public static Identity Deserialize(string serializedIdentity)
	{
		if (string.IsNullOrEmpty(serializedIdentity))
		{
			throw new ArgumentNullException(serializedIdentity);
		}
		List<object> list = new List<object>();
		int index = 0;
		bool flag = serializedIdentity[index] == 'T';
		if (flag)
		{
			index++;
		}
		while (index < serializedIdentity.Length)
		{
			list.Add(DecodeElement(serializedIdentity, ref index));
		}
		if (flag)
		{
			return new Identity((Guid)list[0]);
		}
		return new Identity(list.ToArray());
	}

	public object[] GetIdentifierValues()
	{
		object[] array = new object[subIdentifierValues.Length];
		subIdentifierValues.CopyTo(array, 0);
		return array;
	}

	public string Serialize()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (IsTemporary)
		{
			stringBuilder.Append('T');
			EncodeElement(TemporaryId, stringBuilder);
		}
		else
		{
			object[] identifierValues = GetIdentifierValues();
			foreach (object element in identifierValues)
			{
				EncodeElement(element, stringBuilder);
			}
		}
		return stringBuilder.ToString();
	}

	public override bool Equals(object obj)
	{
		Identity identity = obj as Identity;
		bool result = false;
		if (identity != null && IsTemporary == identity.IsTemporary)
		{
			if (IsTemporary)
			{
				result = TemporaryId == identity.TemporaryId;
			}
			else if (IdentifierCount == identity.IdentifierCount)
			{
				int identifierCount = IdentifierCount;
				bool flag = true;
				for (int i = 0; i < identifierCount; i++)
				{
					if (!this[i].Equals(identity[i]))
					{
						flag = false;
						break;
					}
				}
				result = flag;
			}
		}
		return result;
	}

	public override int GetHashCode()
	{
		int num;
		if (IsTemporary)
		{
			num = true.GetHashCode() ^ TemporaryId.GetHashCode();
		}
		else
		{
			num = false.GetHashCode();
			object[] array = subIdentifierValues;
			foreach (object obj in array)
			{
				num ^= obj.GetHashCode();
			}
		}
		return num;
	}

	private static void EncodeElement(object element, StringBuilder sb)
	{
		Type type = element.GetType();
		if (type == typeof(bool))
		{
			if ((bool)element)
			{
				sb.Append('A');
			}
			else
			{
				sb.Append('a');
			}
		}
		else if (type == typeof(byte))
		{
			sb.Append('b');
			string value = Convert.ToBase64String(new byte[1] { (byte)element });
			sb.Append(value);
		}
		else if (type == typeof(char))
		{
			sb.Append('C');
			string value2 = Convert.ToBase64String(BitConverter.GetBytes((char)element));
			sb.Append(value2);
		}
		else if (type == typeof(DateTime))
		{
			sb.Append('D');
			DateTime dateTime = (DateTime)element;
			long value3 = dateTime.ToBinary();
			sb.Append((char)(97 + dateTime.Kind));
			string value4 = Convert.ToBase64String(BitConverter.GetBytes(value3));
			sb.Append(value4);
		}
		else if (type == typeof(decimal))
		{
			sb.Append('E');
			string s = ((decimal)element).ToString(CultureInfo.InvariantCulture);
			string text = Convert.ToBase64String(Encoding.Unicode.GetBytes(s));
			int length = text.Length;
			string value5 = Convert.ToBase64String(BitConverter.GetBytes(length));
			sb.Append(value5);
			sb.Append(text);
		}
		else if (type == typeof(double))
		{
			sb.Append('F');
			string value6 = Convert.ToBase64String(BitConverter.GetBytes((double)element));
			sb.Append(value6);
		}
		else if (type == typeof(Guid))
		{
			sb.Append('G');
			sb.Append(Convert.ToBase64String(((Guid)element).ToByteArray()));
		}
		else if (type == typeof(short))
		{
			sb.Append('H');
			string value7 = Convert.ToBase64String(BitConverter.GetBytes((short)element));
			sb.Append(value7);
		}
		else if (type == typeof(int))
		{
			sb.Append('i');
			string value8 = Convert.ToBase64String(BitConverter.GetBytes((int)element));
			sb.Append(value8);
		}
		else if (type == typeof(long))
		{
			sb.Append('I');
			string value9 = Convert.ToBase64String(BitConverter.GetBytes((long)element));
			sb.Append(value9);
		}
		else if (type == typeof(sbyte))
		{
			sb.Append('h');
			sbyte b = (sbyte)element;
			byte value10 = (byte)(b - -128);
			string value11 = Convert.ToBase64String(BitConverter.GetBytes(value10));
			sb.Append(value11);
		}
		else if (type == typeof(float))
		{
			sb.Append('f');
			string value12 = Convert.ToBase64String(BitConverter.GetBytes((float)element));
			sb.Append(value12);
		}
		else if (type == typeof(string))
		{
			sb.Append('S');
			string s2 = (string)element;
			string text2 = Convert.ToBase64String(Encoding.Unicode.GetBytes(s2));
			int length2 = text2.Length;
			string value13 = Convert.ToBase64String(BitConverter.GetBytes(length2));
			sb.Append(value13);
			sb.Append(text2);
		}
		else if (type == typeof(TimeSpan))
		{
			sb.Append('d');
			long ticks = ((TimeSpan)element).Ticks;
			string value14 = Convert.ToBase64String(BitConverter.GetBytes(ticks));
			sb.Append(value14);
		}
		else if (type == typeof(ushort))
		{
			sb.Append('B');
			string value15 = Convert.ToBase64String(BitConverter.GetBytes((ushort)element));
			sb.Append(value15);
		}
		else if (type == typeof(uint))
		{
			sb.Append('u');
			string value16 = Convert.ToBase64String(BitConverter.GetBytes((uint)element));
			sb.Append(value16);
		}
		else
		{
			if (!(type == typeof(ulong)))
			{
				throw new InvalidDataException();
			}
			sb.Append('U');
			string value17 = Convert.ToBase64String(BitConverter.GetBytes((ulong)element));
			sb.Append(value17);
		}
	}

	private static bool IsOfSupportedType(object element)
	{
		Type type = element.GetType();
		if (!(type == typeof(bool)) && !(type == typeof(byte)) && !(type == typeof(char)) && !(type == typeof(DateTime)) && !(type == typeof(decimal)) && !(type == typeof(double)) && !(type == typeof(Guid)) && !(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(sbyte)) && !(type == typeof(float)) && !(type == typeof(string)) && !(type == typeof(TimeSpan)) && !(type == typeof(ushort)) && !(type == typeof(uint)))
		{
			return type == typeof(ulong);
		}
		return true;
	}

	private static object DecodeElement(string s, ref int index)
	{
		switch (s[index++])
		{
		case 'A':
			return true;
		case 'a':
			return false;
		case 'b':
		{
			string s17 = s.Substring(index, 4);
			index += 4;
			return Convert.FromBase64String(s17)[0];
		}
		case 'C':
		{
			string s16 = s.Substring(index, 4);
			index += 4;
			return BitConverter.ToChar(Convert.FromBase64String(s16), 0);
		}
		case 'D':
		{
			DateTimeKind kind = (DateTimeKind)(s[index] - 97);
			string s15 = s.Substring(index + 1, 12);
			index += 13;
			DateTime value11 = DateTime.FromBinary(BitConverter.ToInt64(Convert.FromBase64String(s15), 0));
			return DateTime.SpecifyKind(value11, kind);
		}
		case 'E':
		{
			string s14 = s.Substring(index, 8);
			index += 8;
			byte[] value10 = Convert.FromBase64String(s14);
			int num2 = BitConverter.ToInt32(value10, 0);
			s14 = s.Substring(index, num2);
			index += num2;
			return decimal.Parse(Encoding.Unicode.GetString(Convert.FromBase64String(s14)), CultureInfo.InvariantCulture);
		}
		case 'F':
		{
			string s13 = s.Substring(index, 12);
			index += 12;
			byte[] value9 = Convert.FromBase64String(s13);
			return BitConverter.ToDouble(value9, 0);
		}
		case 'G':
		{
			string s12 = s.Substring(index, 24);
			index += 24;
			byte[] b = Convert.FromBase64String(s12);
			return new Guid(b);
		}
		case 'H':
		{
			string s11 = s.Substring(index, 4);
			index += 4;
			byte[] value8 = Convert.FromBase64String(s11);
			return BitConverter.ToInt16(value8, 0);
		}
		case 'i':
		{
			string s10 = s.Substring(index, 8);
			index += 8;
			byte[] value7 = Convert.FromBase64String(s10);
			return BitConverter.ToInt32(value7, 0);
		}
		case 'I':
		{
			string s9 = s.Substring(index, 12);
			index += 12;
			byte[] value6 = Convert.FromBase64String(s9);
			return BitConverter.ToInt64(value6, 0);
		}
		case 'h':
		{
			string s8 = s.Substring(index, 4);
			index += 4;
			return (sbyte)(Convert.FromBase64String(s8)[0] + -128);
		}
		case 'f':
		{
			string s7 = s.Substring(index, 8);
			index += 8;
			byte[] value5 = Convert.FromBase64String(s7);
			return BitConverter.ToSingle(value5, 0);
		}
		case 'S':
		{
			string s6 = s.Substring(index, 8);
			index += 8;
			byte[] value4 = Convert.FromBase64String(s6);
			int num = BitConverter.ToInt32(value4, 0);
			s6 = s.Substring(index, num);
			index += num;
			return Encoding.Unicode.GetString(Convert.FromBase64String(s6));
		}
		case 'd':
		{
			string s5 = s.Substring(index, 12);
			index += 12;
			return TimeSpan.FromTicks(BitConverter.ToInt64(Convert.FromBase64String(s5), 0));
		}
		case 'B':
		{
			string s4 = s.Substring(index, 4);
			index += 4;
			byte[] value3 = Convert.FromBase64String(s4);
			return BitConverter.ToUInt16(value3, 0);
		}
		case 'u':
		{
			string s3 = s.Substring(index, 8);
			index += 8;
			byte[] value2 = Convert.FromBase64String(s3);
			return BitConverter.ToUInt32(value2, 0);
		}
		case 'U':
		{
			string s2 = s.Substring(index, 12);
			index += 12;
			byte[] value = Convert.FromBase64String(s2);
			return BitConverter.ToUInt64(value, 0);
		}
		default:
			throw new InvalidDataException();
		}
	}
}
