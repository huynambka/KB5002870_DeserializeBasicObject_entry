using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSchedule
{
	internal enum RecurToken
	{
		Every,
		Hourly,
		Daily,
		Weekly,
		Monthly,
		Yearly,
		At,
		And,
		Between,
		Minutes,
		Seconds,
		Hours,
		Jan,
		Feb,
		Mar,
		Apr,
		May,
		Jun,
		Jul,
		Aug,
		Sep,
		Oct,
		Nov,
		Dec,
		Sun,
		Mon,
		Tue,
		Wed,
		Thu,
		Fri,
		Sat,
		First,
		Second,
		Third,
		Fourth,
		Last,
		Number,
		EndOfFile,
		Unknown
	}

	internal struct TokenMapEntry
	{
		public RecurToken token;

		public string strToken;

		public TokenMapEntry(RecurToken tokenIn, string strTokenIn)
		{
			token = tokenIn;
			strToken = strTokenIn;
		}
	}

	private class RecurLexer
	{
		private int m_iToken;

		private string[] m_arrstrToken;

		public string CurrentTokenValue
		{
			get
			{
				if (m_iToken >= 0 && m_iToken < m_arrstrToken.Length)
				{
					return m_arrstrToken[m_iToken];
				}
				return null;
			}
		}

		public RecurLexer(string strRecur)
		{
			m_iToken = -1;
			m_arrstrToken = strRecur.Split(' ', '\t');
		}

		public RecurToken NextToken()
		{
			return NextToken(out m_iToken);
		}

		private RecurToken NextToken(out int tokenIndex)
		{
			tokenIndex = m_iToken + 1;
			while (true)
			{
				if (tokenIndex >= m_arrstrToken.Length)
				{
					return RecurToken.EndOfFile;
				}
				if (m_arrstrToken[tokenIndex].Length != 0)
				{
					break;
				}
				tokenIndex++;
			}
			if (char.IsDigit(m_arrstrToken[tokenIndex][0]))
			{
				return RecurToken.Number;
			}
			for (int i = 0; i < s_arrTokenMap.Length; i++)
			{
				if (m_arrstrToken[tokenIndex].Equals(s_arrTokenMap[i].strToken, StringComparison.InvariantCultureIgnoreCase))
				{
					return s_arrTokenMap[i].token;
				}
			}
			return RecurToken.Unknown;
		}

		public RecurToken PeekToken()
		{
			int tokenIndex;
			return NextToken(out tokenIndex);
		}
	}

	public const string Empty = "off";

	internal const string Off = "off";

	protected internal const int DummyYear = 2004;

	private bool m_bWasFixed;

	internal static TokenMapEntry[] s_arrTokenMap = new TokenMapEntry[43]
	{
		new TokenMapEntry(RecurToken.Every, "every"),
		new TokenMapEntry(RecurToken.Hourly, "hourly"),
		new TokenMapEntry(RecurToken.Daily, "daily"),
		new TokenMapEntry(RecurToken.Weekly, "weekly"),
		new TokenMapEntry(RecurToken.Monthly, "monthly"),
		new TokenMapEntry(RecurToken.Yearly, "yearly"),
		new TokenMapEntry(RecurToken.At, "at"),
		new TokenMapEntry(RecurToken.And, "and"),
		new TokenMapEntry(RecurToken.Between, "between"),
		new TokenMapEntry(RecurToken.Minutes, "minutes"),
		new TokenMapEntry(RecurToken.Seconds, "seconds"),
		new TokenMapEntry(RecurToken.Hours, "hours"),
		new TokenMapEntry(RecurToken.Sun, "sun"),
		new TokenMapEntry(RecurToken.Mon, "mon"),
		new TokenMapEntry(RecurToken.Tue, "tue"),
		new TokenMapEntry(RecurToken.Wed, "wed"),
		new TokenMapEntry(RecurToken.Thu, "thu"),
		new TokenMapEntry(RecurToken.Fri, "fri"),
		new TokenMapEntry(RecurToken.Sat, "sat"),
		new TokenMapEntry(RecurToken.Sun, "su"),
		new TokenMapEntry(RecurToken.Mon, "mo"),
		new TokenMapEntry(RecurToken.Tue, "tu"),
		new TokenMapEntry(RecurToken.Wed, "we"),
		new TokenMapEntry(RecurToken.Thu, "th"),
		new TokenMapEntry(RecurToken.Fri, "fr"),
		new TokenMapEntry(RecurToken.Sat, "sa"),
		new TokenMapEntry(RecurToken.Jan, "jan"),
		new TokenMapEntry(RecurToken.Feb, "feb"),
		new TokenMapEntry(RecurToken.Mar, "mar"),
		new TokenMapEntry(RecurToken.Apr, "apr"),
		new TokenMapEntry(RecurToken.May, "may"),
		new TokenMapEntry(RecurToken.Jun, "jun"),
		new TokenMapEntry(RecurToken.Jul, "jul"),
		new TokenMapEntry(RecurToken.Aug, "aug"),
		new TokenMapEntry(RecurToken.Sep, "sep"),
		new TokenMapEntry(RecurToken.Oct, "oct"),
		new TokenMapEntry(RecurToken.Nov, "nov"),
		new TokenMapEntry(RecurToken.Dec, "dec"),
		new TokenMapEntry(RecurToken.First, "first"),
		new TokenMapEntry(RecurToken.Second, "second"),
		new TokenMapEntry(RecurToken.Third, "third"),
		new TokenMapEntry(RecurToken.Fourth, "fourth"),
		new TokenMapEntry(RecurToken.Last, "last")
	};

	private static int[] s_arrDaysInMonth = new int[12]
	{
		31, 28, 31, 30, 31, 30, 31, 31, 30, 31,
		30, 31
	};

	public virtual string Description => string.Empty;

	protected internal bool WasFixed
	{
		get
		{
			return m_bWasFixed;
		}
		set
		{
			m_bWasFixed = value;
		}
	}

	protected internal SPSchedule()
	{
	}

	public static SPSchedule FromString(string recurrenceValue)
	{
		return FromString(recurrenceValue, throwException: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object schedule)
	{
		if (schedule is SPSchedule sPSchedule)
		{
			return SPUtilityInternal.StsCompareStrings(ToString(), sPSchedule.ToString());
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return ToString()?.GetHashCode() ?? 0;
	}

	public virtual DateTime NextOccurrence(DateTime dt)
	{
		throw new NotImplementedException();
	}

	internal static SPSchedule FromString(string recurrenceValue, bool throwException)
	{
		if (recurrenceValue == null)
		{
			return null;
		}
		SPSchedule sPSchedule = ParseRecur(recurrenceValue);
		if (sPSchedule == null)
		{
			if (throwException)
			{
				throw new SPException(SPResource.GetString("ScheduleInvalid", recurrenceValue));
			}
			return null;
		}
		return sPSchedule;
	}

	private static SPSchedule ParseRecur(string strRecur)
	{
		SPSchedule sPSchedule = null;
		RecurLexer recurLexer = new RecurLexer(strRecur);
		DateTime dtTime = default(DateTime);
		DateTime dtTime2 = default(DateTime);
		switch (recurLexer.NextToken())
		{
		default:
			return null;
		case RecurToken.Every:
		{
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) != RecurToken.Number)
			{
				return null;
			}
			int lNumber = (int)uint.Parse(recurLexer.CurrentTokenValue, CultureInfo.InvariantCulture);
			if (lNumber < 1 || lNumber > 59)
			{
				return null;
			}
			if ((recurToken = recurLexer.NextToken()) == RecurToken.Minutes)
			{
				SPMinuteSchedule sPMinuteSchedule = new SPMinuteSchedule();
				sPMinuteSchedule.Interval = lNumber;
				sPSchedule = sPMinuteSchedule;
				switch (recurLexer.NextToken())
				{
				default:
					return null;
				case RecurToken.EndOfFile:
					sPMinuteSchedule.WasFixed = true;
					break;
				case RecurToken.At:
					if (!ParseMinuteOrSecond(recurLexer, out lNumber))
					{
						return null;
					}
					sPMinuteSchedule.BeginSecond = lNumber;
					sPMinuteSchedule.EndSecond = lNumber;
					sPMinuteSchedule.WasFixed = true;
					break;
				case RecurToken.Between:
					if (!ParseMinuteOrSecond(recurLexer, out lNumber))
					{
						return null;
					}
					sPMinuteSchedule.BeginSecond = lNumber;
					if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
					{
						return null;
					}
					if (!ParseMinuteOrSecond(recurLexer, out lNumber))
					{
						return null;
					}
					sPMinuteSchedule.EndSecond = lNumber;
					sPMinuteSchedule.WasFixed = false;
					break;
				}
				break;
			}
			switch (recurToken)
			{
			case RecurToken.Seconds:
			{
				SPSecondSchedule sPSecondSchedule = new SPSecondSchedule();
				sPSecondSchedule.Interval = lNumber;
				sPSchedule = sPSecondSchedule;
				break;
			}
			case RecurToken.Hours:
			{
				SPMultiHourlySchedule sPMultiHourlySchedule = new SPMultiHourlySchedule();
				sPMultiHourlySchedule.Interval = lNumber;
				sPSchedule = sPMultiHourlySchedule;
				recurToken = recurLexer.NextToken();
				if (recurToken != RecurToken.EndOfFile)
				{
					return null;
				}
				break;
			}
			default:
				return null;
			}
			break;
		}
		case RecurToken.Hourly:
		{
			SPHourlySchedule sPHourlySchedule = new SPHourlySchedule();
			sPSchedule = sPHourlySchedule;
			int lNumber;
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) == RecurToken.At)
			{
				if (!ParseMinuteOrSecond(recurLexer, out lNumber))
				{
					return null;
				}
				sPHourlySchedule.BeginMinute = lNumber;
				sPHourlySchedule.EndMinute = lNumber;
				sPHourlySchedule.WasFixed = true;
				break;
			}
			if (recurToken == RecurToken.Between)
			{
				if (!ParseMinuteOrSecond(recurLexer, out lNumber))
				{
					return null;
				}
				sPHourlySchedule.BeginMinute = lNumber;
				if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
				{
					return null;
				}
				if (!ParseMinuteOrSecond(recurLexer, out lNumber))
				{
					return null;
				}
				sPHourlySchedule.EndMinute = lNumber;
				sPHourlySchedule.WasFixed = false;
				break;
			}
			return null;
		}
		case RecurToken.Daily:
		{
			SPDailySchedule sPDailySchedule = new SPDailySchedule();
			sPSchedule = sPDailySchedule;
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) == RecurToken.At)
			{
				if (!ParseTime(recurLexer, 1, 1, ref dtTime))
				{
					return null;
				}
				SetDailyScheduleFromTimes(dtTime, dtTime, sPDailySchedule);
				sPDailySchedule.WasFixed = true;
				break;
			}
			if (recurToken == RecurToken.Between)
			{
				if (!ParseTime(recurLexer, 1, 1, ref dtTime))
				{
					return null;
				}
				if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
				{
					return null;
				}
				if (!ParseTime(recurLexer, 1, 1, ref dtTime2))
				{
					return null;
				}
				SetDailyScheduleFromTimes(dtTime, dtTime2, sPDailySchedule);
				sPDailySchedule.WasFixed = false;
				break;
			}
			return null;
		}
		case RecurToken.Weekly:
		{
			SPWeeklySchedule sPWeeklySchedule = new SPWeeklySchedule();
			sPSchedule = sPWeeklySchedule;
			DayOfWeek wday;
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) == RecurToken.At)
			{
				if (!ParseWeekly(recurLexer, out wday, ref dtTime))
				{
					return null;
				}
				SetWeeklyScheduleFromTimes(wday, dtTime, wday, dtTime, sPWeeklySchedule);
				sPWeeklySchedule.WasFixed = true;
				break;
			}
			if (recurToken == RecurToken.Between)
			{
				if (!ParseWeekly(recurLexer, out wday, ref dtTime))
				{
					return null;
				}
				if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
				{
					return null;
				}
				if (!ParseWeekly(recurLexer, out var wday2, ref dtTime2))
				{
					return null;
				}
				SetWeeklyScheduleFromTimes(wday, dtTime, wday2, dtTime2, sPWeeklySchedule);
				sPWeeklySchedule.WasFixed = false;
				break;
			}
			return null;
		}
		case RecurToken.Monthly:
		{
			bool flag;
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) == RecurToken.At)
			{
				flag = true;
			}
			else
			{
				if (recurToken != RecurToken.Between)
				{
					return null;
				}
				flag = false;
			}
			if (recurLexer.PeekToken() == RecurToken.Number)
			{
				sPSchedule = new SPMonthlySchedule();
				if (!ParseMonthly(recurLexer, 1, ref dtTime))
				{
					return null;
				}
				if (flag)
				{
					dtTime2 = dtTime;
				}
				else
				{
					if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
					{
						return null;
					}
					if (!ParseMonthly(recurLexer, 1, ref dtTime2))
					{
						return null;
					}
				}
				SetMonthlyScheduleFromTimes(dtTime, dtTime2, sPSchedule as SPMonthlySchedule);
			}
			else
			{
				sPSchedule = new SPMonthlyByDaySchedule();
				if (!ParseMonthlyByDay(recurLexer, out var weekOfMonth, out var dayOfWeek, ref dtTime))
				{
					return null;
				}
				if (!flag)
				{
					throw new InvalidOperationException();
				}
				SetMonthlyByDayScheduleFromTimes(weekOfMonth, dayOfWeek, dtTime, sPSchedule as SPMonthlyByDaySchedule);
			}
			sPSchedule.WasFixed = flag;
			break;
		}
		case RecurToken.Yearly:
		{
			SPYearlySchedule sPYearlySchedule = new SPYearlySchedule();
			sPSchedule = sPYearlySchedule;
			RecurToken recurToken;
			if ((recurToken = recurLexer.NextToken()) == RecurToken.At)
			{
				if (!ParseYearly(recurLexer, ref dtTime))
				{
					return null;
				}
				SetYearlyScheduleFromTimes(dtTime, dtTime, sPYearlySchedule);
				sPYearlySchedule.WasFixed = true;
				break;
			}
			if (recurToken == RecurToken.Between)
			{
				if (!ParseYearly(recurLexer, ref dtTime))
				{
					return null;
				}
				if ((recurToken = recurLexer.NextToken()) != RecurToken.And)
				{
					return null;
				}
				if (!ParseYearly(recurLexer, ref dtTime2))
				{
					return null;
				}
				SetYearlyScheduleFromTimes(dtTime, dtTime2, sPYearlySchedule);
				sPYearlySchedule.WasFixed = false;
				break;
			}
			return null;
		}
		}
		return sPSchedule;
	}

	private static bool ParseMinuteOrSecond(RecurLexer lex, out int lNumber)
	{
		lNumber = 0;
		RecurToken recurToken = lex.NextToken();
		if (recurToken != RecurToken.Number)
		{
			return false;
		}
		lNumber = (int)uint.Parse(lex.CurrentTokenValue, CultureInfo.InvariantCulture);
		if (lNumber < 0 || lNumber > 59)
		{
			return false;
		}
		return true;
	}

	private static bool ParseTime(RecurLexer lex, int lMonth, int lDay, ref DateTime dtTime)
	{
		RecurToken recurToken = lex.NextToken();
		if (recurToken != RecurToken.Number)
		{
			return false;
		}
		string[] array = lex.CurrentTokenValue.Split(':');
		if (array.Length < 2)
		{
			return false;
		}
		int num = (int)uint.Parse(array[0], CultureInfo.InvariantCulture);
		if (num < 0 || num > 23)
		{
			return false;
		}
		int num2 = (int)uint.Parse(array[1], CultureInfo.InvariantCulture);
		if (num2 < 0 || num2 > 59)
		{
			return false;
		}
		if (array.Length > 3)
		{
			return false;
		}
		int num3 = 0;
		if (array.Length == 3)
		{
			num3 = (int)uint.Parse(array[2], CultureInfo.InvariantCulture);
			if (num3 < 0 || num3 > 59)
			{
				return false;
			}
		}
		dtTime = new DateTime(2004, lMonth, lDay, num, num2, num3);
		return true;
	}

	private static bool ParseWeekly(RecurLexer lex, out DayOfWeek wday, ref DateTime dtTime)
	{
		wday = DayOfWeek.Sunday;
		RecurToken recurToken = lex.NextToken();
		if (recurToken < RecurToken.Sun || recurToken > RecurToken.Sat)
		{
			return false;
		}
		wday = (DayOfWeek)(recurToken - 24);
		return ParseTime(lex, 1, 1, ref dtTime);
	}

	private static bool ParseMonthly(RecurLexer lex, int lMonth, ref DateTime dtTime)
	{
		RecurToken recurToken = lex.NextToken();
		if (recurToken != RecurToken.Number)
		{
			return false;
		}
		int num = (int)uint.Parse(lex.CurrentTokenValue, CultureInfo.InvariantCulture);
		if (num < 1 || num > 31)
		{
			return false;
		}
		return ParseTime(lex, lMonth, num, ref dtTime);
	}

	private static bool ParseMonthlyByDay(RecurLexer lex, out WeekOfMonth weekOfMonth, out DayOfWeek dayOfWeek, ref DateTime dtTime)
	{
		weekOfMonth = WeekOfMonth.First;
		dayOfWeek = DayOfWeek.Sunday;
		RecurToken recurToken = lex.NextToken();
		if (recurToken < RecurToken.First || recurToken > RecurToken.Last)
		{
			return false;
		}
		weekOfMonth = (WeekOfMonth)(recurToken - 31);
		recurToken = lex.NextToken();
		if (recurToken < RecurToken.Sun || recurToken > RecurToken.Sat)
		{
			return false;
		}
		dayOfWeek = (DayOfWeek)(recurToken - 24);
		return ParseTime(lex, 1, 1, ref dtTime);
	}

	private static bool ParseYearly(RecurLexer lex, ref DateTime dtTime)
	{
		RecurToken recurToken = lex.NextToken();
		if (recurToken < RecurToken.Jan || recurToken > RecurToken.Dec)
		{
			return false;
		}
		int num = (int)(recurToken - 12 + 1);
		if (!ParseMonthly(lex, num, ref dtTime))
		{
			return false;
		}
		if (dtTime.Day < 1 || dtTime.Day > s_arrDaysInMonth[num - 1])
		{
			return false;
		}
		return true;
	}

	public static void SetDailyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPDailySchedule sched)
	{
		sched.BeginHour = dtTime1.Hour;
		sched.EndHour = dtTime2.Hour;
		sched.BeginMinute = dtTime1.Minute;
		sched.EndMinute = dtTime2.Minute;
		sched.BeginSecond = dtTime1.Second;
		sched.EndSecond = dtTime2.Second;
	}

	public static void SetWeeklyScheduleFromTimes(DayOfWeek wday1, DateTime dtTime1, DayOfWeek wday2, DateTime dtTime2, SPWeeklySchedule sched)
	{
		sched.BeginDayOfWeek = wday1;
		sched.EndDayOfWeek = wday2;
		SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
	}

	private static void SetMonthlyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPMonthlySchedule sched)
	{
		sched.BeginDay = dtTime1.Day;
		sched.EndDay = dtTime2.Day;
		SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
	}

	public static void SetMonthlyScheduleFromTimes(int dayOfMonth, DateTime dtTime1, DateTime dtTime2, SPMonthlySchedule sched)
	{
		sched.BeginDay = dayOfMonth;
		sched.EndDay = dayOfMonth;
		SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
	}

	private static void SetMonthlyByDayScheduleFromTimes(WeekOfMonth beginWeek, DayOfWeek beginDay, DateTime dtTime, SPMonthlyByDaySchedule sched)
	{
		sched.BeginWeek = beginWeek;
		sched.BeginDay = beginDay;
		sched.BeginHour = dtTime.Hour;
		sched.BeginMinute = dtTime.Minute;
		sched.BeginSecond = dtTime.Second;
	}

	private static void SetYearlyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPYearlySchedule sched)
	{
		sched.BeginMonth = dtTime1.Month;
		sched.EndMonth = dtTime2.Month;
		SetMonthlyScheduleFromTimes(dtTime1, dtTime2, sched);
	}

	protected internal DateTime RoundToSecond(DateTime dt, DateTime dtRound)
	{
		int num = dtRound.Second - dt.Second;
		if (num < 0)
		{
			num += 60;
		}
		return dt.AddSeconds(num);
	}

	protected internal DateTime RoundToMinute(DateTime dt, DateTime dtRound)
	{
		dt = RoundToSecond(dt, dtRound);
		int num = dtRound.Minute - dt.Minute;
		if (num < 0)
		{
			num += 60;
		}
		return dt.AddMinutes(num);
	}

	protected internal DateTime RoundToHour(DateTime dt, DateTime dtRound)
	{
		dt = RoundToMinute(dt, dtRound);
		int num = dtRound.Hour - dt.Hour;
		if (num < 0)
		{
			num += 24;
		}
		return dt.AddHours(num);
	}

	protected internal DateTime RoundToDay(DateTime dt, DateTime dtRound)
	{
		dt = RoundToHour(dt, dtRound);
		int num = DateTime.DaysInMonth(dt.Year, dt.Month);
		int num2 = dtRound.Day;
		if (num2 > num)
		{
			num2 = num;
		}
		int num3 = num2 - dt.Day;
		if (num3 < 0)
		{
			num3 += num;
		}
		return dt.AddDays(num3);
	}

	protected internal DateTime RoundToMonth(DateTime dt, DateTime dtRound)
	{
		dt = RoundToDay(dt, dtRound);
		int num = dtRound.Month - dt.Month;
		if (num < 0)
		{
			num += 12;
		}
		return dt.AddMonths(num);
	}

	protected internal DateTime RandomizeOccurrence(DateTime dtOccur, DateTime dtEnd)
	{
		Random random = new Random();
		return dtOccur.AddSeconds(random.Next((int)(dtEnd - dtOccur).TotalSeconds));
	}
}
