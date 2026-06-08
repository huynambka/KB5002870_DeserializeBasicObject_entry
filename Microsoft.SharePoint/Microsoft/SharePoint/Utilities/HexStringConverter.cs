using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026C7 RID: 9927
	internal static class HexStringConverter
	{
		// Token: 0x06017EE5 RID: 98021 RVA: 0x0090D218 File Offset: 0x0090B418
		public static string FromByteArray(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			return HexStringConverter.FromByteArray(bytes, 0, bytes.Length);
		}

		// Token: 0x06017EE6 RID: 98022 RVA: 0x0090D22C File Offset: 0x0090B42C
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
			while (i < num)
			{
				int num3 = (bytes[i] & 240) >> 4;
				array[num2++] = HexStringConverter.HexDigit(num3);
				num3 = (int)(bytes[i] & 15);
				array[num2++] = HexStringConverter.HexDigit(num3);
				i++;
			}
			return new string(array);
		}

		// Token: 0x06017EE7 RID: 98023 RVA: 0x0090D2C4 File Offset: 0x0090B4C4
		public static byte[] ToByteArray(string hexString)
		{
			if (hexString == null)
			{
				return null;
			}
			return HexStringConverter.ToByteArray(hexString, 0, hexString.Length);
		}

		// Token: 0x06017EE8 RID: 98024 RVA: 0x0090D2D8 File Offset: 0x0090B4D8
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
				int num3 = HexStringConverter.HexValue(hexString[index]);
				int num4 = HexStringConverter.HexValue(hexString[index + 1]);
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

		// Token: 0x06017EE9 RID: 98025 RVA: 0x0090D402 File Offset: 0x0090B602
		private static char HexDigit(int value)
		{
			return (char)((value < 10) ? (value + 48) : (value + 87));
		}

		// Token: 0x06017EEA RID: 98026 RVA: 0x0090D414 File Offset: 0x0090B614
		private static int HexValue(char digit)
		{
			int num;
			if (digit >= '0' && digit <= '9')
			{
				num = (int)(digit - '0');
			}
			else if (digit >= 'a' && digit <= 'f')
			{
				num = (int)(digit - 'a' + '\n');
			}
			else
			{
				if (digit < 'A' || digit > 'F')
				{
					throw new ArgumentOutOfRangeException("digit");
				}
				num = (int)(digit - 'A' + '\n');
			}
			return num;
		}
	}
}
