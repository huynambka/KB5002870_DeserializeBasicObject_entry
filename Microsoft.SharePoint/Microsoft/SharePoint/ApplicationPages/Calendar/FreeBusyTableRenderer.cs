using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D33 RID: 3379
	internal class FreeBusyTableRenderer
	{
		// Token: 0x0600904A RID: 36938 RVA: 0x003E8ABB File Offset: 0x003E6CBB
		internal FreeBusyTableRenderer(DateOptions dateOpt)
		{
			this.m_dateOptions = dateOpt;
		}

		// Token: 0x17002B48 RID: 11080
		// (get) Token: 0x0600904B RID: 36939 RVA: 0x003E8ACA File Offset: 0x003E6CCA
		// (set) Token: 0x0600904C RID: 36940 RVA: 0x003E8AD2 File Offset: 0x003E6CD2
		internal bool Time24 { get; set; }

		// Token: 0x17002B49 RID: 11081
		// (get) Token: 0x0600904D RID: 36941 RVA: 0x003E8ADB File Offset: 0x003E6CDB
		protected DateOptions DateOptions
		{
			get
			{
				return this.m_dateOptions;
			}
		}

		// Token: 0x0600904E RID: 36942 RVA: 0x003E8AE3 File Offset: 0x003E6CE3
		internal void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "FreeBusyRootDiv");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-root");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.RenderHeadPart(writer);
			this.RenderBodyPart(writer);
			writer.RenderEndTag();
			writer.Flush();
		}

		// Token: 0x0600904F RID: 36943 RVA: 0x003E8B21 File Offset: 0x003E6D21
		internal void Render(StringBuilder sb)
		{
			this.Render(new HtmlTextWriter(new StringWriter(sb, CultureInfo.InvariantCulture)));
		}

		// Token: 0x06009050 RID: 36944 RVA: 0x003E8B3C File Offset: 0x003E6D3C
		private void RenderHeadPart(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-head");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-time");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
			this.RenderTime(writer, "&#160;", "<span>&#160;</span>", false);
			writer.RenderEndTag();
			writer.RenderEndTag();
			this.RenderEntityHeadSelectTR(writer);
			this.RenderEntityHeadAllAttendeesTR(writer);
			this.RenderEntityHeadEntityTR(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009051 RID: 36945 RVA: 0x003E8BE8 File Offset: 0x003E6DE8
		private void RenderEntityHeadEntityTR(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-entity");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009052 RID: 36946 RVA: 0x003E8C39 File Offset: 0x003E6E39
		private void RenderEntityHeadSelectTR(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-select");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write("<div></div>");
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009053 RID: 36947 RVA: 0x003E8C70 File Offset: 0x003E6E70
		private void RenderEntityHeadAllAttendeesTR(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-summary");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-name");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPResource.GetString("FreeBusyAllAttendees", new object[0]));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009054 RID: 36948 RVA: 0x003E8CD8 File Offset: 0x003E6ED8
		private void RenderBodyPart(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-body");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			this.RenderBodyHeader(writer);
			this.RenderEntityBodyTR(writer, "ms-fb-select");
			this.RenderEntityBodyTR(writer, "ms-fb-summary");
			this.RenderEntityBodyTR(writer, "ms-fb-entity");
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06009055 RID: 36949 RVA: 0x003E8D54 File Offset: 0x003E6F54
		private void RenderEntityBodyTR(HtmlTextWriter writer, string cssClass)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClass);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			int num = 0;
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (num == 47)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-border");
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
					writer.RenderEndTag();
					num++;
				}
			}
			writer.RenderEndTag();
		}

		// Token: 0x06009056 RID: 36950 RVA: 0x003E8DC8 File Offset: 0x003E6FC8
		private void RenderBodyHeader(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fb-time");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			for (int i = 0; i < 24; i++)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
				writer.RenderBeginTag(HtmlTextWriterTag.Th);
				bool flag = false;
				string text = "";
				string text2;
				if (this.Time24)
				{
					text2 = i.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					text2 = this.DateOptions.Get12Hours()[i];
					if (i % 12 == 0)
					{
						if (i >= 12)
						{
							text = this.DateOptions.PMDesignator;
						}
						else
						{
							text = this.DateOptions.AMDesignator;
						}
					}
					flag = this.DateOptions.TimePattern12Hour != null && this.DateOptions.TimePattern12Hour[0] == 't';
				}
				this.RenderTime(writer, text, text2, flag);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06009057 RID: 36951 RVA: 0x003E8EA0 File Offset: 0x003E70A0
		private void RenderTime(HtmlTextWriter writer, string ampm, string time, bool bAMPMFirst)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			if (bAMPMFirst)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Sup);
				writer.Write(ampm);
				writer.RenderEndTag();
				writer.Write(time);
			}
			else
			{
				writer.Write(time);
				writer.RenderBeginTag(HtmlTextWriterTag.Sup);
				writer.Write(ampm);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x040050D1 RID: 20689
		private const string c_FreeBusyRootDivId = "FreeBusyRootDiv";

		// Token: 0x040050D2 RID: 20690
		private const string c_cssFreeBusyHeadSpan = "ms-fb-head";

		// Token: 0x040050D3 RID: 20691
		private const string c_cssFreeBusyBodySpan = "ms-fb-body";

		// Token: 0x040050D4 RID: 20692
		private const string c_cssFreeBusySelectTr = "ms-fb-select";

		// Token: 0x040050D5 RID: 20693
		private const string c_cssFreeBusySummaryTr = "ms-fb-summary";

		// Token: 0x040050D6 RID: 20694
		private const string c_cssFreeBusyEntityTr = "ms-fb-entity";

		// Token: 0x040050D7 RID: 20695
		private const string c_cssFreeBusyBorderCell = "ms-fb-border";

		// Token: 0x040050D8 RID: 20696
		private const string c_cssFreeBusyRootDiv = "ms-fb-root";

		// Token: 0x040050D9 RID: 20697
		private const string c_cssFreeBusyTimeDiv = "ms-fb-time";

		// Token: 0x040050DA RID: 20698
		private const string c_cssFreeBusyEntityNameDiv = "ms-fb-name";

		// Token: 0x040050DB RID: 20699
		private DateOptions m_dateOptions;
	}
}
