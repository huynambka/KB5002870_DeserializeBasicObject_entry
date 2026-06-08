using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007DC RID: 2012
	[Guid("DC608272-DF96-4A7C-8E9E-2B96148DDA96")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPConfigurationCollectionCacheRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06004F87 RID: 20359 RVA: 0x0026A8EB File Offset: 0x00268AEB
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleConfigCollectionCacheRefresh", new object[0]);
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06004F88 RID: 20360 RVA: 0x0026A8FD File Offset: 0x00268AFD
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPConfigurationCollectionCacheRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x0026A90F File Offset: 0x00268B0F
		public SPConfigurationCollectionCacheRefreshJobDefinition()
		{
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x0026A917 File Offset: 0x00268B17
		public SPConfigurationCollectionCacheRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x0026A923 File Offset: 0x00268B23
		public override void Execute(Guid targetInstanceId)
		{
			if (SPConfigurationDatabaseDebuggingSettings.ValidateAndRefreshDerivedCollectionCache)
			{
				ULS.SendTraceTag(19162260U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPConfigurationCollectionCacheRefreshJobDefinition.Execute: Performing local object cache validation and possible refresh,");
				SPPersistedObjectDerivedCollectionCache.ValidateAndRefreshIfNecessary(base.ConfigurationDatabase);
			}
		}

		// Token: 0x0400303C RID: 12348
		internal const string DefaultName = "job-config-collection-cache-refresh";
	}
}
