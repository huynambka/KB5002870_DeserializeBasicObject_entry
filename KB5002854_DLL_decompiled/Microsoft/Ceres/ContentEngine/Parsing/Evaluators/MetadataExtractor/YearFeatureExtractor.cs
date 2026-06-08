using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class YearFeatureExtractor : ResultFeatureExtractor
{
	protected ExtractedDate m_Today;

	internal YearFeatureExtractor()
	{
		DateTime now = DateTime.Now;
		m_Today.day = (short)now.Day;
		m_Today.month = (short)now.Month;
		m_Today.year = (short)now.Year;
	}

	internal override void CalcFeaturesSingle(List<DateExtractorRuleMatchInfo> infos, List<DateExtractorToken> tokens, int index, string text, List<int> linepos)
	{
		List<DateExtractorTokenFlag> dwFlags = infos[index].rule.m_dwFlags;
		int year = infos[index].rule.GetYear();
		int month = infos[index].rule.GetMonth();
		int day = infos[index].rule.GetDay();
		if (year != -1)
		{
			CheckYear(infos[index].Features, infos[index].Tokens[year]);
		}
		else if (infos[index].Tokens.Count == 1)
		{
			int year2 = infos[index].result.time.year;
			infos[index].Features.Add(new DateExtractorFeature(1001, 1));
			if (year2 >= 1900 && year2 <= 2100)
			{
				infos[index].Features.Add(new DateExtractorFeature(1003, 1));
			}
			int value = m_Today.year - year2;
			infos[index].Features.Add(new DateExtractorFeature(1005, value));
		}
		if (month != -1)
		{
			CheckMonth(infos[index].Features, infos[index].Tokens[month]);
		}
		if (day != -1)
		{
			CheckDay(infos[index].Features, infos[index].Tokens[day]);
		}
		CheckRuleType(infos[index].Features, dwFlags);
	}

	private static void CheckRuleType(List<DateExtractorFeature> features, List<DateExtractorTokenFlag> flags)
	{
		switch (flags.Count)
		{
		case 2:
			CheckRuleFor2Tokens(features, flags);
			break;
		case 3:
			CheckRuleFor3Tokens(features, flags);
			break;
		case 4:
			CheckRuleFor4Tokens(features, flags);
			break;
		case 5:
			CheckRuleFor5Tokens(features, flags);
			break;
		}
	}

	private static void CheckRuleFor5Tokens(List<DateExtractorFeature> features, List<DateExtractorTokenFlag> flags)
	{
		if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_DAY && flags[3] == DateExtractorTokenFlag.TOKEN_MONTH && flags[4] == DateExtractorTokenFlag.TOKEN_DAY)
		{
			features.Add(new DateExtractorFeature(1331, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_DAY && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_DAY && flags[3] == DateExtractorTokenFlag.TOKEN_MONTH && flags[4] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1333, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_DAY && flags[2] == DateExtractorTokenFlag.TOKEN_MONTH && flags[3] == DateExtractorTokenFlag.TOKEN_DAY && flags[4] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1332, 1));
		}
	}

	private static void CheckRuleFor4Tokens(List<DateExtractorFeature> features, List<DateExtractorTokenFlag> flags)
	{
		if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_DAY && flags[3] == DateExtractorTokenFlag.TOKEN_DAY)
		{
			features.Add(new DateExtractorFeature(1321, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_DAY && flags[1] == DateExtractorTokenFlag.TOKEN_DAY && flags[2] == DateExtractorTokenFlag.TOKEN_MONTH && flags[3] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1323, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_DAY && flags[2] == DateExtractorTokenFlag.TOKEN_DAY && flags[3] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1322, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_YEAR && flags[3] == DateExtractorTokenFlag.TOKEN_MONTH)
		{
			features.Add(new DateExtractorFeature(1305, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_YEAR && flags[2] == DateExtractorTokenFlag.TOKEN_MONTH && flags[3] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1306, 1));
		}
	}

	private static void CheckRuleFor3Tokens(List<DateExtractorFeature> features, List<DateExtractorTokenFlag> flags)
	{
		if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_DAY)
		{
			features.Add(new DateExtractorFeature(1311, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_DAY && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1313, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_DAY && flags[2] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1312, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_MONTH)
		{
			features.Add(new DateExtractorFeature(1303, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH && flags[2] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1304, 1));
		}
	}

	private static void CheckRuleFor2Tokens(List<DateExtractorFeature> features, List<DateExtractorTokenFlag> flags)
	{
		if (flags[0] == DateExtractorTokenFlag.TOKEN_YEAR && flags[1] == DateExtractorTokenFlag.TOKEN_MONTH)
		{
			features.Add(new DateExtractorFeature(1301, 1));
		}
		else if (flags[0] == DateExtractorTokenFlag.TOKEN_MONTH && flags[1] == DateExtractorTokenFlag.TOKEN_YEAR)
		{
			features.Add(new DateExtractorFeature(1302, 1));
		}
	}

	private void CheckYear(List<DateExtractorFeature> features, DateExtractorToken token)
	{
		int num = Helper.YearFrom2Digit(token.value);
		if ((token.flag & DateExtractorTokenFlag.TOKEN_DIGIT4) != DateExtractorTokenFlag.TOKEN_NONE)
		{
			features.Add(new DateExtractorFeature(1001, 1));
			if (num >= 1900 && num <= 2100)
			{
				features.Add(new DateExtractorFeature(1003, 1));
			}
		}
		if ((token.flag & DateExtractorTokenFlag.TOKEN_DIGIT2) != DateExtractorTokenFlag.TOKEN_NONE)
		{
			features.Add(new DateExtractorFeature(1002, 1));
			if (num >= 1990 && num <= 2010)
			{
				features.Add(new DateExtractorFeature(1004, 1));
			}
		}
		int value = m_Today.year - num;
		features.Add(new DateExtractorFeature(1005, value));
	}

	private static void CheckMonth(List<DateExtractorFeature> features, DateExtractorToken token)
	{
		if ((token.flag & DateExtractorTokenFlag.TOKEN_MONTHNAME_LONG) != DateExtractorTokenFlag.TOKEN_NONE)
		{
			features.Add(new DateExtractorFeature(1101, 1));
		}
		if ((token.flag & DateExtractorTokenFlag.TOKEN_MONTHNAME_SHORT) != DateExtractorTokenFlag.TOKEN_NONE)
		{
			features.Add(new DateExtractorFeature(1102, 1));
		}
	}

	private static void CheckDay(List<DateExtractorFeature> features, DateExtractorToken token)
	{
		if ((token.flag & DateExtractorTokenFlag.TOKEN_DAYNAME) != DateExtractorTokenFlag.TOKEN_NONE)
		{
			features.Add(new DateExtractorFeature(1201, 1));
		}
	}
}
