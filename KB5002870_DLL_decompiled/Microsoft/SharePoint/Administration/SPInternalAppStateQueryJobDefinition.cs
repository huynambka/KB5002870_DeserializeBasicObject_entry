using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("A4F6066E-DBB7-42F4-A486-9306311880C7")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPInternalAppStateQueryJobDefinition : SPPausableJobDefinition
{
	private const int SubsequentAppStateSyncFailuresBeforeAlert = 3;

	internal const string DefaultName = "job-internalspapp-statequery";

	internal const int AppStateTimeInterval = 24;

	[Persisted]
	private SPInternalAppStateTimerJobSettings timerJobData;

	[Persisted]
	private SPInternalAppStateTimerJobState timerJobState;

	[Persisted]
	private DateTime lastAppStateSyncTime;

	public DateTime LastAppStateSyncTime
	{
		get
		{
			return lastAppStateSyncTime;
		}
		set
		{
			lastAppStateSyncTime = value;
		}
	}

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "InternalSPAppStateQueryJobTitle");

	internal SPInternalAppStateTimerJobSettings TimerJobData => timerJobData;

	internal SPInternalAppStateTimerJobState TimerJobState => timerJobState;

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "InternalSPAppStateQueryJobDescription");

	public SPInternalAppStateQueryJobDefinition()
	{
	}

	public SPInternalAppStateQueryJobDefinition(string name)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		timerJobData = new SPInternalAppStateTimerJobSettings(SPFarm.Local.TimerService, 24);
		timerJobState = new SPInternalAppStateTimerJobState(SPFarm.Local.TimerService);
	}

	public override void Delete()
	{
		base.Delete();
		if (timerJobData != null)
		{
			timerJobData.Delete();
		}
		if (timerJobState != null)
		{
			timerJobState.Delete();
		}
	}

	public override void Update()
	{
		if (timerJobData != null)
		{
			timerJobData.Update();
		}
		if (timerJobState != null)
		{
			timerJobState.Update();
		}
		base.Update();
	}

	public override void Execute(SPJobState jobState)
	{
		bool flag = true;
		_ = timerJobState.LastAppStateSyncTime;
		DateTime t = timerJobState.LastAppStateSyncTime.AddHours(timerJobData.AppStateTimeInterval);
		if (DateTime.Compare(t, DateTime.UtcNow) > 0)
		{
			ULS.SendTraceTag(1975765u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Internal app state sync time has not been reached yet. Skip internal app state sync.");
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			timerJobState.LastAppStateSyncTime = utcNow;
			ULS.SendTraceTag(1975766u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Internal SharePoint app state sync job triggered at {0}. Time interval is set as {1} hours.", new object[2] { utcNow, timerJobData.AppStateTimeInterval }));
			SPAppStateUpdate sPAppStateUpdate = new SPInternalAppStateUpdate();
			try
			{
				sPAppStateUpdate.SyncAppState(isDisableListSyncEnabled: false);
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					try
					{
						MarkFailureForTelemetry();
					}
					finally
					{
						throw ex;
					}
				}
				MarkFailureForTelemetry();
				throw;
			}
			TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2762138u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Internal SharePoint app state sync job failed. Exception: {0}", new object[1] { ex2.ToString() }));
			throw;
		}
		finally
		{
			timerJobState.Update();
		}
	}

	private void MarkFailureForTelemetry()
	{
		if (++TimerJobState.NumberOfSubsequentAppStateSyncFailures >= 3)
		{
			string @string = "This failure requires on-call engineer attention from SharePoint team";
			ULSEvent.eventWSS_InternalAppStateSyncTimerJobExecutionFailed.Send(typeof(SPInternalAppStateQueryJobDefinition).FullName, TimerJobState.NumberOfSubsequentAppStateSyncFailures.ToString(CultureInfo.InvariantCulture), @string);
			TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
		}
	}
}
