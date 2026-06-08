using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D3B RID: 3387
	internal class DailyCalendarRenderer : DetailCalendarRenderer
	{
		// Token: 0x06009098 RID: 37016 RVA: 0x003EA608 File Offset: 0x003E8808
		public DailyCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
			SimpleDate selectedDate = base.DateOptions.SelectedDate;
			this.m_jday = SPIntlCal.LocalToJulianDay(base.DateOptions.CalendarType, ref selectedDate, base.DateOptions.HijriAdjustment);
		}

		// Token: 0x06009099 RID: 37017 RVA: 0x003EA64C File Offset: 0x003E884C
		internal override void Render(StringBuilder sb)
		{
			base.Render(sb);
			base.OpenTable("ms-acal-detail", SPResource.GetString("CalendarDailySummaryText", new object[0]));
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderEndTag();
			SimpleDate selectedDate = base.DateOptions.SelectedDate;
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-day-top");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			string dayDivStyle = base.GetDayDivStyle(ref selectedDate);
			if (dayDivStyle != null)
			{
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, dayDivStyle);
			}
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
			base.Writer.Write(base.DateOptions.DayNames[(this.m_jday + 1) % 7]);
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
			base.RenderBodyRows(this.m_jday);
			base.CloseTable();
		}

		// Token: 0x17002B58 RID: 11096
		// (get) Token: 0x0600909A RID: 37018 RVA: 0x003EA746 File Offset: 0x003E8946
		protected override int NumberOfDays
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x04005116 RID: 20758
		private const string c_cssDayTop = "ms-acal-day-top";

		// Token: 0x04005117 RID: 20759
		private int m_jday;
	}
}
