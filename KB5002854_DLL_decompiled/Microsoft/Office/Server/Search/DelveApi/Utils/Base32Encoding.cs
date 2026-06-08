using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal static class Base32Encoding
{
	private const string EncodingMap = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

	private const int DecodingValueInvalid = -1;

	private static readonly int[] DecodingMap = BuildDecodingMap("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567");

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

	internal static IEnumerable<byte> ConvertFromBase32(string encodedData)
	{
		int bits = 0;
		int needBits = 8;
		try
		{
			foreach (char currentChar in encodedData)
			{
				if (currentChar > DecodingMap.Length)
				{
					throw new InvalidDataException();
				}
				int decodedValue = DecodingMap[(uint)currentChar];
				if (decodedValue == -1)
				{
					throw new InvalidDataException();
				}
				if (needBits > 5)
				{
					bits = (bits << 5) + decodedValue;
					needBits -= 5;
					continue;
				}
				int bitsLeft = 5 - needBits;
				bits = (bits << needBits) + (decodedValue >> bitsLeft);
				yield return (byte)bits;
				bits = ((decodedValue << 5 - bitsLeft) & 0x1F) >> 5 - bitsLeft;
				needBits = 8 - (5 - needBits);
			}
		}
		finally
		{
		}
	}

	private static int[] BuildDecodingMap(string encodingMap)
	{
		int[] array = new int[256];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		for (int j = 0; j < encodingMap.Length; j++)
		{
			array[(uint)encodingMap[j]] = j;
		}
		return array;
	}
}
