using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

public class SPAsyncThreadDiagnosticsContext : IDisposable
{
	private Stack<Guid> m_SavedCorrelationIds = new Stack<Guid>();

	private SPCPUCycleData m_CPUData;

	private SPMemoryData m_MemoryData;

	internal Guid CorrelationId { get; set; }

	internal ULSTraceLevel OverrideTraceLevel { get; set; }

	internal bool IsDeveloperDashboardEnabled { get; set; }

	public SPAsyncThreadDiagnosticsContext(SPDiagnosticsState state)
		: this(state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled)
	{
	}

	public SPAsyncThreadDiagnosticsContext(SPDiagnosticsState state, bool createNewCorrelationId)
		: this(createNewCorrelationId ? SPMonitoredScope.CreateUlsCorrelationId() : state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled)
	{
	}

	internal SPAsyncThreadDiagnosticsContext(Guid correlationId, ULSTraceLevel traceLevel)
		: this(correlationId, traceLevel, traceLevel == ULSTraceLevel.VerboseEx)
	{
	}

	internal SPAsyncThreadDiagnosticsContext(Guid correlationId, ULSTraceLevel traceLevel, bool isDevDashBoardEnabled)
	{
		SetContext(correlationId, traceLevel, isDevDashBoardEnabled);
	}

	internal SPAsyncThreadDiagnosticsContext()
	{
		Guid correlationId = Guid.Empty;
		ULSTraceLevel traceLevel = ULSTraceLevel.Unexpected;
		bool flag = false;
		SPMonitoredScope withoutCreating = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
		if (withoutCreating != null)
		{
			correlationId = withoutCreating.Id;
			flag = withoutCreating.IsDeveloperDashboardEnabled;
		}
		else
		{
			ULS.SendTraceTag(1049563u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Cannot get SPMonitoredScope.Current to set for the WCF thread");
		}
		if (flag)
		{
			traceLevel = ULSTraceLevel.VerboseEx;
		}
		SetContext(correlationId, traceLevel, flag);
	}

	private void SetContext(Guid correlationId, ULSTraceLevel traceLevel, bool isDevDashBoardEnabled)
	{
		ULS.SendTraceTag(6136921u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Set diagnostics context correlationid {0}, trace level {1}, isDevdashboardenabled {2}", correlationId, traceLevel, isDevDashBoardEnabled);
		CorrelationId = correlationId;
		OverrideTraceLevel = traceLevel;
		IsDeveloperDashboardEnabled = isDevDashBoardEnabled;
		m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
		ULS.CorrelationStart(correlationId);
		ULS.TraceLevelOverrideStart(traceLevel);
		if (isDevDashBoardEnabled)
		{
			DeveloperDashboard.IsEnabled = isDevDashBoardEnabled;
		}
		if (SPFarm.CheckFlag((ServerDebugFlags)25013))
		{
			SPMonitoredScope current = SPMonitoredScope.Current;
			SPCPUCycleCounter cpuCounter = current?.GetMonitor<SPCPUCycleCounter>();
			m_CPUData = new SPCPUCycleData(cpuCounter);
			SPMemoryCounter counter = current?.GetMonitor<SPMemoryCounter>();
			m_MemoryData = new SPMemoryData(counter);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (m_MemoryData != null)
			{
				m_MemoryData.Dispose();
			}
			if (m_CPUData != null)
			{
				m_CPUData.Dispose();
			}
			SPMonitoredScope.RestoreSavedCorrelationIds(m_SavedCorrelationIds);
			ULS.TraceLevelOverrideStop();
		}
	}
}
