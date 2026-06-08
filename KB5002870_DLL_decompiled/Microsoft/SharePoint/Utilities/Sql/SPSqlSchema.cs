using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPSqlSchema : SqlSchema
{
	private const int V_STORE_MAX_MODIFIEDBY = 255;

	private const int V_STORE_MAX_PERMMASKGROUPID = 32;

	private const int V_STORE_ALLUSERDATA_SPARSE_COLS = 5016;

	private const int V_STORE_ALLUSERDATA_COLS = 5053;

	public const string MEETINGS_COL_ISORPHANED = "bit1";

	public const string MEETINGS_COL_ISEXCEPTION = "bit2";

	public const string MEETINGS_COL_HASRECURRENCE = "bit3";

	public const string MEETINGS_COL_ALLDAYEVENT = "bit4";

	public const string MEETINGS_COL_STARTDATE = "datetime1";

	public const string MEETINGS_COL_ENDDATE = "datetime2";

	public const string MEETINGS_COL_RECURRENCEID = "datetime3";

	public const string MEETINGS_COL_DTSTAMP = "datetime4";

	public const string MEETINGS_COL_SUPPRESSUNTIL = "datetime5";

	public const string MEETINGS_COL_ATTENDEES_ASSIGNEDTO = "int1";

	public const string MEETINGS_COL_EVENTTYPE = "int1";

	public const string MEETINGS_COL_DURATION = "int2";

	public const string MEETINGS_COL_TIMEZONEID = "int3";

	public const string MEETINGS_COL_ISDETACHED = "int4";

	public const string MEETINGS_COL_SEQUENCE = "int5";

	public const string MEETINGS_COL_ORGANIZER = "int6";

	public const string MEETINGS_COL_RECURRENCEDATA = "ntext1";

	public const string MEETINGS_COL_RRULE = "ntext2";

	public const string MEETINGS_COL_EXRULE = "ntext3";

	public const string MEETINGS_COL_EVENTUID = "nvarchar1";

	public const string MEETINGS_COL_LOCATION = "nvarchar3";

	public const string MEETINGS_COL_EVENTURL = "nvarchar4";

	public const string MEETINGS_COL_EVENTURLDISPLAY = "nvarchar5";

	public const string MEETINGS_COL_SERIESGUID = "uniqueidentifier1";

	public static readonly string[] NVPCollations = new string[49]
	{
		"Albanian_CI_AS", "Arabic_CI_AS", "Chinese_Simplified_Pinyin_100_CI_AS", "Chinese_PRC_Stroke_CI_AS", "Chinese_Taiwan_Bopomofo_CI_AS", "Chinese_Taiwan_Stroke_CI_AS", "Croatian_CI_AS", "Cyrillic_General_CI_AS", "Czech_CI_AS", "Danish_Norwegian_CI_AS",
		"Estonian_CI_AS", "Finnish_Swedish_CI_AS", "French_CI_AS", "Georgian_Modern_Sort_CI_AS", "German_PhoneBook_CI_AS", "Greek_CI_AS", "Hebrew_CI_AS", "Hindi_CI_AS", "Hungarian_CI_AS", "Hungarian_Technical_CI_AS",
		"Icelandic_CI_AS", "Japanese_CI_AS", "Japanese_Unicode_CI_AS", "Korean_Wansung_CI_AS", "Korean_Wansung_Unicode_CI_AS", "Latin1_General_CI_AS", "Latvian_CI_AS", "Lithuanian_CI_AS", "Lithuanian_Classic_CI_AS", "Traditional_Spanish_CI_AS",
		"Modern_Spanish_CI_AS", "Polish_CI_AS", "Romanian_CI_AS", "Slovak_CI_AS", "Slovenian_CI_AS", "Thai_CI_AS", "Turkish_CI_AS", "Ukrainian_CI_AS", "Vietnamese_CI_AS", "Azeri_Cyrillic_90_CI_AS",
		"Azeri_Latin_90_CI_AS", "Chinese_Hong_Kong_Stroke_90_CI_AS", "Divehi_90_CI_AS", "Indic_General_90_CI_AS", "Kazakh_90_CI_AS", "Macedonian_FYROM_90_CI_AS", "Syriac_90_CI_AS", "Tatar_90_CI_AS", "Uzbek_Latin_90_CI_AS"
	};

	private static readonly SqlDbType[] s_rgtypCols = new SqlDbType[8]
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

	private static readonly int[] s_rgiAbundances = new int[8] { 1000, 550, 550, 750, 262, 262, 262, 350 };

	private static readonly string[] s_rgNonSqlTypCols = new string[1] { "geography" };

	private static readonly int[] s_rgiNonSqlAbundances = new int[1] { 2 };

	private static SPSqlSchema s_schema15 = BuildSchema15();

	private static SPSqlSchema s_schemaUpgraded = BuildSchemaUpgraded();

	private static SPSqlSchema s_schemaLatest = BuildSchemaLatest();

	public static SPSqlSchema Schema15 => s_schema15;

	public static SPSqlSchema SchemaUpgraded => s_schemaUpgraded;

	public static SPSqlSchema SchemaLatest => s_schemaLatest;

	internal override bool SynchronizeCopy => true;

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return copyType == SqlPartitionType.SiteId;
	}

	internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ColumnCollection cols, params Restriction[] args)
	{
		AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, cols, args);
	}

	internal override void AddTVF(string tvfName, Index idx, ColumnCollection cols, params Restriction[] args)
	{
		AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, cols, args);
	}

	internal static SPSqlSchema GetSchemaForVersion(Version ver, SPSqlSchema schema = null, TextWriter tw = null)
	{
		if (schema == null)
		{
			schema = (SPSqlSchema)Schema15.Copy();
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
			SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP().UpdateSchema(schema, tw);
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
			SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(updateIfExisting: true).UpdateSchema(schema, tw);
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

	private static SPSqlSchema ApplyUpgradeActions(TextWriter tw)
	{
		SPSqlSchema schema = (SPSqlSchema)Schema15.Copy();
		return GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue), schema, tw);
	}

	private static SPSqlSchema BuildSchemaUpgraded()
	{
		return ApplyUpgradeActions(null);
	}

	private static SPSqlSchema BuildSchemaLatest()
	{
		SPSqlSchema sPSqlSchema = BuildSchemaUpgraded();
		StringBuilder stringBuilder = new StringBuilder();
		sPSqlSchema.AddDefaultRoles();
		stringBuilder.Append("\r\n-- Grant DELETE on WebPartLists table\r\nGRANT DELETE ON [dbo].[WebPartLists] TO [SPDataAccess]");
		stringBuilder.Append("\r\n-- Grant UPDATE on Sites view\r\nGRANT UPDATE ON [dbo].[Sites] TO [SPDataAccess]");
		stringBuilder.Append("\r\n-- Grant UPDATE on UserData view\r\nGRANT UPDATE ON [dbo].[UserData] TO [SPDataAccess]");
		stringBuilder.Append("\r\n-- Grant UPDATE on AllUserData table\r\nGRANT UPDATE ON [dbo].[AllUserData] TO [SPDataAccess]");
		stringBuilder.Append("\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = 'DBO'\r\n    AND TABLE_TYPE <> 'View'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        \r\n        -- Grant INSERT and DELETE on NVP tables\r\n        -- Grant INSERT on other tables\r\n        IF (@objname LIKE 'NameValuePair%')\r\n            SET @query = 'GRANT INSERT,DELETE ON [dbo].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n        ELSE\r\n            SET @query = 'GRANT INSERT ON [dbo].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c");
		stringBuilder.Append("\r\n-- Grant create table permission\r\nGRANT CREATE TABLE TO [SPDataAccess]");
		sPSqlSchema.Roles["SPDataAccess"].AddPermission(stringBuilder);
		return sPSqlSchema;
	}

	private static SPSqlSchema BuildSchema15()
	{
		SPSqlSchema sPSqlSchema = new SPSqlSchema(SqlDbType.UniqueIdentifier);
		CustomType t = sPSqlSchema.AddCustomType("tSystemID", SqlDbType.VarBinary, 512);
		CustomType customType = sPSqlSchema.AddCustomType("tPermMask", SqlDbType.BigInt);
		CustomType customType2 = sPSqlSchema.AddCustomType("tContentTypeId", SqlDbType.VarBinary, 512);
		CustomType t2 = sPSqlSchema.AddCustomType("tCompressedString", SqlDbType.VarBinary, -1);
		CustomType t3 = sPSqlSchema.AddCustomType("tCompressedBinary", SqlDbType.VarBinary, -1);
		sPSqlSchema.AddTableValuedType("tvpBlobData", new Column("Data", SqlDbType.VarBinary, -1, nullable: true), new Column("Offset", SqlDbType.BigInt, nullable: true), new Column("Length", SqlDbType.BigInt, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpLinkData", new Column("LinkNumber", SqlDbType.Int, nullable: true), new Column("TargetDirName", SqlDbType.NVarChar, 256, nullable: true), new Column("TargetLeafName", SqlDbType.NVarChar, 128, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: true), new Column("Security", SqlDbType.TinyInt, nullable: true), new Column("Dynamic", SqlDbType.TinyInt, nullable: true), new Column("ServerRel", SqlDbType.Bit, nullable: true), new Column("Search", SqlDbType.NVarChar, -1, nullable: true), new Column("WebPartId", SqlDbType.UniqueIdentifier, nullable: true), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column("GuidValue", SqlDbType.UniqueIdentifier, nullable: false));
		sPSqlSchema.AddTableValuedType("tvpArrayOfInts", new Column("IntValue", SqlDbType.Int, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpArrayOfBigInts", new Column("BigIntValue", SqlDbType.BigInt, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpArrayOfBits", new Column("BitValue", SqlDbType.Bit, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpBSNMetadata", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Partition", SqlDbType.TinyInt, nullable: true), new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("StreamId", SqlDbType.BigInt, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: true), new Column("Size", SqlDbType.Int, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpBSNMetadata2", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Partition", SqlDbType.TinyInt, nullable: true), new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("StreamId", SqlDbType.BigInt, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: true), new Column("Size", SqlDbType.Int, nullable: true), new Column("Expiration", SqlDbType.DateTime, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpCopyStreamMetadata2", new Column("SrcDocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SrcHistVersion", SqlDbType.Int, nullable: false), new Column("SrcLevel", SqlDbType.TinyInt, nullable: false), new Column("DestDocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DestHistVersion", SqlDbType.Int, nullable: false), new Column("DestLevel", SqlDbType.TinyInt, nullable: false));
		sPSqlSchema.AddTableValuedType("tvpDeleteTransactionData", new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpStreamMetadata2", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("HistVersion", SqlDbType.Int, nullable: true), new Column("Level", SqlDbType.TinyInt, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpStreamData", new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("Data", SqlDbType.VarBinary, -1, nullable: true), new Column("Offset", SqlDbType.BigInt, nullable: true), new Column("Length", SqlDbType.BigInt, nullable: true), new Column("RbsId", SqlDbType.VarBinary, 64, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpArrayOfStrings", new Column("StringValue", SqlDbType.NVarChar, -1, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpLastItemModified", new Column("ArrayIndex", SqlDbType.Int, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: false));
		sPSqlSchema.AddTableValuedType("tvpArrayOfBinary", new Column("BinaryValue", SqlDbType.VarBinary, -1, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpScopeInfo", new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpSiteUrls2", new Column("HostHeader", SqlDbType.NVarChar, 128, nullable: false), new Column("Scheme", SqlDbType.NVarChar, 5, nullable: false), new Column("UrlZone", SqlDbType.TinyInt, nullable: false), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		Table table = sPSqlSchema.AddTable("AllDocs", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("ParentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DoclibRowId", SqlDbType.Int, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: false), new Column("SortBehavior", SqlDbType.TinyInt, nullable: false, "V_DOCSTORE_FILE_TYPE"), new Column("Size", SqlDbType.Int, nullable: true), new ComputedColumn("ETagVersion", "\r\n                    CASE\r\n                        WHEN InternalVersion IS NULL\r\n                            THEN NULL\r\n                        ELSE\r\n                            ((InternalVersion + (BumpVersion * LEVEL_MAX)) / LEVEL_MAX)\r\n                    END"), new ComputedColumn("EffectiveVersion", "\r\n                    CASE\r\n                        WHEN InternalVersion IS NULL\r\n                            THEN NULL\r\n                        ELSE\r\n                            InternalVersion + (BumpVersion * LEVEL_MAX)\r\n                    END"), new Column("InternalVersion", SqlDbType.Int, nullable: true), new Column("ContentVersion", SqlDbType.Int, nullable: false, "0"), new Column("NextBSN", SqlDbType.BigInt, nullable: true), new Column("MetadataNextBSN", SqlDbType.BigInt, nullable: true), new Column("StreamSchema", SqlDbType.TinyInt, nullable: true), new ComputedColumn("HasStream", "\r\n                     CASE\r\n                        WHEN \r\n                            Type = V_DOCSTORE_FILE_TYPE AND\r\n                            ((DocFlags & DF_CANHAVESTREAM) = DF_CANHAVESTREAM) AND\r\n                            SetupPath IS NULL OR (SetupPath IS NOT NULL AND\r\n                            ((DocFlags & DF_CONTENTUNGHOSTED) = DF_CONTENTUNGHOSTED))\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END"), new Column("BumpVersion", SqlDbType.TinyInt, nullable: false, "0", "DF_AllDocs_BumpVer_DefValue"), new Column("UIVersion", SqlDbType.Int, nullable: false, "MAX_MINORVERSION", "DEFAULT_UIVersion"), new ComputedColumn("Dirty", "CASE WHEN BumpVersion <> 0 THEN CAST(1 as bit) ELSE CAST(0 as bit) END"), new Column("ListDataDirty", SqlDbType.Bit, nullable: false, "0"), new Column("DocFlags", SqlDbType.Int, nullable: true), new Column("ThicketFlag", SqlDbType.Bit, nullable: true, "0"), new Column("CharSet", SqlDbType.Int, nullable: true), new Column("ProgId", SqlDbType.NVarChar, 255, nullable: true), new Column("TimeCreated", SqlDbType.DateTime, nullable: false), new Column("TimeLastModified", SqlDbType.DateTime, nullable: false), new Column("NextToLastTimeModified", SqlDbType.DateTime, nullable: true), new Column("MetaInfoTimeLastModified", SqlDbType.DateTime, nullable: true), new Column("TimeLastWritten", SqlDbType.DateTime, nullable: true), new Column("SetupPathVersion", SqlDbType.TinyInt, nullable: false, "V_DEFAULT_SETUPPATHVERSION", "setuppathversion_default"), new Column("SetupPath", SqlDbType.NVarChar, 255, nullable: true), new Column("SetupPathUser", SqlDbType.NVarChar, 255, nullable: true), new Column("CheckoutUserId", SqlDbType.Int, nullable: true), new Column("DraftOwnerId", SqlDbType.Int, nullable: true), new Column("CheckoutDate", SqlDbType.DateTime, nullable: true), new Column("CheckoutExpires", SqlDbType.DateTime, nullable: true), new Column("VersionCreatedSinceSTCheckout", SqlDbType.Bit, nullable: false, "0"), new ComputedColumn("LTCheckoutUserId", "\r\n                    CASE\r\n                        WHEN DocFlags & DF_LTCHECKOUT = DF_LTCHECKOUT\r\n                        THEN CheckoutUserId\r\n                        ELSE NULL\r\n                    END"), new Column("CheckinComment", SqlDbType.NVarChar, 1023, nullable: true), new ComputedColumn("IsCheckoutToLocal", "\r\n                    CASE\r\n                        WHEN DocFlags & DF_LTCHECKOUTTOLOCAL = DF_LTCHECKOUTTOLOCAL\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END"), new Column("VirusVendorID", SqlDbType.Int, nullable: true), new Column("VirusStatus", SqlDbType.TinyInt, nullable: true), new SparseColumn("VirusInfo", SqlDbType.NVarChar, 255), new Column("VirusInfoEx", SqlDbType.VarBinary, -1, nullable: true), new Column("MetaInfo", t3, nullable: true), new Column("MetaInfoSize", SqlDbType.Int, nullable: true), new Column("MetaInfoVersion", SqlDbType.Int, nullable: false, "1"), new Column("UnVersionedMetaInfo", t3, nullable: true), new Column("UnVersionedMetaInfoSize", SqlDbType.Int, nullable: true), new Column("UnVersionedMetaInfoVersion", SqlDbType.Int, nullable: true), new Column("WelcomePageUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("WelcomePageParameters", SqlDbType.NVarChar, -1, nullable: true), new Column("IsCurrentVersion", SqlDbType.Bit, nullable: false, "1"), new Column("AuditFlags", SqlDbType.Int, nullable: true), new Column("InheritAuditFlags", SqlDbType.Int, nullable: true), new ComputedColumn("UIVersionString", "\r\n                    CAST(Major(UIVersion) AS nvarchar) + '.' + CAST(Minor(UIVersion)AS nvarchar)"), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BuildDependencySet", SqlDbType.VarBinary, -1, nullable: true), new Column("ParentVersion", SqlDbType.Int, nullable: true), new ComputedColumn("ParentVersionString", "\r\n                    CAST(Major(ParentVersion) AS nvarchar) + '.' + CAST(Minor(ParentVersion) AS nvarchar)"), new Column("TransformerId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ParentLeafName", SqlDbType.NVarChar, 260, nullable: true), new Column("CtoOffset", SqlDbType.SmallInt, nullable: true), new ComputedColumn("Extension", "\r\n                    CASE\r\n                        WHEN\r\n                            CHARINDEX(N'.', LeafName COLLATE Latin1_General_BIN) > 0\r\n                                THEN RIGHT(LeafName,\r\n                                    CHARINDEX(N'.', REVERSE(LeafName)\r\n                                    COLLATE Latin1_General_BIN)-1)\r\n                        ELSE N''\r\n                    END"), new ComputedColumn("ExtensionForFile", "\r\n                    CASE\r\n                        WHEN Type = 0 AND\r\n                            CHARINDEX(N'.', LeafName COLLATE Latin1_General_BIN) > 0\r\n                                THEN RIGHT(LeafName,\r\n                                    CHARINDEX(N'.', REVERSE(LeafName)\r\n                                    COLLATE Latin1_General_BIN)-1)\r\n                        ELSE N''\r\n                    END"), new Column("ItemChildCount", SqlDbType.Int, nullable: false, "0"), new Column("FolderChildCount", SqlDbType.Int, nullable: false, "0"), new Column("FileFormatMetaInfo", SqlDbType.VarBinary, -1, nullable: true), new Column("FileFormatMetaInfoSize", SqlDbType.Int, nullable: false, "0"), new Column("FFMConsistent", SqlDbType.Bit, nullable: true), new Column("ListSchemaVersion", SqlDbType.Int, nullable: true), new Column("ClientId", SqlDbType.VarBinary, 16, nullable: true));
		Index idx = sPSqlSchema.AddIndex("AllDocs_Url", table, IndexType.NonClusteredUnique, "SiteId", "DeleteTransactionId", "DirName", "LeafName", "Level");
		Index index = sPSqlSchema.AddIndex("AllDocs_ParentId", table, IndexType.ClusteredPrimaryKey, "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level");
		Index idx2 = sPSqlSchema.AddIndex("Docs_IdLevelUnique", table, IndexType.NonClusteredUnique, "SiteId", "Id", "Level");
		sPSqlSchema.AddFilteredIndex("Docs_SiteDirLeafLevelUniqueFilteredDirty", table, IndexType.NonClusteredUnique, FillFactor.Default, new string[4] { "SiteId", "DirName", "LeafName", "Level" }, null, null, "DeleteTransactionId = 0x AND ListDataDirty = 1");
		sPSqlSchema.AddTVF("TVF_AllDocs_ALL", index, new ConstantAllRestriction());
		sPSqlSchema.AddTVF("TVF_AllDocs_Site", index, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllDocs_SiteDelTransId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_AllDocs_CI", index, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("ParentId"), new ParameterRestriction("Id"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_Site", index, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Docs_DirLeafLike", idx, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"), new ParameterLikeRestriction("LeafName"));
		sPSqlSchema.AddTVF("TVF_Docs_Url", idx, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead | TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"));
		sPSqlSchema.AddTVF("TVF_Docs_Url_Level", idx, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_Url_LevelLT", idx, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"), new ParameterLTRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_AllDocs_Url_Level", idx, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_AllDocs_DelIdDirNameEqLike", idx, index, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_AllDocs_DelIdPId", index, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("ParentId"));
		sPSqlSchema.AddTVF("TVF_AllDocs_DelIdDirName", idx, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_AllDocs_DelIdUrl", idx, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"));
		sPSqlSchema.AddTVF("TVF_AllDocs_DelIdUrlLevel", idx, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_CI", index, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("Id"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_PId_DId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_Docs_PIdDIdLevelLT", index, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("Id"), new ParameterLTRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_PIdDIdLevelLEQ", index, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("Id"), new ParameterLEQRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_PId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"));
		sPSqlSchema.AddTVF("TVF_DeletedDocs_PId", index, new ParameterRestriction("SiteId"), new ConstantNotEqRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_Docs_DirNameEqLike", idx, index, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_Docs_DirNameLike", idx, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterLikeRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_AllDocs_DelIdDirNameLike", idx, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterLikeRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_DeletedDocs_DirName", idx, new ParameterRestriction("SiteId"), new ConstantNotEqRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_DeletedDocs_DirNameLike", idx, new ParameterRestriction("SiteId"), new ConstantNotEqRestriction("DeleteTransactionId", "0x"), new ParameterLikeRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_Docs_DirName", idx, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_Docs_Id", idx2, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_Docs_Id_Level", idx2, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("Id"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Docs_Id_LevelLT", idx2, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("Id"), new ParameterLTRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_AllDocs_Id", idx2, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllDocs_Id_Level", idx2, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("Level"));
		sPSqlSchema.AddRangeConstraint(table, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
		sPSqlSchema.AddFKConstraint(table, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddRangeConstraint(table, "Type", new string[5] { "0", "1", "2", "3", "128" });
		sPSqlSchema.AddRangeConstraint(table, "SortBehavior", new string[5] { "0", "1", "2", "3", "128" });
		sPSqlSchema.AddRangeConstraint(table, "SetupPathVersion", new string[10] { "2", "3", "4", "5", "6", "7", "8", "9", "10", "15" });
		sPSqlSchema.AddDeleteTransactionConstraint(table, "SiteId", "DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "CheckoutUserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "DraftOwnerId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddLevelConstraint(table, "Level");
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "ScopeId" }, "Perms", new string[2] { "SiteId", "ScopeId" });
		sPSqlSchema.AddFKConstraint(table, new string[2] { "SiteId", "ParentId" }, new string[2] { "ParentId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllDocs", new string[2] { "SiteId", "Id" }, null);
		sPSqlSchema.AddFKConstraint(table, new string[6] { "SiteId", "IsCurrentVersion", "DeleteTransactionId", "ListId", "DoclibRowId", "Level" }, "AllUserData", new string[6] { "tp_SiteId", "tp_IsCurrentVersion", "tp_DeleteTransactionId", "tp_ListId", "tp_Id", "tp_Level" });
		List<Column> list = new List<Column>(5053);
		list.Add(new Column("tp_ID", SqlDbType.Int, nullable: false));
		list.Add(new Column("tp_ListId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("tp_RowOrdinal", SqlDbType.TinyInt, nullable: false, "0"));
		list.Add(new Column("tp_Version", SqlDbType.Int, nullable: false));
		list.Add(new Column("tp_Author", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_Editor", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_Modified", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("tp_Created", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("tp_Ordering", SqlDbType.VarChar, 512, nullable: true));
		list.Add(new Column("tp_ThreadIndex", SqlDbType.VarBinary, 512, nullable: true));
		list.Add(new Column("tp_HasAttachment", SqlDbType.Bit, nullable: false, "0"));
		list.Add(new Column("tp_ModerationStatus", SqlDbType.Int, nullable: false, "0"));
		list.Add(new Column("tp_IsCurrent", SqlDbType.Bit, nullable: false, "1"));
		list.Add(new Column("tp_ItemOrder", SqlDbType.Float, nullable: true));
		list.Add(new Column("tp_InstanceID", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_GUID", SqlDbType.UniqueIdentifier, nullable: false, "NEWID()"));
		list.Add(new Column("tp_CopySource", SqlDbType.NVarChar, 260, nullable: true, "NULL"));
		list.Add(new Column("tp_HasCopyDestinations", SqlDbType.Bit, nullable: true, "0"));
		list.Add(new Column("tp_AuditFlags", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_InheritAuditFlags", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_Size", SqlDbType.Int, nullable: false, "0"));
		list.Add(new Column("tp_WorkflowVersion", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_WorkflowInstanceID", SqlDbType.UniqueIdentifier, nullable: true));
		list.Add(new Column("tp_ParentId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("tp_DocId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"));
		list.Add(new Column("tp_ContentTypeId", customType2, nullable: true));
		list.Add(new Column("tp_Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"));
		list.Add(new Column("tp_IsCurrentVersion", SqlDbType.Bit, nullable: false, "CONVERT(bit,1)"));
		list.Add(new Column("tp_UIVersion", SqlDbType.Int, nullable: false, "MAX_MINORVERSION", "AllUserData_DEFAULT_UIVersion"));
		list.Add(new Column("tp_CalculatedVersion", SqlDbType.Int, nullable: false, "0", "AllUserData_DEFAULT_CalculatedVersion"));
		list.Add(new ComputedColumn("tp_UIVersionString", "\r\n                    CAST(Major(tp_UIVersion) AS nvarchar) + '.' + CAST(Minor(tp_UIVersion) AS nvarchar)"));
		list.Add(new Column("tp_DraftOwnerId", SqlDbType.Int, nullable: true, "NULL"));
		list.Add(new Column("tp_CheckoutUserId", SqlDbType.Int, nullable: true, "NULL"));
		list.Add(new Column("tp_AppAuthor", SqlDbType.Int, nullable: true));
		list.Add(new Column("tp_AppEditor", SqlDbType.Int, nullable: true));
		for (int i = 0; i < s_rgtypCols.Length; i++)
		{
			string empty = string.Empty;
			int size = 0;
			SqlDbType sqlDbType = s_rgtypCols[i];
			switch (sqlDbType)
			{
			case SqlDbType.NText:
				empty = "ntext";
				sqlDbType = SqlDbType.NVarChar;
				size = -1;
				break;
			case SqlDbType.Variant:
				empty = "sql_variant";
				break;
			case SqlDbType.NVarChar:
				empty = "nvarchar";
				size = 255;
				break;
			default:
				empty = sqlDbType.ToString().ToLowerInvariant();
				break;
			}
			int num = s_rgiAbundances[i];
			for (int j = 1; j <= num; j++)
			{
				string name = empty + j.ToString(CultureInfo.InvariantCulture);
				list.Add(new SparseColumn(name, sqlDbType, size));
			}
		}
		for (int k = 0; k < s_rgNonSqlTypCols.Length; k++)
		{
			SqlDbType type = SqlDbType.NVarChar;
			int size2 = 0;
			string text = s_rgNonSqlTypCols[k];
			string text2;
			if ((text2 = text) != null && text2 == "geography")
			{
				type = SqlDbType.VarBinary;
				size2 = 8000;
			}
			int num2 = s_rgiNonSqlAbundances[k];
			for (int l = 1; l <= num2; l++)
			{
				string name2 = text + l.ToString(CultureInfo.InvariantCulture);
				list.Add(new SparseColumn(name2, type, size2));
			}
		}
		list.Add(new SparseColumnSet("tp_ColumnSet"));
		Column[] array = list.ToArray();
		Table table2 = sPSqlSchema.AddTable("AllUserData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", array);
		Index idx3 = sPSqlSchema.AddIndex("AllUserData_ParentId", table2, IndexType.ClusteredUnique, "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal");
		Index index2 = sPSqlSchema.AddIndex("AllUserData_PK", table2, IndexType.NonClusteredPrimaryKey, "tp_SiteId", "tp_ListId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_Id", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal");
		string[] array2 = new string[23]
		{
			"bit1", "bit2", "bit3", "bit4", "datetime1", "datetime2", "datetime3", "datetime4", "datetime5", "int1",
			"int2", "int3", "int4", "int5", "int6", "ntext1", "ntext2", "ntext3", "nvarchar1", "nvarchar3",
			"nvarchar4", "nvarchar5", "uniqueidentifier1"
		};
		List<string> list2 = new List<string>();
		Column[] array3 = array;
		foreach (Column column in array3)
		{
			if (!(column is SparseColumn) && !(column is SparseColumnSet))
			{
				list2.Add(column.Name);
			}
		}
		string[] array4 = array2;
		foreach (string item in array4)
		{
			list2.Add(item);
		}
		ColumnCollection cols = new ColumnCollection(list2.ToArray());
		sPSqlSchema.AddTVF("TVF_AllUserData_CI", idx3, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_RowOrdinal"));
		sPSqlSchema.AddTVF("TVF_UserData_PId_DId_Level_Row", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_RowOrdinal"));
		sPSqlSchema.AddTVF("TVF_UserData_PId_DId_Level", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_UserData_PId_DId", idx3, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_PId_DId_Ver", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_UserData_PId", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_Ver_PId_DId", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_PId_DId", idx3, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"));
		sPSqlSchema.AddTVF("TVF_AllUserData_Site", idx3, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_AllUserData_SiteDelId", idx3, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_Site", idx3, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"));
		sPSqlSchema.AddTVF("TVF_UserData_ListItemLevelRow", index2, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.UpdHoldLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_RowOrdinal"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_UserData_ListItemLevelRow_Mtg", "TVF_UserData_ListItemLevelRow", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_UserData_ListItemLevel", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_UserData_ListItem", index2, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"), new ConstantRestriction("tp_CalculatedVersion", "0"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_UserData_ListItem_Mtg", "TVF_UserData_ListItem", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_UserData_List", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_UserData_List_Mtg", "TVF_UserData_List", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_AllUserData_ListDelVerItemCal", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_AllUserData_ListDelVerItem", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"));
		sPSqlSchema.AddTVF("TVF_AllUserData_ListDelItem", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"));
		sPSqlSchema.AddTVF("TVF_AllUserData_ListDelItemCal", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_AllUserData_PK", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_RowOrdinal"));
		sPSqlSchema.AddTVF("TVF_AllUserData_ListDel", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_AllUserData_List", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_AllUserData_List_Mtg", "TVF_AllUserData_List", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItem", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_UserDataVersioned_ListVerItem_Nvarchar1", "TVF_UserDataVersioned_ListVerItem", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_ListItem", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItemCal", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVFWithColsFromTVF("TVF_UserDataVersioned_ListVerItemCal_Nvarchar1", "TVF_UserDataVersioned_ListVerItemCal", index2.Table, cols);
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_ListVerItemCalLevel", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_ListItemCal", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Id"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_UserDataVersioned_List", index2, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"));
		sPSqlSchema.AddRangeConstraint(table2, "tp_AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
		sPSqlSchema.AddFKConstraint(table2, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table2, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddLevelConstraint(table2, "tp_Level");
		sPSqlSchema.AddFKConstraint(table2, new string[2] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table2, new string[2] { "tp_SiteId", "tp_Author" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table2, new string[2] { "tp_SiteId", "tp_Editor" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table2, new string[2] { "tp_SiteId", "tp_AppAuthor" }, "AppPrincipals", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table2, new string[2] { "tp_SiteId", "tp_AppEditor" }, "AppPrincipals", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table2, new string[5] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level" }, new string[2] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[5] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" }, null);
		sPSqlSchema.AddFKConstraint(table2, new string[3] { "tp_SiteId", "tp_DocId", "tp_CalculatedVersion" }, new string[2] { "tp_CalculatedVersion", "<> 0" }, "AllDocVersions", new string[3] { "SiteId", "Id", "UIVersion" }, null);
		sPSqlSchema.AddFKConstraint(table2, new string[6] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level", "tp_CheckoutUserId" }, new string[2] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[6] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level", "CheckoutUserId" }, null);
		sPSqlSchema.AddFKConstraint(table2, new string[6] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level", "tp_DraftOwnerId" }, new string[2] { "tp_CalculatedVersion", "=0" }, "AllDocs", new string[6] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level", "DraftOwnerId" }, null);
		Table tbl = sPSqlSchema.AddTable("HT_Settings", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("key", SqlDbType.NChar, 10, nullable: false), new Column("value", SqlDbType.BigInt, nullable: true));
		sPSqlSchema.AddIndex("HT_Setting_PK", tbl, IndexType.ClusteredPrimaryKey, "key");
		Table tbl2 = sPSqlSchema.AddTable("HT_Cache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column("TimeStamp", SqlDbType.SmallDateTime, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("TransName", SqlDbType.NVarChar, 128, nullable: false), new Column("JobType", SqlDbType.TinyInt, nullable: false), new Column("STSDocVersion", SqlDbType.DateTime, nullable: false), new Column("File", SqlDbType.VarBinary, -1, nullable: true), new Column("FileSize", SqlDbType.Int, nullable: false), new Column("MainFile", SqlDbType.Bit, nullable: false, "0"));
		Index idx4 = sPSqlSchema.AddIndex("HT_Cache_PK", tbl2, IndexType.ClusteredPrimaryKey, "SiteId", "DirName", "LeafName", "TransName");
		sPSqlSchema.AddTVF("TVF_HTCache_PK", idx4, new ParameterRestriction("SiteId"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"), new ParameterRestriction("TransName"));
		Table tbl3 = sPSqlSchema.AddTable("SolutionResourceUsageDailyOrdinal", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DaysAgo", SqlDbType.Int, nullable: false));
		Index idx5 = sPSqlSchema.AddIndex("SolutionResourceUsageDailyOrdinal_PK", tbl3, IndexType.ClusteredPrimaryKey, "DaysAgo");
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageDailyOrdinal_PK", idx5, new ParameterRestriction("DaysAgo"));
		Table tbl4 = sPSqlSchema.AddTable("CollationNames", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("CollationName", SqlDbType.NVarChar, 49, nullable: false), new Column("Collation", SqlDbType.SmallInt, nullable: false));
		Index idx6 = sPSqlSchema.AddIndex("CollationNames_Collation", tbl4, IndexType.ClusteredUnique, "Collation");
		sPSqlSchema.AddTVF("TVF_CollationNames_Collation", idx6, new ParameterRestriction("Collation"));
		Table tbl5 = sPSqlSchema.AddTable("EventBatches", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("EventTime", SqlDbType.DateTime, nullable: false), new Column("Id", SqlDbType.BigInt, nullable: false));
		Index idx7 = sPSqlSchema.AddIndex("EventBatches_PK", tbl5, IndexType.ClusteredPrimaryKey, FillFactor.Full, "EventTime");
		sPSqlSchema.AddTVF("TVF_EventBatches_PK", idx7, new ParameterRestriction("EventTime"));
		Table tbl6 = sPSqlSchema.AddTable("WelcomeNames", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("LeafName", SqlDbType.NVarChar, 260, nullable: false), new Column("Rank", SqlDbType.Int, nullable: false));
		Index idx8 = sPSqlSchema.AddIndex("WelcomeNames_PK", tbl6, IndexType.ClusteredPrimaryKey, "LeafName");
		sPSqlSchema.AddTVF("TVF_WelcomeNames_PK", idx8, new ParameterRestriction("LeafName"));
		Table tbl7 = sPSqlSchema.AddTable("TimerLock", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ID", SqlDbType.Int, nullable: false), new Column("LockedBy", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"), new Column("LockedTime", SqlDbType.DateTime, nullable: false));
		Index idx9 = sPSqlSchema.AddIndex("TimerLock_PK", tbl7, IndexType.ClusteredPrimaryKey, "ID");
		sPSqlSchema.AddTVF("TVF_TimerLock_PK", idx9, new ParameterRestriction("ID"));
		Table tbl8 = sPSqlSchema.AddTable("DatabaseInformation", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column("Name", SqlDbType.NVarChar, 128, nullable: false), new Column("Value", SqlDbType.NVarChar, -1, nullable: true));
		Index idx10 = sPSqlSchema.AddIndex("DatabaseInformation_Name", tbl8, IndexType.ClusteredUnique, "Name");
		sPSqlSchema.AddTVF("TVF_DatabaseInformation_Name", idx10, new ParameterRestriction("Name"));
		sPSqlSchema.AddTVF("TVF_DatabaseInformation_NameLike", idx10, new ParameterLikeRestriction("Name"));
		Table tbl9 = sPSqlSchema.AddTable("DiskWarningDate", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("lastDiskWarningDate", SqlDbType.DateTime, nullable: false));
		Index idx11 = sPSqlSchema.AddIndex("DiskWarningDate_PK", tbl9, IndexType.ClusteredPrimaryKey, FillFactor.Full, "lastDiskWarningDate");
		sPSqlSchema.AddTVF("TVF_DiskWarningDate_PK", idx11, new ParameterRestriction("lastDiskWarningDate"));
		Table table3 = sPSqlSchema.AddTable("SiteDeletion", PartitionOptions.ShouldBackupAndRestore | PartitionOptions.ReassignIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeletionTime", SqlDbType.DateTime, nullable: false, "0"), new Column("InDeletion", SqlDbType.Bit, nullable: false, "0"), new Column("Restorable", SqlDbType.Bit, nullable: false, "0"), new Column("DeleteIsForMigration", SqlDbType.Bit, nullable: false), new Column("LockTime", SqlDbType.DateTime, nullable: true, "NULL"));
		Index idx12 = sPSqlSchema.AddIndex("SiteDeletion_TimeId", table3, IndexType.ClusteredPrimaryKey, FillFactor.Full, "DeletionTime", "Id", "SiteId");
		Index idx13 = sPSqlSchema.AddIndex("SiteDeletion_SiteId", table3, IndexType.NonClusteredNonUnique, "SiteId");
		sPSqlSchema.AddTVF("TVF_SiteDeletion_Id", idx12, new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_SiteDeletion_IdSiteId", idx12, new ParameterRestriction("Id"), new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SiteDeletion_SiteId", idx13, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddFKConstraint(table3, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table4 = sPSqlSchema.AddTable("SiteVersions", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"), new Column("VersionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Version", SqlDbType.NVarChar, 64, nullable: false), new IdentityColumn("Id", SqlDbType.Int), new Column("TimeStamp", SqlDbType.DateTime, nullable: true), new Column("UserName", SqlDbType.NVarChar, 255, nullable: true));
		Index idx14 = sPSqlSchema.AddIndex("SiteVersionsId_PK", table4, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "VersionId", "Id");
		sPSqlSchema.AddTVF("TVF_SiteVersions_PK", idx14, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("VersionId"));
		sPSqlSchema.AddTVF("TVF_SiteVersions_Site", idx14, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SiteVersions_SiteWeb", idx14, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddFKConstraint(table4, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table5 = sPSqlSchema.AddTable("EventSubsMatches", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SubId", SqlDbType.UniqueIdentifier, nullable: false), new Column("EventId", SqlDbType.BigInt, nullable: false), new Column("LookupFieldPermissionResults", SqlDbType.VarBinary, -1, nullable: true));
		Index idx15 = sPSqlSchema.AddIndex("EventSubsMatches_EventIdSubId", table5, IndexType.ClusteredPrimaryKey, "SiteId", "SubId", "EventId");
		Index idx16 = sPSqlSchema.AddIndex("EventSubsMatches_SiteEvent", table5, IndexType.NonClusteredNonUnique, "SiteId", "EventId");
		Index idx17 = sPSqlSchema.AddIndex("EventSubsMatches_Event", table5, IndexType.NonClusteredNonUnique, "EventId");
		sPSqlSchema.AddTVF("TVF_EventSubsMatches_Site", idx15, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_EventSubsMatches_SiteSub", idx15, new ParameterRestriction("SiteId"), new ParameterRestriction("SubId"));
		sPSqlSchema.AddTVF("TVF_EventSubsMatches_SiteSubEvent", idx15, new ParameterRestriction("SiteId"), new ParameterRestriction("SubId"), new ParameterRestriction("EventId"));
		sPSqlSchema.AddTVF("TVF_EventSubsMatches_SiteEvent", idx16, new ParameterRestriction("SiteId"), new ParameterRestriction("EventId"));
		sPSqlSchema.AddTVF("TVF_EventSubsMatches_ALL_Event", idx17, new ConstantAllRestriction());
		sPSqlSchema.AddFKConstraint(table5, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table5, new string[2] { "SiteId", "SubId" }, "SchedSubscriptions", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table5, new string[2] { "SiteId", "EventId" }, "EventCache", new string[2] { "SiteId", "Id" });
		Table table6 = sPSqlSchema.AddTable("SchedSubscriptions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("NotifyFreq", SqlDbType.Int, nullable: false), new Column("NotifyTime", SqlDbType.DateTime, nullable: true), new Column("NotifyTimeUTC", SqlDbType.DateTime, nullable: true), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: true), new Column("EventType", SqlDbType.Int, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false), new Column("UserEmail", SqlDbType.NVarChar, 255, nullable: false), new Column("SiteUrl", SqlDbType.NVarChar, 136, nullable: false), new Column("WebUrl", SqlDbType.NVarChar, 256, nullable: false), new Column("WebTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("WebLanguage", SqlDbType.Int, nullable: false), new Column("WebLocale", SqlDbType.Int, nullable: false), new Column("WebTimeZone", SqlDbType.SmallInt, nullable: false), new Column("WebTime24", SqlDbType.Bit, nullable: true, "0"), new Column("WebCalendarType", SqlDbType.SmallInt, nullable: true, "1"), new Column("WebAdjustHijriDays", SqlDbType.SmallInt, nullable: true), new Column("ListUrl", SqlDbType.NVarChar, 256, nullable: false), new Column("ListTitle", SqlDbType.NVarChar, 255, nullable: false), new Column("ListBaseType", SqlDbType.Int, nullable: false), new Column("ListServerTemplate", SqlDbType.Int, nullable: false), new Column("AlertTitle", SqlDbType.NVarChar, 1000, nullable: true), new Column("AlertType", SqlDbType.TinyInt, nullable: true), new Column("AlwaysNotifyBit", SqlDbType.Bit, nullable: true), new Column("SystemBit", SqlDbType.Bit, nullable: true), new Column("AlertTemplateName", SqlDbType.NVarChar, 255, nullable: true), new Column("Filter", SqlDbType.NVarChar, 4000, nullable: true), new Column("BinaryFilter", SqlDbType.VarBinary, 2048, nullable: true), new Column("Properties", SqlDbType.NVarChar, -1, nullable: true), new Column("Status", SqlDbType.TinyInt, nullable: false, "0"), new Column("ItemDocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Deleted", SqlDbType.Bit, nullable: false, "0"), new Column("DeliveryChannel", SqlDbType.Int, nullable: false, "1"));
		Index idx18 = sPSqlSchema.AddIndex("SchedSubscriptions_SiteIdListIdItemId", table6, IndexType.ClusteredNonUnique, "SiteId", "ListId", "ItemId");
		Index idx19 = sPSqlSchema.AddIndex("SchedSubscriptions_SiteIdId", table6, IndexType.NonClusteredUnique, "SiteId", "Id");
		Index idx20 = sPSqlSchema.AddIndex("SchedSubscriptions_SiteIdWebId", table6, IndexType.NonClusteredNonUnique, "SiteId", "WebId");
		Index idx21 = sPSqlSchema.AddIndex("SchedSubscriptions_SiteIdUserId", table6, IndexType.NonClusteredNonUnique, "SiteId", "UserId");
		Index idx22 = sPSqlSchema.AddIndex("SchedSubscriptions_SiteIdWebUrlListUrl", table6, IndexType.NonClusteredNonUnique, "SiteId", "WebUrl", "ListUrl");
		Index idx23 = sPSqlSchema.AddIndex("SchedSubscriptions_AlwaysNotifyBitSiteId", table6, IndexType.NonClusteredNonUnique, "AlwaysNotifyBit", "SiteId");
		sPSqlSchema.AddFKConstraint(table6, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table6, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table6, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table6, new string[3] { "SiteId", "ListId", "ItemId" }, null, "AllUserData", new string[3] { "tp_SiteId", "tp_ListId", "tp_Id" }, new string[2] { "tp_CalculatedVersion", "=0" });
		sPSqlSchema.AddFKConstraint(table6, new string[2] { "SiteId", "UserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table6, new string[2] { "SiteId", "ItemDocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddDocsUrlConstraint(table6, "SiteId", "SiteUrl");
		sPSqlSchema.AddDocsUrlConstraint(table6, "SiteId", "WebUrl");
		sPSqlSchema.AddDocsUrlConstraint(table6, "SiteId", "ListUrl");
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdUserId", idx21, new ParameterRestriction("SiteId"), new ParameterRestriction("UserId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_ListIdItemId", idx18, new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdListId", idx18, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdListIdItemId", idx18, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrl", idx22, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdLikeWebUrl", idx22, new ParameterRestriction("SiteId"), new ParameterLikeRestriction("WebUrl"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrlListUrl", idx22, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"), new ParameterRestriction("ListUrl"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebUrlLikeListUrl", idx22, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"), new ParameterLikeRestriction("ListUrl"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteId", idx18, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdWebId", idx20, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_SiteIdId", idx19, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_AlwaysNotifyBitSiteId", idx23, TVF.LockHint.NoLock, new ParameterRestriction("AlwaysNotifyBit"), new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_AlwaysNotifyBit", idx23, TVF.LockHint.NoLock, new ParameterRestriction("AlwaysNotifyBit"));
		sPSqlSchema.AddTVF("TVF_SchedSubscriptions_ALL", idx18, new ConstantAllRestriction());
		sPSqlSchema.AddRangeConstraint(table6, "AlertType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertType"));
		sPSqlSchema.AddRangeConstraint(table6, "Status", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertStatus"));
		sPSqlSchema.AddRangeConstraint(table6, "ListBaseType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPBaseType"));
		sPSqlSchema.AddRangeConstraint(table6, "ListServerTemplate", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPListTemplateType"));
		Table table7 = sPSqlSchema.AddTable("ImmedSubscriptions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: true), new Column("EventType", SqlDbType.Int, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false), new Column("UserEmail", SqlDbType.NVarChar, 255, nullable: false), new Column("SiteUrl", SqlDbType.NVarChar, 136, nullable: false), new Column("WebUrl", SqlDbType.NVarChar, 256, nullable: false), new Column("WebTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("WebLanguage", SqlDbType.Int, nullable: false), new Column("WebLocale", SqlDbType.Int, nullable: false), new Column("WebTimeZone", SqlDbType.SmallInt, nullable: false), new Column("WebTime24", SqlDbType.Bit, nullable: true, "0"), new Column("WebCalendarType", SqlDbType.SmallInt, nullable: true, "1"), new Column("WebAdjustHijriDays", SqlDbType.SmallInt, nullable: true), new Column("ListUrl", SqlDbType.NVarChar, 256, nullable: false), new Column("ListTitle", SqlDbType.NVarChar, 255, nullable: false), new Column("ListBaseType", SqlDbType.Int, nullable: false), new Column("ListServerTemplate", SqlDbType.Int, nullable: false), new Column("AlertTitle", SqlDbType.NVarChar, 1000, nullable: true), new Column("AlertType", SqlDbType.TinyInt, nullable: true), new Column("AlwaysNotifyBit", SqlDbType.Bit, nullable: true), new Column("SystemBit", SqlDbType.Bit, nullable: true), new Column("AlertTemplateName", SqlDbType.NVarChar, 255, nullable: true), new Column("Filter", SqlDbType.NVarChar, 4000, nullable: true), new Column("BinaryFilter", SqlDbType.VarBinary, 2048, nullable: true), new Column("Properties", SqlDbType.NVarChar, -1, nullable: true), new Column("Status", SqlDbType.TinyInt, nullable: false, "0"), new Column("ItemDocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Deleted", SqlDbType.Bit, nullable: false, "0"), new Column("DeliveryChannel", SqlDbType.Int, nullable: false, "1"));
		Index idx24 = sPSqlSchema.AddIndex("ImmedSubscriptions_SiteIdListIdItemId", table7, IndexType.ClusteredNonUnique, "SiteId", "ListId", "ItemId");
		Index idx25 = sPSqlSchema.AddIndex("ImmedSubscriptions_SiteIdId", table7, IndexType.NonClusteredUnique, "SiteId", "Id");
		Index idx26 = sPSqlSchema.AddIndex("ImmedSubscriptions_SiteIdWebId", table7, IndexType.NonClusteredNonUnique, "SiteId", "WebId");
		Index idx27 = sPSqlSchema.AddIndex("ImmedSubscriptions_SiteIdUserId", table7, IndexType.NonClusteredNonUnique, "SiteId", "UserId");
		Index idx28 = sPSqlSchema.AddIndex("ImmedSubscriptions_SiteIdWebUrlListUrl", table7, IndexType.NonClusteredNonUnique, "SiteId", "WebUrl", "ListUrl");
		Index idx29 = sPSqlSchema.AddIndex("ImmedSubscriptions_AlwaysNotifyBitSiteId", table7, IndexType.NonClusteredNonUnique, "AlwaysNotifyBit", "SiteId");
		sPSqlSchema.AddFKConstraint(table7, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table7, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table7, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table7, new string[3] { "SiteId", "ListId", "ItemId" }, null, "AllUserData", new string[3] { "tp_SiteId", "tp_ListId", "tp_Id" }, new string[2] { "tp_CalculatedVersion", "=0" });
		sPSqlSchema.AddFKConstraint(table7, new string[2] { "SiteId", "UserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table7, new string[2] { "SiteId", "ItemDocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddDocsUrlConstraint(table7, "SiteId", "SiteUrl");
		sPSqlSchema.AddDocsUrlConstraint(table7, "SiteId", "WebUrl");
		sPSqlSchema.AddDocsUrlConstraint(table7, "SiteId", "ListUrl");
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdUserId", idx27, new ParameterRestriction("SiteId"), new ParameterRestriction("UserId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdListIdItemId", idx24, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdListId", idx24, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrl", idx28, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdLikeWebUrl", idx28, new ParameterRestriction("SiteId"), new ParameterLikeRestriction("WebUrl"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrlListUrl", idx28, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"), new ParameterRestriction("ListUrl"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebUrlLikeListUrl", idx28, new ParameterRestriction("SiteId"), new ParameterRestriction("WebUrl"), new ParameterLikeRestriction("ListUrl"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteId", idx24, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdWebId", idx26, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_SiteIdId", idx25, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_AlwaysNotifyBitSiteId", idx29, new ParameterRestriction("AlwaysNotifyBit"), new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_AlwaysNotifyBit", idx29, new ParameterRestriction("AlwaysNotifyBit"));
		sPSqlSchema.AddTVF("TVF_ImmedSubscriptions_ALL", idx24, new ConstantAllRestriction());
		sPSqlSchema.AddRangeConstraint(table7, "AlertType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertType"));
		sPSqlSchema.AddRangeConstraint(table7, "Status", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAlertStatus"));
		sPSqlSchema.AddRangeConstraint(table7, "ListBaseType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPBaseType"));
		sPSqlSchema.AddRangeConstraint(table7, "ListServerTemplate", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPListTemplateType"));
		for (int n = 0; n < NVPCollations.Length; n++)
		{
			string text3 = "NameValuePair_" + NVPCollations[n];
			Table table8 = sPSqlSchema.AddTable(text3, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: false), new CollatedColumn("Value", SqlDbType.NVarChar, 255, NVPCollations[n], nullable: true));
			sPSqlSchema.AddIndex(text3 + "_CI", table8, IndexType.ClusteredUnique, "SiteId", "ListId", "FieldId", "Value", "ItemId", "Level");
			Index idx30 = sPSqlSchema.AddIndex(text3 + "_MatchUserData", table8, IndexType.NonClusteredNonUnique, "ListId", "ItemId", "Level");
			sPSqlSchema.AddTVF("TVF_" + text3 + "_ListField", idx30, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("FieldId"));
			sPSqlSchema.AddFKConstraint(table8, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
			sPSqlSchema.AddFKConstraint(table8, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
			sPSqlSchema.AddFKConstraint(table8, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
			sPSqlSchema.AddLevelConstraint(table8, "Level");
			sPSqlSchema.AddFKConstraint(table8, new string[4] { "SiteId", "ListId", "ItemId", "Level" }, null, "AllUserData", new string[4] { "tp_SiteId", "tp_ListId", "tp_Id", "tp_Level" }, new string[4] { "tp_CalculatedVersion", "=0", "tp_RowOrdinal", "=0" });
		}
		Table table9 = sPSqlSchema.AddTable("NameValuePair", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Value", SqlDbType.Variant, nullable: true), new Column("ItemId", SqlDbType.Int, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"));
		Index idx31 = sPSqlSchema.AddIndex("NameValuePair_CI", table9, IndexType.ClusteredUnique, "SiteId", "ListId", "FieldId", "Value", "ItemId", "Level");
		Index idx32 = sPSqlSchema.AddIndex("NameValuePair_MatchUserData", table9, IndexType.NonClusteredNonUnique, "ListId", "ItemId", "Level");
		sPSqlSchema.AddTVF("TVF_NameValuePair_List", idx31, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_NameValuePair_ListField", idx31, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("FieldId"));
		sPSqlSchema.AddTVF("TVF_NameValuePair_ListFieldValue", idx31, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("FieldId"), new ParameterRestriction("Value"));
		sPSqlSchema.AddTVF("TVF_NameValuePair_UserData", idx32, new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_NameValuePair_ListItemLevelLEQ", idx32, new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"), new ParameterLEQRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_NameValuePair_UDItem", idx32, new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddFKConstraint(table9, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table9, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table9, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddLevelConstraint(table9, "Level");
		sPSqlSchema.AddFKConstraint(table9, new string[4] { "SiteId", "ListId", "ItemId", "Level" }, null, "AllUserData", new string[4] { "tp_SiteId", "tp_ListId", "tp_Id", "tp_Level" }, new string[4] { "tp_CalculatedVersion", "=0", "tp_RowOrdinal", "=0" });
		Table table10 = sPSqlSchema.AddTable("FeatureTracking", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("FirstActivated", SqlDbType.DateTime, nullable: false), new Column("LastActivated", SqlDbType.DateTime, nullable: false), new Column("FeatureTitle", SqlDbType.NVarChar, -1, nullable: true), new Column("FeatureDescription", SqlDbType.NVarChar, -1, nullable: true), new Column("FolderName", SqlDbType.NVarChar, -1, nullable: true));
		Index idx33 = sPSqlSchema.AddIndex("FeatureTracking_PK", table10, IndexType.ClusteredPrimaryKey, "SiteId", "FeatureId");
		sPSqlSchema.AddTVF("TVF_FeatureTracking_PK", idx33, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("FeatureId"));
		sPSqlSchema.AddFKConstraint(table10, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDocsUrlConstraint(table10, "SiteId", "FolderName");
		Table table11 = sPSqlSchema.AddTable("Features", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Version", SqlDbType.NVarChar, 64, nullable: false, "'0.0.0.0'", "VersionDefault"), new Column("TimeActivated", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("Flags", SqlDbType.Int, nullable: false), new Column("Properties", SqlDbType.NVarChar, -1, nullable: true), new Column("PropertiesModified", SqlDbType.DateTime, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionLevel", SqlDbType.Int, nullable: false, "1"));
		Index idx34 = sPSqlSchema.AddIndex("Features_PK", table11, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "SolutionLevel", "FeatureId");
		Index idx35 = sPSqlSchema.AddIndex("Features_BySolution", table11, IndexType.NonClusteredNonUnique, "SiteId", "SolutionId", "SolutionWebId");
		sPSqlSchema.AddTVF("TVF_Features_BySolution", idx35, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"), new ParameterRestriction("SolutionId"));
		sPSqlSchema.AddTVF("TVF_Features_PK", idx34, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("SolutionLevel"), new ParameterRestriction("FeatureId"));
		sPSqlSchema.AddTVF("TVF_Features_WebId", idx34, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_Features_WebIdAndLevel", idx34, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("SolutionLevel"));
		sPSqlSchema.AddTVF("TVF_Features_SiteId", idx34, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddFKConstraint(table11, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table11, new string[2] { "SiteId", "WebId" }, new string[2] { "WebId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllWebs", new string[2] { "Siteid", "Id" }, null);
		sPSqlSchema.AddFKConstraint(table11, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "Siteid", "SolutionId" });
		Table table12 = sPSqlSchema.AddTable("Resources", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ResourceName", SqlDbType.NVarChar, 520, nullable: false), new Column("BitType", SqlDbType.Bit, nullable: false), new Column("BitDirty", SqlDbType.Bit, nullable: false), new Column("LCID", SqlDbType.Int, nullable: false), new Column("NvarcharVal", SqlDbType.NVarChar, 256, nullable: true), new Column("NtextVal", SqlDbType.NVarChar, -1, nullable: true));
		Index idx36 = sPSqlSchema.AddIndex("Resources_PK", table12, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "ListId", "ResourceName", "LCID");
		sPSqlSchema.AddTVF("TVF_Resources_ResNameLike", idx36, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"), new ParameterLikeRestriction("ResourceName"));
		sPSqlSchema.AddTVF("TVF_Resources_SiteWebList", idx36, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_Resources_SiteWebListResName", idx36, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"), new ParameterRestriction("ResourceName"));
		sPSqlSchema.AddTVF("TVF_Resources_SiteId", idx36, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Resources_Web", idx36, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_Resources_PK", idx36, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"), new ParameterRestriction("ResourceName"), new ParameterRestriction("LCID"));
		sPSqlSchema.AddFKConstraint(table12, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table12, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table12, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddDocsUrlConstraint(table12, "SiteId", "ResourceName");
		Table tbl10 = sPSqlSchema.AddTable("EventCache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column("EventTime", SqlDbType.DateTime, nullable: false), new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ItemId", SqlDbType.Int, nullable: true), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Guid0", SqlDbType.UniqueIdentifier, nullable: true), new Column("Int0", SqlDbType.Int, nullable: true), new Column("Int1", SqlDbType.Int, nullable: true), new Column("ContentTypeId", customType2, nullable: true), new Column("ItemName", SqlDbType.NVarChar, 255, nullable: true), new Column("ItemFullUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("EventType", SqlDbType.Int, nullable: false), new Column("ObjectType", SqlDbType.Int, nullable: false), new Column("ModifiedBy", SqlDbType.NVarChar, 255, nullable: true), new Column("TimeLastModified", SqlDbType.DateTime, nullable: false), new Column("EventData", SqlDbType.VarBinary, -1, nullable: true), new Column("ACL", SqlDbType.VarBinary, -1, nullable: true), new Column("DocClientId", SqlDbType.VarBinary, 16, nullable: true), new Column("CorrelationId", SqlDbType.UniqueIdentifier, nullable: true));
		Index idx37 = sPSqlSchema.AddIndex("EventCache_Id", tbl10, IndexType.ClusteredPrimaryKey, FillFactor.Full, "Id", "SiteId");
		Index idx38 = sPSqlSchema.AddIndex("EventCache_ListId", tbl10, IndexType.NonClusteredUnique, "SiteId", "ListId", "Id");
		Index idx39 = sPSqlSchema.AddIndex("EventCache_SiteId", tbl10, IndexType.NonClusteredUnique, "SiteId", "Id", "EventType");
		Index idx40 = sPSqlSchema.AddIndex("EventCache_Time", tbl10, IndexType.NonClusteredNonUnique, FillFactor.Full, "EventTime");
		sPSqlSchema.AddTVF("TVF_EventCache_SiteLEQId", idx39, new ParameterRestriction("SiteId"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_SiteGTIdLEQId", idx39, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterGTRestriction("Id"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_ListGTIdLEQId", idx38, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterGTRestriction("Id"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_Id", idx37, TVF.LockHint.NoLock, new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_GEQId", idx37, TVF.LockHint.NoLock, new ParameterGEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_GTId", idx37, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.ReadPast, new ParameterGTRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_LEQId", idx37, TVF.LockHint.ReadPast | TVF.LockHint.PagLock, new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_LTId", idx37, new ParameterLTRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_GTIdLEQId", idx37, TVF.LockHint.PagLock, new ParameterGTRestriction("Id"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventCache_LTTime", idx40, TVF.LockHint.NoLock, new ParameterLTRestriction("EventTime"));
		sPSqlSchema.AddTVF("TVF_EventCache_GEQTime", idx40, TVF.LockHint.NoLock, new ParameterGEQRestriction("EventTime"));
		sPSqlSchema.AddTVF("TVF_EventCache_Time", idx40, TVF.LockHint.NoLock, new ParameterRestriction("EventTime"));
		Table table13 = sPSqlSchema.AddTable("WorkflowAssociation", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("BaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ParentId", SqlDbType.VarBinary, 16, nullable: true), new Column("Name", SqlDbType.NVarChar, 255, nullable: true), new Column("Description", SqlDbType.NVarChar, 1023, nullable: true), new Column("StatusFieldName", SqlDbType.NVarChar, 64, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.VarBinary, 16, nullable: true), new Column("ListId", SqlDbType.VarBinary, 16, nullable: true), new Column("ContentTypeId", customType2, nullable: true), new Column("InstanceCount", SqlDbType.Int, nullable: true, "0"), new Column("InstanceCountDirty", SqlDbType.Bit, nullable: true, "0"), new Column("TaskListId", SqlDbType.VarBinary, 16, nullable: true), new Column("HistoryListId", SqlDbType.VarBinary, 16, nullable: true), new Column("TaskListTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("HistoryListTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("Configuration", SqlDbType.Int, nullable: true), new Column("AutoCleanupDays", SqlDbType.Int, nullable: true), new Column("Author", SqlDbType.Int, nullable: true), new Column("Created", SqlDbType.DateTime, nullable: true), new Column("Modified", SqlDbType.DateTime, nullable: true), new Column("InstantiationParams", SqlDbType.NVarChar, -1, nullable: true), new Column("PermissionsManual", customType, nullable: true), new Column("Version", SqlDbType.Int, nullable: true));
		Index idx41 = sPSqlSchema.AddIndex("WorkflowAssociation_PK", table13, IndexType.ClusteredPrimaryKey, "SiteId", "Id");
		Index idx42 = sPSqlSchema.AddIndex("WorkflowAssociation_Parent", table13, IndexType.NonClusteredNonUnique, "SiteId", "WebId", "ListId", "ContentTypeId");
		sPSqlSchema.AddTVF("TVF_WorkflowAssoc_Id", idx41, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_WorkflowAssoc_Site", idx42, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_WorkflowAssoc_SiteWeb", idx42, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_WorkflowAssoc_SiteWebList", idx42, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_WorkflowAssoc_AssocParent", idx42, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"), new ParameterRestriction("ContentTypeId"));
		sPSqlSchema.AddFKConstraint(table13, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table13, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table13, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table13, new string[2] { "SiteId", "TaskListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table13, new string[2] { "SiteId", "HistoryListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table14 = sPSqlSchema.AddTable("Workflow", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("TemplateId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: false), new Column("ItemGUID", SqlDbType.UniqueIdentifier, nullable: true), new Column("TaskListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("AdminTaskListId", SqlDbType.VarBinary, 16, nullable: true), new Column("Author", SqlDbType.Int, nullable: true), new Column("Modified", SqlDbType.DateTime, nullable: false), new Column("Created", SqlDbType.DateTime, nullable: true), new Column("InternalState", SqlDbType.Int, nullable: true), new Column("LockMachineId", SqlDbType.UniqueIdentifier, nullable: true), new Column("LockMachinePID", SqlDbType.Int, nullable: true), new Column("InstanceDataVersion", SqlDbType.Int, nullable: false, "0"), new Column("InstanceDataSize", SqlDbType.Int, nullable: true), new Column("InstanceData", SqlDbType.VarBinary, -1, nullable: true), new Column("Modifications", SqlDbType.NVarChar, -1, nullable: true), new Column("HistorySize", SqlDbType.Int, nullable: true), new Column("History", SqlDbType.VarBinary, -1, nullable: true), new Column("StatusVersion", SqlDbType.Int, nullable: false, "0"), new Column("Status1", SqlDbType.Int, nullable: true), new Column("Status2", SqlDbType.Int, nullable: true), new Column("Status3", SqlDbType.Int, nullable: true), new Column("Status4", SqlDbType.Int, nullable: true), new Column("Status5", SqlDbType.Int, nullable: true), new Column("Status6", SqlDbType.Int, nullable: true), new Column("Status7", SqlDbType.Int, nullable: true), new Column("Status8", SqlDbType.Int, nullable: true), new Column("Status9", SqlDbType.Int, nullable: true), new Column("Status10", SqlDbType.Int, nullable: true), new Column("TextStatus1", SqlDbType.NVarChar, 128, nullable: true), new Column("TextStatus2", SqlDbType.NVarChar, 128, nullable: true), new Column("TextStatus3", SqlDbType.NVarChar, 128, nullable: true), new Column("TextStatus4", SqlDbType.NVarChar, 128, nullable: true), new Column("TextStatus5", SqlDbType.NVarChar, 128, nullable: true), new Column("ActivityDetails", SqlDbType.VarBinary, -1, nullable: true), new Column("CorrelationId", SqlDbType.UniqueIdentifier, nullable: true));
		Index idx43 = sPSqlSchema.AddIndex("Workflow_CI", table14, IndexType.ClusteredNonUnique, "SiteId", "WebId", "ListId", "ItemId");
		Index idx44 = sPSqlSchema.AddIndex("Workflow_IdUnique", table14, IndexType.NonClusteredPrimaryKey, "SiteId", "Id");
		Index idx45 = sPSqlSchema.AddIndex("Workflow_CorrelationI", table14, IndexType.NonClusteredNonUnique, "SiteId", "WebId", "CorrelationId");
		sPSqlSchema.AddTVF("TVF_Workflow_Site", idx43, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Workflow_SiteWeb", idx43, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_Workflow_SiteWebList", idx43, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_Workflow_CI", idx43, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_Workflow_Id", idx44, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_Workflow_SiteWebCorrelation", idx45, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("CorrelationId"));
		sPSqlSchema.AddFKConstraint(table14, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table14, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table14, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table14, new string[2] { "SiteId", "TaskListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table14, new string[2] { "SiteId", "AdminTaskListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table14, new string[3] { "SiteId", "ListId", "ItemId" }, new string[2] { "ItemId", "<> -1" }, "AllUserData", new string[3] { "tp_SiteId", "tp_ListId", "tp_Id" }, null);
		Table tbl11 = sPSqlSchema.AddTable("ScheduledWorkItems", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeliveryDate", SqlDbType.DateTime, nullable: false), new Column("Type", SqlDbType.UniqueIdentifier, nullable: false), new Column("ParentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: false, "0"), new Column("ItemGuid", SqlDbType.VarBinary, 16, nullable: true), new Column("BatchId", SqlDbType.VarBinary, 16, nullable: true), new Column("WebId", SqlDbType.VarBinary, 16, nullable: true), new Column("UserId", SqlDbType.Int, nullable: false, "0"), new Column("Created", SqlDbType.DateTime, nullable: true), new Column("BinaryPayload", SqlDbType.VarBinary, -1, nullable: true), new Column("TextPayload", SqlDbType.NVarChar, -1, nullable: true), new Column("ProcessingId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ProcessMachineId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ProcessMachinePID", SqlDbType.Int, nullable: true), new Column("InternalState", SqlDbType.Int, nullable: true));
		sPSqlSchema.AddIndex("ScheduledWorkItems_OnDateType", tbl11, IndexType.ClusteredUnique, "Type", "DeliveryDate", "SiteId", "UserId", "WebId", "BatchId", "Id");
		sPSqlSchema.AddIndex("ScheduledWorkItems_OnId", tbl11, IndexType.NonClusteredUnique, "SiteId", "Id");
		sPSqlSchema.AddIndex("ScheduledWorkItems_OnListKey", tbl11, IndexType.NonClusteredNonUnique, "SiteId", "ParentId", "Type", "BatchId");
		Table table15 = sPSqlSchema.AddTable("NavNodes", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Eid", SqlDbType.Int, nullable: false), new Column("EidParent", SqlDbType.Int, nullable: false), new Column("NumChildren", SqlDbType.Int, nullable: false), new Column("RankChild", SqlDbType.Int, nullable: false), new Column("ElementType", SqlDbType.TinyInt, nullable: false), new Column("Url", SqlDbType.NVarChar, 260, nullable: true), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Name", SqlDbType.NVarChar, 256, nullable: false), new Column("NameResource", SqlDbType.NVarChar, 520, nullable: true), new Column("DateLastModified", SqlDbType.DateTime, nullable: false), new Column("NodeMetainfo", SqlDbType.VarBinary, -1, nullable: true), new Column("NonNavPage", SqlDbType.Bit, nullable: false), new Column("NavSequence", SqlDbType.Bit, nullable: false), new Column("ChildOfSequence", SqlDbType.Bit, nullable: false), new Column("IsDocLib", SqlDbType.Bit, nullable: false), new Column("QueryString", SqlDbType.NVarChar, 2048, nullable: true));
		Index idx46 = sPSqlSchema.AddIndex("NavNodes_PK", table15, IndexType.ClusteredUnique, "SiteId", "WebId", "Eid");
		Index idx47 = sPSqlSchema.AddIndex("NavNodes_AltPK", table15, IndexType.NonClusteredUnique, "SiteId", "WebId", "EidParent", "RankChild");
		Index idx48 = sPSqlSchema.AddIndex("NavNodes_DocId", table15, IndexType.NonClusteredNonUnique, "DocId", "ChildOfSequence");
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebParentGTRank", idx47, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("EidParent"), new ParameterGTRestriction("RankChild"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebParentLTRank", idx47, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("EidParent"), new ParameterLTRestriction("RankChild"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebParentGEQRank", idx47, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("EidParent"), new ParameterGEQRestriction("RankChild"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebParentLEQRank", idx47, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("EidParent"), new ParameterLEQRestriction("RankChild"));
		sPSqlSchema.AddTVF("TVF_NavNodes_PK", idx46, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("Eid"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebParent", idx47, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("EidParent"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWebDoc", idx48, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_NavNodes_Site", idx46, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_NavNodes_SiteWeb", idx46, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_NavNodes_DocId", idx48, new ParameterRestriction("DocId"));
		sPSqlSchema.AddDocsUrlConstraint(table15, "SiteId", "Url");
		sPSqlSchema.AddFKConstraint(table15, new string[3] { "SiteId", "WebId", "EidParent" }, new string[2] { "EidParent", "<> -1" }, "NavNodes", new string[3] { "SiteId", "WebId", "Eid" }, null);
		sPSqlSchema.AddFKConstraint(table15, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table15, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table15, new string[2] { "SiteId", "DocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		Table table16 = sPSqlSchema.AddTable("EventReceivers", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("Name", SqlDbType.NVarChar, 256, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("HostId", SqlDbType.UniqueIdentifier, nullable: false), new Column("HostType", SqlDbType.Int, nullable: false), new Column("ItemId", SqlDbType.Int, nullable: true), new Column("DirName", SqlDbType.NVarChar, 256, nullable: true), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: true), new Column("Synchronization", SqlDbType.Int, nullable: false, "0"), new Column("Type", SqlDbType.Int, nullable: false), new Column("SequenceNumber", SqlDbType.Int, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("RemoteUrl", SqlDbType.NVarChar, 4000, nullable: true), new Column("Assembly", SqlDbType.NVarChar, 256, nullable: true), new Column("Class", SqlDbType.NVarChar, 256, nullable: true), new Column("Data", SqlDbType.NVarChar, 256, nullable: true), new Column("Filter", SqlDbType.NVarChar, 256, nullable: true), new Column("SourceId", customType2, nullable: true), new Column("SourceType", SqlDbType.Int, nullable: false, "0"), new Column("Credential", SqlDbType.Int, nullable: false, "0"), new Column("ContextType", SqlDbType.VarBinary, 16, nullable: true), new Column("ContextEventType", SqlDbType.VarBinary, 16, nullable: true), new Column("ContextId", SqlDbType.VarBinary, 16, nullable: true), new Column("ContextObjectId", SqlDbType.VarBinary, 16, nullable: true), new Column("ContextCollectionId", SqlDbType.VarBinary, 16, nullable: true));
		Index idx49 = sPSqlSchema.AddIndex("EventReceivers_PK", table16, IndexType.NonClusteredPrimaryKey, "SiteId", "Id");
		Index idx50 = sPSqlSchema.AddIndex("EventReceivers_ByHost", table16, IndexType.ClusteredNonUnique, "SiteId", "WebId", "HostId", "HostType", "Type", "ItemId");
		Index idx51 = sPSqlSchema.AddIndex("EventReceivers_ByContextObjectId", table16, IndexType.NonClusteredNonUnique, "SiteId", "ContextObjectId");
		Index idx52 = sPSqlSchema.AddIndex("EventReceivers_ByContextCollectionId", table16, IndexType.NonClusteredNonUnique, "SiteId", "ContextCollectionId");
		sPSqlSchema.AddTVF("TVF_EventReceivers_PK", idx49, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_Site", idx50, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_SiteWeb", idx50, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_SiteWebHost", idx50, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("HostId"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostType", idx50, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("HostId"), new ParameterRestriction("HostType"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostTypeType", idx50, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("HostId"), new ParameterRestriction("HostType"), new ParameterRestriction("Type"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_SiteWebHostHostTypeTypeItemId", idx50, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("HostId"), new ParameterRestriction("HostType"), new ParameterRestriction("Type"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_ContextObjId", idx51, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ContextObjectId"));
		sPSqlSchema.AddTVF("TVF_EventReceivers_ContextCollId", idx52, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ContextCollectionId"));
		sPSqlSchema.AddFKConstraint(table16, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table16, new string[3] { "SiteId", "DirName", "LeafName" }, "AllDocs", new string[3] { "SiteId", "DirName", "LeafName" });
		sPSqlSchema.AddFKConstraint(table16, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table16, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		sPSqlSchema.AddRangeConstraint(table16, "HostType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPEventHostType"));
		sPSqlSchema.AddRangeConstraint(table16, "Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPEventReceiverType"));
		Table table17 = sPSqlSchema.AddTable("CustomActions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ScopeType", SqlDbType.Int, nullable: false), new Column("Properties", SqlDbType.NVarChar, -1, nullable: false), new Column("Version", SqlDbType.NVarChar, 64, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionLevel", SqlDbType.Int, nullable: false, "1"));
		Index idx53 = sPSqlSchema.AddIndex("CustomActions_SiteWebScopeLevelId", table17, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "ScopeId", "SolutionLevel", "Id");
		Index idx54 = sPSqlSchema.AddIndex("CustomActions_FeatureId", table17, IndexType.NonClusteredNonUnique, "SiteId", "WebId", "FeatureId");
		Index idx55 = sPSqlSchema.AddIndex("CustomActions_Solution", table17, IndexType.NonClusteredNonUnique, "SiteId", "SolutionId", "SolutionWebId");
		sPSqlSchema.AddTVF("TVF_CustomActions_Solution", idx55, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"), new ParameterRestriction("SolutionId"));
		sPSqlSchema.AddTVF("TVF_CustomActions_CIAllLevels", idx53, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ScopeId"));
		sPSqlSchema.AddTVF("TVF_CustomActions_CI", idx53, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ScopeId"), new ParameterRestriction("SolutionLevel"));
		sPSqlSchema.AddTVF("TVF_CustomActions_CIUnique", idx53, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ScopeId"), new ParameterRestriction("SolutionLevel"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_CustomActions_SiteAllLevels", idx53, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_CustomActions_WebAllLevels", idx53, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_CustomActions_CFeat", idx54, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("FeatureId"), new ParameterRestriction("SolutionLevel"));
		sPSqlSchema.AddFKConstraint(table17, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table17, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table17, new string[2] { "SiteId", "FeatureId" }, "Features", new string[2] { "SiteId", "FeatureId" });
		Table table18 = sPSqlSchema.AddTable("Deps", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("FullUrl", SqlDbType.NVarChar, 260, nullable: false), new Column("DepType", SqlDbType.TinyInt, nullable: false), new Column("DepDesc", SqlDbType.NVarChar, 270, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"));
		Index index3 = sPSqlSchema.AddIndex("Deps_DocToDep", table18, IndexType.ClusteredNonUnique, "SiteId", "DeleteTransactionId", "FullUrl", "Level");
		Index idx56 = sPSqlSchema.AddIndex("Deps_DepToDoc", table18, IndexType.NonClusteredNonUnique, "SiteId", "DepDesc", "DepType");
		sPSqlSchema.AddTVF("TVF_Deps_Site", index3, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_Deps_SiteDescEqLike", idx56, index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DepDesc"));
		sPSqlSchema.AddTVF("TVF_Deps_CI", index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("FullUrl"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Deps_SiteDelIdUrl", index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("FullUrl"));
		sPSqlSchema.AddTVF("TVF_Deps_SiteDelIdUrlLike", index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterLikeRestriction("FullUrl"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_Deps_SiteDelIdUrlEqLike", index3, index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("FullUrl"));
		sPSqlSchema.AddTVF("TVF_Deps_SiteDelId", index3, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_Deps_SiteDescType", idx56, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DepDesc"), new ParameterRestriction("DepType"));
		sPSqlSchema.AddRangeConstraint(table18, "DepType", new string[9] { "0", "1", "2", "3", "4", "5", "6", "7", "8" });
		sPSqlSchema.AddFKConstraint(table18, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table18, "SiteId", "DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddDocsUrlConstraint(table18, "SiteId", "FullUrl");
		sPSqlSchema.AddLevelConstraint(table18, "Level");
		Table table19 = sPSqlSchema.AddTable("WebMembers", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false));
		Index idx57 = sPSqlSchema.AddIndex("WebMembers_PK", table19, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "UserId");
		sPSqlSchema.AddTVF("TVF_WebMembers_PK", idx57, TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("UserId"));
		sPSqlSchema.AddTVF("TVF_WebMembers_SiteId", idx57, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_WebMembers_WebId", idx57, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddFKConstraint(table19, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table19, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table19, new string[2] { "SiteId", "UserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		Table table20 = sPSqlSchema.AddTable("GroupMembership", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("GroupId", SqlDbType.Int, nullable: false), new Column("MemberId", SqlDbType.Int, nullable: false));
		Index idx58 = sPSqlSchema.AddIndex("GroupMembership_GroupId", table20, IndexType.ClusteredUnique, "SiteId", "GroupId", "MemberId");
		Index idx59 = sPSqlSchema.AddIndex("GroupMembership_MemberId", table20, IndexType.NonClusteredUnique, "SiteId", "MemberId", "GroupId");
		sPSqlSchema.AddTVF("TVF_GroupMembership_Group", idx58, new ParameterRestriction("SiteId"), new ParameterRestriction("GroupId"));
		sPSqlSchema.AddTVF("TVF_GroupMembership_GroupMember", idx58, new ParameterRestriction("SiteId"), new ParameterRestriction("GroupId"), new ParameterRestriction("MemberId"));
		sPSqlSchema.AddTVF("TVF_GroupMembership_MemberGroup", idx59, new ParameterRestriction("SiteId"), new ParameterRestriction("MemberId"), new ParameterRestriction("GroupId"));
		sPSqlSchema.AddTVF("TVF_GroupMembership_Member", idx59, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("MemberId"));
		sPSqlSchema.AddTVF("TVF_GroupMembership_Site", idx58, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddFKConstraint(table20, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table20, new string[2] { "SiteId", "GroupId" }, "Groups", new string[2] { "SiteId", "ID" });
		sPSqlSchema.AddFKConstraint(table20, new string[2] { "SiteId", "MemberId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		Table table21 = sPSqlSchema.AddTable("Groups", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ID", SqlDbType.Int, nullable: false), new Column("Title", SqlDbType.NVarChar, 255, nullable: false), new Column("Description", SqlDbType.NVarChar, 512, nullable: true), new Column("Owner", SqlDbType.Int, nullable: false), new Column("OwnerIsUser", SqlDbType.Bit, nullable: false), new Column("DLAlias", SqlDbType.NVarChar, 128, nullable: true), new Column("DLErrorMessage", SqlDbType.NVarChar, 512, nullable: true), new Column("DLFlags", SqlDbType.Int, nullable: true), new Column("DLJobId", SqlDbType.Int, nullable: true), new Column("DLArchives", SqlDbType.VarChar, 4000, nullable: true), new Column("RequestEmail", SqlDbType.NVarChar, 255, nullable: true), new Column("Flags", SqlDbType.Int, nullable: false, "0"), new Column("DeletionWebId", SqlDbType.UniqueIdentifier, nullable: true));
		Index idx60 = sPSqlSchema.AddIndex("Groups_PK", table21, IndexType.ClusteredPrimaryKey, "SiteId", "ID");
		Index idx61 = sPSqlSchema.AddIndex("Groups_Title", table21, IndexType.NonClusteredUnique, "SiteId", "Title");
		Index idx62 = sPSqlSchema.AddIndex("Groups_DLAlias", table21, IndexType.NonClusteredNonUnique, "SiteId", "DLAlias");
		sPSqlSchema.AddTVF("TVF_Groups_PK", idx60, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ID"));
		sPSqlSchema.AddTVF("TVF_Groups_Site", idx60, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Groups_SiteTitle", idx61, new ParameterRestriction("SiteId"), new ParameterRestriction("Title"));
		sPSqlSchema.AddTVF("TVF_Groups_SiteDLAlias", idx62, new ParameterRestriction("SiteId"), new ParameterRestriction("DLAlias"));
		sPSqlSchema.AddFKConstraint(table21, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table21, new string[2] { "SiteId", "Owner" }, new string[2] { "OwnerIsUser", "=1" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" }, null);
		sPSqlSchema.AddFKConstraint(table21, new string[2] { "SiteId", "Owner" }, new string[2] { "OwnerIsUser", "=0" }, "Groups", new string[2] { "SiteId", "Id" }, null);
		Table table22 = sPSqlSchema.AddTable("Perms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RoleDefWebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DelTransId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("ScopeUrl", SqlDbType.NVarChar, 260, nullable: false), new Column("AnonymousPermMask", customType, nullable: false), new Column("Acl", SqlDbType.VarBinary, -1, nullable: true));
		Index index4 = sPSqlSchema.AddIndex("Perms_PK", table22, IndexType.ClusteredPrimaryKey, "SiteId", "DelTransId", "ScopeUrl");
		Index idx63 = sPSqlSchema.AddIndex("Perms_Url", table22, IndexType.NonClusteredUnique, "SiteId", "ScopeId");
		sPSqlSchema.AddTVF("TVF_Perms_Site", index4, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Perms_SiteDelTransId", index4, new ParameterRestriction("SiteId"), new ParameterRestriction("DelTransId"));
		sPSqlSchema.AddTVF("TVF_Perms_ScopeId", idx63, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId"));
		sPSqlSchema.AddTVF("TVF_Perms_ScopeUrl", index4, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DelTransId", "0x"), new ParameterRestriction("ScopeUrl"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_Perms_ScopeUrlEqLike", index4, index4, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DelTransId", "0x"), new ParameterRestriction("ScopeUrl"));
		sPSqlSchema.AddTVF("TVF_Perms_ScopeUrlLike", index4, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DelTransId", "0x"), new ParameterLikeRestrictionNoNull("ScopeUrl"));
		sPSqlSchema.AddTVF("TVF_DeletedPerms_ScopeUrlLike", index4, new ParameterRestriction("SiteId"), new ConstantNotEqRestriction("DelTransId", "0x"), new ParameterLikeRestrictionNoNull("ScopeUrl"));
		sPSqlSchema.AddFKConstraint(table22, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table22, "SiteId", "DelTransId", "RecycleBin");
		sPSqlSchema.AddFKConstraint(table22, new string[2] { "SiteId", "RoleDefWebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table22, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddDocsUrlConstraint(table22, "SiteId", "ScopeUrl");
		Table table23 = sPSqlSchema.AddTable("UserInfo", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "tp_SiteId", new Column("tp_SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_ID", SqlDbType.Int, nullable: false), new Column("tp_DomainGroup", SqlDbType.Bit, nullable: false), new Column("tp_SystemID", t, nullable: false), new Column("tp_Deleted", SqlDbType.Int, nullable: false), new Column("tp_SiteAdmin", SqlDbType.Bit, nullable: false), new Column("tp_IsActive", SqlDbType.Bit, nullable: false, "1"), new Column("tp_Login", SqlDbType.NVarChar, 255, nullable: false), new Column("tp_Title", SqlDbType.NVarChar, 255, nullable: false), new Column("tp_Email", SqlDbType.NVarChar, 255, nullable: false), new Column("tp_Notes", SqlDbType.NVarChar, 1023, nullable: false), new Column("tp_Token", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_ExternalToken", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_ExternalTokenLastUpdated", SqlDbType.DateTime, nullable: true), new Column("tp_Locale", SqlDbType.Int, nullable: true), new Column("tp_CalendarType", SqlDbType.SmallInt, nullable: true), new Column("tp_AdjustHijriDays", SqlDbType.SmallInt, nullable: true), new Column("tp_TimeZone", SqlDbType.SmallInt, nullable: true), new Column("tp_Time24", SqlDbType.Bit, nullable: true), new Column("tp_AltCalendarType", SqlDbType.TinyInt, nullable: true), new Column("tp_CalendarViewOptions", SqlDbType.TinyInt, nullable: true), new Column("tp_WorkDays", SqlDbType.SmallInt, nullable: true), new Column("tp_WorkDayStartHour", SqlDbType.SmallInt, nullable: true), new Column("tp_WorkDayEndHour", SqlDbType.SmallInt, nullable: true), new Column("tp_Mobile", SqlDbType.NVarChar, 127, nullable: true), new Column("tp_MUILanguages", SqlDbType.VarChar, 64, nullable: true), new Column("tp_ContentLanguages", SqlDbType.VarChar, 64, nullable: true), new Column("tp_Flags", SqlDbType.Int, nullable: false, "0"));
		Index idx64 = sPSqlSchema.AddIndex("UserInfo_PK", table23, IndexType.ClusteredPrimaryKey, "tp_SiteID", "tp_ID");
		Index idx65 = sPSqlSchema.AddIndex("UserInfo_AdminEmail", table23, IndexType.NonClusteredNonUnique, "tp_SiteID", "tp_Deleted", "tp_SiteAdmin", "tp_Email");
		Index idx66 = sPSqlSchema.AddIndex("UserInfo_Title", table23, IndexType.NonClusteredNonUnique, "tp_SiteID", "tp_DomainGroup", "tp_Title");
		Index idx67 = sPSqlSchema.AddIndex("UserInfo_Mobile", table23, IndexType.NonClusteredNonUnique, "tp_SiteID", "tp_Mobile");
		Index idx68 = sPSqlSchema.AddIndex("UserInfo_SID", table23, IndexType.NonClusteredUnique, "tp_SystemID", "tp_SiteID");
		Index idx69 = sPSqlSchema.AddIndex("UserInfo_Login", table23, IndexType.NonClusteredUnique, "tp_Login", "tp_SiteID", "tp_Deleted");
		sPSqlSchema.AddTVF("TVF_UserInfo_Site", idx64, new ParameterRestriction("tp_SiteID"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteIsDG", idx66, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_DomainGroup"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteDelEmail", idx65, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Deleted"), new ConstantOrConstantRestriction("tp_SiteAdmin", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Email"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteTitle", idx66, new ParameterRestriction("tp_SiteID"), new ConstantOrConstantRestriction("tp_DomainGroup", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_Title"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteMobile", idx67, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Mobile"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteDel", idx65, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Deleted"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteDelIsAdmin", idx65, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Deleted"), new ParameterRestriction("tp_SiteAdmin"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteLogin", idx69, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Login"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SiteLoginDel", idx69, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_Login"), new ParameterRestriction("tp_Deleted"));
		sPSqlSchema.AddTVF("TVF_UserInfo_PK", idx64, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_ID"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SID", idx68, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_SystemID"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SIDDel", idx68, new ParameterRestriction("tp_SiteID"), new ParameterRestriction("tp_SystemID"), new ParameterRestriction("tp_Deleted"));
		sPSqlSchema.AddTVF("TVF_UserInfo_Login", idx69, TVF.LockHint.NoLock, new ParameterRestriction("tp_Login"));
		sPSqlSchema.AddTVF("TVF_UserInfo_SIDNoSite", idx68, TVF.LockHint.NoLock, new ParameterRestriction("tp_SystemID"));
		sPSqlSchema.AddFKConstraint(table23, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		Table table24 = sPSqlSchema.AddTable("Roles", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RoleId", SqlDbType.Int, nullable: false), new Column("Title", SqlDbType.NVarChar, 255, nullable: false), new Column("Description", SqlDbType.NVarChar, 512, nullable: true), new Column("PermMask", customType, nullable: true), new Column("PermMaskDeny", customType, nullable: true), new Column("Hidden", SqlDbType.Bit, nullable: false), new Column("Type", SqlDbType.TinyInt, nullable: false), new Column("WebGroupId", SqlDbType.Int, nullable: false, "-1"), new Column("RoleOrder", SqlDbType.Int, nullable: false, "0"));
		Index idx70 = sPSqlSchema.AddIndex("Roles_PK", table24, IndexType.ClusteredPrimaryKey, "SiteId", "WebId", "RoleId");
		sPSqlSchema.AddTVF("TVF_Roles_Site", idx70, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Roles_SiteWeb", idx70, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_Roles_PK", idx70, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("RoleId"));
		sPSqlSchema.AddFKConstraint(table24, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table24, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddRangeConstraint(table24, "Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPRoleType"));
		Table table25 = sPSqlSchema.AddTable("RoleAssignment", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RoleId", SqlDbType.Int, nullable: false), new Column("PrincipalId", SqlDbType.Int, nullable: false));
		Index idx71 = sPSqlSchema.AddIndex("RoleAssignment_PricipalId", table25, IndexType.ClusteredUnique, "SiteId", "ScopeId", "RoleId", "PrincipalId");
		Index idx72 = sPSqlSchema.AddIndex("RoleAssignment_NCI", table25, IndexType.NonClusteredNonUnique, "SiteId", "PrincipalId");
		sPSqlSchema.AddTVF("TVF_RoleAssignment_SiteId", idx71, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_RoleAssignment_SiteId_ScopeId", idx71, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId"));
		sPSqlSchema.AddTVF("TVF_RoleAssignment_CI", idx71, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId"), new ParameterRestriction("RoleId"), new ParameterRestriction("PrincipalId"));
		sPSqlSchema.AddTVF("TVF_RoleAssignment_RoleId", idx71, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId"), new ParameterRestriction("RoleId"));
		sPSqlSchema.AddTVF("TVF_RoleAssignment_NCI", idx72, new ParameterRestriction("SiteId"), new ParameterRestriction("PrincipalId"));
		sPSqlSchema.AddFKConstraint(table25, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table25, new string[2] { "SiteId", "ScopeId" }, "Perms", new string[2] { "SiteId", "ScopeId" });
		sPSqlSchema.AddFKConstraint(table25, new string[2] { "SiteId", "RoleId" }, "Roles", new string[2] { "SiteId", "RoleId" });
		sPSqlSchema.AddMultiFKConstraint(new ForeignKeyConstraint(sPSqlSchema, "MULTICONS_RA_SiteId_PrincipalId_UserInfo", table25, new string[2] { "SiteId", "PrincipalId" }, null, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" }, null, ForeignKeyConstraint.FKOptions.None), new ForeignKeyConstraint(sPSqlSchema, "MULTICONS_RA_SiteId_PrincipalId_Groups", table25, new string[2] { "SiteId", "PrincipalId" }, null, "Groups", new string[2] { "SiteId", "Id" }, null, ForeignKeyConstraint.FKOptions.None));
		Table table26 = sPSqlSchema.AddTable("AppPrincipals", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Id", SqlDbType.Int, nullable: false), new Column("Name", SqlDbType.NVarChar, 256, nullable: false), new Column("Title", SqlDbType.NVarChar, 256, nullable: false), new Column("Flag", SqlDbType.Int, nullable: false, "0", "DF_AppPrincipals_Flag"));
		Index idx73 = sPSqlSchema.AddIndex("AppPrincipals_SiteId_Id", table26, IndexType.ClusteredUnique, "SiteId", "Id");
		Index idx74 = sPSqlSchema.AddIndex("AppPrincipals_SiteId_Name", table26, IndexType.NonClusteredUnique, "SiteId", "Name");
		sPSqlSchema.AddTVF("TVF_AppPrincipals_SiteId", idx73, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AppPrincipals_SiteId_Id", idx73, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AppPrincipals_SiteId_Name", idx74, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Name"));
		sPSqlSchema.AddFKConstraint(table26, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table27 = sPSqlSchema.AddTable("AppPrincipalPerms", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Id", SqlDbType.Int, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Perm", SqlDbType.Int, nullable: false));
		Index idx75 = sPSqlSchema.AddIndex("AppPrincipalPerms_CI", table27, IndexType.ClusteredUnique, "SiteId", "Id", "WebId", "ListId");
		Index idx76 = sPSqlSchema.AddIndex("AppPrincipalPerms_NCI", table27, IndexType.NonClusteredUnique, "SiteId", "WebId", "ListId", "Id");
		sPSqlSchema.AddTVF("TVF_AppPricipalPerms_SiteId", idx75, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id", idx75, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId", idx75, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId_Web", idx75, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("WebId"), new ConstantRestriction("ListId", "N'00000000-0000-0000-0000-000000000000'"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_Id_WebId_ListId", idx75, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_WebId", idx76, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_AppPrincipalPerms_SiteId_WebId_ListId", idx76, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddFKConstraint(table27, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table27, new string[2] { "SiteId", "Id" }, "AppPrincipals", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table27, new string[2] { "SiteId", "WebId" }, new string[2] { "WebId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllWebs", new string[2] { "SiteId", "Id" }, null);
		sPSqlSchema.AddFKConstraint(table27, new string[2] { "SiteId", "ListId" }, new string[2] { "ListId", "<> '00000000-0000-0000-0000-000000000000'" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" }, null);
		Table table28 = sPSqlSchema.AddTable("AllListsAux", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListID", SqlDbType.UniqueIdentifier, nullable: false), new Column("Modified", SqlDbType.DateTime, nullable: false), new Column("LastDeleted", SqlDbType.DateTime, nullable: false), new Column("ItemCount", SqlDbType.Int, nullable: false), new Column("NextAvailableId", SqlDbType.Int, nullable: false), new Column("Followable", SqlDbType.Bit, nullable: false, "0"));
		Index idx77 = sPSqlSchema.AddIndex("AllListsAux_PK", table28, IndexType.ClusteredPrimaryKey, "SiteId", "ListId");
		Index idx78 = sPSqlSchema.AddFilteredIndex("AllListsAux_ModifiedFiltered", table28, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[2] { "Modified", "ListID" }, new bool[2] { true, false }, new string[1] { "LastDeleted" }, "Followable = 1");
		sPSqlSchema.AddTVF("TVF_AllListsAux_SiteId", idx77, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllListsAux_ListId", idx77, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_AllListsAux_Followable", idx78, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ConstantRestriction("Followable", "CONVERT(bit, 1)"));
		sPSqlSchema.AddFKConstraint(table28, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table28, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table29 = sPSqlSchema.AddTable("AllListsItemCount", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListID", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemCount", SqlDbType.Int, nullable: false), new Column("BumpLastDeleted", SqlDbType.Bit, nullable: false, "0"), new Column("SessionId", SqlDbType.SmallInt, nullable: false, "0"));
		Index idx79 = sPSqlSchema.AddIndex("AllListsItemCount_PK", table29, IndexType.ClusteredPrimaryKey, "SiteId", "SessionId", "ListId");
		sPSqlSchema.AddTVF("TVF_AllListsItemCount_SessionId", idx79, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SessionId"));
		sPSqlSchema.AddTVF("TVF_AllListsItemCount_ListIdSessionId", idx79, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("SessionId"));
		sPSqlSchema.AddFKConstraint(table29, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table29, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table30 = sPSqlSchema.AddTable("AllListsPlus", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TitleResource", SqlDbType.NVarChar, 520, nullable: true), new Column("DescriptionResource", SqlDbType.NVarChar, 520, nullable: true), new Column("DataSource", SqlDbType.NVarChar, -1, nullable: true), new Column("EntityId", SqlDbType.Int, nullable: true), new Column("ValidationFormula", SqlDbType.NVarChar, 1024, nullable: true), new Column("ValidationMessage", SqlDbType.NVarChar, 1024, nullable: true));
		Index idx80 = sPSqlSchema.AddIndex("AllListsPlus_PK", table30, IndexType.ClusteredPrimaryKey, "SiteId", "ListId");
		sPSqlSchema.AddTVF("TVF_AllListsPlus_SiteId", idx80, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllListsPlus_ListId", idx80, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddFKConstraint(table30, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table30, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table31 = sPSqlSchema.AddTable("AllLookupRelationships", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LookupListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteBehavior", SqlDbType.TinyInt, nullable: false, "DELETEBEHAVIOR_NONE"));
		Index idx81 = sPSqlSchema.AddIndex("AllLookupRelationships_Forward", table31, IndexType.ClusteredUnique, "SiteId", "ListId", "FieldId");
		Index idx82 = sPSqlSchema.AddIndex("AllLookupRelationships_Backward", table31, IndexType.NonClusteredNonUnique, "SiteId", "LookupListId", "DeleteBehavior");
		sPSqlSchema.AddTVF("TVF_AllLookupRelationships_Site", idx81, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllLookupRelationships_SiteList", idx81, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_AllLookupRelationships_SiteListField", idx81, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("FieldId"));
		sPSqlSchema.AddTVF("TVF_AllLookupRelationships_SiteLookupList", idx82, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("LookupListId"));
		sPSqlSchema.AddFKConstraint(table31, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table31, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table31, new string[2] { "SiteId", "LookupListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table32 = sPSqlSchema.AddTable("AllListUniqueFields", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx83 = sPSqlSchema.AddIndex("AllListUniqueFields_Forward", table32, IndexType.ClusteredPrimaryKey, "SiteId", "ListId", "FieldId");
		sPSqlSchema.AddTVF("TVF_AllListUniqueFields_Site", idx83, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllListUniqueFields_SiteList", idx83, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_AllListUniqueFields_SiteListField", idx83, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterRestriction("FieldId"));
		sPSqlSchema.AddFKConstraint(table32, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table32, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table table33 = sPSqlSchema.AddTable("AllLists", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_ID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_Title", SqlDbType.NVarChar, 255, nullable: false), new Column("tp_Created", SqlDbType.DateTime, nullable: false), new Column("tp_LastSecurityChange", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("tp_Version", SqlDbType.Int, nullable: false), new Column("tp_Author", SqlDbType.Int, nullable: true), new Column("tp_BaseType", SqlDbType.Int, nullable: false), new Column("tp_FeatureId", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_ServerTemplate", SqlDbType.Int, nullable: false), new Column("tp_RootFolder", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_Template", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_ImageUrl", SqlDbType.NVarChar, 255, nullable: false), new Column("tp_ReadSecurity", SqlDbType.Int, nullable: false), new Column("tp_WriteSecurity", SqlDbType.Int, nullable: false), new Column("tp_Subscribed", SqlDbType.Bit, nullable: false, "0"), new Column("tp_Direction", SqlDbType.Int, nullable: true), new Column("tp_Flags", SqlDbType.BigInt, nullable: false), new Column("tp_ThumbnailSize", SqlDbType.Int, nullable: true), new Column("tp_WebImageWidth", SqlDbType.Int, nullable: true), new Column("tp_WebImageHeight", SqlDbType.Int, nullable: true), new Column("tp_Description", SqlDbType.NVarChar, -1, nullable: false), new Column("tp_EmailAlias", SqlDbType.NVarChar, 128, nullable: true), new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("tp_ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_HasFGP", SqlDbType.Bit, nullable: false, "0"), new Column("tp_HasInternalFGP", SqlDbType.Bit, nullable: false, "0"), new Column("tp_EventSinkAssembly", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_EventSinkClass", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_EventSinkData", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_MaxRowOrdinal", SqlDbType.TinyInt, nullable: false, "0"), new Column("tp_Fields", t2, nullable: true), new Column("tp_ContentTypes", t2, nullable: true), new Column("tp_AuditFlags", SqlDbType.Int, nullable: true), new Column("tp_InheritAuditFlags", SqlDbType.Int, nullable: true), new Column("tp_SendToLocation", SqlDbType.NVarChar, 512, nullable: true), new Column("tp_ListDataDirty", SqlDbType.Int, nullable: false, "0"), new Column("tp_CacheParseId", SqlDbType.UniqueIdentifier, nullable: true, "NULL"), new Column("tp_MaxMajorVersionCount", SqlDbType.Int, nullable: true, "NULL"), new Column("tp_MaxMajorwithMinorVersionCount", SqlDbType.Int, nullable: true, "NULL"), new Column("tp_DefaultWorkflowId", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_NoThrottleListOperations", SqlDbType.Bit, nullable: false, "0"), new Column("tp_ListSchemaVersion", SqlDbType.Int, nullable: false, "1"));
		Index idx84 = sPSqlSchema.AddIndex("AllLists_PK", table33, IndexType.ClusteredPrimaryKey, "tp_SiteId", "tp_WebId", "tp_ID");
		Index idx85 = sPSqlSchema.AddIndex("Lists_FullText", table33, IndexType.NonClusteredUnique, "tp_SiteId", "tp_ID");
		sPSqlSchema.AddTVF("TVF_Lists_ALL", idx84, TVF.LockHint.NoLock, new ConstantRestriction("tp_DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_AllLists_CI", idx84, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_WebId"), new ParameterRestriction("tp_ID"));
		sPSqlSchema.AddTVF("TVF_AllLists_SiteId", idx84, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_AllLists_WebId", idx84, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_WebId"));
		sPSqlSchema.AddTVF("TVF_AllLists_Id", idx85, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ID"));
		sPSqlSchema.AddTVF("TVF_Lists_CI", idx84, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_WebId"), new ParameterRestriction("tp_ID"), new ConstantRestriction("tp_DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Lists_WebId", idx84, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_WebId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Lists_Id", idx85, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ID"), new ConstantRestriction("tp_DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Lists_Web_RF", idx84, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_WebId"), new ParameterRestriction("tp_RootFolder"));
		sPSqlSchema.AddTVF("TVF_AllLists_WebIdDelId", idx84, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_WebId"), new ParameterRestriction("tp_DeleteTransactionId"));
		sPSqlSchema.AddRangeConstraint(table33, "tp_AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
		sPSqlSchema.AddDocsUrlConstraint(table33, "SiteId", "tp_ImageUrl");
		sPSqlSchema.AddDocsUrlConstraint(table33, "SiteId", "tp_ImageUrl");
		sPSqlSchema.AddFKConstraint(table33, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table33, new string[2] { "tp_SiteId", "tp_WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table33, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddFKConstraint(table33, new string[2] { "tp_SiteId", "tp_Author" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table33, new string[2] { "tp_SiteId", "tp_FeatureId" }, "Features", new string[2] { "SiteId", "FeatureId" });
		sPSqlSchema.AddFKConstraint(table33, new string[3] { "tp_SiteId", "tp_DeleteTransactionId", "tp_RootFolder" }, "AllDocs", new string[3] { "SiteId", "DeleteTransactionId", "Id" });
		sPSqlSchema.AddFKConstraint(table33, new string[2] { "tp_SiteId", "tp_ScopeId" }, "Perms", new string[2] { "SiteId", "ScopeId" });
		Table table34 = sPSqlSchema.AddTable("BuildDependencies", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("TargetDirName", SqlDbType.NVarChar, 256, nullable: false), new Column("TargetLeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("DirectDependency", SqlDbType.Bit, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"));
		Index index5 = sPSqlSchema.AddIndex("BuildDependencies_Forward", table34, IndexType.ClusteredNonUnique, "SiteId", "DirName", "LeafName");
		Index idx86 = sPSqlSchema.AddIndex("BuildDependencies_Backward", table34, IndexType.NonClusteredNonUnique, "SiteId", "TargetDirName", "TargetLeafName");
		sPSqlSchema.AddTVF("TVF_BuildDependencies_Site", index5, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_Url", index5, new ParameterRestriction("SiteId"), new ParameterRestriction("DirName"), new ParameterRestriction("LeafName"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_BuildDependencies_DirNameEqLike", index5, index5, new ParameterRestriction("SiteId"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_DirName", index5, new ParameterRestriction("SiteId"), new ParameterRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_DirNameLike", index5, new ParameterRestriction("SiteId"), new ParameterLikeRestriction("DirName"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_TargetUrl", idx86, new ParameterRestriction("SiteId"), new ParameterRestriction("TargetDirName"), new ParameterRestriction("TargetLeafName"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_TargetDirName", idx86, new ParameterRestriction("SiteId"), new ParameterRestriction("TargetDirName"));
		sPSqlSchema.AddTVF("TVF_BuildDependencies_TargetDirNameLike", idx86, new ParameterRestriction("SiteId"), new ParameterLikeRestriction("TargetDirName"));
		sPSqlSchema.AddFKConstraint(table34, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table34, new string[3] { "SiteId", "DirName", "LeafName" }, "AllDocs", new string[3] { "SiteId", "DirName", "LeafName" });
		sPSqlSchema.AddFKConstraint(table34, new string[3] { "SiteId", "TargetDirName", "TargetLeafName" }, "AllDocs", new string[3] { "SiteId", "DirName", "LeafName" });
		Table table35 = sPSqlSchema.AddTable("AllLinks", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("ParentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebPartId", SqlDbType.UniqueIdentifier, nullable: true), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: true), new Column("LinkNumber", SqlDbType.Int, nullable: false), new Column("TargetDirName", SqlDbType.NVarChar, 256, nullable: false), new Column("TargetLeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("Type", SqlDbType.TinyInt, nullable: false), new Column("Security", SqlDbType.TinyInt, nullable: false), new Column("Dynamic", SqlDbType.TinyInt, nullable: false), new Column("ServerRel", SqlDbType.Bit, nullable: false), new Column("PointsToDir", SqlDbType.Bit, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("Search", SqlDbType.NVarChar, -1, nullable: false, "N''", "AllLinks_Search_Default"));
		Index index6 = sPSqlSchema.AddIndex("Links_Forward", table35, IndexType.ClusteredUnique, "SiteId", "DeleteTransactionId", "ParentId", "DocId", "Level", "FieldId", "WebPartId", "LinkNumber");
		Index idx87 = sPSqlSchema.AddIndex("Links_Backward", table35, IndexType.NonClusteredNonUnique, "SiteId", "DeleteTransactionId", "TargetDirName", "PointsToDir", "TargetLeafName");
		sPSqlSchema.AddTVF("TVF_Links_ALL", index6, TVF.LockHint.NoLock, new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Links_Forward", index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("DocId"), new ParameterRestriction("Level"), new ParameterRestriction("FieldId"), new ParameterRestriction("WebPartId"), new ParameterRestriction("LinkNumber"));
		sPSqlSchema.AddTVF("TVF_Links_SiteParIdDocIdLvlFldIdWebPtId", index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("DocId"), new ParameterRestriction("Level"), new ParameterRestriction("FieldId"), new ParameterRestriction("WebPartId"));
		sPSqlSchema.AddTVF("TVF_Links_SiteParIdDocIdLvlFldId", index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("DocId"), new ParameterRestriction("Level"), new ParameterRestriction("FieldId"));
		sPSqlSchema.AddTVF("TVF_AllLinks_Site", index6, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllLinks_SiteDelTransId", index6, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_Links_Site", index6, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Links_PId", index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"));
		sPSqlSchema.AddTVF("TVF_Links_PId_DId", index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_Links_PId_DId_Lvl", index6, TVF.LockHint.NoLock | TVF.LockHint.PagLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterRestriction("DocId"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_Links_TargetUrlNotPointsToDir", idx87, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("TargetDirName"), new ConstantRestriction("PointsToDir", "CONVERT(bit, 0)"), new ParameterRestriction("TargetLeafName"));
		sPSqlSchema.AddTVF("TVF_Links_TargetUrlPointsToDir", idx87, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("TargetDirName"), new ConstantRestriction("PointsToDir", "CONVERT(bit, 1)"), new ParameterRestriction("TargetLeafName"));
		sPSqlSchema.AddTVF("TVF_Links_TargetDirName", idx87, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("TargetDirName"));
		sPSqlSchema.AddTVF("TVF_Links_TargetDirNamePointsToDir", idx87, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("TargetDirName"), new ConstantRestriction("PointsToDir", "CONVERT(bit, 1)"));
		sPSqlSchema.AddTVF("TVF_Links_TargetDirNameLike", idx87, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterLikeRestriction("TargetDirName"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_Links_TargetDirNameEqLike", idx87, index6, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("TargetDirName"));
		sPSqlSchema.AddFKConstraint(table35, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table35, "SiteId", "DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddFKConstraint(table35, new string[5] { "SiteId", "DeleteTransactionId", "ParentId", "DocId", "Level" }, "AllDocs", new string[5] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" });
		sPSqlSchema.AddLevelConstraint(table35, "Level");
		sPSqlSchema.AddFKConstraint(table35, new string[3] { "SiteId", "WebPartId", "Level" }, "AllWebParts", new string[3] { "tp_SiteId", "tp_Id", "tp_Level" });
		Table table36 = sPSqlSchema.AddTable("WebsPlus", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TitleResource", SqlDbType.NVarChar, 520, nullable: true), new Column("DescriptionResource", SqlDbType.NVarChar, 520, nullable: true), new Column("IsTranLocked", SqlDbType.Bit, nullable: false, "0"), new Column("TranLockerId", SqlDbType.UniqueIdentifier, nullable: true), new Column("TranLockExpiryTime", SqlDbType.DateTime, nullable: true), new Column("TranLockRefCount", SqlDbType.Int, nullable: false, "0"), new Column("AlternateMUICultures", SqlDbType.NVarChar, -1, nullable: true), new Column("OverwriteMUICultures", SqlDbType.Bit, nullable: false, "1"));
		Index idx88 = sPSqlSchema.AddIndex("WebsPlus_PK", table36, IndexType.ClusteredPrimaryKey, "SiteId", "WebId");
		sPSqlSchema.AddTVF("TVF_WebsPlus_SiteId", idx88, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_WebsPlus_WebId", idx88, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddFKConstraint(table36, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table36, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		Table table37 = sPSqlSchema.AddTable("SiteQuota", PartitionOptions.AlwaysBRAndMWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SessionId", SqlDbType.SmallInt, nullable: false, "0"), new Column("SMOpCode", SqlDbType.TinyInt, nullable: false, "SMOC_SITEQUOTA"), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"), new Column("DiskUsed", SqlDbType.BigInt, nullable: false), new Column("UpdateTimeStamp", SqlDbType.Bit, nullable: false), new IdentityColumn("SQId", SqlDbType.Int, "1,1", nullable: false));
		Index idx89 = sPSqlSchema.AddIndex("SiteQuota_SiteId", table37, IndexType.ClusteredPrimaryKey, "SiteId", "SessionId", "SMOpCode", "DocId", "SQId");
		sPSqlSchema.AddTVF("TVF_SiteQuota_Site", idx89, TVF.LockHint.XLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SiteQuota_CI", idx89, new ParameterRestriction("SiteId"), new ParameterRestriction("SessionId"), new ParameterRestriction("SMOpCode"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_SiteQuota_Session", idx89, new ParameterRestriction("SiteId"), new ParameterRestriction("SessionId"));
		sPSqlSchema.AddTVF("TVF_SiteQuota_SMOpCode", idx89, new ParameterRestriction("SiteId"), new ParameterRestriction("SessionId"), new ParameterRestriction("SMOpCode"));
		sPSqlSchema.AddTVF("TVF_SiteQuota_SMOpCodeGTLEQ", idx89, new ParameterRestriction("SiteId"), new ParameterRestriction("SessionId"), new ParameterGTRestriction("SMOpCode"), new ParameterLEQRestriction("SMOpCode"));
		sPSqlSchema.AddFKConstraint(table37, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table38 = sPSqlSchema.AddTable("AllSites", PartitionOptions.ShouldBackupAndRestore, LargeValueTypesOffRowOption.Off, "Id", new Column("FullUrl", SqlDbType.NVarChar, 260, nullable: false, "N''"), new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("RootWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ClientTag", SqlDbType.SmallInt, nullable: false, "0"), new Column("NextUserOrGroupId", SqlDbType.Int, nullable: false), new Column("NextAppPrincipalId", SqlDbType.Int, nullable: false, "1"), new Column("OwnerID", SqlDbType.Int, nullable: false), new Column("SecondaryContactID", SqlDbType.Int, nullable: true), new Column("Subscribed", SqlDbType.Bit, nullable: false, "0"), new Column("TimeCreated", SqlDbType.DateTime, nullable: false), new Column("Deleted", SqlDbType.Bit, nullable: false, "0"), new Column("UsersCount", SqlDbType.Int, nullable: true, "1"), new Column("BWUsed", SqlDbType.BigInt, nullable: true, "0"), new Column("DiskUsed", SqlDbType.BigInt, nullable: true, "0"), new Column("SecondStageDiskUsed", SqlDbType.BigInt, nullable: true, "0"), new Column("QuotaTemplateID", SqlDbType.SmallInt, nullable: true, "0"), new Column("DiskQuota", SqlDbType.BigInt, nullable: true, "0"), new Column("UserQuota", SqlDbType.Int, nullable: true, "0"), new Column("DiskWarning", SqlDbType.BigInt, nullable: true, "0"), new Column("DiskWarned", SqlDbType.DateTime, nullable: true), new Column("CurrentResourceUsage", SqlDbType.Float, nullable: false, "0"), new Column("AverageResourceUsage", SqlDbType.Float, nullable: false, "0"), new Column("ResourceUsageWarning", SqlDbType.Float, nullable: false, "0"), new Column("ResourceUsageMaximum", SqlDbType.Float, nullable: false, "0"), new Column("BitFlags", SqlDbType.Int, nullable: true, "0"), new Column("SecurityVersion", SqlDbType.BigInt, nullable: true, "0"), new Column("DenyPermMask", customType, nullable: false, "0"), new Column("CertificationDate", SqlDbType.DateTime, nullable: true), new Column("DeadWebNotifyCount", SqlDbType.SmallInt, nullable: false, "0"), new Column("PortalURL", SqlDbType.NVarChar, 260, nullable: true), new Column("PortalName", SqlDbType.NVarChar, 255, nullable: true), new Column("LastContentChange", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("LastSecurityChange", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("AuditFlags", SqlDbType.Int, nullable: true), new Column("InheritAuditFlags", SqlDbType.Int, nullable: true), new Column("UserInfoListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("UserIsActiveFieldRowOrdinal", SqlDbType.Int, nullable: true), new Column("UserIsActiveFieldColumnName", SqlDbType.NVarChar, 64, nullable: true), new Column("UserAccountDirectoryPath", SqlDbType.NVarChar, 512, nullable: true), new Column("HashKey", SqlDbType.Binary, 16, nullable: true), new Column("DomainGroupMapVersion", SqlDbType.BigInt, nullable: false, "0"), new Column("DomainGroupMapCacheVersion", SqlDbType.BigInt, nullable: false, "-1"), new Column("DomainGroupMapCache", SqlDbType.VarBinary, -1, nullable: true), new Column("HostHeader", SqlDbType.NVarChar, 128, nullable: true), new Column("SiteUrls", SqlDbType.NVarChar, -1, nullable: true), new Column("SubscriptionId", SqlDbType.VarBinary, 16, nullable: true), new Column("RbsCollectionId", SqlDbType.Int, nullable: false), new Column("LastSMRequest", SqlDbType.DateTime, nullable: true, "NULL"), new Column("PlatformVersion", SqlDbType.NVarChar, 64, nullable: true), new Column("LifeCycleFlags", SqlDbType.Int, nullable: false, "1", "AllSites_DEFAULT_UpgradeFlags"), new SparseColumn("SourceSiteId", SqlDbType.UniqueIdentifier), new SparseColumn("ExpirationDate", SqlDbType.DateTime), new SparseColumn("EvalSiteId", SqlDbType.UniqueIdentifier), new SparseColumn("UpgradeReminderDate", SqlDbType.DateTime), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: true), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true), new Column("NextAppWebDomainId", SqlDbType.Binary, 4, nullable: true));
		Index idx90 = sPSqlSchema.AddIndex("Sites_Id", table38, IndexType.ClusteredUnique, "Id");
		Index idx91 = sPSqlSchema.AddFilteredIndex("Sites_SourceSiteId", table38, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "ExpirationDate" }, null, null, "SourceSiteId IS NOT NULL");
		sPSqlSchema.AddTVF("TVF_Sites_Id", idx90, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("Id"), new ConstantRestriction("Deleted", "CONVERT(bit, 0)"));
		sPSqlSchema.AddTVF("TVF_Sites_EvalSites", idx91, new ConstantRestriction("Deleted", "CONVERT(bit, 0)"), new ConstantIsNotNullRestriction("SourceSiteId"));
		sPSqlSchema.AddTVF("TVF_Sites_EvalSites_ExpirationDateLEQ", idx91, new ParameterLEQRestriction("ExpirationDate"), new ConstantRestriction("Deleted", "CONVERT(bit, 0)"), new ConstantIsNotNullRestriction("SourceSiteId"));
		sPSqlSchema.AddTVF("TVF_Sites_IdGEQ", idx90, new ParameterGEQRestriction("Id"), new ConstantRestriction("Deleted", "CONVERT(bit, 0)"));
		sPSqlSchema.AddTVF("TVF_Sites_IdGT", idx90, new ParameterGTRestriction("Id"), new ConstantRestriction("Deleted", "CONVERT(bit, 0)"));
		Index idx92 = sPSqlSchema.AddIndex("Sites_SubscriptionId_Id", table38, IndexType.NonClusteredNonUnique, "SubscriptionId", "Id");
		sPSqlSchema.AddTVF("TVF_Sites_SubscriptionId", idx92, new ParameterRestriction("SubscriptionId"));
		sPSqlSchema.AddTVF("TVF_Sites_SubscriptionIdGT", idx92, new ParameterGTRestriction("SubscriptionId"));
		sPSqlSchema.AddTVF("TVF_Sites_SubscriptionIdNotNull", idx92, new ConstantIsNotNullRestriction("SubscriptionId"));
		sPSqlSchema.AddTVF("TVF_Sites_ALL", idx90, TVF.LockHint.NoLock, new ConstantRestriction("Deleted", "CONVERT(bit, 0)"));
		sPSqlSchema.AddTVF("TVF_AllSites_Id", idx90, TVF.LockHint.XLock, new ParameterRestriction("Id"));
		sPSqlSchema.AddRangeConstraint(table38, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
		sPSqlSchema.AddFKConstraint(table38, new string[2] { "Id", "OwnerID" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table38, new string[2] { "Id", "RootWebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table38, new string[2] { "Id", "UserInfoListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddDocsUrlConstraint(table38, "Id", "FullUrl");
		Table table39 = sPSqlSchema.AddTable("StorageMetrics", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TotalSize", SqlDbType.BigInt, nullable: false), new Column("LastModified", SqlDbType.DateTime, nullable: false));
		Index idx93 = sPSqlSchema.AddIndex("StorageMetrics_DocId", table39, IndexType.ClusteredPrimaryKey, "SiteId", "DocId");
		sPSqlSchema.AddTVF("TVF_StorageMetrics_SiteId", idx93, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_StorageMetrics_DocId", idx93, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddFKConstraint(table39, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table39, new string[2] { "SiteId", "DocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		Table table40 = sPSqlSchema.AddTable("StorageMetricsChanges", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeltaSize", SqlDbType.BigInt, nullable: false), new Column("LastModified", SqlDbType.DateTime, nullable: false));
		Index idx94 = sPSqlSchema.AddIndex("StorageMetricsChanges_DocId", table40, IndexType.ClusteredPrimaryKey, "SiteId", "DocId");
		sPSqlSchema.AddTVF("TVF_StorageMetricsChanges_SiteId", idx94, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_StorageMetricsChanges_DocId", idx94, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddFKConstraint(table40, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table40, new string[2] { "SiteId", "DocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		Table table41 = sPSqlSchema.AddTable("AllWebs", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FullUrl", SqlDbType.NVarChar, 256, nullable: false), new Column("ParentWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ProductVersion", SqlDbType.SmallInt, nullable: false), new Column("TemplateVersion", SqlDbType.SmallInt, nullable: false), new Column("FirstUniqueAncestorWebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Author", SqlDbType.Int, nullable: false), new Column("Title", SqlDbType.NVarChar, 255, nullable: true), new Column("TimeCreated", SqlDbType.DateTime, nullable: false), new Column("CachedNavDirty", SqlDbType.Int, nullable: false, "CACHEDNAVDIRTY_ALL", "DEFAULT_CachedNavDirty"), new Column("CachedNav", SqlDbType.VarBinary, -1, nullable: true), new Column("CachedInheritedNav", SqlDbType.VarBinary, -1, nullable: true), new Column("CachedNavScope", SqlDbType.NVarChar, -1, nullable: true), new Column("CachedDataVersion", SqlDbType.Int, nullable: false, "0"), new Column("Description", SqlDbType.NVarChar, -1, nullable: true), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SecurityProvider", SqlDbType.UniqueIdentifier, nullable: true), new Column("MetaInfo", SqlDbType.VarBinary, -1, nullable: true), new Column("MetaInfoVersion", SqlDbType.Int, nullable: false), new Column("LastMetadataChange", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("NavStructNextEid", SqlDbType.Int, nullable: false), new Column("NavParentWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("NextWebGroupId", SqlDbType.Int, nullable: false), new Column("DefTheme", SqlDbType.NVarChar, 64, nullable: true), new Column("AlternateCSSUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("CustomizedCss", SqlDbType.NVarChar, 260, nullable: true), new Column("CustomJSUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("AlternateHeaderUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("DailyUsageData", SqlDbType.VarBinary, -1, nullable: true), new Column("DailyUsageDataVersion", SqlDbType.Int, nullable: false), new Column("MonthlyUsageData", SqlDbType.VarBinary, -1, nullable: true), new Column("MonthlyUsageDataVersion", SqlDbType.Int, nullable: false), new Column("DayLastAccessed", SqlDbType.SmallInt, nullable: false), new Column("WebTemplate", SqlDbType.Int, nullable: false), new Column("Language", SqlDbType.Int, nullable: false), new Column("Locale", SqlDbType.Int, nullable: false), new Column("TimeZone", SqlDbType.SmallInt, nullable: false), new Column("Time24", SqlDbType.Bit, nullable: true, "0"), new Column("CalendarType", SqlDbType.SmallInt, nullable: true, "1"), new Column("AdjustHijriDays", SqlDbType.SmallInt, nullable: true), new Column("MeetingCount", SqlDbType.SmallInt, nullable: false, "0"), new Column("ProvisionConfig", SqlDbType.SmallInt, nullable: false), new Column("Flags", SqlDbType.Int, nullable: false, "PP_DEFAULTFLAGS"), new Column("Collation", SqlDbType.SmallInt, nullable: false), new Column("RequestAccessEmail", SqlDbType.NVarChar, 255, nullable: true), new Column("MasterUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("CustomMasterUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("SiteLogoUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("SiteLogoDescription", SqlDbType.NVarChar, 255, nullable: true), new Column("AuditFlags", SqlDbType.Int, nullable: true), new Column("InheritAuditFlags", SqlDbType.Int, nullable: true), new Column("Ancestry", SqlDbType.VarBinary, -1, nullable: true), new Column("AltCalendarType", SqlDbType.TinyInt, nullable: true), new Column("CalendarViewOptions", SqlDbType.TinyInt, nullable: true), new Column("WorkDays", SqlDbType.SmallInt, nullable: true), new Column("WorkDayStartHour", SqlDbType.SmallInt, nullable: true), new Column("WorkDayEndHour", SqlDbType.SmallInt, nullable: true), new Column("UIVersion", SqlDbType.TinyInt, nullable: true, "4"), new Column("ClientTag", SqlDbType.SmallInt, nullable: false, "0"), new Column("AllowMUI", SqlDbType.Bit, nullable: false, "0"), new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("AppWebDomainId", SqlDbType.VarChar, 8, nullable: true));
		Index idx95 = sPSqlSchema.AddIndex("Webs_PK", table41, IndexType.ClusteredPrimaryKey, "SiteId", "Id");
		Index idx96 = sPSqlSchema.AddIndex("Webs_AppInstanceId", table41, IndexType.NonClusteredNonUnique, "SiteId", "AppInstanceId");
		Index idx97 = sPSqlSchema.AddFilteredIndex("Webs_SiteIdParent", table41, IndexType.NonClusteredNonUnique, FillFactor.NotFull, new string[2] { "SiteId", "ParentWebId" }, new bool[2] { true, true }, new string[1] { "FullUrl" }, "DeleteTransactionId=0x");
		Index idx98 = sPSqlSchema.AddIndex("Webs_FUAWI", table41, IndexType.NonClusteredNonUnique, "FirstUniqueAncestorWebId");
		Index idx99 = sPSqlSchema.AddIndex("Webs_MU", table41, IndexType.NonClusteredNonUnique, "SiteId", "MasterUrl");
		Index idx100 = sPSqlSchema.AddIndex("Webs_CMU", table41, IndexType.NonClusteredNonUnique, "SiteId", "CustomMasterUrl");
		Index idx101 = sPSqlSchema.AddIndex("Webs_NPWI", table41, IndexType.NonClusteredNonUnique, "NavParentWebId");
		Index idx102 = sPSqlSchema.AddIndex("Webs_AWDI", table41, IndexType.NonClusteredNonUnique, "SiteId", "AppWebDomainId");
		sPSqlSchema.AddTVF("TVF_Webs_ALL", idx95, TVF.LockHint.NoLock, new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_SiteId", idx95, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_AllWebs_SiteId", idx95, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Webs_NPWI", idx101, TVF.LockHint.UpdLock, new ParameterRestriction("NavParentWebId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_Id", idx95, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_AllWebs_Id", idx95, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllWebs_AppInstanceId", idx96, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"));
		sPSqlSchema.AddTVF("TVF_AllWebs_IdDelId", idx95, TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_Webs_SiteIdParent", idx97, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ParentWebId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_FUAId", idx98, TVF.LockHint.XLock, new ParameterRestriction("FirstUniqueAncestorWebId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_MU", idx99, new ParameterRestriction("SiteId"), new ParameterRestriction("MasterUrl"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_MULike", idx99, new ParameterRestriction("SiteId"), new ParameterLikeRestrictionNoNull("MasterUrl"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_CMU", idx100, new ParameterRestriction("SiteId"), new ParameterRestriction("CustomMasterUrl"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_CMULike", idx100, new ParameterRestriction("SiteId"), new ParameterLikeRestrictionNoNull("CustomMasterUrl"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_Webs_AWDI", idx102, new ParameterRestriction("SiteId"), new ParameterRestriction("AppWebDomainId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddRangeConstraint(table41, "AuditFlags", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditMaskType"));
		sPSqlSchema.AddDocsUrlConstraint(table41, "SiteId", "FullUrl");
		sPSqlSchema.AddFKConstraint(table41, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table41, new string[2] { "SiteId", "ParentWebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table41, new string[2] { "SiteId", "NavParentWebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table41, new string[2] { "SiteId", "ScopeId" }, "Perms", new string[2] { "SiteId", "ScopeId" });
		sPSqlSchema.AddFKConstraint(table41, new string[2] { "SiteId", "Author" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		Table table42 = sPSqlSchema.AddTable("AllDocVersions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("UIVersion", SqlDbType.Int, nullable: false), new Column("InternalVersion", SqlDbType.Int, nullable: true), new Column("TimeCreated", SqlDbType.DateTime, nullable: true), new Column("DocFlags", SqlDbType.Int, nullable: false), new Column("MetaInfoSize", SqlDbType.Int, nullable: true), new Column("Size", SqlDbType.Int, nullable: true), new Column("MetaInfo", t3, nullable: true), new Column("CheckinComment", SqlDbType.NVarChar, 1023, nullable: true), new Column("Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("DraftOwnerId", SqlDbType.Int, nullable: true), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("VirusVendorID", SqlDbType.Int, nullable: true), new Column("VirusStatus", SqlDbType.TinyInt, nullable: true), new Column("VirusInfo", SqlDbType.NVarChar, 255, nullable: true), new Column("StreamSchema", SqlDbType.TinyInt, nullable: true), new ComputedColumn("HasStream", "\r\n                     CASE\r\n                        WHEN (DocFlags & DF_CONTENTUNGHOSTED) = DF_CONTENTUNGHOSTED\r\n                        THEN CAST(1 AS bit)\r\n                        ELSE CAST(0 AS bit)\r\n                    END"));
		Index idx103 = sPSqlSchema.AddIndex("AllDocVersions_PK", table42, IndexType.ClusteredPrimaryKey, "SiteId", "Id", "UIVersion");
		sPSqlSchema.AddTVF("TVF_AllDocVersions_SiteDocIdUIVersion", idx103, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("UIVersion"));
		sPSqlSchema.AddTVF("TVF_AllDocVersions_SiteDocId", idx103, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllDocVersions_Site", idx103, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_DocVersions_ALL", idx103, new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_DocVersions_SiteDocIdUIVersion", idx103, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ParameterRestriction("UIVersion"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_DocVersions_SiteDocId", idx103, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddTVF("TVF_DocVersions_Site", idx103, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSqlSchema.AddFKConstraint(table42, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table42, "SiteId", "DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddFKConstraint(table42, new string[2] { "SiteId", "Id" }, "AllDocs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table42, new string[4] { "SiteId", "DeleteTransactionId", "Id", "Level" }, "AllUserData", new string[4] { "tp_SiteId", "tp_DeleteTransactionId", "tp_DocId", "tp_Level" });
		sPSqlSchema.AddUniqueConstraint(table42, new string[3] { "SiteId", "Id", "InternalVersion" });
		sPSqlSchema.AddLevelConstraint(table42, "Level");
		Table tbl12 = sPSqlSchema.AddTable("DocsToStreams", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("HistVersion", SqlDbType.Int, nullable: false), new Column("Level", SqlDbType.TinyInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("StreamId", SqlDbType.BigInt, nullable: false));
		Index idx104 = sPSqlSchema.AddIndex("DocsToStreams_CI", tbl12, IndexType.ClusteredPrimaryKey, "SiteId", "DocId", "HistVersion", "Level", "Partition", "BSN");
		Index idx105 = sPSqlSchema.AddIndex("DocsToStreams_NCI_StreamId", tbl12, IndexType.NonClusteredUnique, "SiteId", "DocId", "HistVersion", "Level", "Partition", "StreamId");
		Index idx106 = sPSqlSchema.AddIndex("DocsToStreams_NCI_BSN", tbl12, IndexType.NonClusteredNonUnique, "SiteId", "DocId", "Partition", "BSN");
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteId", idx104, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteIdDocId", idx104, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVer", idx104, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVerLvl", idx104, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"), new ParameterRestriction("Level"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocHistVerLvlPart", idx104, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"), new ParameterRestriction("Level"), new ParameterRestriction("Partition"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_CI", idx104, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"), new ParameterRestriction("Level"), new ParameterRestriction("Partition"), new ParameterRestriction("BSN"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_AfterBSN", idx104, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"), new ParameterRestriction("Level"), new ParameterRestriction("Partition"), new ParameterGTRestriction("BSN"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPartBSN", idx106, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("BSN"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPartAfterBSN", idx106, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterGTRestriction("BSN"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_SiteDocPart", idx106, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"));
		sPSqlSchema.AddTVF("TVF_DocsToStreams_StreamId", idx105, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("HistVersion"), new ParameterRestriction("Level"), new ParameterRestriction("Partition"), new ParameterRestriction("StreamId"));
		Table table43 = sPSqlSchema.AddTable("DocStreams", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Size", SqlDbType.Int, nullable: false), new Column("Content", SqlDbType.VarBinary, -1, nullable: true), new Column("RbsId", SqlDbType.VarBinary, 64, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: false), new SparseColumn("ExpirationUTC", SqlDbType.DateTime));
		Index idx107 = sPSqlSchema.AddIndex("DocStreams_CI", table43, IndexType.ClusteredPrimaryKey, "SiteId", "DocId", "Partition", "BSN");
		Index idx108 = sPSqlSchema.AddFilteredIndex("DocStreams_RbsId", table43, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[1] { "RbsId" }, null, null, "RbsId IS NOT NULL");
		sPSqlSchema.AddTVF("TVF_DocStreams_RbsIdNotNull", idx108, new ConstantIsNotNullRestriction("RbsId"));
		sPSqlSchema.AddTVF("TVF_DocStreams_RbsIdNull", idx107, new ConstantIsNullRestriction("RbsId"));
		Index idx109 = sPSqlSchema.AddFilteredIndex("DocStreams_Expiration", table43, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "ExpirationUTC" }, null, null, "ExpirationUTC IS NOT NULL");
		sPSqlSchema.AddTVF("TVF_DocStreams_ExpireLT", idx109, TVF.LockHint.NoLock, new ParameterLTRestriction("ExpirationUTC"));
		sPSqlSchema.AddTVF("TVF_DocStreams_ALL", idx107, new ConstantAllRestriction());
		sPSqlSchema.AddTVF("TVF_DocStreams_SiteId", idx107, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_DocStreams_SiteIdDocId", idx107, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_DocStreams_SiteDocPartition", idx107, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"));
		sPSqlSchema.AddTVF("TVF_DocStreams_CI", idx107, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("BSN"));
		Table table44 = sPSqlSchema.AddTable("RecycleBin", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BinId", SqlDbType.TinyInt, nullable: false), new Column("DeleteUserId", SqlDbType.Int, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false), new Column("DeleteDate", SqlDbType.DateTime, nullable: false), new Column("ItemType", SqlDbType.TinyInt, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DocVersionId", SqlDbType.Int, nullable: true), new Column("ListItemId", SqlDbType.Int, nullable: true), new Column("Title", SqlDbType.NVarChar, 260, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 128, nullable: false), new Column("AuthorId", SqlDbType.Int, nullable: true), new Column("Size", SqlDbType.BigInt, nullable: false), new Column("ListDirName", SqlDbType.NVarChar, 256, nullable: true), new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ProgId", SqlDbType.NVarChar, 255, nullable: true, "NULL"), new Column("ChildDeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("OriginalItemType", SqlDbType.TinyInt, nullable: true), new Column("EffectiveDeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false));
		Index idx110 = sPSqlSchema.AddIndex("RecycleBin_EffDelId", table44, IndexType.NonClusteredPrimaryKey, "SiteId", "EffectiveDeleteTransactionId");
		Index idx111 = sPSqlSchema.AddIndex("RecycleBin_DelIdChildId", table44, IndexType.NonClusteredUnique, "SiteId", "DeleteTransactionId", "ChildDeleteTransactionId");
		Index idx112 = sPSqlSchema.AddIndex("RecycleBin_SiteBinWebUser", table44, IndexType.ClusteredNonUnique, "SiteId", "BinId", "WebId", "DeleteUserId");
		Index idx113 = sPSqlSchema.AddIndex("RecycleBin_ListItem", table44, IndexType.NonClusteredNonUnique, "ListId", "ListItemId");
		sPSqlSchema.AddTVF("TVF_RecycleBin_ALL", idx112, new ConstantAllRestriction());
		sPSqlSchema.AddTVF("TVF_RecycleBin_EffDelId", idx110, new ParameterRestriction("SiteId"), new ParameterRestriction("EffectiveDeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_DelIdChildId", idx111, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"), new ParameterRestriction("ChildDeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_DelId", idx111, new ParameterRestriction("SiteId"), new ParameterRestriction("DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_SiteBinWebUser", idx112, new ParameterRestriction("SiteId"), new ParameterRestriction("BinId"), new ParameterRestriction("WebId"), new ParameterRestriction("DeleteUserId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_Site", idx112, TVF.LockHint.HoldLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_SiteBin", idx112, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("BinId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_SiteWeb", idx112, new ParameterRestriction("SiteId"), new ConstantOrConstantRestriction("BinId", "1", "2"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_SiteBinWeb", idx112, new ParameterRestriction("SiteId"), new ParameterRestriction("BinId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_ListItem", idx113, new ParameterRestriction("ListId"), new ParameterRestriction("ListItemId"));
		sPSqlSchema.AddTVF("TVF_RecycleBin_List", idx113, new ParameterRestriction("ListId"));
		sPSqlSchema.AddFKConstraint(table44, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table44, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddRangeConstraint(table44, "BinId", new string[2] { "1", "2" });
		sPSqlSchema.AddFKConstraint(table44, new string[2] { "SiteId", "DeleteUserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table44, new string[2] { "SiteId", "AuthorId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table44, new string[2] { "SiteId", "ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table44, new string[4] { "SiteId", "EffectiveDeleteTransactionId", "ListId", "ListItemId" }, "AllUserData", new string[4] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ListId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table44, new string[4] { "SiteId", "EffectiveDeleteTransactionId", "DirName", "LeafName" }, new string[2] { "ItemType", "IN (V_DELETEITEM_DOC, V_DELETEITEM_DOCVERSION)" }, "AllDocs", new string[4] { "SiteId", "DeleteTransactionId", "DirName", "LeafName" }, null);
		sPSqlSchema.AddFKConstraint(table44, new string[2] { "SiteId", "ScopeId" }, "Perms", new string[2] { "SiteId", "ScopeId" });
		Table table45 = sPSqlSchema.AddTable("ContentTypeUsage", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ContentTypeId", customType2, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IsFieldId", SqlDbType.Bit, nullable: true, "0"), new Column("Class", SqlDbType.Bit, nullable: false, "V_STORE_CONTENTTYPE_CLASS_TYPE"));
		Index idx114 = sPSqlSchema.AddIndex("ContentTypeUsage_SiteIsFClassCTIdWeb", table45, IndexType.ClusteredNonUnique, "SiteId", "IsFieldId", "Class", "ContentTypeId", "WebId");
		Index idx115 = sPSqlSchema.AddIndex("ContentTypeUsage_SiteIsFListClass", table45, IndexType.NonClusteredNonUnique, "SiteId", "IsFieldId", "ListId", "Class");
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFListClass", idx115, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("ListId"), new ParameterRestriction("Class"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFList", idx115, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("ListId"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_Site", idx114, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClass", idx114, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("Class"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTIdWeb", idx114, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("Class"), new ParameterRestriction("ContentTypeId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTId", idx114, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("Class"), new ParameterRestriction("ContentTypeId"));
		sPSqlSchema.AddTVF("TVF_ContentTypeUsage_SiteIsFClassCTIdLEQCTIdGEQ", idx114, new ParameterRestriction("SiteId"), new ParameterRestriction("IsFieldId"), new ParameterRestriction("Class"), new ParameterLEQRestriction("ContentTypeId"), new ParameterGEQRestriction("ContentTypeId"));
		sPSqlSchema.AddFKConstraint(table45, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table45, new string[2] { "SiteId", "WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table45, new string[2] { "SiteId", "ListId" }, new string[2] { "IsFieldId", "=0" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" }, null);
		sPSqlSchema.AddRangeConstraint(table45, "Class", new string[2] { "V_STORE_CONTENTTYPE_CLASS_TYPE", "V_STORE_CONTENTTYPE_CLASS_FIELD" });
		Table table46 = sPSqlSchema.AddTable("ContentTypes", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Class", SqlDbType.TinyInt, nullable: false), new Column("Scope", SqlDbType.NVarChar, 256, nullable: false), new Column("ContentTypeId", customType2, nullable: false), new Column("Version", SqlDbType.Int, nullable: false), new Column("NextChildByte", SqlDbType.TinyInt, nullable: false), new Column("Size", SqlDbType.Int, nullable: false, "16"), new Column("Definition", SqlDbType.NVarChar, -1, nullable: true), new Column("ResourceDir", SqlDbType.NVarChar, 260, nullable: true), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("IsFromFeature", SqlDbType.Bit, nullable: false, "0"), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"));
		Index index7 = sPSqlSchema.AddIndex("ContentTypes_SiteClassCTId", table46, IndexType.ClusteredNonUnique, "SiteId", "Class", "ContentTypeId");
		Index idx116 = sPSqlSchema.AddIndex("ContentTypes_SiteClassScope", table46, IndexType.NonClusteredNonUnique, "SiteId", "Class", "Scope");
		sPSqlSchema.AddTVF("TVF_ContentTypes_Site", index7, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_ContentTypes_SiteClass", index7, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"));
		sPSqlSchema.AddTVF("TVF_ContentTypes_SiteClassCTId", index7, TVF.LockHint.UpdLock | TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"), new ParameterRestriction("ContentTypeId"));
		sPSqlSchema.AddTVF("TVF_ContentTypes_SiteClassCTIdLEQCTIdGT", index7, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"), new ParameterLEQRestriction("ContentTypeId"), new ParameterGTRestriction("ContentTypeId"));
		sPSqlSchema.AddTVF("TVF_ContentTypes_SiteClassScope", idx116, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"), new ParameterRestriction("Scope"));
		sPSqlSchema.AddTVFWithUnionAllForLastParam("TVF_ContentTypes_SiteClassScopeEqLike", idx116, index7, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"), new ParameterRestriction("Scope"));
		sPSqlSchema.AddTVF("TVF_ContentTypes_SiteClassScopeLike", idx116, new ParameterRestriction("SiteId"), new ParameterRestriction("Class"), new ParameterLikeRestrictionNoNull("Scope"));
		sPSqlSchema.AddFKConstraint(table46, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table46, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		sPSqlSchema.AddDocsUrlConstraint(table46, "SiteId", "Scope");
		sPSqlSchema.AddDocsUrlConstraint(table46, "SiteId", "ResourceDir");
		Table table47 = sPSqlSchema.AddTable("AllFileFragments", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("Tag", SqlDbType.VarBinary, 40, nullable: true), new Column("BlobData", SqlDbType.VarBinary, -1, nullable: true), new Column("BlobSize", SqlDbType.Int, nullable: false));
		Index idx117 = sPSqlSchema.AddIndex("AllFileFragments_PartId_UCI", table47, IndexType.ClusteredPrimaryKey, "SiteId", "DocId", "Partition", "Id");
		Index idx118 = sPSqlSchema.AddIndex("AllFileFragments_PartTagId_UNCI", table47, IndexType.NonClusteredUnique, "SiteId", "DocId", "Partition", "Tag", "Id");
		sPSqlSchema.AddTVF("TVF_AllFileFragments_ALL", idx117, new ConstantAllRestriction());
		sPSqlSchema.AddTVF("TVF_AllFileFragments_SiteId", idx117, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocId", idx117, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.ReadPast, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPart", idx117, TVF.LockHint.NoLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTag", idx118, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("Tag"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartId", idx117, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartBeforeId", idx117, TVF.LockHint.UpdLock | TVF.LockHint.XLock | TVF.LockHint.ReadPast, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartAfterId", idx117, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterGTRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagId", idx118, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("Id"), new ParameterRestriction("Tag"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagAfterId", idx118, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("Tag"), new ParameterGTRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AllFileFragments_DocIdPartTagBeforeId", idx118, TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("Partition"), new ParameterRestriction("Tag"), new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddFKConstraint(table47, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table47, new string[2] { "SiteId", "DocId" }, "AllDocs", new string[2] { "SiteId", "Id" });
		Table table48 = sPSqlSchema.AddTable("Solutions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("Name", SqlDbType.NVarChar, 260, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Hash", SqlDbType.NVarChar, 50, nullable: false), new Column("SolutionGalleryItemId", SqlDbType.Int, nullable: false), new Column("Status", SqlDbType.SmallInt, nullable: false), new Column("HasAssemblies", SqlDbType.TinyInt, nullable: false, "1"), new Column("ResourceQuota", SqlDbType.Float, nullable: false), new Column("RecentInvocations", SqlDbType.Int, nullable: false), new Column("ValidatorsHash", SqlDbType.Char, 64, nullable: false), new Column("ValidationErrorUrl", SqlDbType.NVarChar, 4000, nullable: true), new Column("ValidationErrorMessage", SqlDbType.NVarChar, 4000, nullable: true), new Column("Definitions", SqlDbType.VarBinary, -1, nullable: true), new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionLevel", SqlDbType.Int, nullable: false, "1"), new Column("WebPartData", SqlDbType.VarBinary, -1, nullable: true), new Column("Flags", SqlDbType.Int, nullable: false));
		Index idx119 = sPSqlSchema.AddIndex("Solutions_BySiteAndWebAndSolutionId", table48, IndexType.ClusteredUnique, "SiteId", "WebId", "SolutionId", "SolutionLevel");
		sPSqlSchema.AddTVF("TVF_Solutions_UniqueSolution", idx119, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("SolutionId"), new ParameterRestriction("SolutionLevel"));
		sPSqlSchema.AddTVF("TVF_Solutions_ALL", idx119, new ConstantAllRestriction());
		sPSqlSchema.AddTVF("TVF_Solutions_AllSolutionsInSiteCollection", idx119, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_Solutions_AllPTCSolutionsInSiteCollection", idx119, new ParameterRestriction("SiteId"), new ConstantIsNullRestriction("WebId"), new ConstantIsNullRestriction("AppInstanceId"));
		sPSqlSchema.AddTVF("TVF_Solutions_AllSolutionsBySiteIdAndWebId", idx119, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_Solutions_PTCSolution", idx119, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionId"), new ConstantIsNullRestriction("WebId"), new ConstantRestriction("SolutionLevel", "1"));
		sPSqlSchema.AddTVF("TVF_Solutions_SolutionBySiteIdWebIdAndSolutionId", idx119, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("SolutionId"));
		sPSqlSchema.AddFKConstraint(table48, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table49 = sPSqlSchema.AddTable("SolutionResourceUsageDaily", PartitionOptions.ShouldDeleteWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ResourceId", SqlDbType.UniqueIdentifier, nullable: false), new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("DaysAgo", SqlDbType.Int, nullable: false), new Column("SampleCount", SqlDbType.Int, nullable: false), new Column("ResourceUsage", SqlDbType.Float, nullable: true));
		Index idx120 = sPSqlSchema.AddIndex("SolutionResourceUsageDaily_Report", table49, IndexType.ClusteredPrimaryKey, FillFactor.NotFull, new string[5] { "SiteId", "DaysAgo", "SolutionId", "ResourceId", "Id" }, new bool[5] { true, false, true, true, true }, null);
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_Site", idx120, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDays", idx120, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DaysAgo"));
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDaysSolId", idx120, new ParameterRestriction("SiteId"), new ParameterRestriction("DaysAgo"), new ParameterRestriction("SolutionId"));
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageDaily_SiteDaysSolIdResId", idx120, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("DaysAgo"), new ParameterRestriction("SolutionId"), new ParameterRestriction("ResourceId"));
		sPSqlSchema.AddFKConstraint(table49, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table49, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		Table tbl13 = sPSqlSchema.AddTable("SolutionFiles", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SolutionLevel", SqlDbType.Int, nullable: false), new Column("SolutionHash", SqlDbType.NVarChar, 50, nullable: false), new Column("SolutionFilePath", SqlDbType.NVarChar, 255, nullable: false), new Column("Flags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: false), new Column("Size", SqlDbType.Int, nullable: false), new Column("Content", SqlDbType.VarBinary, -1, nullable: false), new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: true));
		Index idx121 = sPSqlSchema.AddIndex("SolutionFiles_BySolutionAndFilePath", tbl13, IndexType.ClusteredUnique, "SiteId", "SolutionWebId", "SolutionId", "SolutionLevel", "SolutionFilePath");
		sPSqlSchema.AddTVF("TVF_SolutionFiles_UniqueFile", idx121, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"), new ParameterRestriction("SolutionId"), new ParameterRestriction("SolutionLevel"), new ParameterRestriction("SolutionFilePath"));
		sPSqlSchema.AddTVF("TVF_SolutionFiles_AllFilesForSolution", idx121, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"), new ParameterRestriction("SolutionId"), new ParameterRestriction("SolutionLevel"));
		sPSqlSchema.AddTVF("TVF_SolutionFiles_AllFilesForSolutionAtAllLevels", idx121, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"), new ParameterRestriction("SolutionId"));
		sPSqlSchema.AddTVF("TVF_SolutionFiles_BySiteIdAndWebId", idx121, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SolutionWebId"));
		Table table50 = sPSqlSchema.AddTable("SolutionResourceUsageWindowed", PartitionOptions.ShouldDeleteWithoutIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ResourceId", SqlDbType.UniqueIdentifier, nullable: false), new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false), new Column("EndTime", SqlDbType.DateTime, nullable: false), new Column("DaysAgo", SqlDbType.Int, nullable: false), new Column("SampleCount", SqlDbType.Int, nullable: false), new Column("ResourceUsage", SqlDbType.Float, nullable: true));
		Index idx122 = sPSqlSchema.AddIndex("SolutionResourceUsageWindowed_Id", table50, IndexType.ClusteredPrimaryKey, FillFactor.Full, "Id", "SiteId");
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageWindowed_LTId", idx122, new ParameterLTRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageWindowed_LEQId", idx122, new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddFKConstraint(table50, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table50, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		Table table51 = sPSqlSchema.AddTable("SolutionResourceUsageLog", PartitionOptions.ShouldDeleteWithIdentity, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SolutionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ResourceId", SqlDbType.UniqueIdentifier, nullable: false), new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false), new Column("EndTime", SqlDbType.DateTime, nullable: false), new Column("SampleCount", SqlDbType.Int, nullable: false), new Column("ResourceUsage", SqlDbType.Float, nullable: true));
		Index idx123 = sPSqlSchema.AddIndex("SolutionResourceUsageLog_Id", table51, IndexType.ClusteredPrimaryKey, FillFactor.Full, "Id", "SiteId");
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageLog_LEQId", idx123, new ParameterLEQRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_SolutionResourceUsageLog_LTId", idx123, new ParameterLTRestriction("Id"));
		sPSqlSchema.AddFKConstraint(table51, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table51, new string[2] { "SiteId", "SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		Table table52 = sPSqlSchema.AddTable("WebPartLists", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "tp_SiteId", new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_WebPartID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_UserID", SqlDbType.Int, nullable: true), new Column("tp_Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"));
		Index idx124 = sPSqlSchema.AddIndex("WebPartLists_PageUrlID", table52, IndexType.ClusteredNonUnique, "tp_SiteId", "tp_PageUrlID", "tp_Level", "tp_UserID");
		Index idx125 = sPSqlSchema.AddIndex("WebPartLists_ListId", table52, IndexType.NonClusteredNonUnique, "tp_ListId");
		sPSqlSchema.AddTVF("TVF_WebPartLists_SitePageLvlUserPartIdListId", idx124, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_UserID"), new ParameterRestriction("tp_WebPartID"), new ParameterRestriction("tp_ListId"));
		sPSqlSchema.AddTVF("TVF_WebPartLists_SitePageLvlUser", idx124, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddTVF("TVF_WebPartLists_SitePageLvl", idx124, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_WebPartLists_SitePage", idx124, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"));
		sPSqlSchema.AddTVF("TVF_WebPartLists_Site", idx124, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_WebPartLists_List", idx125, new ParameterRestriction("tp_ListId"));
		sPSqlSchema.AddFKConstraint(table52, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table52, new string[2] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table52, new string[2] { "tp_SiteId", "tp_WebId" }, "AllWebs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddLevelConstraint(table52, "tp_Level");
		sPSqlSchema.AddFKConstraint(table52, new string[3] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, "AllDocs", new string[3] { "SiteId", "Id", "Level" });
		sPSqlSchema.AddFKConstraint(table52, new string[2] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table52, new string[3] { "tp_SiteId", "tp_WebPartID", "tp_Level" }, "AllWebParts", new string[3] { "tp_SiteId", "tp_ID", "tp_Level" });
		Table table53 = sPSqlSchema.AddTable("Personalization", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "tp_SiteId", new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_WebPartID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_UserID", SqlDbType.Int, nullable: false), new Column("tp_PartOrder", SqlDbType.Int, nullable: true), new Column("tp_ZoneID", SqlDbType.NVarChar, 64, nullable: true), new Column("tp_IsIncluded", SqlDbType.Bit, nullable: false), new Column("tp_FrameState", SqlDbType.TinyInt, nullable: false), new Column("tp_PerUserProperties", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_Cache", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_Size", SqlDbType.BigInt, nullable: false), new Column("tp_Deleted", SqlDbType.Bit, nullable: false, "0"));
		Index idx126 = sPSqlSchema.AddIndex("Personalization_PK", table53, IndexType.ClusteredPrimaryKey, "tp_SiteId", "tp_PageUrlID", "tp_WebPartID", "tp_UserID");
		Index idx127 = sPSqlSchema.AddIndex("Personalization_UserID", table53, IndexType.NonClusteredNonUnique, "tp_SiteId", "tp_UserID");
		sPSqlSchema.AddTVF("TVF_Personalization_Site", idx126, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_Personalization_SitePage", idx126, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"));
		sPSqlSchema.AddTVF("TVF_Personalization_SitePagePartId", idx126, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_WebPartID"));
		sPSqlSchema.AddTVF("TVF_Personalization_PK", idx126, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_WebPartID"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddTVF("TVF_Personalization_SiteUser", idx127, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddFKConstraint(table53, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table53, new string[2] { "tp_SiteId", "tp_PageUrlID" }, "AllDocs", new string[2] { "SiteId", "Id" });
		sPSqlSchema.AddFKConstraint(table53, new string[2] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint(table53, new string[2] { "tp_SiteId", "tp_WebPartID" }, "AllWebParts", new string[2] { "tp_SiteId", "tp_ID" });
		Table table54 = sPSqlSchema.AddTable("AllWebParts", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "tp_SiteId", new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_ID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_ListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_Type", SqlDbType.TinyInt, nullable: true), new Column("tp_Flags", SqlDbType.Int, nullable: true), new Column("tp_BaseViewID", SqlDbType.TinyInt, nullable: true), new Column("tp_DisplayName", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_Version", SqlDbType.Int, nullable: true), new Column("tp_PageUrlID", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_PartOrder", SqlDbType.Int, nullable: true), new Column("tp_ZoneID", SqlDbType.NVarChar, 64, nullable: true), new Column("tp_IsIncluded", SqlDbType.Bit, nullable: false, "1"), new Column("tp_FrameState", SqlDbType.TinyInt, nullable: false, "0"), new Column("tp_View", t2, nullable: true), new Column("tp_WebPartTypeId", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_AllUsersProperties", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_PerUserProperties", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_Cache", SqlDbType.VarBinary, -1, nullable: true), new Column("tp_UserID", SqlDbType.Int, nullable: true), new Column("tp_Source", SqlDbType.NVarChar, -1, nullable: true), new Column("tp_CreationTime", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("tp_Size", SqlDbType.BigInt, nullable: false), new Column("tp_Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("tp_Deleted", SqlDbType.Bit, nullable: false, "0"), new Column("tp_HasFGP", SqlDbType.Bit, nullable: false, "0"), new Column("tp_ContentTypeId", customType2, nullable: false, "0x"), new Column("tp_PageVersion", SqlDbType.Int, nullable: false, "0"), new Column("tp_SolutionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("tp_IsCurrentVersion", SqlDbType.Bit, nullable: false, "1"), new Column("tp_Assembly", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_Class", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_WebPartIdProperty", SqlDbType.NVarChar, 255, nullable: true), new Column("tp_SolutionWebId", SqlDbType.UniqueIdentifier, nullable: true));
		Index idx128 = sPSqlSchema.AddIndex("PageUrlID_FK", table54, IndexType.ClusteredNonUnique, "tp_SiteId", "tp_IsCurrentVersion", "tp_PageUrlID", "tp_PageVersion", "tp_Level", "tp_UserID");
		Index idx129 = sPSqlSchema.AddIndex("AllWebParts_UserID", table54, IndexType.NonClusteredNonUnique, "tp_SiteId", "tp_UserID");
		Index idx130 = sPSqlSchema.AddIndex("AllWebParts_IdNCI", table54, IndexType.NonClusteredUnique, "tp_SiteId", "tp_IsCurrentVersion", "tp_ID", "tp_PageVersion", "tp_Level");
		Index idx131 = sPSqlSchema.AddIndex("ListIdUserId_NCI", table54, IndexType.NonClusteredNonUnique, "tp_SiteId", "tp_ListId", "tp_IsCurrentVersion", "tp_PageVersion", "tp_UserID", "tp_Level", "tp_Type", "tp_Flags");
		Index idx132 = sPSqlSchema.AddIndex("AllWebParts_BySolution", table54, IndexType.NonClusteredNonUnique, "tp_SiteId", "tp_SolutionId", "tp_SolutionWebId");
		sPSqlSchema.AddTVF("TVF_AllWebParts_BySolution", idx132, TVF.LockHint.UpdLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_SolutionWebId"), new ParameterRestriction("tp_SolutionId"));
		sPSqlSchema.AddTVF("TVF_WebParts_ALL", idx128, new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ConstantRestriction("tp_PageVersion", "0"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_List", idx131, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_ListIsCurPageVer", idx131, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageVersion"));
		sPSqlSchema.AddTVF("TVF_WebParts_List", idx131, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ConstantRestriction("tp_PageVersion", "0"));
		sPSqlSchema.AddTVF("TVF_WebParts_ListUser", idx131, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddTVF("TVF_WebParts_ListUserLvl", idx131, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_UserID"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_WebParts_ListUserLvlType", idx131, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_ListId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_UserID"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_Type"));
		sPSqlSchema.AddTVF("TVF_WebParts_SitePartIdLvl", idx130, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ID"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_WebParts_SitePartId", idx130, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ID"), new ConstantRestriction("tp_PageVersion", "0"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SitePartId", idx130, new ParameterRestriction("tp_SiteId"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ID"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPartId", idx130, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ID"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteUser", idx129, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_CI", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_PageVersion"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVerLvl", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_PageVersion"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdGTPageVer", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"), new ParameterGTRestriction("tp_PageVersion"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVerGEQLvl", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_PageVersion"), new ParameterGEQRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageIdPageVer", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"), new ParameterRestriction("tp_PageVersion"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_Site", idx128, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SiteIsCurPageId", idx128, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_PageUrlID"));
		sPSqlSchema.AddTVF("TVF_AllWebParts_SitePageId", idx128, new ParameterRestriction("tp_SiteId"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_PageUrlID"));
		sPSqlSchema.AddTVF("TVF_WebParts_SitePageId", idx128, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_PageUrlID"), new ConstantRestriction("tp_PageVersion", "0"));
		sPSqlSchema.AddTVF("TVF_WebParts_SitePageIdLvl", idx128, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_PageUrlID"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_WebParts_CI", idx128, TVF.LockHint.NoLock, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_PageUrlID"), new ConstantRestriction("tp_PageVersion", "0"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_UserID"));
		sPSqlSchema.AddFKConstraint(table54, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table54, new string[2] { "tp_SiteId", "tp_ListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddFKConstraint("FKCONS_WEBPARTS_SITEIDPAGEIDLEVEL_NOTDELETED_DOCS", table54, new string[3] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, new string[2] { "tp_Deleted", "=0" }, "AllDocs", new string[3] { "SiteId", "Id", "Level" }, new string[2] { "DeleteTransactionId", "=0x" }, ForeignKeyConstraint.FKOptions.None);
		sPSqlSchema.AddFKConstraint("FKCONS_WEBPARTS_SITEIDPAGEIDLEVEL_DELETED_DOCS", table54, new string[3] { "tp_SiteId", "tp_PageUrlID", "tp_Level" }, new string[2] { "tp_Deleted", "=1" }, "AllDocs", new string[3] { "SiteId", "Id", "Level" }, new string[2] { "DeleteTransactionId", "<> 0x" }, ForeignKeyConstraint.FKOptions.None);
		sPSqlSchema.AddFKConstraint(table54, new string[2] { "tp_SiteId", "tp_SolutionId" }, "Solutions", new string[2] { "SiteId", "SolutionId" });
		sPSqlSchema.AddFKConstraint(table54, new string[2] { "tp_SiteId", "tp_UserID" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddLevelConstraint(table54, "tp_Level");
		sPSqlSchema.AddRangeConstraint(table54, "tp_Type", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.PAGETYPE"));
		Table table55 = sPSqlSchema.AddTable("AuditData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ItemType", SqlDbType.SmallInt, nullable: false), new Column("UserId", SqlDbType.Int, nullable: true), new Column("AppPrincipalId", SqlDbType.Int, nullable: true), new Column("MachineName", SqlDbType.NVarChar, 128, nullable: true), new Column("MachineIp", SqlDbType.NVarChar, 20, nullable: true), new Column("DocLocation", SqlDbType.NVarChar, 260, nullable: true), new Column("LocationType", SqlDbType.TinyInt, nullable: true), new Column("Occurred", SqlDbType.DateTime, nullable: false), new Column("Event", SqlDbType.Int, nullable: false), new Column("EventName", SqlDbType.NVarChar, 128, nullable: true), new Column("EventSource", SqlDbType.TinyInt, nullable: false), new Column("SourceName", SqlDbType.NVarChar, 256, nullable: true), new Column("EventData", SqlDbType.NVarChar, -1, nullable: true));
		Index idx133 = sPSqlSchema.AddIndex("AuditData_OnSiteOccurred", table55, IndexType.ClusteredNonUnique, "SiteId", "Occurred");
		Index idx134 = sPSqlSchema.AddIndex("AuditData_OnItem", table55, IndexType.NonClusteredNonUnique, "SiteId", "ItemId", "Occurred");
		sPSqlSchema.AddTVF("TVF_AuditData_Site", idx134, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AuditData_SiteOccurred", idx133, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterStrictlyBetweenRestriction("Occurred"));
		sPSqlSchema.AddTVF("TVF_AuditData_Item", idx134, new ParameterRestriction("SiteId"), new ParameterRestriction("ItemId"));
		sPSqlSchema.AddTVF("TVF_AuditData_ItemOccurred", idx134, TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ParameterRestriction("ItemId"), new ParameterStrictlyBetweenRestriction("Occurred"));
		sPSqlSchema.AddFKConstraint(table55, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddFKConstraint(table55, new string[2] { "SiteId", "UserId" }, "UserInfo", new string[2] { "tp_SiteId", "tp_Id" });
		sPSqlSchema.AddRangeConstraint(table55, "LocationType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditLocationType"));
		sPSqlSchema.AddRangeConstraint(table55, "ItemType", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditItemType"));
		sPSqlSchema.AddRangeConstraint(table55, "EventSource", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditEventSource"));
		sPSqlSchema.AddRangeConstraint(table55, "Event", Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPAuditEventType"));
		Table table56 = sPSqlSchema.AddTable("AllUserDataJunctions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "tp_SiteId", new Column("tp_SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("tp_IsCurrentVersion", SqlDbType.Bit, nullable: false, "CONVERT(bit,1)"), new Column("tp_ParentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_FieldId", SqlDbType.UniqueIdentifier, nullable: false), new Column("tp_CalculatedVersion", SqlDbType.Int, nullable: false), new Column("tp_Level", SqlDbType.TinyInt, nullable: false, "LEVEL_DEFAULT"), new Column("tp_UIVersion", SqlDbType.Int, nullable: false), new Column("tp_Id", SqlDbType.Int, nullable: false), new Column("tp_Ordinal", SqlDbType.Int, nullable: false), new Column("tp_SourceListId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx135 = sPSqlSchema.AddIndex("AllUserDataJunctions_PK", table56, IndexType.ClusteredPrimaryKey, "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_FieldId", "tp_Ordinal");
		Index idx136 = sPSqlSchema.AddIndex("AllUserDataJunctions_ReverseNCI", table56, IndexType.NonClusteredNonUnique, "tp_SourceListId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_FieldId", "tp_Id", "tp_CalculatedVersion");
		sPSqlSchema.AddTVF("TVF_AllUserDataJunctions_ListDelFldId", idx136, new ParameterRestriction("tp_SourceListId"), new ParameterRestriction("tp_DeleteTransactionId"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_FieldId"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_ListFldId", idx136, new ParameterRestriction("tp_SourceListId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_FieldId"));
		sPSqlSchema.AddTVF("TVF_AllUserDataJunctions_PK", idx135, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_FieldId"), new ParameterRestriction("tp_Ordinal"));
		sPSqlSchema.AddTVF("TVF_AllUserDataJunctions_PK_NoOrdinal", idx135, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_DeleteTransactionId"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_FieldId"));
		sPSqlSchema.AddTVF("TVF_AllUserDataJunctions_Site", idx135, new ParameterRestriction("tp_SiteId"));
		sPSqlSchema.AddTVF("TVF_AllUserDataJunctions_SiteDel", idx135, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_DeleteTransactionId"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteParIdDocId", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocId", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteParIdDocIdCalcVer", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantOrConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 0)", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocIdCalcVer", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctionsVersioned_SiteIsCurParIdDocIdCalcVerLvl", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ParameterRestriction("tp_IsCurrentVersion"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ParameterRestriction("tp_CalculatedVersion"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocId", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocIdLvl", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"));
		sPSqlSchema.AddTVF("TVF_UserDataJunctions_SiteParIdDocIdLvlFldId", idx135, new ParameterRestriction("tp_SiteId"), new ConstantRestriction("tp_DeleteTransactionId", "0x"), new ConstantRestriction("tp_IsCurrentVersion", "CONVERT(bit, 1)"), new ParameterRestriction("tp_ParentId"), new ParameterRestriction("tp_DocId"), new ConstantRestriction("tp_CalculatedVersion", "0"), new ParameterRestriction("tp_Level"), new ParameterRestriction("tp_FieldId"));
		sPSqlSchema.AddFKConstraint(table56, new string[1] { "tp_SiteId" }, "AllSites", new string[1] { "Id" });
		sPSqlSchema.AddDeleteTransactionConstraint(table56, "tp_SiteId", "tp_DeleteTransactionId", "RecycleBin");
		sPSqlSchema.AddLevelConstraint(table56, "tp_Level");
		sPSqlSchema.AddFKConstraint(table56, new string[5] { "tp_SiteId", "tp_DeleteTransactionId", "tp_ParentId", "tp_DocId", "tp_Level" }, "AllDocs", new string[5] { "SiteId", "DeleteTransactionId", "ParentId", "Id", "Level" });
		sPSqlSchema.AddFKConstraint(table56, new string[8] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_Ordinal" }, "AllUserData", new string[8] { "tp_SiteId", "tp_DeleteTransactionId", "tp_IsCurrentVersion", "tp_ParentId", "tp_DocId", "tp_CalculatedVersion", "tp_Level", "tp_RowOrdinal" });
		sPSqlSchema.AddFKConstraint(table56, new string[2] { "tp_SiteId", "tp_SourceListId" }, "AllLists", new string[2] { "tp_SiteId", "tp_Id" });
		Table tbl14 = sPSqlSchema.AddTable("AppPackages", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("PackageFingerprint", SqlDbType.Binary, 64, nullable: false), new Column("ProductId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Package", SqlDbType.VarBinary, -1, nullable: true, "0x"), new Column("VersionMajor", SqlDbType.Int, nullable: false), new Column("VersionMinor", SqlDbType.Int, nullable: false), new Column("VersionBuild", SqlDbType.Int, nullable: false), new Column("VersionRevision", SqlDbType.Int, nullable: false), new Column("Title", SqlDbType.NVarChar, 512, nullable: true), new Column("TitleToken", SqlDbType.NVarChar, 520, nullable: true), new Column("IsDownloadInvalidated", SqlDbType.Bit, nullable: false), new Column("DownloadProgress", SqlDbType.Float, nullable: false), new Column("IsDownloadComplete", SqlDbType.Bit, nullable: false), new Column("LastDownloadProgressUpdate", SqlDbType.DateTime, nullable: false), new Column("Manifest", SqlDbType.VarBinary, -1, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx137 = sPSqlSchema.AddIndex("AppPackages_PK", tbl14, IndexType.ClusteredPrimaryKey, "SiteId", "PackageFingerprint");
		Index idx138 = sPSqlSchema.AddIndex("AppPackages_ProductIdVersion", tbl14, IndexType.NonClusteredNonUnique, "SiteId", "ProductId", "VersionMajor", "VersionMinor", "VersionBuild", "VersionRevision");
		sPSqlSchema.AddTVF("TVF_AppPackages_ProductIdVersion", idx138, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("ProductId"), new ParameterRestriction("VersionMajor"), new ParameterRestriction("VersionMinor"), new ParameterRestriction("VersionBuild"), new ParameterRestriction("VersionRevision"));
		sPSqlSchema.AddTVF("TVF_AppPackages_PackageFingerprint", idx137, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"));
		sPSqlSchema.AddTVF("TVF_AppPackages_ProductId", idx137, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("ProductId"));
		sPSqlSchema.AddTVF("TVF_AppPackages_PackageFingerprint_ProductIdGT", idx137, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"), new ParameterGTRestriction("ProductId"));
		sPSqlSchema.AddTableValuedType("tvpArrayOfSPApps", new Column("AssetId", SqlDbType.NVarChar, 16, nullable: false), new Column("State", SqlDbType.TinyInt, nullable: false), new Column("SafeState", SqlDbType.TinyInt, nullable: false), new Column("VersionMajor", SqlDbType.Int, nullable: true), new Column("VersionMinor", SqlDbType.Int, nullable: true), new Column("VersionBuild", SqlDbType.Int, nullable: true), new Column("VersionRevision", SqlDbType.Int, nullable: true));
		sPSqlSchema.AddTableValuedType("tvpArrayOfInternalSPApps", new Column("ProductId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SubscriptionId", SqlDbType.VarBinary, 16, nullable: true), new Column("State", SqlDbType.TinyInt, nullable: false), new Column("VersionMajor", SqlDbType.Int, nullable: true), new Column("VersionMinor", SqlDbType.Int, nullable: true), new Column("VersionBuild", SqlDbType.Int, nullable: true), new Column("VersionRevision", SqlDbType.Int, nullable: true));
		Index idx139 = sPSqlSchema.AddIndex("AppPackages_ProductId", tbl14, IndexType.NonClusteredNonUnique, "ProductId", "SiteId");
		sPSqlSchema.AddTVF("TVF_AppPackages_CrossSiteProductId", idx139, TVF.LockHint.None, new ParameterRestriction("ProductId"));
		Index idx140 = sPSqlSchema.AddIndex("AppPackages_IsDownloadCompleteLastDownloadProgressUpdate", tbl14, IndexType.NonClusteredNonUnique, "IsDownloadComplete", "LastDownloadProgressUpdate");
		sPSqlSchema.AddTVF("TVF_AppPackages_IsDownloadCompleteLastDownloadProgressUpdateLT", idx140, TVF.LockHint.None, new ParameterRestriction("IsDownloadComplete"), new ParameterLTRestriction("LastDownloadProgressUpdate"));
		Table tbl15 = sPSqlSchema.AddTable("AppSourceInfo", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SourceInfoId", SqlDbType.UniqueIdentifier, nullable: false), new Column("AppSource", SqlDbType.TinyInt, nullable: false), new Column("PackageFingerprint", SqlDbType.Binary, 64, nullable: false), new Column("UpdateAvailable", SqlDbType.Bit, nullable: false), new Column("IsDisabled", SqlDbType.Bit, nullable: false), new Column("SourceState", SqlDbType.TinyInt, nullable: false), new Column("ContentMarket", SqlDbType.NVarChar, 10, nullable: true), new Column("AssetId", SqlDbType.NVarChar, 16, nullable: true), new Column("TempIconUrl", SqlDbType.NVarChar, 2080, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx141 = sPSqlSchema.AddIndex("AppSourceInfo_SourceInfoId", tbl15, IndexType.ClusteredPrimaryKey, "SiteId", "SourceInfoId");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_SourceInfoId", idx141, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("SourceInfoId"));
		Index idx142 = sPSqlSchema.AddIndex("AppSourceInfo_AssetId", tbl15, IndexType.NonClusteredNonUnique, "AssetId", "SiteId", "ContentMarket", "PackageFingerprint");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AssetId", idx142, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AssetId"));
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdContentMarketPackageFingerprint", idx142, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AssetId"), new ParameterRestriction("ContentMarket"), new ParameterRestriction("PackageFingerprint"));
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdAllSites_AppSource", idx142, TVF.LockHint.None, new ParameterRestriction("AssetId"), new ParameterRestriction("AppSource"));
		Index idx143 = sPSqlSchema.AddIndex("AppSourceInfo_AssetIdIsDisabled", tbl15, IndexType.NonClusteredNonUnique, "AssetId", "IsDisabled");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdDisabled", idx143, TVF.LockHint.None, new ParameterRestriction("AssetId"), new ParameterRestriction("IsDisabled"));
		Index idx144 = sPSqlSchema.AddIndex("AppSourceInfo_AssetIdContentMarket", tbl15, IndexType.NonClusteredNonUnique, "AssetId", "ContentMarket");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AssetIdGTAllSites_AppSource", idx144, TVF.LockHint.NoLock, new ParameterGTRestriction("AssetId"), new ParameterRestriction("AppSource"));
		Index idx145 = sPSqlSchema.AddIndex("AppSourceInfo_PackageFingerprint", tbl15, IndexType.NonClusteredNonUnique, "PackageFingerprint", "SiteId");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint", idx145, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"));
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint_Holdlock", idx145, TVF.LockHint.HoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"));
		Index idx146 = sPSqlSchema.AddIndex("AppSourceInfo_AppSource", tbl15, IndexType.NonClusteredNonUnique, "AppSource");
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_AppSource", idx146, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppSource"));
		sPSqlSchema.AddTVF("TVF_AppSourceInfo_PackageFingerprint_AppSource", idx145, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"), new ParameterRestriction("AppSource"));
		Table tbl16 = sPSqlSchema.AddTable("AppJobs", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("InstallationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Operation", SqlDbType.Int, nullable: false), new Column("IsCancelled", SqlDbType.Bit, nullable: false), new Column("IsManuallyCancelled", SqlDbType.Bit, nullable: false), new Column("IsCommitted", SqlDbType.Bit, nullable: false), new Column("CreationTime", SqlDbType.DateTime, nullable: false), new Column("JobCreatorId", SqlDbType.Int, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx147 = sPSqlSchema.AddIndex("AppJobs_PK", tbl16, IndexType.ClusteredPrimaryKey, "SiteId", "Id");
		Index idx148 = sPSqlSchema.AddIndex("AppJobs_InstallationId", tbl16, IndexType.NonClusteredNonUnique, "SiteId", "InstallationId");
		sPSqlSchema.AddTVF("TVF_AppJobs_Id", idx147, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AppJobs_InstallationId", idx148, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("InstallationId"));
		Table tbl17 = sPSqlSchema.AddTable("AppInstallations", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("Status", SqlDbType.TinyInt, nullable: false), new Column("InError", SqlDbType.Bit, nullable: false), new Column("SourceInfoId", SqlDbType.UniqueIdentifier, nullable: false), new Column("PreviousSourceInfoId", SqlDbType.UniqueIdentifier, nullable: true), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("OAuthAppId", SqlDbType.NVarChar, 256, nullable: true), new Column("LaunchUrl", SqlDbType.NVarChar, 2080, nullable: true), new Column("AppWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("RemoteAppUrl", SqlDbType.NVarChar, 2080, nullable: true), new Column("CreationTime", SqlDbType.DateTime, nullable: false), new Column("TenantAppDataUpdateTime", SqlDbType.DateTime, nullable: true), new Column("TenantAppData", SqlDbType.NVarChar, -1, nullable: true), new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LastJobOperation", SqlDbType.Int, nullable: false), new Column("WasLastJobCancelled", SqlDbType.Bit, nullable: false), new Column("WasLastJobManuallyCancelled", SqlDbType.Bit, nullable: false), new Column("IsIconHosted", SqlDbType.Bit, nullable: false), new Column("CreatorId", SqlDbType.Int, nullable: false), new Column("DisableAuthority", SqlDbType.TinyInt, nullable: false), new Column("AsyncDownloadAppSourceInfoId", SqlDbType.UniqueIdentifier, nullable: true), new Column("InstallationLocale", SqlDbType.Int, nullable: false, CultureInfo.InvariantCulture.LCID.ToString(CultureInfo.InvariantCulture)), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("QuotaCounterState", SqlDbType.TinyInt, nullable: true), new Column("SettingsPageUrl", SqlDbType.NVarChar, 2080, nullable: true));
		Index idx149 = sPSqlSchema.AddIndex("AppInstallations_PK", tbl17, IndexType.ClusteredPrimaryKey, "SiteId", "Id");
		Index idx150 = sPSqlSchema.AddIndex("AppInstallations_WebIdSourceInfoId", tbl17, IndexType.NonClusteredNonUnique, "SiteId", "WebId", "SourceInfoId");
		Index idx151 = sPSqlSchema.AddIndex("AppInstallations_SourceInfoIdAllWebs", tbl17, IndexType.NonClusteredNonUnique, "SiteId", "SourceInfoId", "Status");
		Index idx152 = sPSqlSchema.AddIndex("AppInstallations_PreviousSourceInfoId", tbl17, IndexType.NonClusteredNonUnique, "SiteId", "PreviousSourceInfoId");
		Index idx153 = sPSqlSchema.AddIndex("AppInstallations_AppPrincipal", tbl17, IndexType.NonClusteredNonUnique, "SiteId", "OAuthAppId");
		sPSqlSchema.AddTVF("TVF_AppInstallations_SiteId", idx149, TVF.LockHint.None, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_Id", idx149, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_WebId", idx150, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_WebIdSourceInfoId", idx150, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("WebId"), new ParameterRestriction("SourceInfoId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_SourceInfoId", idx151, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("SourceInfoId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_PreviousSourceInfoId", idx152, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PreviousSourceInfoId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_SourceInfoId_Holdlock", idx151, TVF.LockHint.HoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("SourceInfoId"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_SourceInfoIdStatus", idx151, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("SourceInfoId"), new ParameterRestriction("Status"));
		sPSqlSchema.AddTVF("TVF_AppInstallations_AppPrincipal", idx153, TVF.LockHint.HoldLock, new ParameterRestriction("SiteId"), new ParameterRestriction("OAuthAppId"));
		Table tbl18 = sPSqlSchema.AddTable("AppLifecycleErrors", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("InstallationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ErrorDetails", SqlDbType.NVarChar, -1, nullable: false));
		Index idx154 = sPSqlSchema.AddIndex("AppLifecycleErrors_IX", tbl18, IndexType.ClusteredNonUnique, "SiteId", "InstallationId");
		sPSqlSchema.AddTVF("TVF_AppLifecycleErrors_Id", idx154, TVF.LockHint.UpdLock, new ParameterRestriction("SiteId"), new ParameterRestriction("InstallationId"));
		Table table57 = sPSqlSchema.AddTable("AppTasks", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TaskId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TaskType", SqlDbType.NVarChar, 600, nullable: false), new Column("TaskData", SqlDbType.VarBinary, -1, nullable: false), new Column("PulledTime", SqlDbType.DateTime, nullable: true, "NULL"), new Column("FinishedTime", SqlDbType.DateTime, nullable: true, "NULL"), new Column("Retries", SqlDbType.Int, nullable: false, "0"), new Column("TaskCloneId", SqlDbType.UniqueIdentifier, nullable: true), new Column("EstimatedDurationMinutes", SqlDbType.Int, nullable: false), new Column("RegisteredTime", SqlDbType.DateTime, nullable: false), new Column("TimeoutTime", SqlDbType.DateTime, nullable: true), new Column("IsRollback", SqlDbType.Bit, nullable: false), new Column("TaskOperation", SqlDbType.Int, nullable: false), new Column("CancelledWhileInProgress", SqlDbType.Bit, nullable: false), new Column("LastPullerHostName", SqlDbType.NVarChar, 255, nullable: true), new Column("IsolationKey", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx155 = sPSqlSchema.AddIndex("AppTasks_PK", table57, IndexType.ClusteredPrimaryKey, "SiteId", "TaskId");
		Index idx156 = sPSqlSchema.AddIndex("AppTasks_TaskCloneId", table57, IndexType.NonClusteredNonUnique, "SiteId", "TaskCloneId");
		Index idx157 = sPSqlSchema.AddIndex("AppTasks_JobId", table57, IndexType.NonClusteredNonUnique, "SiteId", "JobId", "FinishedTime");
		Index idx158 = sPSqlSchema.AddIndex("AppTasks_TimeoutTime", table57, IndexType.NonClusteredNonUnique, FillFactor.Full, "PulledTime", "FinishedTime", "TimeoutTime");
		Index idx159 = sPSqlSchema.AddIndex("AppTasks_Retries", table57, IndexType.NonClusteredNonUnique, "Retries", "SiteId");
		sPSqlSchema.AddIndex("AppTasks_SiteIdJobIdRetries", table57, IndexType.NonClusteredNonUnique, "SiteId", "JobId", "Retries");
		sPSqlSchema.AddFKConstraint(table57, new string[1] { "JobId" }, "AppJobs", new string[1] { "Id" });
		sPSqlSchema.AddTVF("TVF_AppTasks_TaskId", idx155, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("TaskId"));
		sPSqlSchema.AddTVF("TVF_AppTasks_JobId", idx157, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("JobId"));
		sPSqlSchema.AddTVF("TVF_AppTasks_JobIdFinishedTime", idx157, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("JobId"), new ParameterRestriction("FinishedTime"));
		sPSqlSchema.AddTVF("TVF_AppTasks_TimeoutTimeLT", idx158, TVF.LockHint.None, new ParameterLTRestriction("TimeoutTime"));
		sPSqlSchema.AddTVF("TVF_AppTasks_SiteId", idx155, TVF.LockHint.None, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AppTasks_TaskCloneId", idx156, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("TaskCloneId"));
		sPSqlSchema.AddTVF("TVF_AppTasks_AllSites_RetriesLessThan", idx159, TVF.LockHint.None, new ParameterLEQRestriction("Retries"));
		sPSqlSchema.AddTVF("TVF_AppTasks_JobIdRetriesGT", idx159, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("JobId"), new ParameterGTRestriction("Retries"));
		Table table58 = sPSqlSchema.AddTable("AppTaskDependencies", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("TaskId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DependsOnTaskId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx160 = sPSqlSchema.AddIndex("AppTaskDependencies_PK", table58, IndexType.ClusteredPrimaryKey, "SiteId", "TaskId", "DependsOnTaskId");
		Index idx161 = sPSqlSchema.AddIndex("AppTaskDependencies_DependsOnTaskId", table58, IndexType.NonClusteredNonUnique, "SiteId", "DependsOnTaskId");
		sPSqlSchema.AddFKConstraint("AppTaskDependencies_TaskID_FK", table58, new string[1] { "TaskId" }, "AppTasks", new string[1] { "TaskId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPSqlSchema.AddFKConstraint(table58, new string[1] { "DependsOnTaskId" }, "AppTasks", new string[1] { "TaskId" });
		sPSqlSchema.AddTVF("TVF_AppTaskDependencies_SiteId", idx160, TVF.LockHint.None, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_AppTaskDependencies_TaskId", idx160, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("TaskId"));
		sPSqlSchema.AddTVF("TVF_AppTaskDependencies_DependsOnTaskId", idx161, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("DependsOnTaskId"));
		Table table59 = sPSqlSchema.AddTable("AppInstallationProperty", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("InstallationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TaskType", SqlDbType.NVarChar, 256, nullable: false), new Column("ValueKey", SqlDbType.NVarChar, 2080, nullable: false), new Column("Value", SqlDbType.NVarChar, 2080, nullable: true), new Column("IsolationKey", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx162 = sPSqlSchema.AddIndex("AppInstallationProperty_InstallationIdTaskType", table59, IndexType.ClusteredNonUnique, "SiteId", "InstallationId", "IsolationKey", "TaskType");
		sPSqlSchema.AddFKConstraint(table59, new string[1] { "InstallationId" }, "AppInstallations", new string[1] { "Id" });
		sPSqlSchema.AddTVF("TVF_AppInstallationProperty_InstallationIdIsolationKeyTaskType", idx162, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("InstallationId"), new ParameterRestriction("IsolationKey"), new ParameterRestriction("TaskType"));
		sPSqlSchema.AddTVF("TVF_AppInstallationProperty_InstallationId", idx162, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("InstallationId"));
		Table tbl19 = sPSqlSchema.AddTable("AppResources", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("PackageFingerprint", SqlDbType.Binary, 64, nullable: false), new Column("LanguageCultureId", SqlDbType.Int, nullable: false), new Column("Name", SqlDbType.NVarChar, 520, nullable: false), new Column("Value", SqlDbType.NVarChar, -1, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx163 = sPSqlSchema.AddIndex("AppResources_PK", tbl19, IndexType.ClusteredPrimaryKey, "SiteId", "PackageFingerprint", "LanguageCultureId", "Name");
		sPSqlSchema.AddTableValuedType("tvpAppResourceEntries", new Column("LanguageCultureId", SqlDbType.Int, nullable: false), new Column("Name", SqlDbType.NVarChar, 520, nullable: false), new Column("Value", SqlDbType.NVarChar, -1, nullable: false));
		sPSqlSchema.AddTVF("TVF_AppResources_PackageFingerprint", idx163, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("PackageFingerprint"));
		sPSqlSchema.AddTVF("TVF_AppResources_PackageFingerprintLanguageCultureId", idx163, TVF.LockHint.None, new ParameterRestriction("PackageFingerprint"), new ParameterRestriction("LanguageCultureId"), new ParameterRestriction("Name"), new ParameterRestriction("SiteId"));
		Table tbl20 = sPSqlSchema.AddTable("AppRuntimeMetadata", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IsUpgrading", SqlDbType.Bit, nullable: false), new Column("IsInstalled", SqlDbType.Bit, nullable: false), new Column("IsKilled", SqlDbType.Bit, nullable: false), new Column("OAuthAppId", SqlDbType.NVarChar, 256, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx164 = sPSqlSchema.AddIndex("AppRuntimeMetadata_PK", tbl20, IndexType.ClusteredPrimaryKey, "SiteId", "AppInstanceId");
		sPSqlSchema.AddTVF("TVF_AppRuntimeMetadata_AppInstanceId", idx164, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"));
		Table tbl21 = sPSqlSchema.AddTable("AppRuntimeSubstitutionDictionary", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ValueKey", SqlDbType.NVarChar, 50, nullable: false), new Column("ValueString", SqlDbType.NVarChar, 2080, nullable: true), new Column("ValueWebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx165 = sPSqlSchema.AddIndex("AppRuntimeSubstitutionDictionary_PK", tbl21, IndexType.ClusteredPrimaryKey, "SiteId", "AppInstanceId", "ValueKey");
		sPSqlSchema.AddTVF("TVF_AppRuntimeSubstitutionDictionary_AppInstanceId", idx165, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"));
		Table tbl22 = sPSqlSchema.AddTable("AppRuntimeIcons", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.On, "SiteId", new Column("AppInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("IconId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Icon", SqlDbType.VarBinary, -1, nullable: false), new Column("IsActive", SqlDbType.Bit, nullable: false), new Column("IconFormat", SqlDbType.TinyInt, nullable: false), new Column("PackageFingerprint", SqlDbType.VarBinary, 64, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx166 = sPSqlSchema.AddIndex("AppRuntimeIcons_PK", tbl22, IndexType.ClusteredPrimaryKey, "SiteId", "AppInstanceId", "IconId");
		sPSqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceId", idx166, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"));
		sPSqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceIdIconId", idx166, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"), new ParameterRestriction("IconId"));
		Index idx167 = sPSqlSchema.AddIndex("AppRuntimeIcons_AppInstanceIdActive", tbl22, IndexType.NonClusteredUnique, "SiteId", "AppInstanceId", "IsActive");
		sPSqlSchema.AddTVF("TVF_AppRuntimeIcons_AppInstanceIdActive", idx167, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstanceId"), new ConstantRestriction("IsActive", "1"));
		Table tbl23 = sPSqlSchema.AddTable("AppDatabaseMetadata", PartitionOptions.AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("AppInstallationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DatabaseName", SqlDbType.NVarChar, 128, nullable: false), new Column("ReferenceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TargetAppId", SqlDbType.NVarChar, 256, nullable: true), new Column("AppSource", SqlDbType.TinyInt, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx168 = sPSqlSchema.AddIndex("AppDatabaseMetadata_PK", tbl23, IndexType.ClusteredPrimaryKey, "SiteId", "AppInstallationId");
		sPSqlSchema.AddTVF("TVF_AppDatabaseMetadata_AppInstallationId", idx168, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("AppInstallationId"));
		Table tbl24 = sPSqlSchema.AddTable("AppSubscriptionCosts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SubscriptionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Cost", SqlDbType.BigInt, nullable: false));
		Index idx169 = sPSqlSchema.AddIndex("AppSubscriptionCosts_PK", tbl24, IndexType.ClusteredPrimaryKey, "SubscriptionId");
		sPSqlSchema.AddTVF("TVF_AppSubscriptionCosts_SubscriptionId_UpdHoldLock", idx169, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SubscriptionId"));
		Table tbl25 = sPSqlSchema.AddTable("SiteHealthCheckResults", PartitionOptions.ShouldDelete, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RuleId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Status", SqlDbType.TinyInt, nullable: false), new Column("Message", SqlDbType.NVarChar, -1, nullable: false), new Column("TimeStamp", SqlDbType.DateTime, nullable: false));
		sPSqlSchema.AddIndex("SiteHealthCheckResults_PK", tbl25, IndexType.ClusteredPrimaryKey, "SiteId", "RuleId");
		Table table60 = sPSqlSchema.AddTable("PreviewSiteRequests", PartitionOptions.ShouldDelete, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RequestDate", SqlDbType.DateTime, nullable: false), new Column("Status", SqlDbType.TinyInt, nullable: false), new Column("RequestUpgrade", SqlDbType.Bit, nullable: false), new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, nullable: true), new Column("LastProcessDate", SqlDbType.DateTime, nullable: false, "GETUTCDATE()"), new Column("RetryCount", SqlDbType.Int, nullable: false, "0"), new Column("NewSiteId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DestinationDbId", SqlDbType.UniqueIdentifier, nullable: true), new Column("SendEmail", SqlDbType.Bit, nullable: false, "0"));
		Index idx170 = sPSqlSchema.AddIndex("PreviewSiteRequests_SiteId", table60, IndexType.ClusteredPrimaryKey, "SiteId");
		sPSqlSchema.AddTVF("TVF_PreviewSiteRequests_SiteId", idx170, TVF.LockHint.NoLock | TVF.LockHint.UpdLock | TVF.LockHint.XLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddFKConstraint(table60, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table61 = sPSqlSchema.AddTable("SiteUpgradeSessions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SubscriptionId", SqlDbType.VarBinary, 16, nullable: true), new Column("SessionId", SqlDbType.UniqueIdentifier, nullable: false, "N'00000000-0000-0000-0000-000000000000'"), new Column("RequestDate", SqlDbType.DateTime, nullable: false), new Column("SessionXML", SqlDbType.NVarChar, -1, nullable: false), new Column("UpgradeStatus", SqlDbType.Int, nullable: false, "0"), new Column("UpgradeType", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.Int, nullable: false, "0"), new Column("WarningCount", SqlDbType.Int, nullable: false, "0"), new Column("StartTime", SqlDbType.DateTime, nullable: false, "0"), new Column("LastUpdated", SqlDbType.DateTime, nullable: false, "0"), new Column("RetryCount", SqlDbType.Int, nullable: false, "0"), new Column("LogFileLocation", SqlDbType.NVarChar, 260, nullable: false), new Column("SendEmail", SqlDbType.Bit, nullable: false, "0"));
		Index idx171 = sPSqlSchema.AddIndex("SiteUpgradeSessions_Queue", table61, IndexType.ClusteredUnique, "UpgradeStatus", "RequestDate", "SiteId");
		Index idx172 = sPSqlSchema.AddIndex("SiteUpgradeSessions_SiteId", table61, IndexType.NonClusteredUnique, "SiteId");
		sPSqlSchema.AddTVF("TVF_SiteUpgradeSessions_SiteId", idx172, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddTVF("TVF_SiteUpgradeSessions_InProgress", idx171, TVF.LockHint.None, new ConstantRestriction("UpgradeStatus", "1"));
		sPSqlSchema.AddFKConstraint(table61, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		Table table62 = sPSqlSchema.AddTable("SiteUserSyncQueue", PartitionOptions.None, LargeValueTypesOffRowOption.Off, "SiteId", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("LastAttempt", SqlDbType.DateTime, nullable: false), new Column("RetryCount", SqlDbType.Int, nullable: false), new Column("ForceSync", SqlDbType.Bit, nullable: false), new Column("ErrorMessage", SqlDbType.NVarChar, -1, nullable: true));
		Index idx173 = sPSqlSchema.AddIndex("SiteUserSyncQueue_SiteId", table62, IndexType.ClusteredPrimaryKey, "SiteId");
		sPSqlSchema.AddTVF("TVF_SiteUserSyncQueue_SiteId", idx173, TVF.LockHint.UpdHoldLock, new ParameterRestriction("SiteId"));
		sPSqlSchema.AddFKConstraint(table62, new string[1] { "SiteId" }, "AllSites", new string[1] { "Id" });
		return sPSqlSchema;
	}

	public SPSqlSchema(SqlDbType partitionType)
		: base(partitionType)
	{
	}

	private static string GetMinValueForType(SqlDbType type)
	{
		return type switch
		{
			SqlDbType.Bit => "0", 
			SqlDbType.UniqueIdentifier => "'00000000-0000-0000-0000-000000000000'", 
			SqlDbType.VarBinary => "0x", 
			SqlDbType.BigInt => "-9223372036854775808", 
			SqlDbType.Int => "-2147483648", 
			SqlDbType.TinyInt => "0", 
			_ => null, 
		};
	}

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
		foreach (Index value in table.Indicies.Values)
		{
			if (Index.IsIndexTypeClustered(value.Type) && Index.IsIndexTypeUnique(value.Type))
			{
				index = value;
				break;
			}
		}
		if (index == null)
		{
			ULS.SendTraceTag(22062852u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetPagedCopyTableSql could not get find a unique clustered index for {0}", table.Name);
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
				_ = string.Empty;
				string text = string.Format(CultureInfo.InvariantCulture, "@{0}Last", new object[1] { column2.Name });
				string minValueForType = GetMinValueForType(column2.BaseType);
				if (minValueForType == null)
				{
					ULS.SendTraceTag(22062853u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetPagedCopyTableSql could not get minValue for {0} (type {1})", column2.Name, column2.BaseType.ToString());
					return null;
				}
				list.Add(text);
				list2.Add(column2.Name);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "DECLARE {0} {1} = {2}\r\n", new object[3]
				{
					text,
					column2.GetTypeAsString(),
					minValueForType
				});
				if (stringBuilder5.Length > 0)
				{
					stringBuilder5.Append(",\r\n            ");
				}
				stringBuilder5.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[2] { text, column2.Name });
			}
		}
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			for (int i = 0; i < num; i++)
			{
				stringBuilder6.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
				{
					list2[i],
					list[i]
				});
				stringBuilder6.Append(" AND\r\n                ");
			}
			stringBuilder6.AppendFormat(CultureInfo.InvariantCulture, "{0} > {1}", new object[2]
			{
				list2[num],
				list[num]
			});
			if (num > 0)
			{
				stringBuilder6.Append(" OR\r\n            ");
			}
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SET NOCOUNT ON\r\n\r\nDECLARE @BatchSize int = {0}\r\n{1} \r\nWHILE (NULL IS NULL)\r\nBEGIN\r\n    INSERT INTO {2}\r\n        ({3})\r\n        SELECT TOP (@BatchSize)\r\n            {4}\r\n        FROM\r\n            {5} WITH (NOLOCK, INDEX={6})\r\n        WHERE\r\n            ({7}) AND \r\n            (\r\n            {8}\r\n            )\r\n        ORDER BY\r\n            {9}\r\n    \r\n        IF (@@RowCount < @BatchSize)\r\n            BREAK\r\n    \r\n        SELECT TOP 1\r\n            {10}\r\n        FROM\r\n            (\r\n            SELECT TOP (@BatchSize)\r\n                {9}\r\n            FROM\r\n                {5} WITH (NOLOCK, INDEX={6})\r\n            WHERE\r\n                {7} AND \r\n                (\r\n                {8}\r\n                )\r\n            ORDER BY\r\n                {9}\r\n            ) AS T1\r\n        ORDER BY\r\n            {11}\r\nEND\r\n", batchSize, stringBuilder2.ToString(), qualifiedDestinationTableName, dstCols, srcCols, qualifiedSourceTableName, index.Name, sqlWhere, stringBuilder6.ToString(), stringBuilder3.ToString(), stringBuilder5.ToString(), stringBuilder4.ToString());
		return stringBuilder.ToString();
	}

	internal override string GetCopyTableSql(Table table, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, string dstCols, string srcCols, bool useBatching)
	{
		string result = string.Empty;
		if (table.Name == "SiteVersions")
		{
			if (dstCols != "SiteId,WebId,VersionId,Version,TimeStamp,UserName")
			{
				throw new InvalidOperationException();
			}
			result = string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\n;WITH MaxSiteVersions AS\r\n(SELECT\r\n    SiteId AS MSVSiteId, WebId AS MSVWebId, VersionId AS MSVVersionId, Max(Id) AS MSVId\r\nFROM\r\n    {0}\r\nWHERE \r\n    {1}\r\nGROUP BY\r\n    SiteId, WebId, VersionId)\r\nINSERT INTO\r\n    {2}\r\n    ({3})\r\nSELECT\r\n    {4}\r\nFROM\r\n    MaxSiteVersions MSV\r\nINNER JOIN\r\n    SiteVersions\r\nON\r\n    MSV.MSVSiteId = SiteId AND\r\n    MSV.MSVWebId = WebId AND\r\n    MSV.MSVVersionId = VersionId AND\r\n    MSV.MSVId = Id\r\n", qualifiedSourceTableName, sqlWhere, qualifiedDestinationTableName, dstCols, srcCols);
		}
		else
		{
			if (!useBatching)
			{
				return null;
			}
			if (table.Name == "DocStreams")
			{
				result = GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 50);
			}
			else if (table.Name == "AllDocs")
			{
				result = GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
			}
			else if (table.Name == "AllDocVersions")
			{
				result = GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
			}
			else if (table.Name == "AllUserData")
			{
				result = GetPagedCopyTableSql(table, qualifiedSourceTableName, qualifiedDestinationTableName, sqlWhere, dstCols, srcCols, 1000);
			}
		}
		return result;
	}

	public static void GenerateDeleteProcedure(SqlSchema sch, TextWriter sw, string sprocName)
	{
		if (sch.PartitionColumnType.Value != SqlDbType.UniqueIdentifier)
		{
			throw new NotSupportedException();
		}
		sw.WriteLine("\r\nIF EXISTS (SELECT * from sys.objects where object_id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(object_id, N'IsProcedure') = 1)\r\nDROP PROCEDURE [dbo].[{0}]\r\nGO\r\nCREATE PROCEDURE dbo.{0}\r\n(\r\n    @PartitionId uniqueidentifier,\r\n    @DeleteIsForMigration bit,\r\n    @TimeoutSeconds int = NULL\r\n)\r\nAS\r\n    SET NOCOUNT ON\r\n\r\n    DECLARE @StartDTM datetime = GETUTCDATE()\r\n", sprocName);
		foreach (Table value in sch.Tables.Values)
		{
			if (!Table.CanDelete(value.BackupSetting))
			{
				continue;
			}
			string text = null;
			foreach (Index value2 in value.Indicies.Values)
			{
				if (Index.IsIndexTypeClustered(value2.Type))
				{
					text = value2.Name;
				}
			}
			if (text == null)
			{
				throw new InvalidOperationException("Could not find CI to use for DELETE");
			}
			if ((value.BackupSetting & PartitionOptions.ShouldDelete) != PartitionOptions.None && (value.BackupSetting & PartitionOptions.ShouldDeleteOnlyOnMigrate) != PartitionOptions.None)
			{
				sw.WriteLine("\r\n    IF(@DeleteIsForMigration = 1)\r\n    BEGIN\r\n");
			}
			sw.WriteLine("\r\n    WHILE (1=1)\r\n    BEGIN\r\n        DELETE TOP (1000)\r\n            TBL\r\n        FROM\r\n            {0} AS TBL WITH (INDEX={1})\r\n        WHERE\r\n            TBL.{2} = @PartitionId\r\n        IF (@@ROWCOUNT = 0)\r\n            BREAK\r\n        IF (@TimeoutSeconds IS NOT NULL AND DATEDIFF(second, @StartDTM, GETUTCDATE()) > @TimeoutSeconds)\r\n            RETURN {3}\r\n    END\r\n    IF (@TimeoutSeconds IS NOT NULL AND DATEDIFF(second, @StartDTM, GETUTCDATE()) > @TimeoutSeconds)\r\n        RETURN {3}\r\n", value.Name, text, value.PartitionColumn.Name, 1237);
			if ((value.BackupSetting & PartitionOptions.ShouldDelete) != PartitionOptions.None && (value.BackupSetting & PartitionOptions.ShouldDeleteOnlyOnMigrate) != PartitionOptions.None)
			{
				sw.WriteLine("\r\n    END\r\n");
			}
		}
		sw.WriteLine("\r\n    RETURN 0\r\nGO");
	}

	public static void GenerateFindPartitionOrphans(SqlSchema sch, TextWriter sw, string sprocName)
	{
		if (sch.PartitionColumnType.Value != SqlDbType.UniqueIdentifier)
		{
			throw new NotSupportedException();
		}
		sw.WriteLine("\r\nIF EXISTS (SELECT * from sys.objects where object_id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(object_id, N'IsProcedure') = 1)\r\nDROP PROCEDURE [dbo].[{0}]\r\nGO\r\nCREATE PROCEDURE dbo.{0}\r\n(\r\n    @StartTime DATETIME,\r\n    @EndTime DATETIME,\r\n    @FetchLimit int\r\n)\r\nAS\r\n    SET NOCOUNT ON;\r\n\r\n    DECLARE @SiteIdList table (SiteId uniqueidentifier)\r\n    INSERT INTO @SiteIdList", sprocName);
		bool flag = false;
		foreach (Table value in sch.Tables.Values)
		{
			if (!Table.CanDelete(value.BackupSetting))
			{
				continue;
			}
			string text = null;
			foreach (Index value2 in value.Indicies.Values)
			{
				if (Index.IsIndexTypeClustered(value2.Type))
				{
					text = value2.Name;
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
			sw.WriteLine("\r\n    SELECT DISTINCT {1} FROM {0} AS T WITH(NOLOCK, INDEX={2})\r\n    LEFT OUTER JOIN AllSites AS S WITH (NOLOCK, INDEX=Sites_Id) ON S.Id = T.{1}\r\n    WHERE S.ID IS NULL", value.Name, value.PartitionColumn.Name, text);
		}
		sw.WriteLine("\r\n\r\n    SELECT DISTINCT SL.SiteId FROM @SiteIdList AS SL \r\n    LEFT OUTER JOIN AllSites AS S WITH (INDEX=Sites_Id) ON S.Id = SL.SiteId\r\n    LEFT OUTER JOIN EventCache AS EC WITH(NOLOCK, INDEX=EventCache_SiteId) ON EC.SiteId = SL.SiteId\r\n    WHERE SL.SiteId != '00000000-0000-0000-0000-000000000000' AND S.Id IS NULL AND EC.SiteId IS NULL\r\nGO");
	}

	internal override void GenerateDatabaseOptions(TextWriter tw)
	{
		base.GenerateDatabaseOptions(tw);
		tw.WriteLine("\r\n--DELETE_SQL_AZURE_START\r\n\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)\r\n\r\n--DELETE_SQL_AZURE_END\r\n            ");
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		base.GenerateSchemaForClean(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		foreach (Table value in base.Tables.Values)
		{
			GenerateNewTable(value, sw, null);
		}
		GenerateStats(sw);
	}

	public void GenerateStats(TextWriter tw)
	{
		string[] nVPCollations = NVPCollations;
		foreach (string text in nVPCollations)
		{
			Table table = base.Tables["NameValuePair_" + text];
			tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{0}]') and name = N'{0}_Value')\r\nBEGIN\r\n    DROP STATISTICS [{0}].[{0}_Value]\r\nEND", table.Name);
		}
		Table table2 = base.Tables["NameValuePair"];
		tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{0}]') and name = N'{0}_Value')\r\nBEGIN\r\n    DROP STATISTICS [{0}].[{0}_Value]\r\nEND", table2.Name);
		tw.WriteLine("\r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'DocsSiteId_NotDeleted' and object_id = object_id(N'[dbo].[AllDocs]'))\r\nBEGIN\r\n       CREATE STATISTICS DocsSiteId_NotDeleted \r\n       ON AllDocs (SiteId, DeleteTransactionId)\r\n       WHERE DeleteTransactionId = 0x WITH FULLSCAN\r\nEND\r\n \r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'UserDataListId_NotDeleted' and object_id = object_id(N'[dbo].[AllUserData]'))\r\nBEGIN\r\n       CREATE STATISTICS UserDataListId_NotDeleted \r\n       ON AllUserData (tp_SiteId, tp_DeleteTransactionId, tp_ListId)\r\n       WHERE tp_DeleteTransactionId = 0x WITH FULLSCAN\r\nEND \r\n\r\nIF NOT EXISTS(SELECT 1 FROM sys.stats WHERE name = N'UserDataJunctionSiteId_NotDeleted' and object_id = object_id(N'[dbo].[AllUserDataJunctions]'))\r\nBEGIN\r\n       CREATE STATISTICS UserDataJunctionSiteId_NotDeleted \r\n       ON AllUserDataJunctions (tp_SiteId, tp_DeleteTransactionId)\r\n       WHERE tp_DeleteTransactionId = 0x WITH FULLSCAN\r\nEND  ");
		foreach (Table value in base.Tables.Values)
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
			foreach (Index value2 in value.Indicies.Values)
			{
				foreach (Column column in value2.Columns)
				{
					if (!dictionary.ContainsKey(column.Name))
					{
						dictionary.Add(column.Name, value: true);
					}
				}
			}
			foreach (string key in dictionary.Keys)
			{
				tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE object_id=object_id(N'[dbo].[{1}]') and name = N'{0}')\r\nBEGIN\r\n    CREATE STATISTICS [{0}] ON [{1}] ([{2}]) WITH FULLSCAN\r\nEND", "stat_" + value.Name + "_" + key, value.Name, key);
			}
		}
	}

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

	internal override void GenerateRoles(TextWriter tw)
	{
		tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint ContentDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='minc' />\r\n///----------------------------------------------------------------------------\r\n");
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateRoles(tw);
		tw.WriteLine("\r\n#endif");
		tw.WriteLine();
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
	{
		AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
	{
		tvfName = tvfName.Substring(4);
		int num = tvfName.IndexOf('_');
		string tableNamePrefix = tvfName.Substring(0, num);
		string tvfNameSuffix = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
		AddTVFWithUnionAllForLastParam(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, lockHints, args);
	}

	public void AddDocsUrlConstraint(Table tbl, string siteIdCol, string urlCol)
	{
	}

	public void AddDeleteTransactionConstraint(Table tblA, string siteIdCol, string delTransCol, string tblRecycleBinName)
	{
		AddFKConstraint(tblA, new string[2] { siteIdCol, delTransCol }, new string[2] { delTransCol, "<> 0x" }, tblRecycleBinName, new string[2] { "SiteId", "EffectiveDeleteTransactionId" }, null);
	}

	public void AddLevelConstraint(Table tbl, string levelCol)
	{
		AddRangeConstraint(tbl, levelCol, Assembly.GetExecutingAssembly().GetType("Microsoft.SharePoint.SPFileLevel"));
	}
}
