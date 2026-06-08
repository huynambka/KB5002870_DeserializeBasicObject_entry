using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Connector;

internal static class CaseEncoder
{
	private static Dictionary<char, byte> Base32Map;

	private static string Base32Digits;

	static CaseEncoder()
	{
		Base32Digits = "0123456789abcdefghijklmnopqrstuv";
		Base32Map = new Dictionary<char, byte>();
		for (byte b = 0; b < Base32Digits.Length; b++)
		{
			Base32Map.Add(Base32Digits[b], b);
		}
	}

	internal static string RestoreCase(string caseEncoding, string input)
	{
		if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(caseEncoding))
		{
			return input;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < input.Length; i++)
		{
			byte b = Base32Map[caseEncoding[i / 5]];
			int num = i % 5;
			if ((b & (16 >> num)) != 0)
			{
				stringBuilder.Append(char.ToUpperInvariant(input[i]));
			}
			else
			{
				stringBuilder.Append(input[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string CaseEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		List<byte> list = new List<byte>();
		char[] array = new char[5];
		int num = 0;
		for (num = 0; num < input.Length; num++)
		{
			int num2 = num % 5;
			array[num2] = input[num];
			if (num2 == 4)
			{
				Flush(array, list);
			}
		}
		if (num % 5 != 0)
		{
			Flush(array, list);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte item in list)
		{
			stringBuilder.Append(Base32Digits[item]);
		}
		return stringBuilder.ToString();
	}

	private static void Flush(char[] chars, List<byte> flags)
	{
		byte b = 0;
		for (short num = 0; num < 5; num++)
		{
			if (char.IsUpper(chars[num]))
			{
				b = (byte)(b | (16 >> (int)num));
			}
		}
		flags.Add(b);
	}
}
