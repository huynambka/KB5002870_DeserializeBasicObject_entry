using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class GridDataProvider : CapacityPlanningDataProvider
{
	private TextConverter _textConv;

	internal GridDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
		: base(context, dataParameters)
	{
		_textConv = new TextConverter(context);
	}

	internal GridDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParams, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek, TextConverter textConv)
		: base(ds, dataParams, dispatcher, firstDayOfWeek)
	{
		_textConv = textConv;
	}

	protected override ITimephasedWork WrapTimephasedWorkObject(ITimephasedWork work, Guid resUid)
	{
		return base.WrapTimephasedWorkObject(work, resUid);
	}

	protected override IEnumerable<ITimephasedWorkCollection> ProcessAssignmentData()
	{
		ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable source = ((base.ReportingData.ResourceAssignmentData == null) ? new ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable() : base.ReportingData.ResourceAssignmentData);
		ReportingResourceCapacityPlanningDataSet.TimesheetDataDataTable source2 = ((base.ReportingData.TimesheetData == null) ? new ReportingResourceCapacityPlanningDataSet.TimesheetDataDataTable() : base.ReportingData.TimesheetData);
		Dictionary<Guid, string> resNameByResUid = new Dictionary<Guid, string>();
		Dictionary<Guid, IEnumerable<ITimephasedWork>> dictionary = (from row in source.OfType<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>()
			group row by row.ResourceUID).Apply(delegate(IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> grpByResUid)
		{
			ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow resourceAssignmentDataRow = grpByResUid.FirstOrDefault((ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow assnRow) => !string.IsNullOrWhiteSpace(assnRow.ResourceName));
			if (resourceAssignmentDataRow != null)
			{
				resNameByResUid[grpByResUid.Key] = resourceAssignmentDataRow.ResourceName;
			}
		}).ToDictionary((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> grpByResUid) => grpByResUid.Key, (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> grpByResUid) => grpByResUid.GroupBy((ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow row) => row.ProjectUID, delegate(Guid key, IEnumerable<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> rowsByPrj)
		{
			ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow representativeRow = rowsByPrj.First();
			if (rowsByPrj.Any((ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow row) => row.UtilSetting != representativeRow.UtilSetting))
			{
				rowsByPrj.Apply(delegate(ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow row)
				{
					row.UtilSetting = 2m;
				});
			}
			return WrapTimephasedWorkObject(new ResourceAssignmentTimephasedWork(rowsByPrj, representativeRow.ProjectUID, representativeRow.ProjectName), grpByResUid.Key);
		}));
		IEnumerable<IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.TimesheetDataRow>> enumerable = from row in source2.OfType<ReportingResourceCapacityPlanningDataSet.TimesheetDataRow>()
			group row by row.ResourceUID;
		foreach (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.TimesheetDataRow> grp in enumerable)
		{
			IEnumerable<ITimephasedWork> enumerable2 = (from row in grp
				group row by row.TimesheetUID).Select((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.TimesheetDataRow> tsGroup, int idx) => WrapTimephasedWorkObject(new TimesheetTimephasedWork(tsGroup, _textConv, idx + 1), grp.Key));
			if (dictionary.TryGetValue(grp.Key, out var value))
			{
				dictionary[grp.Key] = value.Concat(enumerable2);
				continue;
			}
			dictionary[grp.Key] = enumerable2;
			ReportingResourceCapacityPlanningDataSet.TimesheetDataRow timesheetDataRow = grp.FirstOrDefault((ReportingResourceCapacityPlanningDataSet.TimesheetDataRow tsRow) => !string.IsNullOrWhiteSpace(tsRow.ResourceName));
			if (timesheetDataRow != null)
			{
				resNameByResUid[grp.Key] = timesheetDataRow.ResourceName;
			}
		}
		return dictionary.Select(delegate(KeyValuePair<Guid, IEnumerable<ITimephasedWork>> kvp)
		{
			if (!resNameByResUid.TryGetValue(kvp.Key, out var value2))
			{
				ULS.SendTraceTag(22103002u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "GridDataProvider.ProcessAssignmentData(): Unable to find resource name for res uid {0}.", kvp.Key);
				value2 = string.Empty;
			}
			return new TimephasedWorkCollection(kvp.Value, kvp.Key, value2);
		}).ToArray();
	}

	protected override void QueueDataRequests(ISqlBatchRequest batchRequest, DAL dal)
	{
		base.QueueDataRequests(batchRequest, dal);
		if (FilterInactiveTasksInCapacityPlanningDatabaseUpgrade.IsInstalled(dal) && !KillSwitch.GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated)
		{
			dal.Reporting.ReportingResource.GetAssignmentsForResources4(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.DataParameters.IncludeProposedBookings, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
		else
		{
			dal.Reporting.ReportingResource.GetAssignmentsForResources3_Obsolete(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.DataParameters.IncludeProposedBookings, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
		if (!KillSwitch.CapacityPlanningShowCompleteTSDataKillSwitch_IsActivated && ShowCompleteTSDataInCapacityPlanningDatabaseUpgrade.IsInstalled(dal))
		{
			dal.Reporting.ReportingResource.GetTimesheetsForResources3(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
		else
		{
			dal.Reporting.ReportingResource.GetTimesheetsForResources2_Obsolete(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
	}
}
