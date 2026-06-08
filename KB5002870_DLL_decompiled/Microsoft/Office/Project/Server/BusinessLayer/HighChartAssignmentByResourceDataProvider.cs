using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class HighChartAssignmentByResourceDataProvider : HighChartDataProvider
{
	protected override IEnumerable<ITimephasedWorkCollection> ProcessAssignmentData()
	{
		ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataDataTable source = ((base.ReportingData.AssignmentByResourceData == null) ? new ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataDataTable() : base.ReportingData.AssignmentByResourceData);
		return (from row in source.OfType<ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow>()
			group row by row.ResourceUID into grp
			select new TimephasedWorkCollection(new ITimephasedWork[1] { WrapTimephasedWorkObject(new AssignmentByResourceTimephasedWork(grp), grp.Key) }, grp.Key, grp.First().ResourceName)).ToArray();
	}

	internal HighChartAssignmentByResourceDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
		: base(context, dataParameters)
	{
	}

	internal HighChartAssignmentByResourceDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParams, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek)
		: base(ds, dataParams, dispatcher, firstDayOfWeek)
	{
	}

	protected override void QueueDataRequests(ISqlBatchRequest batchRequest, DAL dal)
	{
		base.QueueDataRequests(batchRequest, dal);
		if (FilterInactiveTasksInCapacityPlanningDatabaseUpgrade.IsInstalled(dal) && !KillSwitch.GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated)
		{
			dal.Reporting.ReportingResource.GetAssignmentByResource4(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.DataParameters.IncludeProposedBookings, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
		else
		{
			dal.Reporting.ReportingResource.GetAssignmentByResource3_Obsolete(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.DataParameters.IncludeProposedBookings, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
			{
				base.ReportingData.Merge(result.DataSet);
			});
		}
	}
}
