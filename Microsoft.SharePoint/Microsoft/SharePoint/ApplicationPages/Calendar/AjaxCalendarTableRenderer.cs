using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D35 RID: 3381
	internal class AjaxCalendarTableRenderer
	{
		// Token: 0x0600905B RID: 36955 RVA: 0x003E92C5 File Offset: 0x003E74C5
		internal AjaxCalendarTableRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		{
			this.m_dateOptions = dateOpt;
			this.m_altCalendar = alternateCal;
			this.UseShortWeekName = true;
		}

		// Token: 0x0600905C RID: 36956 RVA: 0x003E92E2 File Offset: 0x003E74E2
		internal virtual void Render(StringBuilder sb)
		{
			this.m_writer = new HtmlTextWriter(new StringWriter(sb, CultureInfo.InvariantCulture));
		}

		// Token: 0x17002B4A RID: 11082
		// (get) Token: 0x0600905D RID: 36957 RVA: 0x003E92FA File Offset: 0x003E74FA
		protected DateOptions DateOptions
		{
			get
			{
				return this.m_dateOptions;
			}
		}

		// Token: 0x17002B4B RID: 11083
		// (get) Token: 0x0600905E RID: 36958 RVA: 0x003E9302 File Offset: 0x003E7502
		protected HtmlTextWriter Writer
		{
			get
			{
				return this.m_writer;
			}
		}

		// Token: 0x17002B4C RID: 11084
		// (get) Token: 0x0600905F RID: 36959 RVA: 0x003E930A File Offset: 0x003E750A
		// (set) Token: 0x06009060 RID: 36960 RVA: 0x003E9312 File Offset: 0x003E7512
		internal bool V3UI { get; set; }

		// Token: 0x17002B4D RID: 11085
		// (get) Token: 0x06009061 RID: 36961 RVA: 0x003E931B File Offset: 0x003E751B
		// (set) Token: 0x06009062 RID: 36962 RVA: 0x003E9323 File Offset: 0x003E7523
		internal bool EnablePeople { get; set; }

		// Token: 0x17002B4E RID: 11086
		// (get) Token: 0x06009063 RID: 36963 RVA: 0x003E932C File Offset: 0x003E752C
		// (set) Token: 0x06009064 RID: 36964 RVA: 0x003E9334 File Offset: 0x003E7534
		internal bool EnableResource { get; set; }

		// Token: 0x17002B4F RID: 11087
		// (get) Token: 0x06009065 RID: 36965 RVA: 0x003E933D File Offset: 0x003E753D
		// (set) Token: 0x06009066 RID: 36966 RVA: 0x003E9345 File Offset: 0x003E7545
		internal bool CanUserCreateItem { get; set; }

		// Token: 0x17002B50 RID: 11088
		// (get) Token: 0x06009067 RID: 36967 RVA: 0x003E934E File Offset: 0x003E754E
		// (set) Token: 0x06009068 RID: 36968 RVA: 0x003E9356 File Offset: 0x003E7556
		internal bool UseShortWeekName { get; set; }

		// Token: 0x06009069 RID: 36969 RVA: 0x003E9360 File Offset: 0x003E7560
		protected DateTime ToGregorianDateTime(ref SimpleDate date)
		{
			if (SPCalendarType.Gregorian != this.m_dateOptions.CalendarType)
			{
				int num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref date);
				SimpleDate simpleDate = default(SimpleDate);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate);
				return new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
			}
			return new DateTime(date.Year, date.Month, date.Day);
		}

		// Token: 0x0600906A RID: 36970 RVA: 0x003E93D0 File Offset: 0x003E75D0
		protected void OpenTable(string className, string description)
		{
			this.m_writer.AddAttribute(HtmlTextWriterAttribute.Class, className);
			this.m_writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			this.m_writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			this.m_writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			this.m_writer.AddAttribute("summary", description);
			this.m_writer.RenderBeginTag(HtmlTextWriterTag.Table);
		}

		// Token: 0x0600906B RID: 36971 RVA: 0x003E943D File Offset: 0x003E763D
		protected void CloseTable()
		{
			this.m_writer.RenderEndTag();
		}

		// Token: 0x0600906C RID: 36972 RVA: 0x003E944A File Offset: 0x003E764A
		protected virtual string GetDayCellStyle(ref SimpleDate currDateInWeek)
		{
			return null;
		}

		// Token: 0x0600906D RID: 36973 RVA: 0x003E944D File Offset: 0x003E764D
		protected string GetDayDivStyle(ref SimpleDate currDateInWeek)
		{
			if (currDateInWeek == this.m_dateOptions.Today)
			{
				return "ms-acal-today";
			}
			return null;
		}

		// Token: 0x0600906E RID: 36974 RVA: 0x003E9470 File Offset: 0x003E7670
		protected void RenderDayCell(ref SimpleDate currDateInWeek, string shortWeekName, string longWeekName, string dayEventId)
		{
			string text = string.Empty;
			if (this.m_altCalendar != SPCalendarType.None && this.m_altCalendar != this.m_dateOptions.CalendarType)
			{
				text = this.GetAltCalendarDate(ref currDateInWeek);
			}
			string text2 = this.GetDayCellStyle(ref currDateInWeek);
			if (text2 != null)
			{
				this.m_writer.AddAttribute(HtmlTextWriterAttribute.Class, this.GetDayCellStyle(ref currDateInWeek));
			}
			this.m_writer.AddAttribute("evtid", dayEventId);
			this.m_writer.AddAttribute("date", this.DateOptions.GetShortDateString(currDateInWeek));
			this.m_writer.RenderBeginTag(HtmlTextWriterTag.Td);
			text2 = this.GetDayDivStyle(ref currDateInWeek);
			if (text2 != null)
			{
				this.m_writer.AddAttribute(HtmlTextWriterAttribute.Class, text2);
			}
			this.m_writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_writer.RenderBeginTag(HtmlTextWriterTag.Nobr);
			this.m_writer.Write(this.m_dateOptions.GetDayChar(currDateInWeek.Day));
			this.m_writer.Write(text);
			this.m_writer.Write(" ");
			this.RenderWeekName(shortWeekName, longWeekName);
			this.m_writer.RenderEndTag();
			this.m_writer.RenderEndTag();
			this.m_writer.RenderEndTag();
		}

		// Token: 0x0600906F RID: 36975 RVA: 0x003E959C File Offset: 0x003E779C
		protected void RenderWeekName(string shortWeekName, string longWeekName)
		{
			if (!string.IsNullOrEmpty(longWeekName))
			{
				if (this.UseShortWeekName)
				{
					this.m_writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				this.m_writer.RenderBeginTag(HtmlTextWriterTag.Span);
				this.m_writer.Write(longWeekName);
				this.m_writer.RenderEndTag();
			}
			if (!string.IsNullOrEmpty(shortWeekName))
			{
				if (!this.UseShortWeekName)
				{
					this.m_writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				this.m_writer.RenderBeginTag(HtmlTextWriterTag.Span);
				this.m_writer.Write(shortWeekName);
				this.m_writer.RenderEndTag();
			}
		}

		// Token: 0x06009070 RID: 36976 RVA: 0x003E9638 File Offset: 0x003E7838
		private string GetAltCalendarDate(ref SimpleDate currDateInWeek)
		{
			string text;
			try
			{
				SimpleDate simpleDate = currDateInWeek;
				int num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref currDateInWeek, this.m_dateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(this.m_altCalendar, num, ref simpleDate, this.m_dateOptions.HijriAdjustment, num);
				text = " (" + this.m_dateOptions.GetDayChar(simpleDate.Day, this.m_altCalendar) + ")";
			}
			catch (ArgumentOutOfRangeException)
			{
				text = "";
			}
			return text;
		}

		// Token: 0x040050E9 RID: 20713
		protected const string c_cssOutDay = "ms-acal-outday";

		// Token: 0x040050EA RID: 20714
		private const string c_cssTodayDate = "ms-acal-today";

		// Token: 0x040050EB RID: 20715
		private DateOptions m_dateOptions;

		// Token: 0x040050EC RID: 20716
		private SPCalendarType m_altCalendar;

		// Token: 0x040050ED RID: 20717
		private HtmlTextWriter m_writer;
	}
}
