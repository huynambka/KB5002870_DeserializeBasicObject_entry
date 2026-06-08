using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC1 RID: 8129
	internal static class Base32Encoding
	{
		// Token: 0x060140DF RID: 82143 RVA: 0x007C48E8 File Offset: 0x007C2AE8
		internal static string ConvertToBase32(byte[] data)
		{
			StringBuilder stringBuilder = new StringBuilder(data.Length * 2);
			int i = 0;
			int num = 0;
			int num2 = 5;
			int num3 = 8;
			while (i < data.Length)
			{
				if (num3 == 0)
				{
					i++;
					num3 = 8;
				}
				else
				{
					int num4 = (((int)data[i] << 8 - num3) & 255) >> 8 - num3;
					if (num2 <= num3)
					{
						num = (num << num2) + (num4 >> num3 - num2);
						num3 -= num2;
						stringBuilder.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"[num]);
						num = 0;
						num2 = 5;
					}
					else
					{
						num = (num << num3) + num4;
						num2 -= num3;
						num3 = 0;
					}
				}
			}
			if (num2 > 0 && num2 < 5)
			{
				num <<= num2;
				stringBuilder.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"[num]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060140E0 RID: 82144 RVA: 0x007C4C1C File Offset: 0x007C2E1C
		internal static IEnumerable<byte> ConvertFromBase32(string encodedData)
		{
			int bits = 0;
			int needBits = 8;
			foreach (char currentChar in encodedData)
			{
				if ((int)currentChar > Base32Encoding.DecodingMap.Length)
				{
					throw new InvalidDataException();
				}
				int decodedValue = Base32Encoding.DecodingMap[(int)currentChar];
				if (decodedValue == -1)
				{
					throw new InvalidDataException();
				}
				if (needBits > 5)
				{
					bits = (bits << 5) + decodedValue;
					needBits -= 5;
				}
				else
				{
					int bitsLeft = 5 - needBits;
					bits = (bits << needBits) + (decodedValue >> bitsLeft);
					yield return (byte)bits;
					bits = ((decodedValue << 5 - bitsLeft) & 31) >> 5 - bitsLeft;
					needBits = 8 - (5 - needBits);
				}
			}
			yield break;
		}

		// Token: 0x060140E1 RID: 82145 RVA: 0x007C4C3C File Offset: 0x007C2E3C
		private static int[] BuildDecodingMap(string EncodingMap)
		{
			int[] array = new int[256];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = -1;
			}
			for (int j = 0; j < EncodingMap.Length; j++)
			{
				array[(int)EncodingMap[j]] = j;
			}
			return array;
		}

		// Token: 0x0400D21F RID: 53791
		private const string EncodingMap = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

		// Token: 0x0400D220 RID: 53792
		private const int DecodingValueInvalid = -1;

		// Token: 0x0400D221 RID: 53793
		private static int[] DecodingMap = Base32Encoding.BuildDecodingMap("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567");
	}
}
