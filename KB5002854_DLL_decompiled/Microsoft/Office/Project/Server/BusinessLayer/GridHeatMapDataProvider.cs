using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class GridHeatMapDataProvider : CapacityPlanningDataProvider
{
	internal GridHeatMapDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
		: base(context, dataParameters)
	{
	}

	internal GridHeatMapDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParams, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek)
		: base(ds, dataParams, dispatcher, firstDayOfWeek)
	{
	}

	protected override IEnumerable<ITimephasedWorkCollection> ProcessAssignmentData()
	{
		ReportingResourceCapacityPlanningDataSet.ResourceProjectDataDataTable source = ((base.ReportingData.ResourceProjectData == null) ? new ReportingResourceCapacityPlanningDataSet.ResourceProjectDataDataTable() : base.ReportingData.ResourceProjectData);
		return (from row in source.OfType<ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow>()
			group row by row.ResourceUID into grp
			select new TimephasedWorkCollection((from row in grp
				group row by row.ProjectUID).Select(delegate(IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow> pjgroup)
			{
				ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow resourceProjectDataRow = pjgroup.First();
				return WrapTimephasedWorkObject(new ResourceProjectTimephasedWork(pjgroup, resourceProjectDataRow.ProjectUID, resourceProjectDataRow.ProjectName), grp.Key);
			}), grp.Key, grp.First().ResourceName)).ToArray();
	}

	protected override void QueueDataRequests(ISqlBatchRequest batchRequest, DAL dal)
	{
		base.QueueDataRequests(batchRequest, dal);
		dal.Reporting.ReportingResource.GetResourceWorkForProjects3(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.DataParameters.IncludeProposedBookings, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
		{
			base.ReportingData.Merge(result.DataSet);
		});
	}
}
