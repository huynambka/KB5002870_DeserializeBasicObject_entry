using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("F3004E50-D367-4D31-8CB3-A92A54317533")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPConfigurationCollectionFullCacheRefreshJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-config-collection-full-cache-refresh";

	public override string DisplayName => SPResource.GetString("TimerJobTitleConfigCollectionFullCacheRefresh");

	public override string Description => SPResource.GetString("SPConfigurationCollectionFullCacheRefreshJobDefinitionJobDescription");

	public SPConfigurationCollectionFullCacheRefreshJobDefinition()
	{
	}

	public SPConfigurationCollectionFullCacheRefreshJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (SPConfigurationDatabaseDebuggingSettings.FullRefreshDerivedCollectionCache)
		{
			if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
			{
				ULS.SendTraceTag(18474249u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Derived collection cache build disabled. Skipping full collection cache refresh.");
				return;
			}
			ULS.SendTraceTag(19162261u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPConfigurationCollectionFullCacheRefreshJobDefinition.Execute: Performing full collection cache refresh,");
			base.ConfigurationDatabase.FullRefreshCacheWithCheckExistingEntries();
		}
	}
}
