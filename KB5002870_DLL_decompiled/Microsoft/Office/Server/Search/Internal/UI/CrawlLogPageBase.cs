using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CrawlLogPageBase : SearchApplicationAdminPageBase, IPostBackEventHandler
{
	public static class UrlParameters
	{
		public static readonly string ContentSourceID = "csid";

		public static readonly string HostID = "hostid";

		public static readonly string Url = "u";

		public static readonly string UrlExactMatch = "ux";

		public static readonly string UrlStatusID = "ustat";

		public static readonly string UrlErrorID = "uerr";

		public static readonly string StartTime = "dtstart";

		public static readonly string EndTime = "dtend";

		public static readonly string EditContentSourcePage_ContentSourceID = "cid";
	}

	public static class Urls
	{
		public static readonly string ContentSourcesPage = "CrawlLogContentSources.aspx";

		public static readonly string HostsPage = "CrawlLogHosts.aspx";

		public static readonly string CrawlsPage = "CrawlLogCrawls.aspx";

		public static readonly string ErrorsPage = "CrawlLogErrors.aspx";

		public static readonly string DatabasesPage = "CrawlLogDatabases.aspx";

		public static readonly string URLExplorerPage = "CrawlLogURLExplorer.aspx";

		public static readonly string EditContentSourcePage = "editcontentsource.aspx";
	}

	private const string m_SortUpImageUrl = "/_layouts/images/sortup.gif";

	private const string m_SortDownImageUrl = "/_layouts/images/sortdown.gif";

	protected string emptyDataText;

	protected string defaultSortExpression = "";

	protected SPGridView crawlLogGridView;

	protected DataTable dt;

	protected ToolBar PagingToolBar;

	protected SPGridViewPager Pager;

	protected ToolBar PagingToolBar1;

	protected SPGridViewPager Pager1;

	protected ImageButton BtnDefaults;

	protected ToolBarButton ContentSourcesLink;

	protected ToolBarButton HostsLink;

	protected ToolBarButton CrawlsLink;

	protected ToolBarButton ErrorsLink;

	protected ToolBarButton DatabasesLink;

	protected ToolBarButton URLExplorerLink;

	protected HyperLink crawlloghelplink;

	protected string OrderField
	{
		get
		{
			return (string)((Control)(object)this).ViewState["SortField"];
		}
		set
		{
			((Control)(object)this).ViewState["SortField"] = value;
		}
	}

	protected SortDirection OrderDirection
	{
		get
		{
			if (((Control)(object)this).ViewState["OrderDirection"] != null)
			{
				return (SortDirection)((Control)(object)this).ViewState["OrderDirection"];
			}
			return SortDirection.Descending;
		}
		set
		{
			((Control)(object)this).ViewState["OrderDirection"] = value;
		}
	}

	protected int ContentSourceId
	{
		get
		{
			if (((Control)(object)this).ViewState["ContentSourceId"] != null)
			{
				return (int)((Control)(object)this).ViewState["ContentSourceId"];
			}
			return -1;
		}
		set
		{
			((Control)(object)this).ViewState["ContentSourceId"] = value;
		}
	}

	protected int HostId
	{
		get
		{
			if (((Control)(object)this).ViewState["HostId"] != null)
			{
				return (int)((Control)(object)this).ViewState["HostId"];
			}
			return -1;
		}
		set
		{
			((Control)(object)this).ViewState["HostId"] = value;
		}
	}

	protected string UrlSearch
	{
		get
		{
			if (((Control)(object)this).ViewState["UrlSearch "] != null)
			{
				return (string)((Control)(object)this).ViewState["UrlSearch "];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["UrlSearch "] = value;
		}
	}

	protected bool UrlExactMatch
	{
		get
		{
			if (((Control)(object)this).ViewState["UrlExactMatch"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["UrlExactMatch"];
		}
		set
		{
			((Control)(object)this).ViewState["UrlExactMatch"] = value;
		}
	}

	protected int LastStatusMessageId
	{
		get
		{
			if (((Control)(object)this).ViewState["LastStatusMessageId"] != null)
			{
				return (int)((Control)(object)this).ViewState["LastStatusMessageId"];
			}
			return -1;
		}
		set
		{
			((Control)(object)this).ViewState["LastStatusMessageId"] = value;
		}
	}

	protected int StatusTypeId
	{
		get
		{
			if (((Control)(object)this).ViewState["StatusTypeId"] != null)
			{
				return (int)((Control)(object)this).ViewState["StatusTypeId"];
			}
			return -1;
		}
		set
		{
			((Control)(object)this).ViewState["StatusTypeId"] = value;
		}
	}

	protected DateTime StartTime
	{
		get
		{
			if (((Control)(object)this).ViewState["StartTime"] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)((Control)(object)this).ViewState["StartTime"];
		}
		set
		{
			((Control)(object)this).ViewState["StartTime"] = value;
		}
	}

	protected DateTime EndTime
	{
		get
		{
			if (((Control)(object)this).ViewState["EndTime"] == null)
			{
				return DateTime.MaxValue;
			}
			return (DateTime)((Control)(object)this).ViewState["EndTime"];
		}
		set
		{
			((Control)(object)this).ViewState["EndTime"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.AccessibleInReadOnlyMode = true;
		base.OnInit(e);
		ContentSourcesLink.NavigateUrl = FormatPageUrlWithSSAId(ContentSourcesLink.NavigateUrl);
		HostsLink.NavigateUrl = FormatPageUrlWithSSAId(HostsLink.NavigateUrl);
		CrawlsLink.NavigateUrl = FormatPageUrlWithSSAId(CrawlsLink.NavigateUrl);
		ErrorsLink.NavigateUrl = FormatPageUrlWithSSAId(ErrorsLink.NavigateUrl);
		DatabasesLink.NavigateUrl = FormatPageUrlWithSSAId(DatabasesLink.NavigateUrl);
		URLExplorerLink.NavigateUrl = FormatPageUrlWithSSAId(URLExplorerLink.NavigateUrl);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (crawlloghelplink != null)
		{
			crawlloghelplink.NavigateUrl = "javascript:HelpWindowKey('" + SearchAdminUtils.GetCentralAdminHelpTopic("CrawlDiagnosticsCrawlLog") + "')";
		}
		if (!((Page)(object)this).IsPostBack)
		{
			string text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.ContentSourceID];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
			{
				ContentSourceId = result;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.HostID];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result2))
			{
				HostId = result2;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.Url];
			if (!string.IsNullOrEmpty(text))
			{
				UrlSearch = text;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.UrlExactMatch];
			if (!string.IsNullOrEmpty(text) && bool.TryParse(text, out var result3))
			{
				UrlExactMatch = result3;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.UrlStatusID];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result4))
			{
				StatusTypeId = result4;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.UrlErrorID];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result5))
			{
				LastStatusMessageId = result5;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.StartTime];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime minValue = DateTime.MinValue;
				try
				{
					minValue = DateTime.Parse(text);
				}
				catch (FormatException ex)
				{
					ex.ToString();
					minValue = DateTime.MinValue;
				}
				StartTime = minValue;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.EndTime];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime minValue2 = DateTime.MinValue;
				try
				{
					minValue2 = DateTime.Parse(text);
				}
				catch (FormatException ex2)
				{
					ex2.ToString();
					minValue2 = DateTime.MinValue;
				}
				EndTime = minValue2;
			}
		}
		if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft && BtnDefaults != null)
		{
			BtnDefaults.ImageUrl = "/_layouts/images/icongo01rtl.gif";
		}
		InitializeGridView(isPostBack: true);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		InitializeGridView(isPostBack: false);
		AddSortArrow(crawlLogGridView);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		ProcessPostBackEvent(eventArgument);
	}

	protected virtual void InitializeGridView(bool isPostBack)
	{
		SetSPGridViewProperties();
		if (!isPostBack)
		{
			DataTable dataTable = GetDataTable();
			DataView defaultView = dataTable.DefaultView;
			if (defaultView.Count > 0)
			{
				defaultView.Sort = GetSortExpression();
			}
			((BaseDataBoundControl)(object)crawlLogGridView).DataSource = defaultView;
			((Control)(object)crawlLogGridView).DataBind();
			crawlLogGridView.DataBoundHasBeenRaised = true;
			if (PagingToolBar != null && Pager != null)
			{
				((Control)(object)Pager).Visible = crawlLogGridView != null && (((GridView)(object)crawlLogGridView).PageIndex > 0 || ((GridView)(object)crawlLogGridView).PageIndex < ((GridView)(object)crawlLogGridView).PageCount - 1);
			}
			if (PagingToolBar1 != null && Pager1 != null)
			{
				((Control)(object)Pager1).Visible = crawlLogGridView != null && (((GridView)(object)crawlLogGridView).PageIndex > 0 || ((GridView)(object)crawlLogGridView).PageIndex < ((GridView)(object)crawlLogGridView).PageCount - 1);
			}
		}
	}

	protected virtual void SetSPGridViewProperties()
	{
		crawlLogGridView.AllowGrouping = false;
		((GridView)(object)crawlLogGridView).AllowSorting = true;
		((GridView)(object)crawlLogGridView).AutoGenerateColumns = false;
		((Control)(object)crawlLogGridView).EnableViewState = false;
		((GridView)(object)crawlLogGridView).PageIndexChanging += PageIndexChanging;
		((GridView)(object)crawlLogGridView).PagerSettings.Mode = PagerButtons.Numeric;
		((GridView)(object)crawlLogGridView).PagerSettings.PageButtonCount = 10;
		((GridView)(object)crawlLogGridView).Sorting += SortGridView;
	}

	protected virtual void ProcessPostBackEvent(string eventArgument)
	{
	}

	protected virtual DataTable GetDataTable()
	{
		return new DataTable();
	}

	protected virtual string GetSortExpression()
	{
		if (string.IsNullOrEmpty(OrderField))
		{
			return defaultSortExpression;
		}
		string text = OrderField;
		if (string.IsNullOrEmpty(text))
		{
			return defaultSortExpression;
		}
		switch (OrderDirection)
		{
		case SortDirection.Ascending:
			text += " ASC";
			break;
		case SortDirection.Descending:
			text += " DESC";
			break;
		}
		return text;
	}

	protected void AddSortArrow(SPGridView gridView)
	{
		string orderField = OrderField;
		SortDirection orderDirection = OrderDirection;
		int num = 0;
		foreach (DataControlField column in ((GridView)(object)gridView).Columns)
		{
			if (!column.SortExpression.Equals(orderField))
			{
				num++;
				continue;
			}
			break;
		}
		if (num < ((GridView)(object)gridView).Columns.Count && ((GridView)(object)gridView).HeaderRow != null)
		{
			Image image = new Image();
			image.Style.Add("margin-left", "2px");
			string text = StringResourceManager.GetString(LocStringId.Admin_SortUpToolTip);
			if (orderDirection == SortDirection.Ascending)
			{
				image.ImageUrl = "/_layouts/images/sortup.gif";
			}
			else
			{
				image.ImageUrl = "/_layouts/images/sortdown.gif";
				text = StringResourceManager.GetString(LocStringId.Admin_SortDownToolTip);
			}
			if (!string.IsNullOrEmpty(text))
			{
				image.AlternateText = string.Format(CultureInfo.CurrentCulture, text, new object[1] { ((GridView)(object)gridView).Columns[num].HeaderText });
			}
			((GridView)(object)gridView).HeaderRow.Cells[num].Controls.Add(image);
		}
	}

	protected void SortGridView(object sender, GridViewSortEventArgs e)
	{
		if (string.IsNullOrEmpty(OrderField) || OrderField != e.SortExpression)
		{
			OrderField = e.SortExpression;
			OrderDirection = SortDirection.Descending;
		}
		else
		{
			OrderDirection = ((OrderDirection != SortDirection.Descending) ? SortDirection.Descending : SortDirection.Ascending);
		}
	}

	protected void PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)crawlLogGridView).PageIndex = e.NewPageIndex;
		((Control)(object)crawlLogGridView).DataBind();
		((GridView)(object)crawlLogGridView).PageIndex = e.NewPageIndex;
	}

	protected void SetActiveToolbar(CrawlLogPageType pageType)
	{
		ContentSourcesLink.ToggleOn = false;
		HostsLink.ToggleOn = false;
		CrawlsLink.ToggleOn = false;
		ErrorsLink.ToggleOn = false;
		DatabasesLink.ToggleOn = false;
		URLExplorerLink.ToggleOn = false;
		ContentSourcesLink.Padding = "2px";
		HostsLink.Padding = "2px";
		CrawlsLink.Padding = "2px";
		ErrorsLink.Padding = "2px";
		DatabasesLink.Padding = "2px";
		URLExplorerLink.Padding = "2px";
		switch (pageType)
		{
		case CrawlLogPageType.ContentSourcesPage:
			ContentSourcesLink.ToggleOn = true;
			break;
		case CrawlLogPageType.HostsPage:
			HostsLink.ToggleOn = true;
			break;
		case CrawlLogPageType.CrawlsPage:
			CrawlsLink.ToggleOn = true;
			break;
		case CrawlLogPageType.ErrorsPage:
			ErrorsLink.ToggleOn = true;
			break;
		case CrawlLogPageType.DatabasesPage:
			DatabasesLink.ToggleOn = true;
			break;
		case CrawlLogPageType.URLExplorerPage:
			URLExplorerLink.ToggleOn = true;
			break;
		}
	}

	public static void InitializeDropDownList(ListControl dropDownList, SortedList<string, int> listItems, int selectedID)
	{
		if (dropDownList == null)
		{
			return;
		}
		dropDownList.Items.Clear();
		ListItem listItem = new ListItem(StringResourceManager.GetString(LocStringId.Admin_All_Text), "-1");
		listItem.Attributes.Add("title", listItem.Text);
		dropDownList.Items.Add(listItem);
		dropDownList.SelectedIndex = 0;
		if (listItems.Count < 1)
		{
			return;
		}
		int num = 1;
		foreach (KeyValuePair<string, int> listItem2 in listItems)
		{
			string key = listItem2.Key;
			string value = listItem2.Value.ToString(CultureInfo.InvariantCulture);
			listItem = new ListItem(key, value);
			listItem.Attributes.Add("title", listItem.Text);
			dropDownList.Items.Add(listItem);
			if (listItem2.Value == selectedID)
			{
				dropDownList.SelectedIndex = num;
			}
			num++;
		}
	}
}
