using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPConfigurationDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("DB9FF490-74DB-418E-AEFC-6F4230C7CDD7")]
[Phase(1)]
[TargetSchemaVersion("16.0.14.0")]
[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
internal sealed class SPConfigurationDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	internal const string SupportsSingletonSubscriptionLookups = "16.0.1.0";

	internal const string SupportsGetTimerTargetInstanceId = "16.0.2.0";

	internal const string SupportsRetrievingDeletedSiteInfoDatabases = "16.0.3.0";

	internal const string SupportsDeleteJobHistoryByRows = "16.0.4.0";

	internal const string SupportsObjectIdInDependencies = "16.0.5.0";

	internal const string SupportsGetContentDatabaseIds = "16.0.6.0";

	internal const string SupportsConfigCollectionCache = "16.0.7.0";

	internal const string SupportsGetCollectionQueriesCTE = "16.0.8.0";

	internal const string SupportsGetCollectionQueriesCTE1 = "16.0.9.0";

	internal const string SupportsRefreshCacheFlags = "16.0.10.0";

	internal const string SupportsExcludePathFilterInGetSiteInfoDatabases = "16.0.11.0";

	internal const string SupportsGetSiteCountBySubscriptionIdAndPathPrefix = "16.0.12.0";

	internal const string SupportsMovedSites = "16.0.13.0";

	internal const string SupportsExtensionMapV2 = "16.0.14.0";

	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[1]);
}
