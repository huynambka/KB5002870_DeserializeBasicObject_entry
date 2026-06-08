using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal struct DateTokenItem
{
	internal string str;

	internal DateExtractorTokenFlag type;

	internal int value;

	internal static DateTokenItem[] items = new DateTokenItem[83]
	{
		new DateTokenItem("0", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("1", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("2", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("3", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("4", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("5", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("6", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("7", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("8", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("9", DateExtractorTokenFlag.TOKEN_BIGNUMBER, 0),
		new DateTokenItem("1st", (DateExtractorTokenFlag)513, 1),
		new DateTokenItem("2nd", (DateExtractorTokenFlag)513, 2),
		new DateTokenItem("3rd", (DateExtractorTokenFlag)513, 3),
		new DateTokenItem("4th", (DateExtractorTokenFlag)513, 4),
		new DateTokenItem("5th", (DateExtractorTokenFlag)513, 5),
		new DateTokenItem("6th", (DateExtractorTokenFlag)513, 6),
		new DateTokenItem("7th", (DateExtractorTokenFlag)513, 7),
		new DateTokenItem("8th", (DateExtractorTokenFlag)513, 8),
		new DateTokenItem("9th", (DateExtractorTokenFlag)513, 9),
		new DateTokenItem("10th", (DateExtractorTokenFlag)513, 10),
		new DateTokenItem("11th", (DateExtractorTokenFlag)513, 11),
		new DateTokenItem("12th", (DateExtractorTokenFlag)513, 12),
		new DateTokenItem("13th", (DateExtractorTokenFlag)513, 13),
		new DateTokenItem("14th", (DateExtractorTokenFlag)513, 14),
		new DateTokenItem("15th", (DateExtractorTokenFlag)513, 15),
		new DateTokenItem("16th", (DateExtractorTokenFlag)513, 16),
		new DateTokenItem("17th", (DateExtractorTokenFlag)513, 17),
		new DateTokenItem("18th", (DateExtractorTokenFlag)513, 18),
		new DateTokenItem("19th", (DateExtractorTokenFlag)513, 19),
		new DateTokenItem("20th", (DateExtractorTokenFlag)513, 20),
		new DateTokenItem("21st", (DateExtractorTokenFlag)513, 21),
		new DateTokenItem("22nd", (DateExtractorTokenFlag)513, 22),
		new DateTokenItem("23rd", (DateExtractorTokenFlag)513, 23),
		new DateTokenItem("24th", (DateExtractorTokenFlag)513, 24),
		new DateTokenItem("25th", (DateExtractorTokenFlag)513, 25),
		new DateTokenItem("26th", (DateExtractorTokenFlag)513, 26),
		new DateTokenItem("27th", (DateExtractorTokenFlag)513, 27),
		new DateTokenItem("28th", (DateExtractorTokenFlag)513, 28),
		new DateTokenItem("29th", (DateExtractorTokenFlag)513, 29),
		new DateTokenItem("30th", (DateExtractorTokenFlag)513, 30),
		new DateTokenItem("31st", (DateExtractorTokenFlag)513, 31),
		new DateTokenItem("Spring", DateExtractorTokenFlag.TOKEN_SEASON, 0),
		new DateTokenItem("Summer", DateExtractorTokenFlag.TOKEN_SEASON, 1),
		new DateTokenItem("Fall", DateExtractorTokenFlag.TOKEN_SEASON, 2),
		new DateTokenItem("Winter", DateExtractorTokenFlag.TOKEN_SEASON, 3),
		new DateTokenItem("Q1", DateExtractorTokenFlag.TOKEN_QUATER, 1),
		new DateTokenItem("Q2", DateExtractorTokenFlag.TOKEN_QUATER, 2),
		new DateTokenItem("Q3", DateExtractorTokenFlag.TOKEN_QUATER, 3),
		new DateTokenItem("Q4", DateExtractorTokenFlag.TOKEN_QUATER, 4),
		new DateTokenItem("年", DateExtractorTokenFlag.TOKEN_CJK_YEAR, 0),
		new DateTokenItem("月", DateExtractorTokenFlag.TOKEN_CJK_MONTH, 0),
		new DateTokenItem("日", DateExtractorTokenFlag.TOKEN_CJK_DAY, 0),
		new DateTokenItem("平成", DateExtractorTokenFlag.TOKEN_CJK_YEARPREFIX, 1988),
		new DateTokenItem("昭和", DateExtractorTokenFlag.TOKEN_CJK_YEARPREFIX, 1925),
		new DateTokenItem("零", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("一", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("两", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("二", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("三", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("四", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("五", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("六", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("七", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("八", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("九", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("〇", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("十", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("百", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("千", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("万", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("亿", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("廿", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("卅", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("０", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("１", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("２", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("３", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("４", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("５", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("６", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("７", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("８", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0),
		new DateTokenItem("９", DateExtractorTokenFlag.TOKEN_CJKNUMBER, 0)
	};

	internal DateTokenItem(string s, DateExtractorTokenFlag t, int v)
	{
		str = s.ToLower();
		type = t;
		value = v;
	}

	internal static DateTokenItem[] GetMonthName(CultureInfo c, CultureInfo en)
	{
		List<DateTokenItem> list = new List<DateTokenItem>();
		for (int i = 1; i <= 12; i++)
		{
			string text = c.TextInfo.ToLower(c.DateTimeFormat.GetAbbreviatedMonthName(i));
			string text2 = en.TextInfo.ToLower(en.DateTimeFormat.GetAbbreviatedMonthName(i));
			string text3 = c.TextInfo.ToLower(c.DateTimeFormat.GetMonthName(i));
			string text4 = en.TextInfo.ToLower(en.DateTimeFormat.GetMonthName(i));
			string text5 = text + ".";
			string text6 = text2 + ".";
			if (text3 == text4)
			{
				text3 = null;
			}
			if (text == text2)
			{
				text = null;
			}
			if (text5 == text6)
			{
				text5 = null;
			}
			if (text == text3)
			{
				text = null;
				text5 = null;
			}
			if (text3 != null)
			{
				list.Add(new DateTokenItem(text3, (DateExtractorTokenFlag)130, i));
			}
			if (text4 != null)
			{
				list.Add(new DateTokenItem(text4, (DateExtractorTokenFlag)130, i));
			}
			if (text != null)
			{
				list.Add(new DateTokenItem(text, (DateExtractorTokenFlag)258, i));
			}
			if (text2 != null)
			{
				list.Add(new DateTokenItem(text2, (DateExtractorTokenFlag)258, i));
			}
			if (text5 != null)
			{
				list.Add(new DateTokenItem(text5, (DateExtractorTokenFlag)258, i));
			}
			if (text6 != null)
			{
				list.Add(new DateTokenItem(text6, (DateExtractorTokenFlag)258, i));
			}
		}
		return list.ToArray();
	}
}
