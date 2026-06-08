using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("FBD73C36-F1AC-4A0D-98E9-AB6C4A4A9DFF")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSolutionResourceUsageAggregatorCountWeightedMean : SPSolutionResourceUsageAggregatorCount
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
			base.AggregatedRecord.ResourceUsage = (base.AggregatedRecord.ResourceUsage * (double)(base.AggregatedRecord.SampleCount - record.SampleCount) + record.ResourceUsage * (double)record.SampleCount) / (double)base.AggregatedRecord.SampleCount;
		}
	}

	public override SPSolutionResourceUsageRecord GetAggregatedRecord()
	{
		return base.GetAggregatedRecord();
	}
}
