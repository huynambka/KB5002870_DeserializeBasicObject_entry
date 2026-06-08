using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class QueryReportPage : ReportPage
{
	internal static Color[] ChartColors = new Color[46]
	{
		ColorTranslator.FromHtml("#418CF0"),
		ColorTranslator.FromHtml("#FCB441"),
		ColorTranslator.FromHtml("#E0400A"),
		ColorTranslator.FromHtml("#056492"),
		ColorTranslator.FromHtml("#BFBFBF"),
		ColorTranslator.FromHtml("#1A3B69"),
		ColorTranslator.FromHtml("#FFE382"),
		ColorTranslator.FromHtml("#129CDD"),
		ColorTranslator.FromHtml("#CA6B4B"),
		ColorTranslator.FromHtml("#005CDB"),
		ColorTranslator.FromHtml("#F3D288"),
		ColorTranslator.FromHtml("#506381"),
		ColorTranslator.FromHtml("#F1B9A8"),
		ColorTranslator.FromHtml("#E0830A"),
		ColorTranslator.FromHtml("#7893BE"),
		ColorTranslator.FromHtml("#008000"),
		ColorTranslator.FromHtml("#0000FF"),
		ColorTranslator.FromHtml("#800080"),
		ColorTranslator.FromHtml("#00FF00"),
		ColorTranslator.FromHtml("#FF00FF"),
		ColorTranslator.FromHtml("#8FC7C7"),
		ColorTranslator.FromHtml("#FFFF00"),
		ColorTranslator.FromHtml("#808080"),
		ColorTranslator.FromHtml("#00FFFF"),
		ColorTranslator.FromHtml("#000080"),
		ColorTranslator.FromHtml("#800000"),
		ColorTranslator.FromHtml("#FF0000"),
		ColorTranslator.FromHtml("#808000"),
		ColorTranslator.FromHtml("#C0C0C0"),
		ColorTranslator.FromHtml("#FF63347"),
		ColorTranslator.FromHtml("#FFE4BF"),
		ColorTranslator.FromHtml("#FF8000"),
		ColorTranslator.FromHtml("#B8860B"),
		ColorTranslator.FromHtml("#C04000"),
		ColorTranslator.FromHtml("#6B8E23"),
		ColorTranslator.FromHtml("#CD8F3F"),
		ColorTranslator.FromHtml("#C0C000"),
		ColorTranslator.FromHtml("#228B22"),
		ColorTranslator.FromHtml("#D2691E"),
		ColorTranslator.FromHtml("#20B2AA"),
		ColorTranslator.FromHtml("#F4A460"),
		ColorTranslator.FromHtml("#00C000"),
		ColorTranslator.FromHtml("#8FBC8B"),
		ColorTranslator.FromHtml("#B22222"),
		ColorTranslator.FromHtml("#8B4513"),
		ColorTranslator.FromHtml("#C00000")
	};

	protected SPSlicerChoicesWebPart ApplicationTypeFilter;

	protected SPSlicerChoicesWebPart ImsFlowFilter;

	protected SPSlicerTextWebPart ResultPageUrlTextBox;

	protected ToolBarButton QueryLatencyTrendReportLink;

	protected ToolBarButton OverallQueryLatencyReportLink;

	protected ToolBarButton DefaultFlowQueryLatencyReportLink;

	protected ToolBarButton LocalSharePointFlowQueryLatencyReportLink;

	protected ToolBarButton PeopleFlowQueryLatencyReportLink;

	protected ToolBarButton FederationQueryLatencyReportLink;

	protected ToolBarButton IndexEngineQueryLatencyReportLink;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = string.Empty;
		switch (ReportDataSource.Metric)
		{
		case Metric.QueryLatencyTrend:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_QueryLatencyTrend);
			break;
		case Metric.QueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_OverallQueryLatency);
			break;
		case Metric.DefaultSharePointFlowQueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_DefaultFlowQueryLatency);
			break;
		case Metric.FederationQueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_FederationQueryLatency);
			break;
		case Metric.LocalSharePointFlowQueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_LocalSharePointFlowQueryLatency);
			break;
		case Metric.PeopleSearchFlowQueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_PeopleFlowQueryLatency);
			break;
		case Metric.IndexEngineQueryLatency:
			text = StringResourceManager.GetString(LocStringId.HealthReportTitleSSA_IndexEngineQueryLatency);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (pageTitle != null)
			{
				pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, text, new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			}
			if (pageHeader != null)
			{
				pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, text, new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			}
		}
		LoadSSAConfiguration();
	}

	protected override void InitializeReportWebParts(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		base.InitializeReportWebParts(dataSource, startDate, endDate, applicationId);
		InitializeFilters(dataSource, startDate, endDate, applicationId);
		InitializeReportLinks();
	}

	protected override void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId)
	{
		base.InitializeDataSource(dataSource, startDate, endDate, applicationId, machineId, dbComponentId);
		if (dataSource != null)
		{
			if (!(dataSource is QueryReportDataSource queryReportDataSource))
			{
				ULS.SendTraceTag(906375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReportDataSource must inherit from QueryReportDataSource for query health monitoring reports. Cannot initialize data source from filter selections.");
				return;
			}
			DataTable userFilterSelectionDataTable = GetUserFilterSelectionDataTable(ApplicationTypeFilter, "ApplicationType", addAll: false);
			queryReportDataSource.SetFilterTable(QueryAggregatorFilterType.ApplicationType, userFilterSelectionDataTable);
			DataTable userFilterSelectionDataTable2 = GetUserFilterSelectionDataTable(ImsFlowFilter, "ImsFlow", addAll: false);
			queryReportDataSource.SetFilterTable(QueryAggregatorFilterType.ImsFlow, userFilterSelectionDataTable2);
			DataTable userFilterSelectionDataTable3 = GetUserFilterSelectionDataTable(ResultPageUrlTextBox, "ResultPageUrl", addAll: false);
			queryReportDataSource.SetFilterTable(QueryAggregatorFilterType.ResultPageUrl, userFilterSelectionDataTable3);
		}
	}

	protected virtual void InitializeReportLinks()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("&");
		Dictionary<string, SPSlicerBaseWebPart> queryReportFilterWebParts = GetQueryReportFilterWebParts();
		queryReportFilterWebParts.Add("StartDate", StartDateFilter);
		queryReportFilterWebParts.Add("EndDate", EndDateFilter);
		foreach (SPSlicerBaseWebPart value in queryReportFilterWebParts.Values)
		{
			if (value == null)
			{
				continue;
			}
			string parameterName = value.ParameterName;
			List<string> userFilterSelection = GetUserFilterSelection(value);
			if (userFilterSelection.Count <= 0)
			{
				continue;
			}
			foreach (string item in userFilterSelection)
			{
				string text = SPHttpUtility.UrlKeyValueEncode(parameterName, item);
				stringBuilder.Append(text.Trim());
				stringBuilder.Append("&");
			}
		}
		string text2 = stringBuilder.ToString();
		char[] trimChars = new char[2] { '&', '?' };
		text2 = text2.TrimEnd(trimChars);
		if (QueryLatencyTrendReportLink != null)
		{
			QueryLatencyTrendReportLink.NavigateUrl = FormatPageUrlWithSSAId("QueryHealthReports.aspx") + text2;
		}
		if (OverallQueryLatencyReportLink != null)
		{
			OverallQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("OverallQueryLatency.aspx") + text2;
		}
		if (DefaultFlowQueryLatencyReportLink != null)
		{
			DefaultFlowQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("DefaultFlowQueryLatency.aspx") + text2;
		}
		if (LocalSharePointFlowQueryLatencyReportLink != null)
		{
			LocalSharePointFlowQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("SharePointSearchProviderQueryLatency.aspx") + text2;
		}
		if (PeopleFlowQueryLatencyReportLink != null)
		{
			PeopleFlowQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("PeopleSearchProviderQueryLatency.aspx") + text2;
		}
		if (FederationQueryLatencyReportLink != null)
		{
			FederationQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("FederationQueryLatency.aspx") + text2;
		}
		if (IndexEngineQueryLatencyReportLink != null)
		{
			IndexEngineQueryLatencyReportLink.NavigateUrl = FormatPageUrlWithSSAId("IndexEngineQueryLatency.aspx") + text2;
		}
	}

	protected virtual void InitializeFilters(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		Dictionary<string, SPSlicerBaseWebPart> queryReportFilterWebParts = GetQueryReportFilterWebParts();
		Dictionary<string, string[]> allUserFilterSelections = GetAllUserFilterSelections(queryReportFilterWebParts);
		DataTable tagsDataTable = ReadQueryTagsInRange(dataSource, queryReportFilterWebParts, startDate, endDate, applicationId);
		foreach (KeyValuePair<string, SPSlicerBaseWebPart> item in queryReportFilterWebParts)
		{
			if (((object)item.Value).GetType() == typeof(SPSlicerChoicesWebPart))
			{
				LoadFilterDisplayOptions(tagsDataTable, item.Value as SPSlicerChoicesWebPart, item.Key, allUserFilterSelections);
			}
		}
	}

	protected void LoadFilterDisplayOptions(DataTable tagsDataTable, SPSlicerChoicesWebPart filter, string columnName, Dictionary<string, string[]> filterRestrictions)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (filter != null && ((Control)(object)filter).Visible)
		{
			filter.AllowMultipleSelections = true;
			string filterExpression = FormFilterRestrictionWhereClause(filterRestrictions, columnName);
			DataRow[] array = tagsDataTable.Select(filterExpression);
			FilterValuePairCollection staticValues = filter.StaticValues;
			HashSet<string> hashSet = new HashSet<string>();
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				string text = dataRow[columnName] as string;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string[] array3 = text.Split(';');
				string[] array4 = array3;
				foreach (string text2 in array4)
				{
					if (!string.IsNullOrWhiteSpace(text2) && hashSet.Add(text2))
					{
						staticValues.Add(new FilterValuePair(text2, text2));
					}
				}
			}
		}
		stopwatch.Stop();
		ULS.SendTraceTag(906377u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HealthReport {0} population time: {1} ms", (filter != null) ? ((Control)(object)filter).ID : string.Empty, stopwatch.ElapsedMilliseconds);
	}

	protected virtual Dictionary<string, SPSlicerBaseWebPart> GetQueryReportFilterWebParts()
	{
		Dictionary<string, SPSlicerBaseWebPart> dictionary = new Dictionary<string, SPSlicerBaseWebPart>();
		dictionary.Add("ApplicationType", ApplicationTypeFilter);
		dictionary.Add("ResultPageUrl", ResultPageUrlTextBox);
		dictionary.Add("ImsFlow", ImsFlowFilter);
		return dictionary;
	}

	protected List<string> GetUserFilterSelection(SPSlicerBaseWebPart filter)
	{
		List<string> list = new List<string>();
		string[] array = null;
		if (((Control)(object)filter).Visible && filter.ParameterValues != null && filter.ParameterValues.Count > 0)
		{
			array = new string[filter.ParameterValues.Count];
			filter.ParameterValues.CopyTo(array, 0);
		}
		if (array != null)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(';');
				string[] array4 = array3;
				foreach (string item in array4)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	protected DataTable GetUserFilterSelectionDataTable(SPSlicerBaseWebPart filter, string filterColumnName, bool addAll)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(filterColumnName, typeof(string));
		IList<string> userFilterSelection = GetUserFilterSelection(filter);
		if (userFilterSelection != null)
		{
			foreach (string item in userFilterSelection)
			{
				string[] array = item.Split(';');
				string[] array2 = array;
				foreach (string value in array2)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[filterColumnName] = value;
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		if (addAll && (userFilterSelection == null || userFilterSelection.Count == 0) && filter is SPSlicerChoicesWebPart { StaticValues: not null } sPSlicerChoicesWebPart)
		{
			string[] array3 = null;
			array3 = FilterValues.PairsToValues(sPSlicerChoicesWebPart.StaticValues);
			if (array3 != null)
			{
				string[] array4 = array3;
				foreach (string value2 in array4)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[filterColumnName] = value2;
					dataTable.Rows.Add(dataRow2);
				}
			}
		}
		return dataTable;
	}

	protected Dictionary<string, string[]> GetAllUserFilterSelections(Dictionary<string, SPSlicerBaseWebPart> filters)
	{
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		foreach (KeyValuePair<string, SPSlicerBaseWebPart> filter in filters)
		{
			List<string> list = null;
			list = GetUserFilterSelection(filter.Value);
			if (list != null)
			{
				dictionary.Add(filter.Key, list.ToArray());
			}
		}
		return dictionary;
	}

	private DataTable ReadQueryTagsInRange(ReportDataSource dataSource, Dictionary<string, SPSlicerBaseWebPart> filters, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		List<SqlParameter> list = new List<SqlParameter>();
		SqlParameter sqlParameter = new SqlParameter("@applicationId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = applicationId;
		list.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@startDate", SqlDbType.DateTime);
		sqlParameter2.Value = startDate;
		list.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@endDate", SqlDbType.DateTime);
		sqlParameter3.Value = endDate;
		list.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@retrieveApplicationType", SqlDbType.Bit);
		sqlParameter4.Value = 0;
		list.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@retrieveResultPageUrl", SqlDbType.Bit);
		sqlParameter5.Value = 0;
		list.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@retrieveImsFlow", SqlDbType.Bit);
		sqlParameter6.Value = 0;
		list.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@retrieveTenantId", SqlDbType.Bit);
		sqlParameter7.Value = 0;
		list.Add(sqlParameter7);
		SqlParameter sqlParameter8 = new SqlParameter("@isVerbose", SqlDbType.Bit);
		sqlParameter8.Value = 1;
		list.Add(sqlParameter8);
		bool flag = false;
		foreach (string key in filters.Keys)
		{
			if (string.Equals(key, "ApplicationType"))
			{
				sqlParameter4.Value = 1;
				flag = true;
			}
			else if (string.Equals(key, "ResultPageUrl"))
			{
				sqlParameter5.Value = 1;
				flag = true;
			}
			else if (string.Equals(key, "ImsFlow"))
			{
				sqlParameter6.Value = 1;
				flag = true;
			}
		}
		if (dataSource is QueryReportDataSource queryReportDataSource && !queryReportDataSource.Settings.VerboseQueryMonitoring)
		{
			sqlParameter8.Value = 0;
		}
		DataTable result = new DataTable();
		if (flag)
		{
			result = DataAccess.ExecuteReportSproc((ILoggingProvider)(object)new TraceDiagnosticsProvider(), "Search_GetQueryTags", list);
		}
		return result;
	}

	private string FormFilterRestrictionWhereClause(Dictionary<string, string[]> filterRestrictions, string filterToIgnore)
	{
		string text = "";
		if (filterRestrictions != null)
		{
			bool flag = true;
			foreach (KeyValuePair<string, string[]> filterRestriction in filterRestrictions)
			{
				if (!(filterRestriction.Key != filterToIgnore))
				{
					continue;
				}
				string[] value = filterRestriction.Value;
				if (value == null || value.Length <= 0)
				{
					continue;
				}
				if (!flag)
				{
					text += " AND ";
				}
				else
				{
					flag = false;
				}
				text += $"{filterRestriction.Key} IN (";
				for (int i = 0; i < value.Length; i++)
				{
					if (i != 0)
					{
						text += ",";
					}
					text += $"'{value[i]}'";
				}
				text += ")";
			}
		}
		return text;
	}

	protected virtual void LoadSSAConfiguration()
	{
		if (!(ReportDataSource is QueryReportDataSource { ReportingComponentName: var reportingComponentName } queryReportDataSource))
		{
			return;
		}
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication();
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(((SPPersistedObject)searchServiceApplication).Id, reportingComponentName));
			ReportAggregationIntervalMinutes = queryHealthMonitoringSettingsWrapper.AggregatedBufferFlushTimeoutMinutes;
			queryReportDataSource.Settings = queryHealthMonitoringSettingsWrapper;
			for (int i = 0; i < QueryHealthMonitoringSettings.NumFilters(); i++)
			{
				if (!queryHealthMonitoringSettingsWrapper.AggregateOn((QueryAggregatorFilterType)i) && !queryHealthMonitoringSettingsWrapper.VerboseQueryMonitoring)
				{
					switch ((QueryAggregatorFilterType)i)
					{
					case QueryAggregatorFilterType.ApplicationType:
						((Control)(object)ApplicationTypeFilter).Visible = false;
						break;
					case QueryAggregatorFilterType.ImsFlow:
						((Control)(object)ImsFlowFilter).Visible = false;
						break;
					case QueryAggregatorFilterType.ResultPageUrl:
						((Control)(object)ResultPageUrlTextBox).Visible = false;
						break;
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1679515u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryReportPage: Search service application is null");
		}
	}
}
