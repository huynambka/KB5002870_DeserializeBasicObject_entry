using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AzureTelemetry;

internal class SPAzureTelemetryMonitoredScope : IClientServiceMonitoredScope, IDisposable
{
	private string m_tenant;

	private string m_workload;

	private string m_stage;

	private int m_startTimestamp;

	protected virtual bool IsEnabled => true;

	public static EventHandler WrapEventHandler(string tenant, string workload, string stage, EventHandler eventHandler)
	{
		return delegate(object sender, EventArgs e)
		{
			using (new SPAzureTelemetryMonitoredScope(tenant, workload, stage))
			{
				eventHandler(sender, e);
			}
		};
	}

	public SPAzureTelemetryMonitoredScope(string tenant, string workload, string stage)
	{
		m_tenant = tenant;
		m_workload = workload;
		m_stage = stage;
		m_startTimestamp = SPAzureTelemetryClient.CurrentTimestamp;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (m_startTimestamp == 0)
		{
			return;
		}
		if (disposing)
		{
			try
			{
				if (IsEnabled)
				{
					int latency = SPAzureTelemetryClient.GetLatency(m_startTimestamp);
					SPAzureTelemetryClient.SharedInstance.LogHealth1Point(m_tenant, m_workload, m_stage, latency);
				}
				else
				{
					ULS.SendTraceTag(6902091u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] Tenant='{0}', Workload='{1}', Stage='{2}' is NOT enabled. Skipping.", m_tenant, m_workload, m_stage);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6902092u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry] Exception caught while desposing of SPAzureTelemetryMonitoredScope. \n{0}", ex.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(6902093u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "[Azure Telemetry] Tenant='{0}', Workload='{1}', Stage='{2}' is being finalized without being disposed of. Skipping.", m_tenant, m_workload, m_stage);
		}
		m_tenant = null;
		m_workload = null;
		m_stage = null;
		m_startTimestamp = 0;
	}

	public void LogException(Exception exception)
	{
		if (exception != null)
		{
			ULS.SendTraceTag(7376924u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry] Hosted exception. Tenant='{0}', Workload='{1}', Stage='{2}'.\n{3}", m_tenant, m_workload, m_stage, exception.ToString());
		}
	}
}
