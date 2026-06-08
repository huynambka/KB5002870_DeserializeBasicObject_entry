using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("DC608272-DF96-4A7C-8E9E-2B96148DDA96")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPConfigurationCollectionCacheRefreshJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-config-collection-cache-refresh";

	public override string DisplayName => SPResource.GetString("TimerJobTitleConfigCollectionCacheRefresh");

	public override string Description => SPResource.GetString("SPConfigurationCollectionCacheRefreshJobDefinitionJobDescription");

	public SPConfigurationCollectionCacheRefreshJobDefinition()
	{
	}

	public SPConfigurationCollectionCacheRefreshJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (SPConfigurationDatabaseDebuggingSettings.ValidateAndRefreshDerivedCollectionCache)
		{
			ULS.SendTraceTag(19162260u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPConfigurationCollectionCacheRefreshJobDefinition.Execute: Performing local object cache validation and possible refresh,");
			SPPersistedObjectDerivedCollectionCache.ValidateAndRefreshIfNecessary(base.ConfigurationDatabase);
		}
	}
}
