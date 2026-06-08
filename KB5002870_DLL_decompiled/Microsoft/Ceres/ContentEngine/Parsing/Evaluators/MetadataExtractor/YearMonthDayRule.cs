using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class YearMonthDayRule : DateExtractorRule
{
	private int m_nYear;

	private int m_nMonth;

	private int m_nDay;

	internal override int GetYear()
	{
		return m_nYear;
	}

	internal override int GetMonth()
	{
		return m_nMonth;
	}

	internal override int GetDay()
	{
		return m_nDay;
	}

	internal YearMonthDayRule(DateExtractorTokenFlag[] rgFlags, int nYear, int nMonth, int nDay)
		: base(rgFlags)
	{
		m_nYear = nYear;
		m_nMonth = nMonth;
		m_nDay = nDay;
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
		if (m_nMonth != -1)
		{
			d.month = (short)tokens[nStart + m_nMonth].value;
		}
		else
		{
			d.month = 1;
		}
		if (m_nDay != -1)
		{
			d.day = (short)tokens[nStart + m_nDay].value;
		}
		else
		{
			d.day = 1;
		}
		int offset = tokens[nStart].offset;
		int len = tokens[nStart + m_dwFlags.Count - 1].offset + tokens[nStart + m_dwFlags.Count - 1].len - offset;
		if (DateExtractorRule.CheckMatchResult(info, d, offset, len))
		{
			return num;
		}
		return 0;
	}
}
