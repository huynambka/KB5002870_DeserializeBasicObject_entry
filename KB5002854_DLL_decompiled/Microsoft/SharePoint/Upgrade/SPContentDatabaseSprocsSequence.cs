using System.Runtime.InteropServices;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPContentDatabaseActionSprocs))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("980ACB89-1B99-4E1F-A039-187CAD928276")]
[Phase(1)]
[TargetSchemaVersion("16.0.294.1")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPContentDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	internal const string DocProcessJob = "16.0.8.0";

	internal const string RuntimeFeatureUpgrade = "16.0.9.0";

	internal const string StreamCheckSprocs = "16.0.10.0";

	internal const string SQLFeatureUpgrade = "16.0.12.0";

	internal const string SiteUpgradeRetry = "16.0.13.0";

	internal const string SiteUpgradeUserId = "16.0.14.0";

	internal const string DenyPermMaskGroupId = "16.0.15.0";

	internal const string HostHeaderConversion = "16.0.16.0";

	internal const string SupportsExtraETagChecks = "16.0.17.0";

	internal const string DocIdRedirect = "16.0.18.0";

	internal const string SizeAndTypeOutput = "16.0.19.0";

	internal const string ReadDeletionIsForMigration = "16.0.20.0";

	internal const string GetHashForABSDraining = "16.0.22.0";

	internal const string WorkflowDeprecation = "16.0.23.0";

	internal const string RestoreSiteAsDeleted = "16.0.24.0";

	internal const string SupportsRowIdValidation = "16.0.25.0";

	internal const string GetRunnableWorkItemsForUser = "16.0.26.0";

	internal const string GetTablesWithNonEmptyPartitionIdRows = "16.0.27.0";

	internal const string ReturnActualChangeTokenForChanges = "16.0.28.0";

	internal const string SupportsWholeDBForABSDraining = "16.0.29.0";

	internal const string DynamicClaims = "16.0.30.0";

	internal const string SupportsBITSStubFileCleanUp = "16.0.31.0";

	internal const string SupportsMitosisSproc = "16.0.32.0";

	internal const string SupportsDocVersionEvents = "16.0.33.0";

	internal const string SupportsDeleteAllSitesButV2 = "16.0.34.0";

	internal const string Supports64BitDocSizes = "16.0.35.0";

	internal const string Use256CharLeafNames = "16.0.37.0";

	internal const string SupportsAuditSettings = "16.0.40.0";

	internal const string SupportsDocVersionEventsImportExport = "16.0.41.0";

	internal const string MaintainDocsSizeForUpgrade = "16.0.42.0";

	internal const string SupportsWebTemplateFetchDoc = "16.0.43.0";

	internal const string SupportsDocIdInPermissionsRowset = "16.0.44.0";

	internal const string SupportsAclPropagation = "16.0.45.0";

	internal const string SupportsSiteIdInWorkItemsSProc = "16.0.46.0";

	internal const string SupportsBulkUserMVLUpdates = "16.0.47.0";

	internal const string SupportsFileSortBehavior = "16.0.49.0";

	internal const string SupportsNewTVFsForSiteOrphanCheck = "16.0.50.0";

	internal const string AddMUIDataToSPWebInfo = "16.0.51.0";

	internal const string AddNextBSNAllocated = "16.0.52.0";

	internal const string SupportsSiteMasterInvalidationTimerJob = "16.0.53.0";

	internal const string SupportsDirectWriteToAzure = "16.0.54.0";

	internal const string SupportsPrefixSuffixForUniqueFileName = "16.0.55.0";

	internal const string SupportsRestoreRecycleBinItemV2 = "16.0.56.0";

	internal const string SupportsListFlagsForAppAuth = "16.0.57.0";

	internal const string SupportsPagedCopySite = "16.0.58.0";

	internal const string SupportsDeleteUserIdOutput = "16.0.59.0";

	internal const string ReturnRestoredItemList = "16.0.60.0";

	internal const string SupportsFastReadRootWebProperties = "16.0.61.0";

	internal const string SupportsAllDocsRestricted = "16.0.62.0";

	internal const string SupportsRootWebTemplateId = "16.0.63.0";

	internal const string SupportsGetOldWorkItemAndCountInTypes = "16.0.64.0";

	internal const string SupportsAllSitesFlags2 = "16.0.65.0";

	internal const string SupportOnTimeV2VUpgrade = "16.0.66.0";

	internal const string SupportsAddFilePostProcessWorkItem = "16.0.67.0";

	internal const string SupportsUpdateAllSitesDateRowAdded = "16.0.68.0";

	internal const string SupportsDeferredAclUpdates = "16.0.69.0";

	internal const string SupportsAadPassThroughPolicyId = "16.0.70.0";

	internal const string SupportsIgnoreExistingPreview = "16.0.71.0";

	internal const string SupportsGetWorkItemsWithPayload = "16.0.72.0";

	internal const string SupportsStorageAutomaticMode = "16.0.73.0";

	internal const string SupportsDelayedSiteDeletion = "16.0.74.0";

	internal const string SupportsEventCacheCount = "16.0.75.0";

	internal const string SupportsDeferSiteDeleteEvent = "16.0.76.0";

	internal const string SupportsSetQuotaWarningOnAuto = "16.0.77.0";

	internal const string SupportsRecreateMissingDefaultRoleDefinitions = "16.0.78.0";

	internal const string SupportsGetSubscriptionByAlertId = "16.0.79.0";

	internal const string SupportsProcessStorageMetricsChangesV2 = "16.0.80.0";

	internal const string SupportsItemLevelChangeLogQuery = "16.0.81.0";

	internal const string SupportsCleanupExpiredStreamsLastExpireTime = "16.0.82.0";

	internal const string HasSetStreamsToDocTVPFix = "16.0.84.0";

	internal const string SupportsOriginatorId = "16.0.85.0";

	internal const string SupportsGetSecondaryOwnerForSites = "16.0.86.0";

	internal const string SupportsSetOverrideDocumentVersion = "16.0.87.0";

	internal const string SupportsAlertImportExport = "16.0.88.0";

	internal const string SupportsRootFolderId = "16.0.89.0";

	internal const string SupportsRecycleBin3Functions = "16.0.90.0";

	internal const string SupportsAltFileRenameThreshold = "16.0.91.0";

	internal const string SupportsRecycleBin3Sprocs = "16.0.92.0";

	internal const string SupportsAvoidVirusStatusReset = "16.0.93.0";

	internal const string SupportsNewStorageMetricsColumns = "16.0.94.0";

	internal const string SupportsImprovedEmailDigest = "16.0.95.0";

	internal const string SupportsRemovalOfSQLAzureV1NonSupportedMethods = "16.0.96.0";

	internal const string SupportsGetListWnsSubscriptions = "16.0.97.0";

	internal const string SupportsChangeLogRecursiveAll = "16.0.98.0";

	internal const string SupportsGetResourceUsageAndDeletedSites = "16.0.99.0";

	internal const string SupportsProcessDelMtgWithUserId = "16.0.100.0";

	internal const string SupportsMaxTimeLastWrittenCheck = "16.0.101.0";

	internal const string SupportsBumpETagOnUndirty = "16.0.102.0";

	internal const string SupportsAddEventUrlUse = "16.0.103.0";

	internal const string SupportsGetOwnerAsBinary = "16.0.104.0";

	internal const string SupportsEnumLevelsMaxTimeLastWrittenCheck = "16.0.105.0";

	internal const string SupportsPagedGroupQueries = "16.0.106.0";

	internal const string SupportsReturningActualChangeNumber = "16.0.107.0";

	internal const string SupportsDeleteRecycleBinItemV2 = "16.0.108.0";

	internal const string SupportsProcessStorageMetricsChangesV3 = "16.0.109.0";

	internal const string Supports2SecondWnsCoalescePeriod = "16.0.110.0";

	internal const string SupportsFeatureToActivateAsync = "16.0.111.0";

	internal const string SupportsGetWorkItemForType = "16.0.112.0";

	internal const string SupportsfnRecycleBinListFn = "16.0.113.0";

	internal const string SupportsSettingHashOnUndirty = "16.0.114.0";

	internal const string SupportsNoExecuteColumn = "16.0.115.0";

	internal const string SupportsRecalculateThickets = "16.0.116.0";

	internal const string SupportsFixSortBehavior = "16.0.117.0";

	internal const string SupportsHierarchyViewThrottling = "16.0.118.0";

	internal const string SupportsGetFutureDatedRunnableWorkItems = "16.0.119.0";

	internal const string SupportsListBaseTypeForFilesScope = "16.0.120.0";

	internal const string SupportsSiteSubscriptionItems = "16.0.121.0";

	internal const string SupportsGetSiteInfoRootWebLanguageAndProvisionConfig = "16.0.122.0";

	internal const string SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask = "16.0.123.0";

	internal const string SupportsGetTopLanguagesForSiteMasterCreation = "16.0.124.0";

	internal const string SupportsThemingInSPWebInfo = "16.0.125.0";

	internal const string SupportsAppWebCloudDns = "16.0.126.0";

	internal const string SupportsPrimeForComplianceTag = "16.0.127.0";

	internal const string SupportsGetNumberOfChangedSites = "16.0.128.0";

	internal const string SupportsDocVersionBSN = "16.0.129.0";

	internal const string SupportsItemScopeOptimization = "16.0.130.0";

	internal const string SupportsAvoidTableScanOfScheduledWorkItems = "16.0.131.0";

	internal const string SupportsResetComplianceFlags = "16.0.132.0";

	internal const string SupportsAllowDenyList = "16.0.133.0";

	internal const string SupportsProcessingIdParamForAddAndGetRunnableWorkItems = "16.0.134.0";

	internal const string SupportsLogChangeExWithLogACL = "16.0.135.0";

	internal const string SupportsGetWnsCount = "16.0.136.0";

	internal const string SupportsPermsNotificationsPart1 = "16.0.137.0";

	internal const string SupportsSiteGroupIdAndClassification = "16.0.138.0";

	internal const string SupportsGetSiteInfoSiteUrls = "16.0.139.0";

	internal const string SupportsMigrationClaimsTitleUpdate = "16.0.140.0";

	internal const string SupportsSyncPermissionChanges = "16.0.141.0";

	internal const string SupportsQueryingByProvisionConfigId = "16.0.142.0";

	internal const string SupportsProcessStorageMetricsChangesV4 = "16.0.143.0";

	internal const string SupportsManagingRecyclebinItemsSecurityTrim = "16.0.144.0";

	internal const string SupportsDatabaseAppWebDomainNames = "16.0.145.0";

	internal const string SupportsExcludePathFilterInGetSiteInfo = "16.0.146.0";

	internal const string SupportsGetGroupId = "16.0.147.0";

	internal const string SupportsIsPrincipalAssignedToRole = "16.0.148.0";

	internal const string SupportsSyncPermissionRoleChanges = "16.0.149.0";

	internal const string SupportsUpdateDatabaseDefaultOptions = "16.0.150.0";

	internal const string SupportsAllListAuxUserModified = "16.0.151.0";

	internal const string SupportsIsProjectEnabled = "16.0.152.0";

	internal const string SupportsSyncOptimizedGetChanges = "16.0.153.0";

	internal const string SupportsDocsDeletedCount = "16.0.154.0";

	internal const string SupportsDocsRestoredCount = "16.0.155.0";

	internal const string SupportsEventModifiedById = "16.0.156.0";

	internal const string SupportsDeleteSiteCoreAsyncTimeout = "16.0.157.0";

	internal const string SupportsSubscriptionIdDB = "16.0.158.0";

	internal const string SupportsUpdateListSettingNotification = "16.0.159.0";

	internal const string SupportsOrphanCleanup = "16.0.160.0";

	internal const string SupportsActivities = "16.0.161.0";

	internal const string SupportsSiteAdminUpdateOnUserInfoMigration = "16.0.162.0";

	internal const string SupportsGetSitePropertiesChanged = "16.0.163.0";

	internal const string SupportsAllDocsAccessControlFlags = "16.0.164.0";

	internal const string SupportsWebsToParentWebs = "16.0.165.0";

	internal const string Supports400CharFileNames = "16.0.166.0";

	internal const string SupportsRootWebIdInGetSitesFromSIDs = "16.0.167.0";

	internal const string SupportsGetSidMapping = "16.0.168.0";

	internal const string SupportsUpdateSiteHostHeader = "16.0.169.0";

	internal const string SupportsListSchemaVersion = "16.0.170.0";

	internal const string SupportsHttpGetListFlags2 = "16.0.171.0";

	internal const string SupportsOutputNewActivity = "16.0.172.0";

	internal const string SupportsAuditRecycleBinDelete = "16.0.173.0";

	internal const string SupportsReplaceSiteSubscriptionId = "16.0.174.0";

	internal const string SupportsLogActivityWrapper = "16.0.175.0";

	internal const string SupportsAlertsBulkDelete = "16.0.176.0";

	internal const string SupportsSyncOptimizedGetParents = "16.0.177.0";

	internal const string SupportsBlockEditComplianceFlags = "16.0.178.0";

	internal const string SupportsUseContentDBToFetchSiteSubscription = "16.0.179.0";

	internal const string SupportsActivitiesUserInfoFields = "16.0.180.0";

	internal const string SupportsUseContentDBToFetchSiteNames = "16.0.181.0";

	internal const string SupportsUseContentDBToFetchSiteIdsForSiteSubscription = "16.0.182.0";

	internal const string SupportsLimitedPermsCleanup = "16.0.183.0";

	internal const string SupportsDontCopyLimitedPerms = "16.0.184.0";

	internal const string SupportsNavStruct400CharCompatible = "16.0.185.0";

	internal const string SupportsWebDesignPackageId = "16.0.186.0";

	internal const string SupportsListTemplateTypeColumnInNavNodesTable = "16.0.187.0";

	internal const string SupportsGetRoleDefWebId = "16.0.188.0";

	internal const string SupportsClaimMapWriteVersionEnforcement = "16.0.189.0";

	internal const string SupportsLimitedPermsCleanup2 = "16.0.190.0";

	internal const string SupportsSiteRedirect = "16.0.191.0";

	internal const string SupportsScopeChangeFlag = "16.0.192.0";

	internal const string SupportsSyncFileCopy = "16.0.193.0";

	internal const string SupportsReinheritGateKeeper = "16.0.194.0";

	internal const string SupportsGetItemsWithUniquePermissionsPaged = "16.0.195.0";

	internal const string SupportsUniquePayloadIdParamForAddAndGetRunnableWorkItems = "16.0.196.0";

	internal const string SupportsMigrationIdentityMappingEmail = "16.0.197.0";

	internal const string SupportsAddClaimIdsFromCache = "16.0.198.0";

	internal const string SupportsManagingRecyclebinItemsSecurityTrimV2 = "16.0.199.0";

	internal const string SupportsLimitedPermsCleanup3 = "16.0.200.0";

	internal const string SupportsGetSubscriptionIdInFilePostProcessing = "16.0.201.0";

	internal const string SupportsDirectWriteWithLocator = "16.0.202.0";

	internal const string SupportsTenantKeyId = "16.0.203.0";

	internal const string SupportsComplianceAttribute = "16.0.204.0";

	internal const string AddTVPForSiteKeyUpdate = "16.0.205.0";

	internal const string SupportsBSNAllocatorsTable = "16.0.206.0";

	internal const string SupportsNavigationIDInActivities = "16.0.207.0";

	internal const string SupportsProjectServerStatsUpdate = "16.0.208.0";

	internal const string SupportsBYOKLocatorSearchSproc = "16.0.209.0";

	internal const string SupportsIgnoreFilePostProcessingFlag = "16.0.210.0";

	internal const string SupportsSiteClassification = "16.0.211.0";

	internal const string SupportsManagingRecyclebinItemsSecurityTrimV3 = "16.0.212.0";

	internal const string SupportsMigrationCopyJobNewSproc = "16.0.213.0";

	internal const string SupportsSiteOwnerEmail = "16.0.214.0";

	internal const string SupportsSiteSession = "16.0.215.0";

	internal const string SupportsAbsDrainValidation = "16.0.216.0";

	internal const string SupportsAsyncSMUpdate = "16.0.217.0";

	internal const string SupportsQuerySelectedExportUsers = "16.0.218.0";

	internal const string SupportsLastBitsCommitV2 = "16.0.219.0";

	internal const string SupportsAsyncSiteDeleteFromGrid = "16.0.220.0";

	internal const string SupportsActivitiesPeople = "16.0.221.0";

	internal const string SupportsDeleteAllSitesButV3 = "16.0.222.0";

	internal const string SupportsWebFlags2 = "16.0.223.0";

	internal const string SupportsSiteDepartmentId = "16.0.224.0";

	internal const string SupportsRestoreWnsNotifications = "16.0.225.0";

	internal const string HighVolumeWriteSiteSprocs = "16.0.226.0";

	internal const string SupportsEmitListItemsInGroupCrawl = "16.0.227.0";

	internal const string SupportsNeedsAuthorRestriction = "16.0.228.0";

	internal const string SupportsPreviewAlloc = "16.0.229.0";

	internal const string SupportsUpdateVirusInfoWns = "16.0.230.0";

	internal const string SupportsMovedSites = "16.0.231.0";

	internal const string SupportsGetListItemAndReserveIdV2Sproc = "16.0.232.0";

	internal const string SupportsAclCache = "16.0.233.0";

	internal const string HighVolumeWriteSiteSprocs2 = "16.0.234.0";

	internal const string SupportsManagingRecyclebinItemsSecurityTrimV4 = "16.0.235.0";

	internal const string SupportsOutputActivitiesProperties = "16.0.236.0";

	internal const string SupportsSiteDeleteBatchExtraCols = "16.0.237.0";

	internal const string SupportsDeadAbsBlobs = "16.0.238.0";

	internal const string SupportsSetSitesHVFlag = "16.0.239.0";

	internal const string SupportsUpdateFieldsRequestGuid = "16.0.240.0";

	internal const string SupportsMigrateUserChangeLog = "16.0.241.0";

	internal const string SupportsSPDocumentLibraryRestore = "16.0.242.0";

	internal const string SupportsNavNodeListTemplateTypeUpgrade = "16.0.243.0";

	internal const string SupportsGetListItemAndReserveIdV2WantFlags = "16.0.244.0";

	internal const string SupportsSecurityRequestGuids = "16.0.245.0";

	internal const string SupportsComments = "16.0.246.0";

	internal const string SupportsExportListItemETagVersion = "16.0.247.0";

	internal const string SupportsSiteSessionsLimit = "16.0.248.0";

	internal const string SupportsSiteKeyEnabled = "16.0.249.0";

	internal const string SupportsSetHVSitesStartEndTime = "16.0.250.0";

	internal const string SupportsEnumLevelVirusScanKillSwitch = "16.0.251.0";

	internal const string SupportsOrphanCleanup2 = "16.0.252.0";

	internal const string SupportsItemsWithParentIdsInGroupCrawl = "16.0.253.0";

	internal const string SupportsAbsLocatorIdToSitesForSiteKeyLocator = "16.0.254.0";

	internal const string SupportsActionTimeInAddDocUserAction = "16.0.255.0";

	internal const string SupportsNewSiteKeyLocatorSprocs = "16.0.256.0";

	internal const string SupportsPartitionInDeadAbsBlobs = "16.0.257.0";

	internal const string SupportsGetNonEmptyListsWithTemplate = "16.0.258.0";

	internal const string SupportsGetItemIdsForUniqueIds = "16.0.259.0";

	internal const string SupportsGetListsWithFlags = "16.0.260.0";

	internal const string SupportsUpdateDocstreamRowsForCompression = "16.0.261.0";

	internal const string SupportsHotfixContentDeplIncrNav = "16.0.262.0";

	internal const string SupportsGetListItemCount = "16.0.263.0";

	internal const string SupportsQueryActivities = "16.0.264.0";

	internal const string SupportsCopyUrlKillSwitch = "16.0.265.0";

	internal const string SupportsBulkOperationDetectionSprocs = "16.0.266.0";

	internal const string SupportsSubscriptionModificationFlags = "16.0.267.0";

	internal const string SupportGetFileExtendedActivities = "16.0.268.0";

	internal const string SupportsAddWorkItemFlags = "16.0.269.0";

	internal const string SupportsSiteSessionsMerge = "16.0.270.0";

	internal const string SupportsUpdateInDocUserAction = "16.0.271.0";

	internal const string SupportsUpdateListContentTypesFlags = "16.0.272.0";

	internal const string SupportsAVMaxFileSize = "16.0.273.0";

	internal const string SupportsCommentsImportExport = "16.0.274.0";

	internal const string SupportsAddOrphanDeletedAbsBlobs = "16.0.276.0";

	internal const string SupportsActivitiesImportExport = "16.0.277.0";

	internal const string SupportsExtendedPropertiesForDeletedItems = "16.0.278.0";

	internal const string SupportsPutWebPropOpt = "16.0.279.0";

	internal const string SupportsDropWorkItemByItemGuid = "16.0.280.0";

	internal const string SupportsStatsUpdateForContent = "16.0.281.0";

	internal const string SupportsAttributionForMultiAuthEditActivity = "16.0.282.0";

	internal const string SupportsDeferDiskUsageUpdateInWorkflowCleanup = "16.0.283.0";

	internal const string SupportsAVLargeFileSize = "16.0.284.0";

	internal const string SupportsScanLimitActivities = "16.0.285.0";

	internal const string SupportsStatefulMalwareAudit = "16.0.286.0";

	internal const string SupportsCoauthPartition = "16.0.287.0";

	internal const string SupportsGetSiteMembersIncludingDeletedByLogin = "16.0.288.0";

	internal const string SupportsSiteSharingProperties = "16.0.289.0";

	internal const string SupportsGetObjectsWithUniquePermissionsPaged = "16.0.290.0";

	internal const string SupportsFilteringDocsForCompressionByMinSize = "16.0.291.0";

	internal const string SupportsProgIdOutput = "16.0.292.0";

	internal const string SupportsGetSecureUrlForDocId = "16.0.293.0";

	internal const string SupportsSecChangeToInheritedWeb = "16.0.294.0";

	internal const string SupportsDontDropAllInWorkflowCleanup = "16.0.294.1";

	private static object s_Lock = new object();

	private static XPathDocument s_SqlXml = null;

	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[3]);

	protected override IXPathNavigable SqlXPathNavigable
	{
		get
		{
			InitSqlXml();
			return s_SqlXml;
		}
	}

	internal override bool RefreshTriggersAndViews => true;

	private static void InitSqlXml()
	{
		if (s_SqlXml == null)
		{
			lock (s_Lock)
			{
				string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Template\\sql\\store.xml");
				s_SqlXml = new XPathDocument(currentGenericSetupPath);
			}
		}
	}
}
