using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA4 RID: 3492
	internal class RecurrenceTimeZoneConverter
	{
		// Token: 0x0600966F RID: 38511 RVA: 0x00407818 File Offset: 0x00405A18
		internal RecurrenceTimeZoneConverter(SPTimeZone originalTimeZone, SPTimeZone localTimeZone, DateTime rangeBegin, DateTime rangeEnd)
		{
			this.m_localTZ = localTimeZone;
			this.m_orgTZ = originalTimeZone;
			this.CheckIfProblematicTimeZone(rangeBegin, rangeEnd);
		}

		// Token: 0x06009670 RID: 38512 RVA: 0x00407844 File Offset: 0x00405A44
		internal DateTime ToLocal(DateTime date)
		{
			if (this.m_problematic)
			{
				date += this.CalculateGap(date);
			}
			if (this.m_localTZ.ID != this.m_orgTZ.ID)
			{
				date = this.m_orgTZ.LocalTimeToUTC(date);
				date = this.m_localTZ.UTCToLocalTime(date);
			}
			return date;
		}

		// Token: 0x06009671 RID: 38513 RVA: 0x004078A0 File Offset: 0x00405AA0
		internal DateTime ToOriginal(DateTime date)
		{
			if (this.m_localTZ.ID != this.m_orgTZ.ID)
			{
				date = this.m_localTZ.LocalTimeToUTC(date);
				date = this.m_orgTZ.UTCToLocalTime(date);
			}
			if (this.m_problematic)
			{
				date -= this.CalculateGap(date);
			}
			return date;
		}

		// Token: 0x06009672 RID: 38514 RVA: 0x004078FC File Offset: 0x00405AFC
		private TimeSpan CalculateGap(DateTime date)
		{
			if (this.m_ruleForStart.DateEnd >= date.Date)
			{
				return TimeSpan.Zero;
			}
			int num = this.FindRuleIndex(this.m_rules, date);
			if (num == -1)
			{
				return TimeSpan.Zero;
			}
			DateTime dateTime = this.TransitionTimeToDate(date.Year, this.m_ruleForStart.DaylightTransitionStart, true, 1);
			DateTime dateTime2 = this.TransitionTimeToDate(date.Year, this.m_ruleForStart.DaylightTransitionEnd, false, 1);
			DateTime dateTime3 = this.TransitionTimeToDate(date.Year, this.m_rules[num].DaylightTransitionStart, true, 2);
			DateTime dateTime4 = this.TransitionTimeToDate(date.Year, this.m_rules[num].DaylightTransitionEnd, false, 2);
			bool flag = dateTime <= date && date <= dateTime2;
			bool flag2 = dateTime3 <= date && date <= dateTime4;
			if (!flag && flag2)
			{
				return this.m_rules[num].DaylightDelta;
			}
			if (flag && !flag2)
			{
				return -this.m_ruleForStart.DaylightDelta;
			}
			return TimeSpan.Zero;
		}

		// Token: 0x06009673 RID: 38515 RVA: 0x00407A10 File Offset: 0x00405C10
		private DateTime TransitionTimeToDate(int year, TimeZoneInfo.TransitionTime transition, bool fStartDate, int index)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[]
			{
				fStartDate ? "S" : "E",
				index,
				year
			});
			if (this.m_cacheDaylight.ContainsKey(text))
			{
				return this.m_cacheDaylight[text];
			}
			DateTime dateTime;
			if (transition.IsFixedDateRule)
			{
				dateTime = new DateTime(year, transition.Month, transition.Day);
			}
			else
			{
				dateTime = new DateTime(year, transition.Month, 1);
				while (dateTime.DayOfWeek != transition.DayOfWeek)
				{
					dateTime = dateTime.AddDays(1.0);
				}
				for (int num = 1; num != transition.Week; num++)
				{
					dateTime = dateTime.AddDays(7.0);
				}
				while (dateTime.Month != transition.Month)
				{
					dateTime = dateTime.AddDays(-7.0);
				}
				dateTime = dateTime.AddHours((double)transition.TimeOfDay.Hour);
				dateTime = dateTime.AddMinutes((double)transition.TimeOfDay.Minute);
			}
			this.m_cacheDaylight[text] = dateTime;
			return dateTime;
		}

		// Token: 0x06009674 RID: 38516 RVA: 0x00407B54 File Offset: 0x00405D54
		private void CheckIfProblematicTimeZone(DateTime start, DateTime end)
		{
			try
			{
				TimeZoneInfo timeZoneInfoById = SPRegionalSettings.GlobalTimeZones.GetTimeZoneInfoById((int)this.m_orgTZ.ID);
				if (timeZoneInfoById.SupportsDaylightSavingTime)
				{
					TimeZoneInfo.AdjustmentRule[] adjustmentRules = timeZoneInfoById.GetAdjustmentRules();
					if (adjustmentRules.Length != 1)
					{
						int num = this.FindRuleIndex(adjustmentRules, start);
						int num2 = this.FindRuleIndex(adjustmentRules, end);
						if (num != num2)
						{
							this.m_problematic = true;
							this.m_ruleForStart = adjustmentRules[num];
							List<TimeZoneInfo.AdjustmentRule> list = new List<TimeZoneInfo.AdjustmentRule>();
							for (int i = 0; i < adjustmentRules.Length; i++)
							{
								if (i != num)
								{
									list.Add(adjustmentRules[i]);
								}
							}
							this.m_rules = list.ToArray();
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06009675 RID: 38517 RVA: 0x00407C04 File Offset: 0x00405E04
		private int FindRuleIndex(TimeZoneInfo.AdjustmentRule[] rules, DateTime date)
		{
			for (int i = 0; i < rules.Length; i++)
			{
				DateTime date2 = date.Date;
				if (rules[i].DateStart <= date2 && rules[i].DateEnd >= date2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040053C0 RID: 21440
		private Dictionary<string, DateTime> m_cacheDaylight = new Dictionary<string, DateTime>();

		// Token: 0x040053C1 RID: 21441
		private SPTimeZone m_orgTZ;

		// Token: 0x040053C2 RID: 21442
		private SPTimeZone m_localTZ;

		// Token: 0x040053C3 RID: 21443
		private bool m_problematic;

		// Token: 0x040053C4 RID: 21444
		private TimeZoneInfo.AdjustmentRule m_ruleForStart;

		// Token: 0x040053C5 RID: 21445
		private TimeZoneInfo.AdjustmentRule[] m_rules;
	}
}
