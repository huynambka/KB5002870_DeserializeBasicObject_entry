using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001225 RID: 4645
	[Guid("7A044427-5B7A-47BE-9D1D-B65F776BBF8E")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSolutionResourceUsageAggregatorSum : SPSolutionResourceUsageAggregatorCount
	{
		// Token: 0x0600B84D RID: 47181 RVA: 0x004ACACC File Offset: 0x004AACCC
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
				base.AggregatedRecord.ResourceUsage = base.AggregatedRecord.ResourceUsage + record.ResourceUsage;
			}
		}

		// Token: 0x0600B84E RID: 47182 RVA: 0x004ACB58 File Offset: 0x004AAD58
		public override SPSolutionResourceUsageRecord GetAggregatedRecord()
		{
			return base.GetAggregatedRecord();
		}
	}
}
