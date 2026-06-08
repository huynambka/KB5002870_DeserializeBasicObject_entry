using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D3A RID: 3386
	internal class DailyGroupCalendarRenderer : DetailCalendarRenderer
	{
		// Token: 0x0600908F RID: 37007 RVA: 0x003EA20C File Offset: 0x003E840C
		public DailyGroupCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
			SimpleDate selectedDate = base.DateOptions.SelectedDate;
			this.m_jday = SPIntlCal.LocalToJulianDay(base.DateOptions.CalendarType, ref selectedDate, base.DateOptions.HijriAdjustment);
		}

		// Token: 0x06009090 RID: 37008 RVA: 0x003EA25B File Offset: 0x003E845B
		internal override void Render(StringBuilder sb)
		{
			base.Render(sb);
			base.OpenTable("ms-acal-daygroup", SPResource.GetString("CalendarDailySummaryText", new object[0]));
			this.RenderTimeHeaders();
			this.RenderItemCells();
			this.RenderControlRow();
			base.CloseTable();
		}

		// Token: 0x06009091 RID: 37009 RVA: 0x003EA298 File Offset: 0x003E8498
		private void RenderControlRow()
		{
			if (base.V3UI)
			{
				base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-row");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			EntityRenderer.RenderSelector(base.Writer, base.EnablePeople, base.EnableResource, this.layoutsFolder);
			this.RenderEmptyItemCell();
			base.Writer.RenderEndTag();
		}

		// Token: 0x06009092 RID: 37010 RVA: 0x003EA30C File Offset: 0x003E850C
		private void RenderTimeHeaders()
		{
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-head");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderEndTag();
			for (int i = 0; i < 24; i++)
			{
				if (!base.IsHourVisible(i))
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
					base.RenderTime(i);
					base.Writer.RenderEndTag();
				}
				else
				{
					base.RenderTime(i);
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
					if (!base.IsHourVisible(j))
					{
						base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
					}
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
					base.Writer.RenderEndTag();
				}
			}
			base.Writer.RenderEndTag();
		}

		// Token: 0x06009093 RID: 37011 RVA: 0x003EA4C8 File Offset: 0x003E86C8
		private void RenderItemCells()
		{
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-daygroup-row");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			EntityRenderer.RenderEntityCell(base.Writer, this.EntityName, base.V3UI, this.layoutsFolder);
			this.RenderEmptyItemCell();
			base.Writer.RenderEndTag();
		}

		// Token: 0x06009094 RID: 37012 RVA: 0x003EA524 File Offset: 0x003E8724
		private void RenderEmptyItemCell()
		{
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (!base.IsHourVisible(i))
					{
						base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
					}
					string text = ((j == 0) ? "ms-acal-hour00" : "ms-acal-hour30");
					base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
					bool flag = base.DateOptions.IsWorkDay((this.m_jday + 1) % 7);
					if (!flag || !base.IsWorkHour(i))
					{
						base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
					}
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Div);
					base.Writer.RenderEndTag();
					base.Writer.RenderEndTag();
				}
			}
		}

		// Token: 0x17002B56 RID: 11094
		// (get) Token: 0x06009095 RID: 37013 RVA: 0x003EA5F3 File Offset: 0x003E87F3
		protected override int NumberOfDays
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17002B57 RID: 11095
		// (get) Token: 0x06009096 RID: 37014 RVA: 0x003EA5F6 File Offset: 0x003E87F6
		// (set) Token: 0x06009097 RID: 37015 RVA: 0x003EA5FE File Offset: 0x003E87FE
		internal string EntityName { get; set; }

		// Token: 0x0400510E RID: 20750
		private const string c_cssDayGroupRow = "ms-acal-daygroup-row";

		// Token: 0x0400510F RID: 20751
		private const string c_cssDayGroupHeader = "ms-acal-daygroup-head";

		// Token: 0x04005110 RID: 20752
		private const string c_cssDayGroupHeader2 = "ms-acal-daygroup-head2";

		// Token: 0x04005111 RID: 20753
		private const string c_cssDayGroupTable = "ms-acal-daygroup";

		// Token: 0x04005112 RID: 20754
		private const string c_cssDayGroupCellTime = "ms-acal-daygroup-time";

		// Token: 0x04005113 RID: 20755
		private int m_jday;

		// Token: 0x04005114 RID: 20756
		private string layoutsFolder = SPUtility.ContextLayoutsFolder;
	}
}
