using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CrawlLogCrawlsPage : CrawlLogPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected DropDownList ContentSourceDropDownList;

	protected Label SelectContentSourceLabel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.CrawlsPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogCrawlHistory_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogCrawlHistory_Page_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = $"{CrawlLog.Strings.CrawlStartTime} {CrawlLog.Strings.SortOrder_Descending}";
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
		base.OnPreRender(e);
	}

	protected override DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		try
		{
			CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
			dataTable = crawlLog.GetCrawlHistory(CrawlLog.MaxNumberOfCrawlsToLoad, base.ContentSourceId);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(799379u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlHistory failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex.Message);
			throw ex;
		}
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ContentSourceLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.CrawlStartTimeAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.CrawlEndTimeAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.CrawlDurationAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.CrawlTypeAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.SuccessesAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.WarningsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ErrorsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TopLevelErrorsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.DeletesAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.NotModifiedAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.SecurityUpdatesAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.SecurityErrorsAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageRepositoryTimeAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageRepositoryTimeLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageCrawlRateAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageCrawlRateLink, typeof(string)));
		foreach (DataRow row in dataTable.Rows)
		{
			string uRLExplorerPage = Urls.URLExplorerPage;
			uRLExplorerPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(uRLExplorerPage, base.CurrentSearchApplication);
			row[CrawlLog.Strings.ContentSourceLink] = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.ContentSourceID, row[CrawlLog.Strings.ContentSourceID].ToString());
			DateTime dateTime = (DateTime)row[CrawlLog.Strings.CrawlStartTime];
			DateTime dateTime2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
			row[CrawlLog.Strings.CrawlStartTimeAsString] = dateTime2.ToString("g", CultureInfo.CurrentUICulture);
			DateTime dateTime3 = (DateTime)row[CrawlLog.Strings.CrawlEndTime];
			if (dateTime3 == DateTime.MaxValue)
			{
				row[CrawlLog.Strings.CrawlEndTimeAsString] = string.Empty;
			}
			else
			{
				DateTime dateTime4 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime3);
				row[CrawlLog.Strings.CrawlEndTimeAsString] = dateTime4.ToString("g", CultureInfo.CurrentUICulture);
			}
			TimeSpan ts = (TimeSpan)row[CrawlLog.Strings.CrawlDuration];
			row[CrawlLog.Strings.CrawlDurationAsString] = SearchAdminUtils.FormatTimeSpan(ts);
			int num = (int)row[CrawlLog.Strings.CrawlType];
			row[CrawlLog.Strings.CrawlTypeAsString] = SearchAdminUtils.GetLocCrawlType(num);
			row[CrawlLog.Strings.SuccessesAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Successes] });
			row[CrawlLog.Strings.WarningsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Warnings] });
			row[CrawlLog.Strings.ErrorsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Errors] });
			row[CrawlLog.Strings.DeletesAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.Deletes] });
			row[CrawlLog.Strings.TopLevelErrorsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.TopLevelErrors] });
			row[CrawlLog.Strings.NotModifiedAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.NotModified] });
			row[CrawlLog.Strings.SecurityUpdatesAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.SecurityUpdates] });
			row[CrawlLog.Strings.SecurityErrorsAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.SecurityErrors] });
			row[CrawlLog.Strings.AverageRepositoryTimeAsString] = string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumber, new object[1] { row[CrawlLog.Strings.AverageRepositoryTime] });
			string baseUrl = "crawllatency.aspx";
			baseUrl = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(baseUrl, base.CurrentSearchApplication);
			baseUrl = SearchApplicationAdminPageBase.AddParameterToUrl(baseUrl, UrlParameters.ContentSourceID, row[CrawlLog.Strings.ContentSourceID].ToString());
			baseUrl = SearchApplicationAdminPageBase.AddParameterToUrl(baseUrl, UrlParameters.StartTime, HttpUtility.UrlEncode(dateTime.ToString()));
			if (dateTime3 == DateTime.MaxValue)
			{
				dateTime3 = DateTime.UtcNow;
			}
			row[CrawlLog.Strings.AverageRepositoryTimeLink] = SearchApplicationAdminPageBase.AddParameterToUrl(baseUrl, UrlParameters.EndTime, HttpUtility.UrlEncode(dateTime3.ToString()));
			row[CrawlLog.Strings.AverageCrawlRateAsString] = ((num != 8) ? string.Format(CultureInfo.CurrentCulture, CrawlLog.Strings.Format_ColumnNumberWithOneDecimal, new object[1] { row[CrawlLog.Strings.AverageCrawlRate] }) : StringResourceManager.GetString(LocStringId.LogCrawlHistory_ContinuousCrawlRate));
			string baseUrl2 = "crawlhealthreports.aspx";
			baseUrl2 = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(baseUrl2, base.CurrentSearchApplication);
			baseUrl2 = SearchApplicationAdminPageBase.AddParameterToUrl(baseUrl2, UrlParameters.StartTime, HttpUtility.UrlEncode(dateTime.ToString()));
			row[CrawlLog.Strings.AverageCrawlRateLink] = SearchApplicationAdminPageBase.AddParameterToUrl(baseUrl2, UrlParameters.EndTime, HttpUtility.UrlEncode(dateTime3.ToString()));
		}
		dataTable.AcceptChanges();
		return dataTable;
	}

	protected override void InitializeGridView(bool isPostBack)
	{
		base.InitializeGridView(isPostBack);
		if (!isPostBack && base.ContentSourceId > -1)
		{
			((GridView)(object)crawlLogGridView).Columns[0].Visible = false;
		}
	}

	protected void ContentSourceSelectionChanged(object sender, EventArgs args)
	{
		if (ContentSourceDropDownList.SelectedIndex > -1 && ContentSourceDropDownList.SelectedItem != null && int.TryParse(ContentSourceDropDownList.SelectedItem.Value, out var result))
		{
			base.ContentSourceId = result;
		}
	}
}
