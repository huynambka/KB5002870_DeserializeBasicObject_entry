using System.Collections;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class WeeklyGroupCalendarRenderer : SummaryTableRenderer
{
	private const string c_cssTableStyle = "ms-acal-weekgroup";

	private const string c_cssTopDayStyle = "ms-acal-weekgroup-top";

	private const string c_cssWeekGroupRowStyle = "ms-acal-weekgroup-row";

	private WeeklyRange m_range;

	private string layoutsFolder = SPUtility.ContextLayoutsFolder;

	internal string EntityName { get; set; }

	internal WeeklyGroupCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
		m_range = new WeeklyRange(dateOpt, dateOpt.SelectedDate);
	}

	internal override void Render(StringBuilder sb)
	{
		base.Render(sb);
		IList weekDaysArray = m_range.WeekDaysArray;
		OpenTable("ms-acal-weekgroup", SPResource.GetString("CalendarWeekSummaryText"));
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-top");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		EntityRenderer.RenderEntityHeader(base.Writer);
		for (int i = 0; i < weekDaysArray.Count; i++)
		{
			SimpleDate currDateInWeek = (SimpleDate)weekDaysArray[i];
			string dateString = base.DateOptions.GetDateString(currDateInWeek, SPResource.GetString("ShortDayOfWeekFormat"));
			string longWeekName = base.DateOptions.DayNames[(i + base.DateOptions.FirstDayOfWeek) % 7];
			RenderDayCell(ref currDateInWeek, dateString, longWeekName, "daygroup");
		}
		base.Writer.RenderEndTag();
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-row");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		EntityRenderer.RenderEntityCell(base.Writer, EntityName, base.V3UI, layoutsFolder);
		for (int j = 0; j < weekDaysArray.Count; j++)
		{
			SimpleDate currDateInWeek2 = (SimpleDate)weekDaysArray[j];
			RenderItemCell(ref currDateInWeek2, m_range.StartJulianDay + j);
		}
		base.Writer.RenderEndTag();
		if (base.V3UI)
		{
			base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		}
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-row");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		EntityRenderer.RenderSelector(base.Writer, base.EnablePeople, base.EnableResource, layoutsFolder);
		for (int k = 0; k < weekDaysArray.Count; k++)
		{
			SimpleDate currDateInWeek3 = (SimpleDate)weekDaysArray[k];
			RenderItemCell(ref currDateInWeek3, m_range.StartJulianDay + k);
		}
		base.Writer.RenderEndTag();
		CloseTable();
	}

	private void RenderItemCell(ref SimpleDate currDateInWeek, int jday)
	{
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
		string itemCellStyle = GetItemCellStyle(ref currDateInWeek, jday);
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, itemCellStyle);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
		base.Writer.RenderEndTag();
		base.Writer.RenderEndTag();
	}

	private string GetItemCellStyle(ref SimpleDate currDateInWeek, int jday)
	{
		bool flag = base.DateOptions.IsWorkDay((jday + 1) % 7);
		string dayStyle = GetDayStyle(ToGregorianDateTime(ref currDateInWeek).DayOfWeek);
		if (!flag)
		{
			return dayStyle = "ms-acal-outday " + dayStyle;
		}
		return dayStyle;
	}
}
