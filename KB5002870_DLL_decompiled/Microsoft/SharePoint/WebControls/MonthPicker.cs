using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class MonthPicker : DatePicker
{
	private const string m_rightCornerFormat = "<div class=\"{0}\"><img src=\"{1}\"></img></div>\r";

	private const string m_yearFormat = " <td class=\"{0}\" nowrap=\"nowrap\" align=\"center\">{1}</td>\r";

	private const string m_line = "<tr><td colspan=\"3\" class=\"ms-picker-line\"></td></tr>\r";

	private const string m_cssClassMonthCenter = "ms-picker-monthcenter";

	private const string m_cssClassMonthCenterOn = "ms-picker-monthcenterOn";

	private const string m_cssClassSelectedMonth = "ms-picker-monthselected";

	private string[] m_MonthNamesShort;

	private string[] m_MonthNamesFull;

	private new void Init()
	{
		m_forwardstr = SPResource.GetString("MonthPickerNextYear");
		m_backstr = SPResource.GetString("MonthPickerPreviousYear");
	}

	public override void RenderAsHtml(StringBuilder str)
	{
		base.Init();
		Init();
		m_MonthInfo = new SimpleDate[m_EndMonthOffset - m_StartMonthOffset + 3];
		SimpleDate simpleDate = m_SelectedDate;
		for (int num = -1; num >= m_StartMonthOffset - 1; num--)
		{
			try
			{
				simpleDate = m_dopt.AddYears(simpleDate, -1);
			}
			catch (ArgumentException)
			{
				simpleDate.Year = -1;
			}
			m_MonthInfo[num - m_StartMonthOffset + 1] = simpleDate;
		}
		for (int num = 0; num <= m_EndMonthOffset + 1; num++)
		{
			simpleDate = m_SelectedDate;
			try
			{
				simpleDate = m_dopt.AddYears(simpleDate, num);
			}
			catch (ArgumentException)
			{
				simpleDate.Year = -1;
			}
			m_MonthInfo[num - m_StartMonthOffset + 1] = simpleDate;
		}
		for (int num = m_StartMonthOffset; num <= m_EndMonthOffset; num++)
		{
			if (m_MonthInfo[num - m_StartMonthOffset + 1].Year > 0)
			{
				RenderYearAsHtml(str, num);
			}
		}
	}

	private void RenderYearAsHtml(StringBuilder str, int offset)
	{
		SimpleDate simpleDate = m_MonthInfo[offset - m_StartMonthOffset + 1];
		str.AppendFormat("\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r", GetDivName(offset), (offset == 0) ? "block" : "none", m_bNeedDirections ? "; direction:rtl " : "");
		str.Append("<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>");
		string headerstring = $" <td class=\"{base.CssClassMonthName}\" nowrap=\"nowrap\" align=\"center\">{string.Format(m_headerformat, m_dopt.GetYearString(simpleDate))}</td>\r";
		RenderPickerHeaderAsHtml(str, offset, headerstring, "monthpicker");
		str.Append($"<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{base.CssClassDatePicker}\">\r");
		RenderMonthAsHtml(str, simpleDate);
		RenderFooterAsHtml(str, 3);
		str.Append("</table>\r");
		str.Append("</div></div>");
		str.Append("</div></div>");
	}

	private string GetMonthStyle(bool isSelected)
	{
		if (!isSelected)
		{
			return "ms-picker-monthcenter";
		}
		return "ms-picker-monthselected";
	}

	private void RenderMonthAsHtml(StringBuilder str, SimpleDate selectedDate)
	{
		SimpleDate di = selectedDate;
		int num2;
		try
		{
			int num = SPIntlCal.DaysInLocalMonth(m_dopt.CalendarType, ref di);
			if (di.Day > num)
			{
				di.Day = num;
			}
			SPIntlCal.LocalToJulianDay(m_dopt.CalendarType, ref di);
			num2 = SPIntlCal.MonthsInLocalYear(m_dopt.CalendarType, ref di);
			m_MonthNamesShort = (m_dopt.isEastAsiaCalendar() ? m_dopt.GetMonthNames(di) : m_dopt.GetMonthNamesAbbreviation(di));
			m_MonthNamesFull = m_dopt.GetMonthNames(di);
		}
		catch (ArgumentException)
		{
			return;
		}
		di.Month = 1;
		SimpleDate simpleDate = di;
		bool flag = false;
		int num3 = num2 % 3;
		int num4 = num2 / 3 + ((num3 > 0) ? 1 : 0);
		str.Append("<tr><td colspan=\"3\" class=\"ms-picker-line\"></td></tr>\r");
		for (int i = 0; i < num4; i++)
		{
			flag = i == num4 - 1;
			str.Append("<tr>\r");
			for (int j = 0; j < 3; j++)
			{
				try
				{
					simpleDate.Day = selectedDate.Day;
					simpleDate.Year = selectedDate.Year;
					simpleDate = base.DateTimeOptions.AddMonths(di, 3 * i + j);
				}
				catch (Exception)
				{
					simpleDate.Year = -1;
				}
				bool flag2 = simpleDate.Month == selectedDate.Month;
				if (flag && num3 == 1)
				{
					str.AppendFormat("<td>&#160;</td>");
				}
				if (simpleDate.Month <= num2 && simpleDate.Year > -1)
				{
					string serializedDayString = GetSerializedDayString(simpleDate);
					string valueToEncode = simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate.Month.ToString("00", CultureInfo.InvariantCulture) + simpleDate.Day.ToString("00", CultureInfo.InvariantCulture);
					str.AppendFormat(base.CellFormatTD, GetMonthStyle(flag2), flag2 ? "ms-picker-monthselected" : "ms-picker-monthcenterOn", SPHttpUtility.EcmaScriptStringLiteralEncode(serializedDayString), SPHttpUtility.HtmlEncode(valueToEncode), SPHttpUtility.HtmlEncode(m_MonthNamesShort[i * 3 + j]), SPHttpUtility.EcmaScriptStringLiteralEncode(base.OnClickScriptHandler), string.Format(CultureInfo.InvariantCulture, " \"{0}\" ", new object[1] { m_MonthNamesFull[i * 3 + j] }), "", m_dopt.GetYearString(simpleDate), base.CellAccessibleClass);
				}
				else
				{
					str.AppendFormat("<td>&#160;</td>");
				}
				if (flag && num3 == 1)
				{
					str.AppendFormat("<td>&#160;</td>");
					str.Append("</tr>\r");
					break;
				}
			}
			str.Append("</tr>\r");
		}
	}
}
