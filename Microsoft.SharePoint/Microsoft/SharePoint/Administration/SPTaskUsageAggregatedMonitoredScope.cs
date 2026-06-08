using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF2 RID: 3058
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTaskUsageAggregatedMonitoredScope : IDisposable
	{
		// Token: 0x060083C4 RID: 33732 RVA: 0x003AE3A5 File Offset: 0x003AC5A5
		public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name)
			: this(state, name, TraceSeverity.Verbose)
		{
		}

		// Token: 0x060083C5 RID: 33733 RVA: 0x003AE3B1 File Offset: 0x003AC5B1
		public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity)
			: this(state, name, severity, 100U)
		{
		}

		// Token: 0x060083C6 RID: 33734 RVA: 0x003AE3BE File Offset: 0x003AC5BE
		public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity, uint iterationsToAggregate)
		{
			this.m_DiagnosticsState = state;
			this.m_Name = name;
			this.m_TraceSeverity = severity;
			this.m_IterationsToAggregate = iterationsToAggregate;
		}

		// Token: 0x060083C7 RID: 33735 RVA: 0x003AE3F0 File Offset: 0x003AC5F0
		public void Start()
		{
			if (this.m_CurrentTaskUsageMonitoredScope != null)
			{
				ULS.SendTraceTag(4540226U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageAggregatedMonitoredScope was restarted without being stopped, this will impact how data is reported for telemetry.");
			}
			if (object.Equals(Guid.Empty, ULS.CorrelationGet()))
			{
				ULS.CorrelationStart();
				this.m_CorrelationStarted = true;
			}
			this.m_IterationCount += 1U;
			string text = string.Concat(new object[] { this.m_Name, " [", this.m_IterationCount, "]" });
			this.m_CurrentTaskUsageMonitoredScope = new SPTaskUsageMonitoredScope(this.m_DiagnosticsState, text, this.m_TraceSeverity);
			this.m_CurrentTaskUsageMonitoredScope.SkipUsageEntryLogging = true;
		}

		// Token: 0x060083C8 RID: 33736 RVA: 0x003AE4AC File Offset: 0x003AC6AC
		public void Stop()
		{
			if (this.m_CurrentTaskUsageMonitoredScope == null)
			{
				ULS.SendTraceTag(4540227U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageAggregatedMonitoredScope was stopped without being started, this will impact how data is reported for telemetry.");
				return;
			}
			this.m_CurrentTaskUsageMonitoredScope.CollectUsageEntryInfo();
			if (string.IsNullOrEmpty(this.m_UsageEntry.ProcessName))
			{
				this.m_UsageEntry.ProcessName = this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ProcessName;
			}
			if (this.m_UsageEntry.ProcessId == 0)
			{
				this.m_UsageEntry.ProcessId = this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ProcessId;
			}
			if (string.IsNullOrEmpty(this.m_UsageEntry.User))
			{
				this.m_UsageEntry.User = this.m_CurrentTaskUsageMonitoredScope.UsageEntry.User;
			}
			SPTaskUsageEntry usageEntry = this.m_UsageEntry;
			usageEntry.RequestCount += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.RequestCount;
			SPTaskUsageEntry usageEntry2 = this.m_UsageEntry;
			usageEntry2.QueryCount += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.QueryCount;
			this.m_UsageEntry.QueryDurationSum += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.QueryDurationSum;
			SPTaskUsageEntry usageEntry3 = this.m_UsageEntry;
			usageEntry3.ServiceCallCount += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ServiceCallCount;
			this.m_UsageEntry.ServiceCallDurationSum += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ServiceCallDurationSum;
			this.m_UsageEntry.Duration += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.Duration;
			this.m_UsageEntry.SqlLogicalReads += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.SqlLogicalReads;
			this.m_UsageEntry.CPUMCycles += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.CPUMCycles;
			this.m_UsageEntry.DistributedCacheReads += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReads;
			this.m_UsageEntry.DistributedCacheReadsDuration += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReadsDuration;
			this.m_UsageEntry.DistributedCacheWrites += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWrites;
			this.m_UsageEntry.DistributedCacheWritesDuration += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWritesDuration;
			this.m_UsageEntry.DistributedCacheMisses += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheMisses;
			this.m_UsageEntry.DistributedCacheReadsSize += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReadsSize;
			this.m_UsageEntry.DistributedCacheWritesSize += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWritesSize;
			this.m_UsageEntry.DistributedCacheHits += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheHits;
			this.m_UsageEntry.DistributedCacheFailures += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheFailures;
			this.m_UsageEntry.DistributedCachedObjectsRequested += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCachedObjectsRequested;
			this.m_UsageEntry.CPUDuration += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.CPUDuration;
			if (this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytes != null)
			{
				if (this.m_UsageEntry.ManagedMemoryBytes == null)
				{
					this.m_UsageEntry.ManagedMemoryBytes = new long?(0L);
				}
				this.m_UsageEntry.ManagedMemoryBytes += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytes;
			}
			if (this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytesLOH != null)
			{
				if (this.m_UsageEntry.ManagedMemoryBytesLOH == null)
				{
					this.m_UsageEntry.ManagedMemoryBytesLOH = new long?(0L);
				}
				this.m_UsageEntry.ManagedMemoryBytesLOH += this.m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytesLOH;
			}
			this.m_CurrentTaskUsageMonitoredScope.Dispose();
			this.m_CurrentTaskUsageMonitoredScope = null;
			if (this.m_IterationCount >= this.m_IterationsToAggregate)
			{
				this.m_UsageEntry.Title = string.Concat(new object[] { this.m_Name, " [", this.m_IterationCount, "x]" });
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					this.m_UsageEntry.CorrelationId = ULS.CorrelationGet();
					local.LogUsage(this.m_UsageEntry);
				}
				this.m_IterationCount = 0U;
				this.m_UsageEntry = new SPTaskUsageEntry();
				if (this.m_CorrelationStarted)
				{
					ULS.CorrelationEnd();
					this.m_CorrelationStarted = false;
				}
			}
		}

		// Token: 0x060083C9 RID: 33737 RVA: 0x003AE9D7 File Offset: 0x003ACBD7
		public void Dispose()
		{
			if (this.m_CurrentTaskUsageMonitoredScope != null)
			{
				this.m_CurrentTaskUsageMonitoredScope.Dispose();
				this.m_CurrentTaskUsageMonitoredScope = null;
			}
		}

		// Token: 0x04004A03 RID: 18947
		private SPTaskUsageEntry m_UsageEntry = new SPTaskUsageEntry();

		// Token: 0x04004A04 RID: 18948
		private SPDiagnosticsState m_DiagnosticsState;

		// Token: 0x04004A05 RID: 18949
		private string m_Name;

		// Token: 0x04004A06 RID: 18950
		private TraceSeverity m_TraceSeverity;

		// Token: 0x04004A07 RID: 18951
		private uint m_IterationsToAggregate;

		// Token: 0x04004A08 RID: 18952
		private uint m_IterationCount;

		// Token: 0x04004A09 RID: 18953
		private bool m_CorrelationStarted;

		// Token: 0x04004A0A RID: 18954
		private SPTaskUsageMonitoredScope m_CurrentTaskUsageMonitoredScope;
	}
}
