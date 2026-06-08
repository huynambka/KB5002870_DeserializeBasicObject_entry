using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Administration;

[Guid("82107BFE-A5CF-400C-9791-9E75F2454306")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal class JobScheduler : SPJobDefinition
{
	[Persisted]
	private SPPersistedObject m_TargetSharedResourceProvider;

	public override string DisplayName => PreferredTitle;

	public override string Description => StringResourceManager.GetString("JobSchedulerDescription");

	internal IJobSchedulerApplication TargetApplication => m_TargetSharedResourceProvider as IJobSchedulerApplication;

	internal static string PreferredTitle => StringResourceManager.GetString("SharedServicesTimerJobTitle");

	public JobScheduler()
	{
	}

	internal JobScheduler(string name, SPService service, IJobSchedulerApplication target)
		: base(name, service, (SPServer)null, (SPJobLockType)2)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		m_TargetSharedResourceProvider = (SPPersistedObject)target;
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			ULS.SendTraceTag(913336880u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Begin Execute() of JobScheduler");
			SPFarm farm = ((SPPersistedObject)this).Farm;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
			{
				ULS.SendTraceTag(913336881u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Cannot find local farm. The service application job scheduler will not execute.");
				return;
			}
			if (TargetApplication == null)
			{
				ULS.SendTraceTag(913336882u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Cannot locate scheduler service application.");
				return;
			}
			ScheduledJobCollection scheduledJobCollection = new ScheduledJobCollection(TargetApplication);
			foreach (ScheduledJob item in scheduledJobCollection.GetScheduledJobsInNextInterval(((SPJobDefinition)this).Schedule.NextOccurrence(DateTime.UtcNow)))
			{
				ULS.SendTraceTag(913336883u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Picked up {0} job to execute", item.Name);
				JobHandler.HandleJob(this, item);
			}
			ULS.SendTraceTag(913336884u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "End Execute() of JobScheduler");
		}
		catch (Exception ex)
		{
			ULSEvent.eventOSrvJobSchedulerFailed_ss.Send(null, ex.ToString());
			throw;
		}
	}

	public override void Provision()
	{
		string text = Path.Combine(SPUtility.GetCurrentGenericSetupPath("Template\\sql\\"), "OSRV\\JobScheduler.sql");
		ULS.SendTraceTag(896559728u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Executing job scheduler '{0}' database script '{1}'.", ((SPPersistedObject)this).Name, text);
		TargetApplication.SqlSession.ExecuteScript(text);
	}
}
