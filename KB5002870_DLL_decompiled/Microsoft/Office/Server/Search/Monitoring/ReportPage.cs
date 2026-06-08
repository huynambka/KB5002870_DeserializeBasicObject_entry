using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ReportPage : SearchApplicationAdminPageBase
{
	public static class UrlParameters
	{
		public static readonly string ContentSourceID = "csid";

		public static readonly string StartTime = "dtstart";

		public static readonly string EndTime = "dtend";
	}

	public enum ReportsPageType
	{
		CrawlRatePage,
		CrawlLatencyPage,
		CrawlFreshnessPage,
		CPUMemoryUsagePage,
		DocumentProcessingPage,
		CrawlQueuePage,
		HighPriTransactionsPage
	}

	protected const string DEFAULT_SELECTION = "00000000-0000-0000-0000-000000000000";

	protected const string Format_ColumnNumber = "{0:N0}";

	protected const string Format_ColumnNumberWithOneDecimal = "{0:0.#}";

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected ReportDataSource ReportDataSource;

	protected ReportDataSource SummaryDataSource;

	protected Microsoft.Office.Server.WebControls.Chart Chart;

	protected ReportDataSource ReportDataSource2;

	protected ReportDataSource SummaryDataSource2;

	protected Microsoft.Office.Server.WebControls.Chart Chart2;

	protected ReportDataSource ReportDataSource3;

	protected Microsoft.Office.Server.WebControls.Chart Chart3;

	private ArrayList allDataSources;

	private ArrayList allCharts;

	protected GridView FreshnessSummaryGridView;

	protected SPSlicerChoicesWebPart ContentSourcesIdFilter;

	protected SPSlicerChoicesWebPart MachineIdFilter;

	protected SPSlicerChoicesWebPart DBComponentFilter;

	protected SPSlicerChoicesWebPart CrawlTypeFilter;

	protected DateFilterWebPart StartDateFilter;

	protected DateFilterWebPart EndDateFilter;

	protected ApplyFiltersWebPart ApplyFilters;

	protected Panel ErrorPanelDiv;

	protected MessagePanel ErrorPanel;

	protected HyperLink HealthReportsHelpLink;

	protected int ReportAggregationIntervalMinutes = 1;

	protected ToolBarButton CrawlRateLink;

	protected ToolBarButton CrawlLatencyLink;

	protected ToolBarButton CrawlQueueLink;

	protected ToolBarButton CrawlFreshnessLink;

	protected ToolBarButton CPUMemoryUsageLink;

	protected ToolBarButton DocumentProcessingLink;

	protected ToolBarButton HighPriTransactionsLink;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private Dictionary<string, ContentSourceDescr> ContentSources;

	private Dictionary<string, int> UsedContentSourceName;

	public static RightToLeft PAGE_DIRECTION
	{
		get
		{
			if (!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				return RightToLeft.No;
			}
			return RightToLeft.Yes;
		}
	}

	protected int ContentSourceIdSelected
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

	protected string ContentSourceComposedIdSelected
	{
		get
		{
			if (((Control)(object)this).ViewState["ContentSourceComposed"] != null)
			{
				return (string)((Control)(object)this).ViewState["ContentSourceComposed"];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["ContentSourceComposed"] = value;
		}
	}

	protected string ContentSourceFilterNameSelected
	{
		get
		{
			if (((Control)(object)this).ViewState["ContentSourceFilter"] != null)
			{
				return (string)((Control)(object)this).ViewState["ContentSourceFilter"];
			}
			return string.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["ContentSourceFilter"] = value;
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
		try
		{
			base.AccessibleInReadOnlyMode = true;
			base.OnInit(e);
		}
		catch (SearchApplicationNotSelectedException ex)
		{
			ULS.SendTraceTag(1393371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "An error occurred {0}", ex.ToString());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			string text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.ContentSourceID];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
			{
				ContentSourceIdSelected = result;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.StartTime];
			if (!string.IsNullOrEmpty(text) && DateTime.TryParse(text, out var result2))
			{
				StartTime = result2;
			}
			text = ((Control)(object)this).Page.Request.QueryString[UrlParameters.EndTime];
			if (!string.IsNullOrEmpty(text) && DateTime.TryParse(text, out var result3))
			{
				EndTime = result3;
			}
		}
		else
		{
			ContentSourceIdSelected = -1;
			StartTime = DateTime.MinValue;
			EndTime = DateTime.MaxValue;
			ContentSourceComposedIdSelected = string.Empty;
			ContentSourceFilterNameSelected = string.Empty;
		}
		string format = "";
		switch (ReportDataSource.Metric)
		{
		case Metric.CrawlQueue:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_CrawlQueue_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.CrawlQueuePage);
			break;
		case Metric.CrawlRatePerType:
		case Metric.CrawlRatePerTypeSummary:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_CrawlRate_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.CrawlRatePage);
			break;
		case Metric.CrawlLatency:
		case Metric.CrawlLatencySummary:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_CrawlLatency_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.CrawlLatencyPage);
			break;
		case Metric.HighPriorityTransactions:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_HighPriTransactions_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.HighPriTransactionsPage);
			break;
		case Metric.DocumentProcessingActivity:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_DocumentsProcessingActivity_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.DocumentProcessingPage);
			break;
		case Metric.CrawlFreshness:
		case Metric.CrawlFreshnessSummary:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_CrawlFreshness_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			SetActiveToolbar(ReportsPageType.CrawlFreshnessPage);
			break;
		case Metric.CPUUsage:
		case Metric.MemoryUsage:
		case Metric.CPUMemoryCombinedUsage:
			format = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReports_CPUMemory_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			break;
		}
		if (pageTitle != null)
		{
			pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		}
		if (pageHeader != null)
		{
			pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		}
		if (DBComponentFilter != null)
		{
			string description = StringResourceManager.GetString(LocStringId.HealthReport_Filter_AllDBComponents);
			FilterValuePairCollection staticValues = DBComponentFilter.StaticValues;
			staticValues.Add(new FilterValuePair("00000000-0000-0000-0000-000000000000", description));
			DBComponentFilter.DefaultValue = "00000000-0000-0000-0000-000000000000";
			DBComponentFilter.AllowMultipleSelections = false;
		}
		if (CrawlTypeFilter != null)
		{
			string description2 = StringResourceManager.GetString(LocStringId.HealthReport_CrawlType_All);
			string text2 = StringResourceManager.GetString(LocStringId.HealthReport_CrawlType_FullIncremental);
			string text3 = StringResourceManager.GetString(LocStringId.HealthReport_CrawlType_Continuous);
			FilterValuePairCollection staticValues2 = CrawlTypeFilter.StaticValues;
			staticValues2.Add(new FilterValuePair("00000000-0000-0000-0000-000000000000", description2));
			staticValues2.Add(new FilterValuePair(text2, text2));
			staticValues2.Add(new FilterValuePair(text3, text3));
			CrawlTypeFilter.DefaultValue = "00000000-0000-0000-0000-000000000000";
			CrawlTypeFilter.AllowMultipleSelections = false;
		}
		if ((ReportDataSource.Metric == Metric.CrawlRatePerContentSource || ReportDataSource.Metric == Metric.CrawlRatePerContentSourceSummary || ReportDataSource.Metric == Metric.CrawlRatePerType || ReportDataSource.Metric == Metric.CrawlRatePerTypeSummary || ReportDataSource.Metric == Metric.CrawlLatencySummary || ReportDataSource.Metric == Metric.CrawlLatency || ReportDataSource.Metric == Metric.CrawlLoad || ReportDataSource.Metric == Metric.HighPriorityTransactions || ReportDataSource.Metric == Metric.DocumentProcessingActivity || ReportDataSource.Metric == Metric.CrawlFreshness || ReportDataSource.Metric == Metric.CrawlFreshnessSummary) && ContentSourcesIdFilter != null)
		{
			ContentSources = new Dictionary<string, ContentSourceDescr>();
			UsedContentSourceName = new Dictionary<string, int>();
			ContentSourcesIdFilter.AllowMultipleSelections = true;
		}
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication();
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			if (ReportDataSource.Metric == Metric.CrawlRatePerContentSource || ReportDataSource.Metric == Metric.CrawlRatePerContentSourceSummary || ReportDataSource.Metric == Metric.CrawlRatePerType || ReportDataSource.Metric == Metric.CrawlRatePerTypeSummary || ReportDataSource.Metric == Metric.CrawlLoad || ReportDataSource.Metric == Metric.CrawlLatency || ReportDataSource.Metric == Metric.HighPriorityTransactions || ReportDataSource.Metric == Metric.CrawlLatencySummary || ReportDataSource.Metric == Metric.DocumentProcessingActivity || ReportDataSource.Metric == Metric.CrawlFreshness || ReportDataSource.Metric == Metric.CrawlFreshnessSummary)
			{
				FillContentSources(searchServiceApplication);
			}
			if (MachineIdFilter != null)
			{
				SortedList<string, string> sortedList = new SortedList<string, string>();
				if (ReportDataSource.Metric != Metric.CPUUsage && ReportDataSource.Metric != Metric.MemoryUsage && ReportDataSource.Metric != Metric.CPUMemoryCombinedUsage)
				{
					string description3 = StringResourceManager.GetString(LocStringId.HealthReport_Filter_AllComponents);
					FilterValuePairCollection staticValues3 = MachineIdFilter.StaticValues;
					staticValues3.Add(new FilterValuePair("00000000-0000-0000-0000-000000000000", description3));
					MachineIdFilter.DefaultValue = "00000000-0000-0000-0000-000000000000";
					MachineIdFilter.AllowMultipleSelections = false;
				}
				if (ReportDataSource.Metric == Metric.CPUUsage || ReportDataSource.Metric == Metric.MemoryUsage || ReportDataSource.Metric == Metric.CPUMemoryCombinedUsage)
				{
					ISearchTopology activeTopology = searchServiceApplication.ActiveTopology;
					foreach (ISearchComponent component in activeTopology.GetComponents())
					{
						if (component != null && !sortedList.ContainsKey(component.ServerName))
						{
							sortedList.Add(component.ServerName, component.ServerName);
						}
					}
					if (sortedList.Count > 0)
					{
						MachineIdFilter.DefaultValue = sortedList[sortedList.Keys[0]];
					}
				}
				else if (ReportDataSource.Metric != Metric.DocumentProcessingActivity)
				{
					foreach (Microsoft.Office.Server.Search.Administration.CrawlComponent item in (IEnumerable<Microsoft.Office.Server.Search.Administration.CrawlComponent>)searchServiceApplication.CrawlComponents)
					{
						if (item != null && !sortedList.ContainsKey(item.ServerName))
						{
							sortedList.Add(item.ServerName, item.ServerName);
						}
					}
				}
				foreach (string key in sortedList.Keys)
				{
					AddMachineNameToFilter(key);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1679516u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReportPage: Search service application is null");
		}
		if (DBComponentFilter != null)
		{
			foreach (CrawlStore item2 in (IEnumerable<CrawlStore>)searchServiceApplication.CrawlStores)
			{
				FillDBComponents(item2);
			}
		}
		StartDateFilter.AdjustDisplayToLocalTime = true;
		StartDateFilter.DateOnly = false;
		if (StartTime != DateTime.MinValue)
		{
			StartDateFilter.SpecificDefaultValue = StartTime;
		}
		else
		{
			StartDateFilter.SpecificDefaultValue = DateTime.UtcNow.AddHours(-12.0);
		}
		StartDateFilter.DefaultValueKind = DateFilterDefaultValueKind.Specific;
		EndDateFilter.AdjustDisplayToLocalTime = true;
		EndDateFilter.DateOnly = false;
		if (EndTime != DateTime.MaxValue)
		{
			EndDateFilter.SpecificDefaultValue = EndTime;
		}
		else
		{
			EndDateFilter.SpecificDefaultValue = DateTime.UtcNow;
		}
		EndDateFilter.DefaultValueKind = DateFilterDefaultValueKind.Specific;
		ErrorPanelDiv.Visible = false;
		HealthReportsHelpLink.NavigateUrl = "javascript:HelpWindowKey('" + SearchAdminUtils.GetCentralAdminHelpTopic("CrawlDiagnosticsHealth") + "')";
		if (CrawlRateLink != null)
		{
			CrawlRateLink.NavigateUrl = FormatPageUrlWithSSAId("crawlhealthreports.aspx");
		}
		if (CrawlLatencyLink != null)
		{
			CrawlLatencyLink.NavigateUrl = FormatPageUrlWithSSAId("crawllatency.aspx");
		}
		if (CrawlQueueLink != null)
		{
			CrawlQueueLink.NavigateUrl = FormatPageUrlWithSSAId("crawlqueue.aspx");
		}
		if (CPUMemoryUsageLink != null)
		{
			CPUMemoryUsageLink.NavigateUrl = FormatPageUrlWithSSAId("cpumemoryusage.aspx");
		}
		if (DocumentProcessingLink != null)
		{
			DocumentProcessingLink.NavigateUrl = FormatPageUrlWithSSAId("documentprocessingactivity.aspx");
		}
		if (HighPriTransactionsLink != null)
		{
			HighPriTransactionsLink.NavigateUrl = FormatPageUrlWithSSAId("highprioritytransactions.aspx");
		}
		if (CrawlFreshnessLink != null)
		{
			CrawlFreshnessLink.NavigateUrl = FormatPageUrlWithSSAId("crawlfreshness.aspx");
		}
		allDataSources = new ArrayList();
		allDataSources.Add(ReportDataSource);
		allDataSources.Add(SummaryDataSource);
		allDataSources.Add(ReportDataSource2);
		allDataSources.Add(SummaryDataSource2);
		allDataSources.Add(ReportDataSource3);
		allCharts = new ArrayList();
		allCharts.Add(Chart);
		allCharts.Add(Chart2);
		allCharts.Add(Chart3);
		if (S2LeftNav_CentralAdmin != null && S2LeftNav_Searchfarmdashboard != null && S2LeftNav_Dashboard != null && Diagnostics != null && CrawlContent != null && QueriesAndResults != null && S2LeftNav_Searchfarmdashboard_Item != null)
		{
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
		}
		base.OnLoad(e);
	}

	protected void SetActiveToolbar(ReportsPageType pageType)
	{
		CrawlRateLink.ToggleOn = false;
		CrawlLatencyLink.ToggleOn = false;
		CrawlQueueLink.ToggleOn = false;
		CPUMemoryUsageLink.ToggleOn = false;
		DocumentProcessingLink.ToggleOn = false;
		HighPriTransactionsLink.ToggleOn = false;
		CrawlFreshnessLink.ToggleOn = false;
		CrawlRateLink.Padding = "2px";
		CrawlLatencyLink.Padding = "2px";
		CrawlQueueLink.Padding = "2px";
		CPUMemoryUsageLink.Padding = "2px";
		DocumentProcessingLink.Padding = "2px";
		HighPriTransactionsLink.Padding = "2px";
		CrawlFreshnessLink.Padding = "2px";
		switch (pageType)
		{
		case ReportsPageType.CrawlRatePage:
			CrawlRateLink.ToggleOn = true;
			break;
		case ReportsPageType.CrawlLatencyPage:
			CrawlLatencyLink.ToggleOn = true;
			break;
		case ReportsPageType.CrawlQueuePage:
			CrawlQueueLink.ToggleOn = true;
			break;
		case ReportsPageType.CPUMemoryUsagePage:
			CPUMemoryUsageLink.ToggleOn = true;
			break;
		case ReportsPageType.DocumentProcessingPage:
			DocumentProcessingLink.ToggleOn = true;
			break;
		case ReportsPageType.HighPriTransactionsPage:
			HighPriTransactionsLink.ToggleOn = true;
			break;
		case ReportsPageType.CrawlFreshnessPage:
			CrawlFreshnessLink.ToggleOn = true;
			break;
		}
	}

	protected virtual void InitializeReportWebParts(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		InitializeReportLinks(startDate, endDate);
	}

	private void GenerateUniqueContentSourceName(ref string contentSourceSeriesName)
	{
		string format = StringResourceManager.GetString(LocStringId.HealthReport_ContentSourceSeriesName);
		if (UsedContentSourceName.TryGetValue(contentSourceSeriesName, out var value))
		{
			value++;
			UsedContentSourceName[contentSourceSeriesName] = value;
			contentSourceSeriesName = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				contentSourceSeriesName,
				value.ToString(CultureInfo.InvariantCulture)
			});
		}
		else
		{
			UsedContentSourceName.Add(contentSourceSeriesName, 1);
		}
	}

	private void AddMachineNameToFilter(string serverName)
	{
		FilterValuePairCollection staticValues = MachineIdFilter.StaticValues;
		string value = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { serverName });
		string description = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { serverName });
		staticValues.Add(new FilterValuePair(value, description));
	}

	private void FillDBComponents(CrawlStore cs)
	{
		FilterValuePairCollection staticValues = DBComponentFilter.StaticValues;
		string value = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { cs.Id });
		string description = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { cs.Id });
		staticValues.Add(new FilterValuePair(value, description));
	}

	private void FillContentSources(SearchServiceApplication app)
	{
		if (ContentSourcesIdFilter == null)
		{
			return;
		}
		FilterValuePairCollection staticValues = ContentSourcesIdFilter.StaticValues;
		string format = StringResourceManager.GetString(LocStringId.HealthReport_Filter_ContentSourceFormat);
		ContentSourceCollection contentSourceCollection = null;
		Microsoft.Office.Server.Search.Administration.Content content = null;
		try
		{
			content = new Microsoft.Office.Server.Search.Administration.Content(app);
			contentSourceCollection = content.ContentSources;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1393372u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "An error occurred while retrieving the content sources for application {0}: {1}", ((SPPersistedObject)app).Id, ex.ToString());
			return;
		}
		foreach (ContentSource item in contentSourceCollection)
		{
			string contentSourceSeriesName = item.Name;
			GenerateUniqueContentSourceName(ref contentSourceSeriesName);
			string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				((SPPersistedObject)app).Id.ToString(),
				item.Id.ToString(CultureInfo.InvariantCulture)
			});
			string text2 = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				((SPPersistedObject)app).Name,
				contentSourceSeriesName
			});
			staticValues.Add(new FilterValuePair(text, text2));
			if (item.Id == ContentSourceIdSelected)
			{
				ContentSourceComposedIdSelected = text;
				ContentSourceFilterNameSelected = text2;
				ContentSourcesIdFilter.DefaultValue = text;
			}
			ContentSourceDescr contentSourceDescr = new ContentSourceDescr();
			contentSourceDescr.SearchServiceApplicationName = ((SPPersistedObject)app).Name;
			contentSourceDescr.SearchServiceApplicationId = ((SPPersistedObject)app).Id;
			contentSourceDescr.ContentSourceName = contentSourceSeriesName;
			contentSourceDescr.ContentSourceId = item.Id;
			contentSourceDescr.SearchServiceApplicationNameGuid = app.ApplicationName;
			ContentSources[text] = contentSourceDescr;
		}
	}

	protected virtual void InitializeAllDataSources(DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId, int crawlTypeId)
	{
		foreach (ReportDataSource allDataSource in allDataSources)
		{
			if (allDataSource != null && (allDataSource.Metric == Metric.CrawlFreshness || allDataSource.Metric == Metric.CrawlFreshnessSummary))
			{
				InitializeDataSource(allDataSource, startDate, endDate, applicationId, machineId, dbComponentId, crawlTypeId);
			}
			else
			{
				InitializeDataSource(allDataSource, startDate, endDate, applicationId, machineId, dbComponentId);
			}
		}
	}

	protected virtual string GetURLWithParameters(string url, DateTime startDate, DateTime endDate)
	{
		url = SearchApplicationAdminPageBase.AddParameterToUrl(url, UrlParameters.StartTime, HttpUtility.UrlEncode(startDate.ToString()));
		url = SearchApplicationAdminPageBase.AddParameterToUrl(url, UrlParameters.EndTime, HttpUtility.UrlEncode(endDate.ToString()));
		return url;
	}

	protected virtual void InitializeReportLinks(DateTime startDate, DateTime endDate)
	{
		if (CrawlRateLink != null)
		{
			CrawlRateLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("crawlhealthreports.aspx"), startDate, endDate);
		}
		if (CrawlLatencyLink != null)
		{
			CrawlLatencyLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("crawllatency.aspx"), startDate, endDate);
		}
		if (CrawlQueueLink != null)
		{
			CrawlQueueLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("crawlqueue.aspx"), startDate, endDate);
		}
		if (CPUMemoryUsageLink != null)
		{
			CPUMemoryUsageLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("cpumemoryusage.aspx"), startDate, endDate);
		}
		if (DocumentProcessingLink != null)
		{
			DocumentProcessingLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("documentprocessingactivity.aspx"), startDate, endDate);
		}
		if (HighPriTransactionsLink != null)
		{
			HighPriTransactionsLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("highprioritytransactions.aspx"), startDate, endDate);
		}
		if (CrawlFreshnessLink != null)
		{
			CrawlFreshnessLink.NavigateUrl = GetURLWithParameters(FormatPageUrlWithSSAId("crawlfreshness.aspx"), startDate, endDate);
		}
	}

	protected virtual void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId)
	{
		InitializeDataSource(dataSource, startDate, endDate, applicationId, machineId, dbComponentId, -1);
	}

	protected virtual void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId, int crawlTypeId)
	{
		if (dataSource == null)
		{
			return;
		}
		dataSource.ApplicationId = applicationId;
		dataSource.StartDate = startDate;
		dataSource.EndDate = endDate;
		if (dataSource.Metric == Metric.CrawlQueue)
		{
			dataSource.DatabaseId = dbComponentId;
		}
		if (dataSource.Metric == Metric.CrawlLoad || dataSource.Metric == Metric.CPUUsage || dataSource.Metric == Metric.MemoryUsage || dataSource.Metric == Metric.CPUMemoryCombinedUsage)
		{
			dataSource.MachineName = machineId;
		}
		if (dataSource.Metric == Metric.CrawlFreshness || dataSource.Metric == Metric.CrawlFreshnessSummary)
		{
			dataSource.CrawlType = crawlTypeId;
		}
		if (dataSource.Metric != Metric.CrawlRatePerContentSource && dataSource.Metric != Metric.CrawlRatePerContentSourceSummary && dataSource.Metric != Metric.CrawlRatePerType && dataSource.Metric != Metric.CrawlRatePerTypeSummary && dataSource.Metric != Metric.CrawlLatency && dataSource.Metric != Metric.HighPriorityTransactions && dataSource.Metric != Metric.CrawlLatencySummary && dataSource.Metric != Metric.CrawlLoad && dataSource.Metric != Metric.DocumentProcessingActivity && dataSource.Metric != Metric.CrawlFreshness && dataSource.Metric != Metric.CrawlFreshnessSummary)
		{
			return;
		}
		if (MachineIdFilter != null)
		{
			dataSource.MachineName = machineId;
		}
		List<ContentSourceDescr> list = new List<ContentSourceDescr>();
		string[] array = null;
		if (ContentSourcesIdFilter.ParameterValues != null && ContentSourcesIdFilter.ParameterValues.Count > 0)
		{
			array = new string[ContentSourcesIdFilter.ParameterValues.Count];
			ContentSourcesIdFilter.ParameterValues.CopyTo(array, 0);
		}
		else if (ContentSourceIdSelected != -1)
		{
			array = new string[1] { ContentSourceComposedIdSelected };
		}
		if ((array == null || array.Length == 0) && ContentSourcesIdFilter.StaticValues != null)
		{
			array = FilterValues.PairsToValues(ContentSourcesIdFilter.StaticValues);
		}
		if (array != null)
		{
			string[] array2 = array;
			foreach (string key in array2)
			{
				ContentSourceDescr contentSourceDescr = ContentSources[key];
				if (contentSourceDescr != null && (applicationId == Guid.Empty || applicationId == contentSourceDescr.SearchServiceApplicationId))
				{
					list.Add(contentSourceDescr);
				}
			}
		}
		dataSource.ContentSources = list;
	}

	protected override void OnPreRender(EventArgs e)
	{
		bool flag = false;
		bool flag2 = false;
		ApplyFilters.AllowPersonalizeChoices = false;
		DateTime result = DateTime.UtcNow.AddHours(-12.0);
		if (StartDateFilter != null && StartDateFilter.ParameterValues != null && !DateTime.TryParse(StartDateFilter.ParameterValues[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
		{
			ErrorPanel.AddMessage(MessageKind.Error, htmlEncode: true, StringResourceManager.GetString(LocStringId.Monitoring_InvalidFilterStartDateFormat));
			flag = true;
			flag2 = true;
		}
		DateTime result2 = DateTime.UtcNow;
		if (EndDateFilter != null && EndDateFilter.ParameterValues != null && !DateTime.TryParse(EndDateFilter.ParameterValues[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out result2))
		{
			ErrorPanel.AddMessage(MessageKind.Error, htmlEncode: true, StringResourceManager.GetString(LocStringId.Monitoring_InvalidFilterEndDateFormat));
			flag = true;
			flag2 = true;
		}
		Guid applicationId = Guid.Empty;
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).Count > 1)
		{
			applicationId = base.SearchApplicationId;
		}
		foreach (Microsoft.Office.Server.WebControls.Chart allChart in allCharts)
		{
			if (allChart != null)
			{
				allChart.SuppressExceptions = true;
			}
		}
		string machineId = string.Empty;
		if (MachineIdFilter != null && MachineIdFilter.ParameterValues != null)
		{
			machineId = MachineIdFilter.ParameterValues[0];
		}
		Guid dbComponentId = Guid.Empty;
		if (DBComponentFilter != null && DBComponentFilter.ParameterValues != null)
		{
			dbComponentId = new Guid(DBComponentFilter.ParameterValues[0]);
		}
		int crawlTypeId = 2;
		if (CrawlTypeFilter != null && CrawlTypeFilter.ParameterValues != null)
		{
			if (CrawlTypeFilter.ParameterValues[0].Equals("Full / Incremental"))
			{
				crawlTypeId = 0;
			}
			else if (CrawlTypeFilter.ParameterValues[0].Equals("Continuous"))
			{
				crawlTypeId = 1;
			}
		}
		if ((SPPersistedObject)(object)SPUsageApplicationProxy.Default == (SPPersistedObject)null)
		{
			ErrorPanel.AddMessage(MessageKind.Error, htmlEncode: true, SPResource.GetString(CultureInfo.CurrentCulture, "SPUsageApplicationNotFoundExceptionMessage", new object[0]));
			flag = true;
		}
		else if (!flag2 && DateTime.Compare(result, result2) >= 0)
		{
			ErrorPanel.AddMessage(MessageKind.Error, htmlEncode: true, StringResourceManager.GetString(LocStringId.Monitoring_InvalidFilterDateOrder));
			flag = true;
		}
		if (flag)
		{
			ErrorPanelDiv.Visible = true;
			foreach (ReportDataSource allDataSource in allDataSources)
			{
				if (allDataSource != null)
				{
					allDataSource.Metric = Metric.Unspecified;
				}
			}
			foreach (Microsoft.Office.Server.WebControls.Chart allChart2 in allCharts)
			{
				if (allChart2 != null)
				{
					allChart2.Visible = false;
				}
			}
		}
		else
		{
			InitializeReportWebParts(ReportDataSource, result, result2, applicationId);
			InitializeAllDataSources(result, result2, applicationId, machineId, dbComponentId, crawlTypeId);
			foreach (Microsoft.Office.Server.WebControls.Chart allChart3 in allCharts)
			{
				if (allChart3 != null)
				{
					if (!string.IsNullOrEmpty(allChart3.DataSourceID))
					{
						allChart3.DataBind();
					}
					else
					{
						CustomDataBind();
					}
					ConvertFromUtc(allChart3);
					SetDefaultYIfNoDataToDisplay(allChart3, ReportDataSource.Metric);
					InsertZeroDataPoints(result, result2, allChart3);
				}
			}
		}
		base.OnPreRender(e);
	}

	private void CustomDataBind()
	{
		Metric metric = ReportDataSource.Metric;
		if (metric != Metric.CrawlRatePerContentSource)
		{
			throw new InvalidOperationException("Unrecognized Metric");
		}
	}

	protected void CrawlRatePerTypeSummary_RowDataBound(object sender, EventArgs e)
	{
		DetailsView detailsView = (DetailsView)sender;
		DetailsViewRowCollection rows = detailsView.Rows;
		if (rows.Count > 0)
		{
			DetailsViewRow detailsViewRow = rows[0];
			if (double.TryParse(detailsViewRow.Cells[1].Text.ToString(), out var result))
			{
				result /= 60.0;
				detailsViewRow.Cells[1].Text = string.Format(CultureInfo.CurrentCulture, "{0:0.#}", new object[1] { result });
			}
			else
			{
				detailsViewRow.Cells[1].Text = "";
			}
		}
	}

	protected void CrawlRatePerContentSourceSummary_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			if (double.TryParse(e.Row.Cells[1].Text.ToString(), out var result))
			{
				result /= 60.0;
				e.Row.Cells[1].Text = string.Format(CultureInfo.CurrentCulture, "{0:0.#}", new object[1] { result });
			}
			else
			{
				e.Row.Cells[1].Text = "";
			}
		}
	}

	protected void CrawlLatencySummary_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType != DataControlRowType.DataRow)
		{
			return;
		}
		for (int i = 1; i < e.Row.Cells.Count; i++)
		{
			if (int.TryParse(e.Row.Cells[i].Text.ToString(), out var result) && result > 0)
			{
				e.Row.Cells[i].Text = string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { result });
			}
		}
	}

	protected void CrawlFreshnessSummary_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			int result = 0;
			if (!int.TryParse(e.Row.Cells[11].Text.ToString(), out result))
			{
				return;
			}
			int num = -1;
			bool flag = true;
			if (!int.TryParse(e.Row.Cells[2].Text.ToString(), out var result2))
			{
				result2 = 0;
			}
			e.Row.Cells[2].Text = string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { result2 });
			for (int i = 3; i < e.Row.Cells.Count; i++)
			{
				double result3 = 0.0;
				if (i == e.Row.Cells.Count - 1)
				{
					result3 = 100.0;
				}
				else if (double.TryParse(e.Row.Cells[i].Text.ToString(), out result3) && result2 > 0)
				{
					result3 = 100.0 * (result3 / (double)result2);
				}
				e.Row.Cells[i].Text = string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { result3 }) + "%";
				if (result3 < 25.0)
				{
					e.Row.Cells[i].BackColor = Color.FromName("#C1C1C1");
					continue;
				}
				if (result3 < 50.0)
				{
					e.Row.Cells[i].BackColor = Color.FromName("#D2D2D2");
					continue;
				}
				if (result3 < 75.0)
				{
					e.Row.Cells[i].BackColor = Color.FromName("#E3E3E3");
					continue;
				}
				if (result3 < 89.9)
				{
					e.Row.Cells[i].BackColor = Color.FromName("#F2F2F2");
					continue;
				}
				e.Row.Cells[i].BackColor = Color.FromName("#FFFFFF");
				if (flag)
				{
					num = i;
					flag = false;
				}
			}
			switch (num)
			{
			case 3:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan10Min_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#09FF00");
				break;
			case 4:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan30Min_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#8BFF87");
				break;
			case 5:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan1Hour_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#ABFF87");
				break;
			case 6:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan4Hours_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#BDFF87");
				break;
			case 7:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan12Hours_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#BDFF87");
				break;
			case 8:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan1Day_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#FFF387");
				break;
			case 9:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan2Days_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#FFB787");
				break;
			case 10:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.HealthReport_Summary_LessThan3Days_Label);
				e.Row.Cells[1].BackColor = Color.FromName("#FF8787");
				break;
			default:
				e.Row.Cells[1].Text = StringResourceManager.GetString(LocStringId.LogCrawlHistory_ContinuousCrawlRate);
				break;
			}
		}
		else if (e.Row.RowType == DataControlRowType.Header)
		{
			GridViewRow gridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
			e.Row.Cells[3].Style.Add("BORDER-BOTTOM", "#09FF00 3px solid");
			e.Row.Cells[4].Style.Add("BORDER-BOTTOM", "#8BFF87 3px solid");
			e.Row.Cells[5].Style.Add("BORDER-BOTTOM", "#ABFF87 3px solid");
			e.Row.Cells[6].Style.Add("BORDER-BOTTOM", "#BDFF87 3px solid");
			e.Row.Cells[7].Style.Add("BORDER-BOTTOM", "#BDFF87 3px solid");
			e.Row.Cells[8].Style.Add("BORDER-BOTTOM", "#FFF387 3px solid");
			e.Row.Cells[9].Style.Add("BORDER-BOTTOM", "#FFB787 3px solid");
			e.Row.Cells[10].Style.Add("BORDER-BOTTOM", "#FF8787 3px solid");
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = 3;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.BackColor = ColorTranslator.FromHtml("#ECF7FF");
			tableCell.Text = StringResourceManager.GetString(LocStringId.HealthReportLabel_Summary);
			gridViewRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.ColumnSpan = 9;
			tableCell.HorizontalAlign = HorizontalAlign.Center;
			tableCell.BackColor = ColorTranslator.FromHtml("#ECF7EE");
			tableCell.Text = StringResourceManager.GetString(LocStringId.HealthReportLabel_Distribution);
			gridViewRow.Cells.Add(tableCell);
			if (FreshnessSummaryGridView != null)
			{
				FreshnessSummaryGridView.Controls[0].Controls.AddAt(0, gridViewRow);
			}
		}
	}

	private void InsertZeroDataPoints(DateTime startDate, DateTime endDate, Microsoft.Office.Server.WebControls.Chart CurrentChart)
	{
		Metric metric = ReportDataSource.Metric;
		TimeSpan value;
		TimeSpan value2;
		if (metric == Metric.QueryLatencyTrend)
		{
			value = TimeSpan.FromHours(1.0);
			value2 = TimeSpan.FromMinutes(5.0);
		}
		else
		{
			value = TimeSpan.FromMinutes(ReportAggregationIntervalMinutes);
			value2 = TimeSpan.FromSeconds(30.0);
		}
		DateTime dateTime = new DateTime(1, 1, 1, 1, 0, 0);
		double num = dateTime.Add(value2).ToOADate() - dateTime.ToOADate();
		double num2 = dateTime.Add(value).Add(value2).ToOADate() - dateTime.ToOADate();
		double num3 = dateTime.Add(value).Add(value).Add(value2)
			.ToOADate() - dateTime.ToOADate();
		double num4 = dateTime.Add(value).ToOADate() - dateTime.ToOADate();
		double num5 = startDate.ToLocalTime().ToOADate();
		double num6 = endDate.ToLocalTime().ToOADate();
		if (CurrentChart == null)
		{
			return;
		}
		foreach (Series item in CurrentChart.Series)
		{
			DataPointCollection points = item.Points;
			if (points.Count == 0)
			{
				points.InsertXY(0, num5, 0);
				points.InsertXY(0, num6, 0);
				continue;
			}
			CurrentChart.DataManipulator.Sort(PointSortOrder.Ascending, "X", item);
			for (int i = 0; i < item.Points.Count - 1; i++)
			{
				double xValue = points[i].XValue;
				double xValue2 = points[i + 1].XValue;
				if (xValue2 - xValue > num2)
				{
					points.InsertXY(i + 1, xValue + num4, 0);
					i++;
					if (xValue2 - xValue > num3)
					{
						points.InsertXY(i + 1, xValue2 - num4, 0);
						i++;
					}
				}
			}
			double xValue3 = points[0].XValue;
			double num7 = Math.Abs(num5 - xValue3);
			if (num7 > num)
			{
				points.InsertXY(0, xValue3 - num4, 0);
				if (num7 > num2)
				{
					DataPoint dataPoint = new DataPoint();
					dataPoint.XValue = num5;
					points.Insert(0, dataPoint);
				}
			}
			xValue3 = points[points.Count - 1].XValue;
			double num8 = Math.Abs(num6 - xValue3);
			if (num8 > num)
			{
				points.InsertXY(points.Count, xValue3 + num4, 0);
				if (num8 > num2)
				{
					DataPoint dataPoint2 = new DataPoint();
					dataPoint2.XValue = num6;
					points.Insert(points.Count, dataPoint2);
				}
			}
		}
	}

	private static void SetDefaultYIfNoDataToDisplay(Microsoft.Office.Server.WebControls.Chart Chart, Metric chartType)
	{
		HashSet<string> hashSet = new HashSet<string>();
		double num = 10.0;
		if (chartType == Metric.CrawlRatePerContentSource || chartType == Metric.CrawlRatePerType)
		{
			num = 1.0;
		}
		if (Chart == null)
		{
			return;
		}
		foreach (Series item3 in Chart.Series)
		{
			string item = item3.ChartArea + item3.YAxisType;
			if (hashSet.Contains(item))
			{
				continue;
			}
			foreach (DataPoint point in item3.Points)
			{
				bool flag = false;
				double[] yValues = point.YValues;
				foreach (double num2 in yValues)
				{
					if (num2 >= num)
					{
						hashSet.Add(item);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		foreach (ChartArea chartArea in Chart.ChartAreas)
		{
			string item2 = chartArea.Name + AxisType.Primary;
			if (!hashSet.Contains(item2))
			{
				SetAxisInterval(Chart.ChartAreas["ChartArea1"].AxisY, chartType);
			}
			item2 = chartArea.Name + AxisType.Secondary;
			if (!hashSet.Contains(item2))
			{
				SetAxisInterval(Chart.ChartAreas["ChartArea1"].AxisY2, chartType);
			}
		}
	}

	private static void SetAxisInterval(Axis axis, Metric chartType)
	{
		if (chartType == Metric.CrawlRatePerContentSource || chartType == Metric.CrawlRatePerType)
		{
			axis.MajorGrid.Interval = 0.1;
			axis.MajorTickMark.Interval = 0.1;
			axis.LabelStyle.Interval = 0.1;
		}
		else
		{
			axis.MajorGrid.Interval = 1.0;
			axis.MajorTickMark.Interval = 1.0;
			axis.LabelStyle.Interval = 1.0;
		}
	}

	private static void ConvertFromUtc(Microsoft.Office.Server.WebControls.Chart Chart)
	{
		if (Chart == null)
		{
			return;
		}
		foreach (Series item in Chart.Series)
		{
			foreach (DataPoint point in item.Points)
			{
				point.XValue = DateTime.FromOADate(point.XValue).ToLocalTime().ToOADate();
			}
		}
	}
}
