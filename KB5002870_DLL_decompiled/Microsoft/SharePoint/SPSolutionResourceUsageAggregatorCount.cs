using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("17C48889-4B9C-4D84-B76E-13019B1814CA")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSolutionResourceUsageAggregatorCount : SPSolutionResourceUsageAggregator
{
	private SPSolutionResourceUsageRecord m_AggregatedRecord;

	private int m_RecordCount;

	public int RecordCount => m_RecordCount;

	protected SPSolutionResourceUsageRecord AggregatedRecord
	{
		get
		{
			return m_AggregatedRecord;
		}
		set
		{
			m_AggregatedRecord = value;
		}
	}

	public SPSolutionResourceUsageAggregatorCount()
	{
		m_AggregatedRecord = new SPSolutionResourceUsageRecord();
	}

	public override void AggregateRecord(SPSolutionResourceUsageRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		if (m_RecordCount == 0)
		{
			AggregatedRecord = record;
		}
		else
		{
			AggregatedRecord.SampleCount += record.SampleCount;
		}
		m_RecordCount++;
	}

	public override SPSolutionResourceUsageRecord GetAggregatedRecord()
	{
		return AggregatedRecord;
	}
}
