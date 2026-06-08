using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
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
public class CrawlLogHostsPage : CrawlLogPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected TextBox HostnamePrefixTextBox;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected string HostNamePrefix
	{
		get
		{
			if (((Control)(object)this).ViewState["HostNamePrefix"] != null)
			{
				return (string)((Control)(object)this).ViewState["HostNamePrefix"];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["HostNamePrefix"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.HostsPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogSummary_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogSummary_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = $"{CrawlLog.Strings.Total} {CrawlLog.Strings.SortOrder_Descending}";
		emptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.LogSummary_EmptyDataText));
		if (((Page)(object)this).IsPostBack)
		{
			HostNamePrefix = HostnamePrefixTextBox.Text;
		}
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
		HostnamePrefixTextBox.Text = HostNamePrefix;
		HostnamePrefixTextBox.Focus();
		base.OnPreRender(e);
	}

	protected override DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		try
		{
			CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
			dataTable = crawlLog.GetCrawlStatisticsByHost(HostNamePrefix);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(799382u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlStatisticsByHost failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex.Message);
			throw ex;
		}
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.HostNameLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.SuccessesAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.SuccessesLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.WarningsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.WarningsLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ErrorsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ErrorsLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.DeletesAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.DeletesLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TopLevelErrorsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TopLevelErrorsLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TotalAsString, typeof(string)));
		foreach (DataRow row in dataTable.Rows)
		{
			string uRLExplorerPage = Urls.URLExplorerPage;
			uRLExplorerPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(uRLExplorerPage, base.CurrentSearchApplication);
			uRLExplorerPage = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.Url, row[CrawlLog.Strings.HostName].ToString());
			row[CrawlLog.Strings.HostNameLink] = uRLExplorerPage;
			string errorsPage = Urls.ErrorsPage;
			errorsPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(errorsPage, base.CurrentSearchApplication);
			errorsPage = SearchApplicationAdminPageBase.AddParameterToUrl(errorsPage, UrlParameters.HostID, row[CrawlLog.Strings.HostID].ToString());
			row[CrawlLog.Strings.SuccessesAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Successes] });
			row[CrawlLog.Strings.SuccessesLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.UrlStatusID, 0.ToString());
			row[CrawlLog.Strings.WarningsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Warnings] });
			row[CrawlLog.Strings.WarningsLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.UrlStatusID, 1.ToString());
			row[CrawlLog.Strings.ErrorsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Errors] });
			row[CrawlLog.Strings.ErrorsLink] = errorsPage;
			row[CrawlLog.Strings.DeletesAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Deletes] });
			row[CrawlLog.Strings.DeletesLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.UrlStatusID, 3.ToString());
			row[CrawlLog.Strings.TopLevelErrorsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.TopLevelErrors] });
			row[CrawlLog.Strings.TopLevelErrorsLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.UrlStatusID, 4.ToString());
			row[CrawlLog.Strings.TotalAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Total] });
		}
		dataTable.AcceptChanges();
		return dataTable;
	}
}
