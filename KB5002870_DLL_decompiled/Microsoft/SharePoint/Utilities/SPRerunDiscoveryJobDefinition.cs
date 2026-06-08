using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public class SPRerunDiscoveryJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const int MaxRetryCount = 5;

	[Persisted]
	private int m_RetryCounter;

	private static SPMinuteSchedule EachMinute
	{
		get
		{
			SPMinuteSchedule sPMinuteSchedule = new SPMinuteSchedule();
			sPMinuteSchedule.Interval = 1;
			return sPMinuteSchedule;
		}
	}

	public static SPMinuteSchedule HalfHourly
	{
		get
		{
			SPMinuteSchedule sPMinuteSchedule = new SPMinuteSchedule();
			sPMinuteSchedule.Interval = 30;
			return sPMinuteSchedule;
		}
	}

	private string ExecutionLabel
	{
		get
		{
			if (m_RetryCounter > 0)
			{
				return "Retry Run " + m_RetryCounter + " of " + 5;
			}
			return "Regularly Scheduled Run";
		}
	}

	public override string DisplayName => SPResource.GetString("RerunDiscoveryTimerJobTitle");

	public override string Description => SPResource.GetString("RerunDiscoveryTimerJobDescription");

	public SPRerunDiscoveryJobDefinition()
		: base("job-rerun-discovery", SPFarm.Local.TimerService)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(1451862u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Executing SPRerunDiscoveryJobDefinition: {0}", ExecutionLabel);
		bool flag = true;
		SPFileUrlRedirectManager local = SPFileUrlRedirectManager.Local;
		foreach (SPPersistedProofKeySet discoveryProofKey in local.DiscoveryProofKeys)
		{
			try
			{
				if (!local.RefreshProofKeysViaDiscovery(discoveryProofKey))
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ScheduleNextRetry();
				ULS.SendTraceTag(1708998u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exception in RerunDiscovery Timer Job for server {0}:  \n{1}", discoveryProofKey.ServerName, ex);
				throw;
			}
		}
		if (flag)
		{
			int num = m_RetryCounter + 1;
			if (m_RetryCounter > 0)
			{
				ResetSchedule();
			}
			ULS.SendTraceTag(2172638u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RerunDiscovery Timer Job succeeded for all servers after {0} attempt(s).", num);
			return;
		}
		ScheduleNextRetry();
		throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ProofTokenValidationFailed"));
	}

	private void ResetSchedule()
	{
		m_RetryCounter = 0;
		base.Schedule = HalfHourly;
		Update();
	}

	private void ScheduleNextRetry()
	{
		if (m_RetryCounter == 0)
		{
			base.Schedule = EachMinute;
		}
		if (m_RetryCounter < 5)
		{
			m_RetryCounter++;
			Update();
			ULS.SendTraceTag(2172639u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RerunDiscovery Timer Job failed for some server.  Scheduling retry attempt {0}", m_RetryCounter);
		}
		else
		{
			ResetSchedule();
			ULS.SendTraceTag(2172640u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "RerunDiscovery Timer Job failed all {0} retry attempts! Awaiting the next regularly scheduled attempt to rerun.", 5);
		}
	}
}
