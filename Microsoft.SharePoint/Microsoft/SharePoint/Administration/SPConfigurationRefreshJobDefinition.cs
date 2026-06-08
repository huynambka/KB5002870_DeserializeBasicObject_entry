using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007DB RID: 2011
	[Guid("AA2BC911-3E62-49f7-B65D-78897967956C")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPConfigurationRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x06004F7F RID: 20351 RVA: 0x0026A7A5 File Offset: 0x002689A5
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleConfigRefresh", new object[0]);
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06004F80 RID: 20352 RVA: 0x0026A7B7 File Offset: 0x002689B7
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPConfigurationRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x0026A7C9 File Offset: 0x002689C9
		public SPConfigurationRefreshJobDefinition()
		{
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x0026A7D1 File Offset: 0x002689D1
		public SPConfigurationRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x0026A7E0 File Offset: 0x002689E0
		protected override void Validate()
		{
			if (base.IsDisabled)
			{
				throw new SPException(SPResource.GetString("JobCannotBeDisabled", new object[] { this.DisplayName }));
			}
			base.Validate();
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x0026A81C File Offset: 0x00268A1C
		public override void Delete()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x0026A823 File Offset: 0x00268A23
		public override void Execute(Guid targetInstanceId)
		{
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x0026A828 File Offset: 0x00268A28
		public void Execute(ref long newestVersion, Guid? resumeJobId, out bool invalidated, out object jobDefinitionsNew, out object objectsDeleted)
		{
			invalidated = false;
			jobDefinitionsNew = null;
			objectsDeleted = null;
			List<SPPersistedObject> list = new List<SPPersistedObject>();
			List<Guid> list2 = new List<Guid>();
			long num = (long)SPConstants.InvalidRowVersion;
			SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.None;
			if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
			{
				refreshCacheFlags |= SPConfigurationDatabase.RefreshCacheFlags.SkipDerivedCollectionCacheBuild;
			}
			if (SPConfigurationDatabaseDebuggingSettings.SkipSetFailureFlagInTimerRefresh)
			{
				refreshCacheFlags |= SPConfigurationDatabase.RefreshCacheFlags.SkipSetFlagOnFailure;
			}
			ULS.SendTraceTag(19162259U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPConfigurationRefreshJobDefinition.Execute: Refreshing timer config cache with refreshCacheFlags=[{0}], newestVersion=[{1}],", new object[] { refreshCacheFlags, newestVersion });
			invalidated = base.ConfigurationDatabase.RefreshCache(newestVersion, refreshCacheFlags, ref list, ref list2, ref num);
			if (invalidated && !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectCollectionCache.RefreshCache(base.ConfigurationDatabase);
			}
			if (!invalidated && resumeJobId == null)
			{
				return;
			}
			newestVersion = num;
			invalidated = SPTimerStore.RefreshTimer(list, list2, resumeJobId, out jobDefinitionsNew, out objectsDeleted);
		}

		// Token: 0x0400303B RID: 12347
		internal const string DefaultName = "job-config-refresh";
	}
}
