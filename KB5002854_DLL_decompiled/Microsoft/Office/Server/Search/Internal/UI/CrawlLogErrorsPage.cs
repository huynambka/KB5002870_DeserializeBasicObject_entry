using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CrawlLogErrorsPage : CrawlLogPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected DropDownList ContentSourceDropDownList;

	protected DropDownList HostDropDownList;

	protected Label LegendCaptionId;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.ErrorsPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogErrorHistory_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogErrorHistory_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = $"{CrawlLog.Strings.ErrorCount} {CrawlLog.Strings.SortOrder_Descending}";
		emptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.LogContentSource_EmptyDataText));
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ContentSourceDropDownList.Focus();
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		SortedList<string, int> contentSourcesByName = crawlLog.GetContentSourcesByName();
		CrawlLogPageBase.InitializeDropDownList(ContentSourceDropDownList, contentSourcesByName, base.ContentSourceId);
		SortedList<string, int> hostsByName = crawlLog.GetHostsByName();
		CrawlLogPageBase.InitializeDropDownList(HostDropDownList, hostsByName, base.HostId);
		base.OnPreRender(e);
	}

	protected override DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		try
		{
			CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
			dataTable = crawlLog.GetCrawlErrors(base.ContentSourceId, base.HostId);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(799381u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlErrors failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex.Message);
			throw ex;
		}
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ErrorCountAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ErrorCountLink, typeof(string)));
		foreach (DataRow row in dataTable.Rows)
		{
			row[CrawlLog.Strings.ErrorCountAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.ErrorCount] });
			string uRLExplorerPage = Urls.URLExplorerPage;
			uRLExplorerPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(uRLExplorerPage, base.CurrentSearchApplication);
			if (base.ContentSourceId > -1)
			{
				uRLExplorerPage = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.ContentSourceID, base.ContentSourceId.ToString());
			}
			if (base.HostId > -1)
			{
				string text = HostDropDownList.SelectedItem.Text;
				uRLExplorerPage = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.Url, SPHttpUtility.UrlKeyValueEncode(text));
			}
			row[CrawlLog.Strings.ErrorCountLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.UrlErrorID, row[CrawlLog.Strings.ErrorID].ToString());
		}
		dataTable.AcceptChanges();
		return dataTable;
	}

	protected void FilterOnClick(object sender, EventArgs e)
	{
		if (crawlLogGridView != null)
		{
			((GridView)(object)crawlLogGridView).PageIndex = 0;
		}
		HostSelectionChanged(sender, e);
		ContentSourceSelectionChanged(sender, e);
	}

	protected void HostSelectionChanged(object sender, EventArgs args)
	{
		if (HostDropDownList.SelectedIndex > -1 && HostDropDownList.SelectedItem != null && int.TryParse(HostDropDownList.SelectedItem.Value, out var result) && base.HostId != result)
		{
			base.HostId = result;
		}
	}

	protected void ContentSourceSelectionChanged(object sender, EventArgs args)
	{
		if (ContentSourceDropDownList.SelectedIndex > -1 && ContentSourceDropDownList.SelectedItem != null && int.TryParse(ContentSourceDropDownList.SelectedItem.Value, out var result) && base.ContentSourceId != result)
		{
			base.ContentSourceId = result;
		}
	}
}
