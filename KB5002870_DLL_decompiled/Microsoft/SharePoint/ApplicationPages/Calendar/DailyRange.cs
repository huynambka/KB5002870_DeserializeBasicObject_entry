using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class DailyRange : CalendarRange
{
	public DailyRange(DateOptions dateOpt, SimpleDate selectedDate)
		: base(dateOpt, selectedDate)
	{
		m_startDate = selectedDate;
		m_endDate = selectedDate;
		m_jdayStart = SPIntlCal.LocalToJulianDay(dateOpt.CalendarType, ref selectedDate, dateOpt.HijriAdjustment);
		m_jdayEnd = m_jdayStart;
	}
}
