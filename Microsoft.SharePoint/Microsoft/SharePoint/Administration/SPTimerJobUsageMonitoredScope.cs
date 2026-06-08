using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF9 RID: 3065
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPTimerJobUsageMonitoredScope : SPMonitoredScope
	{
		// Token: 0x06008425 RID: 33829 RVA: 0x003B0358 File Offset: 0x003AE558
		public SPTimerJobUsageMonitoredScope(string name)
			: base(name, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(10000U),
				new SPRequestUsageCounter(int.MaxValue),
				new SPSqlQueryCounter(int.MaxValue),
				new SPServiceCallCounter(int.MaxValue),
				new SPCPUCycleCounter()
			})
		{
			this.m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
			ULS.CorrelationStart(base.Id);
			ULS.CorrelationAdd("Name", base.Name);
		}

		// Token: 0x06008426 RID: 33830 RVA: 0x003B03D8 File Offset: 0x003AE5D8
		protected override void OnDisposing()
		{
			try
			{
				base.OnDisposing();
				if (this.m_UsageEntry != null)
				{
					ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
					this.m_UsageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					this.m_UsageEntry.StartTime = ((SPExecutionTimeCounter)ispscopedPerformanceMonitor).StartTime;
					this.m_UsageEntry.EndTime = ((SPExecutionTimeCounter)ispscopedPerformanceMonitor).EndTime;
					ispscopedPerformanceMonitor = base.GetMonitor<SPRequestUsageCounter>();
					this.m_UsageEntry.RequestCount = Convert.ToInt32(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					ispscopedPerformanceMonitor = base.GetMonitor<SPSqlQueryCounter>();
					this.m_UsageEntry.QueryCount = Convert.ToInt32(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					this.m_UsageEntry.QueryDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPSqlQueryCounter).TotalDuration);
					ispscopedPerformanceMonitor = base.GetMonitor<SPServiceCallCounter>();
					this.m_UsageEntry.ServiceCallCount = Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					this.m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
					SPCPUCycleCounter monitor = base.GetMonitor<SPCPUCycleCounter>();
					this.m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) >> 20;
					this.m_UsageEntry.CPUDuration = Convert.ToInt64(monitor.ValueInMS, CultureInfo.InvariantCulture);
					SPMemoryCounter monitor2 = base.GetMonitor<SPMemoryCounter>();
					if (monitor2 != null)
					{
						this.m_UsageEntry.ManagedMemoryBytes = new long?(Convert.ToInt64(monitor2.ManagedBytes, CultureInfo.InvariantCulture));
						this.m_UsageEntry.ManagedMemoryBytesLOH = new long?(Convert.ToInt64(monitor2.ManagedBytesLOH, CultureInfo.InvariantCulture));
					}
					SPUsageManager local = SPUsageManager.Local;
					if (local != null)
					{
						this.m_UsageEntry.CorrelationId = base.Id;
						local.LogUsage(this.m_UsageEntry);
					}
					if (monitor != null)
					{
						monitor.Dispose();
						monitor.OwnerScope = null;
					}
					if (monitor2 != null)
					{
						monitor2.Dispose();
						monitor2.OwnerScope = null;
					}
					this.m_UsageEntry = null;
				}
			}
			finally
			{
				ULS.CorrelationEnd();
				SPMonitoredScope.RestoreSavedCorrelationIds(this.m_SavedCorrelationIds);
			}
		}

		// Token: 0x06008427 RID: 33831 RVA: 0x003B05FC File Offset: 0x003AE7FC
		internal void CollectUsageData(Guid serviceId, Guid webApplicationId, Guid jobId, Guid serverId, int status, string webApplicationName, string jobTitle, string serverName)
		{
			if (this.m_UsageEntry == null)
			{
				this.m_UsageEntry = new SPTimerJobUsageEntry();
			}
			this.m_UsageEntry.ServiceId = serviceId;
			this.m_UsageEntry.WebApplicationId = webApplicationId;
			this.m_UsageEntry.JobId = jobId;
			this.m_UsageEntry.ServerId = serverId;
			this.m_UsageEntry.Status = status;
			this.m_UsageEntry.WebApplicationName = webApplicationName;
			this.m_UsageEntry.JobTitle = jobTitle;
			this.m_UsageEntry.MachineName = serverName;
		}

		// Token: 0x04004A32 RID: 18994
		private SPTimerJobUsageEntry m_UsageEntry;

		// Token: 0x04004A33 RID: 18995
		private Stack<Guid> m_SavedCorrelationIds;
	}
}
