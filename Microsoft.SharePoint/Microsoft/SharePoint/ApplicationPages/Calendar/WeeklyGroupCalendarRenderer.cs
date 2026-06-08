using System;
using System.Collections;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D37 RID: 3383
	internal class WeeklyGroupCalendarRenderer : SummaryTableRenderer
	{
		// Token: 0x06009073 RID: 36979 RVA: 0x003E9730 File Offset: 0x003E7930
		internal WeeklyGroupCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
			this.m_range = new WeeklyRange(dateOpt, dateOpt.SelectedDate);
		}

		// Token: 0x17002B51 RID: 11089
		// (get) Token: 0x06009074 RID: 36980 RVA: 0x003E9757 File Offset: 0x003E7957
		// (set) Token: 0x06009075 RID: 36981 RVA: 0x003E975F File Offset: 0x003E795F
		internal string EntityName { get; set; }

		// Token: 0x06009076 RID: 36982 RVA: 0x003E9768 File Offset: 0x003E7968
		internal override void Render(StringBuilder sb)
		{
			base.Render(sb);
			IList weekDaysArray = this.m_range.WeekDaysArray;
			base.OpenTable("ms-acal-weekgroup", SPResource.GetString("CalendarWeekSummaryText", new object[0]));
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-top");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			EntityRenderer.RenderEntityHeader(base.Writer);
			for (int i = 0; i < weekDaysArray.Count; i++)
			{
				SimpleDate simpleDate = (SimpleDate)weekDaysArray[i];
				string dateString = base.DateOptions.GetDateString(simpleDate, SPResource.GetString("ShortDayOfWeekFormat", new object[0]));
				string text = base.DateOptions.DayNames[(i + base.DateOptions.FirstDayOfWeek) % 7];
				base.RenderDayCell(ref simpleDate, dateString, text, "daygroup");
			}
			base.Writer.RenderEndTag();
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-row");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			EntityRenderer.RenderEntityCell(base.Writer, this.EntityName, base.V3UI, this.layoutsFolder);
			for (int j = 0; j < weekDaysArray.Count; j++)
			{
				SimpleDate simpleDate2 = (SimpleDate)weekDaysArray[j];
				this.RenderItemCell(ref simpleDate2, this.m_range.StartJulianDay + j);
			}
			base.Writer.RenderEndTag();
			if (base.V3UI)
			{
				base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-weekgroup-row");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			EntityRenderer.RenderSelector(base.Writer, base.EnablePeople, base.EnableResource, this.layoutsFolder);
			for (int k = 0; k < weekDaysArray.Count; k++)
			{
				SimpleDate simpleDate3 = (SimpleDate)weekDaysArray[k];
				this.RenderItemCell(ref simpleDate3, this.m_range.StartJulianDay + k);
			}
			base.Writer.RenderEndTag();
			base.CloseTable();
		}

		// Token: 0x06009077 RID: 36983 RVA: 0x003E9964 File Offset: 0x003E7B64
		private void RenderItemCell(ref SimpleDate currDateInWeek, int jday)
		{
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
			string itemCellStyle = this.GetItemCellStyle(ref currDateInWeek, jday);
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, itemCellStyle);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
			base.Writer.RenderEndTag();
			base.Writer.RenderEndTag();
		}

		// Token: 0x06009078 RID: 36984 RVA: 0x003E99B8 File Offset: 0x003E7BB8
		private string GetItemCellStyle(ref SimpleDate currDateInWeek, int jday)
		{
			bool flag = base.DateOptions.IsWorkDay((jday + 1) % 7);
			string dayStyle = base.GetDayStyle(base.ToGregorianDateTime(ref currDateInWeek).DayOfWeek);
			if (!flag)
			{
				return "ms-acal-outday " + dayStyle;
			}
			return dayStyle;
		}

		// Token: 0x040050FC RID: 20732
		private const string c_cssTableStyle = "ms-acal-weekgroup";

		// Token: 0x040050FD RID: 20733
		private const string c_cssTopDayStyle = "ms-acal-weekgroup-top";

		// Token: 0x040050FE RID: 20734
		private const string c_cssWeekGroupRowStyle = "ms-acal-weekgroup-row";

		// Token: 0x040050FF RID: 20735
		private WeeklyRange m_range;

		// Token: 0x04005100 RID: 20736
		private string layoutsFolder = SPUtility.ContextLayoutsFolder;
	}
}
