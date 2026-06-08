using System;
using System.Runtime.InteropServices;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003342 RID: 13122
	[Phase(1)]
	[Guid("980ACB89-1B99-4E1F-A039-187CAD928276")]
	[TargetSchemaVersion("16.0.294.1")]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[ActionBaseType(typeof(SPContentDatabaseActionSprocs))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	internal sealed class SPContentDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x0601ECBB RID: 126139 RVA: 0x00A9AA74 File Offset: 0x00A98C74
		private static void InitSqlXml()
		{
			if (SPContentDatabaseSprocsSequence.s_SqlXml == null)
			{
				lock (SPContentDatabaseSprocsSequence.s_Lock)
				{
					string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Template\\sql\\store.xml");
					SPContentDatabaseSprocsSequence.s_SqlXml = new XPathDocument(currentGenericSetupPath);
				}
			}
		}

		// Token: 0x17009F0A RID: 40714
		// (get) Token: 0x0601ECBC RID: 126140 RVA: 0x00A9AACC File Offset: 0x00A98CCC
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[3]);
			}
		}

		// Token: 0x17009F0B RID: 40715
		// (get) Token: 0x0601ECBD RID: 126141 RVA: 0x00A9AADA File Offset: 0x00A98CDA
		protected override IXPathNavigable SqlXPathNavigable
		{
			get
			{
				SPContentDatabaseSprocsSequence.InitSqlXml();
				return SPContentDatabaseSprocsSequence.s_SqlXml;
			}
		}

		// Token: 0x17009F0C RID: 40716
		// (get) Token: 0x0601ECBE RID: 126142 RVA: 0x00A9AAE6 File Offset: 0x00A98CE6
		internal override bool RefreshTriggersAndViews
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0401949E RID: 103582
		internal const string DocProcessJob = "16.0.8.0";

		// Token: 0x0401949F RID: 103583
		internal const string RuntimeFeatureUpgrade = "16.0.9.0";

		// Token: 0x040194A0 RID: 103584
		internal const string StreamCheckSprocs = "16.0.10.0";

		// Token: 0x040194A1 RID: 103585
		internal const string SQLFeatureUpgrade = "16.0.12.0";

		// Token: 0x040194A2 RID: 103586
		internal const string SiteUpgradeRetry = "16.0.13.0";

		// Token: 0x040194A3 RID: 103587
		internal const string SiteUpgradeUserId = "16.0.14.0";

		// Token: 0x040194A4 RID: 103588
		internal const string DenyPermMaskGroupId = "16.0.15.0";

		// Token: 0x040194A5 RID: 103589
		internal const string HostHeaderConversion = "16.0.16.0";

		// Token: 0x040194A6 RID: 103590
		internal const string SupportsExtraETagChecks = "16.0.17.0";

		// Token: 0x040194A7 RID: 103591
		internal const string DocIdRedirect = "16.0.18.0";

		// Token: 0x040194A8 RID: 103592
		internal const string SizeAndTypeOutput = "16.0.19.0";

		// Token: 0x040194A9 RID: 103593
		internal const string ReadDeletionIsForMigration = "16.0.20.0";

		// Token: 0x040194AA RID: 103594
		internal const string GetHashForABSDraining = "16.0.22.0";

		// Token: 0x040194AB RID: 103595
		internal const string WorkflowDeprecation = "16.0.23.0";

		// Token: 0x040194AC RID: 103596
		internal const string RestoreSiteAsDeleted = "16.0.24.0";

		// Token: 0x040194AD RID: 103597
		internal const string SupportsRowIdValidation = "16.0.25.0";

		// Token: 0x040194AE RID: 103598
		internal const string GetRunnableWorkItemsForUser = "16.0.26.0";

		// Token: 0x040194AF RID: 103599
		internal const string GetTablesWithNonEmptyPartitionIdRows = "16.0.27.0";

		// Token: 0x040194B0 RID: 103600
		internal const string ReturnActualChangeTokenForChanges = "16.0.28.0";

		// Token: 0x040194B1 RID: 103601
		internal const string SupportsWholeDBForABSDraining = "16.0.29.0";

		// Token: 0x040194B2 RID: 103602
		internal const string DynamicClaims = "16.0.30.0";

		// Token: 0x040194B3 RID: 103603
		internal const string SupportsBITSStubFileCleanUp = "16.0.31.0";

		// Token: 0x040194B4 RID: 103604
		internal const string SupportsMitosisSproc = "16.0.32.0";

		// Token: 0x040194B5 RID: 103605
		internal const string SupportsDocVersionEvents = "16.0.33.0";

		// Token: 0x040194B6 RID: 103606
		internal const string SupportsDeleteAllSitesButV2 = "16.0.34.0";

		// Token: 0x040194B7 RID: 103607
		internal const string Supports64BitDocSizes = "16.0.35.0";

		// Token: 0x040194B8 RID: 103608
		internal const string Use256CharLeafNames = "16.0.37.0";

		// Token: 0x040194B9 RID: 103609
		internal const string SupportsAuditSettings = "16.0.40.0";

		// Token: 0x040194BA RID: 103610
		internal const string SupportsDocVersionEventsImportExport = "16.0.41.0";

		// Token: 0x040194BB RID: 103611
		internal const string MaintainDocsSizeForUpgrade = "16.0.42.0";

		// Token: 0x040194BC RID: 103612
		internal const string SupportsWebTemplateFetchDoc = "16.0.43.0";

		// Token: 0x040194BD RID: 103613
		internal const string SupportsDocIdInPermissionsRowset = "16.0.44.0";

		// Token: 0x040194BE RID: 103614
		internal const string SupportsAclPropagation = "16.0.45.0";

		// Token: 0x040194BF RID: 103615
		internal const string SupportsSiteIdInWorkItemsSProc = "16.0.46.0";

		// Token: 0x040194C0 RID: 103616
		internal const string SupportsBulkUserMVLUpdates = "16.0.47.0";

		// Token: 0x040194C1 RID: 103617
		internal const string SupportsFileSortBehavior = "16.0.49.0";

		// Token: 0x040194C2 RID: 103618
		internal const string SupportsNewTVFsForSiteOrphanCheck = "16.0.50.0";

		// Token: 0x040194C3 RID: 103619
		internal const string AddMUIDataToSPWebInfo = "16.0.51.0";

		// Token: 0x040194C4 RID: 103620
		internal const string AddNextBSNAllocated = "16.0.52.0";

		// Token: 0x040194C5 RID: 103621
		internal const string SupportsSiteMasterInvalidationTimerJob = "16.0.53.0";

		// Token: 0x040194C6 RID: 103622
		internal const string SupportsDirectWriteToAzure = "16.0.54.0";

		// Token: 0x040194C7 RID: 103623
		internal const string SupportsPrefixSuffixForUniqueFileName = "16.0.55.0";

		// Token: 0x040194C8 RID: 103624
		internal const string SupportsRestoreRecycleBinItemV2 = "16.0.56.0";

		// Token: 0x040194C9 RID: 103625
		internal const string SupportsListFlagsForAppAuth = "16.0.57.0";

		// Token: 0x040194CA RID: 103626
		internal const string SupportsPagedCopySite = "16.0.58.0";

		// Token: 0x040194CB RID: 103627
		internal const string SupportsDeleteUserIdOutput = "16.0.59.0";

		// Token: 0x040194CC RID: 103628
		internal const string ReturnRestoredItemList = "16.0.60.0";

		// Token: 0x040194CD RID: 103629
		internal const string SupportsFastReadRootWebProperties = "16.0.61.0";

		// Token: 0x040194CE RID: 103630
		internal const string SupportsAllDocsRestricted = "16.0.62.0";

		// Token: 0x040194CF RID: 103631
		internal const string SupportsRootWebTemplateId = "16.0.63.0";

		// Token: 0x040194D0 RID: 103632
		internal const string SupportsGetOldWorkItemAndCountInTypes = "16.0.64.0";

		// Token: 0x040194D1 RID: 103633
		internal const string SupportsAllSitesFlags2 = "16.0.65.0";

		// Token: 0x040194D2 RID: 103634
		internal const string SupportOnTimeV2VUpgrade = "16.0.66.0";

		// Token: 0x040194D3 RID: 103635
		internal const string SupportsAddFilePostProcessWorkItem = "16.0.67.0";

		// Token: 0x040194D4 RID: 103636
		internal const string SupportsUpdateAllSitesDateRowAdded = "16.0.68.0";

		// Token: 0x040194D5 RID: 103637
		internal const string SupportsDeferredAclUpdates = "16.0.69.0";

		// Token: 0x040194D6 RID: 103638
		internal const string SupportsAadPassThroughPolicyId = "16.0.70.0";

		// Token: 0x040194D7 RID: 103639
		internal const string SupportsIgnoreExistingPreview = "16.0.71.0";

		// Token: 0x040194D8 RID: 103640
		internal const string SupportsGetWorkItemsWithPayload = "16.0.72.0";

		// Token: 0x040194D9 RID: 103641
		internal const string SupportsStorageAutomaticMode = "16.0.73.0";

		// Token: 0x040194DA RID: 103642
		internal const string SupportsDelayedSiteDeletion = "16.0.74.0";

		// Token: 0x040194DB RID: 103643
		internal const string SupportsEventCacheCount = "16.0.75.0";

		// Token: 0x040194DC RID: 103644
		internal const string SupportsDeferSiteDeleteEvent = "16.0.76.0";

		// Token: 0x040194DD RID: 103645
		internal const string SupportsSetQuotaWarningOnAuto = "16.0.77.0";

		// Token: 0x040194DE RID: 103646
		internal const string SupportsRecreateMissingDefaultRoleDefinitions = "16.0.78.0";

		// Token: 0x040194DF RID: 103647
		internal const string SupportsGetSubscriptionByAlertId = "16.0.79.0";

		// Token: 0x040194E0 RID: 103648
		internal const string SupportsProcessStorageMetricsChangesV2 = "16.0.80.0";

		// Token: 0x040194E1 RID: 103649
		internal const string SupportsItemLevelChangeLogQuery = "16.0.81.0";

		// Token: 0x040194E2 RID: 103650
		internal const string SupportsCleanupExpiredStreamsLastExpireTime = "16.0.82.0";

		// Token: 0x040194E3 RID: 103651
		internal const string HasSetStreamsToDocTVPFix = "16.0.84.0";

		// Token: 0x040194E4 RID: 103652
		internal const string SupportsOriginatorId = "16.0.85.0";

		// Token: 0x040194E5 RID: 103653
		internal const string SupportsGetSecondaryOwnerForSites = "16.0.86.0";

		// Token: 0x040194E6 RID: 103654
		internal const string SupportsSetOverrideDocumentVersion = "16.0.87.0";

		// Token: 0x040194E7 RID: 103655
		internal const string SupportsAlertImportExport = "16.0.88.0";

		// Token: 0x040194E8 RID: 103656
		internal const string SupportsRootFolderId = "16.0.89.0";

		// Token: 0x040194E9 RID: 103657
		internal const string SupportsRecycleBin3Functions = "16.0.90.0";

		// Token: 0x040194EA RID: 103658
		internal const string SupportsAltFileRenameThreshold = "16.0.91.0";

		// Token: 0x040194EB RID: 103659
		internal const string SupportsRecycleBin3Sprocs = "16.0.92.0";

		// Token: 0x040194EC RID: 103660
		internal const string SupportsAvoidVirusStatusReset = "16.0.93.0";

		// Token: 0x040194ED RID: 103661
		internal const string SupportsNewStorageMetricsColumns = "16.0.94.0";

		// Token: 0x040194EE RID: 103662
		internal const string SupportsImprovedEmailDigest = "16.0.95.0";

		// Token: 0x040194EF RID: 103663
		internal const string SupportsRemovalOfSQLAzureV1NonSupportedMethods = "16.0.96.0";

		// Token: 0x040194F0 RID: 103664
		internal const string SupportsGetListWnsSubscriptions = "16.0.97.0";

		// Token: 0x040194F1 RID: 103665
		internal const string SupportsChangeLogRecursiveAll = "16.0.98.0";

		// Token: 0x040194F2 RID: 103666
		internal const string SupportsGetResourceUsageAndDeletedSites = "16.0.99.0";

		// Token: 0x040194F3 RID: 103667
		internal const string SupportsProcessDelMtgWithUserId = "16.0.100.0";

		// Token: 0x040194F4 RID: 103668
		internal const string SupportsMaxTimeLastWrittenCheck = "16.0.101.0";

		// Token: 0x040194F5 RID: 103669
		internal const string SupportsBumpETagOnUndirty = "16.0.102.0";

		// Token: 0x040194F6 RID: 103670
		internal const string SupportsAddEventUrlUse = "16.0.103.0";

		// Token: 0x040194F7 RID: 103671
		internal const string SupportsGetOwnerAsBinary = "16.0.104.0";

		// Token: 0x040194F8 RID: 103672
		internal const string SupportsEnumLevelsMaxTimeLastWrittenCheck = "16.0.105.0";

		// Token: 0x040194F9 RID: 103673
		internal const string SupportsPagedGroupQueries = "16.0.106.0";

		// Token: 0x040194FA RID: 103674
		internal const string SupportsReturningActualChangeNumber = "16.0.107.0";

		// Token: 0x040194FB RID: 103675
		internal const string SupportsDeleteRecycleBinItemV2 = "16.0.108.0";

		// Token: 0x040194FC RID: 103676
		internal const string SupportsProcessStorageMetricsChangesV3 = "16.0.109.0";

		// Token: 0x040194FD RID: 103677
		internal const string Supports2SecondWnsCoalescePeriod = "16.0.110.0";

		// Token: 0x040194FE RID: 103678
		internal const string SupportsFeatureToActivateAsync = "16.0.111.0";

		// Token: 0x040194FF RID: 103679
		internal const string SupportsGetWorkItemForType = "16.0.112.0";

		// Token: 0x04019500 RID: 103680
		internal const string SupportsfnRecycleBinListFn = "16.0.113.0";

		// Token: 0x04019501 RID: 103681
		internal const string SupportsSettingHashOnUndirty = "16.0.114.0";

		// Token: 0x04019502 RID: 103682
		internal const string SupportsNoExecuteColumn = "16.0.115.0";

		// Token: 0x04019503 RID: 103683
		internal const string SupportsRecalculateThickets = "16.0.116.0";

		// Token: 0x04019504 RID: 103684
		internal const string SupportsFixSortBehavior = "16.0.117.0";

		// Token: 0x04019505 RID: 103685
		internal const string SupportsHierarchyViewThrottling = "16.0.118.0";

		// Token: 0x04019506 RID: 103686
		internal const string SupportsGetFutureDatedRunnableWorkItems = "16.0.119.0";

		// Token: 0x04019507 RID: 103687
		internal const string SupportsListBaseTypeForFilesScope = "16.0.120.0";

		// Token: 0x04019508 RID: 103688
		internal const string SupportsSiteSubscriptionItems = "16.0.121.0";

		// Token: 0x04019509 RID: 103689
		internal const string SupportsGetSiteInfoRootWebLanguageAndProvisionConfig = "16.0.122.0";

		// Token: 0x0401950A RID: 103690
		internal const string SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask = "16.0.123.0";

		// Token: 0x0401950B RID: 103691
		internal const string SupportsGetTopLanguagesForSiteMasterCreation = "16.0.124.0";

		// Token: 0x0401950C RID: 103692
		internal const string SupportsThemingInSPWebInfo = "16.0.125.0";

		// Token: 0x0401950D RID: 103693
		internal const string SupportsAppWebCloudDns = "16.0.126.0";

		// Token: 0x0401950E RID: 103694
		internal const string SupportsPrimeForComplianceTag = "16.0.127.0";

		// Token: 0x0401950F RID: 103695
		internal const string SupportsGetNumberOfChangedSites = "16.0.128.0";

		// Token: 0x04019510 RID: 103696
		internal const string SupportsDocVersionBSN = "16.0.129.0";

		// Token: 0x04019511 RID: 103697
		internal const string SupportsItemScopeOptimization = "16.0.130.0";

		// Token: 0x04019512 RID: 103698
		internal const string SupportsAvoidTableScanOfScheduledWorkItems = "16.0.131.0";

		// Token: 0x04019513 RID: 103699
		internal const string SupportsResetComplianceFlags = "16.0.132.0";

		// Token: 0x04019514 RID: 103700
		internal const string SupportsAllowDenyList = "16.0.133.0";

		// Token: 0x04019515 RID: 103701
		internal const string SupportsProcessingIdParamForAddAndGetRunnableWorkItems = "16.0.134.0";

		// Token: 0x04019516 RID: 103702
		internal const string SupportsLogChangeExWithLogACL = "16.0.135.0";

		// Token: 0x04019517 RID: 103703
		internal const string SupportsGetWnsCount = "16.0.136.0";

		// Token: 0x04019518 RID: 103704
		internal const string SupportsPermsNotificationsPart1 = "16.0.137.0";

		// Token: 0x04019519 RID: 103705
		internal const string SupportsSiteGroupIdAndClassification = "16.0.138.0";

		// Token: 0x0401951A RID: 103706
		internal const string SupportsGetSiteInfoSiteUrls = "16.0.139.0";

		// Token: 0x0401951B RID: 103707
		internal const string SupportsMigrationClaimsTitleUpdate = "16.0.140.0";

		// Token: 0x0401951C RID: 103708
		internal const string SupportsSyncPermissionChanges = "16.0.141.0";

		// Token: 0x0401951D RID: 103709
		internal const string SupportsQueryingByProvisionConfigId = "16.0.142.0";

		// Token: 0x0401951E RID: 103710
		internal const string SupportsProcessStorageMetricsChangesV4 = "16.0.143.0";

		// Token: 0x0401951F RID: 103711
		internal const string SupportsManagingRecyclebinItemsSecurityTrim = "16.0.144.0";

		// Token: 0x04019520 RID: 103712
		internal const string SupportsDatabaseAppWebDomainNames = "16.0.145.0";

		// Token: 0x04019521 RID: 103713
		internal const string SupportsExcludePathFilterInGetSiteInfo = "16.0.146.0";

		// Token: 0x04019522 RID: 103714
		internal const string SupportsGetGroupId = "16.0.147.0";

		// Token: 0x04019523 RID: 103715
		internal const string SupportsIsPrincipalAssignedToRole = "16.0.148.0";

		// Token: 0x04019524 RID: 103716
		internal const string SupportsSyncPermissionRoleChanges = "16.0.149.0";

		// Token: 0x04019525 RID: 103717
		internal const string SupportsUpdateDatabaseDefaultOptions = "16.0.150.0";

		// Token: 0x04019526 RID: 103718
		internal const string SupportsAllListAuxUserModified = "16.0.151.0";

		// Token: 0x04019527 RID: 103719
		internal const string SupportsIsProjectEnabled = "16.0.152.0";

		// Token: 0x04019528 RID: 103720
		internal const string SupportsSyncOptimizedGetChanges = "16.0.153.0";

		// Token: 0x04019529 RID: 103721
		internal const string SupportsDocsDeletedCount = "16.0.154.0";

		// Token: 0x0401952A RID: 103722
		internal const string SupportsDocsRestoredCount = "16.0.155.0";

		// Token: 0x0401952B RID: 103723
		internal const string SupportsEventModifiedById = "16.0.156.0";

		// Token: 0x0401952C RID: 103724
		internal const string SupportsDeleteSiteCoreAsyncTimeout = "16.0.157.0";

		// Token: 0x0401952D RID: 103725
		internal const string SupportsSubscriptionIdDB = "16.0.158.0";

		// Token: 0x0401952E RID: 103726
		internal const string SupportsUpdateListSettingNotification = "16.0.159.0";

		// Token: 0x0401952F RID: 103727
		internal const string SupportsOrphanCleanup = "16.0.160.0";

		// Token: 0x04019530 RID: 103728
		internal const string SupportsActivities = "16.0.161.0";

		// Token: 0x04019531 RID: 103729
		internal const string SupportsSiteAdminUpdateOnUserInfoMigration = "16.0.162.0";

		// Token: 0x04019532 RID: 103730
		internal const string SupportsGetSitePropertiesChanged = "16.0.163.0";

		// Token: 0x04019533 RID: 103731
		internal const string SupportsAllDocsAccessControlFlags = "16.0.164.0";

		// Token: 0x04019534 RID: 103732
		internal const string SupportsWebsToParentWebs = "16.0.165.0";

		// Token: 0x04019535 RID: 103733
		internal const string Supports400CharFileNames = "16.0.166.0";

		// Token: 0x04019536 RID: 103734
		internal const string SupportsRootWebIdInGetSitesFromSIDs = "16.0.167.0";

		// Token: 0x04019537 RID: 103735
		internal const string SupportsGetSidMapping = "16.0.168.0";

		// Token: 0x04019538 RID: 103736
		internal const string SupportsUpdateSiteHostHeader = "16.0.169.0";

		// Token: 0x04019539 RID: 103737
		internal const string SupportsListSchemaVersion = "16.0.170.0";

		// Token: 0x0401953A RID: 103738
		internal const string SupportsHttpGetListFlags2 = "16.0.171.0";

		// Token: 0x0401953B RID: 103739
		internal const string SupportsOutputNewActivity = "16.0.172.0";

		// Token: 0x0401953C RID: 103740
		internal const string SupportsAuditRecycleBinDelete = "16.0.173.0";

		// Token: 0x0401953D RID: 103741
		internal const string SupportsReplaceSiteSubscriptionId = "16.0.174.0";

		// Token: 0x0401953E RID: 103742
		internal const string SupportsLogActivityWrapper = "16.0.175.0";

		// Token: 0x0401953F RID: 103743
		internal const string SupportsAlertsBulkDelete = "16.0.176.0";

		// Token: 0x04019540 RID: 103744
		internal const string SupportsSyncOptimizedGetParents = "16.0.177.0";

		// Token: 0x04019541 RID: 103745
		internal const string SupportsBlockEditComplianceFlags = "16.0.178.0";

		// Token: 0x04019542 RID: 103746
		internal const string SupportsUseContentDBToFetchSiteSubscription = "16.0.179.0";

		// Token: 0x04019543 RID: 103747
		internal const string SupportsActivitiesUserInfoFields = "16.0.180.0";

		// Token: 0x04019544 RID: 103748
		internal const string SupportsUseContentDBToFetchSiteNames = "16.0.181.0";

		// Token: 0x04019545 RID: 103749
		internal const string SupportsUseContentDBToFetchSiteIdsForSiteSubscription = "16.0.182.0";

		// Token: 0x04019546 RID: 103750
		internal const string SupportsLimitedPermsCleanup = "16.0.183.0";

		// Token: 0x04019547 RID: 103751
		internal const string SupportsDontCopyLimitedPerms = "16.0.184.0";

		// Token: 0x04019548 RID: 103752
		internal const string SupportsNavStruct400CharCompatible = "16.0.185.0";

		// Token: 0x04019549 RID: 103753
		internal const string SupportsWebDesignPackageId = "16.0.186.0";

		// Token: 0x0401954A RID: 103754
		internal const string SupportsListTemplateTypeColumnInNavNodesTable = "16.0.187.0";

		// Token: 0x0401954B RID: 103755
		internal const string SupportsGetRoleDefWebId = "16.0.188.0";

		// Token: 0x0401954C RID: 103756
		internal const string SupportsClaimMapWriteVersionEnforcement = "16.0.189.0";

		// Token: 0x0401954D RID: 103757
		internal const string SupportsLimitedPermsCleanup2 = "16.0.190.0";

		// Token: 0x0401954E RID: 103758
		internal const string SupportsSiteRedirect = "16.0.191.0";

		// Token: 0x0401954F RID: 103759
		internal const string SupportsScopeChangeFlag = "16.0.192.0";

		// Token: 0x04019550 RID: 103760
		internal const string SupportsSyncFileCopy = "16.0.193.0";

		// Token: 0x04019551 RID: 103761
		internal const string SupportsReinheritGateKeeper = "16.0.194.0";

		// Token: 0x04019552 RID: 103762
		internal const string SupportsGetItemsWithUniquePermissionsPaged = "16.0.195.0";

		// Token: 0x04019553 RID: 103763
		internal const string SupportsUniquePayloadIdParamForAddAndGetRunnableWorkItems = "16.0.196.0";

		// Token: 0x04019554 RID: 103764
		internal const string SupportsMigrationIdentityMappingEmail = "16.0.197.0";

		// Token: 0x04019555 RID: 103765
		internal const string SupportsAddClaimIdsFromCache = "16.0.198.0";

		// Token: 0x04019556 RID: 103766
		internal const string SupportsManagingRecyclebinItemsSecurityTrimV2 = "16.0.199.0";

		// Token: 0x04019557 RID: 103767
		internal const string SupportsLimitedPermsCleanup3 = "16.0.200.0";

		// Token: 0x04019558 RID: 103768
		internal const string SupportsGetSubscriptionIdInFilePostProcessing = "16.0.201.0";

		// Token: 0x04019559 RID: 103769
		internal const string SupportsDirectWriteWithLocator = "16.0.202.0";

		// Token: 0x0401955A RID: 103770
		internal const string SupportsTenantKeyId = "16.0.203.0";

		// Token: 0x0401955B RID: 103771
		internal const string SupportsComplianceAttribute = "16.0.204.0";

		// Token: 0x0401955C RID: 103772
		internal const string AddTVPForSiteKeyUpdate = "16.0.205.0";

		// Token: 0x0401955D RID: 103773
		internal const string SupportsBSNAllocatorsTable = "16.0.206.0";

		// Token: 0x0401955E RID: 103774
		internal const string SupportsNavigationIDInActivities = "16.0.207.0";

		// Token: 0x0401955F RID: 103775
		internal const string SupportsProjectServerStatsUpdate = "16.0.208.0";

		// Token: 0x04019560 RID: 103776
		internal const string SupportsBYOKLocatorSearchSproc = "16.0.209.0";

		// Token: 0x04019561 RID: 103777
		internal const string SupportsIgnoreFilePostProcessingFlag = "16.0.210.0";

		// Token: 0x04019562 RID: 103778
		internal const string SupportsSiteClassification = "16.0.211.0";

		// Token: 0x04019563 RID: 103779
		internal const string SupportsManagingRecyclebinItemsSecurityTrimV3 = "16.0.212.0";

		// Token: 0x04019564 RID: 103780
		internal const string SupportsMigrationCopyJobNewSproc = "16.0.213.0";

		// Token: 0x04019565 RID: 103781
		internal const string SupportsSiteOwnerEmail = "16.0.214.0";

		// Token: 0x04019566 RID: 103782
		internal const string SupportsSiteSession = "16.0.215.0";

		// Token: 0x04019567 RID: 103783
		internal const string SupportsAbsDrainValidation = "16.0.216.0";

		// Token: 0x04019568 RID: 103784
		internal const string SupportsAsyncSMUpdate = "16.0.217.0";

		// Token: 0x04019569 RID: 103785
		internal const string SupportsQuerySelectedExportUsers = "16.0.218.0";

		// Token: 0x0401956A RID: 103786
		internal const string SupportsLastBitsCommitV2 = "16.0.219.0";

		// Token: 0x0401956B RID: 103787
		internal const string SupportsAsyncSiteDeleteFromGrid = "16.0.220.0";

		// Token: 0x0401956C RID: 103788
		internal const string SupportsActivitiesPeople = "16.0.221.0";

		// Token: 0x0401956D RID: 103789
		internal const string SupportsDeleteAllSitesButV3 = "16.0.222.0";

		// Token: 0x0401956E RID: 103790
		internal const string SupportsWebFlags2 = "16.0.223.0";

		// Token: 0x0401956F RID: 103791
		internal const string SupportsSiteDepartmentId = "16.0.224.0";

		// Token: 0x04019570 RID: 103792
		internal const string SupportsRestoreWnsNotifications = "16.0.225.0";

		// Token: 0x04019571 RID: 103793
		internal const string HighVolumeWriteSiteSprocs = "16.0.226.0";

		// Token: 0x04019572 RID: 103794
		internal const string SupportsEmitListItemsInGroupCrawl = "16.0.227.0";

		// Token: 0x04019573 RID: 103795
		internal const string SupportsNeedsAuthorRestriction = "16.0.228.0";

		// Token: 0x04019574 RID: 103796
		internal const string SupportsPreviewAlloc = "16.0.229.0";

		// Token: 0x04019575 RID: 103797
		internal const string SupportsUpdateVirusInfoWns = "16.0.230.0";

		// Token: 0x04019576 RID: 103798
		internal const string SupportsMovedSites = "16.0.231.0";

		// Token: 0x04019577 RID: 103799
		internal const string SupportsGetListItemAndReserveIdV2Sproc = "16.0.232.0";

		// Token: 0x04019578 RID: 103800
		internal const string SupportsAclCache = "16.0.233.0";

		// Token: 0x04019579 RID: 103801
		internal const string HighVolumeWriteSiteSprocs2 = "16.0.234.0";

		// Token: 0x0401957A RID: 103802
		internal const string SupportsManagingRecyclebinItemsSecurityTrimV4 = "16.0.235.0";

		// Token: 0x0401957B RID: 103803
		internal const string SupportsOutputActivitiesProperties = "16.0.236.0";

		// Token: 0x0401957C RID: 103804
		internal const string SupportsSiteDeleteBatchExtraCols = "16.0.237.0";

		// Token: 0x0401957D RID: 103805
		internal const string SupportsDeadAbsBlobs = "16.0.238.0";

		// Token: 0x0401957E RID: 103806
		internal const string SupportsSetSitesHVFlag = "16.0.239.0";

		// Token: 0x0401957F RID: 103807
		internal const string SupportsUpdateFieldsRequestGuid = "16.0.240.0";

		// Token: 0x04019580 RID: 103808
		internal const string SupportsMigrateUserChangeLog = "16.0.241.0";

		// Token: 0x04019581 RID: 103809
		internal const string SupportsSPDocumentLibraryRestore = "16.0.242.0";

		// Token: 0x04019582 RID: 103810
		internal const string SupportsNavNodeListTemplateTypeUpgrade = "16.0.243.0";

		// Token: 0x04019583 RID: 103811
		internal const string SupportsGetListItemAndReserveIdV2WantFlags = "16.0.244.0";

		// Token: 0x04019584 RID: 103812
		internal const string SupportsSecurityRequestGuids = "16.0.245.0";

		// Token: 0x04019585 RID: 103813
		internal const string SupportsComments = "16.0.246.0";

		// Token: 0x04019586 RID: 103814
		internal const string SupportsExportListItemETagVersion = "16.0.247.0";

		// Token: 0x04019587 RID: 103815
		internal const string SupportsSiteSessionsLimit = "16.0.248.0";

		// Token: 0x04019588 RID: 103816
		internal const string SupportsSiteKeyEnabled = "16.0.249.0";

		// Token: 0x04019589 RID: 103817
		internal const string SupportsSetHVSitesStartEndTime = "16.0.250.0";

		// Token: 0x0401958A RID: 103818
		internal const string SupportsEnumLevelVirusScanKillSwitch = "16.0.251.0";

		// Token: 0x0401958B RID: 103819
		internal const string SupportsOrphanCleanup2 = "16.0.252.0";

		// Token: 0x0401958C RID: 103820
		internal const string SupportsItemsWithParentIdsInGroupCrawl = "16.0.253.0";

		// Token: 0x0401958D RID: 103821
		internal const string SupportsAbsLocatorIdToSitesForSiteKeyLocator = "16.0.254.0";

		// Token: 0x0401958E RID: 103822
		internal const string SupportsActionTimeInAddDocUserAction = "16.0.255.0";

		// Token: 0x0401958F RID: 103823
		internal const string SupportsNewSiteKeyLocatorSprocs = "16.0.256.0";

		// Token: 0x04019590 RID: 103824
		internal const string SupportsPartitionInDeadAbsBlobs = "16.0.257.0";

		// Token: 0x04019591 RID: 103825
		internal const string SupportsGetNonEmptyListsWithTemplate = "16.0.258.0";

		// Token: 0x04019592 RID: 103826
		internal const string SupportsGetItemIdsForUniqueIds = "16.0.259.0";

		// Token: 0x04019593 RID: 103827
		internal const string SupportsGetListsWithFlags = "16.0.260.0";

		// Token: 0x04019594 RID: 103828
		internal const string SupportsUpdateDocstreamRowsForCompression = "16.0.261.0";

		// Token: 0x04019595 RID: 103829
		internal const string SupportsHotfixContentDeplIncrNav = "16.0.262.0";

		// Token: 0x04019596 RID: 103830
		internal const string SupportsGetListItemCount = "16.0.263.0";

		// Token: 0x04019597 RID: 103831
		internal const string SupportsQueryActivities = "16.0.264.0";

		// Token: 0x04019598 RID: 103832
		internal const string SupportsCopyUrlKillSwitch = "16.0.265.0";

		// Token: 0x04019599 RID: 103833
		internal const string SupportsBulkOperationDetectionSprocs = "16.0.266.0";

		// Token: 0x0401959A RID: 103834
		internal const string SupportsSubscriptionModificationFlags = "16.0.267.0";

		// Token: 0x0401959B RID: 103835
		internal const string SupportGetFileExtendedActivities = "16.0.268.0";

		// Token: 0x0401959C RID: 103836
		internal const string SupportsAddWorkItemFlags = "16.0.269.0";

		// Token: 0x0401959D RID: 103837
		internal const string SupportsSiteSessionsMerge = "16.0.270.0";

		// Token: 0x0401959E RID: 103838
		internal const string SupportsUpdateInDocUserAction = "16.0.271.0";

		// Token: 0x0401959F RID: 103839
		internal const string SupportsUpdateListContentTypesFlags = "16.0.272.0";

		// Token: 0x040195A0 RID: 103840
		internal const string SupportsAVMaxFileSize = "16.0.273.0";

		// Token: 0x040195A1 RID: 103841
		internal const string SupportsCommentsImportExport = "16.0.274.0";

		// Token: 0x040195A2 RID: 103842
		internal const string SupportsAddOrphanDeletedAbsBlobs = "16.0.276.0";

		// Token: 0x040195A3 RID: 103843
		internal const string SupportsActivitiesImportExport = "16.0.277.0";

		// Token: 0x040195A4 RID: 103844
		internal const string SupportsExtendedPropertiesForDeletedItems = "16.0.278.0";

		// Token: 0x040195A5 RID: 103845
		internal const string SupportsPutWebPropOpt = "16.0.279.0";

		// Token: 0x040195A6 RID: 103846
		internal const string SupportsDropWorkItemByItemGuid = "16.0.280.0";

		// Token: 0x040195A7 RID: 103847
		internal const string SupportsStatsUpdateForContent = "16.0.281.0";

		// Token: 0x040195A8 RID: 103848
		internal const string SupportsAttributionForMultiAuthEditActivity = "16.0.282.0";

		// Token: 0x040195A9 RID: 103849
		internal const string SupportsDeferDiskUsageUpdateInWorkflowCleanup = "16.0.283.0";

		// Token: 0x040195AA RID: 103850
		internal const string SupportsAVLargeFileSize = "16.0.284.0";

		// Token: 0x040195AB RID: 103851
		internal const string SupportsScanLimitActivities = "16.0.285.0";

		// Token: 0x040195AC RID: 103852
		internal const string SupportsStatefulMalwareAudit = "16.0.286.0";

		// Token: 0x040195AD RID: 103853
		internal const string SupportsCoauthPartition = "16.0.287.0";

		// Token: 0x040195AE RID: 103854
		internal const string SupportsGetSiteMembersIncludingDeletedByLogin = "16.0.288.0";

		// Token: 0x040195AF RID: 103855
		internal const string SupportsSiteSharingProperties = "16.0.289.0";

		// Token: 0x040195B0 RID: 103856
		internal const string SupportsGetObjectsWithUniquePermissionsPaged = "16.0.290.0";

		// Token: 0x040195B1 RID: 103857
		internal const string SupportsFilteringDocsForCompressionByMinSize = "16.0.291.0";

		// Token: 0x040195B2 RID: 103858
		internal const string SupportsProgIdOutput = "16.0.292.0";

		// Token: 0x040195B3 RID: 103859
		internal const string SupportsGetSecureUrlForDocId = "16.0.293.0";

		// Token: 0x040195B4 RID: 103860
		internal const string SupportsSecChangeToInheritedWeb = "16.0.294.0";

		// Token: 0x040195B5 RID: 103861
		internal const string SupportsDontDropAllInWorkflowCleanup = "16.0.294.1";

		// Token: 0x040195B6 RID: 103862
		private static object s_Lock = new object();

		// Token: 0x040195B7 RID: 103863
		private static XPathDocument s_SqlXml = null;
	}
}
