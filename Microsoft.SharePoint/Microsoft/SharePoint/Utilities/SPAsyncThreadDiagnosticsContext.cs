using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200207E RID: 8318
	public class SPAsyncThreadDiagnosticsContext : IDisposable
	{
		// Token: 0x17006213 RID: 25107
		// (get) Token: 0x06014738 RID: 83768 RVA: 0x007EB583 File Offset: 0x007E9783
		// (set) Token: 0x06014739 RID: 83769 RVA: 0x007EB58B File Offset: 0x007E978B
		internal Guid CorrelationId { get; set; }

		// Token: 0x17006214 RID: 25108
		// (get) Token: 0x0601473A RID: 83770 RVA: 0x007EB594 File Offset: 0x007E9794
		// (set) Token: 0x0601473B RID: 83771 RVA: 0x007EB59C File Offset: 0x007E979C
		internal ULSTraceLevel OverrideTraceLevel { get; set; }

		// Token: 0x17006215 RID: 25109
		// (get) Token: 0x0601473C RID: 83772 RVA: 0x007EB5A5 File Offset: 0x007E97A5
		// (set) Token: 0x0601473D RID: 83773 RVA: 0x007EB5AD File Offset: 0x007E97AD
		internal bool IsDeveloperDashboardEnabled { get; set; }

		// Token: 0x0601473E RID: 83774 RVA: 0x007EB5B6 File Offset: 0x007E97B6
		public SPAsyncThreadDiagnosticsContext(SPDiagnosticsState state)
			: this(state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled)
		{
		}

		// Token: 0x0601473F RID: 83775 RVA: 0x007EB5D0 File Offset: 0x007E97D0
		public SPAsyncThreadDiagnosticsContext(SPDiagnosticsState state, bool createNewCorrelationId)
			: this(createNewCorrelationId ? SPMonitoredScope.CreateUlsCorrelationId(false) : state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled)
		{
		}

		// Token: 0x06014740 RID: 83776 RVA: 0x007EB5F5 File Offset: 0x007E97F5
		internal SPAsyncThreadDiagnosticsContext(Guid correlationId, ULSTraceLevel traceLevel)
			: this(correlationId, traceLevel, traceLevel == ULSTraceLevel.VerboseEx)
		{
		}

		// Token: 0x06014741 RID: 83777 RVA: 0x007EB607 File Offset: 0x007E9807
		internal SPAsyncThreadDiagnosticsContext(Guid correlationId, ULSTraceLevel traceLevel, bool isDevDashBoardEnabled)
		{
			this.m_SavedCorrelationIds = new Stack<Guid>();
			base..ctor();
			this.SetContext(correlationId, traceLevel, isDevDashBoardEnabled);
		}

		// Token: 0x06014742 RID: 83778 RVA: 0x007EB624 File Offset: 0x007E9824
		internal SPAsyncThreadDiagnosticsContext()
		{
			this.m_SavedCorrelationIds = new Stack<Guid>();
			base..ctor();
			Guid guid = Guid.Empty;
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
			bool flag = false;
			SPMonitoredScope withoutCreating = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (withoutCreating != null)
			{
				guid = withoutCreating.Id;
				flag = withoutCreating.IsDeveloperDashboardEnabled;
			}
			else
			{
				ULS.SendTraceTag(1049563U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Cannot get SPMonitoredScope.Current to set for the WCF thread");
			}
			if (flag)
			{
				ulstraceLevel = ULSTraceLevel.VerboseEx;
			}
			this.SetContext(guid, ulstraceLevel, flag);
		}

		// Token: 0x06014743 RID: 83779 RVA: 0x007EB690 File Offset: 0x007E9890
		private void SetContext(Guid correlationId, ULSTraceLevel traceLevel, bool isDevDashBoardEnabled)
		{
			ULS.SendTraceTag(6136921U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Set diagnostics context correlationid {0}, trace level {1}, isDevdashboardenabled {2}", new object[] { correlationId, traceLevel, isDevDashBoardEnabled });
			this.CorrelationId = correlationId;
			this.OverrideTraceLevel = traceLevel;
			this.IsDeveloperDashboardEnabled = isDevDashBoardEnabled;
			this.m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
			ULS.CorrelationStart(correlationId);
			ULS.TraceLevelOverrideStart(traceLevel);
			if (isDevDashBoardEnabled)
			{
				DeveloperDashboard.IsEnabled = isDevDashBoardEnabled;
			}
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableAsyncThreadCounters))
			{
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				SPCPUCycleCounter spcpucycleCounter = ((spmonitoredScope == null) ? null : spmonitoredScope.GetMonitor<SPCPUCycleCounter>());
				this.m_CPUData = new SPCPUCycleData(spcpucycleCounter);
				SPMemoryCounter spmemoryCounter = ((spmonitoredScope == null) ? null : spmonitoredScope.GetMonitor<SPMemoryCounter>());
				this.m_MemoryData = new SPMemoryData(spmemoryCounter);
			}
		}

		// Token: 0x06014744 RID: 83780 RVA: 0x007EB74F File Offset: 0x007E994F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06014745 RID: 83781 RVA: 0x007EB75E File Offset: 0x007E995E
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.m_MemoryData != null)
				{
					this.m_MemoryData.Dispose();
				}
				if (this.m_CPUData != null)
				{
					this.m_CPUData.Dispose();
				}
				SPMonitoredScope.RestoreSavedCorrelationIds(this.m_SavedCorrelationIds);
				ULS.TraceLevelOverrideStop();
			}
		}

		// Token: 0x0400D5D1 RID: 54737
		private Stack<Guid> m_SavedCorrelationIds;

		// Token: 0x0400D5D2 RID: 54738
		private SPCPUCycleData m_CPUData;

		// Token: 0x0400D5D3 RID: 54739
		private SPMemoryData m_MemoryData;
	}
}
