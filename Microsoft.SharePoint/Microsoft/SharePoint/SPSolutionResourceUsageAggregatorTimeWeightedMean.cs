using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001226 RID: 4646
	[Guid("135F864C-AEF4-43B5-8258-773CA98D7180")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSolutionResourceUsageAggregatorTimeWeightedMean : SPSolutionResourceUsageAggregatorCount
	{
		// Token: 0x0600B84F RID: 47183 RVA: 0x004ACB60 File Offset: 0x004AAD60
		public SPSolutionResourceUsageAggregatorTimeWeightedMean()
		{
			this.m_TotalTime = new TimeSpan(0, 0, 0);
		}

		// Token: 0x0600B850 RID: 47184 RVA: 0x004ACB78 File Offset: 0x004AAD78
		public override void AggregateRecord(SPSolutionResourceUsageRecord record)
		{
			base.AggregateRecord(record);
			TimeSpan timeSpan = record.EndTime - record.StartTime;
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
				base.AggregatedRecord.ResourceUsage = (base.AggregatedRecord.ResourceUsage * (double)this.m_TotalTime.Ticks + record.ResourceUsage) / (double)(this.m_TotalTime.Ticks + timeSpan.Ticks);
			}
			this.m_TotalTime += timeSpan;
		}

		// Token: 0x0600B851 RID: 47185 RVA: 0x004ACC4D File Offset: 0x004AAE4D
		public override SPSolutionResourceUsageRecord GetAggregatedRecord()
		{
			return base.GetAggregatedRecord();
		}

		// Token: 0x04006D01 RID: 27905
		private TimeSpan m_TotalTime;
	}
}
