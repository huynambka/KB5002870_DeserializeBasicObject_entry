using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Manifest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5CE9BA91-17DD-4E38-AEB3-7E575C8C2CA0")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPGetManifestsJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-get-manifests";

	public override string DisplayName => "Manifests List Timer Job";

	public SPGetManifestsJobDefinition()
	{
	}

	public SPGetManifestsJobDefinition(string name)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		base.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
	}

	public override void Execute(Guid targetInstanceId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetManifestsJob", TaggingUtilities.ReserveTag(7439178u), TaggingUtilities.ReserveTag(7439179u), TaggingUtilities.ReserveTag(7439180u), SPComponentId.Manifests, SPFeatureId.Manifests_TimerJob, SPOperationId.Manifests_TimerJob_GetManifests, SPLogType.Diagnostic);
		string value = SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmId");
		string value2 = SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmLabel");
		if (string.IsNullOrEmpty(value2))
		{
			ULS.SendTraceTag(17846367u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GridFarmLabel cannot be retrieved on farm [Id={0}]. Fall back to the call without using farm label.", SPFarm.Local.Id);
			SPOManifestSynchronizer.RetrieveAndUpdate();
		}
		else
		{
			ULS.SendTraceTag(22053778u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Calling RetrieveAndUpdate for Farm [Id={0}, Label={1}]", value, value2);
			SPOManifestSynchronizer.RetrieveAndUpdate(value, value2);
		}
		sPReliabilityMonitor.Success();
	}
}
