using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class HighChartDataProvider : CapacityPlanningDataProvider
{
	private IResourceCapacity _capacitySum;

	internal IResourceCapacity CapacitySum
	{
		get
		{
			if (_capacitySum == null)
			{
				_capacitySum = new ResourceTimephasedCapacity(base.ReportingData.CapacitySumData ?? new ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable());
			}
			return WrapCapacity(_capacitySum);
		}
	}

	protected override IEnumerable<DateTime> IntervalStartDates
	{
		get
		{
			if (SPKillSwitch.IsActivated(CapacityPlanningData.CapacityPlanningTeamResourceKillSwitch, "09/25/2017", "ProjectServer_CapacityPlanningTeamResource") || (base.ReportingData.CapacitySumData != null && base.ReportingData.CapacitySumData.Rows.Count > 0))
			{
				return from row in base.ReportingData.CapacitySumData.OfType<ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow>()
					select row.TimeByDay;
			}
			return base.IntervalStartDates;
		}
	}

	protected HighChartDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
		: base(context, dataParameters)
	{
	}

	protected HighChartDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParms, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek)
		: base(ds, dataParms, dispatcher, firstDayOfWeek)
	{
	}

	protected override void QueueDataRequests(ISqlBatchRequest batchRequest, DAL dal)
	{
		base.QueueDataRequests(batchRequest, dal);
		dal.Reporting.ReportingResource.GetCapacitySum2(batchRequest, base.DataParameters.ResourceUidToName.Keys.ToSet(), (int)base.DataParameters.Timescale, base.DataParameters.TimeRangeStart, base.DataParameters.TimeRangeEnd, base.FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
		{
			base.ReportingData.Merge(result.DataSet);
		});
	}
}
