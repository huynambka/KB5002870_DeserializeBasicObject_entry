using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001227 RID: 4647
	[Guid("FBD73C36-F1AC-4A0D-98E9-AB6C4A4A9DFF")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSolutionResourceUsageAggregatorCountWeightedMean : SPSolutionResourceUsageAggregatorCount
	{
		// Token: 0x0600B853 RID: 47187 RVA: 0x004ACC60 File Offset: 0x004AAE60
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

		// Token: 0x0600B854 RID: 47188 RVA: 0x004ACD18 File Offset: 0x004AAF18
		public override SPSolutionResourceUsageRecord GetAggregatedRecord()
		{
			return base.GetAggregatedRecord();
		}
	}
}
