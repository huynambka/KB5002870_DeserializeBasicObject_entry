using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B92 RID: 2962
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPFlexibleMonitoredScope : SPMonitoredScope, IClose
	{
		// Token: 0x1700249E RID: 9374
		// (get) Token: 0x06007DC4 RID: 32196 RVA: 0x00397361 File Offset: 0x00395561
		// (set) Token: 0x06007DC5 RID: 32197 RVA: 0x00397369 File Offset: 0x00395569
		protected virtual uint OutputFlags
		{
			get
			{
				return this.m_outputFlags;
			}
			set
			{
				this.m_outputFlags = value;
			}
		}

		// Token: 0x1700249F RID: 9375
		// (get) Token: 0x06007DC6 RID: 32198 RVA: 0x00397372 File Offset: 0x00395572
		// (set) Token: 0x06007DC7 RID: 32199 RVA: 0x0039737A File Offset: 0x0039557A
		protected virtual PCID PerformanceCounterId
		{
			get
			{
				return this.m_pcid;
			}
			set
			{
				this.m_pcid = value;
			}
		}

		// Token: 0x06007DC8 RID: 32200 RVA: 0x00397384 File Offset: 0x00395584
		internal SPFlexibleMonitoredScope(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, bool autoAddMonitors, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
			: base(false, tagId, category, level, name, autoAddMonitors, shouldTraceStart, disposeChildren, parentScope, monitors)
		{
			this.OutputFlags = (uint)flags;
		}

		// Token: 0x06007DC9 RID: 32201 RVA: 0x003973B6 File Offset: 0x003955B6
		public SPFlexibleMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, maximumExecutionTime, monitors)
		{
		}

		// Token: 0x06007DCA RID: 32202 RVA: 0x003973C8 File Offset: 0x003955C8
		internal SPFlexibleMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, maximumExecutionTime, monitors)
		{
		}

		// Token: 0x06007DCB RID: 32203 RVA: 0x003973DC File Offset: 0x003955DC
		public SPFlexibleMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, traceLevel, monitors)
		{
		}

		// Token: 0x06007DCC RID: 32204 RVA: 0x003973EE File Offset: 0x003955EE
		internal SPFlexibleMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, traceLevel, monitors)
		{
		}

		// Token: 0x06007DCD RID: 32205 RVA: 0x00397402 File Offset: 0x00395602
		public SPFlexibleMonitoredScope(string name)
			: base(name)
		{
		}

		// Token: 0x06007DCE RID: 32206 RVA: 0x00397412 File Offset: 0x00395612
		void IClose.Close()
		{
			base.Dispose();
		}

		// Token: 0x06007DCF RID: 32207 RVA: 0x0039741C File Offset: 0x0039561C
		internal override void LogStatistics(IEnumerable<ISPPerformanceMonitor> monitors)
		{
			Dictionary<string, object> dictionary = null;
			bool flag = (this.OutputFlags & 2U) > 0U;
			bool flag2 = (this.OutputFlags & 1U) > 0U;
			bool flag3 = (this.OutputFlags & 4U) > 0U;
			if (flag2)
			{
				base.LogStatistics(monitors);
			}
			if (flag && base.Name != null)
			{
				dictionary = new Dictionary<string, object>();
				foreach (string text in SPFlexibleMonitoredScope.MonitorFields)
				{
					dictionary.Add(text, null);
				}
				dictionary["Name"] = base.Name;
				dictionary["ExecutionTimeMilliseconds"] = ((this.m_ExecutionTime != null) ? this.m_ExecutionTime.Value : null);
			}
			if (flag && base.TagId != 4294967295U)
			{
				dictionary["ULSTagId"] = (long)((ulong)base.TagId);
			}
			if (flag3 && this.m_ExecutionTime != null && this.PerformanceCounterId != null)
			{
				ULS.PerfmonSet(this.PerformanceCounterId, (long)this.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			}
			foreach (ISPPerformanceMonitor ispperformanceMonitor in monitors)
			{
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
				if (ispscopedPerformanceMonitor != null && dictionary != null)
				{
					IFlexibleMonitor flexibleMonitor = ispscopedPerformanceMonitor as IFlexibleMonitor;
					if (flexibleMonitor != null && flexibleMonitor.ValueFieldName != null)
					{
						dictionary[flexibleMonitor.ValueFieldName] = ispscopedPerformanceMonitor.Value;
					}
				}
			}
			if (dictionary != null)
			{
				try
				{
					SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6296085U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Simple Monitored scope failed to write slapi event.  Exception: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x04004694 RID: 18068
		internal const string MonitoredScopeStatistics = "MonitoredScopeStatistics";

		// Token: 0x04004695 RID: 18069
		internal const string ScopeName = "Name";

		// Token: 0x04004696 RID: 18070
		internal const string AppRequestIdFieldName = "AppRequestId";

		// Token: 0x04004697 RID: 18071
		internal const string ClaimCountFieldName = "ClaimCount";

		// Token: 0x04004698 RID: 18072
		internal const string CPUCyclesFieldName = "CpuCycles";

		// Token: 0x04004699 RID: 18073
		internal const string CurrentOperationCountFieldName = "CurrentOperationCount";

		// Token: 0x0400469A RID: 18074
		internal const string ExecutionTimeFieldName = "ExecutionTimeMilliseconds";

		// Token: 0x0400469B RID: 18075
		internal const string FileLevelFieldName = "FileLevel";

		// Token: 0x0400469C RID: 18076
		internal const string HostBlobDataCountFieldName = "HostBlobDataCount";

		// Token: 0x0400469D RID: 18077
		internal const string MemoryUsageFieldName = "MemoryUsage";

		// Token: 0x0400469E RID: 18078
		internal const string NameFieldName = "Name";

		// Token: 0x0400469F RID: 18079
		internal const string OtherDataFieldName = "OtherData";

		// Token: 0x040046A0 RID: 18080
		internal const string OutboundCallCountFieldName = "OutboundCallCount";

		// Token: 0x040046A1 RID: 18081
		internal const string ServiceCallCountFieldName = "ServiceCallCount";

		// Token: 0x040046A2 RID: 18082
		internal const string LockWaitCountFieldName = "LockWaitCount";

		// Token: 0x040046A3 RID: 18083
		internal const string SPRequestCountFieldName = "SPRequestCount";

		// Token: 0x040046A4 RID: 18084
		internal const string SqlQueryCountFieldName = "SqlQueryCount";

		// Token: 0x040046A5 RID: 18085
		internal const string SqlQueryTimeFieldName = "SqlQueryTimeMilliseconds";

		// Token: 0x040046A6 RID: 18086
		internal const string WebPartEventCountFieldName = "WebPartEventCount";

		// Token: 0x040046A7 RID: 18087
		internal const string ULSTagIdName = "ULSTagId";

		// Token: 0x040046A8 RID: 18088
		private uint m_outputFlags = 1U;

		// Token: 0x040046A9 RID: 18089
		private static readonly List<string> MonitorFields = new List<string>
		{
			"AppRequestId", "ClaimCount", "CpuCycles", "CurrentOperationCount", "FileLevel", "ExecutionTimeMilliseconds", "HostBlobDataCount", "MemoryUsage", "Name", "OtherData",
			"ServiceCallCount", "SPRequestCount", "SqlQueryCount", "SqlQueryTimeMilliseconds", "WebPartEventCount", "ULSTagId"
		};

		// Token: 0x040046AA RID: 18090
		private PCID m_pcid;

		// Token: 0x02000B93 RID: 2963
		internal enum SPMonitoredScopeOutputFlags
		{
			// Token: 0x040046AC RID: 18092
			None,
			// Token: 0x040046AD RID: 18093
			ULS,
			// Token: 0x040046AE RID: 18094
			SimpleUsage,
			// Token: 0x040046AF RID: 18095
			PerformanceCounter = 4
		}
	}
}
