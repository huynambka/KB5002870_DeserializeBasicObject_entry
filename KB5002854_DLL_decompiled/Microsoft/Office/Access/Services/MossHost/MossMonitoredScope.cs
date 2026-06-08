using System;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossMonitoredScope : IMonitoredScopePeer, IDisposable
{
	private SPMonitoredScope m_spMonitoredScope;

	public MossMonitoredScope(string trace)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		m_spMonitoredScope = new SPMonitoredScope(trace);
	}

	public MossMonitoredScope(string trace, uint executionThreshold)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		m_spMonitoredScope = new SPMonitoredScope(trace, executionThreshold, (ISPScopedPerformanceMonitor[])null);
	}

	public void Dispose()
	{
		m_spMonitoredScope.Dispose();
	}
}
