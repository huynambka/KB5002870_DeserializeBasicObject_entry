using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("9AAE1997-DC42-41d9-9237-F472A6200DDC")]
internal sealed class ChildFarmContentSourcesJobDefinition : SPJobDefinition
{
	private static readonly string ScheduleString = "every 15 minutes between 0 and 59";

	private static readonly string LogPrefix = "Child farm content source discovery: ";

	private static readonly string ChildFarmContentSourcesJobDefinitionName = StringResourceManager.GetInvariantCultureString(LocStringId.ChildFarmContentSourcesJobDefinition_Title);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.ChildFarmContentSourcesJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.ChildFarmContentSourcesJobDefinition_Description);

	public ChildFarmContentSourcesJobDefinition()
	{
	}

	internal ChildFarmContentSourcesJobDefinition(SearchService service)
		: base(ChildFarmContentSourcesJobDefinitionName, (SPService)(object)service, (SPServer)null, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString(ScheduleString);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1684681785u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision ChildFarmContentSourcesJob: Begin ({0}).", ((SPJobDefinition)this).IsDisabled ? "Disabled" : "Enabled");
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(1684681825u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision ChildFarmContentSourcesJob: End.");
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
		ULS.SendTraceTag(1684681826u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Beginning execution.");
		ULS.SendTraceTag(1684681839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Executed successfully.");
	}

	internal static void EnsureInstantiated(SearchService service)
	{
		ChildFarmContentSourcesJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<ChildFarmContentSourcesJobDefinition>(ChildFarmContentSourcesJobDefinitionName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(1684681840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Creating new job.");
			value = new ChildFarmContentSourcesJobDefinition(service);
			((SPPersistedObject)value).Update(true);
		}
	}
}
