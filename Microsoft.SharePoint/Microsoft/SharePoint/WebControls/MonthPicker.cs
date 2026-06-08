using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002264 RID: 8804
	internal class MonthPicker : DatePicker
	{
		// Token: 0x060158E9 RID: 88297 RVA: 0x00845977 File Offset: 0x00843B77
		private new void Init()
		{
			this.m_forwardstr = SPResource.GetString("MonthPickerNextYear", new object[0]);
			this.m_backstr = SPResource.GetString("MonthPickerPreviousYear", new object[0]);
		}

		// Token: 0x060158EA RID: 88298 RVA: 0x008459A8 File Offset: 0x00843BA8
		public override void RenderAsHtml(StringBuilder str)
		{
			base.Init();
			this.Init();
			this.m_MonthInfo = new SimpleDate[this.m_EndMonthOffset - this.m_StartMonthOffset + 3];
			SimpleDate simpleDate = this.m_SelectedDate;
			for (int i = -1; i >= this.m_StartMonthOffset - 1; i--)
			{
				try
				{
					simpleDate = this.m_dopt.AddYears(simpleDate, -1);
				}
				catch (ArgumentException)
				{
					simpleDate.Year = -1;
				}
				this.m_MonthInfo[i - this.m_StartMonthOffset + 1] = simpleDate;
			}
			for (int i = 0; i <= this.m_EndMonthOffset + 1; i++)
			{
				simpleDate = this.m_SelectedDate;
				try
				{
					simpleDate = this.m_dopt.AddYears(simpleDate, i);
				}
				catch (ArgumentException)
				{
					simpleDate.Year = -1;
				}
				this.m_MonthInfo[i - this.m_StartMonthOffset + 1] = simpleDate;
			}
			for (int i = this.m_StartMonthOffset; i <= this.m_EndMonthOffset; i++)
			{
				if (this.m_MonthInfo[i - this.m_StartMonthOffset + 1].Year > 0)
				{
					this.RenderYearAsHtml(str, i);
				}
			}
		}

		// Token: 0x060158EB RID: 88299 RVA: 0x00845AD4 File Offset: 0x00843CD4
		private void RenderYearAsHtml(StringBuilder str, int offset)
		{
			SimpleDate simpleDate = this.m_MonthInfo[offset - this.m_StartMonthOffset + 1];
			str.AppendFormat("\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r", base.GetDivName(offset), (offset == 0) ? "block" : "none", this.m_bNeedDirections ? "; direction:rtl " : "");
			str.Append("<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>");
			string text = string.Format(" <td class=\"{0}\" nowrap=\"nowrap\" align=\"center\">{1}</td>\r", base.CssClassMonthName, string.Format(this.m_headerformat, this.m_dopt.GetYearString(simpleDate)));
			base.RenderPickerHeaderAsHtml(str, offset, text, "monthpicker");
			str.Append(string.Format("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{0}\">\r", base.CssClassDatePicker));
			this.RenderMonthAsHtml(str, simpleDate);
			base.RenderFooterAsHtml(str, 3);
			str.Append("</table>\r");
			str.Append("</div></div>");
			str.Append("</div></div>");
		}

		// Token: 0x060158EC RID: 88300 RVA: 0x00845BC0 File Offset: 0x00843DC0
		private string GetMonthStyle(bool isSelected)
		{
			if (!isSelected)
			{
				return "ms-picker-monthcenter";
			}
			return "ms-picker-monthselected";
		}

		// Token: 0x060158ED RID: 88301 RVA: 0x00845BD0 File Offset: 0x00843DD0
		private void RenderMonthAsHtml(StringBuilder str, SimpleDate selectedDate)
		{
			SimpleDate simpleDate = selectedDate;
			int num2;
			try
			{
				int num = SPIntlCal.DaysInLocalMonth(this.m_dopt.CalendarType, ref simpleDate);
				if (simpleDate.Day > num)
				{
					simpleDate.Day = num;
				}
				SPIntlCal.LocalToJulianDay(this.m_dopt.CalendarType, ref simpleDate);
				num2 = SPIntlCal.MonthsInLocalYear(this.m_dopt.CalendarType, ref simpleDate);
				this.m_MonthNamesShort = (this.m_dopt.isEastAsiaCalendar() ? this.m_dopt.GetMonthNames(simpleDate) : this.m_dopt.GetMonthNamesAbbreviation(simpleDate));
				this.m_MonthNamesFull = this.m_dopt.GetMonthNames(simpleDate);
			}
			catch (ArgumentException)
			{
				return;
			}
			simpleDate.Month = 1;
			SimpleDate simpleDate2 = simpleDate;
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
						simpleDate2.Day = selectedDate.Day;
						simpleDate2.Year = selectedDate.Year;
						simpleDate2 = base.DateTimeOptions.AddMonths(simpleDate, 3 * i + j);
					}
					catch (Exception)
					{
						simpleDate2.Year = -1;
					}
					bool flag2 = simpleDate2.Month == selectedDate.Month;
					if (flag && num3 == 1)
					{
						str.AppendFormat("<td>&#160;</td>", new object[0]);
					}
					if (simpleDate2.Month <= num2 && simpleDate2.Year > -1)
					{
						string serializedDayString = base.GetSerializedDayString(simpleDate2);
						string text = simpleDate2.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate2.Month.ToString("00", CultureInfo.InvariantCulture) + simpleDate2.Day.ToString("00", CultureInfo.InvariantCulture);
						str.AppendFormat(base.CellFormatTD, new object[]
						{
							this.GetMonthStyle(flag2),
							flag2 ? "ms-picker-monthselected" : "ms-picker-monthcenterOn",
							SPHttpUtility.EcmaScriptStringLiteralEncode(serializedDayString),
							SPHttpUtility.HtmlEncode(text),
							SPHttpUtility.HtmlEncode(this.m_MonthNamesShort[i * 3 + j]),
							SPHttpUtility.EcmaScriptStringLiteralEncode(base.OnClickScriptHandler),
							string.Format(CultureInfo.InvariantCulture, " \"{0}\" ", new object[] { this.m_MonthNamesFull[i * 3 + j] }),
							"",
							this.m_dopt.GetYearString(simpleDate2),
							base.CellAccessibleClass
						});
					}
					else
					{
						str.AppendFormat("<td>&#160;</td>", new object[0]);
					}
					if (flag && num3 == 1)
					{
						str.AppendFormat("<td>&#160;</td>", new object[0]);
						str.Append("</tr>\r");
						break;
					}
				}
				str.Append("</tr>\r");
			}
		}

		// Token: 0x0400DEC3 RID: 57027
		private const string m_rightCornerFormat = "<div class=\"{0}\"><img src=\"{1}\"></img></div>\r";

		// Token: 0x0400DEC4 RID: 57028
		private const string m_yearFormat = " <td class=\"{0}\" nowrap=\"nowrap\" align=\"center\">{1}</td>\r";

		// Token: 0x0400DEC5 RID: 57029
		private const string m_line = "<tr><td colspan=\"3\" class=\"ms-picker-line\"></td></tr>\r";

		// Token: 0x0400DEC6 RID: 57030
		private const string m_cssClassMonthCenter = "ms-picker-monthcenter";

		// Token: 0x0400DEC7 RID: 57031
		private const string m_cssClassMonthCenterOn = "ms-picker-monthcenterOn";

		// Token: 0x0400DEC8 RID: 57032
		private const string m_cssClassSelectedMonth = "ms-picker-monthselected";

		// Token: 0x0400DEC9 RID: 57033
		private string[] m_MonthNamesShort;

		// Token: 0x0400DECA RID: 57034
		private string[] m_MonthNamesFull;
	}
}
