using System;
using System.Collections;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D3C RID: 3388
	internal class WeeklyCalendarRenderer : DetailCalendarRenderer
	{
		// Token: 0x0600909B RID: 37019 RVA: 0x003EA749 File Offset: 0x003E8949
		public WeeklyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
			this.m_range = new WeeklyRange(dateOpt, dateOpt.SelectedDate);
		}

		// Token: 0x0600909C RID: 37020 RVA: 0x003EA768 File Offset: 0x003E8968
		internal override void Render(StringBuilder sb)
		{
			base.Render(sb);
			IList weekDaysArray = this.m_range.WeekDaysArray;
			base.OpenTable("ms-acal-detail", SPResource.GetString("CalendarWeekSummaryText", new object[0]));
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-week-top");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderEndTag();
			for (int i = 0; i < weekDaysArray.Count; i++)
			{
				SimpleDate simpleDate = (SimpleDate)weekDaysArray[i];
				string dateString = base.DateOptions.GetDateString(simpleDate, SPResource.GetString("ShortDayOfWeekFormat", new object[0]));
				string text = base.DateOptions.DayNames[(i + base.DateOptions.FirstDayOfWeek) % 7];
				base.RenderDayCell(ref simpleDate, dateString, text, "day");
			}
			base.Writer.RenderEndTag();
			base.RenderBodyRows(this.m_range.StartJulianDay);
			base.CloseTable();
		}

		// Token: 0x17002B59 RID: 11097
		// (get) Token: 0x0600909D RID: 37021 RVA: 0x003EA864 File Offset: 0x003E8A64
		protected override int NumberOfDays
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x04005118 RID: 20760
		private const string c_cssWeekTop = "ms-acal-week-top";

		// Token: 0x04005119 RID: 20761
		private WeeklyRange m_range;
	}
}
