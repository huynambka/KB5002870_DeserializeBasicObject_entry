using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal sealed class HealthStatUpdateJobDefinition : SPJobDefinition
{
	private static readonly string ScheduleString = "every 1 minutes between 0 and 59";

	private static readonly string LogPrefix = "Health statistics updating job: ";

	private static readonly string HealthStatUpdateJobDefinitionName = StringResourceManager.GetInvariantCultureString(LocStringId.HealthStatUpdateJobDefinition_Title);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.HealthStatUpdateJobDefinition_Title);

	public HealthStatUpdateJobDefinition()
	{
	}

	internal HealthStatUpdateJobDefinition(SearchService service)
		: base(HealthStatUpdateJobDefinitionName, (SPService)(object)service, (SPServer)null, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString(ScheduleString);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1684829752u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision HealthStatUpdateJob: Begin ({0}).", ((SPJobDefinition)this).IsDisabled ? "Disabled" : "Enabled");
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(1684829753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision HealthStatUpdateJob: End.");
	}

	public override void Unprovision()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)this).Status != 0 || (int)((SPPersistedObject)((SPJobDefinition)this).Service).Status != 0 || ((SPJobDefinition)this).IsDisabled)
		{
			ULS.SendTraceTag(1684830000u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "completing without doing anything since it is either not online or disabled");
			return;
		}
		TraceDiagnosticsProvider traceDiagnosticsProvider = new TraceDiagnosticsProvider();
		traceDiagnosticsProvider.UpdateServiceApplicationHealthStats();
	}

	internal static void ProvisionJob(SearchService service)
	{
		HealthStatUpdateJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<HealthStatUpdateJobDefinition>(HealthStatUpdateJobDefinitionName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684830001u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Creating new job.");
			value = new HealthStatUpdateJobDefinition(service);
			((SPPersistedObject)value).Update(true);
		}
	}
}
