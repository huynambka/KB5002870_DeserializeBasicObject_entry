using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class AjaxCalendarTableRenderer
{
	protected const string c_cssOutDay = "ms-acal-outday";

	private const string c_cssTodayDate = "ms-acal-today";

	private DateOptions m_dateOptions;

	private SPCalendarType m_altCalendar;

	private HtmlTextWriter m_writer;

	protected DateOptions DateOptions => m_dateOptions;

	protected HtmlTextWriter Writer => m_writer;

	internal bool V3UI { get; set; }

	internal bool EnablePeople { get; set; }

	internal bool EnableResource { get; set; }

	internal bool CanUserCreateItem { get; set; }

	internal bool UseShortWeekName { get; set; }

	internal AjaxCalendarTableRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
	{
		m_dateOptions = dateOpt;
		m_altCalendar = alternateCal;
		UseShortWeekName = true;
	}

	internal virtual void Render(StringBuilder sb)
	{
		m_writer = new HtmlTextWriter(new StringWriter(sb, CultureInfo.InvariantCulture));
	}

	protected DateTime ToGregorianDateTime(ref SimpleDate date)
	{
		if (SPCalendarType.Gregorian != m_dateOptions.CalendarType)
		{
			int jDay = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref date);
			SimpleDate di = default(SimpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref di);
			return new DateTime(di.Year, di.Month, di.Day);
		}
		return new DateTime(date.Year, date.Month, date.Day);
	}

	protected void OpenTable(string className, string description)
	{
		m_writer.AddAttribute(HtmlTextWriterAttribute.Class, className);
		m_writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		m_writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		m_writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		m_writer.AddAttribute("summary", description);
		m_writer.RenderBeginTag(HtmlTextWriterTag.Table);
	}

	protected void CloseTable()
	{
		m_writer.RenderEndTag();
	}

	protected virtual string GetDayCellStyle(ref SimpleDate currDateInWeek)
	{
		return null;
	}

	protected string GetDayDivStyle(ref SimpleDate currDateInWeek)
	{
		if (currDateInWeek == m_dateOptions.Today)
		{
			return "ms-acal-today";
		}
		return null;
	}

	protected void RenderDayCell(ref SimpleDate currDateInWeek, string shortWeekName, string longWeekName, string dayEventId)
	{
		string value = string.Empty;
		if (m_altCalendar != SPCalendarType.None && m_altCalendar != m_dateOptions.CalendarType)
		{
			value = GetAltCalendarDate(ref currDateInWeek);
		}
		string dayCellStyle = GetDayCellStyle(ref currDateInWeek);
		if (dayCellStyle != null)
		{
			m_writer.AddAttribute(HtmlTextWriterAttribute.Class, GetDayCellStyle(ref currDateInWeek));
		}
		m_writer.AddAttribute("evtid", dayEventId);
		m_writer.AddAttribute("date", DateOptions.GetShortDateString(currDateInWeek));
		m_writer.RenderBeginTag(HtmlTextWriterTag.Td);
		dayCellStyle = GetDayDivStyle(ref currDateInWeek);
		if (dayCellStyle != null)
		{
			m_writer.AddAttribute(HtmlTextWriterAttribute.Class, dayCellStyle);
		}
		m_writer.RenderBeginTag(HtmlTextWriterTag.Div);
		m_writer.RenderBeginTag(HtmlTextWriterTag.Nobr);
		m_writer.Write(m_dateOptions.GetDayChar(currDateInWeek.Day));
		m_writer.Write(value);
		m_writer.Write(" ");
		RenderWeekName(shortWeekName, longWeekName);
		m_writer.RenderEndTag();
		m_writer.RenderEndTag();
		m_writer.RenderEndTag();
	}

	protected void RenderWeekName(string shortWeekName, string longWeekName)
	{
		if (!string.IsNullOrEmpty(longWeekName))
		{
			if (UseShortWeekName)
			{
				m_writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			m_writer.RenderBeginTag(HtmlTextWriterTag.Span);
			m_writer.Write(longWeekName);
			m_writer.RenderEndTag();
		}
		if (!string.IsNullOrEmpty(shortWeekName))
		{
			if (!UseShortWeekName)
			{
				m_writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			m_writer.RenderBeginTag(HtmlTextWriterTag.Span);
			m_writer.Write(shortWeekName);
			m_writer.RenderEndTag();
		}
	}

	private string GetAltCalendarDate(ref SimpleDate currDateInWeek)
	{
		try
		{
			SimpleDate di = currDateInWeek;
			int num = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref currDateInWeek, m_dateOptions.HijriAdjustment);
			SPIntlCal.JulianDayToLocal(m_altCalendar, num, ref di, m_dateOptions.HijriAdjustment, num);
			return " (" + m_dateOptions.GetDayChar(di.Day, m_altCalendar) + ")";
		}
		catch (ArgumentOutOfRangeException)
		{
			return "";
		}
	}
}
