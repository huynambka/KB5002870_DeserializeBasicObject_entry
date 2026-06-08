using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class DailyGroupCalendarRenderer : DetailCalendarRenderer
{
	private const string c_cssDayGroupRow = "ms-acal-daygroup-row";

	private const string c_cssDayGroupHeader = "ms-acal-daygroup-head";

	private const string c_cssDayGroupHeader2 = "ms-acal-daygroup-head2";

	private const string c_cssDayGroupTable = "ms-acal-daygroup";

	private const string c_cssDayGroupCellTime = "ms-acal-daygroup-time";

	private int m_jday;

	private string layoutsFolder = SPUtility.ContextLayoutsFolder;

	protected override int NumberOfDays => 1;

	internal string EntityName { get; set; }

	public DailyGroupCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
		SimpleDate di = base.DateOptions.SelectedDate;
		m_jday = SPIntlCal.LocalToJulianDay(base.DateOptions.CalendarType, ref di, base.DateOptions.HijriAdjustment);
	}

	internal override void Render(StringBuilder sb)
	{
		base.Render(sb);
		OpenTable("ms-acal-daygroup", SPResource.GetString("CalendarDailySummaryText"));
		RenderTimeHeaders();
		RenderItemCells();
		RenderControlRow();
		CloseTable();
	}

	private void RenderControlRow()
	{
		if (base.V3UI)
		{
			base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		}
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-row");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		EntityRenderer.RenderSelector(base.Writer, base.EnablePeople, base.EnableResource, layoutsFolder);
		RenderEmptyItemCell();
		base.Writer.RenderEndTag();
	}

	private void RenderTimeHeaders()
	{
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-head");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		for (int i = 0; i < 24; i++)
		{
			if (!IsHourVisible(i))
			{
				base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-time");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (base.CanUserCreateItem)
			{
				base.Writer.AddAttribute("evtid", "click_time");
				base.Writer.AddAttribute("href", "javascript:void(0);");
				base.Writer.AddAttribute("time", i.ToString(CultureInfo.InvariantCulture));
				base.Writer.RenderBeginTag(HtmlTextWriterTag.A);
				RenderTime(i);
				base.Writer.RenderEndTag();
			}
			else
			{
				RenderTime(i);
			}
			base.Writer.RenderEndTag();
		}
		base.Writer.RenderEndTag();
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-head2");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
		base.Writer.RenderEndTag();
		for (int j = 0; j < 24; j++)
		{
			for (int k = 0; k < 2; k++)
			{
				if (!IsHourVisible(j))
				{
					base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
				base.Writer.RenderEndTag();
			}
		}
		base.Writer.RenderEndTag();
	}

	private void RenderItemCells()
	{
		base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-row");
		base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		EntityRenderer.RenderEntityCell(base.Writer, EntityName, base.V3UI, layoutsFolder);
		RenderEmptyItemCell();
		base.Writer.RenderEndTag();
	}

	private void RenderEmptyItemCell()
	{
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				if (!IsHourVisible(i))
				{
					base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				string value = ((j == 0) ? "ms-acal-hour00" : "ms-acal-hour30");
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, value);
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (!base.DateOptions.IsWorkDay((m_jday + 1) % 7) || !IsWorkHour(i))
				{
					base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
				}
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.Writer.RenderEndTag();
				base.Writer.RenderEndTag();
			}
		}
	}
}
