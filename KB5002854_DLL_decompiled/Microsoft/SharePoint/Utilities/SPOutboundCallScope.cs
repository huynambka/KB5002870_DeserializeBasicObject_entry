using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities;

public class SPOutboundCallScope : IDisposable
{
	private const string ContextScopeKey = "SPOutboundCallScope";

	private bool m_ShouldLog;

	private SPExecutionTimeCounter m_ExecutionTimeCounter;

	private string m_Name = string.Empty;

	private SPOutboundCallScope m_Parent;

	private bool m_Disposed;

	private bool? m_FlightEnabled;

	internal static SPOutboundCallScope Current
	{
		get
		{
			return SPThreadContext.Items["SPOutboundCallScope"] as SPOutboundCallScope;
		}
		private set
		{
			SPThreadContext.Items["SPOutboundCallScope"] = value;
		}
	}

	private bool FlightEnabled
	{
		get
		{
			if (!m_FlightEnabled.HasValue)
			{
				m_FlightEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableOutboundCallCounter);
			}
			return m_FlightEnabled.Value;
		}
	}

	public SPOutboundCallScope(string name)
	{
		m_Name = name;
		if (FlightEnabled)
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local == null)
			{
				ULS.SendTraceTag(7864837u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsCounterScope: No SPRequestUsageMonitoredScope available so not loging.");
				m_ShouldLog = false;
			}
			else if (local.GetMonitor<SPOutboundCallCounter>() == null)
			{
				ULS.SendTraceTag(7864838u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOutboundCallScope: No SPOutboundCallCounter available on SPRequestUsageMonitoredScope.");
				m_ShouldLog = false;
			}
			else
			{
				m_ShouldLog = true;
				m_ExecutionTimeCounter = new SPExecutionTimeCounter();
			}
			PushParent();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!FlightEnabled || m_Disposed)
		{
			return;
		}
		if (m_ShouldLog)
		{
			if (m_ExecutionTimeCounter == null)
			{
				ULS.SendTraceTag(7864839u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "SPOutboundCallScope: No SPExecutionTimeCounter available.");
			}
			else
			{
				try
				{
					TimeSpan elapsedTime = m_ExecutionTimeCounter.ElapsedTime;
					bool excludeFromTotal = HasParent();
					SPOutboundCallCounter.IncrementValue(m_Name, (long)elapsedTime.TotalMilliseconds, excludeFromTotal);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7864840u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "SPOutboundCallScope: Failed to update outbound call counter. Exception: {0}", ex.ToString());
				}
			}
		}
		PopParent();
		m_Disposed = true;
	}

	private void PushParent()
	{
		m_Parent = Current;
		Current = this;
	}

	private void PopParent()
	{
		SPOutboundCallScope current = Current;
		if (this != current)
		{
			ULS.SendTraceTag(7864841u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "The authentication context scope is not the current scope for the thread.");
		}
		else
		{
			Current = m_Parent;
		}
	}

	private bool HasParent()
	{
		return null != m_Parent;
	}
}
