using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D39 RID: 3385
	internal abstract class DetailCalendarRenderer : AjaxCalendarTableRenderer
	{
		// Token: 0x0600907F RID: 36991 RVA: 0x003E9E03 File Offset: 0x003E8003
		public DetailCalendarRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
		}

		// Token: 0x17002B52 RID: 11090
		// (get) Token: 0x06009080 RID: 36992 RVA: 0x003E9E0D File Offset: 0x003E800D
		// (set) Token: 0x06009081 RID: 36993 RVA: 0x003E9E15 File Offset: 0x003E8015
		internal int WorkDayStartHour { get; set; }

		// Token: 0x17002B53 RID: 11091
		// (get) Token: 0x06009082 RID: 36994 RVA: 0x003E9E1E File Offset: 0x003E801E
		// (set) Token: 0x06009083 RID: 36995 RVA: 0x003E9E26 File Offset: 0x003E8026
		internal int WorkDayEndHour { get; set; }

		// Token: 0x17002B54 RID: 11092
		// (get) Token: 0x06009084 RID: 36996 RVA: 0x003E9E2F File Offset: 0x003E802F
		// (set) Token: 0x06009085 RID: 36997 RVA: 0x003E9E37 File Offset: 0x003E8037
		internal bool Time24 { get; set; }

		// Token: 0x06009086 RID: 36998 RVA: 0x003E9E40 File Offset: 0x003E8040
		protected bool IsWorkHour(int hour)
		{
			return hour >= this.WorkDayStartHour && hour < this.WorkDayEndHour;
		}

		// Token: 0x06009087 RID: 36999 RVA: 0x003E9E56 File Offset: 0x003E8056
		protected bool IsHourVisible(int hour)
		{
			return hour >= this.WorkDayStartHour - 1 && hour < this.WorkDayEndHour + 2;
		}

		// Token: 0x06009088 RID: 37000 RVA: 0x003E9E70 File Offset: 0x003E8070
		protected void RenderBodyRows(int startJDay)
		{
			this.RenderAlldayRow();
			this.RenderHourRows(startJDay);
		}

		// Token: 0x06009089 RID: 37001 RVA: 0x003E9E80 File Offset: 0x003E8080
		private void RenderHourRows(int startJDay)
		{
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					string text = ((j == 0) ? "ms-acal-hour00" : "ms-acal-hour30");
					if (!this.IsHourVisible(i))
					{
						base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
					}
					base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
					base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (j == 0)
					{
						base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
						base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
						if (base.CanUserCreateItem)
						{
							base.Writer.AddAttribute("evtid", "click_time");
							base.Writer.AddAttribute("time", i.ToString(CultureInfo.InvariantCulture));
							base.Writer.AddAttribute("href", "javascript:void(0);");
							base.Writer.RenderBeginTag(HtmlTextWriterTag.A);
							this.RenderTime(i);
							base.Writer.RenderEndTag();
						}
						else
						{
							this.RenderTime(i);
						}
						base.Writer.RenderEndTag();
					}
					else
					{
						base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
						base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
						base.Writer.RenderEndTag();
					}
					for (int k = 0; k < this.NumberOfDays; k++)
					{
						bool flag = base.DateOptions.IsWorkDay((startJDay + k + 1) % 7);
						if (!flag || !this.IsWorkHour(i))
						{
							base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
						}
						base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
						base.Writer.RenderEndTag();
					}
					base.Writer.RenderEndTag();
				}
			}
		}

		// Token: 0x0600908A RID: 37002 RVA: 0x003EA030 File Offset: 0x003E8230
		protected void RenderTime(int ihour)
		{
			string text;
			string text2;
			if (this.Time24)
			{
				text = ihour.ToString(CultureInfo.InvariantCulture);
				text2 = text;
			}
			else
			{
				text = base.DateOptions.Get12Hours()[ihour];
				if (ihour >= 12)
				{
					text2 = base.DateOptions.PMDesignator;
				}
				else
				{
					text2 = base.DateOptions.AMDesignator;
				}
				bool flag = base.DateOptions.TimePattern12Hour != null && base.DateOptions.TimePattern12Hour[0] == 't';
				if (flag)
				{
					text2 = text2 + " " + text;
				}
				else
				{
					text2 = text + " " + text2;
				}
			}
			bool flag2 = ihour == 12 || ihour == this.WorkDayStartHour - 1;
			if (flag2)
			{
				this.RenderTimeHiddenSpan(text);
				this.RenderTimeSpan(text2);
				return;
			}
			this.RenderTimeSpan(text);
			this.RenderTimeHiddenSpan(text2);
		}

		// Token: 0x0600908B RID: 37003 RVA: 0x003EA0FC File Offset: 0x003E82FC
		private void RenderTimeSpan(string hour)
		{
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
			base.Writer.Write(hour);
			base.Writer.RenderEndTag();
		}

		// Token: 0x0600908C RID: 37004 RVA: 0x003EA122 File Offset: 0x003E8322
		private void RenderTimeHiddenSpan(string hour)
		{
			base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Span);
			base.Writer.Write(hour);
			base.Writer.RenderEndTag();
		}

		// Token: 0x0600908D RID: 37005 RVA: 0x003EA15C File Offset: 0x003E835C
		private void RenderAlldayRow()
		{
			base.Writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-allday");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-detailtime");
			base.Writer.RenderBeginTag(HtmlTextWriterTag.Th);
			base.Writer.RenderEndTag();
			for (int i = 0; i < this.NumberOfDays; i++)
			{
				base.Writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-outday");
				base.Writer.RenderBeginTag(HtmlTextWriterTag.Td);
				base.Writer.RenderEndTag();
			}
			base.Writer.RenderEndTag();
		}

		// Token: 0x17002B55 RID: 11093
		// (get) Token: 0x0600908E RID: 37006
		protected abstract int NumberOfDays { get; }

		// Token: 0x04005106 RID: 20742
		protected const string c_cssDetailTable = "ms-acal-detail";

		// Token: 0x04005107 RID: 20743
		protected const string c_cssAlldayRow = "ms-acal-allday";

		// Token: 0x04005108 RID: 20744
		protected const string c_cssTimeCell = "ms-acal-detailtime";

		// Token: 0x04005109 RID: 20745
		protected const string c_cssHourCell00 = "ms-acal-hour00";

		// Token: 0x0400510A RID: 20746
		protected const string c_cssHourCell30 = "ms-acal-hour30";
	}
}
