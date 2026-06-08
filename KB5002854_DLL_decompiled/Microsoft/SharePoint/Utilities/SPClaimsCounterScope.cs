using System;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public class SPClaimsCounterScope : IDisposable
{
	private bool m_LogTime;

	private SPMonitoredScope m_Scope;

	private SPClaimsCounter m_Counter;

	public SPClaimsCounterScope()
	{
		SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
		if (local == null)
		{
			ULS.SendTraceTag(2160790u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsCounterScope: No SPRequestUsageMonitoredScope available so not loging.");
			m_LogTime = false;
		}
		else if ((m_Counter = local.GetMonitor<SPClaimsCounter>()) == null)
		{
			ULS.SendTraceTag(2160791u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPClaimsCounter available on SPRequestUsageMonitoredScope.");
			m_LogTime = false;
		}
		else
		{
			m_LogTime = true;
			m_Scope = new SPMonitoredScope("SPClaimsCounterScope");
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		SPExecutionTimeCounter sPExecutionTimeCounter = null;
		if (m_LogTime)
		{
			if (m_Scope == null)
			{
				ULS.SendTraceTag(2160792u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPMonitoredScope available.");
			}
			else if ((sPExecutionTimeCounter = m_Scope.GetMonitor<SPExecutionTimeCounter>()) == null)
			{
				ULS.SendTraceTag(2160793u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPExecutionTimeCounter available.");
			}
			else if (!(Thread.CurrentPrincipal is IClaimsPrincipal))
			{
				m_Counter.ClaimsAuthenticationTimeType = SPClaimsAuthenticationTimeCategory.ClaimsIdentityNotSet;
				m_Counter.ClaimsAuthenticationTime += sPExecutionTimeCounter.ElapsedTime.Ticks;
			}
			else
			{
				m_Counter.ClaimsAuthenticationTime += sPExecutionTimeCounter.ElapsedTime.Ticks;
			}
		}
		if (m_Scope != null)
		{
			m_Scope.Dispose();
		}
	}
}
