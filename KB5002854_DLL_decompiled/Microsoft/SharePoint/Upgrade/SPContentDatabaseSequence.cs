using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPContentDatabaseAction))]
[BackwardsCompatibleSchemaVersion("16.0.80.0")]
[Guid("6333368D-85F0-4EF5-8241-5252B12B2E50")]
[Phase(0)]
[TargetSchemaVersion("16.0.156.1")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPContentDatabaseSequence : SPDatabaseWssSequence
{
	internal const string AbsSupportInDocStreams = "16.0.27.0";

	internal const string DenyPermMaskGroupIdVersion = "16.0.31.0";

	internal const string NewETagComputation = "16.0.37.0";

	internal const string AddSubSettingsCache = "16.0.38.0";

	internal const string AddTVFDocsIdGT = "16.0.41.0";

	internal const string AddTwoStringColumnsTVP = "16.0.42.0";

	internal const string AddTVFScheduledWorkItemsOnTypeLEQDate = "16.0.43.0";

	internal const string DynamicClaims = "16.0.45.0";

	internal const string AddTVFDSPagedForDrain = "16.0.47.0";

	internal const string AllListsFlags2 = "16.0.48.0";

	internal const string AddDocVersionEvents = "16.0.50.0";

	internal const string Support64BitDocSizes = "16.0.52.0";

	internal const string WidenAllDocsLeafName256 = "16.0.54.0";

	internal const string WidenBuildDependenciesLeafName256 = "16.0.55.0";

	internal const string WidenBuildDependenciesTargetLeafName256 = "16.0.56.0";

	internal const string WidenAllLinksTargetLeafName256 = "16.0.57.0";

	internal const string WidenRecycleBinLeafName256 = "16.0.58.0";

	internal const string AddLinkData256LeafTVP = "16.0.59.0";

	internal const string AddLastItemModified256LeafTVP = "16.0.60.0";

	internal const string AddTVFAllWebsSiteIdPaged = "16.0.61.0";

	internal const string UpdateTVFWebsPlusWebId = "16.0.62.0";

	internal const string AddNextBSNAllocated = "16.0.63.0";

	internal const string AddAllDocsRestricted = "16.0.64.0";

	internal const string SupportsNonContentDirectWriteToAzure = "16.0.65.0";

	internal const string AddAllSitesFlags2 = "16.0.66.0";

	internal const string AddIndexForNonDrainedBlobs = "16.0.67.0";

	internal const string AddTVFForNonDrainedBlobs = "16.0.68.0";

	internal const string AddDeferredPermUpdatesTable = "16.0.69.0";

	internal const string AddAadPassThroughPolicyId = "16.0.70.0";

	internal const string AddEventCacheCols2 = "16.0.71.0";

	internal const string AddEventCacheExCols = "16.0.72.0";

	internal const string AddSiteDeletionDeferSiteDeleteEvent = "16.0.73.0";

	internal const string AddTVFStorageMetricsChangesGTSiteIdDocId = "16.0.74.0";

	internal const string AddTVFStorageMetricsChangesSiteIdGTDocIdNull = "16.0.75.0";

	internal const string AddTVFForEventCacheReverseOrder = "16.0.76.0";

	internal const string AddOriginatorIdColumn = "16.0.77.0";

	internal const string AddRecycleBinThirdStageTVFs = "16.0.78.0";

	internal const string AddSizeForQuotaTVP = "16.0.79.0";

	internal const string AddNewStorageMetricsColumns = "16.0.80.0";

	internal const string AddImmedSubsListWnsChannelIndex = "16.0.81.0";

	internal const string AddEventUrlUse = "16.0.82.0";

	internal const string AddGroupsPagingTVFs = "16.0.83.0";

	internal const string AddListDataCorruptionCheckerLockHints = "16.0.84.0";

	internal const string AddFeatureLockTable = "16.0.85.0";

	internal const string AddFeaturesToActivateAsyncColumn = "16.0.86.0";

	internal const string AddFeatureActivationQueueTable = "16.0.87.0";

	internal const string AddSubscriptionSettingsCacheTable = "16.0.88.0";

	internal const string AddTVFForEventCacheWebQuery = "16.0.89.0";

	internal const string AddComplianceTagColumns = "16.0.93.0";

	internal const string AddLastWnsMessageSentTimeColumn = "16.0.94.0";

	internal const string AddABSLoctorIdToTables = "16.0.95.0";

	internal const string AddABSLocatorIdToTVFandIndex = "16.0.96.0";

	internal const string AddSiteRefreshTimestampColumnToAllSites = "16.0.97.0";

	internal const string AddTVFScheduledWorkItemsOnId = "16.0.98.0";

	internal const string AddAllowDenyListColumn = "16.0.99.0";

	internal const string AddLockHintsForWns = "16.0.100.0";

	internal const string AddSiteGroupIdAndClassificationColumns = "16.0.101.0";

	internal const string AddDefaultValueForAbsLocatorId = "16.0.102.0";

	internal const string AddLockHintsForProcessStorageMetricsChangesV4 = "16.0.103.0";

	internal const string AddLastPropertiesChangeColumnAndIndexToAllSites = "16.0.104.0";

	internal const string AddUserModifiedColumnToAllListsAux = "16.0.105.0";

	internal const string CreateTvpForPreBlobDrain = "16.0.106.0";

	internal const string AddEventCacheModifiedByIdColumn = "16.0.107.0";

	internal const string AddAbsSiteKeyConfigLocatorToAllSites = "16.0.108.0";

	internal const string AddActivitiesTables = "16.0.109.0";

	internal const string AddAllDocsAccessControlFlagsColumn = "16.0.110.0";

	internal const string CreateWebArrayTvpForAllWebs = "16.0.111.0";

	internal const string WidenDatabaseInformationName260 = "16.0.112.0";

	internal const string AddLastItemModified400TVP = "16.0.112.1";

	internal const string AddLinkData400TVP = "16.0.112.2";

	internal const string WidenActivitiesItemFullUrl400 = "16.0.112.3";

	internal const string WidenAllDocsDirName400 = "16.0.112.4";

	internal const string WidenAllDocsLeafName400 = "16.0.112.5";

	internal const string WidenAllDocsParentLeafName400 = "16.0.112.6";

	internal const string WidenAllDocsWelcomePageUrl400 = "16.0.112.7";

	internal const string WidenAllLinksTargetDirName400 = "16.0.112.8";

	internal const string WidenAllLinksTargetLeafName400 = "16.0.112.9";

	internal const string WidenAllUserDataCopySource400 = "16.0.112.10";

	internal const string WidenAllWebsAlternateCSSUrl400 = "16.0.112.11";

	internal const string WidenAllWebsAlternateHeaderUrl400 = "16.0.112.12";

	internal const string WidenAllWebsCustomJSUrl400 = "16.0.112.13";

	internal const string WidenAllWebsCustomMasterUrl400 = "16.0.112.14";

	internal const string WidenAllWebsCustomizedCss400 = "16.0.112.15";

	internal const string WidenAllWebsMasterUrl400 = "16.0.112.16";

	internal const string WidenAllWebsSiteLogoUrl400 = "16.0.112.17";

	internal const string WidenAuditDataDocLocation400 = "16.0.112.18";

	internal const string WidenBuildDependenciesDirName400 = "16.0.112.19";

	internal const string WidenBuildDependenciesLeafName400 = "16.0.112.20";

	internal const string WidenBuildDependenciesTargetDirName400 = "16.0.112.21";

	internal const string WidenBuildDependenciesTargetLeafName400 = "16.0.112.22";

	internal const string WidenContentTypesResourceDir400 = "16.0.112.23";

	internal const string WidenDepsDepDesc400 = "16.0.112.24";

	internal const string WidenDepsFullUrl400 = "16.0.112.25";

	internal const string WidenEventCacheItemFullUrl400 = "16.0.112.26";

	internal const string WidenEventReceiversDirName400 = "16.0.112.27";

	internal const string WidenEventReceiversLeafName400 = "16.0.112.28";

	internal const string WidenImmedSubscriptionsListUrl400 = "16.0.112.29";

	internal const string WidenNavNodesUrl400 = "16.0.112.30";

	internal const string WidenPermsScopeUrl400 = "16.0.112.31";

	internal const string WidenRecycleBinDirName400 = "16.0.112.32";

	internal const string WidenRecycleBinLeafName400 = "16.0.112.33";

	internal const string WidenRecycleBinListDirName400 = "16.0.112.34";

	internal const string WidenRecycleBinTitle400 = "16.0.112.35";

	internal const string WidenSchedSubscriptionsListUrl400 = "16.0.112.36";

	internal const string WidenSiteUpgradeSessionsLogFileLocation400 = "16.0.112.37";

	internal const string WidenSolutionsName400 = "16.0.112.38";

	internal const string WidenWelcomeNamesLeafName400 = "16.0.112.99";

	internal const string WidenFullUrl400 = "16.0.112.99";

	internal const string AddSidMappingTable = "16.0.113.0";

	internal const string AddLockHintsForPermsCleanup = "16.0.114.0";

	internal const string AddWebDesignPackageId = "16.0.115.0";

	internal const string AddListTemplateTypeToNavNodes = "16.0.116.0";

	internal const string AddLockHintsForPermsCleanup2 = "16.0.117.0";

	internal const string AddRedirectUrlColumnToAllSites = "16.0.118.0";

	internal const string AddTVFPermsUniquePermissionsPaged = "16.0.119.0";

	internal const string AddUniquePayloadIdColumnAndIndexToScheduledWorkItems = "16.0.120.0";

	internal const string AddNavigationIdColumnToActivities = "16.0.121.0";

	internal const string AddDirectWriteAbsWithLocator = "16.0.122.0";

	internal const string AddTenantKeyIdColumnToAllSites = "16.0.123.0";

	internal const string AddComplianceAttributeColumnToAllSites = "16.0.124.0";

	internal const string AddTVPForSiteKeyUpdate = "16.0.125.0";

	internal const string AddBSNAllocatorsTable = "16.0.126.0";

	internal const string WidenActivitiesText0Column = "16.0.127.0";

	internal const string AddUrlColumnToActivities = "16.0.128.0";

	internal const string SupportsSiteSession = "16.0.129.0";

	internal const string AddAbsStreamDataWithValidation = "16.0.130.0";

	internal const string AddActivitiesPeopleTable = "16.0.131.0";

	internal const string AddWebFlags2 = "16.0.132.0";

	internal const string AddSiteDepartmentId = "16.0.133.0";

	internal const string AddMovedSitesTable = "16.0.134.0";

	internal const string AddAclCacheTable = "16.0.135.0";

	internal const string AddDeadAbsBlobsTable = "16.0.136.0";

	internal const string UpdateDocStreamsAllToHaveNolock = "16.0.137.0";

	internal const string AddEventCacheInt2Column = "16.0.138.0";

	internal const string AddCommentsTable = "16.0.139.0";

	internal const string SupportsSiteSessionsLimit = "16.0.140.0";

	internal const string AddAbsLocatorIdToSitesForSiteKeyLocator = "16.0.141.0";

	internal const string AddUpdatedComplianceTagColumns = "16.0.142.0";

	internal const string AddUpdatedComplianceTagIndex = "16.0.142.1";

	internal const string AddTVFSiteComplianceTagTagUpdated = "16.0.142.2";

	internal const string AddDocStreamsContentTVPForCompression = "16.0.143.0";

	internal const string AddBlobCompressedSizeToTables = "16.0.144.0";

	internal const string SupportsQueryActivities = "16.0.145.0";

	internal const string AddCopyFileMetadataTVP = "16.0.146.0";

	internal const string BulkOperationDetectionSchema = "16.0.147.0";

	internal const string SupportFileExtendedActivitiesInDocUserActions = "16.0.148.0";

	internal const string AddScheduledWorkItemsItemGuidIndex = "16.0.149.0";

	internal const string AddTvpDocComments = "16.0.150.0";

	internal const string AddSupportForActivitiesImportExport = "16.0.151.0";

	internal const string AddScheduledWorkItemsItemGuidUserIdIndex = "16.0.152.0";

	internal const string EnsureSizeForQuotaTVP = "16.0.153.0";

	internal const string UpdateActivitiesTVFsForCoalescing = "16.0.154.0";

	internal const string AddSiteSharingProperties = "16.0.155.0";

	internal const string ProgIdOutput = "16.0.156.0";

	internal const string AddNewCollationToCollationNames = "16.0.156.1";

	private SPContentDatabase ContentDatabase => base.UpgradableObject as SPContentDatabase;

	internal override int ExecuteSqlFileTimeOut => 0;

	public override bool ContinueOnFailure => base.Session.InBootStrap;

	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPSqlSchema.Schema15.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPSqlSchema.SchemaUpgraded;

	internal List<SPWebTemplate> GetWebTemplates(bool fRootWebs)
	{
		List<SPWebTemplate> list = new List<SPWebTemplate>();
		using SqlCommand command = SPSqlCommandFactory.Make("SELECT DISTINCT Language FROM Webs");
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			uint @int = (uint)sqlDataReader.GetInt32(0);
			string xmlWebTemplates = null;
			SPWebTemplateCollection sPWebTemplateCollection = null;
			try
			{
				using (SPRequest sPRequest = SPFarm.RequestNoAuth)
				{
					xmlWebTemplates = sPRequest.GetWebTemplates(@int, 15);
				}
				sPWebTemplateCollection = new SPWebTemplateCollection(xmlWebTemplates, @int);
			}
			catch (SPException exception)
			{
				base.Log.WarningTag(2454430u, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[1] { @int }), exception);
				continue;
			}
			Dictionary<int, SPWebTemplate> dictionary = new Dictionary<int, SPWebTemplate>();
			foreach (SPWebTemplate item in sPWebTemplateCollection)
			{
				if (!dictionary.ContainsKey(item.ID))
				{
					dictionary[item.ID] = item;
				}
			}
			string text = "SELECT DISTINCT WebTemplate FROM Webs WHERE Language=@Language AND ParentWebId IS ";
			if (!fRootWebs)
			{
				text += "NOT ";
			}
			text += "NULL";
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make(text);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Language", SqlDbType.Int);
			sqlParameter.Value = @int;
			using SqlDataReader sqlDataReader2 = base.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader2.Read())
			{
				int int2 = sqlDataReader2.GetInt32(0);
				SPWebTemplate value = null;
				if (dictionary.TryGetValue(int2, out value))
				{
					value.UpgradeContext[typeof(uint)] = @int;
					value.UpgradeContext[typeof(SPContentDatabase)] = ContentDatabase;
					if (fRootWebs)
					{
						base.Log.DebugTag(2454431u, string.Format(CultureInfo.InvariantCulture, "Found root web/site collection template {0} (lcid: {1}) for ContentDatabase {2}.", new object[3] { value.Name, @int, ContentDatabase.Name }));
					}
					else
					{
						base.Log.DebugTag(2454432u, string.Format(CultureInfo.InvariantCulture, "Found subweb template {0} (lcid: {1}) for ContentDatabase {2}.", new object[3] { value.Name, @int, ContentDatabase.Name }));
					}
					value.UpgradeRootWebs = fRootWebs;
					list.Add(value);
				}
				else
				{
					base.Log.WarningTag(2454433u, string.Format(CultureInfo.InvariantCulture, "WebTemplate ID {0} (lcid: {1}), provisioned in ContentDatabase {2}, is missing.", new object[3] { int2, @int, ContentDatabase.Name }));
				}
			}
		}
		return list;
	}

	public override void Upgrade()
	{
		TriState isBackwardsCompatible = IsBackwardsCompatible;
		if (isBackwardsCompatible == TriState.NA)
		{
			throw new InvalidOperationException(SPResource.GetString("UnSupportedContentDatabase"));
		}
		base.Upgrade();
	}

	public override void PreUpgrade()
	{
		ContentDatabaseDataIntegrityCheck();
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
		if (ContentDatabase.WebApplication is SPAdministrationWebApplication)
		{
			base.Log.DebugTag(2454466u, "Restoring the content application database role.");
			SPAdministrationWebApplication.EnsureContentApplicationSqlRole(ContentDatabase);
		}
		RecordSqmData();
	}

	internal static long DatabaseSize(SqlSession sqlSession, string dbName)
	{
		long result = 0L;
		using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Format(CultureInfo.InvariantCulture, "SELECT @Size = SUM(DiskUsed/1048576) FROM [{0}].[dbo].[Sites]", new object[1] { dbName })))
		{
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Size", SqlDbType.BigInt);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlSession.ExecuteNonQuery(sqlCommand);
			if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value)
			{
				result = (long)sqlParameter.Value;
			}
		}
		return result;
	}

	internal void ContentDatabaseDataIntegrityCheck()
	{
		SPContentDatabase contentDatabase = ContentDatabase;
		SPWebApplication sPWebApplication = (SPWebApplication)contentDatabase.UpgradeContext[typeof(SPWebApplication)];
		if (sPWebApplication == null)
		{
			sPWebApplication = contentDatabase.WebApplication;
		}
		string text = contentDatabase.UpgradeContext["SkipDataIntegrityCheck"];
		if (text != null && 0 == string.Compare(text, "true", StringComparison.OrdinalIgnoreCase))
		{
			base.Log.DebugTag(2454467u, string.Format(CultureInfo.InvariantCulture, "Skip Checking data integrity in content database {0} as per settings on the upgrade context.", new object[1] { contentDatabase.Name }));
			return;
		}
		SPContentDatabaseIntegrity sPContentDatabaseIntegrity = new SPContentDatabaseIntegrity(sPWebApplication, contentDatabase, standalone: false, base.Log);
		sPContentDatabaseIntegrity.Check(calledFromHealthRule: false);
		if (sPContentDatabaseIntegrity.UpgradeBlockerError)
		{
			throw new SPUpgradeException(SPResource.GetString("PreUpgradeContentDb_UpgradeBlockerExceptionMessage"));
		}
	}

	private void RecordSqmData()
	{
		long num = DatabaseSize(base.SqlSession, ContentDatabase.Name);
		if (base.Session.ReghostPages)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_UPGRADEAUTOREGHOST);
		}
		base.Log.DebugTag(2454468u, string.Format(CultureInfo.InvariantCulture, "SQM: Inplace upgrade content db {0} with size {1} MB", new object[2] { ContentDatabase.Name, num }));
		SQM.DpIncrementOne(SQMDP.DATAID_UPGRADECONTENTDBACTIONS);
		SQM.DpIncrement(SQMDP.DATAID_UPGRADECONTENTSIZEMB, (uint)num);
	}

	internal static void GetSiteNeedsUpgrade(SPUpgradeSession session, SPContentDatabase database, out Dictionary<Guid, bool> dictSitesNeedUpgrade, out Dictionary<Guid, bool> dictSitesNeedFeatureUpgrade)
	{
		dictSitesNeedUpgrade = new Dictionary<Guid, bool>();
		dictSitesNeedFeatureUpgrade = new Dictionary<Guid, bool>();
		try
		{
			using SqlCommand command = SPSqlCommandFactory.Make(session.ConstructSiteNeedsUpgradeQuery(Guid.Empty));
			using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(command, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				dictSitesNeedUpgrade[guid] = true;
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					dictSitesNeedUpgrade[guid] = true;
				}
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					dictSitesNeedFeatureUpgrade[guid] = true;
				}
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					dictSitesNeedUpgrade[guid] = true;
				}
			}
		}
		catch (SqlException)
		{
			if (!session.HierarchyManager.ForceGrowBranches)
			{
				throw;
			}
		}
	}

	public override void AddNextLevelObjects()
	{
		int num = 0;
		base.AddNextLevelObjects();
		base.Log.DebugTag(2454469u, string.Format(CultureInfo.InvariantCulture, "Adding root web/site collection web templates below ContentDatabase {0}.", new object[1] { ContentDatabase.Name }));
		GetSiteNeedsUpgrade(base.Session, ContentDatabase, out var dictSitesNeedUpgrade, out var dictSitesNeedFeatureUpgrade);
		if (dictSitesNeedUpgrade.Count == 0 && dictSitesNeedFeatureUpgrade.Count == 0)
		{
			base.Log.DebugTag(2454470u, string.Format(CultureInfo.InvariantCulture, "All SPSite(s) in [{0}] have up-to-date Schema versions. No need to add them to the upgrade tree.", new object[1] { ContentDatabase }));
			return;
		}
		base.Log.DebugTag(2454471u, string.Format(CultureInfo.InvariantCulture, "[{0}] needs to process {1} site(s) in regular upgrade and {2} site(s) in feature upgrade.", new object[3] { ContentDatabase, dictSitesNeedUpgrade.Count, dictSitesNeedFeatureUpgrade.Count }));
		foreach (KeyValuePair<Guid, bool> item in dictSitesNeedUpgrade)
		{
			SPSite sPSite = null;
			try
			{
				sPSite = new SPSite(item.Key, SPUserToken.SystemAccount);
				sPSite.AdministratorOperationMode = true;
			}
			catch (Exception ex)
			{
				base.Log.DebugTag(2454472u, string.Format(CultureInfo.InvariantCulture, "Site with Id = {0} is contained in dictSitesNeedUpgrade, but is not added. Possible sitemap conflicts. {1}", new object[2] { item.Key, ex.Message }));
			}
			if (sPSite != null)
			{
				num++;
				base.HierarchyManager.AddNextLevelObject(ContentDatabase, sPSite);
			}
		}
		foreach (KeyValuePair<Guid, bool> item2 in dictSitesNeedFeatureUpgrade)
		{
			if (!dictSitesNeedUpgrade.ContainsKey(item2.Key))
			{
				SPSite sPSite2 = null;
				try
				{
					sPSite2 = new SPSite(item2.Key, SPUserToken.SystemAccount);
					sPSite2.AdministratorOperationMode = true;
				}
				catch (Exception ex2)
				{
					base.Log.DebugTag(2454473u, string.Format(CultureInfo.InvariantCulture, "Site with Id = {0} is contained in dictSitesNeedFeatureUpgrade, but is not added. Possible sitemap conflicts. {1}", new object[2] { item2.Key, ex2.Message }));
				}
				if (sPSite2 != null)
				{
					num++;
					base.HierarchyManager.AddNextLevelObject(ContentDatabase, sPSite2);
				}
			}
		}
		base.Log.DebugTag(2454474u, string.Format(CultureInfo.InvariantCulture, "{0} out of total {1} Site collections from the content database [{2}] are added to the upgrade tree.", new object[3] { num, ContentDatabase.CurrentSiteCount, ContentDatabase }));
	}
}
