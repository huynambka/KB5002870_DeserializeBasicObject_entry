using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("B774CA02-4859-4fd6-8C32-8256C16D2BD4")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class PolicyUpdatesJobDefinition : SPAllSitesJobDefinition
{
	internal const string JobName = "PolicyUpdateProcessing";

	private const string LastRunKey = "dlc_PolicyUpdateLastRun";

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

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyUpdatesJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyUpdatesJobDescription);

	public PolicyUpdatesJobDefinition()
	{
	}

	public PolicyUpdatesJobDefinition(SPWebApplication webApp)
		: base("PolicyUpdateProcessing", webApp)
	{
	}

	[Obsolete("Please use PolicyUpdatesJobDefinition(SPWebApplication).")]
	public PolicyUpdatesJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
	{
		throw new InvalidOperationException();
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PolicyUpdateTimerJob", TaggingUtilities.ReserveTag(20740257u), TaggingUtilities.ReserveTag(20740258u), TaggingUtilities.ReserveTag(20740259u), (SPLogType)1);
		DateTime utcNow = DateTime.UtcNow;
		bool flag = false;
		ULSEvent.eventDlcPolUpdProcessingStarted.Send();
		ULS.SendTraceTag(1634695795u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Policy update processing has started on contentDatabase:  " + ((SPPersistedObject)contentDatabase).Name);
		bool flag2 = false;
		try
		{
			int num = 0;
			num = PerfmonManager.PerfmonGetInstance(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
			if (num <= 0)
			{
				num = PerfmonManager.PerfmonInstanceCreate(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Name, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
				flag2 = true;
			}
			ULS.PerfmonInstanceSet(num, PCID.DlcRecordsProcessed_Total, 0L);
			ULS.PerfmonInstanceSet(num, PCID.DlcRecordsProcessed_RawFraction, 0L);
			SPMonitoredScope val = new SPMonitoredScope("Policy Updates Job");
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
			ULS.SendTraceTag(20740288u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Policy update job has failed. Database: {0}. Exception {1}.", ((SPPersistedObject)contentDatabase).Name, ex.ToString());
		}
		finally
		{
			if (flag2)
			{
				PerfmonManager.PerfmonInstanceClose(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
			}
		}
		DateTime utcNow2 = DateTime.UtcNow;
		ULSEvent.eventDlcPolUpdProcessingStopped.Send();
		ULS.SendTraceTag(1634695797u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Policy update processing has finished.\nTime Spent: {0}. Database: {1}.", utcNow2.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name);
		if (utcNow2.Subtract(utcNow).TotalMinutes > 1380.0)
		{
			flag = true;
		}
		if (flag)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception($"Policy update processing has failed or been running longer than the thread hold of {1380} minutes"));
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
			TimerJobUtility tju = new TimerJobUtility("PolicyUpdateProcessing", jobState);
			tju.DisableEventFiring = true;
			tju.ResumeGranularity = IterationGranularity.List;
			tju.CancellationGranularity = IterationGranularity.List;
			tju.ProcessSite(siteToProcess, delegate(SPSite site)
			{
				if (IntervalNoOp)
				{
					Utility.ProcessAtInterval("dlc_PolicyUpdateLastRun", site, JobInterval, delegate
					{
						Policy.ProcessChanges(tju, site);
						return !jobState.ShouldStop;
					});
				}
				else
				{
					Policy.ProcessChanges(tju, site);
				}
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedSite_ss.Send(siteToProcess.Url, ex.ToString());
		}
	}
}
