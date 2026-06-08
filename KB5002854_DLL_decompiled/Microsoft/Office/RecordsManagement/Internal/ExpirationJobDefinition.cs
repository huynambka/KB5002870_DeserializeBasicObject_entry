using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("3D799696-B532-4FBB-A523-0200245FE43D")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ExpirationJobDefinition : SPAllSitesJobDefinition
{
	internal const string JobName = "ExpirationProcessing";

	private const string LastRunKey = "dlc_ExpirationLastRun";

	private const int MaxRunningTimeThresholdInMinutes = 1380;

	private static PerfmonManager perfmonManager;

	private static object lockOjbect = new object();

	private TimeSpan? jobInterval;

	private bool? intervalNoOp;

	public override bool EnableBackup => true;

	private TimeSpan JobInterval
	{
		get
		{
			if (!jobInterval.HasValue)
			{
				jobInterval = Utility.GetIntervalTimeSpan(((SPJobDefinition)this).WebApplication, "dlc_LongComplianceJobInterval", 156);
			}
			return jobInterval.Value;
		}
	}

	private bool IntervalNoOp
	{
		get
		{
			if (!intervalNoOp.HasValue)
			{
				intervalNoOp = Utility.IsPolicyIntervalNoOpEnabled;
			}
			return intervalNoOp.Value;
		}
	}

	internal static PerfmonManager PerfmonManager
	{
		get
		{
			if (perfmonManager == null)
			{
				lock (lockOjbect)
				{
					if (perfmonManager == null)
					{
						perfmonManager = new PerfmonManager(POID.DLCInstance_Obj);
					}
				}
			}
			return perfmonManager;
		}
	}

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.ExpirationRecurrentJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.ExpirationJobDescription);

	public ExpirationJobDefinition()
	{
	}

	public ExpirationJobDefinition(SPWebApplication webApp)
		: base("ExpirationProcessing", webApp)
	{
	}

	[Obsolete("Please use ExpirationJobDefinition(SPWebApplication).")]
	public ExpirationJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExpirationTimerJob", TaggingUtilities.ReserveTag(20740293u), TaggingUtilities.ReserveTag(20740294u), TaggingUtilities.ReserveTag(20740295u), (SPLogType)1);
		DateTime utcNow = DateTime.UtcNow;
		bool flag = false;
		ULSEvent.eventDlcPolExpTimerJobStarted.Send();
		ULS.SendTraceTag(1634755683u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Expiration processing has started on content database {0}", ((SPPersistedObject)contentDatabase).Name);
		try
		{
			int instanceHandle = PerfmonManager.PerfmonInstanceCreate(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Name, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
			ULS.PerfmonInstanceSet(instanceHandle, PCID.DlcRecordsExpired_Total, 0L);
			ULS.PerfmonInstanceSet(instanceHandle, PCID.DlcRecordsExpiredRate_RawFraction, 0L);
			SPMonitoredScope val = new SPMonitoredScope("Expiration job duration");
			try
			{
				((SPAllSitesJobDefinition)this).Execute(contentDatabase, jobState);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(20740296u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Expiration processing has failed. Database: {0}. Exception {1}.", ((SPPersistedObject)contentDatabase).Name, ex.ToString());
		}
		finally
		{
			PerfmonManager.PerfmonInstanceClose(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
		}
		DateTime utcNow2 = DateTime.UtcNow;
		ULSEvent.eventDlcPolExpTimerJobStopped.Send();
		ULS.SendTraceTag(1634755685u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Expiration processing job has finished.\nTime Spent: {0}. Database: {1}.", utcNow2.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name);
		if (utcNow2.Subtract(utcNow).TotalMinutes > 1380.0)
		{
			flag = true;
		}
		if (flag)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception($"Expiration processing job has failed or been running longer than the thread hold of {1380} minutes"));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	public override void ProcessSite(SPSite siteToProcess, SPJobState jobState)
	{
		if (siteToProcess == null)
		{
			throw new ArgumentNullException("siteToProcess");
		}
		try
		{
			TimerJobUtility tju = new TimerJobUtility("ExpirationProcessing", jobState);
			tju.CancellationGranularity = IterationGranularity.Item;
			tju.ResumeGranularity = IterationGranularity.List;
			tju.ProcessSite(siteToProcess, delegate(SPSite site)
			{
				if (IntervalNoOp)
				{
					Utility.ProcessAtInterval("dlc_ExpirationLastRun", site, JobInterval, delegate
					{
						ExpirationTask.RunInUnlockMode(site, tju);
						return !jobState.ShouldStop;
					});
				}
				else
				{
					ExpirationTask.RunInUnlockMode(site, tju);
				}
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolExpTimerJobFailedSite_ss.Send(siteToProcess.Url, ex.ToString());
		}
	}

	[Obsolete("Use timer job OM/UI for determining whether the expiration job is running.")]
	public static bool FIsJobRunning()
	{
		return false;
	}
}
