using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
internal sealed class SPSolutionResourceUsageMonitoredScope : SPMonitoredScope
{
	private Guid m_SiteId;

	private Guid m_SolutionId;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPSolutionResourceUsageMonitoredScope(string name, uint maximumExecutionTime, Guid siteId, Guid solutionId, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId: false, ULSCat.msoulscat_WSS_UserCode, TraceSeverity.Medium, name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: true, null, monitors)
	{
		m_ExecutionTime.MaximumValue = maximumExecutionTime;
		m_SiteId = siteId;
		m_SolutionId = solutionId;
	}

	public SPSolutionResourceUsageMonitoredScope(string name, uint maximumExecutionTime, Guid siteId, Guid solutionId)
		: this(name, maximumExecutionTime, siteId, solutionId, new SPSqlQueryTimer())
	{
		m_SiteId = siteId;
		m_SolutionId = solutionId;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected override void OnDisposing()
	{
		base.OnDisposing();
		LogResourceUsage();
	}

	private void LogResourceUsage()
	{
		SPUserCodeService local = SPUserCodeService.Local;
		if (local == null)
		{
			return;
		}
		SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
		if (resourceMeasures == null)
		{
			return;
		}
		int num = 0;
		foreach (ISPScopedPerformanceMonitor monitor in base.Monitors)
		{
			SPResourceMeasure sPResourceMeasure = resourceMeasures[monitor.Name];
			if (sPResourceMeasure == null)
			{
				continue;
			}
			SPSolutionResourceUsageRecord sPSolutionResourceUsageRecord = new SPSolutionResourceUsageRecord();
			sPSolutionResourceUsageRecord.SiteId = m_SiteId;
			sPSolutionResourceUsageRecord.SolutionId = m_SolutionId;
			sPSolutionResourceUsageRecord.ResourceId = sPResourceMeasure.Id;
			sPSolutionResourceUsageRecord.StartTime = m_ExecutionTime.StartTime;
			sPSolutionResourceUsageRecord.EndTime = m_ExecutionTime.EndTime;
			sPSolutionResourceUsageRecord.SampleCount = 1;
			sPSolutionResourceUsageRecord.ResourceUsage = Convert.ToDouble(monitor.Value, CultureInfo.InvariantCulture);
			SPSolutionResourceUsageLog.LogResourceUsage(sPSolutionResourceUsageRecord);
			num++;
			if (sPResourceMeasure.Name == SPResourceMeasureConstants.SharePointDatabaseQueryTime)
			{
				SPSqlQueryCounter sPSqlQueryCounter = monitor as SPSqlQueryCounter;
				SPResourceMeasure sPResourceMeasure2 = resourceMeasures[SPResourceMeasureConstants.SharePointDatabaseQueryCount];
				if (sPSqlQueryCounter != null && sPResourceMeasure2 != null)
				{
					sPSolutionResourceUsageRecord = new SPSolutionResourceUsageRecord();
					sPSolutionResourceUsageRecord.SiteId = m_SiteId;
					sPSolutionResourceUsageRecord.SolutionId = m_SolutionId;
					sPSolutionResourceUsageRecord.ResourceId = sPResourceMeasure2.Id;
					sPSolutionResourceUsageRecord.StartTime = m_ExecutionTime.StartTime;
					sPSolutionResourceUsageRecord.EndTime = m_ExecutionTime.EndTime;
					sPSolutionResourceUsageRecord.SampleCount = 1;
					sPSolutionResourceUsageRecord.ResourceUsage = Convert.ToDouble(sPSqlQueryCounter.TotalQueryCount, CultureInfo.InvariantCulture);
					SPSolutionResourceUsageLog.LogResourceUsage(sPSolutionResourceUsageRecord);
					num++;
				}
			}
		}
		if (num > 0)
		{
			SPResourceMeasure sPResourceMeasure3 = resourceMeasures[SPResourceMeasureConstants.InvocationCount];
			if (sPResourceMeasure3 != null)
			{
				SPSolutionResourceUsageRecord sPSolutionResourceUsageRecord2 = new SPSolutionResourceUsageRecord();
				sPSolutionResourceUsageRecord2.SiteId = m_SiteId;
				sPSolutionResourceUsageRecord2.SolutionId = m_SolutionId;
				sPSolutionResourceUsageRecord2.ResourceId = sPResourceMeasure3.Id;
				sPSolutionResourceUsageRecord2.StartTime = m_ExecutionTime.StartTime;
				sPSolutionResourceUsageRecord2.EndTime = m_ExecutionTime.EndTime;
				sPSolutionResourceUsageRecord2.SampleCount = 1;
				sPSolutionResourceUsageRecord2.ResourceUsage = 1.0;
				SPSolutionResourceUsageLog.LogResourceUsage(sPSolutionResourceUsageRecord2, forceFlush: true);
			}
			else
			{
				ULS.SendTraceTag(1986619497u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Required internal resource {0} missing from SPResourceMeasureCollection", SPResourceMeasureConstants.InvocationCount);
			}
		}
	}
}
