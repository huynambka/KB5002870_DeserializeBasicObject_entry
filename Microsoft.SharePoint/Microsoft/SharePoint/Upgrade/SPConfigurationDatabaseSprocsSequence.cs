using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333D RID: 13117
	[Phase(1)]
	[Guid("DB9FF490-74DB-418E-AEFC-6F4230C7CDD7")]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
	[TargetSchemaVersion("16.0.14.0")]
	[ActionBaseType(typeof(SPConfigurationDatabaseSprocsAction))]
	internal sealed class SPConfigurationDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009EFD RID: 40701
		// (get) Token: 0x0601EC93 RID: 126099 RVA: 0x00A99667 File Offset: 0x00A97867
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[1]);
			}
		}

		// Token: 0x040193ED RID: 103405
		internal const string SupportsSingletonSubscriptionLookups = "16.0.1.0";

		// Token: 0x040193EE RID: 103406
		internal const string SupportsGetTimerTargetInstanceId = "16.0.2.0";

		// Token: 0x040193EF RID: 103407
		internal const string SupportsRetrievingDeletedSiteInfoDatabases = "16.0.3.0";

		// Token: 0x040193F0 RID: 103408
		internal const string SupportsDeleteJobHistoryByRows = "16.0.4.0";

		// Token: 0x040193F1 RID: 103409
		internal const string SupportsObjectIdInDependencies = "16.0.5.0";

		// Token: 0x040193F2 RID: 103410
		internal const string SupportsGetContentDatabaseIds = "16.0.6.0";

		// Token: 0x040193F3 RID: 103411
		internal const string SupportsConfigCollectionCache = "16.0.7.0";

		// Token: 0x040193F4 RID: 103412
		internal const string SupportsGetCollectionQueriesCTE = "16.0.8.0";

		// Token: 0x040193F5 RID: 103413
		internal const string SupportsGetCollectionQueriesCTE1 = "16.0.9.0";

		// Token: 0x040193F6 RID: 103414
		internal const string SupportsRefreshCacheFlags = "16.0.10.0";

		// Token: 0x040193F7 RID: 103415
		internal const string SupportsExcludePathFilterInGetSiteInfoDatabases = "16.0.11.0";

		// Token: 0x040193F8 RID: 103416
		internal const string SupportsGetSiteCountBySubscriptionIdAndPathPrefix = "16.0.12.0";

		// Token: 0x040193F9 RID: 103417
		internal const string SupportsMovedSites = "16.0.13.0";

		// Token: 0x040193FA RID: 103418
		internal const string SupportsExtensionMapV2 = "16.0.14.0";
	}
}
