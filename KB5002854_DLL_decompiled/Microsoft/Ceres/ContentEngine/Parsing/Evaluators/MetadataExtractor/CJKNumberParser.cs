using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal static class CJKNumberParser
{
	private static Dictionary<int, CJKNumberType> table = createTable();

	private static Dictionary<int, CJKNumberType> createTable()
	{
		Dictionary<int, CJKNumberType> dictionary = new Dictionary<int, CJKNumberType>();
		dictionary[48] = CJKNumberType.CJK_0;
		dictionary[49] = CJKNumberType.CJK_1;
		dictionary[50] = CJKNumberType.CJK_2;
		dictionary[51] = CJKNumberType.CJK_3;
		dictionary[52] = CJKNumberType.CJK_4;
		dictionary[53] = CJKNumberType.CJK_5;
		dictionary[54] = CJKNumberType.CJK_6;
		dictionary[55] = CJKNumberType.CJK_7;
		dictionary[56] = CJKNumberType.CJK_8;
		dictionary[57] = CJKNumberType.CJK_9;
		dictionary[38646] = CJKNumberType.CJK_0;
		dictionary[19968] = CJKNumberType.CJK_1;
		dictionary[20004] = CJKNumberType.CJK_2;
		dictionary[20108] = CJKNumberType.CJK_2;
		dictionary[19977] = CJKNumberType.CJK_3;
		dictionary[22235] = CJKNumberType.CJK_4;
		dictionary[20116] = CJKNumberType.CJK_5;
		dictionary[20845] = CJKNumberType.CJK_6;
		dictionary[19971] = CJKNumberType.CJK_7;
		dictionary[20843] = CJKNumberType.CJK_8;
		dictionary[20061] = CJKNumberType.CJK_9;
		dictionary[12295] = CJKNumberType.CJK_0;
		dictionary[21313] = CJKNumberType.CJK_10;
		dictionary[30334] = CJKNumberType.CJK_100;
		dictionary[21315] = CJKNumberType.CJK_1000;
		dictionary[19975] = CJKNumberType.CJK_10K;
		dictionary[20159] = CJKNumberType.CJK_100M;
		dictionary[24319] = CJKNumberType.CJK_20;
		dictionary[21317] = CJKNumberType.CJK_30;
		dictionary[65296] = CJKNumberType.CJK_0;
		dictionary[65297] = CJKNumberType.CJK_1;
		dictionary[65298] = CJKNumberType.CJK_2;
		dictionary[65299] = CJKNumberType.CJK_3;
		dictionary[65300] = CJKNumberType.CJK_4;
		dictionary[65301] = CJKNumberType.CJK_5;
		dictionary[65302] = CJKNumberType.CJK_6;
		dictionary[65303] = CJKNumberType.CJK_7;
		dictionary[65304] = CJKNumberType.CJK_8;
		dictionary[65305] = CJKNumberType.CJK_9;
		return dictionary;
	}

	internal static CJKNumberType IsCJKNumber(char ch)
	{
		if (table.TryGetValue(ch, out var value))
		{
			return value;
		}
		return CJKNumberType.CJK_NOTNUMBER;
	}

	internal static int TryParserCJKNumber(string str, int offset, ref int number, ref bool digit2, ref bool digit4)
	{
		int length = str.Length;
		bool bTooLarge = false;
		bool bonlydigit = true;
		List<CJKNumberType> list = new List<CJKNumberType>();
		int num = ParseCJK(str, offset, length, ref bTooLarge, ref bonlydigit, list);
		if (num == 0)
		{
			return 0;
		}
		if (!bTooLarge)
		{
			if (bonlydigit)
			{
				if (num > 4)
				{
					bTooLarge = true;
				}
				else
				{
					digit2 = num == 2;
					digit4 = num == 4;
					number = 0;
					for (int i = 0; i < num; i++)
					{
						number *= 10;
						number += (int)list[i];
					}
				}
			}
			else if (list[0] == CJKNumberType.CJK_20 || list[0] == CJKNumberType.CJK_30)
			{
				if (num <= 2)
				{
					digit2 = true;
					digit4 = false;
					if (list[0] == CJKNumberType.CJK_20)
					{
						number = 20;
					}
					else
					{
						number = 30;
					}
					if (num == 2)
					{
						if (list[1] >= CJKNumberType.CJK_0 && list[1] <= CJKNumberType.CJK_9)
						{
							number += (int)list[1];
						}
						else
						{
							bTooLarge = true;
						}
					}
				}
				else
				{
					bTooLarge = true;
				}
			}
			else
			{
				int num2 = 0;
				number = 0;
				for (int j = 0; j < num; j++)
				{
					switch (list[j])
					{
					case CJKNumberType.CJK_0:
					case CJKNumberType.CJK_1:
					case CJKNumberType.CJK_2:
					case CJKNumberType.CJK_3:
					case CJKNumberType.CJK_4:
					case CJKNumberType.CJK_5:
					case CJKNumberType.CJK_6:
					case CJKNumberType.CJK_7:
					case CJKNumberType.CJK_8:
					case CJKNumberType.CJK_9:
						num2 = (int)list[j];
						break;
					case CJKNumberType.CJK_20:
					case CJKNumberType.CJK_30:
						bTooLarge = true;
						break;
					case CJKNumberType.CJK_10:
						if (num2 == 0)
						{
							num2 = 1;
						}
						number += num2 * 10;
						num2 = 0;
						break;
					case CJKNumberType.CJK_100:
						number += num2 * 100;
						num2 = 0;
						break;
					case CJKNumberType.CJK_1000:
						number += num2 * 1000;
						num2 = 0;
						break;
					}
				}
				number += num2;
				if (number >= 1000)
				{
					digit4 = true;
				}
				else if (number < 100)
				{
					digit2 = true;
				}
			}
		}
		if (bTooLarge)
		{
			number = 0;
			digit2 = false;
			digit4 = false;
		}
		return num;
	}

	private static int ParseCJK(string str, int offset, int len, ref bool bTooLarge, ref bool bonlydigit, List<CJKNumberType> cjks)
	{
		int i;
		for (i = 0; i + offset < len; i++)
		{
			CJKNumberType cJKNumberType = IsCJKNumber(str[i + offset]);
			switch (cJKNumberType)
			{
			case CJKNumberType.CJK_10:
			case CJKNumberType.CJK_100:
			case CJKNumberType.CJK_1000:
			case CJKNumberType.CJK_20:
			case CJKNumberType.CJK_30:
				bonlydigit = false;
				goto default;
			case CJKNumberType.CJK_10K:
			case CJKNumberType.CJK_100M:
				bTooLarge = true;
				goto default;
			default:
				if (i < 10)
				{
					cjks.Add(cJKNumberType);
				}
				else
				{
					bTooLarge = true;
				}
				continue;
			case CJKNumberType.CJK_NOTNUMBER:
				break;
			}
			break;
		}
		return i;
	}
}
