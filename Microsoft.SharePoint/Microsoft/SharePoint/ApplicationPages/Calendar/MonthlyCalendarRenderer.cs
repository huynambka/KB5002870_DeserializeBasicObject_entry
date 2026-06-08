using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D38 RID: 3384
	internal class MonthlyCalendarRenderer : SummaryTableRenderer
	{
		// Token: 0x06009079 RID: 36985 RVA: 0x003E99FE File Offset: 0x003E7BFE
		internal MonthlyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
			this.m_range = new MonthlyRange(base.DateOptions, base.DateOptions.SelectedDate);
		}

		// Token: 0x0600907A RID: 36986 RVA: 0x003E9A24 File Offset: 0x003E7C24
		internal override void Render(StringBuilder sb)
		{
			base.Render(sb);
			base.OpenTable("ms-acal-month", SPResource.GetString("CalendarMonthSummaryText", new object[0]));
			this.RenderWeekDayNames();
			SimpleDate simpleDate = this.m_range.StartDate;
			for (int i = 0; i < this.m_range.WeekCount; i++)
			{
				this.m_range.AdjustCurrentDate(ref simpleDate, i, 0);
				SimpleDate simpleDate2 = simpleDate;
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-summary-dayrow");
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				this.RenderMonthlyWeekTab(ref simpleDate2);
				int j = 0;
				while (j < 7)
				{
					this.m_range.AdjustCurrentDate(ref simpleDate2, i, j);
					base.RenderDayCell(ref simpleDate2, string.Empty, string.Empty, "day");
					j++;
					simpleDate2.Day++;
				}
				base.Writer.RenderEndTag();
				simpleDate2 = simpleDate;
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-summary-itemrow");
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				int k = 0;
				while (k < 7)
				{
					this.m_range.AdjustCurrentDate(ref simpleDate2, i, k);
					this.RenderItemCell(ref simpleDate2);
					k++;
					simpleDate2.Day++;
				}
				base.Writer.RenderEndTag();
				simpleDate = simpleDate2;
			}
			base.CloseTable();
		}

		// Token: 0x0600907B RID: 36987 RVA: 0x003E9B70 File Offset: 0x003E7D70
		private void RenderItemCell(ref SimpleDate currDateInWeek)
		{
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
			DateTime dateTime = base.ToGregorianDateTime(ref currDateInWeek);
			string text;
			if (this.IsOutDay(ref currDateInWeek))
			{
				text = "ms-acal-outday";
			}
			else
			{
				text = base.GetDayStyle(dateTime.DayOfWeek);
			}
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
		}

		// Token: 0x0600907C RID: 36988 RVA: 0x003E9BE4 File Offset: 0x003E7DE4
		private void RenderMonthlyWeekTab(ref SimpleDate currDateInWeek)
		{
			SimpleDate simpleDate = currDateInWeek;
			SimpleDate simpleDate2 = base.DateOptions.AddDays(currDateInWeek, 6);
			string text = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[]
			{
				base.DateOptions.GetMonthDayDateString(simpleDate),
				base.DateOptions.GetMonthDayDateString(simpleDate2)
			});
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Title, text);
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, "2");
			base.Writer.AddAttribute("evtid", "week");
			base.Writer.AddAttribute("date", base.DateOptions.GetShortDateString(currDateInWeek));
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-month-weeksel");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
		}

		// Token: 0x0600907D RID: 36989 RVA: 0x003E9CDC File Offset: 0x003E7EDC
		private void RenderWeekDayNames()
		{
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderEndTag();
			SimpleDate startDate = this.m_range.StartDate;
			int i = 0;
			while (i < 7)
			{
				this.m_range.AdjustCurrentDate(ref startDate, 0, i);
				string text = base.DateOptions.DayNames[(i + base.DateOptions.FirstDayOfWeek) % 7];
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-month-top");
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Nobr);
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
				base.Writer.Write(text);
				base.Writer.RenderEndTag();
				base.Writer.RenderEndTag();
				base.Writer.RenderEndTag();
				i++;
				startDate.Day++;
			}
			base.Writer.RenderEndTag();
		}

		// Token: 0x0600907E RID: 36990 RVA: 0x003E9DD8 File Offset: 0x003E7FD8
		private bool IsOutDay(ref SimpleDate currDateInWeek)
		{
			return currDateInWeek.Month != base.DateOptions.SelectedDate.Month;
		}

		// Token: 0x04005102 RID: 20738
		private const string c_cssMonthTop = "ms-acal-month-top";

		// Token: 0x04005103 RID: 20739
		private const string c_cssWeekSel = "ms-acal-month-weeksel";

		// Token: 0x04005104 RID: 20740
		private const string c_cssTableStyle = "ms-acal-month";

		// Token: 0x04005105 RID: 20741
		private MonthlyRange m_range;
	}
}
