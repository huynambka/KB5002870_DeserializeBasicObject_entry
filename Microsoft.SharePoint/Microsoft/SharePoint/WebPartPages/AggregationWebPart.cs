using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D13 RID: 11539
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Aggregation")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class AggregationWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x1700919D RID: 37277
		// (get) Token: 0x0601BEC9 RID: 114377 RVA: 0x0097C731 File Offset: 0x0097A931
		// (set) Token: 0x0601BECA RID: 114378 RVA: 0x0097C751 File Offset: 0x0097A951
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public new SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = SPContext.Current.Web;
				}
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x1700919E RID: 37278
		// (get) Token: 0x0601BECB RID: 114379 RVA: 0x0097C75C File Offset: 0x0097A95C
		// (set) Token: 0x0601BECC RID: 114380 RVA: 0x0097C7D0 File Offset: 0x0097A9D0
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		[Category("")]
		public string UserId
		{
			get
			{
				if (!this.m_userIdInited)
				{
					this.m_strUserId = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "AggrUserId");
					if (this.m_strUserId == null && this.Web.CurrentUser != null)
					{
						this.m_strUserId = this.Web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture);
					}
					this.m_userIdInited = true;
				}
				return this.m_strUserId;
			}
			set
			{
				this.m_strUserId = value;
				this.m_userIdInited = true;
			}
		}

		// Token: 0x0601BECD RID: 114381 RVA: 0x0097C7E0 File Offset: 0x0097A9E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601BECE RID: 114382 RVA: 0x0097C7E4 File Offset: 0x0097A9E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			try
			{
				this.m_sb = new StringBuilder();
				SortedList sortedList;
				if (this.UserId != null)
				{
					sortedList = ((base.RenderMode == RenderMode.Preview) ? this.GetDesignTimeItems() : this.GetEligibleItems());
				}
				else
				{
					sortedList = new SortedList();
				}
				this.RenderFromDataRows(sortedList);
				writer.Write(SPHttpUtility.NoEncode(this.m_sb.ToString()));
			}
			catch (Exception ex)
			{
				writer.Write("<table><tr><td>");
				writer.Write(WebPartPageResource.GetString("GenericErrorText"));
				writer.Write("</td></tr><tr><td><b>");
				writer.Write(SPHttpUtility.HtmlEncode(ex.Message));
				writer.Write("</b></td></tr></table>");
				string text = ex.Message + ex.StackTrace;
				if (ex.InnerException != null)
				{
					text = text + " Inner Exception: " + ex.InnerException.Message + ex.InnerException.StackTrace;
				}
				ULS.SendTraceTag(946892854U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
			}
		}

		// Token: 0x0601BECF RID: 114383 RVA: 0x0097C8EC File Offset: 0x0097AAEC
		protected void Write(string text)
		{
			if (this.m_sbTemp != null)
			{
				this.m_sbTemp.Append(text);
				return;
			}
			this.m_sb.Append(text);
		}

		// Token: 0x0601BED0 RID: 114384 RVA: 0x0097C911 File Offset: 0x0097AB11
		protected void StartTempWriteBuffer()
		{
			this.m_sbTemp = new StringBuilder();
		}

		// Token: 0x0601BED1 RID: 114385 RVA: 0x0097C920 File Offset: 0x0097AB20
		protected StringBuilder GetAndClearTempWriteBuffer()
		{
			StringBuilder sbTemp = this.m_sbTemp;
			this.m_sbTemp = null;
			return sbTemp;
		}

		// Token: 0x0601BED2 RID: 114386 RVA: 0x0097C93C File Offset: 0x0097AB3C
		protected void RenderFromDataRows(SortedList items)
		{
			this.WriteStartTable();
			this.StartTempWriteBuffer();
			int num = 0;
			foreach (object obj in items.Values)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.WriteItemRow(dataRow, num % 2 == 0) && (long)(++num) >= (long)((ulong)this.MaxItemsShown))
				{
					break;
				}
			}
			if (num == 0)
			{
				this.GetAndClearTempWriteBuffer();
				this.WriteEndTable();
				this.Write("<table width=\"100%\"><tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("SMGenericEmptyMessage", new object[0])) + "</td></tr></table>");
				return;
			}
			StringBuilder andClearTempWriteBuffer = this.GetAndClearTempWriteBuffer();
			this.WriteHeaderRow();
			this.m_sb.Append(andClearTempWriteBuffer);
			this.WriteEndTable();
		}

		// Token: 0x0601BED3 RID: 114387 RVA: 0x0097CA18 File Offset: 0x0097AC18
		protected virtual SortedList GetEligibleItems()
		{
			return null;
		}

		// Token: 0x0601BED4 RID: 114388 RVA: 0x0097CA1B File Offset: 0x0097AC1B
		protected virtual void WriteStartTable()
		{
			this.Write("<table width=\"100%\" cellspacing=\"0\" >");
		}

		// Token: 0x0601BED5 RID: 114389 RVA: 0x0097CA28 File Offset: 0x0097AC28
		protected virtual void WriteEndTable()
		{
			this.Write("</table>");
		}

		// Token: 0x0601BED6 RID: 114390 RVA: 0x0097CA35 File Offset: 0x0097AC35
		protected virtual void WriteHeaderRow()
		{
		}

		// Token: 0x0601BED7 RID: 114391 RVA: 0x0097CA37 File Offset: 0x0097AC37
		protected virtual bool WriteItemRow(DataRow row, bool alternate)
		{
			return false;
		}

		// Token: 0x0601BED8 RID: 114392 RVA: 0x0097CA3A File Offset: 0x0097AC3A
		protected void WriteBeginAnchor()
		{
			this.Write("<a ");
			if (this.FramedPart)
			{
				this.Write("target='_top' ");
			}
		}

		// Token: 0x0601BED9 RID: 114393 RVA: 0x0097CA5C File Offset: 0x0097AC5C
		protected string GetDisplayFormUrlForId(string itemId, string listId, string webId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(this.Web.ServerRelativeUrl.TrimEnd(new char[] { '/' }), true));
			stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(this.Web) + "/copyutil.aspx?Use=id");
			stringBuilder.Append("&Action=dispform&ItemId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(itemId));
			stringBuilder.Append("&ListId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(listId));
			if (!this.QuerySiteCollection)
			{
				stringBuilder.Append("&InThisWeb=1");
			}
			else
			{
				stringBuilder.Append("&WebId=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(webId));
				stringBuilder.Append("&SiteId=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(this.Web.Site.ID.ToString()));
			}
			if (!this.FramedPart)
			{
				stringBuilder.Append("&Source=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BEDA RID: 114394 RVA: 0x0097CB84 File Offset: 0x0097AD84
		protected DataTable RunQuery(SPSiteDataQuery query)
		{
			DataTable dataTable;
			if (this.QuerySiteCollection)
			{
				dataTable = this.Web.Site.RootWeb.GetSiteData(query);
			}
			else
			{
				dataTable = this.Web.GetSiteData(query);
			}
			return dataTable;
		}

		// Token: 0x0601BEDB RID: 114395 RVA: 0x0097CBC2 File Offset: 0x0097ADC2
		protected void SetQueryFromProps(SPSiteDataQuery query)
		{
			if (this.QuerySiteCollection)
			{
				query.Webs = "<Webs Scope=\"Recursive\" />";
			}
			else
			{
				query.Webs = "";
			}
			query.RowLimit = this.QueryRowLimit;
		}

		// Token: 0x0601BEDC RID: 114396 RVA: 0x0097CBF0 File Offset: 0x0097ADF0
		protected virtual SortedList GetDesignTimeItems()
		{
			return null;
		}

		// Token: 0x0601BEDD RID: 114397 RVA: 0x0097CBF4 File Offset: 0x0097ADF4
		protected string GetLocaleSensitiveDate(string dt)
		{
			if (string.IsNullOrEmpty(dt))
			{
				return "";
			}
			DateTime dateTime = SPUtility.CreateDateTimeFromISO8601DateTimeString(dt);
			return SPUtility.FormatDate(this.Web, dateTime, SPDateFormat.DateTime, false);
		}

		// Token: 0x1700919F RID: 37279
		// (get) Token: 0x0601BEDE RID: 114398 RVA: 0x0097CC24 File Offset: 0x0097AE24
		// (set) Token: 0x0601BEDF RID: 114399 RVA: 0x0097CC2C File Offset: 0x0097AE2C
		[XmlElement("QuerySiteCollection", IsNullable = false)]
		[DefaultValue(false)]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		[Resources("QuerySiteCollectionName", "Data", "QuerySiteCollectionDesc")]
		public bool QuerySiteCollection
		{
			get
			{
				return this.m_querySiteColl;
			}
			set
			{
				this.m_querySiteColl = value;
			}
		}

		// Token: 0x0601BEE0 RID: 114400 RVA: 0x0097CC35 File Offset: 0x0097AE35
		public bool ShouldSerializeQuerySiteCollection()
		{
			return true;
		}

		// Token: 0x170091A0 RID: 37280
		// (get) Token: 0x0601BEE1 RID: 114401 RVA: 0x0097CC38 File Offset: 0x0097AE38
		// (set) Token: 0x0601BEE2 RID: 114402 RVA: 0x0097CC40 File Offset: 0x0097AE40
		[DefaultValue(15)]
		[XmlElement("MaxItemsShown", IsNullable = false)]
		[WebPartStorage(Storage.Personal)]
		[Resources("MaxItemsShownName", "Data", "MaxItemsShownDesc")]
		public uint MaxItemsShown
		{
			get
			{
				return this.m_maxItemsShown;
			}
			set
			{
				if (base.ShouldValidate && (value < 1U || value > 10000U))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
				}
				this.m_maxItemsShown = value;
			}
		}

		// Token: 0x170091A1 RID: 37281
		// (get) Token: 0x0601BEE3 RID: 114403 RVA: 0x0097CC6D File Offset: 0x0097AE6D
		protected virtual uint QueryRowLimit
		{
			get
			{
				return this.MaxItemsShown;
			}
		}

		// Token: 0x0601BEE4 RID: 114404 RVA: 0x0097CC75 File Offset: 0x0097AE75
		public bool ShouldSerializeMaxItemsShown()
		{
			return true;
		}

		// Token: 0x0601BEE5 RID: 114405 RVA: 0x0097CC78 File Offset: 0x0097AE78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601BEE6 RID: 114406 RVA: 0x0097CC94 File Offset: 0x0097AE94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			this.m_sb = new StringBuilder();
			SortedList designTimeItems = this.GetDesignTimeItems();
			this.RenderFromDataRows(designTimeItems);
			return this.m_sb.ToString();
		}

		// Token: 0x170091A2 RID: 37282
		// (get) Token: 0x0601BEE8 RID: 114408 RVA: 0x0097CCCE File Offset: 0x0097AECE
		// (set) Token: 0x0601BEE7 RID: 114407 RVA: 0x0097CCC5 File Offset: 0x0097AEC5
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		[Category("")]
		public bool FramedPart
		{
			get
			{
				return this.m_FramedPart;
			}
			set
			{
				this.m_FramedPart = value;
			}
		}

		// Token: 0x0601BEE9 RID: 114409 RVA: 0x0097CCD6 File Offset: 0x0097AED6
		protected void WriteStartDefaultTextCellTag(bool nowrap)
		{
			this.Write("<td class=\"ms-vb ms-aggrwebpartcell\"");
			if (nowrap)
			{
				this.Write(" nowrap=\"nowrap\" ");
			}
			this.Write(">");
		}

		// Token: 0x0601BEEA RID: 114410 RVA: 0x0097CCFC File Offset: 0x0097AEFC
		protected void WriteBlankImage()
		{
			this.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" height=\"1\" ");
			this.Write("width=\"13\" style=\"visibility: hidden\" alt=\"\" />");
		}

		// Token: 0x0601BEEB RID: 114411 RVA: 0x0097CD23 File Offset: 0x0097AF23
		protected void WriteStartDefaultTextCellHeaderTag()
		{
			this.Write("<th nowrap=\"nowrap\" class=\"ms-vh\">");
			this.Write("<table><tr><td width=\"100%\" nowrap=\"nowrap\" class=\"ms-vb\">");
		}

		// Token: 0x0601BEEC RID: 114412 RVA: 0x0097CD3B File Offset: 0x0097AF3B
		protected void WriteEndDefaultTextCellHeaderTag()
		{
			this.Write("</td></tr></table></th>");
		}

		// Token: 0x0401758D RID: 95629
		private SPWeb m_web;

		// Token: 0x0401758E RID: 95630
		private StringBuilder m_sb;

		// Token: 0x0401758F RID: 95631
		private StringBuilder m_sbTemp;

		// Token: 0x04017590 RID: 95632
		private bool m_querySiteColl;

		// Token: 0x04017591 RID: 95633
		private uint m_maxItemsShown = 15U;

		// Token: 0x04017592 RID: 95634
		private string m_strUserId;

		// Token: 0x04017593 RID: 95635
		private bool m_userIdInited;

		// Token: 0x04017594 RID: 95636
		private bool m_FramedPart;
	}
}
