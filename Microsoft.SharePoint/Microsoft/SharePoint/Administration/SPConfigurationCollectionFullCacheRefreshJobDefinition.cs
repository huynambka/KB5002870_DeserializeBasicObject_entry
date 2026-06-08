using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007DD RID: 2013
	[Guid("F3004E50-D367-4D31-8CB3-A92A54317533")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPConfigurationCollectionFullCacheRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06004F8C RID: 20364 RVA: 0x0026A94E File Offset: 0x00268B4E
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleConfigCollectionFullCacheRefresh", new object[0]);
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06004F8D RID: 20365 RVA: 0x0026A960 File Offset: 0x00268B60
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPConfigurationCollectionFullCacheRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x0026A972 File Offset: 0x00268B72
		public SPConfigurationCollectionFullCacheRefreshJobDefinition()
		{
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x0026A97A File Offset: 0x00268B7A
		public SPConfigurationCollectionFullCacheRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x0026A988 File Offset: 0x00268B88
		public override void Execute(Guid targetInstanceId)
		{
			if (SPConfigurationDatabaseDebuggingSettings.FullRefreshDerivedCollectionCache)
			{
				if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
				{
					ULS.SendTraceTag(18474249U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Derived collection cache build disabled. Skipping full collection cache refresh.");
					return;
				}
				ULS.SendTraceTag(19162261U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPConfigurationCollectionFullCacheRefreshJobDefinition.Execute: Performing full collection cache refresh,");
				base.ConfigurationDatabase.FullRefreshCacheWithCheckExistingEntries();
			}
		}

		// Token: 0x0400303D RID: 12349
		internal const string DefaultName = "job-config-collection-full-cache-refresh";
	}
}
