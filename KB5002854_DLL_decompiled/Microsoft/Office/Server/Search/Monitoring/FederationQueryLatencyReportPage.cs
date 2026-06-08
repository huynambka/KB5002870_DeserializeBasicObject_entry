using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class FederationQueryLatencyReportPage : QueryReportPage
{
	private const string SourceTypeName = "SourceType";

	private const string FlowName = "FlowName";

	protected SPSlicerChoicesWebPart SourceTypeFilter;

	private Dictionary<string, string> _providerDisplayToFlowNameMap = new Dictionary<string, string>();

	protected override void InitializeFilters(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		base.InitializeFilters(dataSource, startDate, endDate, applicationId);
		DataTable dataTable = new DataTable();
		DataColumn column = new DataColumn("SourceType");
		dataTable.Columns.Add(column);
		FederationQueryLatencyChart federationQueryLatencyChart = Chart as FederationQueryLatencyChart;
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null) || ((applicationId != Guid.Empty) & (applicationId != ((SPPersistedObject)searchServiceApplication).Id)))
			{
				continue;
			}
			List<SearchProvider> searchProviderList = searchServiceApplication.GetSearchProviderList();
			if (searchProviderList == null)
			{
				continue;
			}
			foreach (SearchProvider item2 in searchProviderList)
			{
				if (!(item2.Id == SearchProvider.RemotePeopleProviderGuid))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[column] = item2.DisplayName;
					dataTable.Rows.Add(dataRow);
					_providerDisplayToFlowNameMap[item2.DisplayName] = item2.FlowName;
					federationQueryLatencyChart?.AddProvider(item2.FlowName, item2.DisplayName);
				}
			}
		}
		LoadFilterDisplayOptions(dataTable, SourceTypeFilter, "SourceType", null);
	}

	protected override void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId)
	{
		base.InitializeDataSource(dataSource, startDate, endDate, applicationId, machineId, dbComponentId);
		DataTable userFilterSelectionDataTable = GetUserFilterSelectionDataTable(SourceTypeFilter, "FlowName", addAll: true);
		foreach (DataRow row in userFilterSelectionDataTable.Rows)
		{
			string value = "";
			if (_providerDisplayToFlowNameMap.TryGetValue((string)row["FlowName"], out value))
			{
				row["FlowName"] = value;
			}
		}
		if (dataSource is FederationQueryLatencyReportDataSource federationQueryLatencyReportDataSource)
		{
			federationQueryLatencyReportDataSource.FlowNamesTable = userFilterSelectionDataTable;
		}
		else
		{
			ULS.SendTraceTag(906374u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReportDataSource must be of type FederationQueryLatencyReportDataSource for FederationQueryLatency health monitoring report");
		}
	}
}
