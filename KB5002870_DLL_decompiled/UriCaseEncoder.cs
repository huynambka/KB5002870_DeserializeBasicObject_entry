using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public class UriCaseEncoder
{
	private static Dictionary<char, byte> Base32Map;

	private static char[] Base32Digits;

	private static Dictionary<char, bool> UriCharacters;

	static UriCaseEncoder()
	{
		Base32Map = new Dictionary<char, byte>();
		UriCharacters = new Dictionary<char, bool>();
		Base32Digits = new char[32]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
			'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't',
			'u', 'v'
		};
		char[] array = new char[33]
		{
			'/', '%', '$', '-', '_', '.', '+', '!', '*', '(',
			')', ',', '=', '&', '?', '@', ':', ';', '#', '\\',
			'~', ' ', '\'', '"', '<', '>', '{', '}', '|', '[',
			']', '`', '^'
		};
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				char key = array[num];
				UriCharacters.Add(key, value: true);
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		byte b = 0;
		if (0 < (nint)Base32Digits.LongLength)
		{
			do
			{
				Base32Map.Add(Base32Digits[b], b);
				b++;
			}
			while ((int)b < (nint)Base32Digits.LongLength);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private static bool ShouldEncode([MarshalAs(UnmanagedType.U2)] char c)
	{
		int num = ((((uint)c < 48u || (uint)c > 57u) && !UriCharacters.ContainsKey(c)) ? 1 : 0);
		return (byte)num != 0;
	}

	private static void Flush(char[] chars, List<byte> flags)
	{
		byte b = 0;
		short num = 0;
		do
		{
			if (char.IsUpper(chars[num]))
			{
				b = (byte)((16 >> (int)num) | b);
			}
			num++;
		}
		while (num < 5);
		flags.Add(b);
	}

	public static Uri RestoreCase(string caseEncoding, string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		if (string.IsNullOrEmpty(caseEncoding))
		{
			return new Uri(input);
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		if (0 < input.Length)
		{
			do
			{
				if (input[num2] == '%')
				{
					int index = num2;
					num2++;
					stringBuilder.Append(input[index]);
					if (num2 < input.Length)
					{
						int index2 = num2;
						num2++;
						stringBuilder.Append(input[index2]);
					}
					if (num2 < input.Length)
					{
						stringBuilder.Append(input[num2]);
					}
				}
				else if (ShouldEncode(input[num2]))
				{
					int num3 = num / 5;
					byte b = Base32Map[caseEncoding[num3]];
					if (((16 >> num - num3 * 5) & b) != 0)
					{
						stringBuilder.Append(char.ToUpperInvariant(input[num2]));
					}
					else
					{
						stringBuilder.Append(input[num2]);
					}
					num++;
				}
				else
				{
					stringBuilder.Append(input[num2]);
				}
				num2++;
			}
			while (num2 < input.Length);
		}
		return new Uri(stringBuilder.ToString());
	}

	public static string CaseEncode(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		string originalString = uri.OriginalString;
		List<byte> list = new List<byte>();
		char[] array = new char[5];
		int num = 0;
		int num2 = 0;
		if (0 < originalString.Length)
		{
			do
			{
				if (originalString[num2] == '%')
				{
					num2 += 2;
				}
				else if (ShouldEncode(originalString[num2]))
				{
					int num3 = num;
					int num4 = num3 - num3 / 5 * 5;
					ref char reference = ref array[num4];
					reference = originalString[num2];
					if (num4 == 4)
					{
						Flush(array, list);
					}
					num++;
				}
				num2++;
			}
			while (num2 < originalString.Length);
		}
		int num5 = num;
		if (num5 - num5 / 5 * 5 != 0)
		{
			Flush(array, list);
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<byte>.Enumerator enumerator = list.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				byte current = enumerator.Current;
				stringBuilder.Append(Base32Digits[current]);
			}
			while (enumerator.MoveNext());
		}
		return stringBuilder.ToString();
	}
}
