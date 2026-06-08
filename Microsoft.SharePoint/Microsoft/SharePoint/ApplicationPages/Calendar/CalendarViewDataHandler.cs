using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D99 RID: 3481
	internal class CalendarViewDataHandler
	{
		// Token: 0x17002D04 RID: 11524
		// (get) Token: 0x06009606 RID: 38406 RVA: 0x0040520E File Offset: 0x0040340E
		private XElement ViewDataElement
		{
			get
			{
				if (this.m_viewDataElement == null)
				{
					this.m_viewDataElement = XElement.Load(new StringReader(this.m_viewData));
				}
				return this.m_viewDataElement;
			}
		}

		// Token: 0x17002D05 RID: 11525
		// (get) Token: 0x06009607 RID: 38407 RVA: 0x00405234 File Offset: 0x00403434
		public string TitleFieldName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_titleFieldName))
				{
					string text = string.Empty;
					string viewType;
					if ((viewType = this.m_viewType) != null)
					{
						if (!(viewType == "day") && !(viewType == "daygroup"))
						{
							if (!(viewType == "week") && !(viewType == "weekgroup"))
							{
								if (viewType == "month")
								{
									text = "CalendarMonthTitle";
								}
							}
							else
							{
								text = "CalendarWeekTitle";
							}
						}
						else
						{
							text = "CalendarDayTitle";
						}
					}
					this.m_titleFieldName = this.GetFieldName(this.ViewDataElement, text);
					if (string.IsNullOrEmpty(this.m_titleFieldName))
					{
						this.m_titleFieldName = "Title";
					}
				}
				return this.m_titleFieldName;
			}
		}

		// Token: 0x17002D06 RID: 11526
		// (get) Token: 0x06009608 RID: 38408 RVA: 0x004052EC File Offset: 0x004034EC
		public string SubHeadingFieldName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_subHeadingFieldName))
				{
					string text = string.Empty;
					string viewType;
					if ((viewType = this.m_viewType) != null)
					{
						if (!(viewType == "day") && !(viewType == "daygroup"))
						{
							if (viewType == "week" || viewType == "weekgroup")
							{
								text = "CalendarWeekLocation";
							}
						}
						else
						{
							text = "CalendarDayLocation";
						}
					}
					this.m_subHeadingFieldName = this.GetFieldName(this.ViewDataElement, text);
				}
				return this.m_subHeadingFieldName;
			}
		}

		// Token: 0x06009609 RID: 38409 RVA: 0x00405374 File Offset: 0x00403574
		public CalendarViewDataHandler(string viewData, string viewType)
		{
			if (!string.IsNullOrEmpty(viewData))
			{
				this.m_viewData = viewData;
			}
			else
			{
				this.m_viewData = string.Empty;
			}
			this.m_viewType = viewType;
		}

		// Token: 0x0600960A RID: 38410 RVA: 0x004053EC File Offset: 0x004035EC
		private string GetFieldName(XElement viewData, string typeValue)
		{
			XElement xelement = (from fieldRef in viewData.Elements()
				where fieldRef.Attribute("Type").Value == typeValue
				select fieldRef).FirstOrDefault<XElement>();
			string text = string.Empty;
			if (xelement != null)
			{
				text = xelement.Attribute("Name").Value;
			}
			return text;
		}

		// Token: 0x04005383 RID: 21379
		private string m_viewData;

		// Token: 0x04005384 RID: 21380
		private string m_viewType;

		// Token: 0x04005385 RID: 21381
		private XElement m_viewDataElement;

		// Token: 0x04005386 RID: 21382
		private string m_titleFieldName = string.Empty;

		// Token: 0x04005387 RID: 21383
		private string m_subHeadingFieldName = string.Empty;
	}
}
