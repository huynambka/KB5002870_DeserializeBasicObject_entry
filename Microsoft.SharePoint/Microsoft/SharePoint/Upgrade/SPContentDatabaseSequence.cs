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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333F RID: 13119
	[Guid("6333368D-85F0-4EF5-8241-5252B12B2E50")]
	[Phase(0)]
	[TargetSchemaVersion("16.0.156.1")]
	[BackwardsCompatibleSchemaVersion("16.0.80.0")]
	[ActionBaseType(typeof(SPContentDatabaseAction))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	internal sealed class SPContentDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009F01 RID: 40705
		// (get) Token: 0x0601EC9B RID: 126107 RVA: 0x00A9977B File Offset: 0x00A9797B
		private SPContentDatabase ContentDatabase
		{
			get
			{
				return base.UpgradableObject as SPContentDatabase;
			}
		}

		// Token: 0x0601EC9C RID: 126108 RVA: 0x00A99788 File Offset: 0x00A97988
		internal List<SPWebTemplate> GetWebTemplates(bool fRootWebs)
		{
			List<SPWebTemplate> list = new List<SPWebTemplate>();
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("SELECT DISTINCT Language FROM Webs"))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						uint @int = (uint)sqlDataReader.GetInt32(0);
						string text = null;
						SPWebTemplateCollection spwebTemplateCollection = null;
						try
						{
							using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
							{
								text = requestNoAuth.GetWebTemplates(@int, 15);
							}
							spwebTemplateCollection = new SPWebTemplateCollection(text, @int);
						}
						catch (SPException ex)
						{
							base.Log.WarningTag(2454430U, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[] { @int }), ex);
							continue;
						}
						Dictionary<int, SPWebTemplate> dictionary = new Dictionary<int, SPWebTemplate>();
						foreach (object obj in spwebTemplateCollection)
						{
							SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
							if (!dictionary.ContainsKey(spwebTemplate.ID))
							{
								dictionary[spwebTemplate.ID] = spwebTemplate;
							}
						}
						string text2 = "SELECT DISTINCT WebTemplate FROM Webs WHERE Language=@Language AND ParentWebId IS ";
						if (!fRootWebs)
						{
							text2 += "NOT ";
						}
						text2 += "NULL";
						using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(text2))
						{
							SqlParameter sqlParameter = sqlCommand2.Parameters.Add("@Language", SqlDbType.Int);
							sqlParameter.Value = @int;
							using (SqlDataReader sqlDataReader2 = base.SqlSession.ExecuteReader(sqlCommand2))
							{
								while (sqlDataReader2.Read())
								{
									int int2 = sqlDataReader2.GetInt32(0);
									SPWebTemplate spwebTemplate2 = null;
									if (dictionary.TryGetValue(int2, out spwebTemplate2))
									{
										spwebTemplate2.UpgradeContext[typeof(uint)] = @int;
										spwebTemplate2.UpgradeContext[typeof(SPContentDatabase)] = this.ContentDatabase;
										if (fRootWebs)
										{
											base.Log.DebugTag(2454431U, string.Format(CultureInfo.InvariantCulture, "Found root web/site collection template {0} (lcid: {1}) for ContentDatabase {2}.", new object[]
											{
												spwebTemplate2.Name,
												@int,
												this.ContentDatabase.Name
											}));
										}
										else
										{
											base.Log.DebugTag(2454432U, string.Format(CultureInfo.InvariantCulture, "Found subweb template {0} (lcid: {1}) for ContentDatabase {2}.", new object[]
											{
												spwebTemplate2.Name,
												@int,
												this.ContentDatabase.Name
											}));
										}
										spwebTemplate2.UpgradeRootWebs = fRootWebs;
										list.Add(spwebTemplate2);
									}
									else
									{
										base.Log.WarningTag(2454433U, string.Format(CultureInfo.InvariantCulture, "WebTemplate ID {0} (lcid: {1}), provisioned in ContentDatabase {2}, is missing.", new object[]
										{
											int2,
											@int,
											this.ContentDatabase.Name
										}));
									}
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x17009F02 RID: 40706
		// (get) Token: 0x0601EC9D RID: 126109 RVA: 0x00A99B40 File Offset: 0x00A97D40
		internal override int ExecuteSqlFileTimeOut
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0601EC9E RID: 126110 RVA: 0x00A99B44 File Offset: 0x00A97D44
		public override void Upgrade()
		{
			TriState isBackwardsCompatible = this.IsBackwardsCompatible;
			if (isBackwardsCompatible == TriState.NA)
			{
				throw new InvalidOperationException(SPResource.GetString("UnSupportedContentDatabase", new object[0]));
			}
			base.Upgrade();
		}

		// Token: 0x17009F03 RID: 40707
		// (get) Token: 0x0601EC9F RID: 126111 RVA: 0x00A99B78 File Offset: 0x00A97D78
		public override bool ContinueOnFailure
		{
			get
			{
				return base.Session.InBootStrap;
			}
		}

		// Token: 0x0601ECA0 RID: 126112 RVA: 0x00A99B85 File Offset: 0x00A97D85
		public override void PreUpgrade()
		{
			this.ContentDatabaseDataIntegrityCheck();
			base.PreUpgrade();
		}

		// Token: 0x0601ECA1 RID: 126113 RVA: 0x00A99B93 File Offset: 0x00A97D93
		public override void PostUpgrade()
		{
			base.PostUpgrade();
			if (this.ContentDatabase.WebApplication is SPAdministrationWebApplication)
			{
				base.Log.DebugTag(2454466U, "Restoring the content application database role.");
				SPAdministrationWebApplication.EnsureContentApplicationSqlRole(this.ContentDatabase);
			}
			this.RecordSqmData();
		}

		// Token: 0x0601ECA2 RID: 126114 RVA: 0x00A99BD4 File Offset: 0x00A97DD4
		internal static long DatabaseSize(SqlSession sqlSession, string dbName)
		{
			long num = 0L;
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Format(CultureInfo.InvariantCulture, "SELECT @Size = SUM(DiskUsed/1048576) FROM [{0}].[dbo].[Sites]", new object[] { dbName })))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Size", SqlDbType.BigInt);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlSession.ExecuteNonQuery(sqlCommand);
				if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value)
				{
					num = (long)sqlParameter.Value;
				}
			}
			return num;
		}

		// Token: 0x0601ECA3 RID: 126115 RVA: 0x00A99C64 File Offset: 0x00A97E64
		internal void ContentDatabaseDataIntegrityCheck()
		{
			SPContentDatabase contentDatabase = this.ContentDatabase;
			SPWebApplication spwebApplication = (SPWebApplication)contentDatabase.UpgradeContext[typeof(SPWebApplication)];
			if (spwebApplication == null)
			{
				spwebApplication = contentDatabase.WebApplication;
			}
			string text = contentDatabase.UpgradeContext["SkipDataIntegrityCheck"];
			bool flag = text != null && 0 == string.Compare(text, "true", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				base.Log.DebugTag(2454467U, string.Format(CultureInfo.InvariantCulture, "Skip Checking data integrity in content database {0} as per settings on the upgrade context.", new object[] { contentDatabase.Name }));
				return;
			}
			SPContentDatabaseIntegrity spcontentDatabaseIntegrity = new SPContentDatabaseIntegrity(spwebApplication, contentDatabase, false, base.Log);
			spcontentDatabaseIntegrity.Check(false);
			if (spcontentDatabaseIntegrity.UpgradeBlockerError)
			{
				throw new SPUpgradeException(SPResource.GetString("PreUpgradeContentDb_UpgradeBlockerExceptionMessage", new object[0]));
			}
		}

		// Token: 0x0601ECA4 RID: 126116 RVA: 0x00A99D38 File Offset: 0x00A97F38
		private void RecordSqmData()
		{
			long num = SPContentDatabaseSequence.DatabaseSize(base.SqlSession, this.ContentDatabase.Name);
			if (base.Session.ReghostPages)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_UPGRADEAUTOREGHOST);
			}
			base.Log.DebugTag(2454468U, string.Format(CultureInfo.InvariantCulture, "SQM: Inplace upgrade content db {0} with size {1} MB", new object[]
			{
				this.ContentDatabase.Name,
				num
			}));
			SQM.DpIncrementOne(SQMDP.DATAID_UPGRADECONTENTDBACTIONS);
			SQM.DpIncrement(SQMDP.DATAID_UPGRADECONTENTSIZEMB, (uint)num);
		}

		// Token: 0x0601ECA5 RID: 126117 RVA: 0x00A99DC8 File Offset: 0x00A97FC8
		internal static void GetSiteNeedsUpgrade(SPUpgradeSession session, SPContentDatabase database, out Dictionary<Guid, bool> dictSitesNeedUpgrade, out Dictionary<Guid, bool> dictSitesNeedFeatureUpgrade)
		{
			dictSitesNeedUpgrade = new Dictionary<Guid, bool>();
			dictSitesNeedFeatureUpgrade = new Dictionary<Guid, bool>();
			try
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(session.ConstructSiteNeedsUpgradeQuery(Guid.Empty)))
				{
					using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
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

		// Token: 0x0601ECA6 RID: 126118 RVA: 0x00A99EDC File Offset: 0x00A980DC
		public override void AddNextLevelObjects()
		{
			int num = 0;
			base.AddNextLevelObjects();
			base.Log.DebugTag(2454469U, string.Format(CultureInfo.InvariantCulture, "Adding root web/site collection web templates below ContentDatabase {0}.", new object[] { this.ContentDatabase.Name }));
			Dictionary<Guid, bool> dictionary;
			Dictionary<Guid, bool> dictionary2;
			SPContentDatabaseSequence.GetSiteNeedsUpgrade(base.Session, this.ContentDatabase, out dictionary, out dictionary2);
			if (dictionary.Count == 0 && dictionary2.Count == 0)
			{
				base.Log.DebugTag(2454470U, string.Format(CultureInfo.InvariantCulture, "All SPSite(s) in [{0}] have up-to-date Schema versions. No need to add them to the upgrade tree.", new object[] { this.ContentDatabase }));
				return;
			}
			base.Log.DebugTag(2454471U, string.Format(CultureInfo.InvariantCulture, "[{0}] needs to process {1} site(s) in regular upgrade and {2} site(s) in feature upgrade.", new object[] { this.ContentDatabase, dictionary.Count, dictionary2.Count }));
			foreach (KeyValuePair<Guid, bool> keyValuePair in dictionary)
			{
				SPSite spsite = null;
				try
				{
					spsite = new SPSite(keyValuePair.Key, SPUserToken.SystemAccount);
					spsite.AdministratorOperationMode = true;
				}
				catch (Exception ex)
				{
					base.Log.DebugTag(2454472U, string.Format(CultureInfo.InvariantCulture, "Site with Id = {0} is contained in dictSitesNeedUpgrade, but is not added. Possible sitemap conflicts. {1}", new object[] { keyValuePair.Key, ex.Message }));
				}
				if (spsite != null)
				{
					num++;
					base.HierarchyManager.AddNextLevelObject(this.ContentDatabase, spsite);
				}
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair2 in dictionary2)
			{
				if (!dictionary.ContainsKey(keyValuePair2.Key))
				{
					SPSite spsite2 = null;
					try
					{
						spsite2 = new SPSite(keyValuePair2.Key, SPUserToken.SystemAccount);
						spsite2.AdministratorOperationMode = true;
					}
					catch (Exception ex2)
					{
						base.Log.DebugTag(2454473U, string.Format(CultureInfo.InvariantCulture, "Site with Id = {0} is contained in dictSitesNeedFeatureUpgrade, but is not added. Possible sitemap conflicts. {1}", new object[] { keyValuePair2.Key, ex2.Message }));
					}
					if (spsite2 != null)
					{
						num++;
						base.HierarchyManager.AddNextLevelObject(this.ContentDatabase, spsite2);
					}
				}
			}
			base.Log.DebugTag(2454474U, string.Format(CultureInfo.InvariantCulture, "{0} out of total {1} Site collections from the content database [{2}] are added to the upgrade tree.", new object[]
			{
				num,
				this.ContentDatabase.CurrentSiteCount,
				this.ContentDatabase
			}));
		}

		// Token: 0x17009F04 RID: 40708
		// (get) Token: 0x0601ECA7 RID: 126119 RVA: 0x00A9A1D4 File Offset: 0x00A983D4
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPSqlSchema.Schema15.Copy();
			}
		}

		// Token: 0x17009F05 RID: 40709
		// (get) Token: 0x0601ECA8 RID: 126120 RVA: 0x00A9A1E5 File Offset: 0x00A983E5
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPSqlSchema.SchemaUpgraded;
			}
		}

		// Token: 0x040193FB RID: 103419
		internal const string AbsSupportInDocStreams = "16.0.27.0";

		// Token: 0x040193FC RID: 103420
		internal const string DenyPermMaskGroupIdVersion = "16.0.31.0";

		// Token: 0x040193FD RID: 103421
		internal const string NewETagComputation = "16.0.37.0";

		// Token: 0x040193FE RID: 103422
		internal const string AddSubSettingsCache = "16.0.38.0";

		// Token: 0x040193FF RID: 103423
		internal const string AddTVFDocsIdGT = "16.0.41.0";

		// Token: 0x04019400 RID: 103424
		internal const string AddTwoStringColumnsTVP = "16.0.42.0";

		// Token: 0x04019401 RID: 103425
		internal const string AddTVFScheduledWorkItemsOnTypeLEQDate = "16.0.43.0";

		// Token: 0x04019402 RID: 103426
		internal const string DynamicClaims = "16.0.45.0";

		// Token: 0x04019403 RID: 103427
		internal const string AddTVFDSPagedForDrain = "16.0.47.0";

		// Token: 0x04019404 RID: 103428
		internal const string AllListsFlags2 = "16.0.48.0";

		// Token: 0x04019405 RID: 103429
		internal const string AddDocVersionEvents = "16.0.50.0";

		// Token: 0x04019406 RID: 103430
		internal const string Support64BitDocSizes = "16.0.52.0";

		// Token: 0x04019407 RID: 103431
		internal const string WidenAllDocsLeafName256 = "16.0.54.0";

		// Token: 0x04019408 RID: 103432
		internal const string WidenBuildDependenciesLeafName256 = "16.0.55.0";

		// Token: 0x04019409 RID: 103433
		internal const string WidenBuildDependenciesTargetLeafName256 = "16.0.56.0";

		// Token: 0x0401940A RID: 103434
		internal const string WidenAllLinksTargetLeafName256 = "16.0.57.0";

		// Token: 0x0401940B RID: 103435
		internal const string WidenRecycleBinLeafName256 = "16.0.58.0";

		// Token: 0x0401940C RID: 103436
		internal const string AddLinkData256LeafTVP = "16.0.59.0";

		// Token: 0x0401940D RID: 103437
		internal const string AddLastItemModified256LeafTVP = "16.0.60.0";

		// Token: 0x0401940E RID: 103438
		internal const string AddTVFAllWebsSiteIdPaged = "16.0.61.0";

		// Token: 0x0401940F RID: 103439
		internal const string UpdateTVFWebsPlusWebId = "16.0.62.0";

		// Token: 0x04019410 RID: 103440
		internal const string AddNextBSNAllocated = "16.0.63.0";

		// Token: 0x04019411 RID: 103441
		internal const string AddAllDocsRestricted = "16.0.64.0";

		// Token: 0x04019412 RID: 103442
		internal const string SupportsNonContentDirectWriteToAzure = "16.0.65.0";

		// Token: 0x04019413 RID: 103443
		internal const string AddAllSitesFlags2 = "16.0.66.0";

		// Token: 0x04019414 RID: 103444
		internal const string AddIndexForNonDrainedBlobs = "16.0.67.0";

		// Token: 0x04019415 RID: 103445
		internal const string AddTVFForNonDrainedBlobs = "16.0.68.0";

		// Token: 0x04019416 RID: 103446
		internal const string AddDeferredPermUpdatesTable = "16.0.69.0";

		// Token: 0x04019417 RID: 103447
		internal const string AddAadPassThroughPolicyId = "16.0.70.0";

		// Token: 0x04019418 RID: 103448
		internal const string AddEventCacheCols2 = "16.0.71.0";

		// Token: 0x04019419 RID: 103449
		internal const string AddEventCacheExCols = "16.0.72.0";

		// Token: 0x0401941A RID: 103450
		internal const string AddSiteDeletionDeferSiteDeleteEvent = "16.0.73.0";

		// Token: 0x0401941B RID: 103451
		internal const string AddTVFStorageMetricsChangesGTSiteIdDocId = "16.0.74.0";

		// Token: 0x0401941C RID: 103452
		internal const string AddTVFStorageMetricsChangesSiteIdGTDocIdNull = "16.0.75.0";

		// Token: 0x0401941D RID: 103453
		internal const string AddTVFForEventCacheReverseOrder = "16.0.76.0";

		// Token: 0x0401941E RID: 103454
		internal const string AddOriginatorIdColumn = "16.0.77.0";

		// Token: 0x0401941F RID: 103455
		internal const string AddRecycleBinThirdStageTVFs = "16.0.78.0";

		// Token: 0x04019420 RID: 103456
		internal const string AddSizeForQuotaTVP = "16.0.79.0";

		// Token: 0x04019421 RID: 103457
		internal const string AddNewStorageMetricsColumns = "16.0.80.0";

		// Token: 0x04019422 RID: 103458
		internal const string AddImmedSubsListWnsChannelIndex = "16.0.81.0";

		// Token: 0x04019423 RID: 103459
		internal const string AddEventUrlUse = "16.0.82.0";

		// Token: 0x04019424 RID: 103460
		internal const string AddGroupsPagingTVFs = "16.0.83.0";

		// Token: 0x04019425 RID: 103461
		internal const string AddListDataCorruptionCheckerLockHints = "16.0.84.0";

		// Token: 0x04019426 RID: 103462
		internal const string AddFeatureLockTable = "16.0.85.0";

		// Token: 0x04019427 RID: 103463
		internal const string AddFeaturesToActivateAsyncColumn = "16.0.86.0";

		// Token: 0x04019428 RID: 103464
		internal const string AddFeatureActivationQueueTable = "16.0.87.0";

		// Token: 0x04019429 RID: 103465
		internal const string AddSubscriptionSettingsCacheTable = "16.0.88.0";

		// Token: 0x0401942A RID: 103466
		internal const string AddTVFForEventCacheWebQuery = "16.0.89.0";

		// Token: 0x0401942B RID: 103467
		internal const string AddComplianceTagColumns = "16.0.93.0";

		// Token: 0x0401942C RID: 103468
		internal const string AddLastWnsMessageSentTimeColumn = "16.0.94.0";

		// Token: 0x0401942D RID: 103469
		internal const string AddABSLoctorIdToTables = "16.0.95.0";

		// Token: 0x0401942E RID: 103470
		internal const string AddABSLocatorIdToTVFandIndex = "16.0.96.0";

		// Token: 0x0401942F RID: 103471
		internal const string AddSiteRefreshTimestampColumnToAllSites = "16.0.97.0";

		// Token: 0x04019430 RID: 103472
		internal const string AddTVFScheduledWorkItemsOnId = "16.0.98.0";

		// Token: 0x04019431 RID: 103473
		internal const string AddAllowDenyListColumn = "16.0.99.0";

		// Token: 0x04019432 RID: 103474
		internal const string AddLockHintsForWns = "16.0.100.0";

		// Token: 0x04019433 RID: 103475
		internal const string AddSiteGroupIdAndClassificationColumns = "16.0.101.0";

		// Token: 0x04019434 RID: 103476
		internal const string AddDefaultValueForAbsLocatorId = "16.0.102.0";

		// Token: 0x04019435 RID: 103477
		internal const string AddLockHintsForProcessStorageMetricsChangesV4 = "16.0.103.0";

		// Token: 0x04019436 RID: 103478
		internal const string AddLastPropertiesChangeColumnAndIndexToAllSites = "16.0.104.0";

		// Token: 0x04019437 RID: 103479
		internal const string AddUserModifiedColumnToAllListsAux = "16.0.105.0";

		// Token: 0x04019438 RID: 103480
		internal const string CreateTvpForPreBlobDrain = "16.0.106.0";

		// Token: 0x04019439 RID: 103481
		internal const string AddEventCacheModifiedByIdColumn = "16.0.107.0";

		// Token: 0x0401943A RID: 103482
		internal const string AddAbsSiteKeyConfigLocatorToAllSites = "16.0.108.0";

		// Token: 0x0401943B RID: 103483
		internal const string AddActivitiesTables = "16.0.109.0";

		// Token: 0x0401943C RID: 103484
		internal const string AddAllDocsAccessControlFlagsColumn = "16.0.110.0";

		// Token: 0x0401943D RID: 103485
		internal const string CreateWebArrayTvpForAllWebs = "16.0.111.0";

		// Token: 0x0401943E RID: 103486
		internal const string WidenDatabaseInformationName260 = "16.0.112.0";

		// Token: 0x0401943F RID: 103487
		internal const string AddLastItemModified400TVP = "16.0.112.1";

		// Token: 0x04019440 RID: 103488
		internal const string AddLinkData400TVP = "16.0.112.2";

		// Token: 0x04019441 RID: 103489
		internal const string WidenActivitiesItemFullUrl400 = "16.0.112.3";

		// Token: 0x04019442 RID: 103490
		internal const string WidenAllDocsDirName400 = "16.0.112.4";

		// Token: 0x04019443 RID: 103491
		internal const string WidenAllDocsLeafName400 = "16.0.112.5";

		// Token: 0x04019444 RID: 103492
		internal const string WidenAllDocsParentLeafName400 = "16.0.112.6";

		// Token: 0x04019445 RID: 103493
		internal const string WidenAllDocsWelcomePageUrl400 = "16.0.112.7";

		// Token: 0x04019446 RID: 103494
		internal const string WidenAllLinksTargetDirName400 = "16.0.112.8";

		// Token: 0x04019447 RID: 103495
		internal const string WidenAllLinksTargetLeafName400 = "16.0.112.9";

		// Token: 0x04019448 RID: 103496
		internal const string WidenAllUserDataCopySource400 = "16.0.112.10";

		// Token: 0x04019449 RID: 103497
		internal const string WidenAllWebsAlternateCSSUrl400 = "16.0.112.11";

		// Token: 0x0401944A RID: 103498
		internal const string WidenAllWebsAlternateHeaderUrl400 = "16.0.112.12";

		// Token: 0x0401944B RID: 103499
		internal const string WidenAllWebsCustomJSUrl400 = "16.0.112.13";

		// Token: 0x0401944C RID: 103500
		internal const string WidenAllWebsCustomMasterUrl400 = "16.0.112.14";

		// Token: 0x0401944D RID: 103501
		internal const string WidenAllWebsCustomizedCss400 = "16.0.112.15";

		// Token: 0x0401944E RID: 103502
		internal const string WidenAllWebsMasterUrl400 = "16.0.112.16";

		// Token: 0x0401944F RID: 103503
		internal const string WidenAllWebsSiteLogoUrl400 = "16.0.112.17";

		// Token: 0x04019450 RID: 103504
		internal const string WidenAuditDataDocLocation400 = "16.0.112.18";

		// Token: 0x04019451 RID: 103505
		internal const string WidenBuildDependenciesDirName400 = "16.0.112.19";

		// Token: 0x04019452 RID: 103506
		internal const string WidenBuildDependenciesLeafName400 = "16.0.112.20";

		// Token: 0x04019453 RID: 103507
		internal const string WidenBuildDependenciesTargetDirName400 = "16.0.112.21";

		// Token: 0x04019454 RID: 103508
		internal const string WidenBuildDependenciesTargetLeafName400 = "16.0.112.22";

		// Token: 0x04019455 RID: 103509
		internal const string WidenContentTypesResourceDir400 = "16.0.112.23";

		// Token: 0x04019456 RID: 103510
		internal const string WidenDepsDepDesc400 = "16.0.112.24";

		// Token: 0x04019457 RID: 103511
		internal const string WidenDepsFullUrl400 = "16.0.112.25";

		// Token: 0x04019458 RID: 103512
		internal const string WidenEventCacheItemFullUrl400 = "16.0.112.26";

		// Token: 0x04019459 RID: 103513
		internal const string WidenEventReceiversDirName400 = "16.0.112.27";

		// Token: 0x0401945A RID: 103514
		internal const string WidenEventReceiversLeafName400 = "16.0.112.28";

		// Token: 0x0401945B RID: 103515
		internal const string WidenImmedSubscriptionsListUrl400 = "16.0.112.29";

		// Token: 0x0401945C RID: 103516
		internal const string WidenNavNodesUrl400 = "16.0.112.30";

		// Token: 0x0401945D RID: 103517
		internal const string WidenPermsScopeUrl400 = "16.0.112.31";

		// Token: 0x0401945E RID: 103518
		internal const string WidenRecycleBinDirName400 = "16.0.112.32";

		// Token: 0x0401945F RID: 103519
		internal const string WidenRecycleBinLeafName400 = "16.0.112.33";

		// Token: 0x04019460 RID: 103520
		internal const string WidenRecycleBinListDirName400 = "16.0.112.34";

		// Token: 0x04019461 RID: 103521
		internal const string WidenRecycleBinTitle400 = "16.0.112.35";

		// Token: 0x04019462 RID: 103522
		internal const string WidenSchedSubscriptionsListUrl400 = "16.0.112.36";

		// Token: 0x04019463 RID: 103523
		internal const string WidenSiteUpgradeSessionsLogFileLocation400 = "16.0.112.37";

		// Token: 0x04019464 RID: 103524
		internal const string WidenSolutionsName400 = "16.0.112.38";

		// Token: 0x04019465 RID: 103525
		internal const string WidenWelcomeNamesLeafName400 = "16.0.112.99";

		// Token: 0x04019466 RID: 103526
		internal const string WidenFullUrl400 = "16.0.112.99";

		// Token: 0x04019467 RID: 103527
		internal const string AddSidMappingTable = "16.0.113.0";

		// Token: 0x04019468 RID: 103528
		internal const string AddLockHintsForPermsCleanup = "16.0.114.0";

		// Token: 0x04019469 RID: 103529
		internal const string AddWebDesignPackageId = "16.0.115.0";

		// Token: 0x0401946A RID: 103530
		internal const string AddListTemplateTypeToNavNodes = "16.0.116.0";

		// Token: 0x0401946B RID: 103531
		internal const string AddLockHintsForPermsCleanup2 = "16.0.117.0";

		// Token: 0x0401946C RID: 103532
		internal const string AddRedirectUrlColumnToAllSites = "16.0.118.0";

		// Token: 0x0401946D RID: 103533
		internal const string AddTVFPermsUniquePermissionsPaged = "16.0.119.0";

		// Token: 0x0401946E RID: 103534
		internal const string AddUniquePayloadIdColumnAndIndexToScheduledWorkItems = "16.0.120.0";

		// Token: 0x0401946F RID: 103535
		internal const string AddNavigationIdColumnToActivities = "16.0.121.0";

		// Token: 0x04019470 RID: 103536
		internal const string AddDirectWriteAbsWithLocator = "16.0.122.0";

		// Token: 0x04019471 RID: 103537
		internal const string AddTenantKeyIdColumnToAllSites = "16.0.123.0";

		// Token: 0x04019472 RID: 103538
		internal const string AddComplianceAttributeColumnToAllSites = "16.0.124.0";

		// Token: 0x04019473 RID: 103539
		internal const string AddTVPForSiteKeyUpdate = "16.0.125.0";

		// Token: 0x04019474 RID: 103540
		internal const string AddBSNAllocatorsTable = "16.0.126.0";

		// Token: 0x04019475 RID: 103541
		internal const string WidenActivitiesText0Column = "16.0.127.0";

		// Token: 0x04019476 RID: 103542
		internal const string AddUrlColumnToActivities = "16.0.128.0";

		// Token: 0x04019477 RID: 103543
		internal const string SupportsSiteSession = "16.0.129.0";

		// Token: 0x04019478 RID: 103544
		internal const string AddAbsStreamDataWithValidation = "16.0.130.0";

		// Token: 0x04019479 RID: 103545
		internal const string AddActivitiesPeopleTable = "16.0.131.0";

		// Token: 0x0401947A RID: 103546
		internal const string AddWebFlags2 = "16.0.132.0";

		// Token: 0x0401947B RID: 103547
		internal const string AddSiteDepartmentId = "16.0.133.0";

		// Token: 0x0401947C RID: 103548
		internal const string AddMovedSitesTable = "16.0.134.0";

		// Token: 0x0401947D RID: 103549
		internal const string AddAclCacheTable = "16.0.135.0";

		// Token: 0x0401947E RID: 103550
		internal const string AddDeadAbsBlobsTable = "16.0.136.0";

		// Token: 0x0401947F RID: 103551
		internal const string UpdateDocStreamsAllToHaveNolock = "16.0.137.0";

		// Token: 0x04019480 RID: 103552
		internal const string AddEventCacheInt2Column = "16.0.138.0";

		// Token: 0x04019481 RID: 103553
		internal const string AddCommentsTable = "16.0.139.0";

		// Token: 0x04019482 RID: 103554
		internal const string SupportsSiteSessionsLimit = "16.0.140.0";

		// Token: 0x04019483 RID: 103555
		internal const string AddAbsLocatorIdToSitesForSiteKeyLocator = "16.0.141.0";

		// Token: 0x04019484 RID: 103556
		internal const string AddUpdatedComplianceTagColumns = "16.0.142.0";

		// Token: 0x04019485 RID: 103557
		internal const string AddUpdatedComplianceTagIndex = "16.0.142.1";

		// Token: 0x04019486 RID: 103558
		internal const string AddTVFSiteComplianceTagTagUpdated = "16.0.142.2";

		// Token: 0x04019487 RID: 103559
		internal const string AddDocStreamsContentTVPForCompression = "16.0.143.0";

		// Token: 0x04019488 RID: 103560
		internal const string AddBlobCompressedSizeToTables = "16.0.144.0";

		// Token: 0x04019489 RID: 103561
		internal const string SupportsQueryActivities = "16.0.145.0";

		// Token: 0x0401948A RID: 103562
		internal const string AddCopyFileMetadataTVP = "16.0.146.0";

		// Token: 0x0401948B RID: 103563
		internal const string BulkOperationDetectionSchema = "16.0.147.0";

		// Token: 0x0401948C RID: 103564
		internal const string SupportFileExtendedActivitiesInDocUserActions = "16.0.148.0";

		// Token: 0x0401948D RID: 103565
		internal const string AddScheduledWorkItemsItemGuidIndex = "16.0.149.0";

		// Token: 0x0401948E RID: 103566
		internal const string AddTvpDocComments = "16.0.150.0";

		// Token: 0x0401948F RID: 103567
		internal const string AddSupportForActivitiesImportExport = "16.0.151.0";

		// Token: 0x04019490 RID: 103568
		internal const string AddScheduledWorkItemsItemGuidUserIdIndex = "16.0.152.0";

		// Token: 0x04019491 RID: 103569
		internal const string EnsureSizeForQuotaTVP = "16.0.153.0";

		// Token: 0x04019492 RID: 103570
		internal const string UpdateActivitiesTVFsForCoalescing = "16.0.154.0";

		// Token: 0x04019493 RID: 103571
		internal const string AddSiteSharingProperties = "16.0.155.0";

		// Token: 0x04019494 RID: 103572
		internal const string ProgIdOutput = "16.0.156.0";

		// Token: 0x04019495 RID: 103573
		internal const string AddNewCollationToCollationNames = "16.0.156.1";
	}
}
