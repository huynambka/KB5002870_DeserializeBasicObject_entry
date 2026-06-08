using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
public class CrawlLogContentSourcesPage : CrawlLogPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.ContentSourcesPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogContentSources_pagetitle), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogContentSources_pagetitle), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = $"{CrawlLog.Strings.ContentSourceName} {CrawlLog.Strings.SortOrder_Ascending}";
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

	protected void RowDataBound(object sender, GridViewRowEventArgs e)
	{
		GridViewRow row = e.Row;
		if (row.RowType == DataControlRowType.Header)
		{
			GridViewRow gridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = 1;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.Text = "";
			gridViewRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.ColumnSpan = 4;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.BackColor = ColorTranslator.FromHtml("#ECF7FF");
			tableCell.Text = StringResourceManager.GetString(LocStringId.CrawlLog_GridviewColumn_AverageCrawlDuration);
			gridViewRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.ColumnSpan = 5;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.BackColor = ColorTranslator.FromHtml("#ECF7EE");
			tableCell.Text = StringResourceManager.GetString(LocStringId.CrawlLog_GridviewColumn_Summary);
			gridViewRow.Cells.Add(tableCell);
			((Control)(object)crawlLogGridView).Controls[0].Controls.AddAt(0, gridViewRow);
		}
	}

	protected override DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		try
		{
			CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
			dataTable = crawlLog.GetCrawlStatisticsByContentSource();
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(799378u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlStatisticsByContentSource failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex.Message);
			throw ex;
		}
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.ContentSourceLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TargetIncrementalCrawlDurationAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.TargetIncrementalCrawlDurationLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.LastCrawlDurationAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageCrawlLast24HoursAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageCrawlLast7DaysAsString, typeof(string)));
		dataTable.Columns.Add(new DataColumn(CrawlLog.Strings.AverageCrawlLast30DaysAsString, typeof(string)));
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
		foreach (DataRow row in dataTable.Rows)
		{
			string crawlsPage = Urls.CrawlsPage;
			crawlsPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(crawlsPage, base.CurrentSearchApplication);
			crawlsPage = SearchApplicationAdminPageBase.AddParameterToUrl(crawlsPage, UrlParameters.ContentSourceID, row[CrawlLog.Strings.ContentSourceID].ToString());
			row[CrawlLog.Strings.ContentSourceLink] = crawlsPage;
			string uRLExplorerPage = Urls.URLExplorerPage;
			uRLExplorerPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(uRLExplorerPage, base.CurrentSearchApplication);
			uRLExplorerPage = SearchApplicationAdminPageBase.AddParameterToUrl(uRLExplorerPage, UrlParameters.ContentSourceID, row[CrawlLog.Strings.ContentSourceID].ToString());
			string errorsPage = Urls.ErrorsPage;
			errorsPage = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(errorsPage, base.CurrentSearchApplication);
			errorsPage = SearchApplicationAdminPageBase.AddParameterToUrl(errorsPage, UrlParameters.ContentSourceID, row[CrawlLog.Strings.ContentSourceID].ToString());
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
			TimeSpan timeSpan = (TimeSpan)row[CrawlLog.Strings.TargetIncrementalCrawlDuration];
			if (timeSpan == TimeSpan.MinValue)
			{
				row[CrawlLog.Strings.TargetIncrementalCrawlDurationAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_NoCrawlSchedule_Text);
			}
			else if (timeSpan == TimeSpan.MaxValue)
			{
				row[CrawlLog.Strings.TargetIncrementalCrawlDurationAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_IrregularCrawlSchedule_Text);
			}
			else
			{
				row[CrawlLog.Strings.TargetIncrementalCrawlDurationAsString] = SearchAdminUtils.FormatTimeSpan(timeSpan);
			}
			TimeSpan timeSpan2 = (TimeSpan)row[CrawlLog.Strings.LastCrawlDuration];
			if (timeSpan2 == TimeSpan.MinValue)
			{
				row[CrawlLog.Strings.LastCrawlDurationAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_NoCrawlDurationData_Text);
			}
			else
			{
				row[CrawlLog.Strings.LastCrawlDurationAsString] = SearchAdminUtils.FormatTimeSpan(timeSpan2);
			}
			TimeSpan timeSpan3 = (TimeSpan)row[CrawlLog.Strings.AverageCrawlLast24Hours];
			TimeSpan timeSpan4 = (TimeSpan)row[CrawlLog.Strings.AverageCrawlLast7Days];
			TimeSpan timeSpan5 = (TimeSpan)row[CrawlLog.Strings.AverageCrawlLast30Days];
			if (timeSpan3 == TimeSpan.MinValue)
			{
				row[CrawlLog.Strings.AverageCrawlLast24HoursAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_NoCrawlDurationData_Text);
			}
			else
			{
				row[CrawlLog.Strings.AverageCrawlLast24HoursAsString] = SearchAdminUtils.FormatTimeSpan(timeSpan3);
			}
			if (timeSpan4 == TimeSpan.MinValue)
			{
				row[CrawlLog.Strings.AverageCrawlLast7DaysAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_NoCrawlDurationData_Text);
			}
			else
			{
				row[CrawlLog.Strings.AverageCrawlLast7DaysAsString] = SearchAdminUtils.FormatTimeSpan(timeSpan4);
			}
			if (timeSpan5 == TimeSpan.MinValue)
			{
				row[CrawlLog.Strings.AverageCrawlLast30DaysAsString] = StringResourceManager.GetString(LocStringId.CrawlLog_ContentSourcesPage_NoCrawlDurationData_Text);
			}
			else
			{
				row[CrawlLog.Strings.AverageCrawlLast30DaysAsString] = SearchAdminUtils.FormatTimeSpan(timeSpan5);
			}
		}
		dataTable.AcceptChanges();
		return dataTable;
	}
}
