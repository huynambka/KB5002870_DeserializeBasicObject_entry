using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001611 RID: 5649
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPSchedule
	{
		// Token: 0x0600E652 RID: 58962 RVA: 0x005A71DE File Offset: 0x005A53DE
		protected internal SPSchedule()
		{
		}

		// Token: 0x0600E653 RID: 58963 RVA: 0x005A71E6 File Offset: 0x005A53E6
		public static SPSchedule FromString(string recurrenceValue)
		{
			return SPSchedule.FromString(recurrenceValue, true);
		}

		// Token: 0x0600E654 RID: 58964 RVA: 0x005A71EF File Offset: 0x005A53EF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E655 RID: 58965 RVA: 0x005A71F8 File Offset: 0x005A53F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object schedule)
		{
			SPSchedule spschedule = schedule as SPSchedule;
			return spschedule != null && SPUtilityInternal.StsCompareStrings(this.ToString(), spschedule.ToString());
		}

		// Token: 0x0600E656 RID: 58966 RVA: 0x005A7224 File Offset: 0x005A5424
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			string text = this.ToString();
			if (text == null)
			{
				return 0;
			}
			return text.GetHashCode();
		}

		// Token: 0x0600E657 RID: 58967 RVA: 0x005A7243 File Offset: 0x005A5443
		public virtual DateTime NextOccurrence(DateTime dt)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17004659 RID: 18009
		// (get) Token: 0x0600E658 RID: 58968 RVA: 0x005A724A File Offset: 0x005A544A
		public virtual string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700465A RID: 18010
		// (get) Token: 0x0600E659 RID: 58969 RVA: 0x005A7251 File Offset: 0x005A5451
		// (set) Token: 0x0600E65A RID: 58970 RVA: 0x005A7259 File Offset: 0x005A5459
		protected internal bool WasFixed
		{
			get
			{
				return this.m_bWasFixed;
			}
			set
			{
				this.m_bWasFixed = value;
			}
		}

		// Token: 0x0600E65B RID: 58971 RVA: 0x005A7264 File Offset: 0x005A5464
		internal static SPSchedule FromString(string recurrenceValue, bool throwException)
		{
			if (recurrenceValue == null)
			{
				return null;
			}
			SPSchedule spschedule = SPSchedule.ParseRecur(recurrenceValue);
			if (spschedule != null)
			{
				return spschedule;
			}
			if (throwException)
			{
				throw new SPException(SPResource.GetString("ScheduleInvalid", new object[] { recurrenceValue }));
			}
			return null;
		}

		// Token: 0x0600E65C RID: 58972 RVA: 0x005A72A4 File Offset: 0x005A54A4
		private static SPSchedule ParseRecur(string strRecur)
		{
			SPSchedule.RecurLexer recurLexer = new SPSchedule.RecurLexer(strRecur);
			DateTime dateTime = default(DateTime);
			DateTime dateTime2 = default(DateTime);
			SPSchedule spschedule;
			switch (recurLexer.NextToken())
			{
			case SPSchedule.RecurToken.Every:
			{
				if (recurLexer.NextToken() != SPSchedule.RecurToken.Number)
				{
					return null;
				}
				int num = (int)uint.Parse(recurLexer.CurrentTokenValue, CultureInfo.InvariantCulture);
				if (num < 1 || num > 59)
				{
					return null;
				}
				SPSchedule.RecurToken recurToken;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.Minutes)
				{
					SPMinuteSchedule spminuteSchedule = new SPMinuteSchedule();
					spminuteSchedule.Interval = num;
					spschedule = spminuteSchedule;
					recurToken = recurLexer.NextToken();
					SPSchedule.RecurToken recurToken2 = recurToken;
					switch (recurToken2)
					{
					case SPSchedule.RecurToken.At:
						if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
						{
							return null;
						}
						spminuteSchedule.BeginSecond = num;
						spminuteSchedule.EndSecond = num;
						spminuteSchedule.WasFixed = true;
						return spschedule;
					case SPSchedule.RecurToken.And:
						break;
					case SPSchedule.RecurToken.Between:
						if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
						{
							return null;
						}
						spminuteSchedule.BeginSecond = num;
						if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
						{
							return null;
						}
						if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
						{
							return null;
						}
						spminuteSchedule.EndSecond = num;
						spminuteSchedule.WasFixed = false;
						return spschedule;
					default:
						if (recurToken2 == SPSchedule.RecurToken.EndOfFile)
						{
							spminuteSchedule.WasFixed = true;
							return spschedule;
						}
						break;
					}
					return null;
				}
				if (recurToken == SPSchedule.RecurToken.Seconds)
				{
					spschedule = new SPSecondSchedule
					{
						Interval = num
					};
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Hours)
					{
						return null;
					}
					spschedule = new SPMultiHourlySchedule
					{
						Interval = num
					};
					recurToken = recurLexer.NextToken();
					if (recurToken != SPSchedule.RecurToken.EndOfFile)
					{
						return null;
					}
				}
				break;
			}
			case SPSchedule.RecurToken.Hourly:
			{
				SPHourlySchedule sphourlySchedule = new SPHourlySchedule();
				spschedule = sphourlySchedule;
				SPSchedule.RecurToken recurToken;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.At)
				{
					int num;
					if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
					{
						return null;
					}
					sphourlySchedule.BeginMinute = num;
					sphourlySchedule.EndMinute = num;
					sphourlySchedule.WasFixed = true;
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Between)
					{
						return null;
					}
					int num;
					if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
					{
						return null;
					}
					sphourlySchedule.BeginMinute = num;
					if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
					{
						return null;
					}
					if (!SPSchedule.ParseMinuteOrSecond(recurLexer, out num))
					{
						return null;
					}
					sphourlySchedule.EndMinute = num;
					sphourlySchedule.WasFixed = false;
				}
				break;
			}
			case SPSchedule.RecurToken.Daily:
			{
				SPDailySchedule spdailySchedule = new SPDailySchedule();
				spschedule = spdailySchedule;
				SPSchedule.RecurToken recurToken;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.At)
				{
					if (!SPSchedule.ParseTime(recurLexer, 1, 1, ref dateTime))
					{
						return null;
					}
					SPSchedule.SetDailyScheduleFromTimes(dateTime, dateTime, spdailySchedule);
					spdailySchedule.WasFixed = true;
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Between)
					{
						return null;
					}
					if (!SPSchedule.ParseTime(recurLexer, 1, 1, ref dateTime))
					{
						return null;
					}
					if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
					{
						return null;
					}
					if (!SPSchedule.ParseTime(recurLexer, 1, 1, ref dateTime2))
					{
						return null;
					}
					SPSchedule.SetDailyScheduleFromTimes(dateTime, dateTime2, spdailySchedule);
					spdailySchedule.WasFixed = false;
				}
				break;
			}
			case SPSchedule.RecurToken.Weekly:
			{
				SPWeeklySchedule spweeklySchedule = new SPWeeklySchedule();
				spschedule = spweeklySchedule;
				SPSchedule.RecurToken recurToken;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.At)
				{
					DayOfWeek dayOfWeek;
					if (!SPSchedule.ParseWeekly(recurLexer, out dayOfWeek, ref dateTime))
					{
						return null;
					}
					SPSchedule.SetWeeklyScheduleFromTimes(dayOfWeek, dateTime, dayOfWeek, dateTime, spweeklySchedule);
					spweeklySchedule.WasFixed = true;
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Between)
					{
						return null;
					}
					DayOfWeek dayOfWeek;
					if (!SPSchedule.ParseWeekly(recurLexer, out dayOfWeek, ref dateTime))
					{
						return null;
					}
					if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
					{
						return null;
					}
					DayOfWeek dayOfWeek2;
					if (!SPSchedule.ParseWeekly(recurLexer, out dayOfWeek2, ref dateTime2))
					{
						return null;
					}
					SPSchedule.SetWeeklyScheduleFromTimes(dayOfWeek, dateTime, dayOfWeek2, dateTime2, spweeklySchedule);
					spweeklySchedule.WasFixed = false;
				}
				break;
			}
			case SPSchedule.RecurToken.Monthly:
			{
				SPSchedule.RecurToken recurToken;
				bool flag;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.At)
				{
					flag = true;
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Between)
					{
						return null;
					}
					flag = false;
				}
				if (recurLexer.PeekToken() == SPSchedule.RecurToken.Number)
				{
					spschedule = new SPMonthlySchedule();
					if (!SPSchedule.ParseMonthly(recurLexer, 1, ref dateTime))
					{
						return null;
					}
					if (flag)
					{
						dateTime2 = dateTime;
					}
					else
					{
						if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
						{
							return null;
						}
						if (!SPSchedule.ParseMonthly(recurLexer, 1, ref dateTime2))
						{
							return null;
						}
					}
					SPSchedule.SetMonthlyScheduleFromTimes(dateTime, dateTime2, spschedule as SPMonthlySchedule);
				}
				else
				{
					spschedule = new SPMonthlyByDaySchedule();
					WeekOfMonth weekOfMonth;
					DayOfWeek dayOfWeek3;
					if (!SPSchedule.ParseMonthlyByDay(recurLexer, out weekOfMonth, out dayOfWeek3, ref dateTime))
					{
						return null;
					}
					if (!flag)
					{
						throw new InvalidOperationException();
					}
					SPSchedule.SetMonthlyByDayScheduleFromTimes(weekOfMonth, dayOfWeek3, dateTime, spschedule as SPMonthlyByDaySchedule);
				}
				spschedule.WasFixed = flag;
				break;
			}
			case SPSchedule.RecurToken.Yearly:
			{
				SPYearlySchedule spyearlySchedule = new SPYearlySchedule();
				spschedule = spyearlySchedule;
				SPSchedule.RecurToken recurToken;
				if ((recurToken = recurLexer.NextToken()) == SPSchedule.RecurToken.At)
				{
					if (!SPSchedule.ParseYearly(recurLexer, ref dateTime))
					{
						return null;
					}
					SPSchedule.SetYearlyScheduleFromTimes(dateTime, dateTime, spyearlySchedule);
					spyearlySchedule.WasFixed = true;
				}
				else
				{
					if (recurToken != SPSchedule.RecurToken.Between)
					{
						return null;
					}
					if (!SPSchedule.ParseYearly(recurLexer, ref dateTime))
					{
						return null;
					}
					if (recurLexer.NextToken() != SPSchedule.RecurToken.And)
					{
						return null;
					}
					if (!SPSchedule.ParseYearly(recurLexer, ref dateTime2))
					{
						return null;
					}
					SPSchedule.SetYearlyScheduleFromTimes(dateTime, dateTime2, spyearlySchedule);
					spyearlySchedule.WasFixed = false;
				}
				break;
			}
			default:
				return null;
			}
			return spschedule;
		}

		// Token: 0x0600E65D RID: 58973 RVA: 0x005A76E4 File Offset: 0x005A58E4
		private static bool ParseMinuteOrSecond(SPSchedule.RecurLexer lex, out int lNumber)
		{
			lNumber = 0;
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken != SPSchedule.RecurToken.Number)
			{
				return false;
			}
			lNumber = (int)uint.Parse(lex.CurrentTokenValue, CultureInfo.InvariantCulture);
			return lNumber >= 0 && lNumber <= 59;
		}

		// Token: 0x0600E65E RID: 58974 RVA: 0x005A7724 File Offset: 0x005A5924
		private static bool ParseTime(SPSchedule.RecurLexer lex, int lMonth, int lDay, ref DateTime dtTime)
		{
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken != SPSchedule.RecurToken.Number)
			{
				return false;
			}
			string[] array = lex.CurrentTokenValue.Split(new char[] { ':' });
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

		// Token: 0x0600E65F RID: 58975 RVA: 0x005A77DC File Offset: 0x005A59DC
		private static bool ParseWeekly(SPSchedule.RecurLexer lex, out DayOfWeek wday, ref DateTime dtTime)
		{
			wday = DayOfWeek.Sunday;
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken < SPSchedule.RecurToken.Sun || recurToken > SPSchedule.RecurToken.Sat)
			{
				return false;
			}
			wday = (DayOfWeek)(recurToken - 24);
			return SPSchedule.ParseTime(lex, 1, 1, ref dtTime);
		}

		// Token: 0x0600E660 RID: 58976 RVA: 0x005A7810 File Offset: 0x005A5A10
		private static bool ParseMonthly(SPSchedule.RecurLexer lex, int lMonth, ref DateTime dtTime)
		{
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken != SPSchedule.RecurToken.Number)
			{
				return false;
			}
			int num = (int)uint.Parse(lex.CurrentTokenValue, CultureInfo.InvariantCulture);
			return num >= 1 && num <= 31 && SPSchedule.ParseTime(lex, lMonth, num, ref dtTime);
		}

		// Token: 0x0600E661 RID: 58977 RVA: 0x005A7850 File Offset: 0x005A5A50
		private static bool ParseMonthlyByDay(SPSchedule.RecurLexer lex, out WeekOfMonth weekOfMonth, out DayOfWeek dayOfWeek, ref DateTime dtTime)
		{
			weekOfMonth = WeekOfMonth.First;
			dayOfWeek = DayOfWeek.Sunday;
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken < SPSchedule.RecurToken.First || recurToken > SPSchedule.RecurToken.Last)
			{
				return false;
			}
			weekOfMonth = (WeekOfMonth)(recurToken - 31);
			recurToken = lex.NextToken();
			if (recurToken < SPSchedule.RecurToken.Sun || recurToken > SPSchedule.RecurToken.Sat)
			{
				return false;
			}
			dayOfWeek = (DayOfWeek)(recurToken - 24);
			return SPSchedule.ParseTime(lex, 1, 1, ref dtTime);
		}

		// Token: 0x0600E662 RID: 58978 RVA: 0x005A78A0 File Offset: 0x005A5AA0
		private static bool ParseYearly(SPSchedule.RecurLexer lex, ref DateTime dtTime)
		{
			SPSchedule.RecurToken recurToken = lex.NextToken();
			if (recurToken < SPSchedule.RecurToken.Jan || recurToken > SPSchedule.RecurToken.Dec)
			{
				return false;
			}
			int num = recurToken - SPSchedule.RecurToken.Jan + 1;
			return SPSchedule.ParseMonthly(lex, num, ref dtTime) && dtTime.Day >= 1 && dtTime.Day <= SPSchedule.s_arrDaysInMonth[num - 1];
		}

		// Token: 0x0600E663 RID: 58979 RVA: 0x005A78F0 File Offset: 0x005A5AF0
		public static void SetDailyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPDailySchedule sched)
		{
			sched.BeginHour = dtTime1.Hour;
			sched.EndHour = dtTime2.Hour;
			sched.BeginMinute = dtTime1.Minute;
			sched.EndMinute = dtTime2.Minute;
			sched.BeginSecond = dtTime1.Second;
			sched.EndSecond = dtTime2.Second;
		}

		// Token: 0x0600E664 RID: 58980 RVA: 0x005A794B File Offset: 0x005A5B4B
		public static void SetWeeklyScheduleFromTimes(DayOfWeek wday1, DateTime dtTime1, DayOfWeek wday2, DateTime dtTime2, SPWeeklySchedule sched)
		{
			sched.BeginDayOfWeek = wday1;
			sched.EndDayOfWeek = wday2;
			SPSchedule.SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
		}

		// Token: 0x0600E665 RID: 58981 RVA: 0x005A7966 File Offset: 0x005A5B66
		private static void SetMonthlyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPMonthlySchedule sched)
		{
			sched.BeginDay = dtTime1.Day;
			sched.EndDay = dtTime2.Day;
			SPSchedule.SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
		}

		// Token: 0x0600E666 RID: 58982 RVA: 0x005A798A File Offset: 0x005A5B8A
		public static void SetMonthlyScheduleFromTimes(int dayOfMonth, DateTime dtTime1, DateTime dtTime2, SPMonthlySchedule sched)
		{
			sched.BeginDay = dayOfMonth;
			sched.EndDay = dayOfMonth;
			SPSchedule.SetDailyScheduleFromTimes(dtTime1, dtTime2, sched);
		}

		// Token: 0x0600E667 RID: 58983 RVA: 0x005A79A2 File Offset: 0x005A5BA2
		private static void SetMonthlyByDayScheduleFromTimes(WeekOfMonth beginWeek, DayOfWeek beginDay, DateTime dtTime, SPMonthlyByDaySchedule sched)
		{
			sched.BeginWeek = beginWeek;
			sched.BeginDay = beginDay;
			sched.BeginHour = dtTime.Hour;
			sched.BeginMinute = dtTime.Minute;
			sched.BeginSecond = dtTime.Second;
		}

		// Token: 0x0600E668 RID: 58984 RVA: 0x005A79D9 File Offset: 0x005A5BD9
		private static void SetYearlyScheduleFromTimes(DateTime dtTime1, DateTime dtTime2, SPYearlySchedule sched)
		{
			sched.BeginMonth = dtTime1.Month;
			sched.EndMonth = dtTime2.Month;
			SPSchedule.SetMonthlyScheduleFromTimes(dtTime1, dtTime2, sched);
		}

		// Token: 0x0600E669 RID: 58985 RVA: 0x005A7A00 File Offset: 0x005A5C00
		protected internal DateTime RoundToSecond(DateTime dt, DateTime dtRound)
		{
			int num = dtRound.Second - dt.Second;
			if (num < 0)
			{
				num += 60;
			}
			return dt.AddSeconds((double)num);
		}

		// Token: 0x0600E66A RID: 58986 RVA: 0x005A7A30 File Offset: 0x005A5C30
		protected internal DateTime RoundToMinute(DateTime dt, DateTime dtRound)
		{
			dt = this.RoundToSecond(dt, dtRound);
			int num = dtRound.Minute - dt.Minute;
			if (num < 0)
			{
				num += 60;
			}
			return dt.AddMinutes((double)num);
		}

		// Token: 0x0600E66B RID: 58987 RVA: 0x005A7A6C File Offset: 0x005A5C6C
		protected internal DateTime RoundToHour(DateTime dt, DateTime dtRound)
		{
			dt = this.RoundToMinute(dt, dtRound);
			int num = dtRound.Hour - dt.Hour;
			if (num < 0)
			{
				num += 24;
			}
			return dt.AddHours((double)num);
		}

		// Token: 0x0600E66C RID: 58988 RVA: 0x005A7AA8 File Offset: 0x005A5CA8
		protected internal DateTime RoundToDay(DateTime dt, DateTime dtRound)
		{
			dt = this.RoundToHour(dt, dtRound);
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
			return dt.AddDays((double)num3);
		}

		// Token: 0x0600E66D RID: 58989 RVA: 0x005A7AFC File Offset: 0x005A5CFC
		protected internal DateTime RoundToMonth(DateTime dt, DateTime dtRound)
		{
			dt = this.RoundToDay(dt, dtRound);
			int num = dtRound.Month - dt.Month;
			if (num < 0)
			{
				num += 12;
			}
			return dt.AddMonths(num);
		}

		// Token: 0x0600E66E RID: 58990 RVA: 0x005A7B34 File Offset: 0x005A5D34
		protected internal DateTime RandomizeOccurrence(DateTime dtOccur, DateTime dtEnd)
		{
			Random random = new Random();
			return dtOccur.AddSeconds((double)random.Next((int)(dtEnd - dtOccur).TotalSeconds));
		}

		// Token: 0x040090CF RID: 37071
		public const string Empty = "off";

		// Token: 0x040090D0 RID: 37072
		internal const string Off = "off";

		// Token: 0x040090D1 RID: 37073
		protected internal const int DummyYear = 2004;

		// Token: 0x040090D2 RID: 37074
		private bool m_bWasFixed;

		// Token: 0x040090D3 RID: 37075
		internal static SPSchedule.TokenMapEntry[] s_arrTokenMap = new SPSchedule.TokenMapEntry[]
		{
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Every, "every"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Hourly, "hourly"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Daily, "daily"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Weekly, "weekly"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Monthly, "monthly"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Yearly, "yearly"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.At, "at"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.And, "and"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Between, "between"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Minutes, "minutes"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Seconds, "seconds"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Hours, "hours"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Sun, "sun"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Mon, "mon"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Tue, "tue"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Wed, "wed"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Thu, "thu"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Fri, "fri"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Sat, "sat"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Sun, "su"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Mon, "mo"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Tue, "tu"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Wed, "we"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Thu, "th"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Fri, "fr"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Sat, "sa"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Jan, "jan"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Feb, "feb"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Mar, "mar"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Apr, "apr"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.May, "may"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Jun, "jun"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Jul, "jul"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Aug, "aug"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Sep, "sep"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Oct, "oct"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Nov, "nov"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Dec, "dec"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.First, "first"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Second, "second"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Third, "third"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Fourth, "fourth"),
			new SPSchedule.TokenMapEntry(SPSchedule.RecurToken.Last, "last")
		};

		// Token: 0x040090D4 RID: 37076
		private static int[] s_arrDaysInMonth = new int[]
		{
			31, 28, 31, 30, 31, 30, 31, 31, 30, 31,
			30, 31
		};

		// Token: 0x02001612 RID: 5650
		internal enum RecurToken
		{
			// Token: 0x040090D6 RID: 37078
			Every,
			// Token: 0x040090D7 RID: 37079
			Hourly,
			// Token: 0x040090D8 RID: 37080
			Daily,
			// Token: 0x040090D9 RID: 37081
			Weekly,
			// Token: 0x040090DA RID: 37082
			Monthly,
			// Token: 0x040090DB RID: 37083
			Yearly,
			// Token: 0x040090DC RID: 37084
			At,
			// Token: 0x040090DD RID: 37085
			And,
			// Token: 0x040090DE RID: 37086
			Between,
			// Token: 0x040090DF RID: 37087
			Minutes,
			// Token: 0x040090E0 RID: 37088
			Seconds,
			// Token: 0x040090E1 RID: 37089
			Hours,
			// Token: 0x040090E2 RID: 37090
			Jan,
			// Token: 0x040090E3 RID: 37091
			Feb,
			// Token: 0x040090E4 RID: 37092
			Mar,
			// Token: 0x040090E5 RID: 37093
			Apr,
			// Token: 0x040090E6 RID: 37094
			May,
			// Token: 0x040090E7 RID: 37095
			Jun,
			// Token: 0x040090E8 RID: 37096
			Jul,
			// Token: 0x040090E9 RID: 37097
			Aug,
			// Token: 0x040090EA RID: 37098
			Sep,
			// Token: 0x040090EB RID: 37099
			Oct,
			// Token: 0x040090EC RID: 37100
			Nov,
			// Token: 0x040090ED RID: 37101
			Dec,
			// Token: 0x040090EE RID: 37102
			Sun,
			// Token: 0x040090EF RID: 37103
			Mon,
			// Token: 0x040090F0 RID: 37104
			Tue,
			// Token: 0x040090F1 RID: 37105
			Wed,
			// Token: 0x040090F2 RID: 37106
			Thu,
			// Token: 0x040090F3 RID: 37107
			Fri,
			// Token: 0x040090F4 RID: 37108
			Sat,
			// Token: 0x040090F5 RID: 37109
			First,
			// Token: 0x040090F6 RID: 37110
			Second,
			// Token: 0x040090F7 RID: 37111
			Third,
			// Token: 0x040090F8 RID: 37112
			Fourth,
			// Token: 0x040090F9 RID: 37113
			Last,
			// Token: 0x040090FA RID: 37114
			Number,
			// Token: 0x040090FB RID: 37115
			EndOfFile,
			// Token: 0x040090FC RID: 37116
			Unknown
		}

		// Token: 0x02001613 RID: 5651
		internal struct TokenMapEntry
		{
			// Token: 0x0600E670 RID: 58992 RVA: 0x005A7FEB File Offset: 0x005A61EB
			public TokenMapEntry(SPSchedule.RecurToken tokenIn, string strTokenIn)
			{
				this.token = tokenIn;
				this.strToken = strTokenIn;
			}

			// Token: 0x040090FD RID: 37117
			public SPSchedule.RecurToken token;

			// Token: 0x040090FE RID: 37118
			public string strToken;
		}

		// Token: 0x02001614 RID: 5652
		private class RecurLexer
		{
			// Token: 0x0600E671 RID: 58993 RVA: 0x005A7FFC File Offset: 0x005A61FC
			public RecurLexer(string strRecur)
			{
				this.m_iToken = -1;
				this.m_arrstrToken = strRecur.Split(new char[] { ' ', '\t' });
			}

			// Token: 0x1700465B RID: 18011
			// (get) Token: 0x0600E672 RID: 58994 RVA: 0x005A8034 File Offset: 0x005A6234
			public string CurrentTokenValue
			{
				get
				{
					if (this.m_iToken >= 0 && this.m_iToken < this.m_arrstrToken.Length)
					{
						return this.m_arrstrToken[this.m_iToken];
					}
					return null;
				}
			}

			// Token: 0x0600E673 RID: 58995 RVA: 0x005A805E File Offset: 0x005A625E
			public SPSchedule.RecurToken NextToken()
			{
				return this.NextToken(out this.m_iToken);
			}

			// Token: 0x0600E674 RID: 58996 RVA: 0x005A806C File Offset: 0x005A626C
			private SPSchedule.RecurToken NextToken(out int tokenIndex)
			{
				tokenIndex = this.m_iToken + 1;
				while (tokenIndex < this.m_arrstrToken.Length)
				{
					if (this.m_arrstrToken[tokenIndex].Length == 0)
					{
						tokenIndex++;
					}
					else
					{
						if (char.IsDigit(this.m_arrstrToken[tokenIndex][0]))
						{
							return SPSchedule.RecurToken.Number;
						}
						for (int i = 0; i < SPSchedule.s_arrTokenMap.Length; i++)
						{
							if (this.m_arrstrToken[tokenIndex].Equals(SPSchedule.s_arrTokenMap[i].strToken, StringComparison.InvariantCultureIgnoreCase))
							{
								return SPSchedule.s_arrTokenMap[i].token;
							}
						}
						return SPSchedule.RecurToken.Unknown;
					}
				}
				return SPSchedule.RecurToken.EndOfFile;
			}

			// Token: 0x0600E675 RID: 58997 RVA: 0x005A810C File Offset: 0x005A630C
			public SPSchedule.RecurToken PeekToken()
			{
				int num;
				return this.NextToken(out num);
			}

			// Token: 0x040090FF RID: 37119
			private int m_iToken;

			// Token: 0x04009100 RID: 37120
			private string[] m_arrstrToken;
		}
	}
}
