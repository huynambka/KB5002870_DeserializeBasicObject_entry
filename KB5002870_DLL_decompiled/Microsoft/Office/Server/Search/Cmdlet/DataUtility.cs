using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal class DataUtility
{
	internal static SPFarm ResolveFarm()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
		}
		return local;
	}

	public static Schedule CreateSchedule(SearchServiceApplication app, string frequency, DateTime? startDateTime, int? duration, int? interval, int? runEveryInterval, int? dayOfMonth, DaysOfWeek? daysOfWeek, WeeksOfMonth? weeksOfMonth, MonthsOfYear? monthOfYear)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		Schedule val = null;
		if (string.Compare(frequency, "daily", StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			DailySchedule val2 = new DailySchedule(app);
			if (runEveryInterval.HasValue)
			{
				val2.DaysInterval = runEveryInterval.Value;
			}
			val = (Schedule)(object)val2;
		}
		if (string.Compare(frequency, "weekly", StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			WeeklySchedule val3 = new WeeklySchedule(app);
			if (runEveryInterval.HasValue)
			{
				val3.WeeksInterval = runEveryInterval.Value;
			}
			if (daysOfWeek.HasValue)
			{
				val3.DaysOfWeek = daysOfWeek.Value;
			}
			val = (Schedule)(object)val3;
		}
		if (string.Compare(frequency, "monthly", StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			MonthlyDateSchedule val4 = new MonthlyDateSchedule(app);
			if (dayOfMonth.HasValue)
			{
				DataVerification.ThrowIfOutOfRange<int>(dayOfMonth.Value, "DayOfMonth", 1, 31, false);
				string value = "Day" + dayOfMonth.Value.ToString(CultureInfo.InvariantCulture);
				val4.DaysOfMonth = (DaysOfMonth)Enum.Parse(typeof(DaysOfMonth), value, ignoreCase: false);
			}
			if (monthOfYear.HasValue)
			{
				val4.MonthsOfYear = monthOfYear.Value;
			}
			val = (Schedule)(object)val4;
		}
		if (string.Compare(frequency, "monthlydayofweek", StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			MonthlyDayOfWeekSchedule val5 = new MonthlyDayOfWeekSchedule(app);
			if (daysOfWeek.HasValue)
			{
				val5.DaysOfWeek = daysOfWeek.Value;
			}
			if (weeksOfMonth.HasValue)
			{
				val5.WeeksOfMonth = weeksOfMonth.Value;
			}
			if (monthOfYear.HasValue)
			{
				val5.MonthsOfYear = monthOfYear.Value;
			}
			val = (Schedule)(object)val5;
		}
		if (string.Compare(frequency, "none", StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			return null;
		}
		if (val == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2055));
		}
		if (duration.HasValue)
		{
			val.RepeatDuration = duration.Value;
		}
		if (interval.HasValue)
		{
			val.RepeatInterval = interval.Value;
		}
		if (startDateTime.HasValue)
		{
			val.BeginDay = startDateTime.Value.Day;
			val.BeginMonth = startDateTime.Value.Month;
			val.BeginYear = startDateTime.Value.Year;
			val.StartHour = startDateTime.Value.Hour;
			val.StartMinute = startDateTime.Value.Minute;
		}
		return val;
	}
}
