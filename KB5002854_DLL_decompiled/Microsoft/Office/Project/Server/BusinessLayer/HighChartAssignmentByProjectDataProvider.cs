using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class HighChartAssignmentByProjectDataProvider : HighChartDataProvider
{
	protected override IEnumerable<ITimephasedWorkCollection> ProcessAssignmentData()
	{
		ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable source = ((base.ReportingData.ResourceAssignmentData == null) ? new ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataDataTable() : base.ReportingData.ResourceAssignmentData);
		return (from row in source.OfType<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>()
			group row by row.ProjectUID into grp
			select new TimephasedWorkCollection((from row in grp
				group row by row.ResourceUID).Select(delegate(IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> resGroup)
			{
				ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow resourceAssignmentDataRow = resGroup.First();
				return WrapTimephasedWorkObject(new ResourceAssignmentTimephasedWork(resGroup, resourceAssignmentDataRow.ResourceUID, resourceAssignmentDataRow.ResourceName), resGroup.Key);
			}), grp.Key, grp.First().ProjectName)).ToArray();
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
	}

	internal HighChartAssignmentByProjectDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
		: base(context, dataParameters)
	{
	}

	internal HighChartAssignmentByProjectDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParams, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek)
		: base(ds, dataParams, dispatcher, firstDayOfWeek)
	{
	}
}
