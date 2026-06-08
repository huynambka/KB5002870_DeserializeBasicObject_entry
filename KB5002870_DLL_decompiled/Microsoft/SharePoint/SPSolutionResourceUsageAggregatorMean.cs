using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("F3DCB888-3C96-426D-A2F9-86CAAC1571D2")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSolutionResourceUsageAggregatorMean : SPSolutionResourceUsageAggregatorCount
{
	public override void AggregateRecord(SPSolutionResourceUsageRecord record)
	{
		base.AggregateRecord(record);
		if (base.RecordCount > 1)
		{
			if (record.StartTime < base.AggregatedRecord.StartTime)
			{
				base.AggregatedRecord.StartTime = record.StartTime;
			}
			if (record.EndTime > base.AggregatedRecord.EndTime)
			{
				base.AggregatedRecord.EndTime = record.EndTime;
			}
			base.AggregatedRecord.ResourceUsage = (base.AggregatedRecord.ResourceUsage * (double)(base.RecordCount - 1) + record.ResourceUsage) / (double)base.RecordCount;
		}
	}

	public override SPSolutionResourceUsageRecord GetAggregatedRecord()
	{
		return base.GetAggregatedRecord();
	}
}
