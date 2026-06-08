using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

internal static class Base32Encoding
{
	private const int DecodingValueInvalid = -1;

	private const string EncodingMap = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

	private static readonly int[] DecodingMap;

	static Base32Encoding()
	{
		DecodingMap = new int[256];
		for (int i = 0; i < DecodingMap.Length; i++)
		{
			DecodingMap[i] = -1;
		}
		for (int j = 0; j < "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".Length; j++)
		{
			DecodingMap[(uint)"ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"[j]] = j;
		}
	}

	internal static string ConvertToBase32(byte[] data)
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length * 2);
		int num = 0;
		int num2 = 0;
		int num3 = 5;
		int num4 = 8;
		while (num < data.Length)
		{
			if (num4 == 0)
			{
				num++;
				num4 = 8;
				continue;
			}
			int num5 = ((data[num] << 8 - num4) & 0xFF) >> 8 - num4;
			if (num3 <= num4)
			{
				num2 = (num2 << num3) + (num5 >> num4 - num3);
				num4 -= num3;
				stringBuilder.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"[num2]);
				num2 = 0;
				num3 = 5;
			}
			else
			{
				num2 = (num2 << num4) + num5;
				num3 -= num4;
				num4 = 0;
			}
		}
		if (num3 > 0 && num3 < 5)
		{
			num2 <<= num3;
			stringBuilder.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"[num2]);
		}
		return stringBuilder.ToString();
	}

	internal static IList<byte> ConvertFromBase32(string encodedData)
	{
		List<byte> list = new List<byte>();
		int num = 0;
		int num2 = 8;
		foreach (char c in encodedData)
		{
			if (c > DecodingMap.Length)
			{
				throw new InvalidDataException();
			}
			int num3 = DecodingMap[(uint)c];
			if (num3 == -1)
			{
				throw new InvalidDataException();
			}
			if (num2 > 5)
			{
				num = (num << 5) + num3;
				num2 -= 5;
				continue;
			}
			int num4 = 5 - num2;
			num = (num << num2) + (num3 >> num4);
			list.Add((byte)num);
			num = ((num3 << 5 - num4) & 0x1F) >> 5 - num4;
			num2 = 8 - (5 - num2);
		}
		return list;
	}
}
