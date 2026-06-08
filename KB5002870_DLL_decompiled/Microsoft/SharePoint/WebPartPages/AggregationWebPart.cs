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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Aggregation")]
public abstract class AggregationWebPart : WebPart, IDesignTimeHtmlProvider
{
	private SPWeb m_web;

	private StringBuilder m_sb;

	private StringBuilder m_sbTemp;

	private bool m_querySiteColl;

	private uint m_maxItemsShown = 15u;

	private string m_strUserId;

	private bool m_userIdInited;

	private bool m_FramedPart;

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	public new SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPContext.Current.Web;
			}
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	[Browsable(false)]
	[Category("")]
	[WebPartStorage(Storage.None)]
	public string UserId
	{
		get
		{
			if (!m_userIdInited)
			{
				m_strUserId = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "AggrUserId");
				if (m_strUserId == null && Web.CurrentUser != null)
				{
					m_strUserId = Web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture);
				}
				m_userIdInited = true;
			}
			return m_strUserId;
		}
		set
		{
			m_strUserId = value;
			m_userIdInited = true;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[Resources("QuerySiteCollectionName", "Data", "QuerySiteCollectionDesc")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("QuerySiteCollection", IsNullable = false)]
	public bool QuerySiteCollection
	{
		get
		{
			return m_querySiteColl;
		}
		set
		{
			m_querySiteColl = value;
		}
	}

	[DefaultValue(15)]
	[Resources("MaxItemsShownName", "Data", "MaxItemsShownDesc")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("MaxItemsShown", IsNullable = false)]
	public uint MaxItemsShown
	{
		get
		{
			return m_maxItemsShown;
		}
		set
		{
			if (base.ShouldValidate && (value < 1 || value > 10000))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
			}
			m_maxItemsShown = value;
		}
	}

	protected virtual uint QueryRowLimit => MaxItemsShown;

	[Browsable(false)]
	[Category("")]
	[WebPartStorage(Storage.None)]
	public bool FramedPart
	{
		get
		{
			return m_FramedPart;
		}
		set
		{
			m_FramedPart = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		try
		{
			m_sb = new StringBuilder();
			SortedList items = ((UserId == null) ? new SortedList() : ((base.RenderMode == RenderMode.Preview) ? GetDesignTimeItems() : GetEligibleItems()));
			RenderFromDataRows(items);
			writer.Write(SPHttpUtility.NoEncode(m_sb.ToString()));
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
			ULS.SendTraceTag(946892854u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
		}
	}

	protected void Write(string text)
	{
		if (m_sbTemp != null)
		{
			m_sbTemp.Append(text);
		}
		else
		{
			m_sb.Append(text);
		}
	}

	protected void StartTempWriteBuffer()
	{
		m_sbTemp = new StringBuilder();
	}

	protected StringBuilder GetAndClearTempWriteBuffer()
	{
		StringBuilder sbTemp = m_sbTemp;
		m_sbTemp = null;
		return sbTemp;
	}

	protected void RenderFromDataRows(SortedList items)
	{
		WriteStartTable();
		StartTempWriteBuffer();
		int num = 0;
		foreach (DataRow value in items.Values)
		{
			if (WriteItemRow(value, num % 2 == 0) && ++num >= MaxItemsShown)
			{
				break;
			}
		}
		if (num == 0)
		{
			GetAndClearTempWriteBuffer();
			WriteEndTable();
			Write("<table width=\"100%\"><tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("SMGenericEmptyMessage")) + "</td></tr></table>");
		}
		else
		{
			StringBuilder andClearTempWriteBuffer = GetAndClearTempWriteBuffer();
			WriteHeaderRow();
			m_sb.Append(andClearTempWriteBuffer);
			WriteEndTable();
		}
	}

	protected virtual SortedList GetEligibleItems()
	{
		return null;
	}

	protected virtual void WriteStartTable()
	{
		Write("<table width=\"100%\" cellspacing=\"0\" >");
	}

	protected virtual void WriteEndTable()
	{
		Write("</table>");
	}

	protected virtual void WriteHeaderRow()
	{
	}

	protected virtual bool WriteItemRow(DataRow row, bool alternate)
	{
		return false;
	}

	protected void WriteBeginAnchor()
	{
		Write("<a ");
		if (FramedPart)
		{
			Write("target='_top' ");
		}
	}

	protected string GetDisplayFormUrlForId(string itemId, string listId, string webId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(Web.ServerRelativeUrl.TrimEnd('/'), allowHashParameter: true));
		stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(Web) + "/copyutil.aspx?Use=id");
		stringBuilder.Append("&Action=dispform&ItemId=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(itemId));
		stringBuilder.Append("&ListId=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(listId));
		if (!QuerySiteCollection)
		{
			stringBuilder.Append("&InThisWeb=1");
		}
		else
		{
			stringBuilder.Append("&WebId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(webId));
			stringBuilder.Append("&SiteId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(Web.Site.ID.ToString()));
		}
		if (!FramedPart)
		{
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
		}
		return stringBuilder.ToString();
	}

	protected DataTable RunQuery(SPSiteDataQuery query)
	{
		DataTable dataTable = null;
		if (QuerySiteCollection)
		{
			return Web.Site.RootWeb.GetSiteData(query);
		}
		return Web.GetSiteData(query);
	}

	protected void SetQueryFromProps(SPSiteDataQuery query)
	{
		if (QuerySiteCollection)
		{
			query.Webs = "<Webs Scope=\"Recursive\" />";
		}
		else
		{
			query.Webs = "";
		}
		query.RowLimit = QueryRowLimit;
	}

	protected virtual SortedList GetDesignTimeItems()
	{
		return null;
	}

	protected string GetLocaleSensitiveDate(string dt)
	{
		if (string.IsNullOrEmpty(dt))
		{
			return "";
		}
		DateTime date = SPUtility.CreateDateTimeFromISO8601DateTimeString(dt);
		return SPUtility.FormatDate(Web, date, SPDateFormat.DateTime, toWebLocalTime: false);
	}

	public bool ShouldSerializeQuerySiteCollection()
	{
		return true;
	}

	public bool ShouldSerializeMaxItemsShown()
	{
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		m_sb = new StringBuilder();
		SortedList designTimeItems = GetDesignTimeItems();
		RenderFromDataRows(designTimeItems);
		return m_sb.ToString();
	}

	protected void WriteStartDefaultTextCellTag(bool nowrap)
	{
		Write("<td class=\"ms-vb ms-aggrwebpartcell\"");
		if (nowrap)
		{
			Write(" nowrap=\"nowrap\" ");
		}
		Write(">");
	}

	protected void WriteBlankImage()
	{
		Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" height=\"1\" ");
		Write("width=\"13\" style=\"visibility: hidden\" alt=\"\" />");
	}

	protected void WriteStartDefaultTextCellHeaderTag()
	{
		Write("<th nowrap=\"nowrap\" class=\"ms-vh\">");
		Write("<table><tr><td width=\"100%\" nowrap=\"nowrap\" class=\"ms-vb\">");
	}

	protected void WriteEndDefaultTextCellHeaderTag()
	{
		Write("</td></tr></table></th>");
	}
}
