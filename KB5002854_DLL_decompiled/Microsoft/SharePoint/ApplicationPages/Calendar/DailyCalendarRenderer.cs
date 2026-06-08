using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class DailyCalendarRenderer : DetailCalendarRenderer
{
	private const string c_cssDayTop = "ms-acal-day-top";

	private int m_jday;

	protected override int NumberOfDays => 1;

	public DailyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
		SimpleDate di = base.DateOptions.SelectedDate;
		m_jday = SPIntlCal.LocalToJulianDay(base.DateOptions.CalendarType, ref di, base.DateOptions.HijriAdjustment);
	}

	internal override void Render(StringBuilder sb)
	{
		base.Render(sb);
		OpenTable("ms-acal-detail", SPResource.GetString("CalendarDailySummaryText"));
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		SimpleDate currDateInWeek = base.DateOptions.SelectedDate;
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-day-top");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		string dayDivStyle = GetDayDivStyle(ref currDateInWeek);
		if (dayDivStyle != null)
		{
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, dayDivStyle);
		}
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Writer.Write(base.DateOptions.DayNames[(m_jday + 1) % 7]);
		base.Writer.RenderEndTag();
		base.Writer.RenderEndTag();
		base.Writer.RenderEndTag();
		RenderBodyRows(m_jday);
		CloseTable();
	}
}
