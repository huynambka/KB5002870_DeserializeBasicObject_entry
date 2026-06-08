using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034AC RID: 13484
	[Serializable]
	internal class SPSqlSchema : SqlSchema
	{
		// Token: 0x0601F6F6 RID: 128758 RVA: 0x00ACFC82 File Offset: 0x00ACDE82
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return copyType == SqlPartitionType.SiteId;
		}

		// Token: 0x1700A20A RID: 41482
		// (get) Token: 0x0601F6F7 RID: 128759 RVA: 0x00ACFC88 File Offset: 0x00ACDE88
		public static SPSqlSchema Schema15
		{
			get
			{
				return SPSqlSchema.s_schema15;
			}
		}

		// Token: 0x1700A20B RID: 41483
		// (get) Token: 0x0601F6F8 RID: 128760 RVA: 0x00ACFC8F File Offset: 0x00ACDE8F
		public static SPSqlSchema SchemaUpgraded
		{
			get
			{
				return SPSqlSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x1700A20C RID: 41484
		// (get) Token: 0x0601F6F9 RID: 128761 RVA: 0x00ACFC96 File Offset: 0x00ACDE96
		public static SPSqlSchema SchemaLatest
		{
			get
			{
				return SPSqlSchema.s_schemaLatest;
			}
		}

		// Token: 0x1700A20D RID: 41485
		// (get) Token: 0x0601F6FA RID: 128762 RVA: 0x00ACFC9D File Offset: 0x00ACDE9D
		internal override bool SynchronizeCopy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601F6FB RID: 128763 RVA: 0x00ACFCA0 File Offset: 0x00ACDEA0
		internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ColumnCollection cols, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, cols, args);
		}

		// Token: 0x0601F6FC RID: 128764 RVA: 0x00ACFCB0 File Offset: 0x00ACDEB0
		internal override void AddTVF(string tvfName, Index idx, ColumnCollection cols, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, cols, args);
		}

		// Token: 0x0601F6FD RID: 128765 RVA: 0x00ACFCC0 File Offset: 0x00ACDEC0
		internal static SPSqlSchema GetSchemaForVersion(Version ver, SPSqlSchema schema = null, TextWriter tw = null)
		{
			if (schema == null)
			{
				schema = (SPSqlSchema)SPSqlSchema.Schema15.Copy();
			}
			if (ver >= new Version("16.0.2.0"))
			{
				SPSqlSchemaUpgradeActions.AddDenyPermMaskTenantSyncColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.3.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.3.1"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionIdNotNull().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.4.0"))
			{
				SPSqlSchemaUpgradeActions.AddDocsHash().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.5.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheExTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.6.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheCols().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.7.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteMastersTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.10.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_AllDocs_ALL().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddTVF_AllDocVersions_ALL().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.UpdateTVF_DocsToStreams_SiteDocHistVerLvlPart().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.11.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_AllLinks_Site().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.12.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_AllWebParts_SiteIsCur().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.14.0"))
			{
				SPSqlSchemaUpgradeActions.AddDateRowAddedCol().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.15.0"))
			{
				SPSqlSchemaUpgradeActions.AddPriorityColumnToSiteUpgradeSessions().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.16.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_AllSites_All().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.21.0"))
			{
				SPSqlSchemaUpgradeActions.ADDTVF_AllDocs_ParentIdPaged().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.ADDTVF_AllDocVersions_PKPaged().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.ADDTVF_DocVersions_SiteDocVerGT().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.ADDTVF_Docs_PIdGTDocId().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGEQ().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.22.0"))
			{
				SPSqlSchemaUpgradeActions.AddLastAccessedDateStorageStateCols().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.27.0"))
			{
				SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddColumn().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddIndex().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddTVF_DocStreams_SiteIdABSId().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddDeletedABSBlobTable().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddDocStreamsContentTVP().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.29.0"))
			{
				SPSqlSchemaUpgradeActions.AddUserIdColumnToSiteUpgradeSessions().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.30.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGT().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.31.0"))
			{
				SPSqlSchemaUpgradeActions.AddDenyPermMaskGroupIdColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.34.0"))
			{
				SPSqlSchemaUpgradeActions.ChangeDocsETagVersion().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.ChangeDocsEffectiveVersion().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.38.0"))
			{
				SPSqlSchemaUpgradeActions.AddSubSettingsCacheColumnsToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.41.0"))
			{
				SPSqlSchemaUpgradeActions.ADDTVFDocsIdGT().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.42.0"))
			{
				SPSqlSchemaUpgradeActions.AddTwoStringColumnsTVP().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.43.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnTypeLEQDate().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.45.0"))
			{
				SPSqlSchemaUpgradeActions.AddDynamicClaimCacheToUserInfo().UpdateSchemaNoDuplicate(schema, tw);
			}
			if (ver >= new Version("16.0.46.0"))
			{
				SPSqlSchemaUpgradeActions.AddSizeColumnToDeletedABSBlob().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.47.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVFDSPagedForDrain().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.48.0"))
			{
				SPSqlSchemaUpgradeActions.AddFlags2ToAllLists().UpdateSchemaNoDuplicate(schema, tw);
			}
			if (ver >= new Version("16.0.50.0"))
			{
				SPSqlSchemaUpgradeActions.AddDocVersionEventsTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.52.0"))
			{
				SPSqlSchemaUpgradeActions.AddDocVersionsSizeWrite().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddDocsSizeWrite().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.54.0"))
			{
				SPSqlSchemaUpgradeActions.WidenAllDocsLeafName256().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.55.0"))
			{
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName256().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.56.0"))
			{
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName256().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.57.0"))
			{
				SPSqlSchemaUpgradeActions.WidenAllLinksTargetLeafName256().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.58.0"))
			{
				SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName256().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.59.0"))
			{
				SPSqlSchemaUpgradeActions.AddLinkData256LeafTVP().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.60.0"))
			{
				SPSqlSchemaUpgradeActions.AddLastItemModified256LeafTVP().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.61.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_AllWebs_SiteIdPaged().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.62.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_WebsPlus_WebId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.63.0"))
			{
				SPSqlSchemaUpgradeActions.AddNextBSNAllocated().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.64.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllDocsRestrictedColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.65.0"))
			{
				SPSqlSchemaUpgradeActions.AddDirectWriteToAzureStreamData().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.66.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllSitesFlags2Column().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.67.0"))
			{
				SPSqlSchemaUpgradeActions.AddDocStreamsAddNonDrainedIndex().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.68.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_DocStreams_NotDrainedCIForDrain().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.69.0"))
			{
				SPSqlSchemaUpgradeActions.AddDeferredPermUpdatesTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.70.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllSitesAadPassThroughPolicyIdColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.71.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheCols2().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.72.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheExCols().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.73.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteDeletionDeferSiteDeleteEventCol().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.74.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_GT_SiteIdDocId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.75.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_SiteIdGTDocIdNull().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.76.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_EventCache_ListGEQIdLTId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.77.0"))
			{
				SPSqlSchemaUpgradeActions.AddOriginatorIdColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.78.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateRecycleBin3TVFs().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.79.0"))
			{
				SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(false).UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.80.0"))
			{
				SPSqlSchemaUpgradeActions.AddNewStorageMetricsColumns().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.81.0"))
			{
				SPSqlSchemaUpgradeActions.AddImmedSubsListWnsChannelIndex().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.82.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventUrlUse().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.83.0"))
			{
				SPSqlSchemaUpgradeActions.AddGroupsPagingTVFs().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.84.0"))
			{
				SPSqlSchemaUpgradeActions.AddListDataCorruptionCheckerLockHints().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.85.0"))
			{
				SPSqlSchemaUpgradeActions.AddFeatureLockTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.86.0"))
			{
				SPSqlSchemaUpgradeActions.AddFeaturesToActivateAsyncColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.87.0"))
			{
				SPSqlSchemaUpgradeActions.AddFeatureActivationQueueTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.88.0"))
			{
				SPSqlSchemaUpgradeActions.AddSubscriptionSettingsCacheTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.89.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVF_EventCache_SiteGEQIdLTId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.93.0"))
			{
				SPSqlSchemaUpgradeActions.AddComplianceTagColumns().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddComplianceTagIndexes().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddComplianceTagForRemoveTVF().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddSiteComplianceTagTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.94.0"))
			{
				SPSqlSchemaUpgradeActions.AddLastWnsMessageSentTimeColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.95.0"))
			{
				SPSqlSchemaUpgradeActions.AddABSLoctorIdToTables().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.96.0"))
			{
				SPSqlSchemaUpgradeActions.AddABSLocatorIdToTVFandIndex().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.97.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteRefreshTimestampColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.98.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.99.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllSitesAllowDenyListColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.100.0"))
			{
				SPSqlSchemaUpgradeActions.AddLockHintsForWns().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.101.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllSitesGroupIdAndClassificationColumns().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.103.0"))
			{
				SPSqlSchemaUpgradeActions.AddLockHintsForProcessStorageMetricsChangesV4().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.104.0"))
			{
				SPSqlSchemaUpgradeActions.AddLastPropertiesChangeColumnAndIndexToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.105.0"))
			{
				SPSqlSchemaUpgradeActions.AddUserModifiedColumnToAllListsAux().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.106.0"))
			{
				SPSqlSchemaUpgradeActions.CreateTvpForPreBlobDrain().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.107.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheModifiedByIdColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.108.0"))
			{
				SPSqlSchemaUpgradeActions.AddAbsSiteKeyConfigLocatorToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.109.0"))
			{
				SPSqlSchemaUpgradeActions.AddActivitiesTables().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.110.0"))
			{
				SPSqlSchemaUpgradeActions.AddAllDocsAccessControlFlagsColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.111.0"))
			{
				SPSqlSchemaUpgradeActions.CreateWebArrayTvpForAllWebs().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.112.0"))
			{
				SPSqlSchemaUpgradeActions.WidenDatabaseInformationName260().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddLastItemModified400TVP().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddLinkData400TVP().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenActivitiesItemFullUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllDocsDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllDocsLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllDocsParentLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllDocsWelcomePageUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllLinksTargetDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllLinksTargetLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllUserDataCopySource400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsAlternateCSSUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsAlternateHeaderUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsCustomJSUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsCustomMasterUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsCustomizedCss400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsMasterUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAllWebsSiteLogoUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenAuditDataDocLocation400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenContentTypesResourceDir400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenDepsDepDesc400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenDepsFullUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenEventCacheItemFullUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenEventReceiversDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenEventReceiversLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenImmedSubscriptionsListUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenNavNodesUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenPermsScopeUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenRecycleBinDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenRecycleBinListDirName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenRecycleBinTitle400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenSchedSubscriptionsListUrl400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenSiteUpgradeSessionsLogFileLocation400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenSolutionsName400().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.WidenWelcomeNamesLeafName400().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.113.0"))
			{
				SPSqlSchemaUpgradeActions.AddSidMappingTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.114.0"))
			{
				SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.115.0"))
			{
				SPSqlSchemaUpgradeActions.AddWebDesignPackageId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.116.0"))
			{
				SPSqlSchemaUpgradeActions.AddListTemplateTypeToNavNodes().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.117.0"))
			{
				SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup2().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.118.0"))
			{
				SPSqlSchemaUpgradeActions.AddRedirectUrlColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.119.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVFPermsUniquePermissionsPaged().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.120.0"))
			{
				SPSqlSchemaUpgradeActions.AddUniquePayloadIdColumnAndIndexToScheduledWorkItems().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.121.0"))
			{
				SPSqlSchemaUpgradeActions.AddNavigationIdColumn().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.122.0"))
			{
				SPSqlSchemaUpgradeActions.AddDirectWriteAbsWithLocator().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.123.0"))
			{
				SPSqlSchemaUpgradeActions.AddTenantKeyIdColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.124.0"))
			{
				SPSqlSchemaUpgradeActions.AddComplianceAttributeColumnToAllSites().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.125.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVPForSiteKeyUpdate().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.126.0"))
			{
				SPSqlSchemaUpgradeActions.AddBSNAllocatorsTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.127.0"))
			{
				SPSqlSchemaUpgradeActions.WidenActivitiesText0Column().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.128.0"))
			{
				SPSqlSchemaUpgradeActions.AddUrlColumnToActivities().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.129.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteSessionsTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.130.0"))
			{
				SPSqlSchemaUpgradeActions.AddAbsStreamDataWithValidation().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.131.0"))
			{
				SPSqlSchemaUpgradeActions.AddActivitiesPeopleTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.132.0"))
			{
				SPSqlSchemaUpgradeActions.AddWebFlags2().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.133.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteDepartmentId().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.134.0"))
			{
				SPSqlSchemaUpgradeActions.AddMovedSitesTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.135.0"))
			{
				SPSqlSchemaUpgradeActions.AddAclCacheTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.136.0"))
			{
				SPSqlSchemaUpgradeActions.AddDeadAbsBlobsTable().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.137.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateTVF_DocStreams_All().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.138.0"))
			{
				SPSqlSchemaUpgradeActions.AddEventCacheInt2Column().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.139.0"))
			{
				SPSqlSchemaUpgradeActions.AddCommentsTableAndDependencies().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.140.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteSessionsLimits().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.141.0"))
			{
				SPSqlSchemaUpgradeActions.AddAbsLocatorIdToSitesForSiteKeyLocator().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.142.0"))
			{
				SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagColumns().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagIndex().UpdateSchema(schema, tw);
				SPSqlSchemaUpgradeActions.AddTVF_SiteComplianceTag_TagUpdated().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.143.0"))
			{
				SPSqlSchemaUpgradeActions.AddDocStreamsContentTVPForCompression().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.144.0"))
			{
				SPSqlSchemaUpgradeActions.AddBlobCompressedSizeToTables().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.145.0"))
			{
				SPSqlSchemaUpgradeActions.QueryActivities().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.146.0"))
			{
				SPSqlSchemaUpgradeActions.AddCopyFileMetadataTVP().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.147.0"))
			{
				SPSqlSchemaUpgradeActions.BulkOperationDetectionSchema().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.148.0"))
			{
				SPSqlSchemaUpgradeActions.SupportFileExtendedActivitiesInDocUserActions().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.149.0"))
			{
				SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidIndex().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.150.0"))
			{
				SPSqlSchemaUpgradeActions.AddTVPDocComments().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.151.0"))
			{
				SPSqlSchemaUpgradeActions.AddSupportForActivitiesImportExport().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.152.0"))
			{
				SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidUserIdIndex().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.153.0"))
			{
				SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(true).UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.154.0"))
			{
				SPSqlSchemaUpgradeActions.UpdateActivitiesTVFsForCoalescing().UpdateSchema(schema, tw);
			}
			if (ver >= new Version("16.0.155.0"))
			{
				SPSqlSchemaUpgradeActions.AddSiteSharingProperties().UpdateSchema(schema, tw);
			}
			return schema;
		}

		// Token: 0x0601F6FE RID: 128766 RVA: 0x00AD0E88 File Offset: 0x00ACF088
		private static SPSqlSchema ApplyUpgradeActions(TextWriter tw)
		{
			SPSqlSchema spsqlSchema = (SPSqlSchema)SPSqlSchema.Schema15.Copy();
			return SPSqlSchema.GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue), spsqlSchema, tw);
		}

		// Token: 0x0601F6FF RID: 128767 RVA: 0x00AD0EBB File Offset: 0x00ACF0BB
		private static SPSqlSchema BuildSchemaUpgraded()
		{
			return SPSqlSchema.ApplyUpgradeActions(null);
		}

		// Token: 0x0601F700 RID: 128768 RVA: 0x00AD0EC4 File Offset: 0x00ACF0C4
		private static SPSqlSchema BuildSchemaLatest()
		{
			SPSqlSchema spsqlSchema = SPSqlSchema.BuildSchemaUpgraded();
			StringBuilder stringBuilder = new StringBuilder();
			spsqlSchema.AddDefaultRoles();
			stringBuilder.Append("\r\n-- Grant DELETE on WebPartLists table\r\nGRANT DELETE ON [dbo].[WebPartLists] TO [SPDataAccess]");
			stringBuilder.Append("\r\n-- Grant UPDATE on Sites view\r\nGRANT UPDATE ON [dbo].[Sites] TO [SPDataAccess]");
			stringBuilder.Append("\r\n-- Grant UPDATE on UserData view\r\nGRANT UPDATE ON [dbo].[UserData] TO [SPDataAccess]");
			stringBuilder.Append("\r\n-- Grant UPDATE on AllUserData table\r\nGRANT UPDATE ON [dbo].[AllUserData] TO [SPDataAccess]");
			stringBuilder.Append("\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = 'DBO'\r\n    AND TABLE_TYPE <> 'View'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        \r\n        -- Grant INSERT and DELETE on NVP tables\r\n        -- Grant INSERT on other tables\r\n        IF (@objname LIKE 'NameValuePair%')\r\n            SET @query = 'GRANT INSERT,DELETE ON [dbo].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n        ELSE\r\n            SET @query = 'GRANT INSERT ON [dbo].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c");
			stringBuilder.Append("\r\n-- Grant create table permission\r\nGRANT CREATE TABLE TO [SPDataAccess]");
			spsqlSchema.Roles["SPDataAccess"].AddPermission(stringBuilder);
			return spsqlSchema;
		}

		// Token: 0x0601F701 RID: 128769 RVA: 0x00AD0F50 File Offset: 0x00ACF150
		private static SPSqlSchema BuildSchema15()
		{
			SPSqlSchema spsqlSchema = new SPSqlSchema(SqlDbType.UniqueIdentifier);
			CustomType customType = spsqlSchema.AddCustomType("tSystemID", SqlDbType.VarBinary, 512);
			CustomType customType2 = spsqlSchema.AddCustomType("tPermMask", SqlDbType.BigInt);
			CustomType customType3 = spsqlSchema.AddCustomType("tContentTypeId", SqlDbType.VarBinary, 512);
			CustomType customType4 = spsqlSchema.AddCustomType("tCompressedString", SqlDbType.VarBinary, -1);
			CustomType customType5 = spsqlSchema.AddCustomType("tCompressedBinary", SqlDbType.VarBinary, -1);
			spsqlSchema.AddTableValuedType("tvpBlobData", new Column[]
			{
				new Column("Data", SqlDbType.VarBinary, -1, true),
				new Column("Offset", SqlDbType.BigInt, true),
				new Column("Length", SqlDbType.BigInt, true)
			});
			spsqlSchema.AddTableValuedType("tvpLinkData", new Column[]
			{
				new Column("LinkNumber", SqlDbType.Int, true),
				new Column("TargetDirName", SqlDbType.NVarChar, 256, true),
				new Column("TargetLeafName", SqlDbType.NVarChar, 128, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("Security", SqlDbType.TinyInt, true),
				new Column("Dynamic", SqlDbType.TinyInt, true),
				new Column("ServerRel", SqlDbType.Bit, true),
				new Column("Search", SqlDbType.NVarChar, -1, true),
				new Column("WebPartId", SqlDbType.UniqueIdentifier, true),
				new Column("FieldId", SqlDbType.UniqueIdentifier, true)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column[]
			{
				new Column("GuidValue", SqlDbType.UniqueIdentifier, false)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfInts", new Column[]
			{
				new Column("IntValue", SqlDbType.Int, true)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfBigInts", new Column[]
			{
				new Column("BigIntValue", SqlDbType.BigInt, true)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfBits", new Column[]
			{
				new Column("BitValue", SqlDbType.Bit, true)
			});
			spsqlSchema.AddTableValuedType("tvpBSNMetadata", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("Partition", SqlDbType.TinyInt, true),
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("StreamId", SqlDbType.BigInt, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("Size", SqlDbType.Int, true)
			});
			spsqlSchema.AddTableValuedType("tvpBSNMetadata2", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("Partition", SqlDbType.TinyInt, true),
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("StreamId", SqlDbType.BigInt, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("Size", SqlDbType.Int, true),
				new Column("Expiration", SqlDbType.DateTime, true)
			});
			spsqlSchema.AddTableValuedType("tvpCopyStreamMetadata2", new Column[]
			{
				new Column("SrcDocId", SqlDbType.UniqueIdentifier, false),
				new Column("SrcHistVersion", SqlDbType.Int, false),
				new Column("SrcLevel", SqlDbType.TinyInt, false),
				new Column("DestDocId", SqlDbType.UniqueIdentifier, false),
				new Column("DestHistVersion", SqlDbType.Int, false),
				new Column("DestLevel", SqlDbType.TinyInt, false)
			});
			spsqlSchema.AddTableValuedType("tvpDeleteTransactionData", new Column[]
			{
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, true)
			});
			spsqlSchema.AddTableValuedType("tvpStreamMetadata2", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("HistVersion", SqlDbType.Int, true),
				new Column("Level", SqlDbType.TinyInt, true)
			});
			spsqlSchema.AddTableValuedType("tvpStreamData", new Column[]
			{
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("Data", SqlDbType.VarBinary, -1, true),
				new Column("Offset", SqlDbType.BigInt, true),
				new Column("Length", SqlDbType.BigInt, true),
				new Column("RbsId", SqlDbType.VarBinary, 64, true)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfStrings", new Column[]
			{
				new Column("StringValue", SqlDbType.NVarChar, -1, true)
			});
			spsqlSchema.AddTableValuedType("tvpLastItemModified", new Column[]
			{
				new Column("ArrayIndex", SqlDbType.Int, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 128, false)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfBinary", new Column[]
			{
				new Column("BinaryValue", SqlDbType.VarBinary, -1, true)
			});
			spsqlSchema.AddTableValuedType("tvpScopeInfo", new Column[]
			{
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, true)
			});
			spsqlSchema.AddTableValuedType("tvpSiteUrls2", new Column[]
			{
				new Column("HostHeader", SqlDbType.NVarChar, 128, false),
				new Column("Scheme", SqlDbType.NVarChar, 5, false),
				new Column("UrlZone", SqlDbType.TinyInt, false),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			Table table = spsqlSchema.AddTable("AllDocs", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 128, false),
				new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
				new Column("ParentId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, true),
				new Column("DoclibRowId", SqlDbType.Int, true),
				new Column("Type", SqlDbType.TinyInt, false),
				new Column("SortBehavior", SqlDbType.TinyInt, false, "V_DOCSTORE_FILE_TYPE"),
				new Column("Size", SqlDbType.Int, true),
				new ComputedColumn("ETagVersion", "\r\n                    CASE\r\n                        WHEN InternalVersion IS NULL\r\n                            THEN NULL\r\n                        ELSE\r\n                            ((InternalVersion + (BumpVersion * LEVEL_MAX)) / LEVEL_MAX)\r\n                    END"),
				new ComputedColumn("EffectiveVersion", "\r\n                    CASE\r\n                        WHEN InternalVersion IS NULL\r\n                            THEN NULL\r\n                        ELSE\r\n                            InternalVersion + (BumpVersion * LEVEL_MAX)\r\n                    END"),
				new Column("InternalVersion", SqlDbType.Int, true),
				new Column("ContentVersion", SqlDbType.Int, false, "0"),
				new Column("NextBSN", SqlDbType.BigInt, true),
				new Column("MetadataNextBSN", SqlDbType.BigInt, true),
				new Column("StreamSchema", SqlDbType.TinyInt, true),
				new ComputedColumn("HasStream", "\r\n                     CASE\r\n                        WHEN \r\n                            Type = V_DOCSTORE_FILE_TYPE AND\r\n                            ((DocFlags & DF_CANHAVESTREAM) = DF_CANHAVESTREAM) AND\r\n                            SetupPath IS NULL OR (SetupPath IS NOT NULL AND\r\n                            ((DocFlags & DF_CONTENTUNGHOSTED) = DF_CONTENTUNGHOSTED))\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END"),
				new Column("BumpVersion", SqlDbType.TinyInt, false, "0", "DF_AllDocs_BumpVer_DefValue"),
				new Column("UIVersion", SqlDbType.Int, false, "MAX_MINORVERSION", "DEFAULT_UIVersion"),
				new ComputedColumn("Dirty", "CASE WHEN BumpVersion <> 0 THEN CAST(1 as bit) ELSE CAST(0 as bit) END"),
				new Column("ListDataDirty", SqlDbType.Bit, false, "0"),
				new Column("DocFlags", SqlDbType.Int, true),
				new Column("ThicketFlag", SqlDbType.Bit, true, "0"),
				new Column("CharSet", SqlDbType.Int, true),
				new Column("ProgId", SqlDbType.NVarChar, 255, true),
				new Column("TimeCreated", SqlDbType.DateTime, false),
				new Column("TimeLastModified", SqlDbType.DateTime, false),
				new Column("NextToLastTimeModified", SqlDbType.DateTime, true),
				new Column("MetaInfoTimeLastModified", SqlDbType.DateTime, true),
				new Column("TimeLastWritten", SqlDbType.DateTime, true),
				new Column("SetupPathVersion", SqlDbType.TinyInt, false, "V_DEFAULT_SETUPPATHVERSION", "setuppathversion_default"),
				new Column("SetupPath", SqlDbType.NVarChar, 255, true),
				new Column("SetupPathUser", SqlDbType.NVarChar, 255, true),
				new Column("CheckoutUserId", SqlDbType.Int, true),
				new Column("DraftOwnerId", SqlDbType.Int, true),
				new Column("CheckoutDate", SqlDbType.DateTime, true),
				new Column("CheckoutExpires", SqlDbType.DateTime, true),
				new Column("VersionCreatedSinceSTCheckout", SqlDbType.Bit, false, "0"),
				new ComputedColumn("LTCheckoutUserId", "\r\n                    CASE\r\n                        WHEN DocFlags & DF_LTCHECKOUT = DF_LTCHECKOUT\r\n                        THEN CheckoutUserId\r\n                        ELSE NULL\r\n                    END"),
				new Column("CheckinComment", SqlDbType.NVarChar, 1023, true),
				new ComputedColumn("IsCheckoutToLocal", "\r\n                    CASE\r\n                        WHEN DocFlags & DF_LTCHECKOUTTOLOCAL = DF_LTCHECKOUTTOLOCAL\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END"),
				new Column("VirusVendorID", SqlDbType.Int, true),
				new Column("VirusStatus", SqlDbType.TinyInt, true),
				new SparseColumn("VirusInfo", SqlDbType.NVarChar, 255),
				new Column("VirusInfoEx", SqlDbType.VarBinary, -1, true),
				new Column("MetaInfo", customType5, true),
				new Column("MetaInfoSize", SqlDbType.Int, true),
				new Column("MetaInfoVersion", SqlDbType.Int, false, "1"),
				new Column("UnVersionedMetaInfo", customType5, true),
				new Column("UnVersionedMetaInfoSize", SqlDbType.Int, true),
				new Column("UnVersionedMetaInfoVersion", SqlDbType.Int, true),
				new Column("WelcomePageUrl", SqlDbType.NVarChar, 260, true),
				new Column("WelcomePageParameters", SqlDbType.NVarChar, -1, true),
				new Column("IsCurrentVersion", SqlDbType.Bit, false, "1"),
				new Column("AuditFlags", SqlDbType.Int, true),
				new Column("InheritAuditFlags", SqlDbType.Int, true),
				new ComputedColumn("UIVersionString", "\r\n                    CAST(Major(UIVersion) AS nvarchar) + '.' + CAST(Minor(UIVersion)AS nvarchar)"),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("BuildDependencySet", SqlDbType.VarBinary, -1, true),
				new Column("ParentVersion", SqlDbType.Int, true),
				new ComputedColumn("ParentVersionString", "\r\n                    CAST(Major(ParentVersion) AS nvarchar) + '.' + CAST(Minor(ParentVersion) AS nvarchar)"),
				new Column("TransformerId", SqlDbType.UniqueIdentifier, true),
				new Column("ParentLeafName", SqlDbType.NVarChar, 260, true),
				new Column("CtoOffset", SqlDbType.SmallInt, true),
				new ComputedColumn("Extension", "\r\n                    CASE\r\n                        WHEN\r\n                            CHARINDEX(N'.', LeafName COLLATE Latin1_General_BIN) > 0\r\n                                THEN RIGHT(LeafName,\r\n                                    CHARINDEX(N'.', REVERSE(LeafName)\r\n                                    COLLATE Latin1_General_BIN)-1)\r\n                        ELSE N''\r\n                    END"),
				new ComputedColumn("ExtensionForFile", "\r\n                    CASE\r\n                        WHEN Type = 0 AND\r\n                            CHARINDEX(N'.', LeafName COLLATE Latin1_General_BIN) > 0\r\n                                THEN RIGHT(LeafName,\r\n                                    CHARINDEX(N'.', REVERSE(LeafName)\r\n                                    COLLATE Latin1_General_BIN)-1)\r\n                        ELSE N''\r\n                    END"),
				new Column("ItemChildCount", SqlDbType.Int, false, "0"),
				new Column("FolderChildCount", SqlDbType.Int, false, "0"),
				new Column("FileFormatMetaInfo", SqlDbType.VarBinary, -1, true),
				new Column("FileFormatMetaInfoSize", SqlDbType.Int, false, "0"),
				new Column("FFMConsistent", SqlDbType.Bit, true),
				new Column("ListSchemaVersion", SqlDbType.Int, true),
				new Column("ClientId", SqlDbType.VarBinary, 16, true)
			});
			Index index = spsqlSchema.AddIndex("AllDocs_Url", table, IndexType.NonClusteredUnique, new string[] { "SiteId", "DeleteTransactionId", "DirName", "LeafName", "Level" });
			Index index2 = spsqlSchema.AddIndex("AllDocs_ParentId", table, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" });
			Index index3 = spsqlSchema.AddIndex("Docs_IdLevelUnique", table, IndexType.NonClusteredUnique, new string[] { "SiteId", "Id", "Level" });
			spsqlSchema.AddFilteredIndex("Docs_SiteDirLeafLevelUniqueFilteredDirty", table, IndexType.NonClusteredUnique, FillFactor.Default, new string[] { "SiteId", "DirName", "LeafName", "Level" }, null, null, "DeleteTransactionId = 0x AND ListDataDirty = 1");
			spsqlSchema.AddTVF("TVF_AllDocs_ALL", index2, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddTVF("TVF_AllDocs_Site", index2, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_SiteDelTransId", index2, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_CI", index2, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_Site", index2, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Docs_DirLeafLike", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName"),
				new ParameterLikeRestriction("LeafName")
			});
			spsqlSchema.AddTVF("TVF_Docs_Url", index, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead | TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName")
			});
			spsqlSchema.AddTVF("TVF_Docs_Url_Level", index, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_Url_LevelLT", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName"),
				new ParameterLTRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_Url_Level", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_AllDocs_DelIdDirNameEqLike", index, index2, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_DelIdPId", index2, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("ParentId")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_DelIdDirName", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_DelIdUrl", index, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_DelIdUrlLevel", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_CI", index2, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_PId_DId", index2, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_Docs_PIdDIdLevelLT", index2, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Id"),
				new ParameterLTRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_PIdDIdLevelLEQ", index2, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Id"),
				new ParameterLEQRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_PId", index2, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId")
			});
			spsqlSchema.AddTVF("TVF_DeletedDocs_PId", index2, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantNotEqRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_Docs_DirNameEqLike", index, index2, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_Docs_DirNameLike", index, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterLikeRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_DelIdDirNameLike", index, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterLikeRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_DeletedDocs_DirName", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantNotEqRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_DeletedDocs_DirNameLike", index, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantNotEqRestriction("DeleteTransactionId", "0x"),
				new ParameterLikeRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_Docs_DirName", index, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_Docs_Id", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_Docs_Id_Level", index3, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Docs_Id_LevelLT", index3, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("Id"),
				new ParameterLTRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_Id", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllDocs_Id_Level", index3, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddRangeConstraint(table, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddRangeConstraint(table, "Type", new string[] { "0", "1", "2", "3", "128" });
			spsqlSchema.AddRangeConstraint(table, "SortBehavior", new string[] { "0", "1", "2", "3", "128" });
			spsqlSchema.AddRangeConstraint(table, "SetupPathVersion", new string[] { "2", "3", "4", "5", "6", "7", "8", "9", "10", "15" });
			spsqlSchema.AddDeleteTransactionConstraint(table, "SiteId", "DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "CheckoutUserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "DraftOwnerId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddLevelConstraint(table, "Level");
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "ScopeId" }, "Perms", new string[] { "SiteId", "ScopeId" });
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "ParentId" }, new string[] { "ParentId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllDocs", new string[] { "SiteId", "Id" }, null);
			spsqlSchema.AddFKConstraint(table, new string[] { "SiteId", "IsCurrentVersion", "DeleteTransactionId", "ListId", "DoclibRowId", "Level" }, "AllUserData", new string[] { "tp_SiteId", "tp_IsCurrentVersion", "tp_DeleteTransactionId", "tp_ListId", "tp_Id", "tp_Level" });
			List<Column> list = new List<Column>(5053);
			list.Add(new Column("tp_ID", SqlDbType.Int, false));
			list.Add(new Column("tp_ListId", SqlDbType.UniqueIdentifier, false));
			list.Add(new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false));
			list.Add(new Column("tp_RowOrdinal", SqlDbType.TinyInt, false, "0"));
			list.Add(new Column("tp_Version", SqlDbType.Int, false));
			list.Add(new Column("tp_Author", SqlDbType.Int, true));
			list.Add(new Column("tp_Editor", SqlDbType.Int, true));
			list.Add(new Column("tp_Modified", SqlDbType.DateTime, true));
			list.Add(new Column("tp_Created", SqlDbType.DateTime, true));
			list.Add(new Column("tp_Ordering", SqlDbType.VarChar, 512, true));
			list.Add(new Column("tp_ThreadIndex", SqlDbType.VarBinary, 512, true));
			list.Add(new Column("tp_HasAttachment", SqlDbType.Bit, false, "0"));
			list.Add(new Column("tp_ModerationStatus", SqlDbType.Int, false, "0"));
			list.Add(new Column("tp_IsCurrent", SqlDbType.Bit, false, "1"));
			list.Add(new Column("tp_ItemOrder", SqlDbType.Float, true));
			list.Add(new Column("tp_InstanceID", SqlDbType.Int, true));
			list.Add(new Column("tp_GUID", SqlDbType.UniqueIdentifier, false, "NEWID()"));
			list.Add(new Column("tp_CopySource", SqlDbType.NVarChar, 260, true, "NULL"));
			list.Add(new Column("tp_HasCopyDestinations", SqlDbType.Bit, true, "0"));
			list.Add(new Column("tp_AuditFlags", SqlDbType.Int, true));
			list.Add(new Column("tp_InheritAuditFlags", SqlDbType.Int, true));
			list.Add(new Column("tp_Size", SqlDbType.Int, false, "0"));
			list.Add(new Column("tp_WorkflowVersion", SqlDbType.Int, true));
			list.Add(new Column("tp_WorkflowInstanceID", SqlDbType.UniqueIdentifier, true));
			list.Add(new Column("tp_ParentId", SqlDbType.UniqueIdentifier, false));
			list.Add(new Column("tp_DocId", SqlDbType.UniqueIdentifier, false));
			list.Add(new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"));
			list.Add(new Column("tp_ContentTypeId", customType3, true));
			list.Add(new Column("tp_Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"));
			list.Add(new Column("tp_IsCurrentVersion", SqlDbType.Bit, false, "CONVERT(bit,1)"));
			list.Add(new Column("tp_UIVersion", SqlDbType.Int, false, "MAX_MINORVERSION", "AllUserData_DEFAULT_UIVersion"));
			list.Add(new Column("tp_CalculatedVersion", SqlDbType.Int, false, "0", "AllUserData_DEFAULT_CalculatedVersion"));
			list.Add(new ComputedColumn("tp_UIVersionString", "\r\n                    CAST(Major(tp_UIVersion) AS nvarchar) + '.' + CAST(Minor(tp_UIVersion) AS nvarchar)"));
			list.Add(new Column("tp_DraftOwnerId", SqlDbType.Int, true, "NULL"));
			list.Add(new Column("tp_CheckoutUserId", SqlDbType.Int, true, "NULL"));
			list.Add(new Column("tp_AppAuthor", SqlDbType.Int, true));
			list.Add(new Column("tp_AppEditor", SqlDbType.Int, true));
			for (int i = 0; i < SPSqlSchema.s_rgtypCols.Length; i++)
			{
				string text = string.Empty;
				int num = 0;
				SqlDbType sqlDbType = SPSqlSchema.s_rgtypCols[i];
				SqlDbType sqlDbType2 = sqlDbType;
				switch (sqlDbType2)
				{
				case SqlDbType.NText:
					text = "ntext";
					sqlDbType = SqlDbType.NVarChar;
					num = -1;
					break;
				case SqlDbType.NVarChar:
					text = "nvarchar";
					num = 255;
					break;
				default:
					if (sqlDbType2 != SqlDbType.Variant)
					{
						text = sqlDbType.ToString().ToLowerInvariant();
					}
					else
					{
						text = "sql_variant";
					}
					break;
				}
				int num2 = SPSqlSchema.s_rgiAbundances[i];
				for (int j = 1; j <= num2; j++)
				{
					string text2 = text + j.ToString(CultureInfo.InvariantCulture);
					list.Add(new SparseColumn(text2, sqlDbType, num));
				}
			}
			for (int k = 0; k < SPSqlSchema.s_rgNonSqlTypCols.Length; k++)
			{
				SqlDbType sqlDbType3 = SqlDbType.NVarChar;
				int num3 = 0;
				string text3 = SPSqlSchema.s_rgNonSqlTypCols[k];
				string text4;
				if ((text4 = text3) != null && text4 == "geography")
				{
					sqlDbType3 = SqlDbType.VarBinary;
					num3 = 8000;
				}
				int num4 = SPSqlSchema.s_rgiNonSqlAbundances[k];
				for (int l = 1; l <= num4; l++)
				{
					string text5 = text3 + l.ToString(CultureInfo.InvariantCulture);
					list.Add(new SparseColumn(text5, sqlDbType3, num3));
				}
			}
			list.Add(new SparseColumnSet("tp_ColumnSet"));
			Column[] array = list.ToArray();
			Table table2 = spsqlSchema.AddTable("AllUserData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", array);
			Index index4 = spsqlSchema.AddIndex("AllUserData_ParentId", table2, IndexType.ClusteredUnique, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal" });
			Index index5 = spsqlSchema.AddIndex("AllUserData_PK", table2, IndexType.NonClusteredPrimaryKey, new string[] { "tp_SiteId", "tp_ListId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_Id", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal" });
			string[] array2 = new string[]
			{
				"bit1", "bit2", "bit3", "bit4", "datetime1", "datetime2", "datetime3", "datetime4", "datetime5", "int1",
				"int2", "int3", "int4", "int5", "int6", "ntext1", "ntext2", "ntext3", "nvarchar1", "nvarchar3",
				"nvarchar4", "nvarchar5", "uniqueidentifier1"
			};
			List<string> list2 = new List<string>();
			foreach (Column column in array)
			{
				if (!(column is SparseColumn) && !(column is SparseColumnSet))
				{
					list2.Add(column.Name);
				}
			}
			foreach (string text6 in array2)
			{
				list2.Add(text6);
			}
			ColumnCollection columnCollection = new ColumnCollection(list2.ToArray());
			spsqlSchema.AddTVF("TVF_AllUserData_CI", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_RowOrdinal")
			});
			spsqlSchema.AddTVF("TVF_UserData_PId_DId_Level_Row", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_RowOrdinal")
			});
			spsqlSchema.AddTVF("TVF_UserData_PId_DId_Level", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_UserData_PId_DId", index4, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_PId_DId_Ver", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_UserData_PId", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_Ver_PId_DId", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_PId_DId", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_Site", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_SiteDelId", index4, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_Site", index4, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" })
			});
			spsqlSchema.AddTVF("TVF_UserData_ListItemLevelRow", index5, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_Id"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_RowOrdinal")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_UserData_ListItemLevelRow_Mtg", "TVF_UserData_ListItemLevelRow", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_UserData_ListItemLevel", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_Id"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_UserData_ListItem", index5, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_Id"),
				new ConstantRestriction("tp_CalculatedVersion", "0")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_UserData_ListItem_Mtg", "TVF_UserData_ListItem", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_UserData_List", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_UserData_List_Mtg", "TVF_UserData_List", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_AllUserData_ListDelVerItemCal", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_ListDelVerItem", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_ListDelItem", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Id")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_ListDelItemCal", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_PK", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_RowOrdinal")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_ListDel", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_AllUserData_List", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_AllUserData_List_Mtg", "TVF_AllUserData_List", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItem", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_UserDataVersioned_ListVerItem_Nvarchar1", "TVF_UserDataVersioned_ListVerItem", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_UserDataVersioned_ListItem", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Id")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItemCal", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVFWithColsFromTVF("TVF_UserDataVersioned_ListVerItemCal_Nvarchar1", "TVF_UserDataVersioned_ListVerItemCal", index5.Table, columnCollection);
			spsqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItemCalLevel", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_ListItemCal", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Id"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_UserDataVersioned_List", index5, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" })
			});
			spsqlSchema.AddRangeConstraint(table2, "tp_AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table2, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddLevelConstraint(table2, "tp_Level");
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_Author" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_Editor" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_AppAuthor" }, "AppPrincipals", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_AppEditor" }, "AppPrincipals", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level" }, new string[] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" }, null);
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_DocId", "tp_CalculatedVersion" }, new string[] { "tp_CalculatedVersion", "<> 0" }, "AllDocVersions", new string[] { "SiteId", "Id", "UIVersion" }, null);
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level", "tp_CheckoutUserId" }, new string[] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level", "CheckoutUserId" }, null);
			spsqlSchema.AddFKConstraint(table2, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level", "tp_DraftOwnerId" }, new string[] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level", "DraftOwnerId" }, null);
			Table table3 = spsqlSchema.AddTable("HT_Settings", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("key", SqlDbType.NChar, 10, false),
				new Column("value", SqlDbType.BigInt, true)
			});
			spsqlSchema.AddIndex("HT_Setting_PK", table3, IndexType.ClusteredPrimaryKey, new string[] { "key" });
			Table table4 = spsqlSchema.AddTable("HT_Cache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("TimeStamp", SqlDbType.SmallDateTime, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 128, false),
				new Column("TransName", SqlDbType.NVarChar, 128, false),
				new Column("JobType", SqlDbType.TinyInt, false),
				new Column("STSDocVersion", SqlDbType.DateTime, false),
				new Column("File", SqlDbType.VarBinary, -1, true),
				new Column("FileSize", SqlDbType.Int, false),
				new Column("MainFile", SqlDbType.Bit, false, "0")
			});
			Index index6 = spsqlSchema.AddIndex("HT_Cache_PK", table4, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DirName", "LeafName", "TransName" });
			spsqlSchema.AddTVF("TVF_HTCache_PK", index6, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName"),
				new ParameterRestriction("TransName")
			});
			Table table5 = spsqlSchema.AddTable("SolutionResourceUsageDailyOrdinal", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DaysAgo", SqlDbType.Int, false)
			});
			Index index7 = spsqlSchema.AddIndex("SolutionResourceUsageDailyOrdinal_PK", table5, IndexType.ClusteredPrimaryKey, new string[] { "DaysAgo" });
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageDailyOrdinal_PK", index7, new Restriction[]
			{
				new ParameterRestriction("DaysAgo")
			});
			Table table6 = spsqlSchema.AddTable("CollationNames", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("CollationName", SqlDbType.NVarChar, 49, false),
				new Column("Collation", SqlDbType.SmallInt, false)
			});
			Index index8 = spsqlSchema.AddIndex("CollationNames_Collation", table6, IndexType.ClusteredUnique, new string[] { "Collation" });
			spsqlSchema.AddTVF("TVF_CollationNames_Collation", index8, new Restriction[]
			{
				new ParameterRestriction("Collation")
			});
			Table table7 = spsqlSchema.AddTable("EventBatches", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("EventTime", SqlDbType.DateTime, false),
				new Column("Id", SqlDbType.BigInt, false)
			});
			Index index9 = spsqlSchema.AddIndex("EventBatches_PK", table7, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "EventTime" });
			spsqlSchema.AddTVF("TVF_EventBatches_PK", index9, new Restriction[]
			{
				new ParameterRestriction("EventTime")
			});
			Table table8 = spsqlSchema.AddTable("WelcomeNames", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("LeafName", SqlDbType.NVarChar, 260, false),
				new Column("Rank", SqlDbType.Int, false)
			});
			Index index10 = spsqlSchema.AddIndex("WelcomeNames_PK", table8, IndexType.ClusteredPrimaryKey, new string[] { "LeafName" });
			spsqlSchema.AddTVF("TVF_WelcomeNames_PK", index10, new Restriction[]
			{
				new ParameterRestriction("LeafName")
			});
			Table table9 = spsqlSchema.AddTable("TimerLock", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ID", SqlDbType.Int, false),
				new Column("LockedBy", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("LockedTime", SqlDbType.DateTime, false)
			});
			Index index11 = spsqlSchema.AddIndex("TimerLock_PK", table9, IndexType.ClusteredPrimaryKey, new string[] { "ID" });
			spsqlSchema.AddTVF("TVF_TimerLock_PK", index11, new Restriction[]
			{
				new ParameterRestriction("ID")
			});
			Table table10 = spsqlSchema.AddTable("DatabaseInformation", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column[]
			{
				new Column("Name", SqlDbType.NVarChar, 128, false),
				new Column("Value", SqlDbType.NVarChar, -1, true)
			});
			Index index12 = spsqlSchema.AddIndex("DatabaseInformation_Name", table10, IndexType.ClusteredUnique, new string[] { "Name" });
			spsqlSchema.AddTVF("TVF_DatabaseInformation_Name", index12, new Restriction[]
			{
				new ParameterRestriction("Name")
			});
			spsqlSchema.AddTVF("TVF_DatabaseInformation_NameLike", index12, new Restriction[]
			{
				new ParameterLikeRestriction("Name")
			});
			Table table11 = spsqlSchema.AddTable("DiskWarningDate", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("lastDiskWarningDate", SqlDbType.DateTime, false)
			});
			Index index13 = spsqlSchema.AddIndex("DiskWarningDate_PK", table11, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "lastDiskWarningDate" });
			spsqlSchema.AddTVF("TVF_DiskWarningDate_PK", index13, new Restriction[]
			{
				new ParameterRestriction("lastDiskWarningDate")
			});
			Table table12 = spsqlSchema.AddTable("SiteDeletion", PartitionOptions.ShouldBackupAndRestore | PartitionOptions.ReassignIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeletionTime", SqlDbType.DateTime, false, "0"),
				new Column("InDeletion", SqlDbType.Bit, false, "0"),
				new Column("Restorable", SqlDbType.Bit, false, "0"),
				new Column("DeleteIsForMigration", SqlDbType.Bit, false),
				new Column("LockTime", SqlDbType.DateTime, true, "NULL")
			});
			Index index14 = spsqlSchema.AddIndex("SiteDeletion_TimeId", table12, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "DeletionTime", "Id", "SiteId" });
			Index index15 = spsqlSchema.AddIndex("SiteDeletion_SiteId", table12, IndexType.NonClusteredNonUnique, new string[] { "SiteId" });
			spsqlSchema.AddTVF("TVF_SiteDeletion_Id", index14, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_SiteDeletion_IdSiteId", index14, new Restriction[]
			{
				new ParameterRestriction("Id"),
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SiteDeletion_SiteId", index15, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddFKConstraint(table12, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table13 = spsqlSchema.AddTable("SiteVersions", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("VersionId", SqlDbType.UniqueIdentifier, false),
				new Column("Version", SqlDbType.NVarChar, 64, false),
				new IdentityColumn("Id", SqlDbType.Int),
				new Column("TimeStamp", SqlDbType.DateTime, true),
				new Column("UserName", SqlDbType.NVarChar, 255, true)
			});
			Index index16 = spsqlSchema.AddIndex("SiteVersionsId_PK", table13, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "VersionId", "Id" });
			spsqlSchema.AddTVF("TVF_SiteVersions_PK", index16, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("VersionId")
			});
			spsqlSchema.AddTVF("TVF_SiteVersions_Site", index16, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SiteVersions_SiteWeb", index16, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddFKConstraint(table13, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table14 = spsqlSchema.AddTable("EventSubsMatches", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SubId", SqlDbType.UniqueIdentifier, false),
				new Column("EventId", SqlDbType.BigInt, false),
				new Column("LookupFieldPermissionResults", SqlDbType.VarBinary, -1, true)
			});
			Index index17 = spsqlSchema.AddIndex("EventSubsMatches_EventIdSubId", table14, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "SubId", "EventId" });
			Index index18 = spsqlSchema.AddIndex("EventSubsMatches_SiteEvent", table14, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "EventId" });
			Index index19 = spsqlSchema.AddIndex("EventSubsMatches_Event", table14, IndexType.NonClusteredNonUnique, new string[] { "EventId" });
			spsqlSchema.AddTVF("TVF_EventSubsMatches_Site", index17, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_EventSubsMatches_SiteSub", index17, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SubId")
			});
			spsqlSchema.AddTVF("TVF_EventSubsMatches_SiteSubEvent", index17, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SubId"),
				new ParameterRestriction("EventId")
			});
			spsqlSchema.AddTVF("TVF_EventSubsMatches_SiteEvent", index18, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("EventId")
			});
			spsqlSchema.AddTVF("TVF_EventSubsMatches_ALL_Event", index19, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddFKConstraint(table14, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table14, new string[] { "SiteId", "SubId" }, "SchedSubscriptions", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table14, new string[] { "SiteId", "EventId" }, "EventCache", new string[] { "SiteId", "Id" });
			Table table15 = spsqlSchema.AddTable("SchedSubscriptions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("NotifyFreq", SqlDbType.Int, false),
				new Column("NotifyTime", SqlDbType.DateTime, true),
				new Column("NotifyTimeUTC", SqlDbType.DateTime, true),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("EventType", SqlDbType.Int, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("UserEmail", SqlDbType.NVarChar, 255, false),
				new Column("SiteUrl", SqlDbType.NVarChar, 136, false),
				new Column("WebUrl", SqlDbType.NVarChar, 256, false),
				new Column("WebTitle", SqlDbType.NVarChar, 255, true),
				new Column("WebLanguage", SqlDbType.Int, false),
				new Column("WebLocale", SqlDbType.Int, false),
				new Column("WebTimeZone", SqlDbType.SmallInt, false),
				new Column("WebTime24", SqlDbType.Bit, true, "0"),
				new Column("WebCalendarType", SqlDbType.SmallInt, true, "1"),
				new Column("WebAdjustHijriDays", SqlDbType.SmallInt, true),
				new Column("ListUrl", SqlDbType.NVarChar, 256, false),
				new Column("ListTitle", SqlDbType.NVarChar, 255, false),
				new Column("ListBaseType", SqlDbType.Int, false),
				new Column("ListServerTemplate", SqlDbType.Int, false),
				new Column("AlertTitle", SqlDbType.NVarChar, 1000, true),
				new Column("AlertType", SqlDbType.TinyInt, true),
				new Column("AlwaysNotifyBit", SqlDbType.Bit, true),
				new Column("SystemBit", SqlDbType.Bit, true),
				new Column("AlertTemplateName", SqlDbType.NVarChar, 255, true),
				new Column("Filter", SqlDbType.NVarChar, 4000, true),
				new Column("BinaryFilter", SqlDbType.VarBinary, 2048, true),
				new Column("Properties", SqlDbType.NVarChar, -1, true),
				new Column("Status", SqlDbType.TinyInt, false, "0"),
				new Column("ItemDocId", SqlDbType.UniqueIdentifier, true),
				new Column("Deleted", SqlDbType.Bit, false, "0"),
				new Column("DeliveryChannel", SqlDbType.Int, false, "1")
			});
			Index index20 = spsqlSchema.AddIndex("SchedSubscriptions_SiteIdListIdItemId", table15, IndexType.ClusteredNonUnique, new string[] { "SiteId", "ListId", "ItemId" });
			Index index21 = spsqlSchema.AddIndex("SchedSubscriptions_SiteIdId", table15, IndexType.NonClusteredUnique, new string[] { "SiteId", "Id" });
			Index index22 = spsqlSchema.AddIndex("SchedSubscriptions_SiteIdWebId", table15, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId" });
			Index index23 = spsqlSchema.AddIndex("SchedSubscriptions_SiteIdUserId", table15, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "UserId" });
			Index index24 = spsqlSchema.AddIndex("SchedSubscriptions_SiteIdWebUrlListUrl", table15, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebUrl", "ListUrl" });
			Index index25 = spsqlSchema.AddIndex("SchedSubscriptions_AlwaysNotifyBitSiteId", table15, IndexType.NonClusteredNonUnique, new string[] { "AlwaysNotifyBit", "SiteId" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId", "ListId", "ItemId" }, null, "AllUserData", new string[] { "tp_SiteId", "tp_ListId", "tp_Id" }, new string[] { "tp_CalculatedVersion", "=0" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId", "UserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table15, new string[] { "SiteId", "ItemDocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddDocsUrlConstraint(table15, "SiteId", "SiteUrl");
			spsqlSchema.AddDocsUrlConstraint(table15, "SiteId", "WebUrl");
			spsqlSchema.AddDocsUrlConstraint(table15, "SiteId", "ListUrl");
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdUserId", index23, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("UserId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_ListIdItemId", index20, new Restriction[]
			{
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdListId", index20, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdListIdItemId", index20, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrl", index24, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdLikeWebUrl", index24, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestriction("WebUrl")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrlListUrl", index24, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl"),
				new ParameterRestriction("ListUrl")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrlLikeListUrl", index24, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl"),
				new ParameterLikeRestriction("ListUrl")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteId", index20, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebId", index22, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdId", index21, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_AlwaysNotifyBitSiteId", index25, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("AlwaysNotifyBit"),
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_AlwaysNotifyBit", index25, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("AlwaysNotifyBit")
			});
			spsqlSchema.AddTVF("TVF_SchedSubscriptions_ALL", index20, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddRangeConstraint(table15, "AlertType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertType"));
			spsqlSchema.AddRangeConstraint(table15, "Status", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertStatus"));
			spsqlSchema.AddRangeConstraint(table15, "ListBaseType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPBaseType"));
			spsqlSchema.AddRangeConstraint(table15, "ListServerTemplate", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPListTemplateType"));
			Table table16 = spsqlSchema.AddTable("ImmedSubscriptions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("EventType", SqlDbType.Int, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("UserEmail", SqlDbType.NVarChar, 255, false),
				new Column("SiteUrl", SqlDbType.NVarChar, 136, false),
				new Column("WebUrl", SqlDbType.NVarChar, 256, false),
				new Column("WebTitle", SqlDbType.NVarChar, 255, true),
				new Column("WebLanguage", SqlDbType.Int, false),
				new Column("WebLocale", SqlDbType.Int, false),
				new Column("WebTimeZone", SqlDbType.SmallInt, false),
				new Column("WebTime24", SqlDbType.Bit, true, "0"),
				new Column("WebCalendarType", SqlDbType.SmallInt, true, "1"),
				new Column("WebAdjustHijriDays", SqlDbType.SmallInt, true),
				new Column("ListUrl", SqlDbType.NVarChar, 256, false),
				new Column("ListTitle", SqlDbType.NVarChar, 255, false),
				new Column("ListBaseType", SqlDbType.Int, false),
				new Column("ListServerTemplate", SqlDbType.Int, false),
				new Column("AlertTitle", SqlDbType.NVarChar, 1000, true),
				new Column("AlertType", SqlDbType.TinyInt, true),
				new Column("AlwaysNotifyBit", SqlDbType.Bit, true),
				new Column("SystemBit", SqlDbType.Bit, true),
				new Column("AlertTemplateName", SqlDbType.NVarChar, 255, true),
				new Column("Filter", SqlDbType.NVarChar, 4000, true),
				new Column("BinaryFilter", SqlDbType.VarBinary, 2048, true),
				new Column("Properties", SqlDbType.NVarChar, -1, true),
				new Column("Status", SqlDbType.TinyInt, false, "0"),
				new Column("ItemDocId", SqlDbType.UniqueIdentifier, true),
				new Column("Deleted", SqlDbType.Bit, false, "0"),
				new Column("DeliveryChannel", SqlDbType.Int, false, "1")
			});
			Index index26 = spsqlSchema.AddIndex("ImmedSubscriptions_SiteIdListIdItemId", table16, IndexType.ClusteredNonUnique, new string[] { "SiteId", "ListId", "ItemId" });
			Index index27 = spsqlSchema.AddIndex("ImmedSubscriptions_SiteIdId", table16, IndexType.NonClusteredUnique, new string[] { "SiteId", "Id" });
			Index index28 = spsqlSchema.AddIndex("ImmedSubscriptions_SiteIdWebId", table16, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId" });
			Index index29 = spsqlSchema.AddIndex("ImmedSubscriptions_SiteIdUserId", table16, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "UserId" });
			Index index30 = spsqlSchema.AddIndex("ImmedSubscriptions_SiteIdWebUrlListUrl", table16, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebUrl", "ListUrl" });
			Index index31 = spsqlSchema.AddIndex("ImmedSubscriptions_AlwaysNotifyBitSiteId", table16, IndexType.NonClusteredNonUnique, new string[] { "AlwaysNotifyBit", "SiteId" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId", "ListId", "ItemId" }, null, "AllUserData", new string[] { "tp_SiteId", "tp_ListId", "tp_Id" }, new string[] { "tp_CalculatedVersion", "=0" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId", "UserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table16, new string[] { "SiteId", "ItemDocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddDocsUrlConstraint(table16, "SiteId", "SiteUrl");
			spsqlSchema.AddDocsUrlConstraint(table16, "SiteId", "WebUrl");
			spsqlSchema.AddDocsUrlConstraint(table16, "SiteId", "ListUrl");
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdUserId", index29, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("UserId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdListIdItemId", index26, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdListId", index26, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrl", index30, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdLikeWebUrl", index30, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestriction("WebUrl")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrlListUrl", index30, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl"),
				new ParameterRestriction("ListUrl")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrlLikeListUrl", index30, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebUrl"),
				new ParameterLikeRestriction("ListUrl")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteId", index26, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebId", index28, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdId", index27, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_AlwaysNotifyBitSiteId", index31, new Restriction[]
			{
				new ParameterRestriction("AlwaysNotifyBit"),
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_AlwaysNotifyBit", index31, new Restriction[]
			{
				new ParameterRestriction("AlwaysNotifyBit")
			});
			spsqlSchema.AddTVF("TVF_ImmedSubscriptions_ALL", index26, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddRangeConstraint(table16, "AlertType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertType"));
			spsqlSchema.AddRangeConstraint(table16, "Status", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertStatus"));
			spsqlSchema.AddRangeConstraint(table16, "ListBaseType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPBaseType"));
			spsqlSchema.AddRangeConstraint(table16, "ListServerTemplate", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPListTemplateType"));
			for (int n = 0; n < SPSqlSchema.NVPCollations.Length; n++)
			{
				string text7 = "NameValuePair_" + SPSqlSchema.NVPCollations[n];
				Table table17 = spsqlSchema.AddTable(text7, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
				{
					new Column("SiteId", SqlDbType.UniqueIdentifier, false),
					new Column("WebId", SqlDbType.UniqueIdentifier, false),
					new Column("ListId", SqlDbType.UniqueIdentifier, false),
					new Column("ItemId", SqlDbType.Int, false),
					new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
					new Column("FieldId", SqlDbType.UniqueIdentifier, false),
					new CollatedColumn("Value", SqlDbType.NVarChar, 255, SPSqlSchema.NVPCollations[n], true)
				});
				spsqlSchema.AddIndex(text7 + "_CI", table17, IndexType.ClusteredUnique, new string[] { "SiteId", "ListId", "FieldId", "Value", "ItemId", "Level" });
				Index index32 = spsqlSchema.AddIndex(text7 + "_MatchUserData", table17, IndexType.NonClusteredNonUnique, new string[] { "ListId", "ItemId", "Level" });
				spsqlSchema.AddTVF("TVF_" + text7 + "_ListField", index32, new Restriction[]
				{
					new ParameterRestriction("SiteId"),
					new ParameterRestriction("ListId"),
					new ParameterRestriction("FieldId")
				});
				spsqlSchema.AddFKConstraint(table17, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
				spsqlSchema.AddFKConstraint(table17, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
				spsqlSchema.AddFKConstraint(table17, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
				spsqlSchema.AddLevelConstraint(table17, "Level");
				spsqlSchema.AddFKConstraint(table17, new string[] { "SiteId", "ListId", "ItemId", "Level" }, null, "AllUserData", new string[] { "tp_SiteId", "tp_ListId", "tp_Id", "tp_Level" }, new string[] { "tp_CalculatedVersion", "=0", "tp_RowOrdinal", "=0" });
			}
			Table table18 = spsqlSchema.AddTable("NameValuePair", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("FieldId", SqlDbType.UniqueIdentifier, false),
				new Column("Value", SqlDbType.Variant, true),
				new Column("ItemId", SqlDbType.Int, false),
				new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT")
			});
			Index index33 = spsqlSchema.AddIndex("NameValuePair_CI", table18, IndexType.ClusteredUnique, new string[] { "SiteId", "ListId", "FieldId", "Value", "ItemId", "Level" });
			Index index34 = spsqlSchema.AddIndex("NameValuePair_MatchUserData", table18, IndexType.NonClusteredNonUnique, new string[] { "ListId", "ItemId", "Level" });
			spsqlSchema.AddTVF("TVF_NameValuePair_List", index33, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_NameValuePair_ListField", index33, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("FieldId")
			});
			spsqlSchema.AddTVF("TVF_NameValuePair_ListFieldValue", index33, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("FieldId"),
				new ParameterRestriction("Value")
			});
			spsqlSchema.AddTVF("TVF_NameValuePair_UserData", index34, new Restriction[]
			{
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_NameValuePair_ListItemLevelLEQ", index34, new Restriction[]
			{
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId"),
				new ParameterLEQRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_NameValuePair_UDItem", index34, new Restriction[]
			{
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddFKConstraint(table18, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table18, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table18, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddLevelConstraint(table18, "Level");
			spsqlSchema.AddFKConstraint(table18, new string[] { "SiteId", "ListId", "ItemId", "Level" }, null, "AllUserData", new string[] { "tp_SiteId", "tp_ListId", "tp_Id", "tp_Level" }, new string[] { "tp_CalculatedVersion", "=0", "tp_RowOrdinal", "=0" });
			Table table19 = spsqlSchema.AddTable("FeatureTracking", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("FirstActivated", SqlDbType.DateTime, false),
				new Column("LastActivated", SqlDbType.DateTime, false),
				new Column("FeatureTitle", SqlDbType.NVarChar, -1, true),
				new Column("FeatureDescription", SqlDbType.NVarChar, -1, true),
				new Column("FolderName", SqlDbType.NVarChar, -1, true)
			});
			Index index35 = spsqlSchema.AddIndex("FeatureTracking_PK", table19, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "FeatureId" });
			spsqlSchema.AddTVF("TVF_FeatureTracking_PK", index35, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("FeatureId")
			});
			spsqlSchema.AddFKConstraint(table19, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDocsUrlConstraint(table19, "SiteId", "FolderName");
			Table table20 = spsqlSchema.AddTable("Features", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, false),
				new Column("Version", SqlDbType.NVarChar, 64, false, "'0.0.0.0'", "VersionDefault"),
				new Column("TimeActivated", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("Flags", SqlDbType.Int, false),
				new Column("Properties", SqlDbType.NVarChar, -1, true),
				new Column("PropertiesModified", SqlDbType.DateTime, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionWebId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionLevel", SqlDbType.Int, false, "1")
			});
			Index index36 = spsqlSchema.AddIndex("Features_PK", table20, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "SolutionLevel", "FeatureId" });
			Index index37 = spsqlSchema.AddIndex("Features_BySolution", table20, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "SolutionId", "SolutionWebId" });
			spsqlSchema.AddTVF("TVF_Features_BySolution", index37, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId"),
				new ParameterRestriction("SolutionId")
			});
			spsqlSchema.AddTVF("TVF_Features_PK", index36, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("SolutionLevel"),
				new ParameterRestriction("FeatureId")
			});
			spsqlSchema.AddTVF("TVF_Features_WebId", index36, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_Features_WebIdAndLevel", index36, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("SolutionLevel")
			});
			spsqlSchema.AddTVF("TVF_Features_SiteId", index36, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddFKConstraint(table20, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table20, new string[] { "SiteId", "WebId" }, new string[] { "WebId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllWebs", new string[] { "Siteid", "Id" }, null);
			spsqlSchema.AddFKConstraint(table20, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "Siteid", "SolutionId" });
			Table table21 = spsqlSchema.AddTable("Resources", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("ResourceName", SqlDbType.NVarChar, 520, false),
				new Column("BitType", SqlDbType.Bit, false),
				new Column("BitDirty", SqlDbType.Bit, false),
				new Column("LCID", SqlDbType.Int, false),
				new Column("NvarcharVal", SqlDbType.NVarChar, 256, true),
				new Column("NtextVal", SqlDbType.NVarChar, -1, true)
			});
			Index index38 = spsqlSchema.AddIndex("Resources_PK", table21, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "ListId", "ResourceName", "LCID" });
			spsqlSchema.AddTVF("TVF_Resources_ResNameLike", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId"),
				new ParameterLikeRestriction("ResourceName")
			});
			spsqlSchema.AddTVF("TVF_Resources_SiteWebList", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_Resources_SiteWebListResName", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ResourceName")
			});
			spsqlSchema.AddTVF("TVF_Resources_SiteId", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Resources_Web", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_Resources_PK", index38, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ResourceName"),
				new ParameterRestriction("LCID")
			});
			spsqlSchema.AddFKConstraint(table21, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table21, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table21, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddDocsUrlConstraint(table21, "SiteId", "ResourceName");
			Table table22 = spsqlSchema.AddTable("EventCache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("EventTime", SqlDbType.DateTime, false),
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, true),
				new Column("ListId", SqlDbType.UniqueIdentifier, true),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("Guid0", SqlDbType.UniqueIdentifier, true),
				new Column("Int0", SqlDbType.Int, true),
				new Column("Int1", SqlDbType.Int, true),
				new Column("ContentTypeId", customType3, true),
				new Column("ItemName", SqlDbType.NVarChar, 255, true),
				new Column("ItemFullUrl", SqlDbType.NVarChar, 260, true),
				new Column("EventType", SqlDbType.Int, false),
				new Column("ObjectType", SqlDbType.Int, false),
				new Column("ModifiedBy", SqlDbType.NVarChar, 255, true),
				new Column("TimeLastModified", SqlDbType.DateTime, false),
				new Column("EventData", SqlDbType.VarBinary, -1, true),
				new Column("ACL", SqlDbType.VarBinary, -1, true),
				new Column("DocClientId", SqlDbType.VarBinary, 16, true),
				new Column("CorrelationId", SqlDbType.UniqueIdentifier, true)
			});
			Index index39 = spsqlSchema.AddIndex("EventCache_Id", table22, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "Id", "SiteId" });
			Index index40 = spsqlSchema.AddIndex("EventCache_ListId", table22, IndexType.NonClusteredUnique, new string[] { "SiteId", "ListId", "Id" });
			Index index41 = spsqlSchema.AddIndex("EventCache_SiteId", table22, IndexType.NonClusteredUnique, new string[] { "SiteId", "Id", "EventType" });
			Index index42 = spsqlSchema.AddIndex("EventCache_Time", table22, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "EventTime" });
			spsqlSchema.AddTVF("TVF_EventCache_SiteLEQId", index41, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_SiteGTIdLEQId", index41, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterGTRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_ListGTIdLEQId", index40, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterGTRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_Id", index39, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_GEQId", index39, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterGEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_GTId", index39, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.ReadPast, new Restriction[]
			{
				new ParameterGTRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_LEQId", index39, TVF.LockHint.ReadPast | TVF.LockHint.PagLock, new Restriction[]
			{
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_LTId", index39, new Restriction[]
			{
				new ParameterLTRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_GTIdLEQId", index39, TVF.LockHint.PagLock, new Restriction[]
			{
				new ParameterGTRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventCache_LTTime", index42, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterLTRestriction("EventTime")
			});
			spsqlSchema.AddTVF("TVF_EventCache_GEQTime", index42, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterGEQRestriction("EventTime")
			});
			spsqlSchema.AddTVF("TVF_EventCache_Time", index42, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("EventTime")
			});
			Table table23 = spsqlSchema.AddTable("WorkflowAssociation", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("BaseId", SqlDbType.UniqueIdentifier, false),
				new Column("ParentId", SqlDbType.VarBinary, 16, true),
				new Column("Name", SqlDbType.NVarChar, 255, true),
				new Column("Description", SqlDbType.NVarChar, 1023, true),
				new Column("StatusFieldName", SqlDbType.NVarChar, 64, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.VarBinary, 16, true),
				new Column("ListId", SqlDbType.VarBinary, 16, true),
				new Column("ContentTypeId", customType3, true),
				new Column("InstanceCount", SqlDbType.Int, true, "0"),
				new Column("InstanceCountDirty", SqlDbType.Bit, true, "0"),
				new Column("TaskListId", SqlDbType.VarBinary, 16, true),
				new Column("HistoryListId", SqlDbType.VarBinary, 16, true),
				new Column("TaskListTitle", SqlDbType.NVarChar, 255, true),
				new Column("HistoryListTitle", SqlDbType.NVarChar, 255, true),
				new Column("Configuration", SqlDbType.Int, true),
				new Column("AutoCleanupDays", SqlDbType.Int, true),
				new Column("Author", SqlDbType.Int, true),
				new Column("Created", SqlDbType.DateTime, true),
				new Column("Modified", SqlDbType.DateTime, true),
				new Column("InstantiationParams", SqlDbType.NVarChar, -1, true),
				new Column("PermissionsManual", customType2, true),
				new Column("Version", SqlDbType.Int, true)
			});
			Index index43 = spsqlSchema.AddIndex("WorkflowAssociation_PK", table23, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index44 = spsqlSchema.AddIndex("WorkflowAssociation_Parent", table23, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId", "ListId", "ContentTypeId" });
			spsqlSchema.AddTVF("TVF_WorkflowAssoc_Id", index43, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_WorkflowAssoc_Site", index44, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_WorkflowAssoc_SiteWeb", index44, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_WorkflowAssoc_SiteWebList", index44, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_WorkflowAssoc_AssocParent", index44, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ContentTypeId")
			});
			spsqlSchema.AddFKConstraint(table23, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table23, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table23, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table23, new string[] { "SiteId", "TaskListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table23, new string[] { "SiteId", "HistoryListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table24 = spsqlSchema.AddTable("Workflow", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("TemplateId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemId", SqlDbType.Int, false),
				new Column("ItemGUID", SqlDbType.UniqueIdentifier, true),
				new Column("TaskListId", SqlDbType.UniqueIdentifier, true),
				new Column("AdminTaskListId", SqlDbType.VarBinary, 16, true),
				new Column("Author", SqlDbType.Int, true),
				new Column("Modified", SqlDbType.DateTime, false),
				new Column("Created", SqlDbType.DateTime, true),
				new Column("InternalState", SqlDbType.Int, true),
				new Column("LockMachineId", SqlDbType.UniqueIdentifier, true),
				new Column("LockMachinePID", SqlDbType.Int, true),
				new Column("InstanceDataVersion", SqlDbType.Int, false, "0"),
				new Column("InstanceDataSize", SqlDbType.Int, true),
				new Column("InstanceData", SqlDbType.VarBinary, -1, true),
				new Column("Modifications", SqlDbType.NVarChar, -1, true),
				new Column("HistorySize", SqlDbType.Int, true),
				new Column("History", SqlDbType.VarBinary, -1, true),
				new Column("StatusVersion", SqlDbType.Int, false, "0"),
				new Column("Status1", SqlDbType.Int, true),
				new Column("Status2", SqlDbType.Int, true),
				new Column("Status3", SqlDbType.Int, true),
				new Column("Status4", SqlDbType.Int, true),
				new Column("Status5", SqlDbType.Int, true),
				new Column("Status6", SqlDbType.Int, true),
				new Column("Status7", SqlDbType.Int, true),
				new Column("Status8", SqlDbType.Int, true),
				new Column("Status9", SqlDbType.Int, true),
				new Column("Status10", SqlDbType.Int, true),
				new Column("TextStatus1", SqlDbType.NVarChar, 128, true),
				new Column("TextStatus2", SqlDbType.NVarChar, 128, true),
				new Column("TextStatus3", SqlDbType.NVarChar, 128, true),
				new Column("TextStatus4", SqlDbType.NVarChar, 128, true),
				new Column("TextStatus5", SqlDbType.NVarChar, 128, true),
				new Column("ActivityDetails", SqlDbType.VarBinary, -1, true),
				new Column("CorrelationId", SqlDbType.UniqueIdentifier, true)
			});
			Index index45 = spsqlSchema.AddIndex("Workflow_CI", table24, IndexType.ClusteredNonUnique, new string[] { "SiteId", "WebId", "ListId", "ItemId" });
			Index index46 = spsqlSchema.AddIndex("Workflow_IdUnique", table24, IndexType.NonClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index47 = spsqlSchema.AddIndex("Workflow_CorrelationI", table24, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId", "CorrelationId" });
			spsqlSchema.AddTVF("TVF_Workflow_Site", index45, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Workflow_SiteWeb", index45, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_Workflow_SiteWebList", index45, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_Workflow_CI", index45, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_Workflow_Id", index46, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_Workflow_SiteWebCorrelation", index47, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("CorrelationId")
			});
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId", "TaskListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId", "AdminTaskListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table24, new string[] { "SiteId", "ListId", "ItemId" }, new string[] { "ItemId", "<> -1" }, "AllUserData", new string[] { "tp_SiteId", "tp_ListId", "tp_Id" }, null);
			Table table25 = spsqlSchema.AddTable("ScheduledWorkItems", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("DeliveryDate", SqlDbType.DateTime, false),
				new Column("Type", SqlDbType.UniqueIdentifier, false),
				new Column("ParentId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemId", SqlDbType.Int, false, "0"),
				new Column("ItemGuid", SqlDbType.VarBinary, 16, true),
				new Column("BatchId", SqlDbType.VarBinary, 16, true),
				new Column("WebId", SqlDbType.VarBinary, 16, true),
				new Column("UserId", SqlDbType.Int, false, "0"),
				new Column("Created", SqlDbType.DateTime, true),
				new Column("BinaryPayload", SqlDbType.VarBinary, -1, true),
				new Column("TextPayload", SqlDbType.NVarChar, -1, true),
				new Column("ProcessingId", SqlDbType.UniqueIdentifier, true),
				new Column("ProcessMachineId", SqlDbType.UniqueIdentifier, true),
				new Column("ProcessMachinePID", SqlDbType.Int, true),
				new Column("InternalState", SqlDbType.Int, true)
			});
			spsqlSchema.AddIndex("ScheduledWorkItems_OnDateType", table25, IndexType.ClusteredUnique, new string[] { "Type", "DeliveryDate", "SiteId", "UserId", "WebId", "BatchId", "Id" });
			spsqlSchema.AddIndex("ScheduledWorkItems_OnId", table25, IndexType.NonClusteredUnique, new string[] { "SiteId", "Id" });
			spsqlSchema.AddIndex("ScheduledWorkItems_OnListKey", table25, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "ParentId", "Type", "BatchId" });
			Table table26 = spsqlSchema.AddTable("NavNodes", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("Eid", SqlDbType.Int, false),
				new Column("EidParent", SqlDbType.Int, false),
				new Column("NumChildren", SqlDbType.Int, false),
				new Column("RankChild", SqlDbType.Int, false),
				new Column("ElementType", SqlDbType.TinyInt, false),
				new Column("Url", SqlDbType.NVarChar, 260, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("Name", SqlDbType.NVarChar, 256, false),
				new Column("NameResource", SqlDbType.NVarChar, 520, true),
				new Column("DateLastModified", SqlDbType.DateTime, false),
				new Column("NodeMetainfo", SqlDbType.VarBinary, -1, true),
				new Column("NonNavPage", SqlDbType.Bit, false),
				new Column("NavSequence", SqlDbType.Bit, false),
				new Column("ChildOfSequence", SqlDbType.Bit, false),
				new Column("IsDocLib", SqlDbType.Bit, false),
				new Column("QueryString", SqlDbType.NVarChar, 2048, true)
			});
			Index index48 = spsqlSchema.AddIndex("NavNodes_PK", table26, IndexType.ClusteredUnique, new string[] { "SiteId", "WebId", "Eid" });
			Index index49 = spsqlSchema.AddIndex("NavNodes_AltPK", table26, IndexType.NonClusteredUnique, new string[] { "SiteId", "WebId", "EidParent", "RankChild" });
			Index index50 = spsqlSchema.AddIndex("NavNodes_DocId", table26, IndexType.NonClusteredNonUnique, new string[] { "DocId", "ChildOfSequence" });
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebParentGTRank", index49, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("EidParent"),
				new ParameterGTRestriction("RankChild")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebParentLTRank", index49, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("EidParent"),
				new ParameterLTRestriction("RankChild")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebParentGEQRank", index49, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("EidParent"),
				new ParameterGEQRestriction("RankChild")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebParentLEQRank", index49, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("EidParent"),
				new ParameterLEQRestriction("RankChild")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_PK", index48, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("Eid")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebParent", index49, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("EidParent")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWebDoc", index50, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_Site", index48, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_SiteWeb", index48, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_NavNodes_DocId", index50, new Restriction[]
			{
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddDocsUrlConstraint(table26, "SiteId", "Url");
			spsqlSchema.AddFKConstraint(table26, new string[] { "SiteId", "WebId", "EidParent" }, new string[] { "EidParent", "<> -1" }, "NavNodes", new string[] { "SiteId", "WebId", "Eid" }, null);
			spsqlSchema.AddFKConstraint(table26, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table26, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table26, new string[] { "SiteId", "DocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			Table table27 = spsqlSchema.AddTable("EventReceivers", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("Name", SqlDbType.NVarChar, 256, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("HostId", SqlDbType.UniqueIdentifier, false),
				new Column("HostType", SqlDbType.Int, false),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("DirName", SqlDbType.NVarChar, 256, true),
				new Column("LeafName", SqlDbType.NVarChar, 128, true),
				new Column("Synchronization", SqlDbType.Int, false, "0"),
				new Column("Type", SqlDbType.Int, false),
				new Column("SequenceNumber", SqlDbType.Int, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("RemoteUrl", SqlDbType.NVarChar, 4000, true),
				new Column("Assembly", SqlDbType.NVarChar, 256, true),
				new Column("Class", SqlDbType.NVarChar, 256, true),
				new Column("Data", SqlDbType.NVarChar, 256, true),
				new Column("Filter", SqlDbType.NVarChar, 256, true),
				new Column("SourceId", customType3, true),
				new Column("SourceType", SqlDbType.Int, false, "0"),
				new Column("Credential", SqlDbType.Int, false, "0"),
				new Column("ContextType", SqlDbType.VarBinary, 16, true),
				new Column("ContextEventType", SqlDbType.VarBinary, 16, true),
				new Column("ContextId", SqlDbType.VarBinary, 16, true),
				new Column("ContextObjectId", SqlDbType.VarBinary, 16, true),
				new Column("ContextCollectionId", SqlDbType.VarBinary, 16, true)
			});
			Index index51 = spsqlSchema.AddIndex("EventReceivers_PK", table27, IndexType.NonClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index52 = spsqlSchema.AddIndex("EventReceivers_ByHost", table27, IndexType.ClusteredNonUnique, new string[] { "SiteId", "WebId", "HostId", "HostType", "Type", "ItemId" });
			Index index53 = spsqlSchema.AddIndex("EventReceivers_ByContextObjectId", table27, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "ContextObjectId" });
			Index index54 = spsqlSchema.AddIndex("EventReceivers_ByContextCollectionId", table27, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "ContextCollectionId" });
			spsqlSchema.AddTVF("TVF_EventReceivers_PK", index51, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_Site", index52, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_SiteWeb", index52, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_SiteWebHost", index52, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("HostId")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostType", index52, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("HostId"),
				new ParameterRestriction("HostType")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostTypeType", index52, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("HostId"),
				new ParameterRestriction("HostType"),
				new ParameterRestriction("Type")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostTypeTypeItemId", index52, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("HostId"),
				new ParameterRestriction("HostType"),
				new ParameterRestriction("Type"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_ContextObjId", index53, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ContextObjectId")
			});
			spsqlSchema.AddTVF("TVF_EventReceivers_ContextCollId", index54, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ContextCollectionId")
			});
			spsqlSchema.AddFKConstraint(table27, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table27, new string[] { "SiteId", "DirName", "LeafName" }, "AllDocs", new string[] { "SiteId", "DirName", "LeafName" });
			spsqlSchema.AddFKConstraint(table27, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table27, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			spsqlSchema.AddRangeConstraint(table27, "HostType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPEventHostType"));
			spsqlSchema.AddRangeConstraint(table27, "Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPEventReceiverType"));
			Table table28 = spsqlSchema.AddTable("CustomActions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, true),
				new Column("ScopeType", SqlDbType.Int, false),
				new Column("Properties", SqlDbType.NVarChar, -1, false),
				new Column("Version", SqlDbType.NVarChar, 64, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionWebId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionLevel", SqlDbType.Int, false, "1")
			});
			Index index55 = spsqlSchema.AddIndex("CustomActions_SiteWebScopeLevelId", table28, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "ScopeId", "SolutionLevel", "Id" });
			Index index56 = spsqlSchema.AddIndex("CustomActions_FeatureId", table28, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId", "FeatureId" });
			Index index57 = spsqlSchema.AddIndex("CustomActions_Solution", table28, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "SolutionId", "SolutionWebId" });
			spsqlSchema.AddTVF("TVF_CustomActions_Solution", index57, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId"),
				new ParameterRestriction("SolutionId")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_CIAllLevels", index55, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ScopeId")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_CI", index55, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ScopeId"),
				new ParameterRestriction("SolutionLevel")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_CIUnique", index55, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ScopeId"),
				new ParameterRestriction("SolutionLevel"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_SiteAllLevels", index55, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_WebAllLevels", index55, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_CustomActions_CFeat", index56, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("FeatureId"),
				new ParameterRestriction("SolutionLevel")
			});
			spsqlSchema.AddFKConstraint(table28, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table28, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table28, new string[] { "SiteId", "FeatureId" }, "Features", new string[] { "SiteId", "FeatureId" });
			Table table29 = spsqlSchema.AddTable("Deps", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("FullUrl", SqlDbType.NVarChar, 260, false),
				new Column("DepType", SqlDbType.TinyInt, false),
				new Column("DepDesc", SqlDbType.NVarChar, 270, false),
				new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT")
			});
			Index index58 = spsqlSchema.AddIndex("Deps_DocToDep", table29, IndexType.ClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId", "FullUrl", "Level" });
			Index index59 = spsqlSchema.AddIndex("Deps_DepToDoc", table29, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DepDesc", "DepType" });
			spsqlSchema.AddTVF("TVF_Deps_Site", index58, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_Deps_SiteDescEqLike", index59, index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DepDesc")
			});
			spsqlSchema.AddTVF("TVF_Deps_CI", index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("FullUrl"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Deps_SiteDelIdUrl", index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("FullUrl")
			});
			spsqlSchema.AddTVF("TVF_Deps_SiteDelIdUrlLike", index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterLikeRestriction("FullUrl")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_Deps_SiteDelIdUrlEqLike", index58, index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("FullUrl")
			});
			spsqlSchema.AddTVF("TVF_Deps_SiteDelId", index58, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_Deps_SiteDescType", index59, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DepDesc"),
				new ParameterRestriction("DepType")
			});
			spsqlSchema.AddRangeConstraint(table29, "DepType", new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8" });
			spsqlSchema.AddFKConstraint(table29, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table29, "SiteId", "DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddDocsUrlConstraint(table29, "SiteId", "FullUrl");
			spsqlSchema.AddLevelConstraint(table29, "Level");
			Table table30 = spsqlSchema.AddTable("WebMembers", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("UserId", SqlDbType.Int, false)
			});
			Index index60 = spsqlSchema.AddIndex("WebMembers_PK", table30, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "UserId" });
			spsqlSchema.AddTVF("TVF_WebMembers_PK", index60, TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("UserId")
			});
			spsqlSchema.AddTVF("TVF_WebMembers_SiteId", index60, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_WebMembers_WebId", index60, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddFKConstraint(table30, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table30, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table30, new string[] { "SiteId", "UserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			Table table31 = spsqlSchema.AddTable("GroupMembership", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("GroupId", SqlDbType.Int, false),
				new Column("MemberId", SqlDbType.Int, false)
			});
			Index index61 = spsqlSchema.AddIndex("GroupMembership_GroupId", table31, IndexType.ClusteredUnique, new string[] { "SiteId", "GroupId", "MemberId" });
			Index index62 = spsqlSchema.AddIndex("GroupMembership_MemberId", table31, IndexType.NonClusteredUnique, new string[] { "SiteId", "MemberId", "GroupId" });
			spsqlSchema.AddTVF("TVF_GroupMembership_Group", index61, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("GroupId")
			});
			spsqlSchema.AddTVF("TVF_GroupMembership_GroupMember", index61, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("GroupId"),
				new ParameterRestriction("MemberId")
			});
			spsqlSchema.AddTVF("TVF_GroupMembership_MemberGroup", index62, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("MemberId"),
				new ParameterRestriction("GroupId")
			});
			spsqlSchema.AddTVF("TVF_GroupMembership_Member", index62, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("MemberId")
			});
			spsqlSchema.AddTVF("TVF_GroupMembership_Site", index61, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddFKConstraint(table31, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table31, new string[] { "SiteId", "GroupId" }, "Groups", new string[] { "SiteId", "ID" });
			spsqlSchema.AddFKConstraint(table31, new string[] { "SiteId", "MemberId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			Table table32 = spsqlSchema.AddTable("Groups", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ID", SqlDbType.Int, false),
				new Column("Title", SqlDbType.NVarChar, 255, false),
				new Column("Description", SqlDbType.NVarChar, 512, true),
				new Column("Owner", SqlDbType.Int, false),
				new Column("OwnerIsUser", SqlDbType.Bit, false),
				new Column("DLAlias", SqlDbType.NVarChar, 128, true),
				new Column("DLErrorMessage", SqlDbType.NVarChar, 512, true),
				new Column("DLFlags", SqlDbType.Int, true),
				new Column("DLJobId", SqlDbType.Int, true),
				new Column("DLArchives", SqlDbType.VarChar, 4000, true),
				new Column("RequestEmail", SqlDbType.NVarChar, 255, true),
				new Column("Flags", SqlDbType.Int, false, "0"),
				new Column("DeletionWebId", SqlDbType.UniqueIdentifier, true)
			});
			Index index63 = spsqlSchema.AddIndex("Groups_PK", table32, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "ID" });
			Index index64 = spsqlSchema.AddIndex("Groups_Title", table32, IndexType.NonClusteredUnique, new string[] { "SiteId", "Title" });
			Index index65 = spsqlSchema.AddIndex("Groups_DLAlias", table32, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DLAlias" });
			spsqlSchema.AddTVF("TVF_Groups_PK", index63, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ID")
			});
			spsqlSchema.AddTVF("TVF_Groups_Site", index63, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Groups_SiteTitle", index64, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Title")
			});
			spsqlSchema.AddTVF("TVF_Groups_SiteDLAlias", index65, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DLAlias")
			});
			spsqlSchema.AddFKConstraint(table32, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table32, new string[] { "SiteId", "Owner" }, new string[] { "OwnerIsUser", "=1" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" }, null);
			spsqlSchema.AddFKConstraint(table32, new string[] { "SiteId", "Owner" }, new string[] { "OwnerIsUser", "=0" }, "Groups", new string[] { "SiteId", "Id" }, null);
			Table table33 = spsqlSchema.AddTable("Perms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("RoleDefWebId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("DelTransId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("ScopeUrl", SqlDbType.NVarChar, 260, false),
				new Column("AnonymousPermMask", customType2, false),
				new Column("Acl", SqlDbType.VarBinary, -1, true)
			});
			Index index66 = spsqlSchema.AddIndex("Perms_PK", table33, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DelTransId", "ScopeUrl" });
			Index index67 = spsqlSchema.AddIndex("Perms_Url", table33, IndexType.NonClusteredUnique, new string[] { "SiteId", "ScopeId" });
			spsqlSchema.AddTVF("TVF_Perms_Site", index66, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Perms_SiteDelTransId", index66, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DelTransId")
			});
			spsqlSchema.AddTVF("TVF_Perms_ScopeId", index67, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId")
			});
			spsqlSchema.AddTVF("TVF_Perms_ScopeUrl", index66, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DelTransId", "0x"),
				new ParameterRestriction("ScopeUrl")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_Perms_ScopeUrlEqLike", index66, index66, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DelTransId", "0x"),
				new ParameterRestriction("ScopeUrl")
			});
			spsqlSchema.AddTVF("TVF_Perms_ScopeUrlLike", index66, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DelTransId", "0x"),
				new ParameterLikeRestrictionNoNull("ScopeUrl")
			});
			spsqlSchema.AddTVF("TVF_DeletedPerms_ScopeUrlLike", index66, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantNotEqRestriction("DelTransId", "0x"),
				new ParameterLikeRestrictionNoNull("ScopeUrl")
			});
			spsqlSchema.AddFKConstraint(table33, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table33, "SiteId", "DelTransId", "RecycleBin");
			spsqlSchema.AddFKConstraint(table33, new string[] { "SiteId", "RoleDefWebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table33, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddDocsUrlConstraint(table33, "SiteId", "ScopeUrl");
			Table table34 = spsqlSchema.AddTable("UserInfo", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_ID", SqlDbType.Int, false),
				new Column("tp_DomainGroup", SqlDbType.Bit, false),
				new Column("tp_SystemID", customType, false),
				new Column("tp_Deleted", SqlDbType.Int, false),
				new Column("tp_SiteAdmin", SqlDbType.Bit, false),
				new Column("tp_IsActive", SqlDbType.Bit, false, "1"),
				new Column("tp_Login", SqlDbType.NVarChar, 255, false),
				new Column("tp_Title", SqlDbType.NVarChar, 255, false),
				new Column("tp_Email", SqlDbType.NVarChar, 255, false),
				new Column("tp_Notes", SqlDbType.NVarChar, 1023, false),
				new Column("tp_Token", SqlDbType.VarBinary, -1, true),
				new Column("tp_ExternalToken", SqlDbType.VarBinary, -1, true),
				new Column("tp_ExternalTokenLastUpdated", SqlDbType.DateTime, true),
				new Column("tp_Locale", SqlDbType.Int, true),
				new Column("tp_CalendarType", SqlDbType.SmallInt, true),
				new Column("tp_AdjustHijriDays", SqlDbType.SmallInt, true),
				new Column("tp_TimeZone", SqlDbType.SmallInt, true),
				new Column("tp_Time24", SqlDbType.Bit, true),
				new Column("tp_AltCalendarType", SqlDbType.TinyInt, true),
				new Column("tp_CalendarViewOptions", SqlDbType.TinyInt, true),
				new Column("tp_WorkDays", SqlDbType.SmallInt, true),
				new Column("tp_WorkDayStartHour", SqlDbType.SmallInt, true),
				new Column("tp_WorkDayEndHour", SqlDbType.SmallInt, true),
				new Column("tp_Mobile", SqlDbType.NVarChar, 127, true),
				new Column("tp_MUILanguages", SqlDbType.VarChar, 64, true),
				new Column("tp_ContentLanguages", SqlDbType.VarChar, 64, true),
				new Column("tp_Flags", SqlDbType.Int, false, "0")
			});
			Index index68 = spsqlSchema.AddIndex("UserInfo_PK", table34, IndexType.ClusteredPrimaryKey, new string[] { "tp_SiteID", "tp_ID" });
			Index index69 = spsqlSchema.AddIndex("UserInfo_AdminEmail", table34, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteID", "tp_Deleted", "tp_SiteAdmin", "tp_Email" });
			Index index70 = spsqlSchema.AddIndex("UserInfo_Title", table34, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteID", "tp_DomainGroup", "tp_Title" });
			Index index71 = spsqlSchema.AddIndex("UserInfo_Mobile", table34, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteID", "tp_Mobile" });
			Index index72 = spsqlSchema.AddIndex("UserInfo_SID", table34, IndexType.NonClusteredUnique, new string[] { "tp_SystemID", "tp_SiteID" });
			Index index73 = spsqlSchema.AddIndex("UserInfo_Login", table34, IndexType.NonClusteredUnique, new string[] { "tp_Login", "tp_SiteID", "tp_Deleted" });
			spsqlSchema.AddTVF("TVF_UserInfo_Site", index68, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteIsDG", index70, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_DomainGroup")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteDelEmail", index69, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Deleted"),
				new ConstantOrConstantRestriction("tp_SiteAdmin", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Email")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteTitle", index70, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ConstantOrConstantRestriction("tp_DomainGroup", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_Title")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteMobile", index71, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Mobile")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteDel", index69, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Deleted")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteDelIsAdmin", index69, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Deleted"),
				new ParameterRestriction("tp_SiteAdmin")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteLogin", index73, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Login")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SiteLoginDel", index73, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_Login"),
				new ParameterRestriction("tp_Deleted")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_PK", index68, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_ID")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SID", index72, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_SystemID")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SIDDel", index72, new Restriction[]
			{
				new ParameterRestriction("tp_SiteID"),
				new ParameterRestriction("tp_SystemID"),
				new ParameterRestriction("tp_Deleted")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_Login", index73, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_Login")
			});
			spsqlSchema.AddTVF("TVF_UserInfo_SIDNoSite", index72, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SystemID")
			});
			spsqlSchema.AddFKConstraint(table34, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			Table table35 = spsqlSchema.AddTable("Roles", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("RoleId", SqlDbType.Int, false),
				new Column("Title", SqlDbType.NVarChar, 255, false),
				new Column("Description", SqlDbType.NVarChar, 512, true),
				new Column("PermMask", customType2, true),
				new Column("PermMaskDeny", customType2, true),
				new Column("Hidden", SqlDbType.Bit, false),
				new Column("Type", SqlDbType.TinyInt, false),
				new Column("WebGroupId", SqlDbType.Int, false, "-1"),
				new Column("RoleOrder", SqlDbType.Int, false, "0")
			});
			Index index74 = spsqlSchema.AddIndex("Roles_PK", table35, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId", "RoleId" });
			spsqlSchema.AddTVF("TVF_Roles_Site", index74, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Roles_SiteWeb", index74, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_Roles_PK", index74, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("RoleId")
			});
			spsqlSchema.AddFKConstraint(table35, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table35, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddRangeConstraint(table35, "Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPRoleType"));
			Table table36 = spsqlSchema.AddTable("RoleAssignment", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("RoleId", SqlDbType.Int, false),
				new Column("PrincipalId", SqlDbType.Int, false)
			});
			Index index75 = spsqlSchema.AddIndex("RoleAssignment_PricipalId", table36, IndexType.ClusteredUnique, new string[] { "SiteId", "ScopeId", "RoleId", "PrincipalId" });
			Index index76 = spsqlSchema.AddIndex("RoleAssignment_NCI", table36, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "PrincipalId" });
			spsqlSchema.AddTVF("TVF_RoleAssignment_SiteId", index75, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_RoleAssignment_SiteId_ScopeId", index75, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId")
			});
			spsqlSchema.AddTVF("TVF_RoleAssignment_CI", index75, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId"),
				new ParameterRestriction("RoleId"),
				new ParameterRestriction("PrincipalId")
			});
			spsqlSchema.AddTVF("TVF_RoleAssignment_RoleId", index75, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId"),
				new ParameterRestriction("RoleId")
			});
			spsqlSchema.AddTVF("TVF_RoleAssignment_NCI", index76, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PrincipalId")
			});
			spsqlSchema.AddFKConstraint(table36, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table36, new string[] { "SiteId", "ScopeId" }, "Perms", new string[] { "SiteId", "ScopeId" });
			spsqlSchema.AddFKConstraint(table36, new string[] { "SiteId", "RoleId" }, "Roles", new string[] { "SiteId", "RoleId" });
			spsqlSchema.AddMultiFKConstraint(new ForeignKeyConstraint[]
			{
				new ForeignKeyConstraint(spsqlSchema, "MULTICONS_RA_SiteId_PrincipalId_UserInfo", table36, new string[] { "SiteId", "PrincipalId" }, null, "UserInfo", new string[] { "tp_SiteId", "tp_Id" }, null, ForeignKeyConstraint.FKOptions.None),
				new ForeignKeyConstraint(spsqlSchema, "MULTICONS_RA_SiteId_PrincipalId_Groups", table36, new string[] { "SiteId", "PrincipalId" }, null, "Groups", new string[] { "SiteId", "Id" }, null, ForeignKeyConstraint.FKOptions.None)
			});
			Table table37 = spsqlSchema.AddTable("AppPrincipals", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Id", SqlDbType.Int, false),
				new Column("Name", SqlDbType.NVarChar, 256, false),
				new Column("Title", SqlDbType.NVarChar, 256, false),
				new Column("Flag", SqlDbType.Int, false, "0", "DF_AppPrincipals_Flag")
			});
			Index index77 = spsqlSchema.AddIndex("AppPrincipals_SiteId_Id", table37, IndexType.ClusteredUnique, new string[] { "SiteId", "Id" });
			Index index78 = spsqlSchema.AddIndex("AppPrincipals_SiteId_Name", table37, IndexType.NonClusteredUnique, new string[] { "SiteId", "Name" });
			spsqlSchema.AddTVF("TVF_AppPrincipals_SiteId", index77, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipals_SiteId_Id", index77, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipals_SiteId_Name", index78, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Name")
			});
			spsqlSchema.AddFKConstraint(table37, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table38 = spsqlSchema.AddTable("AppPrincipalPerms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Id", SqlDbType.Int, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("Perm", SqlDbType.Int, false)
			});
			Index index79 = spsqlSchema.AddIndex("AppPrincipalPerms_CI", table38, IndexType.ClusteredUnique, new string[] { "SiteId", "Id", "WebId", "ListId" });
			Index index80 = spsqlSchema.AddIndex("AppPrincipalPerms_NCI", table38, IndexType.NonClusteredUnique, new string[] { "SiteId", "WebId", "ListId", "Id" });
			spsqlSchema.AddTVF("TVF_AppPricipalPerms_SiteId", index79, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id", index79, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId", index79, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId_Web", index79, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("WebId"),
				new ConstantRestriction("ListId", "N'00000000-0000-0000-0000-000000000000'")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId_ListId", index79, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_WebId", index80, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_WebId_ListId", index80, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddFKConstraint(table38, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table38, new string[] { "SiteId", "Id" }, "AppPrincipals", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table38, new string[] { "SiteId", "WebId" }, new string[] { "WebId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllWebs", new string[] { "SiteId", "Id" }, null);
			spsqlSchema.AddFKConstraint(table38, new string[] { "SiteId", "ListId" }, new string[] { "ListId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" }, null);
			Table table39 = spsqlSchema.AddTable("AllListsAux", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ListID", SqlDbType.UniqueIdentifier, false),
				new Column("Modified", SqlDbType.DateTime, false),
				new Column("LastDeleted", SqlDbType.DateTime, false),
				new Column("ItemCount", SqlDbType.Int, false),
				new Column("NextAvailableId", SqlDbType.Int, false),
				new Column("Followable", SqlDbType.Bit, false, "0")
			});
			Index index81 = spsqlSchema.AddIndex("AllListsAux_PK", table39, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "ListId" });
			SqlSchema sqlSchema = spsqlSchema;
			string text8 = "AllListsAux_ModifiedFiltered";
			Table table40 = table39;
			IndexType indexType = IndexType.NonClusteredNonUnique;
			FillFactor fillFactor = FillFactor.Full;
			string[] array5 = new string[] { "Modified", "ListID" };
			bool[] array6 = new bool[2];
			array6[0] = true;
			Index index82 = sqlSchema.AddFilteredIndex(text8, table40, indexType, fillFactor, array5, array6, new string[] { "LastDeleted" }, "Followable = 1");
			spsqlSchema.AddTVF("TVF_AllListsAux_SiteId", index81, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllListsAux_ListId", index81, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_AllListsAux_Followable", index82, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ConstantRestriction("Followable", "CONVERT(bit, 1)")
			});
			spsqlSchema.AddFKConstraint(table39, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table39, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table41 = spsqlSchema.AddTable("AllListsItemCount", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ListID", SqlDbType.UniqueIdentifier, false),
				new Column("ItemCount", SqlDbType.Int, false),
				new Column("BumpLastDeleted", SqlDbType.Bit, false, "0"),
				new Column("SessionId", SqlDbType.SmallInt, false, "0")
			});
			Index index83 = spsqlSchema.AddIndex("AllListsItemCount_PK", table41, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "SessionId", "ListId" });
			spsqlSchema.AddTVF("TVF_AllListsItemCount_SessionId", index83, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SessionId")
			});
			spsqlSchema.AddTVF("TVF_AllListsItemCount_ListIdSessionId", index83, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("SessionId")
			});
			spsqlSchema.AddFKConstraint(table41, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table41, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table42 = spsqlSchema.AddTable("AllListsPlus", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("TitleResource", SqlDbType.NVarChar, 520, true),
				new Column("DescriptionResource", SqlDbType.NVarChar, 520, true),
				new Column("DataSource", SqlDbType.NVarChar, -1, true),
				new Column("EntityId", SqlDbType.Int, true),
				new Column("ValidationFormula", SqlDbType.NVarChar, 1024, true),
				new Column("ValidationMessage", SqlDbType.NVarChar, 1024, true)
			});
			Index index84 = spsqlSchema.AddIndex("AllListsPlus_PK", table42, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "ListId" });
			spsqlSchema.AddTVF("TVF_AllListsPlus_SiteId", index84, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllListsPlus_ListId", index84, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddFKConstraint(table42, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table42, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table43 = spsqlSchema.AddTable("AllLookupRelationships", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("FieldId", SqlDbType.UniqueIdentifier, false),
				new Column("LookupListId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteBehavior", SqlDbType.TinyInt, false, "DELETEBEHAVIOR_NONE")
			});
			Index index85 = spsqlSchema.AddIndex("AllLookupRelationships_Forward", table43, IndexType.ClusteredUnique, new string[] { "SiteId", "ListId", "FieldId" });
			Index index86 = spsqlSchema.AddIndex("AllLookupRelationships_Backward", table43, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "LookupListId", "DeleteBehavior" });
			spsqlSchema.AddTVF("TVF_AllLookupRelationships_Site", index85, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllLookupRelationships_SiteList", index85, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_AllLookupRelationships_SiteListField", index85, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("FieldId")
			});
			spsqlSchema.AddTVF("TVF_AllLookupRelationships_SiteLookupList", index86, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("LookupListId")
			});
			spsqlSchema.AddFKConstraint(table43, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table43, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table43, new string[] { "SiteId", "LookupListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table44 = spsqlSchema.AddTable("AllListUniqueFields", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("FieldId", SqlDbType.UniqueIdentifier, false)
			});
			Index index87 = spsqlSchema.AddIndex("AllListUniqueFields_Forward", table44, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "ListId", "FieldId" });
			spsqlSchema.AddTVF("TVF_AllListUniqueFields_Site", index87, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllListUniqueFields_SiteList", index87, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_AllListUniqueFields_SiteListField", index87, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("FieldId")
			});
			spsqlSchema.AddFKConstraint(table44, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table44, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table45 = spsqlSchema.AddTable("AllLists", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_WebId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_ID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_Title", SqlDbType.NVarChar, 255, false),
				new Column("tp_Created", SqlDbType.DateTime, false),
				new Column("tp_LastSecurityChange", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("tp_Version", SqlDbType.Int, false),
				new Column("tp_Author", SqlDbType.Int, true),
				new Column("tp_BaseType", SqlDbType.Int, false),
				new Column("tp_FeatureId", SqlDbType.UniqueIdentifier, true),
				new Column("tp_ServerTemplate", SqlDbType.Int, false),
				new Column("tp_RootFolder", SqlDbType.UniqueIdentifier, false),
				new Column("tp_Template", SqlDbType.UniqueIdentifier, true),
				new Column("tp_ImageUrl", SqlDbType.NVarChar, 255, false),
				new Column("tp_ReadSecurity", SqlDbType.Int, false),
				new Column("tp_WriteSecurity", SqlDbType.Int, false),
				new Column("tp_Subscribed", SqlDbType.Bit, false, "0"),
				new Column("tp_Direction", SqlDbType.Int, true),
				new Column("tp_Flags", SqlDbType.BigInt, false),
				new Column("tp_ThumbnailSize", SqlDbType.Int, true),
				new Column("tp_WebImageWidth", SqlDbType.Int, true),
				new Column("tp_WebImageHeight", SqlDbType.Int, true),
				new Column("tp_Description", SqlDbType.NVarChar, -1, false),
				new Column("tp_EmailAlias", SqlDbType.NVarChar, 128, true),
				new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("tp_ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_HasFGP", SqlDbType.Bit, false, "0"),
				new Column("tp_HasInternalFGP", SqlDbType.Bit, false, "0"),
				new Column("tp_EventSinkAssembly", SqlDbType.NVarChar, 255, true),
				new Column("tp_EventSinkClass", SqlDbType.NVarChar, 255, true),
				new Column("tp_EventSinkData", SqlDbType.NVarChar, 255, true),
				new Column("tp_MaxRowOrdinal", SqlDbType.TinyInt, false, "0"),
				new Column("tp_Fields", customType4, true),
				new Column("tp_ContentTypes", customType4, true),
				new Column("tp_AuditFlags", SqlDbType.Int, true),
				new Column("tp_InheritAuditFlags", SqlDbType.Int, true),
				new Column("tp_SendToLocation", SqlDbType.NVarChar, 512, true),
				new Column("tp_ListDataDirty", SqlDbType.Int, false, "0"),
				new Column("tp_CacheParseId", SqlDbType.UniqueIdentifier, true, "NULL"),
				new Column("tp_MaxMajorVersionCount", SqlDbType.Int, true, "NULL"),
				new Column("tp_MaxMajorwithMinorVersionCount", SqlDbType.Int, true, "NULL"),
				new Column("tp_DefaultWorkflowId", SqlDbType.UniqueIdentifier, true),
				new Column("tp_NoThrottleListOperations", SqlDbType.Bit, false, "0"),
				new Column("tp_ListSchemaVersion", SqlDbType.Int, false, "1")
			});
			Index index88 = spsqlSchema.AddIndex("AllLists_PK", table45, IndexType.ClusteredPrimaryKey, new string[] { "tp_SiteId", "tp_WebId", "tp_ID" });
			Index index89 = spsqlSchema.AddIndex("Lists_FullText", table45, IndexType.NonClusteredUnique, new string[] { "tp_SiteId", "tp_ID" });
			spsqlSchema.AddTVF("TVF_Lists_ALL", index88, TVF.LockHint.NoLock, new Restriction[]
			{
				new ConstantRestriction("tp_DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_AllLists_CI", index88, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_WebId"),
				new ParameterRestriction("tp_ID")
			});
			spsqlSchema.AddTVF("TVF_AllLists_SiteId", index88, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllLists_WebId", index88, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_WebId")
			});
			spsqlSchema.AddTVF("TVF_AllLists_Id", index89, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ID")
			});
			spsqlSchema.AddTVF("TVF_Lists_CI", index88, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_WebId"),
				new ParameterRestriction("tp_ID"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Lists_WebId", index88, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_WebId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Lists_Id", index89, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ID"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Lists_Web_RF", index88, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_WebId"),
				new ParameterRestriction("tp_RootFolder")
			});
			spsqlSchema.AddTVF("TVF_AllLists_WebIdDelId", index88, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_WebId"),
				new ParameterRestriction("tp_DeleteTransactionId")
			});
			spsqlSchema.AddRangeConstraint(table45, "tp_AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
			spsqlSchema.AddDocsUrlConstraint(table45, "SiteId", "tp_ImageUrl");
			spsqlSchema.AddDocsUrlConstraint(table45, "SiteId", "tp_ImageUrl");
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId", "tp_WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table45, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId", "tp_Author" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId", "tp_FeatureId" }, "Features", new string[] { "SiteId", "FeatureId" });
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_RootFolder" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "Id" });
			spsqlSchema.AddFKConstraint(table45, new string[] { "tp_SiteId", "tp_ScopeId" }, "Perms", new string[] { "SiteId", "ScopeId" });
			Table table46 = spsqlSchema.AddTable("BuildDependencies", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 128, false),
				new Column("TargetDirName", SqlDbType.NVarChar, 256, false),
				new Column("TargetLeafName", SqlDbType.NVarChar, 128, false),
				new Column("DirectDependency", SqlDbType.Bit, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x")
			});
			Index index90 = spsqlSchema.AddIndex("BuildDependencies_Forward", table46, IndexType.ClusteredNonUnique, new string[] { "SiteId", "DirName", "LeafName" });
			Index index91 = spsqlSchema.AddIndex("BuildDependencies_Backward", table46, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "TargetDirName", "TargetLeafName" });
			spsqlSchema.AddTVF("TVF_BuildDependencies_Site", index90, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_Url", index90, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DirName"),
				new ParameterRestriction("LeafName")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_BuildDependencies_DirNameEqLike", index90, index90, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_DirName", index90, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_DirNameLike", index90, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestriction("DirName")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_TargetUrl", index91, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("TargetDirName"),
				new ParameterRestriction("TargetLeafName")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_TargetDirName", index91, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("TargetDirName")
			});
			spsqlSchema.AddTVF("TVF_BuildDependencies_TargetDirNameLike", index91, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestriction("TargetDirName")
			});
			spsqlSchema.AddFKConstraint(table46, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table46, new string[] { "SiteId", "DirName", "LeafName" }, "AllDocs", new string[] { "SiteId", "DirName", "LeafName" });
			spsqlSchema.AddFKConstraint(table46, new string[] { "SiteId", "TargetDirName", "TargetLeafName" }, "AllDocs", new string[] { "SiteId", "DirName", "LeafName" });
			Table table47 = spsqlSchema.AddTable("AllLinks", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("ParentId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("WebPartId", SqlDbType.UniqueIdentifier, true),
				new Column("FieldId", SqlDbType.UniqueIdentifier, true),
				new Column("LinkNumber", SqlDbType.Int, false),
				new Column("TargetDirName", SqlDbType.NVarChar, 256, false),
				new Column("TargetLeafName", SqlDbType.NVarChar, 128, false),
				new Column("Type", SqlDbType.TinyInt, false),
				new Column("Security", SqlDbType.TinyInt, false),
				new Column("Dynamic", SqlDbType.TinyInt, false),
				new Column("ServerRel", SqlDbType.Bit, false),
				new Column("PointsToDir", SqlDbType.Bit, false),
				new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
				new Column("Search", SqlDbType.NVarChar, -1, false, "N''", "AllLinks_Search_Default")
			});
			Index index92 = spsqlSchema.AddIndex("Links_Forward", table47, IndexType.ClusteredUnique, new string[] { "SiteId", "DeleteTransactionId", "ParentId", "DocId", "Level", "FieldId", "WebPartId", "LinkNumber" });
			Index index93 = spsqlSchema.AddIndex("Links_Backward", table47, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId", "TargetDirName", "PointsToDir", "TargetLeafName" });
			spsqlSchema.AddTVF("TVF_Links_ALL", index92, TVF.LockHint.NoLock, new Restriction[]
			{
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Links_Forward", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("FieldId"),
				new ParameterRestriction("WebPartId"),
				new ParameterRestriction("LinkNumber")
			});
			spsqlSchema.AddTVF("TVF_Links_SiteParIdDocIdLvlFldIdWebPtId", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("FieldId"),
				new ParameterRestriction("WebPartId")
			});
			spsqlSchema.AddTVF("TVF_Links_SiteParIdDocIdLvlFldId", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("FieldId")
			});
			spsqlSchema.AddTVF("TVF_AllLinks_Site", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllLinks_SiteDelTransId", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_Links_Site", index92, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Links_PId", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId")
			});
			spsqlSchema.AddTVF("TVF_Links_PId_DId", index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_Links_PId_DId_Lvl", index92, TVF.LockHint.NoLock | TVF.LockHint.PagLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_Links_TargetUrlNotPointsToDir", index93, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("TargetDirName"),
				new ConstantRestriction("PointsToDir", "CONVERT(bit, 0)"),
				new ParameterRestriction("TargetLeafName")
			});
			spsqlSchema.AddTVF("TVF_Links_TargetUrlPointsToDir", index93, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("TargetDirName"),
				new ConstantRestriction("PointsToDir", "CONVERT(bit, 1)"),
				new ParameterRestriction("TargetLeafName")
			});
			spsqlSchema.AddTVF("TVF_Links_TargetDirName", index93, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("TargetDirName")
			});
			spsqlSchema.AddTVF("TVF_Links_TargetDirNamePointsToDir", index93, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("TargetDirName"),
				new ConstantRestriction("PointsToDir", "CONVERT(bit, 1)")
			});
			spsqlSchema.AddTVF("TVF_Links_TargetDirNameLike", index93, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterLikeRestriction("TargetDirName")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_Links_TargetDirNameEqLike", index93, index92, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("TargetDirName")
			});
			spsqlSchema.AddFKConstraint(table47, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table47, "SiteId", "DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddFKConstraint(table47, new string[] { "SiteId", "DeleteTransactionId", "ParentId", "DocId", "Level" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" });
			spsqlSchema.AddLevelConstraint(table47, "Level");
			spsqlSchema.AddFKConstraint(table47, new string[] { "SiteId", "WebPartId", "Level" }, "AllWebParts", new string[] { "tp_SiteId", "tp_Id", "tp_Level" });
			Table table48 = spsqlSchema.AddTable("WebsPlus", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("TitleResource", SqlDbType.NVarChar, 520, true),
				new Column("DescriptionResource", SqlDbType.NVarChar, 520, true),
				new Column("IsTranLocked", SqlDbType.Bit, false, "0"),
				new Column("TranLockerId", SqlDbType.UniqueIdentifier, true),
				new Column("TranLockExpiryTime", SqlDbType.DateTime, true),
				new Column("TranLockRefCount", SqlDbType.Int, false, "0"),
				new Column("AlternateMUICultures", SqlDbType.NVarChar, -1, true),
				new Column("OverwriteMUICultures", SqlDbType.Bit, false, "1")
			});
			Index index94 = spsqlSchema.AddIndex("WebsPlus_PK", table48, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "WebId" });
			spsqlSchema.AddTVF("TVF_WebsPlus_SiteId", index94, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_WebsPlus_WebId", index94, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddFKConstraint(table48, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table48, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			Table table49 = spsqlSchema.AddTable("SiteQuota", PartitionOptions.AlwaysBRAndMWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SessionId", SqlDbType.SmallInt, false, "0"),
				new Column("SMOpCode", SqlDbType.TinyInt, false, "SMOC_SITEQUOTA"),
				new Column("DocId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("DiskUsed", SqlDbType.BigInt, false),
				new Column("UpdateTimeStamp", SqlDbType.Bit, false),
				new IdentityColumn("SQId", SqlDbType.Int, "1,1", false)
			});
			Index index95 = spsqlSchema.AddIndex("SiteQuota_SiteId", table49, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "SessionId", "SMOpCode", "DocId", "SQId" });
			spsqlSchema.AddTVF("TVF_SiteQuota_Site", index95, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SiteQuota_CI", index95, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SessionId"),
				new ParameterRestriction("SMOpCode"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_SiteQuota_Session", index95, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SessionId")
			});
			spsqlSchema.AddTVF("TVF_SiteQuota_SMOpCode", index95, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SessionId"),
				new ParameterRestriction("SMOpCode")
			});
			spsqlSchema.AddTVF("TVF_SiteQuota_SMOpCodeGTLEQ", index95, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SessionId"),
				new ParameterGTRestriction("SMOpCode"),
				new ParameterLEQRestriction("SMOpCode")
			});
			spsqlSchema.AddFKConstraint(table49, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table50 = spsqlSchema.AddTable("AllSites", PartitionOptions.ShouldBackupAndRestore, LargeValueTypesOffRowOption.Off, "Id", new Column[]
			{
				new Column("FullUrl", SqlDbType.NVarChar, 260, false, "N''"),
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("RootWebId", SqlDbType.UniqueIdentifier, true),
				new Column("ClientTag", SqlDbType.SmallInt, false, "0"),
				new Column("NextUserOrGroupId", SqlDbType.Int, false),
				new Column("NextAppPrincipalId", SqlDbType.Int, false, "1"),
				new Column("OwnerID", SqlDbType.Int, false),
				new Column("SecondaryContactID", SqlDbType.Int, true),
				new Column("Subscribed", SqlDbType.Bit, false, "0"),
				new Column("TimeCreated", SqlDbType.DateTime, false),
				new Column("Deleted", SqlDbType.Bit, false, "0"),
				new Column("UsersCount", SqlDbType.Int, true, "1"),
				new Column("BWUsed", SqlDbType.BigInt, true, "0"),
				new Column("DiskUsed", SqlDbType.BigInt, true, "0"),
				new Column("SecondStageDiskUsed", SqlDbType.BigInt, true, "0"),
				new Column("QuotaTemplateID", SqlDbType.SmallInt, true, "0"),
				new Column("DiskQuota", SqlDbType.BigInt, true, "0"),
				new Column("UserQuota", SqlDbType.Int, true, "0"),
				new Column("DiskWarning", SqlDbType.BigInt, true, "0"),
				new Column("DiskWarned", SqlDbType.DateTime, true),
				new Column("CurrentResourceUsage", SqlDbType.Float, false, "0"),
				new Column("AverageResourceUsage", SqlDbType.Float, false, "0"),
				new Column("ResourceUsageWarning", SqlDbType.Float, false, "0"),
				new Column("ResourceUsageMaximum", SqlDbType.Float, false, "0"),
				new Column("BitFlags", SqlDbType.Int, true, "0"),
				new Column("SecurityVersion", SqlDbType.BigInt, true, "0"),
				new Column("DenyPermMask", customType2, false, "0"),
				new Column("CertificationDate", SqlDbType.DateTime, true),
				new Column("DeadWebNotifyCount", SqlDbType.SmallInt, false, "0"),
				new Column("PortalURL", SqlDbType.NVarChar, 260, true),
				new Column("PortalName", SqlDbType.NVarChar, 255, true),
				new Column("LastContentChange", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("LastSecurityChange", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("AuditFlags", SqlDbType.Int, true),
				new Column("InheritAuditFlags", SqlDbType.Int, true),
				new Column("UserInfoListId", SqlDbType.UniqueIdentifier, true),
				new Column("UserIsActiveFieldRowOrdinal", SqlDbType.Int, true),
				new Column("UserIsActiveFieldColumnName", SqlDbType.NVarChar, 64, true),
				new Column("UserAccountDirectoryPath", SqlDbType.NVarChar, 512, true),
				new Column("HashKey", SqlDbType.Binary, 16, true),
				new Column("DomainGroupMapVersion", SqlDbType.BigInt, false, "0"),
				new Column("DomainGroupMapCacheVersion", SqlDbType.BigInt, false, "-1"),
				new Column("DomainGroupMapCache", SqlDbType.VarBinary, -1, true),
				new Column("HostHeader", SqlDbType.NVarChar, 128, true),
				new Column("SiteUrls", SqlDbType.NVarChar, -1, true),
				new Column("SubscriptionId", SqlDbType.VarBinary, 16, true),
				new Column("RbsCollectionId", SqlDbType.Int, false),
				new Column("LastSMRequest", SqlDbType.DateTime, true, "NULL"),
				new Column("PlatformVersion", SqlDbType.NVarChar, 64, true),
				new Column("LifeCycleFlags", SqlDbType.Int, false, "1", "AllSites_DEFAULT_UpgradeFlags"),
				new SparseColumn("SourceSiteId", SqlDbType.UniqueIdentifier),
				new SparseColumn("ExpirationDate", SqlDbType.DateTime),
				new SparseColumn("EvalSiteId", SqlDbType.UniqueIdentifier),
				new SparseColumn("UpgradeReminderDate", SqlDbType.DateTime),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, true),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true),
				new Column("NextAppWebDomainId", SqlDbType.Binary, 4, true)
			});
			Index index96 = spsqlSchema.AddIndex("Sites_Id", table50, IndexType.ClusteredUnique, new string[] { "Id" });
			Index index97 = spsqlSchema.AddFilteredIndex("Sites_SourceSiteId", table50, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ExpirationDate" }, null, null, "SourceSiteId IS NOT NULL");
			spsqlSchema.AddTVF("TVF_Sites_Id", index96, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("Id"),
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)")
			});
			spsqlSchema.AddTVF("TVF_Sites_EvalSites", index97, new Restriction[]
			{
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)"),
				new ConstantIsNotNullRestriction("SourceSiteId")
			});
			spsqlSchema.AddTVF("TVF_Sites_EvalSites_ExpirationDateLEQ", index97, new Restriction[]
			{
				new ParameterLEQRestriction("ExpirationDate"),
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)"),
				new ConstantIsNotNullRestriction("SourceSiteId")
			});
			spsqlSchema.AddTVF("TVF_Sites_IdGEQ", index96, new Restriction[]
			{
				new ParameterGEQRestriction("Id"),
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)")
			});
			spsqlSchema.AddTVF("TVF_Sites_IdGT", index96, new Restriction[]
			{
				new ParameterGTRestriction("Id"),
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)")
			});
			Index index98 = spsqlSchema.AddIndex("Sites_SubscriptionId_Id", table50, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionId", "Id" });
			spsqlSchema.AddTVF("TVF_Sites_SubscriptionId", index98, new Restriction[]
			{
				new ParameterRestriction("SubscriptionId")
			});
			spsqlSchema.AddTVF("TVF_Sites_SubscriptionIdGT", index98, new Restriction[]
			{
				new ParameterGTRestriction("SubscriptionId")
			});
			spsqlSchema.AddTVF("TVF_Sites_SubscriptionIdNotNull", index98, new Restriction[]
			{
				new ConstantIsNotNullRestriction("SubscriptionId")
			});
			spsqlSchema.AddTVF("TVF_Sites_ALL", index96, TVF.LockHint.NoLock, new Restriction[]
			{
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)")
			});
			spsqlSchema.AddTVF("TVF_AllSites_Id", index96, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddRangeConstraint(table50, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
			spsqlSchema.AddFKConstraint(table50, new string[] { "Id", "OwnerID" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table50, new string[] { "Id", "RootWebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table50, new string[] { "Id", "UserInfoListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddDocsUrlConstraint(table50, "Id", "FullUrl");
			Table table51 = spsqlSchema.AddTable("StorageMetrics", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("TotalSize", SqlDbType.BigInt, false),
				new Column("LastModified", SqlDbType.DateTime, false)
			});
			Index index99 = spsqlSchema.AddIndex("StorageMetrics_DocId", table51, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId" });
			spsqlSchema.AddTVF("TVF_StorageMetrics_SiteId", index99, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_StorageMetrics_DocId", index99, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddFKConstraint(table51, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table51, new string[] { "SiteId", "DocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			Table table52 = spsqlSchema.AddTable("StorageMetricsChanges", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("DeltaSize", SqlDbType.BigInt, false),
				new Column("LastModified", SqlDbType.DateTime, false)
			});
			Index index100 = spsqlSchema.AddIndex("StorageMetricsChanges_DocId", table52, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId" });
			spsqlSchema.AddTVF("TVF_StorageMetricsChanges_SiteId", index100, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_StorageMetricsChanges_DocId", index100, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddFKConstraint(table52, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table52, new string[] { "SiteId", "DocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			Table table53 = spsqlSchema.AddTable("AllWebs", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("FullUrl", SqlDbType.NVarChar, 256, false),
				new Column("ParentWebId", SqlDbType.UniqueIdentifier, true),
				new Column("ProductVersion", SqlDbType.SmallInt, false),
				new Column("TemplateVersion", SqlDbType.SmallInt, false),
				new Column("FirstUniqueAncestorWebId", SqlDbType.UniqueIdentifier, false),
				new Column("Author", SqlDbType.Int, false),
				new Column("Title", SqlDbType.NVarChar, 255, true),
				new Column("TimeCreated", SqlDbType.DateTime, false),
				new Column("CachedNavDirty", SqlDbType.Int, false, "CACHEDNAVDIRTY_ALL", "DEFAULT_CachedNavDirty"),
				new Column("CachedNav", SqlDbType.VarBinary, -1, true),
				new Column("CachedInheritedNav", SqlDbType.VarBinary, -1, true),
				new Column("CachedNavScope", SqlDbType.NVarChar, -1, true),
				new Column("CachedDataVersion", SqlDbType.Int, false, "0"),
				new Column("Description", SqlDbType.NVarChar, -1, true),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("SecurityProvider", SqlDbType.UniqueIdentifier, true),
				new Column("MetaInfo", SqlDbType.VarBinary, -1, true),
				new Column("MetaInfoVersion", SqlDbType.Int, false),
				new Column("LastMetadataChange", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("NavStructNextEid", SqlDbType.Int, false),
				new Column("NavParentWebId", SqlDbType.UniqueIdentifier, true),
				new Column("NextWebGroupId", SqlDbType.Int, false),
				new Column("DefTheme", SqlDbType.NVarChar, 64, true),
				new Column("AlternateCSSUrl", SqlDbType.NVarChar, 260, true),
				new Column("CustomizedCss", SqlDbType.NVarChar, 260, true),
				new Column("CustomJSUrl", SqlDbType.NVarChar, 260, true),
				new Column("AlternateHeaderUrl", SqlDbType.NVarChar, 260, true),
				new Column("DailyUsageData", SqlDbType.VarBinary, -1, true),
				new Column("DailyUsageDataVersion", SqlDbType.Int, false),
				new Column("MonthlyUsageData", SqlDbType.VarBinary, -1, true),
				new Column("MonthlyUsageDataVersion", SqlDbType.Int, false),
				new Column("DayLastAccessed", SqlDbType.SmallInt, false),
				new Column("WebTemplate", SqlDbType.Int, false),
				new Column("Language", SqlDbType.Int, false),
				new Column("Locale", SqlDbType.Int, false),
				new Column("TimeZone", SqlDbType.SmallInt, false),
				new Column("Time24", SqlDbType.Bit, true, "0"),
				new Column("CalendarType", SqlDbType.SmallInt, true, "1"),
				new Column("AdjustHijriDays", SqlDbType.SmallInt, true),
				new Column("MeetingCount", SqlDbType.SmallInt, false, "0"),
				new Column("ProvisionConfig", SqlDbType.SmallInt, false),
				new Column("Flags", SqlDbType.Int, false, "PP_DEFAULTFLAGS"),
				new Column("Collation", SqlDbType.SmallInt, false),
				new Column("RequestAccessEmail", SqlDbType.NVarChar, 255, true),
				new Column("MasterUrl", SqlDbType.NVarChar, 260, true),
				new Column("CustomMasterUrl", SqlDbType.NVarChar, 260, true),
				new Column("SiteLogoUrl", SqlDbType.NVarChar, 260, true),
				new Column("SiteLogoDescription", SqlDbType.NVarChar, 255, true),
				new Column("AuditFlags", SqlDbType.Int, true),
				new Column("InheritAuditFlags", SqlDbType.Int, true),
				new Column("Ancestry", SqlDbType.VarBinary, -1, true),
				new Column("AltCalendarType", SqlDbType.TinyInt, true),
				new Column("CalendarViewOptions", SqlDbType.TinyInt, true),
				new Column("WorkDays", SqlDbType.SmallInt, true),
				new Column("WorkDayStartHour", SqlDbType.SmallInt, true),
				new Column("WorkDayEndHour", SqlDbType.SmallInt, true),
				new Column("UIVersion", SqlDbType.TinyInt, true, "4"),
				new Column("ClientTag", SqlDbType.SmallInt, false, "0"),
				new Column("AllowMUI", SqlDbType.Bit, false, "0"),
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("AppWebDomainId", SqlDbType.VarChar, 8, true)
			});
			Index index101 = spsqlSchema.AddIndex("Webs_PK", table53, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index102 = spsqlSchema.AddIndex("Webs_AppInstanceId", table53, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "AppInstanceId" });
			Index index103 = spsqlSchema.AddFilteredIndex("Webs_SiteIdParent", table53, IndexType.NonClusteredNonUnique, FillFactor.NotFull, new string[] { "SiteId", "ParentWebId" }, new bool[] { true, true }, new string[] { "FullUrl" }, "DeleteTransactionId=0x");
			Index index104 = spsqlSchema.AddIndex("Webs_FUAWI", table53, IndexType.NonClusteredNonUnique, new string[] { "FirstUniqueAncestorWebId" });
			Index index105 = spsqlSchema.AddIndex("Webs_MU", table53, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "MasterUrl" });
			Index index106 = spsqlSchema.AddIndex("Webs_CMU", table53, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "CustomMasterUrl" });
			Index index107 = spsqlSchema.AddIndex("Webs_NPWI", table53, IndexType.NonClusteredNonUnique, new string[] { "NavParentWebId" });
			Index index108 = spsqlSchema.AddIndex("Webs_AWDI", table53, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "AppWebDomainId" });
			spsqlSchema.AddTVF("TVF_Webs_ALL", index101, TVF.LockHint.NoLock, new Restriction[]
			{
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_SiteId", index101, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_AllWebs_SiteId", index101, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Webs_NPWI", index107, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("NavParentWebId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_Id", index101, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_AllWebs_Id", index101, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllWebs_AppInstanceId", index102, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId")
			});
			spsqlSchema.AddTVF("TVF_AllWebs_IdDelId", index101, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_Webs_SiteIdParent", index103, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ParentWebId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_FUAId", index104, TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("FirstUniqueAncestorWebId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_MU", index105, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("MasterUrl"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_MULike", index105, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestrictionNoNull("MasterUrl"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_CMU", index106, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("CustomMasterUrl"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_CMULike", index106, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLikeRestrictionNoNull("CustomMasterUrl"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_Webs_AWDI", index108, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppWebDomainId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddRangeConstraint(table53, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
			spsqlSchema.AddDocsUrlConstraint(table53, "SiteId", "FullUrl");
			spsqlSchema.AddFKConstraint(table53, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table53, new string[] { "SiteId", "ParentWebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table53, new string[] { "SiteId", "NavParentWebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table53, new string[] { "SiteId", "ScopeId" }, "Perms", new string[] { "SiteId", "ScopeId" });
			spsqlSchema.AddFKConstraint(table53, new string[] { "SiteId", "Author" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			Table table54 = spsqlSchema.AddTable("AllDocVersions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("UIVersion", SqlDbType.Int, false),
				new Column("InternalVersion", SqlDbType.Int, true),
				new Column("TimeCreated", SqlDbType.DateTime, true),
				new Column("DocFlags", SqlDbType.Int, false),
				new Column("MetaInfoSize", SqlDbType.Int, true),
				new Column("Size", SqlDbType.Int, true),
				new Column("MetaInfo", customType5, true),
				new Column("CheckinComment", SqlDbType.NVarChar, 1023, true),
				new Column("Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
				new Column("DraftOwnerId", SqlDbType.Int, true),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("VirusVendorID", SqlDbType.Int, true),
				new Column("VirusStatus", SqlDbType.TinyInt, true),
				new Column("VirusInfo", SqlDbType.NVarChar, 255, true),
				new Column("StreamSchema", SqlDbType.TinyInt, true),
				new ComputedColumn("HasStream", "\r\n                     CASE\r\n                        WHEN (DocFlags & DF_CONTENTUNGHOSTED) = DF_CONTENTUNGHOSTED\r\n                        THEN CAST(1 AS bit)\r\n                        ELSE CAST(0 AS bit)\r\n                    END")
			});
			Index index109 = spsqlSchema.AddIndex("AllDocVersions_PK", table54, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "Id", "UIVersion" });
			spsqlSchema.AddTVF("TVF_AllDocVersions_SiteDocIdUIVersion", index109, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("UIVersion")
			});
			spsqlSchema.AddTVF("TVF_AllDocVersions_SiteDocId", index109, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllDocVersions_Site", index109, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_DocVersions_ALL", index109, new Restriction[]
			{
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_DocVersions_SiteDocIdUIVersion", index109, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("UIVersion"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_DocVersions_SiteDocId", index109, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddTVF("TVF_DocVersions_Site", index109, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsqlSchema.AddFKConstraint(table54, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table54, "SiteId", "DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddFKConstraint(table54, new string[] { "SiteId", "Id" }, "AllDocs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table54, new string[] { "SiteId", "DeleteTransactionId", "Id", "Level" }, "AllUserData", new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_DocId", "tp_Level" });
			spsqlSchema.AddUniqueConstraint(table54, new string[] { "SiteId", "Id", "InternalVersion" });
			spsqlSchema.AddLevelConstraint(table54, "Level");
			Table table55 = spsqlSchema.AddTable("DocsToStreams", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("HistVersion", SqlDbType.Int, false),
				new Column("Level", SqlDbType.TinyInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("StreamId", SqlDbType.BigInt, false)
			});
			Index index110 = spsqlSchema.AddIndex("DocsToStreams_CI", table55, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId", "HistVersion", "Level", "Partition", "BSN" });
			Index index111 = spsqlSchema.AddIndex("DocsToStreams_NCI_StreamId", table55, IndexType.NonClusteredUnique, new string[] { "SiteId", "DocId", "HistVersion", "Level", "Partition", "StreamId" });
			Index index112 = spsqlSchema.AddIndex("DocsToStreams_NCI_BSN", table55, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DocId", "Partition", "BSN" });
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteId", index110, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteIdDocId", index110, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVer", index110, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVerLvl", index110, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion"),
				new ParameterRestriction("Level")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVerLvlPart", index110, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("Partition")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_CI", index110, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("BSN")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_AfterBSN", index110, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("Partition"),
				new ParameterGTRestriction("BSN")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPartBSN", index112, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("BSN")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPartAfterBSN", index112, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterGTRestriction("BSN")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPart", index112, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition")
			});
			spsqlSchema.AddTVF("TVF_DocsToStreams_StreamId", index111, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("HistVersion"),
				new ParameterRestriction("Level"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("StreamId")
			});
			Table table56 = spsqlSchema.AddTable("DocStreams", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Size", SqlDbType.Int, false),
				new Column("Content", SqlDbType.VarBinary, -1, true),
				new Column("RbsId", SqlDbType.VarBinary, 64, true),
				new Column("Type", SqlDbType.TinyInt, false),
				new SparseColumn("ExpirationUTC", SqlDbType.DateTime)
			});
			Index index113 = spsqlSchema.AddIndex("DocStreams_CI", table56, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId", "Partition", "BSN" });
			Index index114 = spsqlSchema.AddFilteredIndex("DocStreams_RbsId", table56, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "RbsId" }, null, null, "RbsId IS NOT NULL");
			spsqlSchema.AddTVF("TVF_DocStreams_RbsIdNotNull", index114, new Restriction[]
			{
				new ConstantIsNotNullRestriction("RbsId")
			});
			spsqlSchema.AddTVF("TVF_DocStreams_RbsIdNull", index113, new Restriction[]
			{
				new ConstantIsNullRestriction("RbsId")
			});
			Index index115 = spsqlSchema.AddFilteredIndex("DocStreams_Expiration", table56, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ExpirationUTC" }, null, null, "ExpirationUTC IS NOT NULL");
			spsqlSchema.AddTVF("TVF_DocStreams_ExpireLT", index115, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterLTRestriction("ExpirationUTC")
			});
			spsqlSchema.AddTVF("TVF_DocStreams_ALL", index113, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddTVF("TVF_DocStreams_SiteId", index113, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_DocStreams_SiteIdDocId", index113, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_DocStreams_SiteDocPartition", index113, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition")
			});
			spsqlSchema.AddTVF("TVF_DocStreams_CI", index113, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("BSN")
			});
			Table table57 = spsqlSchema.AddTable("RecycleBin", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("BinId", SqlDbType.TinyInt, false),
				new Column("DeleteUserId", SqlDbType.Int, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false),
				new Column("DeleteDate", SqlDbType.DateTime, false),
				new Column("ItemType", SqlDbType.TinyInt, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("DocVersionId", SqlDbType.Int, true),
				new Column("ListItemId", SqlDbType.Int, true),
				new Column("Title", SqlDbType.NVarChar, 260, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 128, false),
				new Column("AuthorId", SqlDbType.Int, true),
				new Column("Size", SqlDbType.BigInt, false),
				new Column("ListDirName", SqlDbType.NVarChar, 256, true),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, true),
				new Column("ProgId", SqlDbType.NVarChar, 255, true, "NULL"),
				new Column("ChildDeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("OriginalItemType", SqlDbType.TinyInt, true),
				new Column("EffectiveDeleteTransactionId", SqlDbType.VarBinary, 16, false)
			});
			Index index116 = spsqlSchema.AddIndex("RecycleBin_EffDelId", table57, IndexType.NonClusteredPrimaryKey, new string[] { "SiteId", "EffectiveDeleteTransactionId" });
			Index index117 = spsqlSchema.AddIndex("RecycleBin_DelIdChildId", table57, IndexType.NonClusteredUnique, new string[] { "SiteId", "DeleteTransactionId", "ChildDeleteTransactionId" });
			Index index118 = spsqlSchema.AddIndex("RecycleBin_SiteBinWebUser", table57, IndexType.ClusteredNonUnique, new string[] { "SiteId", "BinId", "WebId", "DeleteUserId" });
			Index index119 = spsqlSchema.AddIndex("RecycleBin_ListItem", table57, IndexType.NonClusteredNonUnique, new string[] { "ListId", "ListItemId" });
			spsqlSchema.AddTVF("TVF_RecycleBin_ALL", index118, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_EffDelId", index116, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("EffectiveDeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_DelIdChildId", index117, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId"),
				new ParameterRestriction("ChildDeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_DelId", index117, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_SiteBinWebUser", index118, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("BinId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("DeleteUserId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_Site", index118, TVF.LockHint.HoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_SiteBin", index118, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("BinId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_SiteWeb", index118, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantOrConstantRestriction("BinId", "1", new string[] { "2" }),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_SiteBinWeb", index118, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("BinId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_ListItem", index119, new Restriction[]
			{
				new ParameterRestriction("ListId"),
				new ParameterRestriction("ListItemId")
			});
			spsqlSchema.AddTVF("TVF_RecycleBin_List", index119, new Restriction[]
			{
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddRangeConstraint(table57, "BinId", new string[] { "1", "2" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "DeleteUserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "AuthorId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "EffectiveDeleteTransactionId", "ListId", "ListItemId" }, "AllUserData", new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ListId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "EffectiveDeleteTransactionId", "DirName", "LeafName" }, new string[] { "ItemType", "IN (V_DELETEITEM_DOC, V_DELETEITEM_DOCVERSION)" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "DirName", "LeafName" }, null);
			spsqlSchema.AddFKConstraint(table57, new string[] { "SiteId", "ScopeId" }, "Perms", new string[] { "SiteId", "ScopeId" });
			Table table58 = spsqlSchema.AddTable("ContentTypeUsage", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ContentTypeId", customType3, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, true),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("IsFieldId", SqlDbType.Bit, true, "0"),
				new Column("Class", SqlDbType.Bit, false, "V_STORE_CONTENTTYPE_CLASS_TYPE")
			});
			Index index120 = spsqlSchema.AddIndex("ContentTypeUsage_SiteIsFClassCTIdWeb", table58, IndexType.ClusteredNonUnique, new string[] { "SiteId", "IsFieldId", "Class", "ContentTypeId", "WebId" });
			Index index121 = spsqlSchema.AddIndex("ContentTypeUsage_SiteIsFListClass", table58, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "IsFieldId", "ListId", "Class" });
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFListClass", index121, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("ListId"),
				new ParameterRestriction("Class")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFList", index121, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("ListId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_Site", index120, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClass", index120, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("Class")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTIdWeb", index120, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("Class"),
				new ParameterRestriction("ContentTypeId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTId", index120, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("Class"),
				new ParameterRestriction("ContentTypeId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTIdLEQCTIdGEQ", index120, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("IsFieldId"),
				new ParameterRestriction("Class"),
				new ParameterLEQRestriction("ContentTypeId"),
				new ParameterGEQRestriction("ContentTypeId")
			});
			spsqlSchema.AddFKConstraint(table58, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table58, new string[] { "SiteId", "WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table58, new string[] { "SiteId", "ListId" }, new string[] { "IsFieldId", "=0" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" }, null);
			spsqlSchema.AddRangeConstraint(table58, "Class", new string[] { "V_STORE_CONTENTTYPE_CLASS_TYPE", "V_STORE_CONTENTTYPE_CLASS_FIELD" });
			Table table59 = spsqlSchema.AddTable("ContentTypes", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Class", SqlDbType.TinyInt, false),
				new Column("Scope", SqlDbType.NVarChar, 256, false),
				new Column("ContentTypeId", customType3, false),
				new Column("Version", SqlDbType.Int, false),
				new Column("NextChildByte", SqlDbType.TinyInt, false),
				new Column("Size", SqlDbType.Int, false, "16"),
				new Column("Definition", SqlDbType.NVarChar, -1, true),
				new Column("ResourceDir", SqlDbType.NVarChar, 260, true),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("IsFromFeature", SqlDbType.Bit, false, "0"),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x")
			});
			Index index122 = spsqlSchema.AddIndex("ContentTypes_SiteClassCTId", table59, IndexType.ClusteredNonUnique, new string[] { "SiteId", "Class", "ContentTypeId" });
			Index index123 = spsqlSchema.AddIndex("ContentTypes_SiteClassScope", table59, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "Class", "Scope" });
			spsqlSchema.AddTVF("TVF_ContentTypes_Site", index122, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypes_SiteClass", index122, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class")
			});
			spsqlSchema.AddTVF("TVF_ContentTypes_SiteClassCTId", index122, TVF.LockHint.UpdLock | TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class"),
				new ParameterRestriction("ContentTypeId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypes_SiteClassCTIdLEQCTIdGT", index122, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class"),
				new ParameterLEQRestriction("ContentTypeId"),
				new ParameterGTRestriction("ContentTypeId")
			});
			spsqlSchema.AddTVF("TVF_ContentTypes_SiteClassScope", index123, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class"),
				new ParameterRestriction("Scope")
			});
			spsqlSchema.AddTVFWithUnionAllForLastParam("TVF_ContentTypes_SiteClassScopeEqLike", index123, index122, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class"),
				new ParameterRestriction("Scope")
			});
			spsqlSchema.AddTVF("TVF_ContentTypes_SiteClassScopeLike", index123, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Class"),
				new ParameterLikeRestrictionNoNull("Scope")
			});
			spsqlSchema.AddFKConstraint(table59, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table59, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			spsqlSchema.AddDocsUrlConstraint(table59, "SiteId", "Scope");
			spsqlSchema.AddDocsUrlConstraint(table59, "SiteId", "ResourceDir");
			Table table60 = spsqlSchema.AddTable("AllFileFragments", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("Tag", SqlDbType.VarBinary, 40, true),
				new Column("BlobData", SqlDbType.VarBinary, -1, true),
				new Column("BlobSize", SqlDbType.Int, false)
			});
			Index index124 = spsqlSchema.AddIndex("AllFileFragments_PartId_UCI", table60, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId", "Partition", "Id" });
			Index index125 = spsqlSchema.AddIndex("AllFileFragments_PartTagId_UNCI", table60, IndexType.NonClusteredUnique, new string[] { "SiteId", "DocId", "Partition", "Tag", "Id" });
			spsqlSchema.AddTVF("TVF_AllFileFragments_ALL", index124, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_SiteId", index124, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocId", index124, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.ReadPast, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPart", index124, TVF.LockHint.NoLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTag", index125, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("Tag")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartId", index124, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartBeforeId", index124, TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.ReadPast, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartAfterId", index124, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterGTRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagId", index125, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("Id"),
				new ParameterRestriction("Tag")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagAfterId", index125, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("Tag"),
				new ParameterGTRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagBeforeId", index125, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("Partition"),
				new ParameterRestriction("Tag"),
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddFKConstraint(table60, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table60, new string[] { "SiteId", "DocId" }, "AllDocs", new string[] { "SiteId", "Id" });
			Table table61 = spsqlSchema.AddTable("Solutions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("Name", SqlDbType.NVarChar, 260, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, false),
				new Column("Hash", SqlDbType.NVarChar, 50, false),
				new Column("SolutionGalleryItemId", SqlDbType.Int, false),
				new Column("Status", SqlDbType.SmallInt, false),
				new Column("HasAssemblies", SqlDbType.TinyInt, false, "1"),
				new Column("ResourceQuota", SqlDbType.Float, false),
				new Column("RecentInvocations", SqlDbType.Int, false),
				new Column("ValidatorsHash", SqlDbType.Char, 64, false),
				new Column("ValidationErrorUrl", SqlDbType.NVarChar, 4000, true),
				new Column("ValidationErrorMessage", SqlDbType.NVarChar, 4000, true),
				new Column("Definitions", SqlDbType.VarBinary, -1, true),
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionLevel", SqlDbType.Int, false, "1"),
				new Column("WebPartData", SqlDbType.VarBinary, -1, true),
				new Column("Flags", SqlDbType.Int, false)
			});
			Index index126 = spsqlSchema.AddIndex("Solutions_BySiteAndWebAndSolutionId", table61, IndexType.ClusteredUnique, new string[] { "SiteId", "WebId", "SolutionId", "SolutionLevel" });
			spsqlSchema.AddTVF("TVF_Solutions_UniqueSolution", index126, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("SolutionId"),
				new ParameterRestriction("SolutionLevel")
			});
			spsqlSchema.AddTVF("TVF_Solutions_ALL", index126, new Restriction[]
			{
				new ConstantAllRestriction()
			});
			spsqlSchema.AddTVF("TVF_Solutions_AllSolutionsInSiteCollection", index126, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_Solutions_AllPTCSolutionsInSiteCollection", index126, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantIsNullRestriction("WebId"),
				new ConstantIsNullRestriction("AppInstanceId")
			});
			spsqlSchema.AddTVF("TVF_Solutions_AllSolutionsBySiteIdAndWebId", index126, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_Solutions_PTCSolution", index126, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionId"),
				new ConstantIsNullRestriction("WebId"),
				new ConstantRestriction("SolutionLevel", "1")
			});
			spsqlSchema.AddTVF("TVF_Solutions_SolutionBySiteIdWebIdAndSolutionId", index126, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("SolutionId")
			});
			spsqlSchema.AddFKConstraint(table61, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table62 = spsqlSchema.AddTable("SolutionResourceUsageDaily", PartitionOptions.ShouldDeleteWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, false),
				new Column("ResourceId", SqlDbType.UniqueIdentifier, false),
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("DaysAgo", SqlDbType.Int, false),
				new Column("SampleCount", SqlDbType.Int, false),
				new Column("ResourceUsage", SqlDbType.Float, true)
			});
			Index index127 = spsqlSchema.AddIndex("SolutionResourceUsageDaily_Report", table62, IndexType.ClusteredPrimaryKey, FillFactor.NotFull, new string[] { "SiteId", "DaysAgo", "SolutionId", "ResourceId", "Id" }, new bool[] { true, false, true, true, true }, null);
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_Site", index127, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDays", index127, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DaysAgo")
			});
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDaysSolId", index127, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DaysAgo"),
				new ParameterRestriction("SolutionId")
			});
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDaysSolIdResId", index127, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DaysAgo"),
				new ParameterRestriction("SolutionId"),
				new ParameterRestriction("ResourceId")
			});
			spsqlSchema.AddFKConstraint(table62, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table62, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			Table table63 = spsqlSchema.AddTable("SolutionFiles", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionWebId", SqlDbType.UniqueIdentifier, true),
				new Column("SolutionLevel", SqlDbType.Int, false),
				new Column("SolutionHash", SqlDbType.NVarChar, 50, false),
				new Column("SolutionFilePath", SqlDbType.NVarChar, 255, false),
				new Column("Flags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, false),
				new Column("Size", SqlDbType.Int, false),
				new Column("Content", SqlDbType.VarBinary, -1, false),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, true)
			});
			Index index128 = spsqlSchema.AddIndex("SolutionFiles_BySolutionAndFilePath", table63, IndexType.ClusteredUnique, new string[] { "SiteId", "SolutionWebId", "SolutionId", "SolutionLevel", "SolutionFilePath" });
			spsqlSchema.AddTVF("TVF_SolutionFiles_UniqueFile", index128, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId"),
				new ParameterRestriction("SolutionId"),
				new ParameterRestriction("SolutionLevel"),
				new ParameterRestriction("SolutionFilePath")
			});
			spsqlSchema.AddTVF("TVF_SolutionFiles_AllFilesForSolution", index128, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId"),
				new ParameterRestriction("SolutionId"),
				new ParameterRestriction("SolutionLevel")
			});
			spsqlSchema.AddTVF("TVF_SolutionFiles_AllFilesForSolutionAtAllLevels", index128, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId"),
				new ParameterRestriction("SolutionId")
			});
			spsqlSchema.AddTVF("TVF_SolutionFiles_BySiteIdAndWebId", index128, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SolutionWebId")
			});
			Table table64 = spsqlSchema.AddTable("SolutionResourceUsageWindowed", PartitionOptions.ShouldDeleteWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, false),
				new Column("ResourceId", SqlDbType.UniqueIdentifier, false),
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("StartTime", SqlDbType.DateTime, false),
				new Column("EndTime", SqlDbType.DateTime, false),
				new Column("DaysAgo", SqlDbType.Int, false),
				new Column("SampleCount", SqlDbType.Int, false),
				new Column("ResourceUsage", SqlDbType.Float, true)
			});
			Index index129 = spsqlSchema.AddIndex("SolutionResourceUsageWindowed_Id", table64, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "Id", "SiteId" });
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageWindowed_LTId", index129, new Restriction[]
			{
				new ParameterLTRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageWindowed_LEQId", index129, new Restriction[]
			{
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddFKConstraint(table64, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table64, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			Table table65 = spsqlSchema.AddTable("SolutionResourceUsageLog", PartitionOptions.ShouldDeleteWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SolutionId", SqlDbType.UniqueIdentifier, false),
				new Column("ResourceId", SqlDbType.UniqueIdentifier, false),
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("StartTime", SqlDbType.DateTime, false),
				new Column("EndTime", SqlDbType.DateTime, false),
				new Column("SampleCount", SqlDbType.Int, false),
				new Column("ResourceUsage", SqlDbType.Float, true)
			});
			Index index130 = spsqlSchema.AddIndex("SolutionResourceUsageLog_Id", table65, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "Id", "SiteId" });
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageLog_LEQId", index130, new Restriction[]
			{
				new ParameterLEQRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_SolutionResourceUsageLog_LTId", index130, new Restriction[]
			{
				new ParameterLTRestriction("Id")
			});
			spsqlSchema.AddFKConstraint(table65, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table65, new string[] { "SiteId", "SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			Table table66 = spsqlSchema.AddTable("WebPartLists", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_ListId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_WebId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_WebPartID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_UserID", SqlDbType.Int, true),
				new Column("tp_Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT")
			});
			Index index131 = spsqlSchema.AddIndex("WebPartLists_PageUrlID", table66, IndexType.ClusteredNonUnique, new string[] { "tp_SiteId", "tp_PageUrlID", "tp_Level", "tp_UserID" });
			Index index132 = spsqlSchema.AddIndex("WebPartLists_ListId", table66, IndexType.NonClusteredNonUnique, new string[] { "tp_ListId" });
			spsqlSchema.AddTVF("TVF_WebPartLists_SitePageLvlUserPartIdListId", index131, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_UserID"),
				new ParameterRestriction("tp_WebPartID"),
				new ParameterRestriction("tp_ListId")
			});
			spsqlSchema.AddTVF("TVF_WebPartLists_SitePageLvlUser", index131, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddTVF("TVF_WebPartLists_SitePageLvl", index131, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_WebPartLists_SitePage", index131, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID")
			});
			spsqlSchema.AddTVF("TVF_WebPartLists_Site", index131, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_WebPartLists_List", index132, new Restriction[]
			{
				new ParameterRestriction("tp_ListId")
			});
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId", "tp_WebId" }, "AllWebs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddLevelConstraint(table66, "tp_Level");
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, "AllDocs", new string[] { "SiteId", "Id", "Level" });
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table66, new string[] { "tp_SiteId", "tp_WebPartID", "tp_Level" }, "AllWebParts", new string[] { "tp_SiteId", "tp_ID", "tp_Level" });
			Table table67 = spsqlSchema.AddTable("Personalization", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_WebPartID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_UserID", SqlDbType.Int, false),
				new Column("tp_PartOrder", SqlDbType.Int, true),
				new Column("tp_ZoneID", SqlDbType.NVarChar, 64, true),
				new Column("tp_IsIncluded", SqlDbType.Bit, false),
				new Column("tp_FrameState", SqlDbType.TinyInt, false),
				new Column("tp_PerUserProperties", SqlDbType.VarBinary, -1, true),
				new Column("tp_Cache", SqlDbType.VarBinary, -1, true),
				new Column("tp_Size", SqlDbType.BigInt, false),
				new Column("tp_Deleted", SqlDbType.Bit, false, "0")
			});
			Index index133 = spsqlSchema.AddIndex("Personalization_PK", table67, IndexType.ClusteredPrimaryKey, new string[] { "tp_SiteId", "tp_PageUrlID", "tp_WebPartID", "tp_UserID" });
			Index index134 = spsqlSchema.AddIndex("Personalization_UserID", table67, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteId", "tp_UserID" });
			spsqlSchema.AddTVF("TVF_Personalization_Site", index133, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_Personalization_SitePage", index133, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID")
			});
			spsqlSchema.AddTVF("TVF_Personalization_SitePagePartId", index133, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_WebPartID")
			});
			spsqlSchema.AddTVF("TVF_Personalization_PK", index133, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_WebPartID"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddTVF("TVF_Personalization_SiteUser", index134, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddFKConstraint(table67, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table67, new string[] { "tp_SiteId", "tp_PageUrlID" }, "AllDocs", new string[] { "SiteId", "Id" });
			spsqlSchema.AddFKConstraint(table67, new string[] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint(table67, new string[] { "tp_SiteId", "tp_WebPartID" }, "AllWebParts", new string[] { "tp_SiteId", "tp_ID" });
			Table table68 = spsqlSchema.AddTable("AllWebParts", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_ID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_ListId", SqlDbType.UniqueIdentifier, true),
				new Column("tp_Type", SqlDbType.TinyInt, true),
				new Column("tp_Flags", SqlDbType.Int, true),
				new Column("tp_BaseViewID", SqlDbType.TinyInt, true),
				new Column("tp_DisplayName", SqlDbType.NVarChar, 255, true),
				new Column("tp_Version", SqlDbType.Int, true),
				new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, false),
				new Column("tp_PartOrder", SqlDbType.Int, true),
				new Column("tp_ZoneID", SqlDbType.NVarChar, 64, true),
				new Column("tp_IsIncluded", SqlDbType.Bit, false, "1"),
				new Column("tp_FrameState", SqlDbType.TinyInt, false, "0"),
				new Column("tp_View", customType4, true),
				new Column("tp_WebPartTypeId", SqlDbType.UniqueIdentifier, true),
				new Column("tp_AllUsersProperties", SqlDbType.VarBinary, -1, true),
				new Column("tp_PerUserProperties", SqlDbType.VarBinary, -1, true),
				new Column("tp_Cache", SqlDbType.VarBinary, -1, true),
				new Column("tp_UserID", SqlDbType.Int, true),
				new Column("tp_Source", SqlDbType.NVarChar, -1, true),
				new Column("tp_CreationTime", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("tp_Size", SqlDbType.BigInt, false),
				new Column("tp_Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
				new Column("tp_Deleted", SqlDbType.Bit, false, "0"),
				new Column("tp_HasFGP", SqlDbType.Bit, false, "0"),
				new Column("tp_ContentTypeId", customType3, false, "0x"),
				new Column("tp_PageVersion", SqlDbType.Int, false, "0"),
				new Column("tp_SolutionId", SqlDbType.UniqueIdentifier, true),
				new Column("tp_IsCurrentVersion", SqlDbType.Bit, false, "1"),
				new Column("tp_Assembly", SqlDbType.NVarChar, 255, true),
				new Column("tp_Class", SqlDbType.NVarChar, 255, true),
				new Column("tp_WebPartIdProperty", SqlDbType.NVarChar, 255, true),
				new Column("tp_SolutionWebId", SqlDbType.UniqueIdentifier, true)
			});
			Index index135 = spsqlSchema.AddIndex("PageUrlID_FK", table68, IndexType.ClusteredNonUnique, new string[] { "tp_SiteId", "tp_IsCurrentVersion", "tp_PageUrlID", "tp_PageVersion", "tp_Level", "tp_UserID" });
			Index index136 = spsqlSchema.AddIndex("AllWebParts_UserID", table68, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteId", "tp_UserID" });
			Index index137 = spsqlSchema.AddIndex("AllWebParts_IdNCI", table68, IndexType.NonClusteredUnique, new string[] { "tp_SiteId", "tp_IsCurrentVersion", "tp_ID", "tp_PageVersion", "tp_Level" });
			Index index138 = spsqlSchema.AddIndex("ListIdUserId_NCI", table68, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteId", "tp_ListId", "tp_IsCurrentVersion", "tp_PageVersion", "tp_UserID", "tp_Level", "tp_Type", "tp_Flags" });
			Index index139 = spsqlSchema.AddIndex("AllWebParts_BySolution", table68, IndexType.NonClusteredNonUnique, new string[] { "tp_SiteId", "tp_SolutionId", "tp_SolutionWebId" });
			spsqlSchema.AddTVF("TVF_AllWebParts_BySolution", index139, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_SolutionWebId"),
				new ParameterRestriction("tp_SolutionId")
			});
			spsqlSchema.AddTVF("TVF_WebParts_ALL", index135, new Restriction[]
			{
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ConstantRestriction("tp_PageVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_List", index138, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_ListIsCurPageVer", index138, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageVersion")
			});
			spsqlSchema.AddTVF("TVF_WebParts_List", index138, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ConstantRestriction("tp_PageVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_WebParts_ListUser", index138, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddTVF("TVF_WebParts_ListUserLvl", index138, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_UserID"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_WebParts_ListUserLvlType", index138, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_ListId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_UserID"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_Type")
			});
			spsqlSchema.AddTVF("TVF_WebParts_SitePartIdLvl", index137, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ID"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_WebParts_SitePartId", index137, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ID"),
				new ConstantRestriction("tp_PageVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SitePartId", index137, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_ID")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPartId", index137, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ID")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteUser", index136, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_CI", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_PageVersion"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVerLvl", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_PageVersion"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdGTPageVer", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterGTRestriction("tp_PageVersion")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVerGEQLvl", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_PageVersion"),
				new ParameterGEQRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVer", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID"),
				new ParameterRestriction("tp_PageVersion")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_Site", index135, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageId", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_PageUrlID")
			});
			spsqlSchema.AddTVF("TVF_AllWebParts_SitePageId", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_PageUrlID")
			});
			spsqlSchema.AddTVF("TVF_WebParts_SitePageId", index135, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_PageUrlID"),
				new ConstantRestriction("tp_PageVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_WebParts_SitePageIdLvl", index135, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_PageUrlID"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_WebParts_CI", index135, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_PageUrlID"),
				new ConstantRestriction("tp_PageVersion", "0"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_UserID")
			});
			spsqlSchema.AddFKConstraint(table68, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table68, new string[] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddFKConstraint("FKCONS_WEBPARTS_SITEIDPAGEIDLEVEL_NOTDELETED_DOCS", table68, new string[] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, new string[] { "tp_Deleted", "=0" }, "AllDocs", new string[] { "SiteId", "Id", "Level" }, new string[] { "DeleteTransactionId", "=0x" }, ForeignKeyConstraint.FKOptions.None);
			spsqlSchema.AddFKConstraint("FKCONS_WEBPARTS_SITEIDPAGEIDLEVEL_DELETED_DOCS", table68, new string[] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, new string[] { "tp_Deleted", "=1" }, "AllDocs", new string[] { "SiteId", "Id", "Level" }, new string[] { "DeleteTransactionId", "<> 0x" }, ForeignKeyConstraint.FKOptions.None);
			spsqlSchema.AddFKConstraint(table68, new string[] { "tp_SiteId", "tp_SolutionId" }, "Solutions", new string[] { "SiteId", "SolutionId" });
			spsqlSchema.AddFKConstraint(table68, new string[] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddLevelConstraint(table68, "tp_Level");
			spsqlSchema.AddRangeConstraint(table68, "tp_Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.PAGETYPE"));
			Table table69 = spsqlSchema.AddTable("AuditData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemId", SqlDbType.UniqueIdentifier, false),
				new Column("ItemType", SqlDbType.SmallInt, false),
				new Column("UserId", SqlDbType.Int, true),
				new Column("AppPrincipalId", SqlDbType.Int, true),
				new Column("MachineName", SqlDbType.NVarChar, 128, true),
				new Column("MachineIp", SqlDbType.NVarChar, 20, true),
				new Column("DocLocation", SqlDbType.NVarChar, 260, true),
				new Column("LocationType", SqlDbType.TinyInt, true),
				new Column("Occurred", SqlDbType.DateTime, false),
				new Column("Event", SqlDbType.Int, false),
				new Column("EventName", SqlDbType.NVarChar, 128, true),
				new Column("EventSource", SqlDbType.TinyInt, false),
				new Column("SourceName", SqlDbType.NVarChar, 256, true),
				new Column("EventData", SqlDbType.NVarChar, -1, true)
			});
			Index index140 = spsqlSchema.AddIndex("AuditData_OnSiteOccurred", table69, IndexType.ClusteredNonUnique, new string[] { "SiteId", "Occurred" });
			Index index141 = spsqlSchema.AddIndex("AuditData_OnItem", table69, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "ItemId", "Occurred" });
			spsqlSchema.AddTVF("TVF_AuditData_Site", index141, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AuditData_SiteOccurred", index140, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterStrictlyBetweenRestriction("Occurred")
			});
			spsqlSchema.AddTVF("TVF_AuditData_Item", index141, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ItemId")
			});
			spsqlSchema.AddTVF("TVF_AuditData_ItemOccurred", index141, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ItemId"),
				new ParameterStrictlyBetweenRestriction("Occurred")
			});
			spsqlSchema.AddFKConstraint(table69, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddFKConstraint(table69, new string[] { "SiteId", "UserId" }, "UserInfo", new string[] { "tp_SiteId", "tp_Id" });
			spsqlSchema.AddRangeConstraint(table69, "LocationType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditLocationType"));
			spsqlSchema.AddRangeConstraint(table69, "ItemType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditItemType"));
			spsqlSchema.AddRangeConstraint(table69, "EventSource", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditEventSource"));
			spsqlSchema.AddRangeConstraint(table69, "Event", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditEventType"));
			Table table70 = spsqlSchema.AddTable("AllUserDataJunctions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "tp_SiteId", new Column[]
			{
				new Column("tp_SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("tp_IsCurrentVersion", SqlDbType.Bit, false, "CONVERT(bit,1)"),
				new Column("tp_ParentId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_DocId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_FieldId", SqlDbType.UniqueIdentifier, false),
				new Column("tp_CalculatedVersion", SqlDbType.Int, false),
				new Column("tp_Level", SqlDbType.TinyInt, false, "LEVEL_DEFAULT"),
				new Column("tp_UIVersion", SqlDbType.Int, false),
				new Column("tp_Id", SqlDbType.Int, false),
				new Column("tp_Ordinal", SqlDbType.Int, false),
				new Column("tp_SourceListId", SqlDbType.UniqueIdentifier, false)
			});
			Index index142 = spsqlSchema.AddIndex("AllUserDataJunctions_PK", table70, IndexType.ClusteredPrimaryKey, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_FieldId", "tp_Ordinal" });
			Index index143 = spsqlSchema.AddIndex("AllUserDataJunctions_ReverseNCI", table70, IndexType.NonClusteredNonUnique, new string[] { "tp_SourceListId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_FieldId", "tp_Id", "tp_CalculatedVersion" });
			spsqlSchema.AddTVF("TVF_AllUserDataJunctions_ListDelFldId", index143, new Restriction[]
			{
				new ParameterRestriction("tp_SourceListId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_FieldId")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_ListFldId", index143, new Restriction[]
			{
				new ParameterRestriction("tp_SourceListId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_FieldId")
			});
			spsqlSchema.AddTVF("TVF_AllUserDataJunctions_PK", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_FieldId"),
				new ParameterRestriction("tp_Ordinal")
			});
			spsqlSchema.AddTVF("TVF_AllUserDataJunctions_PK_NoOrdinal", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_DeleteTransactionId"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_FieldId")
			});
			spsqlSchema.AddTVF("TVF_AllUserDataJunctions_Site", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId")
			});
			spsqlSchema.AddTVF("TVF_AllUserDataJunctions_SiteDel", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_DeleteTransactionId")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteParIdDocId", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocId", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteParIdDocIdCalcVer", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", new string[] { "CONVERT(bit, 1)" }),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocIdCalcVer", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocIdCalcVerLvl", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ParameterRestriction("tp_IsCurrentVersion"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ParameterRestriction("tp_CalculatedVersion"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocId", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocIdLvl", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level")
			});
			spsqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocIdLvlFldId", index142, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantRestriction("tp_DeleteTransactionId", "0x"),
				new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"),
				new ParameterRestriction("tp_ParentId"),
				new ParameterRestriction("tp_DocId"),
				new ConstantRestriction("tp_CalculatedVersion", "0"),
				new ParameterRestriction("tp_Level"),
				new ParameterRestriction("tp_FieldId")
			});
			spsqlSchema.AddFKConstraint(table70, new string[] { "tp_SiteId" }, "AllSites", new string[] { "Id" });
			spsqlSchema.AddDeleteTransactionConstraint(table70, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
			spsqlSchema.AddLevelConstraint(table70, "tp_Level");
			spsqlSchema.AddFKConstraint(table70, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level" }, "AllDocs", new string[] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" });
			spsqlSchema.AddFKConstraint(table70, new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_Ordinal" }, "AllUserData", new string[] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal" });
			spsqlSchema.AddFKConstraint(table70, new string[] { "tp_SiteId", "tp_SourceListId" }, "AllLists", new string[] { "tp_SiteId", "tp_Id" });
			Table table71 = spsqlSchema.AddTable("AppPackages", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("PackageFingerprint", SqlDbType.Binary, 64, false),
				new Column("ProductId", SqlDbType.UniqueIdentifier, false),
				new Column("Package", SqlDbType.VarBinary, -1, true, "0x"),
				new Column("VersionMajor", SqlDbType.Int, false),
				new Column("VersionMinor", SqlDbType.Int, false),
				new Column("VersionBuild", SqlDbType.Int, false),
				new Column("VersionRevision", SqlDbType.Int, false),
				new Column("Title", SqlDbType.NVarChar, 512, true),
				new Column("TitleToken", SqlDbType.NVarChar, 520, true),
				new Column("IsDownloadInvalidated", SqlDbType.Bit, false),
				new Column("DownloadProgress", SqlDbType.Float, false),
				new Column("IsDownloadComplete", SqlDbType.Bit, false),
				new Column("LastDownloadProgressUpdate", SqlDbType.DateTime, false),
				new Column("Manifest", SqlDbType.VarBinary, -1, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index144 = spsqlSchema.AddIndex("AppPackages_PK", table71, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "PackageFingerprint" });
			Index index145 = spsqlSchema.AddIndex("AppPackages_ProductIdVersion", table71, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "ProductId", "VersionMajor", "VersionMinor", "VersionBuild", "VersionRevision" });
			spsqlSchema.AddTVF("TVF_AppPackages_ProductIdVersion", index145, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ProductId"),
				new ParameterRestriction("VersionMajor"),
				new ParameterRestriction("VersionMinor"),
				new ParameterRestriction("VersionBuild"),
				new ParameterRestriction("VersionRevision")
			});
			spsqlSchema.AddTVF("TVF_AppPackages_PackageFingerprint", index144, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint")
			});
			spsqlSchema.AddTVF("TVF_AppPackages_ProductId", index144, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ProductId")
			});
			spsqlSchema.AddTVF("TVF_AppPackages_PackageFingerprint_ProductIdGT", index144, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint"),
				new ParameterGTRestriction("ProductId")
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfSPApps", new Column[]
			{
				new Column("AssetId", SqlDbType.NVarChar, 16, false),
				new Column("State", SqlDbType.TinyInt, false),
				new Column("SafeState", SqlDbType.TinyInt, false),
				new Column("VersionMajor", SqlDbType.Int, true),
				new Column("VersionMinor", SqlDbType.Int, true),
				new Column("VersionBuild", SqlDbType.Int, true),
				new Column("VersionRevision", SqlDbType.Int, true)
			});
			spsqlSchema.AddTableValuedType("tvpArrayOfInternalSPApps", new Column[]
			{
				new Column("ProductId", SqlDbType.UniqueIdentifier, false),
				new Column("SubscriptionId", SqlDbType.VarBinary, 16, true),
				new Column("State", SqlDbType.TinyInt, false),
				new Column("VersionMajor", SqlDbType.Int, true),
				new Column("VersionMinor", SqlDbType.Int, true),
				new Column("VersionBuild", SqlDbType.Int, true),
				new Column("VersionRevision", SqlDbType.Int, true)
			});
			Index index146 = spsqlSchema.AddIndex("AppPackages_ProductId", table71, IndexType.NonClusteredNonUnique, new string[] { "ProductId", "SiteId" });
			spsqlSchema.AddTVF("TVF_AppPackages_CrossSiteProductId", index146, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("ProductId")
			});
			Index index147 = spsqlSchema.AddIndex("AppPackages_IsDownloadCompleteLastDownloadProgressUpdate", table71, IndexType.NonClusteredNonUnique, new string[] { "IsDownloadComplete", "LastDownloadProgressUpdate" });
			spsqlSchema.AddTVF("TVF_AppPackages_IsDownloadCompleteLastDownloadProgressUpdateLT", index147, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("IsDownloadComplete"),
				new ParameterLTRestriction("LastDownloadProgressUpdate")
			});
			Table table72 = spsqlSchema.AddTable("AppSourceInfo", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SourceInfoId", SqlDbType.UniqueIdentifier, false),
				new Column("AppSource", SqlDbType.TinyInt, false),
				new Column("PackageFingerprint", SqlDbType.Binary, 64, false),
				new Column("UpdateAvailable", SqlDbType.Bit, false),
				new Column("IsDisabled", SqlDbType.Bit, false),
				new Column("SourceState", SqlDbType.TinyInt, false),
				new Column("ContentMarket", SqlDbType.NVarChar, 10, true),
				new Column("AssetId", SqlDbType.NVarChar, 16, true),
				new Column("TempIconUrl", SqlDbType.NVarChar, 2080, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index148 = spsqlSchema.AddIndex("AppSourceInfo_SourceInfoId", table72, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "SourceInfoId" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_SourceInfoId", index148, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SourceInfoId")
			});
			Index index149 = spsqlSchema.AddIndex("AppSourceInfo_AssetId", table72, IndexType.NonClusteredNonUnique, new string[] { "AssetId", "SiteId", "ContentMarket", "PackageFingerprint" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AssetId", index149, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AssetId")
			});
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdContentMarketPackageFingerprint", index149, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AssetId"),
				new ParameterRestriction("ContentMarket"),
				new ParameterRestriction("PackageFingerprint")
			});
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdAllSites_AppSource", index149, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("AssetId"),
				new ParameterRestriction("AppSource")
			});
			Index index150 = spsqlSchema.AddIndex("AppSourceInfo_AssetIdIsDisabled", table72, IndexType.NonClusteredNonUnique, new string[] { "AssetId", "IsDisabled" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdDisabled", index150, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("AssetId"),
				new ParameterRestriction("IsDisabled")
			});
			Index index151 = spsqlSchema.AddIndex("AppSourceInfo_AssetIdContentMarket", table72, IndexType.NonClusteredNonUnique, new string[] { "AssetId", "ContentMarket" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdGTAllSites_AppSource", index151, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterGTRestriction("AssetId"),
				new ParameterRestriction("AppSource")
			});
			Index index152 = spsqlSchema.AddIndex("AppSourceInfo_PackageFingerprint", table72, IndexType.NonClusteredNonUnique, new string[] { "PackageFingerprint", "SiteId" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint", index152, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint")
			});
			spsqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint_Holdlock", index152, TVF.LockHint.HoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint")
			});
			Index index153 = spsqlSchema.AddIndex("AppSourceInfo_AppSource", table72, IndexType.NonClusteredNonUnique, new string[] { "AppSource" });
			spsqlSchema.AddTVF("TVF_AppSourceInfo_AppSource", index153, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppSource")
			});
			spsqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint_AppSource", index152, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint"),
				new ParameterRestriction("AppSource")
			});
			Table table73 = spsqlSchema.AddTable("AppJobs", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("InstallationId", SqlDbType.UniqueIdentifier, false),
				new Column("Operation", SqlDbType.Int, false),
				new Column("IsCancelled", SqlDbType.Bit, false),
				new Column("IsManuallyCancelled", SqlDbType.Bit, false),
				new Column("IsCommitted", SqlDbType.Bit, false),
				new Column("CreationTime", SqlDbType.DateTime, false),
				new Column("JobCreatorId", SqlDbType.Int, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index154 = spsqlSchema.AddIndex("AppJobs_PK", table73, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index155 = spsqlSchema.AddIndex("AppJobs_InstallationId", table73, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "InstallationId" });
			spsqlSchema.AddTVF("TVF_AppJobs_Id", index154, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AppJobs_InstallationId", index155, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("InstallationId")
			});
			Table table74 = spsqlSchema.AddTable("AppInstallations", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("Status", SqlDbType.TinyInt, false),
				new Column("InError", SqlDbType.Bit, false),
				new Column("SourceInfoId", SqlDbType.UniqueIdentifier, false),
				new Column("PreviousSourceInfoId", SqlDbType.UniqueIdentifier, true),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("OAuthAppId", SqlDbType.NVarChar, 256, true),
				new Column("LaunchUrl", SqlDbType.NVarChar, 2080, true),
				new Column("AppWebId", SqlDbType.UniqueIdentifier, true),
				new Column("RemoteAppUrl", SqlDbType.NVarChar, 2080, true),
				new Column("CreationTime", SqlDbType.DateTime, false),
				new Column("TenantAppDataUpdateTime", SqlDbType.DateTime, true),
				new Column("TenantAppData", SqlDbType.NVarChar, -1, true),
				new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, false),
				new Column("LastJobOperation", SqlDbType.Int, false),
				new Column("WasLastJobCancelled", SqlDbType.Bit, false),
				new Column("WasLastJobManuallyCancelled", SqlDbType.Bit, false),
				new Column("IsIconHosted", SqlDbType.Bit, false),
				new Column("CreatorId", SqlDbType.Int, false),
				new Column("DisableAuthority", SqlDbType.TinyInt, false),
				new Column("AsyncDownloadAppSourceInfoId", SqlDbType.UniqueIdentifier, true),
				new Column("InstallationLocale", SqlDbType.Int, false, CultureInfo.InvariantCulture.LCID.ToString(CultureInfo.InvariantCulture)),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("QuotaCounterState", SqlDbType.TinyInt, true),
				new Column("SettingsPageUrl", SqlDbType.NVarChar, 2080, true)
			});
			Index index156 = spsqlSchema.AddIndex("AppInstallations_PK", table74, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "Id" });
			Index index157 = spsqlSchema.AddIndex("AppInstallations_WebIdSourceInfoId", table74, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId", "SourceInfoId" });
			Index index158 = spsqlSchema.AddIndex("AppInstallations_SourceInfoIdAllWebs", table74, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "SourceInfoId", "Status" });
			Index index159 = spsqlSchema.AddIndex("AppInstallations_PreviousSourceInfoId", table74, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "PreviousSourceInfoId" });
			Index index160 = spsqlSchema.AddIndex("AppInstallations_AppPrincipal", table74, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "OAuthAppId" });
			spsqlSchema.AddTVF("TVF_AppInstallations_SiteId", index156, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_Id", index156, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_WebId", index157, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_WebIdSourceInfoId", index157, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("WebId"),
				new ParameterRestriction("SourceInfoId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_SourceInfoId", index158, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SourceInfoId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_PreviousSourceInfoId", index159, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PreviousSourceInfoId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_SourceInfoId_Holdlock", index158, TVF.LockHint.HoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SourceInfoId")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_SourceInfoIdStatus", index158, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("SourceInfoId"),
				new ParameterRestriction("Status")
			});
			spsqlSchema.AddTVF("TVF_AppInstallations_AppPrincipal", index160, TVF.LockHint.HoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("OAuthAppId")
			});
			Table table75 = spsqlSchema.AddTable("AppLifecycleErrors", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("InstallationId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ErrorDetails", SqlDbType.NVarChar, -1, false)
			});
			Index index161 = spsqlSchema.AddIndex("AppLifecycleErrors_IX", table75, IndexType.ClusteredNonUnique, new string[] { "SiteId", "InstallationId" });
			spsqlSchema.AddTVF("TVF_AppLifecycleErrors_Id", index161, TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("InstallationId")
			});
			Table table76 = spsqlSchema.AddTable("AppTasks", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("TaskId", SqlDbType.UniqueIdentifier, false),
				new Column("TaskType", SqlDbType.NVarChar, 600, false),
				new Column("TaskData", SqlDbType.VarBinary, -1, false),
				new Column("PulledTime", SqlDbType.DateTime, true, "NULL"),
				new Column("FinishedTime", SqlDbType.DateTime, true, "NULL"),
				new Column("Retries", SqlDbType.Int, false, "0"),
				new Column("TaskCloneId", SqlDbType.UniqueIdentifier, true),
				new Column("EstimatedDurationMinutes", SqlDbType.Int, false),
				new Column("RegisteredTime", SqlDbType.DateTime, false),
				new Column("TimeoutTime", SqlDbType.DateTime, true),
				new Column("IsRollback", SqlDbType.Bit, false),
				new Column("TaskOperation", SqlDbType.Int, false),
				new Column("CancelledWhileInProgress", SqlDbType.Bit, false),
				new Column("LastPullerHostName", SqlDbType.NVarChar, 255, true),
				new Column("IsolationKey", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index162 = spsqlSchema.AddIndex("AppTasks_PK", table76, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "TaskId" });
			Index index163 = spsqlSchema.AddIndex("AppTasks_TaskCloneId", table76, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "TaskCloneId" });
			Index index164 = spsqlSchema.AddIndex("AppTasks_JobId", table76, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "JobId", "FinishedTime" });
			Index index165 = spsqlSchema.AddIndex("AppTasks_TimeoutTime", table76, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "PulledTime", "FinishedTime", "TimeoutTime" });
			Index index166 = spsqlSchema.AddIndex("AppTasks_Retries", table76, IndexType.NonClusteredNonUnique, new string[] { "Retries", "SiteId" });
			spsqlSchema.AddIndex("AppTasks_SiteIdJobIdRetries", table76, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "JobId", "Retries" });
			spsqlSchema.AddFKConstraint(table76, new string[] { "JobId" }, "AppJobs", new string[] { "Id" });
			spsqlSchema.AddTVF("TVF_AppTasks_TaskId", index162, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("TaskId")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_JobId", index164, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("JobId")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_JobIdFinishedTime", index164, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("JobId"),
				new ParameterRestriction("FinishedTime")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_TimeoutTimeLT", index165, TVF.LockHint.None, new Restriction[]
			{
				new ParameterLTRestriction("TimeoutTime")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_SiteId", index162, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_TaskCloneId", index163, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("TaskCloneId")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_AllSites_RetriesLessThan", index166, TVF.LockHint.None, new Restriction[]
			{
				new ParameterLEQRestriction("Retries")
			});
			spsqlSchema.AddTVF("TVF_AppTasks_JobIdRetriesGT", index166, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("JobId"),
				new ParameterGTRestriction("Retries")
			});
			Table table77 = spsqlSchema.AddTable("AppTaskDependencies", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("TaskId", SqlDbType.UniqueIdentifier, false),
				new Column("DependsOnTaskId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index167 = spsqlSchema.AddIndex("AppTaskDependencies_PK", table77, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "TaskId", "DependsOnTaskId" });
			Index index168 = spsqlSchema.AddIndex("AppTaskDependencies_DependsOnTaskId", table77, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DependsOnTaskId" });
			spsqlSchema.AddFKConstraint("AppTaskDependencies_TaskID_FK", table77, new string[] { "TaskId" }, "AppTasks", new string[] { "TaskId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spsqlSchema.AddFKConstraint(table77, new string[] { "DependsOnTaskId" }, "AppTasks", new string[] { "TaskId" });
			spsqlSchema.AddTVF("TVF_AppTaskDependencies_SiteId", index167, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_AppTaskDependencies_TaskId", index167, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("TaskId")
			});
			spsqlSchema.AddTVF("TVF_AppTaskDependencies_DependsOnTaskId", index168, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DependsOnTaskId")
			});
			Table table78 = spsqlSchema.AddTable("AppInstallationProperty", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("InstallationId", SqlDbType.UniqueIdentifier, false),
				new Column("TaskType", SqlDbType.NVarChar, 256, false),
				new Column("ValueKey", SqlDbType.NVarChar, 2080, false),
				new Column("Value", SqlDbType.NVarChar, 2080, true),
				new Column("IsolationKey", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index169 = spsqlSchema.AddIndex("AppInstallationProperty_InstallationIdTaskType", table78, IndexType.ClusteredNonUnique, new string[] { "SiteId", "InstallationId", "IsolationKey", "TaskType" });
			spsqlSchema.AddFKConstraint(table78, new string[] { "InstallationId" }, "AppInstallations", new string[] { "Id" });
			spsqlSchema.AddTVF("TVF_AppInstallationProperty_InstallationIdIsolationKeyTaskType", index169, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("InstallationId"),
				new ParameterRestriction("IsolationKey"),
				new ParameterRestriction("TaskType")
			});
			spsqlSchema.AddTVF("TVF_AppInstallationProperty_InstallationId", index169, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("InstallationId")
			});
			Table table79 = spsqlSchema.AddTable("AppResources", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("PackageFingerprint", SqlDbType.Binary, 64, false),
				new Column("LanguageCultureId", SqlDbType.Int, false),
				new Column("Name", SqlDbType.NVarChar, 520, false),
				new Column("Value", SqlDbType.NVarChar, -1, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index170 = spsqlSchema.AddIndex("AppResources_PK", table79, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "PackageFingerprint", "LanguageCultureId", "Name" });
			spsqlSchema.AddTableValuedType("tvpAppResourceEntries", new Column[]
			{
				new Column("LanguageCultureId", SqlDbType.Int, false),
				new Column("Name", SqlDbType.NVarChar, 520, false),
				new Column("Value", SqlDbType.NVarChar, -1, false)
			});
			spsqlSchema.AddTVF("TVF_AppResources_PackageFingerprint", index170, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("PackageFingerprint")
			});
			spsqlSchema.AddTVF("TVF_AppResources_PackageFingerprintLanguageCultureId", index170, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("PackageFingerprint"),
				new ParameterRestriction("LanguageCultureId"),
				new ParameterRestriction("Name"),
				new ParameterRestriction("SiteId")
			});
			Table table80 = spsqlSchema.AddTable("AppRuntimeMetadata", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("IsUpgrading", SqlDbType.Bit, false),
				new Column("IsInstalled", SqlDbType.Bit, false),
				new Column("IsKilled", SqlDbType.Bit, false),
				new Column("OAuthAppId", SqlDbType.NVarChar, 256, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index171 = spsqlSchema.AddIndex("AppRuntimeMetadata_PK", table80, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "AppInstanceId" });
			spsqlSchema.AddTVF("TVF_AppRuntimeMetadata_AppInstanceId", index171, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId")
			});
			Table table81 = spsqlSchema.AddTable("AppRuntimeSubstitutionDictionary", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("ValueKey", SqlDbType.NVarChar, 50, false),
				new Column("ValueString", SqlDbType.NVarChar, 2080, true),
				new Column("ValueWebId", SqlDbType.UniqueIdentifier, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index172 = spsqlSchema.AddIndex("AppRuntimeSubstitutionDictionary_PK", table81, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "AppInstanceId", "ValueKey" });
			spsqlSchema.AddTVF("TVF_AppRuntimeSubstitutionDictionary_AppInstanceId", index172, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId")
			});
			Table table82 = spsqlSchema.AddTable("AppRuntimeIcons", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("AppInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("IconId", SqlDbType.UniqueIdentifier, false),
				new Column("Icon", SqlDbType.VarBinary, -1, false),
				new Column("IsActive", SqlDbType.Bit, false),
				new Column("IconFormat", SqlDbType.TinyInt, false),
				new Column("PackageFingerprint", SqlDbType.VarBinary, 64, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index173 = spsqlSchema.AddIndex("AppRuntimeIcons_PK", table82, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "AppInstanceId", "IconId" });
			spsqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceId", index173, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId")
			});
			spsqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceIdIconId", index173, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId"),
				new ParameterRestriction("IconId")
			});
			Index index174 = spsqlSchema.AddIndex("AppRuntimeIcons_AppInstanceIdActive", table82, IndexType.NonClusteredUnique, new string[] { "SiteId", "AppInstanceId", "IsActive" });
			spsqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceIdActive", index174, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstanceId"),
				new ConstantRestriction("IsActive", "1")
			});
			Table table83 = spsqlSchema.AddTable("AppDatabaseMetadata", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("AppInstallationId", SqlDbType.UniqueIdentifier, false),
				new Column("DatabaseName", SqlDbType.NVarChar, 128, false),
				new Column("ReferenceId", SqlDbType.UniqueIdentifier, false),
				new Column("TargetAppId", SqlDbType.NVarChar, 256, true),
				new Column("AppSource", SqlDbType.TinyInt, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			});
			Index index175 = spsqlSchema.AddIndex("AppDatabaseMetadata_PK", table83, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "AppInstallationId" });
			spsqlSchema.AddTVF("TVF_AppDatabaseMetadata_AppInstallationId", index175, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("AppInstallationId")
			});
			Table table84 = spsqlSchema.AddTable("AppSubscriptionCosts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SubscriptionId", SqlDbType.UniqueIdentifier, false),
				new Column("Cost", SqlDbType.BigInt, false)
			});
			Index index176 = spsqlSchema.AddIndex("AppSubscriptionCosts_PK", table84, IndexType.ClusteredPrimaryKey, new string[] { "SubscriptionId" });
			spsqlSchema.AddTVF("TVF_AppSubscriptionCosts_SubscriptionId_UpdHoldLock", index176, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SubscriptionId")
			});
			Table table85 = spsqlSchema.AddTable("SiteHealthCheckResults", PartitionOptions.ShouldDelete, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("RuleId", SqlDbType.UniqueIdentifier, false),
				new Column("Status", SqlDbType.TinyInt, false),
				new Column("Message", SqlDbType.NVarChar, -1, false),
				new Column("TimeStamp", SqlDbType.DateTime, false)
			});
			spsqlSchema.AddIndex("SiteHealthCheckResults_PK", table85, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "RuleId" });
			Table table86 = spsqlSchema.AddTable("PreviewSiteRequests", PartitionOptions.ShouldDelete, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("RequestDate", SqlDbType.DateTime, false),
				new Column("Status", SqlDbType.TinyInt, false),
				new Column("RequestUpgrade", SqlDbType.Bit, false),
				new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, true),
				new Column("LastProcessDate", SqlDbType.DateTime, false, "GETUTCDATE()"),
				new Column("RetryCount", SqlDbType.Int, false, "0"),
				new Column("NewSiteId", SqlDbType.UniqueIdentifier, true),
				new Column("DestinationDbId", SqlDbType.UniqueIdentifier, true),
				new Column("SendEmail", SqlDbType.Bit, false, "0")
			});
			Index index177 = spsqlSchema.AddIndex("PreviewSiteRequests_SiteId", table86, IndexType.ClusteredPrimaryKey, new string[] { "SiteId" });
			spsqlSchema.AddTVF("TVF_PreviewSiteRequests_SiteId", index177, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddFKConstraint(table86, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table87 = spsqlSchema.AddTable("SiteUpgradeSessions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SubscriptionId", SqlDbType.VarBinary, 16, true),
				new Column("SessionId", SqlDbType.UniqueIdentifier, false, "N'00000000-0000-0000-0000-000000000000'"),
				new Column("RequestDate", SqlDbType.DateTime, false),
				new Column("SessionXML", SqlDbType.NVarChar, -1, false),
				new Column("UpgradeStatus", SqlDbType.Int, false, "0"),
				new Column("UpgradeType", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.Int, false, "0"),
				new Column("WarningCount", SqlDbType.Int, false, "0"),
				new Column("StartTime", SqlDbType.DateTime, false, "0"),
				new Column("LastUpdated", SqlDbType.DateTime, false, "0"),
				new Column("RetryCount", SqlDbType.Int, false, "0"),
				new Column("LogFileLocation", SqlDbType.NVarChar, 260, false),
				new Column("SendEmail", SqlDbType.Bit, false, "0")
			});
			Index index178 = spsqlSchema.AddIndex("SiteUpgradeSessions_Queue", table87, IndexType.ClusteredUnique, new string[] { "UpgradeStatus", "RequestDate", "SiteId" });
			Index index179 = spsqlSchema.AddIndex("SiteUpgradeSessions_SiteId", table87, IndexType.NonClusteredUnique, new string[] { "SiteId" });
			spsqlSchema.AddTVF("TVF_SiteUpgradeSessions_SiteId", index179, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddTVF("TVF_SiteUpgradeSessions_InProgress", index178, TVF.LockHint.None, new Restriction[]
			{
				new ConstantRestriction("UpgradeStatus", "1")
			});
			spsqlSchema.AddFKConstraint(table87, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			Table table88 = spsqlSchema.AddTable("SiteUserSyncQueue", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("LastAttempt", SqlDbType.DateTime, false),
				new Column("RetryCount", SqlDbType.Int, false),
				new Column("ForceSync", SqlDbType.Bit, false),
				new Column("ErrorMessage", SqlDbType.NVarChar, -1, true)
			});
			Index index180 = spsqlSchema.AddIndex("SiteUserSyncQueue_SiteId", table88, IndexType.ClusteredPrimaryKey, new string[] { "SiteId" });
			spsqlSchema.AddTVF("TVF_SiteUserSyncQueue_SiteId", index180, TVF.LockHint.UpdHoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			});
			spsqlSchema.AddFKConstraint(table88, new string[] { "SiteId" }, "AllSites", new string[] { "Id" });
			return spsqlSchema;
		}

		// Token: 0x0601F702 RID: 128770 RVA: 0x00AE8D81 File Offset: 0x00AE6F81
		public SPSqlSchema(SqlDbType partitionType)
			: base(new SqlDbType?(partitionType))
		{
		}

		// Token: 0x0601F703 RID: 128771 RVA: 0x00AE8D90 File Offset: 0x00AE6F90
		private static string GetMinValueForType(SqlDbType type)
		{
			if (type <= SqlDbType.Int)
			{
				switch (type)
				{
				case SqlDbType.BigInt:
					return "-9223372036854775808";
				case SqlDbType.Binary:
					break;
				case SqlDbType.Bit:
					return "0";
				default:
					if (type == SqlDbType.Int)
					{
						return "-2147483648";
					}
					break;
				}
			}
			else
			{
				if (type == SqlDbType.UniqueIdentifier)
				{
					return "'00000000-0000-0000-0000-000000000000'";
				}
				switch (type)
				{
				case SqlDbType.TinyInt:
					return "0";
				case SqlDbType.VarBinary:
					return "0x";
				}
			}
			return null;
		}

		// Token: 0x0601F704 RID: 128772 RVA: 0x00AE8DF8 File Offset: 0x00AE6FF8
		private string GetPagedCopyTableSql(Table table, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, string dstCols, string srcCols, int batchSize)
		{
			Index index = null;
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = new StringBuilder();
			StringBuilder stringBuilder6 = new StringBuilder();
			foreach (Index index2 in table.Indicies.Values)
			{
				if (Index.IsIndexTypeClustered(index2.Type) && Index.IsIndexTypeUnique(index2.Type))
				{
					index = index2;
					break;
				}
			}
			if (index == null)
			{
				ULS.SendTraceTag(22062852U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetPagedCopyTableSql could not get find a unique clustered index for {0}", new object[] { table.Name });
				return null;
			}
			foreach (Column column in index.Columns)
			{
				if (stringBuilder3.Length > 0)
				{
					stringBuilder3.Append(", ");
				}
				stringBuilder3.Append(column.Name);
				if (stringBuilder4.Length > 0)
				{
					stringBuilder4.Append(", ");
				}
				stringBuilder4.Append(column.Name).Append(" DESC");
			}
			foreach (Column column2 in index.Columns)
			{
				if (string.Compare(column2.Name, table.PartitionColumn.Name, StringComparison.OrdinalIgnoreCase) != 0)
				{
					string empty = string.Empty;
					string text = string.Format(CultureInfo.InvariantCulture, "@{0}Last", new object[] { column2.Name });
					string minValueForType = SPSqlSchema.GetMinValueForType(column2.BaseType);
					if (minValueForType == null)
					{
						ULS.SendTraceTag(22062853U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetPagedCopyTableSql could not get minValue for {0} (type {1})", new object[]
						{
							column2.Name,
							column2.BaseType.ToString()
						});
						return null;
					}
					list.Add(text);
					list2.Add(column2.Name);
					stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "DECLARE {0} {1} = {2}\r\n", new object[]
					{
						text,
						column2.GetTypeAsString(),
						minValueForType
					});
					if (stringBuilder5.Length > 0)
					{
						stringBuilder5.Append(",\r\n            ");
					}
					stringBuilder5.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[] { text, column2.Name });
				}
			}
			for (int i = list2.Count - 1; i >= 0; i--)
			{
				for (int j = 0; j < i; j++)
				{
					stringBuilder6.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[]
					{
						list2[j],
						list[j]
					});
					stringBuilder6.Append(" AND\r\n                ");
				}
				stringBuilder6.AppendFormat(CultureInfo.InvariantCulture, "{0} > {1}", new object[]
				{
					list2[i],
					list[i]
				});
				if (i > 0)
				{
					stringBuilder6.Append(" OR\r\n            ");
				}
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SET NOCOUNT ON\r\n\r\nDECLARE @BatchSize int = {0}\r\n{1} \r\nWHILE (NULL IS NULL)\r\nBEGIN\r\n    INSERT INTO {2}\r\n        ({3})\r\n        SELECT TOP (@BatchSize)\r\n            {4}\r\n        FROM\r\n            {5} WITH (NOLOCK, INDEX={6})\r\n        WHERE\r\n            ({7}) AND \r\n            (\r\n            {8}\r\n            )\r\n        ORDER BY\r\n            {9}\r\n    \r\n        IF (@@RowCount < @BatchSize)\r\n            BREAK\r\n    \r\n        SELECT TOP 1\r\n            {10}\r\n        FROM\r\n            (\r\n            SELECT TOP (@BatchSize)\r\n                {9}\r\n            FROM\r\n                {5} WITH (NOLOCK, INDEX={6})\r\n            WHERE\r\n                {7} AND \r\n                (\r\n                {8}\r\n                )\r\n            ORDER BY\r\n                {9}\r\n            ) AS T1\r\n        ORDER BY\r\n            {11}\r\nEND\r\n", new object[]
			{
				batchSize,
				stringBuilder2.ToString(),
				qualifiedDestinationTableName,
				dstCols,
				srcCols,
				qualifiedSourceTableName,
				index.Name,
				sqlWhere,
				stringBuilder6.ToString(),
				stringBuilder3.ToString(),
				stringBuilder5.ToString(),
				stringBuilder4.ToString()
			});
			return stringBuilder.ToString();
		}

		// Token: 0x0601F705 RID: 128773 RVA: 0x00AE923C File Offset: 0x00AE743C
		internal override string GetCopyTableSql(Table table, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, string dstCols, string srcCols, bool useBatching)
		{
			string text = string.Empty;
			if (table.Name == "SiteVersions")
			{
				if (dstCols != "SiteId,WebId,VersionId,Version,TimeStamp,UserName")
				{
					throw new InvalidOperationException();
				}
				text = string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\n;WITH MaxSiteVersions AS\r\n(SELECT\r\n    SiteId AS MSVSiteId, WebId AS MSVWebId, VersionId AS MSVVersionId, Max(Id) AS MSVId\r\nFROM\r\n    {0}\r\nWHERE \r\n    {1}\r\nGROUP BY\r\n    SiteId, WebId, VersionId)\r\nINSERT INTO\r\n    {2}\r\n    ({3})\r\nSELECT\r\n    {4}\r\nFROM\r\n    MaxSiteVersions MSV\r\nINNER JOIN\r\n    SiteVersions\r\nON\r\n    MSV.MSVSiteId = SiteId AND\r\n    MSV.MSVWebId = WebId AND\r\n    MSV.MSVVersionId = VersionId AND\r\n    MSV.MSVId = Id\r\n", new object[] { qualifiedSourceTableName, sqlWhere, qualifiedDestinationTableName, dstCols, srcCols });
			}
			else
			{
				if (!useBatching)
				{
					return null;
				}
				if (table.Name == "DocStreams")
				{
					text = this.GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 50);
				}
				else if (table.Name == "AllDocs")
				{
					text = this.GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
				}
				else if (table.Name == "AllDocVersions")
				{
					text = this.GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
				}
				else if (table.Name == "AllUserData")
				{
					text = this.GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
				}
			}
			return text;
		}

		// Token: 0x0601F706 RID: 128774 RVA: 0x00AE9350 File Offset: 0x00AE7550
		public static void GenerateDeleteProcedure(SqlSchema sch, TextWriter sw, string sprocName)
		{
			if (sch.PartitionColumnType.Value != SqlDbType.UniqueIdentifier)
			{
				throw new NotSupportedException();
			}
			sw.WriteLine("\r\nIF EXISTS (SELECT * from sys.objects where object_id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(object_id, N'IsProcedure') = 1)\r\nDROP PROCEDURE [dbo].[{0}]\r\nGO\r\nCREATE PROCEDURE dbo.{0}\r\n(\r\n    @PartitionId uniqueidentifier,\r\n    @DeleteIsForMigration bit,\r\n    @TimeoutSeconds int = NULL\r\n)\r\nAS\r\n    SET NOCOUNT ON\r\n\r\n    DECLARE @StartDTM datetime = GETUTCDATE()\r\n", sprocName);
			foreach (Table table in sch.Tables.Values)
			{
				if (Table.CanDelete(table.BackupSetting))
				{
					string text = null;
					foreach (Index index in table.Indicies.Values)
					{
						if (Index.IsIndexTypeClustered(index.Type))
						{
							text = index.Name;
						}
					}
					if (text == null)
					{
						throw new InvalidOperationException("Could not find CI to use for DELETE");
					}
					if ((table.BackupSetting & PartitionOptions.ShouldDelete) != PartitionOptions.None && (table.BackupSetting & PartitionOptions.ShouldDeleteOnlyOnMigrate) != PartitionOptions.None)
					{
						sw.WriteLine("\r\n    IF(@DeleteIsForMigration = 1)\r\n    BEGIN\r\n");
					}
					sw.WriteLine("\r\n    WHILE (1=1)\r\n    BEGIN\r\n        DELETE TOP (1000)\r\n            TBL\r\n        FROM\r\n            {0} AS TBL WITH (INDEX={1})\r\n        WHERE\r\n            TBL.{2} = @PartitionId\r\n        IF (@@ROWCOUNT = 0)\r\n            BREAK\r\n        IF (@TimeoutSeconds IS NOT NULL AND DATEDIFF(second, @StartDTM, GETUTCDATE()) > @TimeoutSeconds)\r\n            RETURN {3}\r\n    END\r\n    IF (@TimeoutSeconds IS NOT NULL AND DATEDIFF(second, @StartDTM, GETUTCDATE()) > @TimeoutSeconds)\r\n        RETURN {3}\r\n", new object[]
					{
						table.Name,
						text,
						table.PartitionColumn.Name,
						1237
					});
					if ((table.BackupSetting & PartitionOptions.ShouldDelete) != PartitionOptions.None && (table.BackupSetting & PartitionOptions.ShouldDeleteOnlyOnMigrate) != PartitionOptions.None)
					{
						sw.WriteLine("\r\n    END\r\n");
					}
				}
			}
			sw.WriteLine("\r\n    RETURN 0\r\nGO");
		}

		// Token: 0x0601F707 RID: 128775 RVA: 0x00AE94E8 File Offset: 0x00AE76E8
		public static void GenerateFindPartitionOrphans(SqlSchema sch, TextWriter sw, string sprocName)
		{
			if (sch.PartitionColumnType.Value != SqlDbType.UniqueIdentifier)
			{
				throw new NotSupportedException();
			}
			sw.WriteLine("\r\nIF EXISTS (SELECT * from sys.objects where object_id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(object_id, N'IsProcedure') = 1)\r\nDROP PROCEDURE [dbo].[{0}]\r\nGO\r\nCREATE PROCEDURE dbo.{0}\r\n(\r\n    @StartTime DATETIME,\r\n    @EndTime DATETIME,\r\n    @FetchLimit int\r\n)\r\nAS\r\n    SET NOCOUNT ON;\r\n\r\n    DECLARE @SiteIdList table (SiteId uniqueidentifier)\r\n    INSERT INTO @SiteIdList", sprocName);
			bool flag = false;
			foreach (Table table in sch.Tables.Values)
			{
				if (Table.CanDelete(table.BackupSetting))
				{
					string text = null;
					foreach (Index index in table.Indicies.Values)
					{
						if (Index.IsIndexTypeClustered(index.Type))
						{
							text = index.Name;
						}
					}
					if (text == null)
					{
						throw new InvalidOperationException("Could not find CI to use for Find Partition Orphans");
					}
					if (flag)
					{
						sw.WriteLine("\r\n    UNION");
					}
					else
					{
						flag = true;
					}
					sw.WriteLine("\r\n    SELECT DISTINCT {1} FROM {0} AS T WITH(NOLOCK, INDEX={2})\r\n    LEFT OUTER JOIN AllSites AS S WITH (NOLOCK, INDEX=Sites_Id) ON S.Id = T.{1}\r\n    WHERE S.ID IS NULL", table.Name, table.PartitionColumn.Name, text);
				}
			}
			sw.WriteLine("\r\n\r\n    SELECT DISTINCT SL.SiteId FROM @SiteIdList AS SL \r\n    LEFT OUTER JOIN AllSites AS S WITH (INDEX=Sites_Id) ON S.Id = SL.SiteId\r\n    LEFT OUTER JOIN EventCache AS EC WITH(NOLOCK, INDEX=EventCache_SiteId) ON EC.SiteId = SL.SiteId\r\n    WHERE SL.SiteId != '00000000-0000-0000-0000-000000000000' AND S.Id IS NULL AND EC.SiteId IS NULL\r\nGO");
		}

		// Token: 0x0601F708 RID: 128776 RVA: 0x00AE9618 File Offset: 0x00AE7818
		internal override void GenerateDatabaseOptions(TextWriter tw)
		{
			base.GenerateDatabaseOptions(tw);
			tw.WriteLine("\r\n--DELETE_SQL_AZURE_START\r\n\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)\r\n\r\n--DELETE_SQL_AZURE_END\r\n            ");
		}

		// Token: 0x0601F709 RID: 128777 RVA: 0x00AE962C File Offset: 0x00AE782C
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			base.GenerateSchemaForClean(sw);
			this.GenerateCustomTypes(sw, true);
			foreach (Table table in base.Tables.Values)
			{
				this.GenerateNewTable(table, sw, null, false);
			}
			this.GenerateStats(sw);
		}

		// Token: 0x0601F70A RID: 128778 RVA: 0x00AE96A0 File Offset: 0x00AE78A0
		public void GenerateStats(TextWriter tw)
		{
			foreach (string text in SPSqlSchema.NVPCollations)
			{
				Table table = base.Tables["NameValuePair_" + text];
				tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{0}]') and name = N'{0}_Value')\r\nBEGIN\r\n    DROP STATISTICS [{0}].[{0}_Value]\r\nEND", table.Name);
			}
			Table table2 = base.Tables["NameValuePair"];
			tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{0}]') and name = N'{0}_Value')\r\nBEGIN\r\n    DROP STATISTICS [{0}].[{0}_Value]\r\nEND", table2.Name);
			tw.WriteLine("\r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'DocsSiteId_NotDeleted' and object_id = object_id(N'[dbo].[AllDocs]'))\r\nBEGIN\r\n       CREATE STATISTICS DocsSiteId_NotDeleted \r\n       ON AllDocs (SiteId, DeleteTransactionId)\r\n       WHERE DeleteTransactionId = 0x WITH FULLSCAN\r\nEND\r\n \r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'UserDataListId_NotDeleted' and object_id = object_id(N'[dbo].[AllUserData]'))\r\nBEGIN\r\n       CREATE STATISTICS UserDataListId_NotDeleted \r\n       ON AllUserData (tp_SiteId, tp_DeleteTransactionId, tp_ListId)\r\n       WHERE tp_DeleteTransactionId = 0x WITH FULLSCAN\r\nEND \r\n\r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'UserDataJunctionSiteId_NotDeleted' and object_id = object_id(N'[dbo].[AllUserDataJunctions]'))\r\nBEGIN\r\n       CREATE STATISTICS UserDataJunctionSiteId_NotDeleted \r\n       ON AllUserDataJunctions (tp_SiteId, tp_DeleteTransactionId)\r\n       WHERE tp_DeleteTransactionId = 0x WITH FULLSCAN\r\nEND  ");
			foreach (Table table3 in base.Tables.Values)
			{
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				foreach (Index index in table3.Indicies.Values)
				{
					foreach (Column column in index.Columns)
					{
						if (!dictionary.ContainsKey(column.Name))
						{
							dictionary.Add(column.Name, true);
						}
					}
				}
				foreach (string text2 in dictionary.Keys)
				{
					tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{1}]') and name = N'{0}')\r\nBEGIN\r\n    CREATE STATISTICS [{0}] ON [{1}] ([{2}]) WITH FULLSCAN\r\nEND", "stat_" + table3.Name + "_" + text2, table3.Name, text2);
				}
			}
		}

		// Token: 0x0601F70B RID: 128779 RVA: 0x00AE98B0 File Offset: 0x00AE7AB0
		internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine();
			tw.WriteLine("#ifdef CLEAN_INSTALL");
			tw.WriteLine();
			base.GenerateCustomTypes(tw, dropExisting);
			tw.WriteLine();
			tw.WriteLine("#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F70C RID: 128780 RVA: 0x00AE98E8 File Offset: 0x00AE7AE8
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine();
			tw.WriteLine("#ifdef CLEAN_INSTALL");
			tw.WriteLine();
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine();
			tw.WriteLine("#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F70D RID: 128781 RVA: 0x00AE9921 File Offset: 0x00AE7B21
		internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine();
			tw.WriteLine("#ifdef CLEAN_INSTALL");
			tw.WriteLine();
			base.GenerateTVFs(tw, dropExisting);
			tw.WriteLine();
			tw.WriteLine("#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F70E RID: 128782 RVA: 0x00AE9959 File Offset: 0x00AE7B59
		internal override void GenerateRoles(TextWriter tw)
		{
			tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint ContentDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='minc' />\r\n///----------------------------------------------------------------------------\r\n");
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateRoles(tw);
			tw.WriteLine("\r\n#endif");
			tw.WriteLine();
		}

		// Token: 0x0601F70F RID: 128783 RVA: 0x00AE9989 File Offset: 0x00AE7B89
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
		{
			this.AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
		}

		// Token: 0x0601F710 RID: 128784 RVA: 0x00AE9998 File Offset: 0x00AE7B98
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
		{
			tvfName = tvfName.Substring(4);
			int num = tvfName.IndexOf('_');
			string text = tvfName.Substring(0, num);
			string text2 = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
			base.AddTVFWithUnionAllForLastParam(text, text2, idx, ciIndexForUnion, lockHints, args);
		}

		// Token: 0x0601F711 RID: 128785 RVA: 0x00AE99E2 File Offset: 0x00AE7BE2
		public void AddDocsUrlConstraint(Table tbl, string siteIdCol, string urlCol)
		{
		}

		// Token: 0x0601F712 RID: 128786 RVA: 0x00AE99E4 File Offset: 0x00AE7BE4
		public void AddDeleteTransactionConstraint(Table tblA, string siteIdCol, string delTransCol, string tblRecycleBinName)
		{
			base.AddFKConstraint(tblA, new string[] { siteIdCol, delTransCol }, new string[] { delTransCol, "<> 0x" }, tblRecycleBinName, new string[] { "SiteId", "EffectiveDeleteTransactionId" }, null);
		}

		// Token: 0x0601F713 RID: 128787 RVA: 0x00AE9A37 File Offset: 0x00AE7C37
		public void AddLevelConstraint(Table tbl, string levelCol)
		{
			base.AddRangeConstraint(tbl, levelCol, Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPFileLevel"));
		}

		// Token: 0x04019CD2 RID: 105682
		private const int V_STORE_MAX_MODIFIEDBY = 255;

		// Token: 0x04019CD3 RID: 105683
		private const int V_STORE_MAX_PERMMASKGROUPID = 32;

		// Token: 0x04019CD4 RID: 105684
		private const int V_STORE_ALLUSERDATA_SPARSE_COLS = 5016;

		// Token: 0x04019CD5 RID: 105685
		private const int V_STORE_ALLUSERDATA_COLS = 5053;

		// Token: 0x04019CD6 RID: 105686
		public const string MEETINGS_COL_ISORPHANED = "bit1";

		// Token: 0x04019CD7 RID: 105687
		public const string MEETINGS_COL_ISEXCEPTION = "bit2";

		// Token: 0x04019CD8 RID: 105688
		public const string MEETINGS_COL_HASRECURRENCE = "bit3";

		// Token: 0x04019CD9 RID: 105689
		public const string MEETINGS_COL_ALLDAYEVENT = "bit4";

		// Token: 0x04019CDA RID: 105690
		public const string MEETINGS_COL_STARTDATE = "datetime1";

		// Token: 0x04019CDB RID: 105691
		public const string MEETINGS_COL_ENDDATE = "datetime2";

		// Token: 0x04019CDC RID: 105692
		public const string MEETINGS_COL_RECURRENCEID = "datetime3";

		// Token: 0x04019CDD RID: 105693
		public const string MEETINGS_COL_DTSTAMP = "datetime4";

		// Token: 0x04019CDE RID: 105694
		public const string MEETINGS_COL_SUPPRESSUNTIL = "datetime5";

		// Token: 0x04019CDF RID: 105695
		public const string MEETINGS_COL_ATTENDEES_ASSIGNEDTO = "int1";

		// Token: 0x04019CE0 RID: 105696
		public const string MEETINGS_COL_EVENTTYPE = "int1";

		// Token: 0x04019CE1 RID: 105697
		public const string MEETINGS_COL_DURATION = "int2";

		// Token: 0x04019CE2 RID: 105698
		public const string MEETINGS_COL_TIMEZONEID = "int3";

		// Token: 0x04019CE3 RID: 105699
		public const string MEETINGS_COL_ISDETACHED = "int4";

		// Token: 0x04019CE4 RID: 105700
		public const string MEETINGS_COL_SEQUENCE = "int5";

		// Token: 0x04019CE5 RID: 105701
		public const string MEETINGS_COL_ORGANIZER = "int6";

		// Token: 0x04019CE6 RID: 105702
		public const string MEETINGS_COL_RECURRENCEDATA = "ntext1";

		// Token: 0x04019CE7 RID: 105703
		public const string MEETINGS_COL_RRULE = "ntext2";

		// Token: 0x04019CE8 RID: 105704
		public const string MEETINGS_COL_EXRULE = "ntext3";

		// Token: 0x04019CE9 RID: 105705
		public const string MEETINGS_COL_EVENTUID = "nvarchar1";

		// Token: 0x04019CEA RID: 105706
		public const string MEETINGS_COL_LOCATION = "nvarchar3";

		// Token: 0x04019CEB RID: 105707
		public const string MEETINGS_COL_EVENTURL = "nvarchar4";

		// Token: 0x04019CEC RID: 105708
		public const string MEETINGS_COL_EVENTURLDISPLAY = "nvarchar5";

		// Token: 0x04019CED RID: 105709
		public const string MEETINGS_COL_SERIESGUID = "uniqueidentifier1";

		// Token: 0x04019CEE RID: 105710
		public static readonly string[] NVPCollations = new string[]
		{
			"Albanian_CI_AS", "Arabic_CI_AS", "Chinese_Simplified_Pinyin_100_CI_AS", "Chinese_PRC_Stroke_CI_AS", "Chinese_Taiwan_Bopomofo_CI_AS", "Chinese_Taiwan_Stroke_CI_AS", "Croatian_CI_AS", "Cyrillic_General_CI_AS", "Czech_CI_AS", "Danish_Norwegian_CI_AS",
			"Estonian_CI_AS", "Finnish_Swedish_CI_AS", "French_CI_AS", "Georgian_Modern_Sort_CI_AS", "German_PhoneBook_CI_AS", "Greek_CI_AS", "Hebrew_CI_AS", "Hindi_CI_AS", "Hungarian_CI_AS", "Hungarian_Technical_CI_AS",
			"Icelandic_CI_AS", "Japanese_CI_AS", "Japanese_Unicode_CI_AS", "Korean_Wansung_CI_AS", "Korean_Wansung_Unicode_CI_AS", "Latin1_General_CI_AS", "Latvian_CI_AS", "Lithuanian_CI_AS", "Lithuanian_Classic_CI_AS", "Traditional_Spanish_CI_AS",
			"Modern_Spanish_CI_AS", "Polish_CI_AS", "Romanian_CI_AS", "Slovak_CI_AS", "Slovenian_CI_AS", "Thai_CI_AS", "Turkish_CI_AS", "Ukrainian_CI_AS", "Vietnamese_CI_AS", "Azeri_Cyrillic_90_CI_AS",
			"Azeri_Latin_90_CI_AS", "Chinese_Hong_Kong_Stroke_90_CI_AS", "Divehi_90_CI_AS", "Indic_General_90_CI_AS", "Kazakh_90_CI_AS", "Macedonian_FYROM_90_CI_AS", "Syriac_90_CI_AS", "Tatar_90_CI_AS", "Uzbek_Latin_90_CI_AS"
		};

		// Token: 0x04019CEF RID: 105711
		private static readonly SqlDbType[] s_rgtypCols = new SqlDbType[]
		{
			SqlDbType.Bit,
			SqlDbType.DateTime,
			SqlDbType.Float,
			SqlDbType.Int,
			SqlDbType.NText,
			SqlDbType.NVarChar,
			SqlDbType.Variant,
			SqlDbType.UniqueIdentifier
		};

		// Token: 0x04019CF0 RID: 105712
		private static readonly int[] s_rgiAbundances = new int[] { 1000, 550, 550, 750, 262, 262, 262, 350 };

		// Token: 0x04019CF1 RID: 105713
		private static readonly string[] s_rgNonSqlTypCols = new string[] { "geography" };

		// Token: 0x04019CF2 RID: 105714
		private static readonly int[] s_rgiNonSqlAbundances = new int[] { 2 };

		// Token: 0x04019CF3 RID: 105715
		private static SPSqlSchema s_schema15 = SPSqlSchema.BuildSchema15();

		// Token: 0x04019CF4 RID: 105716
		private static SPSqlSchema s_schemaUpgraded = SPSqlSchema.BuildSchemaUpgraded();

		// Token: 0x04019CF5 RID: 105717
		private static SPSqlSchema s_schemaLatest = SPSqlSchema.BuildSchemaLatest();
	}
}
