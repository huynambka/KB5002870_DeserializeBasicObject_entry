using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class IndexEngineQueryLatencyReportPage : QueryReportPage
{
	protected SPSlicerChoicesWebPart MachineNameFilter;

	private string MachineName = "MachineName";

	protected override void InitializeFilters(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		base.InitializeFilters(dataSource, startDate, endDate, applicationId);
		SortedList<string, string> sortedList = new SortedList<string, string>();
		IndexEngineQueryLatencyChart indexEngineQueryLatencyChart = Chart as IndexEngineQueryLatencyChart;
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication();
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			ISearchTopology activeTopology = searchServiceApplication.ActiveTopology;
			if (activeTopology != null)
			{
				foreach (ISearchComponent component in activeTopology.GetComponents())
				{
					if (component != null && component.GetType() == typeof(IndexComponent))
					{
						sortedList[component.ServerName] = component.ServerName;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1120207u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexEngineQueryLatencyReportPage: No active topology found for search application {0}. Cannot initialize index machine name filter.", ((SPPersistedObject)searchServiceApplication).Id);
			}
		}
		else
		{
			ULS.SendTraceTag(1679514u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexEngineQueryLatencyReportPage: Search service application is null");
		}
		DataTable dataTable = new DataTable();
		DataColumn column = new DataColumn(MachineName);
		dataTable.Columns.Add(column);
		foreach (string key in sortedList.Keys)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[column] = key;
			dataTable.Rows.Add(dataRow);
			indexEngineQueryLatencyChart?.AddMachineName(key);
		}
		LoadFilterDisplayOptions(dataTable, MachineNameFilter, MachineName, null);
	}

	protected override void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId)
	{
		base.InitializeDataSource(dataSource, startDate, endDate, applicationId, machineId, dbComponentId);
		DataTable userFilterSelectionDataTable = GetUserFilterSelectionDataTable(MachineNameFilter, MachineName, addAll: true);
		if (dataSource is IndexEngineQueryLatencyReportDataSource indexEngineQueryLatencyReportDataSource)
		{
			indexEngineQueryLatencyReportDataSource.MachineNamesTable = userFilterSelectionDataTable;
		}
		else
		{
			ULS.SendTraceTag(1120208u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReportDataSource must be of type IndexEngineQueryLatencyReportDataSource for IndexEngineQueryLatency health monitoring report");
		}
	}

	protected override void LoadSSAConfiguration()
	{
		if (!(ReportDataSource is QueryReportDataSource { ReportingComponentName: var reportingComponentName } queryReportDataSource))
		{
			return;
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null))
			{
				continue;
			}
			QueryHealthMonitoringSettingsWrapper queryHealthMonitoringSettingsWrapper = (queryReportDataSource.Settings = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(((SPPersistedObject)searchServiceApplication).Id, reportingComponentName)));
			if (queryHealthMonitoringSettingsWrapper.VerboseQueryMonitoring)
			{
				continue;
			}
			for (int i = 0; i < QueryHealthMonitoringSettings.NumFilters(); i++)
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
}
