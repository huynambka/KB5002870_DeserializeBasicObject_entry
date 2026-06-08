using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("135F864C-AEF4-43B5-8258-773CA98D7180")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSolutionResourceUsageAggregatorTimeWeightedMean : SPSolutionResourceUsageAggregatorCount
{
	private TimeSpan m_TotalTime;

	public SPSolutionResourceUsageAggregatorTimeWeightedMean()
	{
		m_TotalTime = new TimeSpan(0, 0, 0);
	}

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
			base.AggregatedRecord.ResourceUsage = (base.AggregatedRecord.ResourceUsage * (double)m_TotalTime.Ticks + record.ResourceUsage) / (double)(m_TotalTime.Ticks + timeSpan.Ticks);
		}
		m_TotalTime += timeSpan;
	}

	public override SPSolutionResourceUsageRecord GetAggregatedRecord()
	{
		return base.GetAggregatedRecord();
	}
}
