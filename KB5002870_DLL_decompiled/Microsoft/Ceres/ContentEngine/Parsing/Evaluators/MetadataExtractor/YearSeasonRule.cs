using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class YearSeasonRule : DateExtractorRule
{
	protected int m_nYear;

	protected int m_nSeason;

	internal override int GetYear()
	{
		return m_nYear;
	}

	internal YearSeasonRule(DateExtractorTokenFlag[] rgFlags, int nYear, int nSeason)
		: base(rgFlags)
	{
		m_nYear = nYear;
		m_nSeason = nSeason;
	}

	internal override int Match(string str, List<DateExtractorToken> tokens, int nStart, int nEnd, ref DateExtractorRuleMatchInfo info)
	{
		int num = BasicMatch(str, tokens, nStart, nEnd, ref info);
		if (num == 0)
		{
			return 0;
		}
		ExtractedDate d = default(ExtractedDate);
		if (m_nYear != -1)
		{
			d.year = (short)Helper.YearFrom2Digit(tokens[nStart + m_nYear].value);
		}
		else
		{
			d.year = 0;
		}
		d.month = 0;
		d.day = 0;
		SeasonToDayAndMonth(tokens[nStart + m_nSeason].value, ref d);
		int offset = tokens[nStart].offset;
		int len = tokens[nStart + m_dwFlags.Count - 1].offset + tokens[nStart + m_dwFlags.Count - 1].len - offset;
		if (DateExtractorRule.CheckMatchResult(info, d, offset, len))
		{
			return num;
		}
		return 0;
	}

	private static void SeasonToDayAndMonth(int season, ref ExtractedDate d)
	{
		switch (season)
		{
		case 0:
			d.month = 5;
			d.day = 31;
			break;
		case 1:
			d.month = 8;
			d.day = 31;
			break;
		case 2:
			d.month = 11;
			d.day = 30;
			break;
		case 3:
			d.month = 12;
			d.day = 31;
			break;
		default:
			d.day = 0;
			d.month = 0;
			break;
		}
	}
}
