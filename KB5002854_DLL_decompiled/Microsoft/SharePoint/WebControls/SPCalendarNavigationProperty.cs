using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class SPCalendarNavigationProperty
{
	private DateOptions m_DateOptions;

	private DateOptions m_AlternateDateOptions;

	private SPCalendarType m_alternateCalendarType;

	private SPCalendarType m_calendarType;

	private string m_direction;

	private string m_viewType;

	private string m_selectedDate;

	private SPCalendarType AlternateCalendarType => m_alternateCalendarType;

	private SPCalendarType CalendarType => m_calendarType;

	private string Direction => m_direction;

	private string ViewType => m_viewType;

	public string HeaderDate
	{
		get
		{
			DateOptions dateOptions = getDateOptions();
			DateOptions alternateDateOptions = getAlternateDateOptions();
			bool flag = AlternateCalendarType != SPCalendarType.None;
			bool flag2 = dateOptions.isEastAsiaCalendar();
			bool flag3 = flag && alternateDateOptions.isEastAsiaCalendar();
			SimpleDate di = dateOptions.SelectedDate;
			string text;
			string text2;
			if (string.IsNullOrEmpty(Direction))
			{
				text = "<span dir=\"rtl\">";
				text2 = "</span>";
			}
			else
			{
				text = "";
				text2 = "";
			}
			if (AlternateCalendarType != SPCalendarType.None && AlternateCalendarType != CalendarType)
			{
				try
				{
					int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref di, m_DateOptions.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(AlternateCalendarType, num, ref di, m_DateOptions.HijriAdjustment, num);
				}
				catch (ArgumentException)
				{
					flag = false;
				}
			}
			switch (ViewType)
			{
			case "day":
			case "daygroup":
				return SPHttpUtility.NoEncode(dateOptions.GetDowLongDateString(dateOptions.SelectedDate) + (flag ? (" " + text + "(" + alternateDateOptions.GetDowLongDateString(di) + ")" + text2) : ""));
			case "week":
			case "weekgroup":
			{
				SimpleDate di2 = dateOptions.SelectedDate;
				SimpleDate di3 = dateOptions.SelectedDate;
				int num2 = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
				int num3 = (num2 + 1) % 7;
				int firstDayOfWeek = m_DateOptions.FirstDayOfWeek;
				int num4 = 0;
				int num5 = num2;
				if (num3 != firstDayOfWeek)
				{
					num4 = (num3 - firstDayOfWeek + 7) % 7;
					num5 -= num4;
				}
				try
				{
					SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, num5, ref di2, m_DateOptions.HijriAdjustment);
				}
				catch
				{
				}
				int jDay = num5 + 7 - 1;
				SimpleDate di4 = dateOptions.SelectedDate;
				SimpleDate di5 = dateOptions.SelectedDate;
				try
				{
					SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, jDay, ref di4, m_DateOptions.HijriAdjustment);
				}
				catch
				{
				}
				if (flag)
				{
					try
					{
						SPIntlCal.JulianDayToLocal(AlternateCalendarType, num5, ref di3, m_DateOptions.HijriAdjustment);
						SPIntlCal.JulianDayToLocal(AlternateCalendarType, jDay, ref di5, m_DateOptions.HijriAdjustment);
					}
					catch (ArgumentException)
					{
						flag = false;
					}
				}
				bool flag4 = di2.Year != di4.Year;
				string format = ((!flag2) ? (flag4 ? "{0} {2} - {1} {3}" : "{0} - {1} {3}") : (flag4 ? "{2} {0} - {3} {1}" : "{3} {0} - {1}"));
				string format2 = ((!flag3) ? (flag4 ? "{0} {2} - {1} {3}" : "{0} - {1} {3}") : (flag4 ? "{2} {0} - {3} {1}" : "{3} {0} - {1}"));
				return SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, format, dateOptions.GetMonthDayDateString(di2), dateOptions.GetMonthDayDateString(di4), dateOptions.GetYearString(di2), dateOptions.GetYearString(di4)) + (flag ? (" " + text + "(" + string.Format(CultureInfo.InvariantCulture, format2, alternateDateOptions.GetMonthDayDateString(di3), alternateDateOptions.GetMonthDayDateString(di5), alternateDateOptions.GetYearString(di3), alternateDateOptions.GetYearString(di5)) + ")" + text2) : ""));
			}
			default:
				return SPHttpUtility.NoEncode(dateOptions.GetMonthYearString(dateOptions.SelectedDate) + (flag ? (" " + text + "(" + alternateDateOptions.GetMonthYearString(di) + ")" + text) : ""));
			}
		}
	}

	public string PreviousDate => getNavigationDate(!string.IsNullOrEmpty(Direction));

	public string NextDate => getNavigationDate(string.IsNullOrEmpty(Direction) ? true : false);

	public SPCalendarNavigationProperty(DateOptions dateOptions, DateOptions alternateDateOptions, SPCalendarType calendarType, SPCalendarType alternateCalendarType, string direction, string viewType, string selectedDate)
	{
		m_DateOptions = dateOptions;
		m_AlternateDateOptions = alternateDateOptions;
		m_alternateCalendarType = alternateCalendarType;
		m_calendarType = calendarType;
		m_direction = direction;
		m_viewType = viewType;
		m_selectedDate = selectedDate;
	}

	private DateOptions getAlternateDateOptions()
	{
		return m_AlternateDateOptions;
	}

	private DateOptions getDateOptions()
	{
		return m_DateOptions;
	}

	private string getNavigationDate(bool bNext)
	{
		int num = (bNext ? 1 : (-1));
		DateOptions dateOptions = getDateOptions();
		string result = string.Empty;
		switch (ViewType)
		{
		case "day":
		case "daygroup":
			try
			{
				result = dateOptions.GetShortDateString(dateOptions.AddDays(dateOptions.SelectedDate, string.IsNullOrEmpty(Direction) ? num : (-num)));
			}
			catch
			{
			}
			break;
		case "week":
		case "weekgroup":
			try
			{
				result = dateOptions.GetShortDateString(dateOptions.AddDays(dateOptions.SelectedDate, string.IsNullOrEmpty(Direction) ? (num * 7) : (-num * 7)));
			}
			catch
			{
			}
			break;
		default:
			try
			{
				result = dateOptions.GetShortDateString(dateOptions.AddMonths(dateOptions.SelectedDate, string.IsNullOrEmpty(Direction) ? num : (-num)));
			}
			catch
			{
			}
			break;
		}
		return result;
	}
}
