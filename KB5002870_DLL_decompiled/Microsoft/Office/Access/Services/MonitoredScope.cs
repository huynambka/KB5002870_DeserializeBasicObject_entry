using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services;

internal class MonitoredScope : MandatoryUsingObject
{
	private IMonitoredScopePeer m_monitoredScopePeer;

	private string m_trace;

	public static uint LongOperation => 120000u;

	public static uint MediumOperation => 5000u;

	protected string Trace => m_trace;

	public MonitoredScope(string trace)
	{
		m_monitoredScopePeer = ApplicationHost.CreateMonitoredScopePeer(trace, null);
		m_trace = trace;
	}

	public MonitoredScope(string trace, uint executionThreshold)
	{
		m_monitoredScopePeer = ApplicationHost.CreateMonitoredScopePeer(trace, executionThreshold);
		m_trace = trace;
	}

	public override void Dispose()
	{
		m_monitoredScopePeer.Dispose();
		base.Dispose();
	}
}
