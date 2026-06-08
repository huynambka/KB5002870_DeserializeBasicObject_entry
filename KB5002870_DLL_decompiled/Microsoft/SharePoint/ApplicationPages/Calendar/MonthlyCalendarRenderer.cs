using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class MonthlyCalendarRenderer : SummaryTableRenderer
{
	private const string c_cssMonthTop = "ms-acal-month-top";

	private const string c_cssWeekSel = "ms-acal-month-weeksel";

	private const string c_cssTableStyle = "ms-acal-month";

	private MonthlyRange m_range;

	internal MonthlyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
		m_range = new MonthlyRange(base.DateOptions, base.DateOptions.SelectedDate);
	}

	internal override void Render(StringBuilder sb)
	{
		base.Render(sb);
		OpenTable("ms-acal-month", SPResource.GetString("CalendarMonthSummaryText"));
		RenderWeekDayNames();
		SimpleDate dateCur = m_range.StartDate;
		for (int i = 0; i < m_range.WeekCount; i++)
		{
			m_range.AdjustCurrentDate(ref dateCur, i, 0);
			SimpleDate currDateInWeek = dateCur;
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-summary-dayrow");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			RenderMonthlyWeekTab(ref currDateInWeek);
			int num = 0;
			while (num < 7)
			{
				m_range.AdjustCurrentDate(ref currDateInWeek, i, num);
				RenderDayCell(ref currDateInWeek, string.Empty, string.Empty, "day");
				num++;
				currDateInWeek.Day++;
			}
			base.Writer.RenderEndTag();
			currDateInWeek = dateCur;
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-summary-itemrow");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			int num2 = 0;
			while (num2 < 7)
			{
				m_range.AdjustCurrentDate(ref currDateInWeek, i, num2);
				RenderItemCell(ref currDateInWeek);
				num2++;
				currDateInWeek.Day++;
			}
			base.Writer.RenderEndTag();
			dateCur = currDateInWeek;
		}
		CloseTable();
	}

	private void RenderItemCell(ref SimpleDate currDateInWeek)
	{
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
		DateTime dateTime = ToGregorianDateTime(ref currDateInWeek);
		string value = ((!IsOutDay(ref currDateInWeek)) ? GetDayStyle(dateTime.DayOfWeek) : "ms-acal-outday");
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, value);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Writer.RenderEndTag();
		base.Writer.RenderEndTag();
	}

	private void RenderMonthlyWeekTab(ref SimpleDate currDateInWeek)
	{
		SimpleDate dt = currDateInWeek;
		SimpleDate dt2 = base.DateOptions.AddDays(currDateInWeek, 6);
		string value = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2]
		{
			base.DateOptions.GetMonthDayDateString(dt),
			base.DateOptions.GetMonthDayDateString(dt2)
		});
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Title, value);
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, "2");
		base.Writer.AddAttribute("evtid", "week");
		base.Writer.AddAttribute("date", base.DateOptions.GetShortDateString(currDateInWeek));
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-month-weeksel");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Writer.RenderEndTag();
		base.Writer.RenderEndTag();
	}

	private void RenderWeekDayNames()
	{
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		SimpleDate dateCur = m_range.StartDate;
		int num = 0;
		while (num < 7)
		{
			m_range.AdjustCurrentDate(ref dateCur, 0, num);
			string value = base.DateOptions.DayNames[(num + base.DateOptions.FirstDayOfWeek) % 7];
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-month-top");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Nobr);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
			base.Writer.Write(value);
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
			num++;
			dateCur.Day++;
		}
		base.Writer.RenderEndTag();
	}

	private bool IsOutDay(ref SimpleDate currDateInWeek)
	{
		return currDateInWeek.Month != base.DateOptions.SelectedDate.Month;
	}
}
