using System;
using System.Diagnostics;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF1 RID: 3057
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTaskUsageMonitoredScope : SPResourceBudget
	{
		// Token: 0x1700271B RID: 10011
		// (get) Token: 0x060083B8 RID: 33720 RVA: 0x003ADC62 File Offset: 0x003ABE62
		internal SPTaskUsageEntry UsageEntry
		{
			get
			{
				return this.m_UsageEntry;
			}
		}

		// Token: 0x1700271C RID: 10012
		// (get) Token: 0x060083B9 RID: 33721 RVA: 0x003ADC6A File Offset: 0x003ABE6A
		// (set) Token: 0x060083BA RID: 33722 RVA: 0x003ADC72 File Offset: 0x003ABE72
		internal bool SkipUsageEntryLogging { get; set; }

		// Token: 0x060083BB RID: 33723 RVA: 0x003ADC7C File Offset: 0x003ABE7C
		internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
		{
			return new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter(100),
				new SPSqlQueryCounter(1000),
				new SPExecutionTimeCounter(2147483647U),
				new SPCurrentUsernameMonitor(),
				new SPServiceCallCounter(int.MaxValue),
				new SPFileLevelMonitor(),
				new SPCriticalTraceCounter(),
				new SPUserAddressMonitor(),
				new SPCPUCycleCounter(),
				new SPDistributedCacheCounter(1000)
			};
		}

		// Token: 0x060083BC RID: 33724 RVA: 0x003ADCF9 File Offset: 0x003ABEF9
		public SPTaskUsageMonitoredScope(SPDiagnosticsState state, string name)
			: this(state, name, TraceSeverity.Verbose)
		{
		}

		// Token: 0x060083BD RID: 33725 RVA: 0x003ADD08 File Offset: 0x003ABF08
		public SPTaskUsageMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity)
			: base(false, "Task (" + name + ")", severity, SPTaskUsageMonitoredScope.CreatePerformanceMonitors())
		{
			this.m_UsageEntry.Title = name;
			if (state != null)
			{
				this.m_DiagnosticsContext = new SPAsyncThreadDiagnosticsContext(state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled);
				if (base.Parent == null)
				{
					base.Id = state.CorrelationId;
					if (Trace.CorrelationManager != null && Trace.CorrelationManager.ActivityId != state.CorrelationId)
					{
						this.m_OriginalActivityId = new Guid?(Trace.CorrelationManager.ActivityId);
						Guid correlationId = state.CorrelationId;
						Trace.CorrelationManager.StartLogicalOperation(base.Name);
						Trace.CorrelationManager.ActivityId = correlationId;
						EventProvider.SetActivityId(ref correlationId);
						ULS.SendTraceTag(2229263U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Updating the current CorrelationManager Activity id '{0}' with the correlation id '{1}'.", new object[]
						{
							this.m_OriginalActivityId.Value,
							base.Id
						});
					}
				}
				else
				{
					ULS.SendTraceTag(1681226U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageMonitoredScope was created inside of another SPMonitoredScope, this will impact how data is reported for telemetry.");
				}
			}
			else
			{
				this.m_DiagnosticsContext = new SPAsyncThreadDiagnosticsContext();
				ULS.SendTraceTag(1681227U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPTaskUsageMonitoredScope was created with a null SPDiagnosticsState, diagnostic information will be based on the current monitored scope.");
			}
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
		}

		// Token: 0x060083BE RID: 33726 RVA: 0x003ADE78 File Offset: 0x003AC078
		protected override void OnDisposing()
		{
			try
			{
				base.OnDisposing();
				this.CollectUsageEntryInfo();
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					this.m_UsageEntry.CorrelationId = base.Id;
					if (!this.SkipUsageEntryLogging)
					{
						local.LogUsage(this.m_UsageEntry);
					}
				}
				SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
				if (this.m_OriginalActivityId != null && Trace.CorrelationManager != null)
				{
					Guid value = this.m_OriginalActivityId.Value;
					EventProvider.SetActivityId(ref value);
					Trace.CorrelationManager.ActivityId = value;
					Trace.CorrelationManager.StopLogicalOperation();
					ULS.SendTraceTag(2229264U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Restoring the CorrelationManager Activity id to '{0}'.", new object[] { this.m_OriginalActivityId.Value });
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1681228U, ULSCat.msoulscat_WSS_Usage, ex, "Usage entry dropped due to exception.", new object[0]);
			}
			finally
			{
				this.m_DiagnosticsContext.Dispose();
			}
		}

		// Token: 0x060083BF RID: 33727 RVA: 0x003ADF88 File Offset: 0x003AC188
		internal void CollectUsageEntryInfo()
		{
			this.CollectCurrentProcessInfo();
			this.CollectCurrentuserInfo();
			this.CollectMonitorInfo();
		}

		// Token: 0x060083C0 RID: 33728 RVA: 0x003ADF9C File Offset: 0x003AC19C
		private void CollectCurrentProcessInfo()
		{
			this.m_UsageEntry.ProcessName = SPSecurity.ProcessName;
			this.m_UsageEntry.ProcessId = SPSecurity.ProcessId;
		}

		// Token: 0x060083C1 RID: 33729 RVA: 0x003ADFC0 File Offset: 0x003AC1C0
		private void CollectCurrentuserInfo()
		{
			if (string.IsNullOrEmpty(this.m_UsageEntry.User))
			{
				this.m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
				if (string.IsNullOrEmpty(this.m_UsageEntry.User))
				{
					SPTaskUsageEntry usageEntry = this.m_UsageEntry;
					if (usageEntry != null)
					{
						this.m_UsageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
						return;
					}
				}
			}
			else
			{
				this.m_UsageEntry.User = this.m_UsageEntry.User.ToLowerInvariant();
			}
		}

		// Token: 0x060083C2 RID: 33730 RVA: 0x003AE050 File Offset: 0x003AC250
		private void CollectMonitorInfo()
		{
			ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
			this.m_UsageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = base.GetMonitor<SPRequestUsageCounter>();
			this.m_UsageEntry.RequestCount = SPTaskUsageMonitoredScope.ConvertUsageEntryFieldToInt16(ispscopedPerformanceMonitor.Value, "RequestCount");
			SPSqlQueryCounter monitor = base.GetMonitor<SPSqlQueryCounter>();
			this.m_UsageEntry.QueryCount = Convert.ToInt16(monitor.Value, CultureInfo.InvariantCulture);
			this.m_UsageEntry.QueryDurationSum = Convert.ToInt64(monitor.TotalDuration);
			this.m_UsageEntry.SqlLogicalReads = 0L;
			foreach (SqlQueryData sqlQueryData in monitor.SqlQueries)
			{
				this.m_UsageEntry.SqlLogicalReads += (long)sqlQueryData.NumLogicalReads;
			}
			ispscopedPerformanceMonitor = base.GetMonitor<SPServiceCallCounter>();
			this.m_UsageEntry.ServiceCallCount = Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			this.m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
			SPCPUCycleCounter monitor2 = base.GetMonitor<SPCPUCycleCounter>();
			this.m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) >> 20;
			this.m_UsageEntry.CPUDuration = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = base.GetMonitor<SPDistributedCacheCounter>();
			if (ispscopedPerformanceMonitor != null)
			{
				SPDistributedCacheCounter spdistributedCacheCounter = ispscopedPerformanceMonitor as SPDistributedCacheCounter;
				this.m_UsageEntry.DistributedCacheReads = Convert.ToInt64(spdistributedCacheCounter.TotalReads, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheReadsDuration = Convert.ToInt64(spdistributedCacheCounter.TotalReadDuration, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWrites = Convert.ToInt64(spdistributedCacheCounter.TotalWrites, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWritesDuration = Convert.ToInt64(spdistributedCacheCounter.TotalWriteDuration, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheReadsSize = Convert.ToInt64(spdistributedCacheCounter.TotalReadSize, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheWritesSize = Convert.ToInt64(spdistributedCacheCounter.TotalWriteSize, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheMisses = Convert.ToInt64(spdistributedCacheCounter.TotalMisses, CultureInfo.InvariantCulture);
				this.m_UsageEntry.DistributedCacheHits = Convert.ToInt64(spdistributedCacheCounter.TotalHits, CultureInfo.InvariantCulture);
			}
			SPMemoryCounter monitor3 = base.GetMonitor<SPMemoryCounter>();
			if (monitor3 != null)
			{
				this.m_UsageEntry.ManagedMemoryBytes = new long?(Convert.ToInt64(monitor3.ManagedBytes, CultureInfo.InvariantCulture));
				this.m_UsageEntry.ManagedMemoryBytesLOH = new long?(Convert.ToInt64(monitor3.ManagedBytesLOH, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060083C3 RID: 33731 RVA: 0x003AE334 File Offset: 0x003AC534
		private static short ConvertUsageEntryFieldToInt16(object value, string name)
		{
			long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			if (num <= 32767L)
			{
				return (short)num;
			}
			ULS.SendTraceTag(1681229U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, string.Concat(new object[] { "Overflow in conversion to Int16, SPTaskUsageEntry.", name, " set to maximum value ", short.MaxValue, "." }));
			return short.MaxValue;
		}

		// Token: 0x040049FF RID: 18943
		private SPTaskUsageEntry m_UsageEntry = new SPTaskUsageEntry();

		// Token: 0x04004A00 RID: 18944
		private SPAsyncThreadDiagnosticsContext m_DiagnosticsContext;

		// Token: 0x04004A01 RID: 18945
		private Guid? m_OriginalActivityId = null;
	}
}
