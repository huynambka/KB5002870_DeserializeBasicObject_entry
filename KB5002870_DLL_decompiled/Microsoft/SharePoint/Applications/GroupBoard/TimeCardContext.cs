using System;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimeCardContext
{
	private NameValueCollection m_querys;

	private string m_absPath;

	public DateTime NextMonth => AddMonth(1);

	public DateTime PrevMonth => AddMonth(-1);

	public string NextMonthQuery
	{
		get
		{
			string qstring = GroupBoardUtility.BuildQueryString(m_querys);
			return GroupBoardUtility.SetQueryString(qstring, "GbwSelectedDate", NextMonth.Ticks.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string PrevMonthQuery
	{
		get
		{
			string qstring = GroupBoardUtility.BuildQueryString(m_querys);
			return GroupBoardUtility.SetQueryString(qstring, "GbwSelectedDate", PrevMonth.Ticks.ToString(CultureInfo.InvariantCulture));
		}
	}

	public bool IsDataSheetView => m_absPath.EndsWith("PersonalViews.aspx", StringComparison.Ordinal);

	public Guid ViewId
	{
		get
		{
			if (!IsDataSheetView || m_querys == null || string.IsNullOrEmpty(m_querys["ShowWebPart"]))
			{
				return Guid.Empty;
			}
			return new Guid(m_querys["ShowWebPart"]);
		}
	}

	public TimeCardContext(string absPath, NameValueCollection querys)
	{
		m_querys = querys;
		m_absPath = absPath;
	}

	public DateTime QueryDate()
	{
		string value = m_querys["GbwSelectedDate"];
		if (string.IsNullOrEmpty(value))
		{
			return DateTime.Now;
		}
		try
		{
			long ticks = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			return new DateTime(ticks);
		}
		catch (FormatException)
		{
			return DateTime.Now;
		}
	}

	private DateTime AddMonth(int months)
	{
		DateOptions dateOptions = SPContext.Current.RegionalSettings.DateOptions;
		DateTime dateTime = QueryDate();
		SimpleDate di = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
		if (dateOptions.CalendarType != SPCalendarType.Gregorian)
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
			SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, jDay, ref di, dateOptions.HijriAdjustment);
		}
		di = dateOptions.AddMonths(di, months);
		if (dateOptions.CalendarType != SPCalendarType.Gregorian)
		{
			int jDay2 = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref di);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay2, ref di);
		}
		return new DateTime(di.Year, di.Month, di.Day);
	}
}
