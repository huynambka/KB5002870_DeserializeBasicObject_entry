using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal abstract class DateExtractorRule
{
	internal List<DateExtractorTokenFlag> m_dwFlags;

	internal static readonly DateExtractorRule[] rules = new DateExtractorRule[19]
	{
		new BigNumberRule(),
		new YearSeasonRule(new DateExtractorTokenFlag[2]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_SEASON
		}, 0, 1),
		new YearSeasonRule(new DateExtractorTokenFlag[2]
		{
			DateExtractorTokenFlag.TOKEN_SEASON,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 1, 0),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_TIME,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 3, 0, 1),
		new YearMonthDayRule(new DateExtractorTokenFlag[3]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 2, 0, 1),
		new YearMonthDayRule(new DateExtractorTokenFlag[3]
		{
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 2, 1, 0),
		new YearMonthDayRule(new DateExtractorTokenFlag[3]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY
		}, 0, 1, 2),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 3, 0, 2),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 3, 2, 1),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_DAY
		}, 0, 1, 3),
		new YearMonthDayRule(new DateExtractorTokenFlag[5]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 4, 2, 3),
		new YearMonthDayRule(new DateExtractorTokenFlag[5]
		{
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 4, 3, 2),
		new YearMonthDayRule(new DateExtractorTokenFlag[5]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_DAY
		}, 0, 3, 4),
		new YearMonthDayRule(new DateExtractorTokenFlag[2]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH
		}, 0, 1, -1),
		new YearMonthDayRule(new DateExtractorTokenFlag[2]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 1, 0, -1),
		new YearMonthDayRule(new DateExtractorTokenFlag[3]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 2, 1, -1),
		new YearMonthDayRule(new DateExtractorTokenFlag[3]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_MONTH
		}, 0, 2, -1),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR
		}, 3, 2, -1),
		new YearMonthDayRule(new DateExtractorTokenFlag[4]
		{
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH,
			DateExtractorTokenFlag.TOKEN_YEAR,
			DateExtractorTokenFlag.TOKEN_MONTH
		}, 2, 3, -1)
	};

	private static bool CheckFlag(DateExtractorTokenFlag dwSrc, DateExtractorTokenFlag dwFlag)
	{
		dwSrc &= dwFlag;
		return dwSrc == dwFlag;
	}

	private static bool FindLineBreak(string str, int offset, int len)
	{
		for (int i = offset; i < len + offset; i++)
		{
			if (str[i] == '\n' || str[i] == '\r' || str[i] == '\t')
			{
				return true;
			}
		}
		return false;
	}

	internal DateExtractorRule(DateExtractorTokenFlag[] rgFlags)
	{
		m_dwFlags = new List<DateExtractorTokenFlag>(rgFlags);
	}

	internal int BasicMatch(string str, List<DateExtractorToken> tokens, int nStart, int nEnd, ref DateExtractorRuleMatchInfo info)
	{
		if (nStart + m_dwFlags.Count <= nEnd)
		{
			if (!CheckAllFlags(tokens, nStart) || CheckNewLine(str, tokens, nStart))
			{
				return 0;
			}
			info = new DateExtractorRuleMatchInfo();
			SetMatchInfo(tokens, nStart, info);
			return m_dwFlags.Count;
		}
		return 0;
	}

	internal abstract int Match(string str, List<DateExtractorToken> tokens, int nStart, int nEnd, ref DateExtractorRuleMatchInfo info);

	internal void SetMatchInfo(List<DateExtractorToken> tokens, int nStart, DateExtractorRuleMatchInfo pInfo)
	{
		pInfo.rule = this;
		pInfo.tokenid = nStart;
		for (int i = 0; i < m_dwFlags.Count; i++)
		{
			pInfo.Tokens.Add(tokens[nStart + i]);
		}
	}

	internal bool CheckNewLine(string str, List<DateExtractorToken> tokens, int nstart)
	{
		for (int i = 0; i + 1 < m_dwFlags.Count; i++)
		{
			int num = tokens[nstart + i].offset + tokens[nstart + i].len;
			int len = tokens[nstart + i + 1].offset - num;
			if (FindLineBreak(str, num, len))
			{
				return true;
			}
		}
		return false;
	}

	internal bool CheckAllFlags(List<DateExtractorToken> tokens, int nstart)
	{
		bool result = true;
		if (nstart + m_dwFlags.Count > tokens.Count)
		{
			return false;
		}
		for (int i = 0; i < m_dwFlags.Count; i++)
		{
			DateExtractorTokenFlag dwFlag = m_dwFlags[i];
			if (!CheckFlag(tokens[nstart + i].flag, dwFlag))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private static bool IsValidDate(ExtractedDate d)
	{
		if (d.month <= 0 || d.day <= 0)
		{
			return false;
		}
		switch (d.month)
		{
		case 1:
		case 3:
		case 5:
		case 7:
		case 8:
		case 10:
		case 12:
			return d.day <= 31;
		case 4:
		case 6:
		case 9:
		case 11:
			return d.day <= 30;
		default:
			return false;
		case 2:
			if (d.year % 4 == 0 && (d.year % 100 != 0 || d.year % 400 == 0))
			{
				return d.day <= 29;
			}
			return d.day <= 28;
		}
	}

	internal static bool CheckMatchResult(DateExtractorRuleMatchInfo pInfo, ExtractedDate d, int offset, int len)
	{
		if (IsValidDate(d))
		{
			pInfo.result.time = d;
			pInfo.result.matched = true;
			pInfo.result.offset = offset;
			pInfo.result.len = len;
			return true;
		}
		return false;
	}

	internal virtual int GetYear()
	{
		return -1;
	}

	internal virtual int GetMonth()
	{
		return -1;
	}

	internal virtual int GetDay()
	{
		return -1;
	}
}
