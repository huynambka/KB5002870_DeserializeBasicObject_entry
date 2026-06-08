using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentProcessingActivityReportPage : ReportPage
{
	protected SPSlicerChoicesWebPart NodeNameFilter;

	protected SPSlicerChoicesWebPart ContentProcessingSubFlowFilter;

	protected override void InitializeReportWebParts(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId)
	{
		FilterValuePairCollection staticValues = NodeNameFilter.StaticValues;
		staticValues.Add(new FilterValuePair("00000000-0000-0000-0000-000000000000", StringResourceManager.GetString(LocStringId.HealthReport_Filter_AllNodes)));
		NodeNameFilter.DefaultValue = "00000000-0000-0000-0000-000000000000";
		NodeNameFilter.AllowMultipleSelections = false;
		FilterValuePairCollection staticValues2 = ContentProcessingSubFlowFilter.StaticValues;
		staticValues2.Add(new FilterValuePair("00000000-0000-0000-0000-000000000000", StringResourceManager.GetString(LocStringId.HealthReport_Filter_AllSubFlows)));
		ContentProcessingSubFlowFilter.DefaultValue = "00000000-0000-0000-0000-000000000000";
		ContentProcessingSubFlowFilter.AllowMultipleSelections = true;
		FillFilters();
	}

	private void FillFilters()
	{
		using DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		SqlParameter sqlParameter = new SqlParameter("@applicationId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = GetCurrentApplicationName();
		using (SqlCommand sqlCommand = new SqlCommand(DataAccess.GetDocumentProcessingActivityFilterQuery()))
		{
			ILoggingProvider val = (ILoggingProvider)(object)new TraceDiagnosticsProvider();
			sqlCommand.Parameters.Add(sqlParameter);
			using SqlDataReader reader = val.ExecuteReader(sqlCommand);
			dataTable.Load(reader);
		}
		SetFilterValues(dataTable);
	}

	private void SetFilterValues(DataTable filterData)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (DataRow row in filterData.Rows)
		{
			string text = row["NodeName"].ToString();
			string text2 = row["SubFlow"].ToString();
			string text3 = row["MachineName"].ToString();
			NodeNameFilter.StaticValues.Add(new FilterValuePair(text, text));
			MachineIdFilter.StaticValues.Add(new FilterValuePair(text3, text3));
			if (!hashSet.Contains(text2))
			{
				ContentProcessingSubFlowFilter.StaticValues.Add(new FilterValuePair(text2, text2));
				hashSet.Add(text2);
			}
		}
	}

	private Guid GetCurrentApplicationName()
	{
		return Guid.Parse(base.CurrentSearchApplication.ApplicationName);
	}

	protected override void InitializeDataSource(ReportDataSource dataSource, DateTime startDate, DateTime endDate, Guid applicationId, string machineId, Guid dbComponentId)
	{
		base.InitializeDataSource(dataSource, startDate, endDate, applicationId, machineId, dbComponentId);
		if (!(dataSource is DocumentProcessingActivityDatatSource documentProcessingActivityDatatSource))
		{
			return;
		}
		documentProcessingActivityDatatSource.ApplicationId = GetCurrentApplicationName();
		if (NodeNameFilter.ParameterValues != null)
		{
			documentProcessingActivityDatatSource.NodeName = NodeNameFilter.ParameterValues[0];
		}
		else
		{
			documentProcessingActivityDatatSource.NodeName = "00000000-0000-0000-0000-000000000000";
		}
		documentProcessingActivityDatatSource.FlowName = "00000000-0000-0000-0000-000000000000";
		if (ContentProcessingSubFlowFilter.ParameterValues != null && ContentProcessingSubFlowFilter.ParameterValues.Count > 0)
		{
			documentProcessingActivityDatatSource.SelectedSubFlows = new string[ContentProcessingSubFlowFilter.ParameterValues.Count];
			ContentProcessingSubFlowFilter.ParameterValues.CopyTo(documentProcessingActivityDatatSource.SelectedSubFlows, 0);
			if (Array.IndexOf(documentProcessingActivityDatatSource.SelectedSubFlows, "00000000-0000-0000-0000-000000000000") > -1)
			{
				GetAllSubFlowsFromFilter(documentProcessingActivityDatatSource);
			}
		}
		else
		{
			GetAllSubFlowsFromFilter(documentProcessingActivityDatatSource);
		}
	}

	private void GetAllSubFlowsFromFilter(DocumentProcessingActivityDatatSource activitySource)
	{
		if (ContentProcessingSubFlowFilter.StaticValues != null && ContentProcessingSubFlowFilter.StaticValues.Count > 0)
		{
			activitySource.SelectedSubFlows = new string[ContentProcessingSubFlowFilter.StaticValues.Count];
			activitySource.SelectedSubFlows = FilterValues.PairsToValues(ContentProcessingSubFlowFilter.StaticValues);
		}
	}
}
