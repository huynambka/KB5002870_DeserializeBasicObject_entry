using System.Collections;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class WeeklyCalendarRenderer : DetailCalendarRenderer
{
	private const string c_cssWeekTop = "ms-acal-week-top";

	private WeeklyRange m_range;

	protected override int NumberOfDays => 7;

	public WeeklyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
		m_range = new WeeklyRange(dateOpt, dateOpt.SelectedDate);
	}

	internal override void Render(StringBuilder sb)
	{
		base.Render(sb);
		IList weekDaysArray = m_range.WeekDaysArray;
		OpenTable("ms-acal-detail", SPResource.GetString("CalendarWeekSummaryText"));
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-week-top");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		for (int i = 0; i < weekDaysArray.Count; i++)
		{
			SimpleDate currDateInWeek = (SimpleDate)weekDaysArray[i];
			string dateString = base.DateOptions.GetDateString(currDateInWeek, SPResource.GetString("ShortDayOfWeekFormat"));
			string longWeekName = base.DateOptions.DayNames[(i + base.DateOptions.FirstDayOfWeek) % 7];
			RenderDayCell(ref currDateInWeek, dateString, longWeekName, "day");
		}
		base.Writer.RenderEndTag();
		RenderBodyRows(m_range.StartJulianDay);
		CloseTable();
	}
}
