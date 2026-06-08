using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal abstract class CalendarRange
{
	protected DateOptions m_DateOptions;

	protected SimpleDate m_SelectedDate;

	protected SimpleDate m_startDate;

	protected SimpleDate m_endDate;

	protected int m_jdayStart;

	protected int m_jdayEnd;

	internal SimpleDate StartDate => m_startDate;

	internal SimpleDate EndDate => m_endDate;

	internal int StartJulianDay => m_jdayStart;

	internal int EndJulianDay => m_jdayEnd;

	internal static CalendarRange CreateRange(string viewType, DateOptions dateOpt)
	{
		switch (viewType)
		{
		case "weekgroup":
		case "week":
			return new WeeklyRange(dateOpt, dateOpt.SelectedDate);
		case "daygroup":
		case "day":
			return new DailyRange(dateOpt, dateOpt.SelectedDate);
		default:
			return new MonthlyRange(dateOpt, dateOpt.SelectedDate);
		}
	}

	internal static CalendarRange CreateRange(string viewScope, string selectedDate)
	{
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
		string localeId = regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture);
		string workWeek = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
		string firstDayOfWeek = regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
		string hijriAdjustment = regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
		string timeZoneSpan = SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString();
		DateOptions dateOpt = new DateOptions(localeId, calendarType, workWeek, firstDayOfWeek, hijriAdjustment, timeZoneSpan, selectedDate);
		return CreateRange(viewScope, dateOpt);
	}

	protected CalendarRange(DateOptions dateOpt, SimpleDate selectedDate)
	{
		m_DateOptions = dateOpt;
		m_SelectedDate = selectedDate;
	}
}
