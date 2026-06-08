using System;

namespace Microsoft.SharePoint.Utilities;

internal static class HexStringConverter
{
	public static string FromByteArray(byte[] bytes)
	{
		if (bytes == null)
		{
			return null;
		}
		return FromByteArray(bytes, 0, bytes.Length);
	}

	public static string FromByteArray(byte[] bytes, int index, int count)
	{
		if (bytes == null)
		{
			return null;
		}
		if (index < 0 || index >= bytes.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = index + count;
		if (count < 0 || num > bytes.Length)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count == 0)
		{
			return string.Empty;
		}
		char[] array = new char[count * 2];
		int i = index;
		int num2 = 0;
		for (; i < num; i++)
		{
			int value = (bytes[i] & 0xF0) >> 4;
			array[num2++] = HexDigit(value);
			value = bytes[i] & 0xF;
			array[num2++] = HexDigit(value);
		}
		return new string(array);
	}

	public static byte[] ToByteArray(string hexString)
	{
		if (hexString == null)
		{
			return null;
		}
		return ToByteArray(hexString, 0, hexString.Length);
	}

	public static byte[] ToByteArray(string hexString, int index, int count)
	{
		if (hexString == null)
		{
			return null;
		}
		if (index < 0 || index >= hexString.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = index + count;
		if (count < 0 || num > hexString.Length)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count == 0)
		{
			return new byte[0];
		}
		if (count >= 2 && hexString[index] == '0' && (hexString[index + 1] == 'x' || hexString[index + 1] == 'X'))
		{
			index += 2;
			count -= 2;
		}
		bool flag = false;
		byte[] array;
		if (count >= 2 && count % 2 == 0)
		{
			array = new byte[count / 2];
		}
		else
		{
			if (count < 3 || hexString[index + 2] != ' ' || count % 3 != 2)
			{
				throw new ArgumentOutOfRangeException("hexString");
			}
			array = new byte[count / 3 + 1];
			flag = true;
		}
		int num2 = 0;
		while (index < num)
		{
			int num3 = HexValue(hexString[index]);
			int num4 = HexValue(hexString[index + 1]);
			array[num2++] = (byte)(num4 | (num3 << 4));
			index += 2;
			if (flag && index < num)
			{
				if (hexString[index] != ' ')
				{
					throw new ArgumentOutOfRangeException("hexString");
				}
				index++;
			}
		}
		return array;
	}

	private static char HexDigit(int value)
	{
		return (char)((value < 10) ? (value + 48) : (value + 87));
	}

	private static int HexValue(char digit)
	{
		if (digit >= '0' && digit <= '9')
		{
			return digit - 48;
		}
		if (digit >= 'a' && digit <= 'f')
		{
			return digit - 97 + 10;
		}
		if (digit >= 'A' && digit <= 'F')
		{
			return digit - 65 + 10;
		}
		throw new ArgumentOutOfRangeException("digit");
	}
}
