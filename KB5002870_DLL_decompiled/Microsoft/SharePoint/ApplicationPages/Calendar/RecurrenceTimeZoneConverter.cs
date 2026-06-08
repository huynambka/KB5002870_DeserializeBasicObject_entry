using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class RecurrenceTimeZoneConverter
{
	private Dictionary<string, DateTime> m_cacheDaylight = new Dictionary<string, DateTime>();

	private SPTimeZone m_orgTZ;

	private SPTimeZone m_localTZ;

	private bool m_problematic;

	private TimeZoneInfo.AdjustmentRule m_ruleForStart;

	private TimeZoneInfo.AdjustmentRule[] m_rules;

	internal RecurrenceTimeZoneConverter(SPTimeZone originalTimeZone, SPTimeZone localTimeZone, DateTime rangeBegin, DateTime rangeEnd)
	{
		m_localTZ = localTimeZone;
		m_orgTZ = originalTimeZone;
		CheckIfProblematicTimeZone(rangeBegin, rangeEnd);
	}

	internal DateTime ToLocal(DateTime date)
	{
		if (m_problematic)
		{
			date += CalculateGap(date);
		}
		if (m_localTZ.ID != m_orgTZ.ID)
		{
			date = m_orgTZ.LocalTimeToUTC(date);
			date = m_localTZ.UTCToLocalTime(date);
		}
		return date;
	}

	internal DateTime ToOriginal(DateTime date)
	{
		if (m_localTZ.ID != m_orgTZ.ID)
		{
			date = m_localTZ.LocalTimeToUTC(date);
			date = m_orgTZ.UTCToLocalTime(date);
		}
		if (m_problematic)
		{
			date -= CalculateGap(date);
		}
		return date;
	}

	private TimeSpan CalculateGap(DateTime date)
	{
		if (m_ruleForStart.DateEnd >= date.Date)
		{
			return TimeSpan.Zero;
		}
		int num = FindRuleIndex(m_rules, date);
		if (num == -1)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = TransitionTimeToDate(date.Year, m_ruleForStart.DaylightTransitionStart, fStartDate: true, 1);
		DateTime dateTime2 = TransitionTimeToDate(date.Year, m_ruleForStart.DaylightTransitionEnd, fStartDate: false, 1);
		DateTime dateTime3 = TransitionTimeToDate(date.Year, m_rules[num].DaylightTransitionStart, fStartDate: true, 2);
		DateTime dateTime4 = TransitionTimeToDate(date.Year, m_rules[num].DaylightTransitionEnd, fStartDate: false, 2);
		bool flag = dateTime <= date && date <= dateTime2;
		bool flag2 = dateTime3 <= date && date <= dateTime4;
		if (!flag && flag2)
		{
			return m_rules[num].DaylightDelta;
		}
		if (flag && !flag2)
		{
			return -m_ruleForStart.DaylightDelta;
		}
		return TimeSpan.Zero;
	}

	private DateTime TransitionTimeToDate(int year, TimeZoneInfo.TransitionTime transition, bool fStartDate, int index)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3]
		{
			fStartDate ? "S" : "E",
			index,
			year
		});
		if (m_cacheDaylight.ContainsKey(key))
		{
			return m_cacheDaylight[key];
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
			for (int i = 1; i != transition.Week; i++)
			{
				dateTime = dateTime.AddDays(7.0);
			}
			while (dateTime.Month != transition.Month)
			{
				dateTime = dateTime.AddDays(-7.0);
			}
			dateTime = dateTime.AddHours(transition.TimeOfDay.Hour).AddMinutes(transition.TimeOfDay.Minute);
		}
		m_cacheDaylight[key] = dateTime;
		return dateTime;
	}

	private void CheckIfProblematicTimeZone(DateTime start, DateTime end)
	{
		try
		{
			TimeZoneInfo timeZoneInfoById = SPRegionalSettings.GlobalTimeZones.GetTimeZoneInfoById(m_orgTZ.ID);
			if (!timeZoneInfoById.SupportsDaylightSavingTime)
			{
				return;
			}
			TimeZoneInfo.AdjustmentRule[] adjustmentRules = timeZoneInfoById.GetAdjustmentRules();
			if (adjustmentRules.Length == 1)
			{
				return;
			}
			int num = FindRuleIndex(adjustmentRules, start);
			int num2 = FindRuleIndex(adjustmentRules, end);
			if (num == num2)
			{
				return;
			}
			m_problematic = true;
			m_ruleForStart = adjustmentRules[num];
			List<TimeZoneInfo.AdjustmentRule> list = new List<TimeZoneInfo.AdjustmentRule>();
			for (int i = 0; i < adjustmentRules.Length; i++)
			{
				if (i != num)
				{
					list.Add(adjustmentRules[i]);
				}
			}
			m_rules = list.ToArray();
		}
		catch (Exception)
		{
		}
	}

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
}
