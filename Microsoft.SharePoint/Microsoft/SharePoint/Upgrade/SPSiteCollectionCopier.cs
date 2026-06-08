using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003369 RID: 13161
	internal class SPSiteCollectionCopier
	{
		// Token: 0x17009F98 RID: 40856
		// (get) Token: 0x0601EDD5 RID: 126421 RVA: 0x00AA1ACA File Offset: 0x00A9FCCA
		private SPContentDatabase FromContentDatabase
		{
			get
			{
				return this.m_dbFrom;
			}
		}

		// Token: 0x17009F99 RID: 40857
		// (get) Token: 0x0601EDD6 RID: 126422 RVA: 0x00AA1AD2 File Offset: 0x00A9FCD2
		private SPContentDatabase ToContentDatabase
		{
			get
			{
				return this.m_dbTo;
			}
		}

		// Token: 0x17009F9A RID: 40858
		// (get) Token: 0x0601EDD7 RID: 126423 RVA: 0x00AA1ADA File Offset: 0x00A9FCDA
		private List<SPSite> Sites
		{
			get
			{
				return this.m_colSites;
			}
		}

		// Token: 0x17009F9B RID: 40859
		// (get) Token: 0x0601EDD8 RID: 126424 RVA: 0x00AA1AE2 File Offset: 0x00A9FCE2
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x17009F9C RID: 40860
		// (get) Token: 0x0601EDD9 RID: 126425 RVA: 0x00AA1B03 File Offset: 0x00A9FD03
		// (set) Token: 0x0601EDDA RID: 126426 RVA: 0x00AA1B0B File Offset: 0x00A9FD0B
		private Dictionary<int, int> RbsProviderMap { get; set; }

		// Token: 0x17009F9D RID: 40861
		// (get) Token: 0x0601EDDB RID: 126427 RVA: 0x00AA1B14 File Offset: 0x00A9FD14
		private byte[] FromRbsProviderIds
		{
			get
			{
				return this.m_SourceRbsProviderIds;
			}
		}

		// Token: 0x17009F9E RID: 40862
		// (get) Token: 0x0601EDDC RID: 126428 RVA: 0x00AA1B1C File Offset: 0x00A9FD1C
		private byte[] ToRbsProviderIds
		{
			get
			{
				return this.m_TargetRbsProviderIds;
			}
		}

		// Token: 0x17009F9F RID: 40863
		// (get) Token: 0x0601EDDD RID: 126429 RVA: 0x00AA1B24 File Offset: 0x00A9FD24
		// (set) Token: 0x0601EDDE RID: 126430 RVA: 0x00AA1B2C File Offset: 0x00A9FD2C
		private SiteLockModifier SourceSiteLockType
		{
			get
			{
				return this.m_SourceSiteLockType;
			}
			set
			{
				this.m_SourceSiteLockType = value;
			}
		}

		// Token: 0x17009FA0 RID: 40864
		// (get) Token: 0x0601EDDF RID: 126431 RVA: 0x00AA1B35 File Offset: 0x00A9FD35
		// (set) Token: 0x0601EDE0 RID: 126432 RVA: 0x00AA1B3D File Offset: 0x00A9FD3D
		private Uri NewSiteUri { get; set; }

		// Token: 0x17009FA1 RID: 40865
		// (get) Token: 0x0601EDE1 RID: 126433 RVA: 0x00AA1B46 File Offset: 0x00A9FD46
		// (set) Token: 0x0601EDE2 RID: 126434 RVA: 0x00AA1B4E File Offset: 0x00A9FD4E
		private bool HostHeaderAsSiteName { get; set; }

		// Token: 0x0601EDE3 RID: 126435 RVA: 0x00AA1B57 File Offset: 0x00A9FD57
		public SPSiteCollectionCopier(SPContentDatabase dbFrom, SPContentDatabase dbTo, List<SPSite> colSites, List<SPDeletedSite> colDeletedSites)
		{
			this.m_dbFrom = dbFrom;
			this.m_dbTo = dbTo;
			this.m_colSites = colSites;
			this.m_colDeletedSites = colDeletedSites;
		}

		// Token: 0x0601EDE4 RID: 126436 RVA: 0x00AA1B7C File Offset: 0x00A9FD7C
		public SPSiteCollectionCopier(SPContentDatabase dbFrom, SPContentDatabase dbTo, SPSite site, bool copyingFromSiteMaster)
		{
			this.m_dbFrom = dbFrom;
			this.m_dbTo = dbTo;
			this.m_colSites = new List<SPSite>();
			this.m_colSites.Add(site);
			this.m_copyingFromSiteMaster = copyingFromSiteMaster;
		}

		// Token: 0x0601EDE5 RID: 126437 RVA: 0x00AA1BB4 File Offset: 0x00A9FDB4
		public Guid Copy(Uri newSiteUri, SPSiteCopyParameters param, bool bUseTransaction)
		{
			bool hostHeaderAsSiteName = param.HostHeaderAsSiteName;
			Guid? newSiteId = param.NewSiteId;
			this.NewSiteUri = newSiteUri;
			this.RbsProviderMap = null;
			this.HostHeaderAsSiteName = hostHeaderAsSiteName;
			if (newSiteId == null)
			{
				newSiteId = new Guid?(Guid.NewGuid());
			}
			if (this.Sites != null && this.Sites.Count != 0)
			{
				SPSiteCollectionCopier.SPMigratableSite spmigratableSite = new SPSiteCollectionCopier.SPMigratableSite(this.Sites[0]);
				try
				{
					ULS.SendTraceTag(5293902U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying SPSite [{0},{1},{2}] to [{3},{4},{5}]", new object[]
					{
						spmigratableSite.Url,
						spmigratableSite.ID,
						this.FromContentDatabase.Name,
						param.NewSiteUrl,
						param.NewSiteId,
						this.ToContentDatabase.Name
					});
					this.CopyOrMoveSite(spmigratableSite, true, false, bUseTransaction, true, newSiteId, param);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5293903U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error copying SPSite [{0},{1},{2}] to [{3},{4},{5}]. {6}", new object[]
					{
						spmigratableSite.Url,
						spmigratableSite.ID,
						this.FromContentDatabase.Name,
						param.NewSiteUrl,
						param.NewSiteId,
						this.ToContentDatabase.Name,
						ex
					});
					try
					{
						this.ToContentDatabase.ForceDeleteSite(newSiteId.Value, !bUseTransaction, false);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(5293904U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not force delete SPSite {0} in {1} due to copy error. {2}", new object[]
						{
							newSiteId.Value,
							this.ToContentDatabase.Name,
							ex2
						});
					}
					newSiteId = new Guid?(Guid.Empty);
					throw;
				}
			}
			return newSiteId.Value;
		}

		// Token: 0x0601EDE6 RID: 126438 RVA: 0x00AA1DB4 File Offset: 0x00A9FFB4
		public void Move(SiteLockModifier sourceSiteLockType, Dictionary<int, int> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites)
		{
			this.MoveInternal(sourceSiteLockType, rbsProviderMap, out failedSites, out failedDeletedSites, false);
		}

		// Token: 0x0601EDE7 RID: 126439 RVA: 0x00AA1DC4 File Offset: 0x00A9FFC4
		internal void MoveInternal(SiteLockModifier sourceSiteLockType, Dictionary<int, int> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites, bool copyEvents)
		{
			this.RbsProviderMap = rbsProviderMap;
			this.SourceSiteLockType = sourceSiteLockType;
			this.ValidateDatabases(false, false);
			failedSites = new Dictionary<SPSite, string>();
			failedDeletedSites = new Dictionary<SPDeletedSite, string>();
			DateTime now = DateTime.Now;
			this.Log.DebugTag(2459851U, string.Format(CultureInfo.InvariantCulture, "Moving sites from database {0} to database {1}.", new object[] { this.FromContentDatabase, this.ToContentDatabase }));
			if (this.Sites != null)
			{
				foreach (SPSite spsite in this.Sites)
				{
					try
					{
						SPSiteCollectionCopier.SPMigratableSite spmigratableSite = new SPSiteCollectionCopier.SPMigratableSite(spsite);
						this.CopyOrMoveSite(spmigratableSite, false, copyEvents, true, false, null, null);
					}
					catch (SPException ex)
					{
						failedSites.Add(spsite, ex.Message);
					}
				}
			}
			if (this.m_colDeletedSites != null)
			{
				foreach (SPDeletedSite spdeletedSite in this.m_colDeletedSites)
				{
					try
					{
						SPSiteCollectionCopier.SPMigratableSite spmigratableSite2 = new SPSiteCollectionCopier.SPMigratableSite(spdeletedSite);
						this.CopyOrMoveSite(spmigratableSite2, false, copyEvents, true, false, null, null);
					}
					catch (SPException ex2)
					{
						failedDeletedSites.Add(spdeletedSite, ex2.Message);
					}
				}
			}
			this.Log.DebugTag(2459852U, string.Format(CultureInfo.InvariantCulture, "It took a total of {0} to move all sites.", new object[] { DateTime.Now - now }));
		}

		// Token: 0x0601EDE8 RID: 126440 RVA: 0x00AA20E8 File Offset: 0x00AA02E8
		private void CopyOrMoveSite(SPSiteCollectionCopier.SPMigratableSite msite, bool copy, bool copyEvents, bool bUseTransaction, bool bCallerDoesCleanUp, Guid? newSiteId = null, SPSiteCopyParameters param = null)
		{
			if (copy && msite.Deleted)
			{
				throw new NotSupportedException();
			}
			bool isReadOnly = this.FromContentDatabase.IsReadOnly;
			bool flag = this.FromContentDatabase.Farm.CurrentUserIsAdministrator();
			bool flag2 = copy && !bUseTransaction && SPDeletedSite.ExtendedDeletionQueueSupport(this.ToContentDatabase);
			this.ValidateDatabases(copy, param != null && param.BatchTableCopy);
			if (this.RbsProviderMap != null)
			{
				SPRemoteBlobStorageSettings.GetProviderIdsFromMap(this.RbsProviderMap, out this.m_SourceRbsProviderIds, out this.m_TargetRbsProviderIds);
			}
			if (flag)
			{
				msite.AdministratorOperationMode = true;
			}
			DateTime now = DateTime.Now;
			using (new SPMonitoredScope("Calling ValidateSiteCollection() for site copy"))
			{
				this.ValidateSiteCollection(msite, copy);
			}
			Guid siteId = msite.ID;
			string url = msite.Url;
			SPSiteLookupInfo spsiteLookupInfo = null;
			if (!msite.Deleted)
			{
				spsiteLookupInfo = SPSiteCache.LookupById(siteId, this.FromContentDatabase.Farm);
				if (!copy && spsiteLookupInfo != null && spsiteLookupInfo.HostHeaderIsSiteName)
				{
					List<SPSiteUrl> urlsForHostHeaderSite = this.FromContentDatabase.ConfigurationDatabase.GetUrlsForHostHeaderSite(siteId);
					Uri primaryUri = new Uri(SPHostHeaderSiteUri.GetSchemeStringFromSiteInfo(this.FromContentDatabase.WebApplication, spsiteLookupInfo) + Uri.SchemeDelimiter + spsiteLookupInfo.Path);
					urlsForHostHeaderSite.RemoveAll((SPSiteUrl spSiteUrl) => spSiteUrl.Url.Equals(primaryUri));
					((ISPSiteLookupInfo)spsiteLookupInfo).SiteUrls = urlsForHostHeaderSite;
				}
			}
			SqlPartitionKey partitionKey = msite.PartitionKey;
			if (copy && newSiteId == null)
			{
				newSiteId = new Guid?(Guid.NewGuid());
			}
			else if (!copy)
			{
				newSiteId = new Guid?(siteId);
			}
			IEnumerable<SqlSchema> enumerable;
			if (this.m_copyingFromSiteMaster)
			{
				string text = this.FromContentDatabase.SchemaVersion.ToString();
				SPSqlSchema spsqlSchema;
				if (SPSiteCollectionCopier.s_SiteMasterSchemaCache.ContainsKey(text))
				{
					spsqlSchema = SPSiteCollectionCopier.s_SiteMasterSchemaCache[text];
				}
				else
				{
					spsqlSchema = this.FromContentDatabase.Schema;
					this.UpdateSchemaBeforeCopy(spsqlSchema, true);
					SPSiteCollectionCopier.s_SiteMasterSchemaCache[text] = spsqlSchema;
				}
				enumerable = new List<SqlSchema> { spsqlSchema };
			}
			else
			{
				enumerable = this.FromContentDatabase.GetSchemasIncludingExtensions();
				SqlSchema sqlSchema = enumerable.Single<SqlSchema>((SqlSchema schema) => schema is SPSqlSchema);
				this.UpdateSchemaBeforeCopy(sqlSchema, false);
			}
			SPSqlPartitionManager spsqlPartitionManager = this.CreatePartitionManager(enumerable, newSiteId.Value, siteId, flag2, param, copy);
			this.Log.DebugTag(2459853U, string.Format(CultureInfo.InvariantCulture, "{0} {1}.", new object[]
			{
				copy ? "Copying" : "Moving",
				url
			}));
			int num = -1;
			if (!isReadOnly && !this.m_copyingFromSiteMaster)
			{
				num = msite.LockBeforeCopy(this.FromContentDatabase, this.SourceSiteLockType, this.Log);
			}
			if (copy)
			{
				this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PreSiteCopy(siteId);
				}, false);
			}
			else
			{
				this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PreSiteMove(siteId);
				}, false);
			}
			if (flag2)
			{
				SPDeletedSite.AddToSiteDeletionQueue(this.ToContentDatabase, newSiteId.Value, 2, false, true);
			}
			string text2 = null;
			using (TransactionalSqlSession transactionalSqlSession = this.FromContentDatabase.CreateTransactionalSession())
			{
				try
				{
					SqlSession sqlSession;
					if (bUseTransaction)
					{
						sqlSession = transactionalSqlSession;
					}
					else
					{
						sqlSession = this.FromContentDatabase.SqlSession;
					}
					this.PreSiteMove(sqlSession, newSiteId.Value);
					bool flag3 = SPFarm.CheckFlag(ServerDebugFlags.FSCCopyOnlyTablesWithPartitionIdRows);
					HashSet<string> validSchemaTables = null;
					try
					{
						if (this.m_copyingFromSiteMaster && flag3 && this.FromContentDatabase.SupportsGetTablesWithNonEmptyPartitionIdRows)
						{
							validSchemaTables = this.GetSchemasWithNonEmptyTablesForPartitionId(this.FromContentDatabase, siteId, enumerable);
						}
					}
					catch (Exception ex)
					{
						this.Log.ErrorTag(5562523U, string.Format(CultureInfo.InvariantCulture, "Failed to get tables with non-empty rows for partition Id:  {0}.", new object[] { siteId }), ex);
					}
					if (validSchemaTables == null)
					{
						spsqlPartitionManager.Copy(sqlSession, this.FromContentDatabase, this.ToContentDatabase, partitionKey, !bUseTransaction, param != null && param.BatchTableCopy, delegate(SqlSchema schema, Table table)
						{
							if (param == null || param.TablesToExcludeForCopy == null)
							{
								return true;
							}
							string text4 = SqlSession.QuoteIdentifier(schema.SchemaName) + "." + SqlSession.QuoteIdentifier(table.Name);
							return !param.TablesToExcludeForCopy.Contains(text4);
						});
					}
					else
					{
						spsqlPartitionManager.Copy(sqlSession, this.FromContentDatabase, this.ToContentDatabase, partitionKey, !bUseTransaction, delegate(SqlSchema schema, Table table)
						{
							if (validSchemaTables == null)
							{
								return true;
							}
							string text5 = SqlSession.QuoteIdentifier(schema.SchemaName) + "." + SqlSession.QuoteIdentifier(table.Name);
							return validSchemaTables.Contains(text5);
						});
					}
					if (this.RbsProviderMap != null)
					{
						this.ShallowCopyContentStreams(sqlSession, newSiteId.Value);
					}
					if (bUseTransaction)
					{
						transactionalSqlSession.ChangeToDatabase(this.ToContentDatabase.Name);
						SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(transactionalSqlSession, newSiteId.Value);
						transactionalSqlSession.ChangeToDatabase(this.FromContentDatabase.Name);
					}
					else
					{
						SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(this.ToContentDatabase.SqlSession, newSiteId.Value);
					}
					if (copyEvents)
					{
						string databaseInformation = this.ToContentDatabase.GetDatabaseInformation("MaxId_For_SplitDB");
						long num2 = 0L;
						if (databaseInformation != null && long.TryParse(databaseInformation, out num2))
						{
							string text3;
							if (this.FromContentDatabase.SchemaVersion >= new Version("16.0.72.0"))
							{
								text3 = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";
							}
							else if (this.FromContentDatabase.SchemaVersion >= new Version("16.0.5.0"))
							{
								text3 = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";
							}
							else
							{
								text3 = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n                )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n";
							}
							text3 = text3.Replace("{sourceDB}", this.FromContentDatabase.Name);
							text3 = text3.Replace("{targetDB}", this.ToContentDatabase.Name);
							using (SqlCommand sqlCommand = new SqlCommand(text3))
							{
								sqlCommand.CommandType = CommandType.Text;
								sqlCommand.Parameters.Add(new SqlParameter("@MaxId", SqlDbType.BigInt)).Value = num2;
								sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = siteId;
								SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
								sqlParameter.Direction = ParameterDirection.Output;
								sqlSession.ExecuteNonQuery(sqlCommand);
								ULS.SendTraceTag(3248972U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteCollectionCopier.CopyOrMoveSite: {0} EventCache rows were copied.", new object[] { (int)sqlParameter.Value });
							}
						}
					}
					if (bUseTransaction)
					{
						transactionalSqlSession.Commit();
					}
					bool flag4 = copy && newSiteId.Value != siteId;
					if (this.RbsProviderMap == null || flag4)
					{
						this.DeepCopyContentStreams(siteId, newSiteId.Value, flag4);
					}
					if (!SPSiteCollectionCopier.SiteExists(this.FromContentDatabase, msite))
					{
						string @string = SPResource.GetString("DBMoveSiteNotInDatabase", new object[]
						{
							msite.Url,
							this.FromContentDatabase.Name
						});
						this.Log.DebugTag(2459860U, @string);
						throw new SPException(@string);
					}
					if (!this.m_copyingFromSiteMaster)
					{
						msite.UnlockAfterCopy(isReadOnly, this.FromContentDatabase, this.ToContentDatabase, newSiteId.Value, this.SourceSiteLockType, num, this.Log);
					}
				}
				catch (Exception ex2)
				{
					this.Log.ErrorTag(2459854U, string.Format(CultureInfo.InvariantCulture, "Failed moving site {0}.", new object[] { url }), ex2);
					text2 = ex2.Message;
					SqlException ex3 = ex2 as SqlException;
					if (ex3 != null && (ex3.Number == 2627 || ex3.Number == 2601))
					{
						text2 = SPResource.GetString(CultureInfo.InvariantCulture, "DBMoveSiteExistsInDatabase", new object[]
						{
							msite.Url,
							this.ToContentDatabase.Name
						});
						this.Log.ErrorTag(2459855U, text2);
					}
					if (!isReadOnly && !this.m_copyingFromSiteMaster)
					{
						msite.UnlockOnThrow(this.FromContentDatabase, num, this.Log);
					}
					if (copy)
					{
						this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
						{
							extension.PostSiteCopy(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Failure);
						}, false);
					}
					else
					{
						this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
						{
							extension.PostSiteMove(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Failure);
						}, false);
					}
					try
					{
						if (bUseTransaction)
						{
							transactionalSqlSession.Rollback();
						}
						else if (!bCallerDoesCleanUp)
						{
							this.ToContentDatabase.ForceDeleteSite(newSiteId.Value, true, false);
						}
					}
					catch (Exception ex4)
					{
						this.Log.ErrorTag(2459856U, string.Format(CultureInfo.InvariantCulture, "Failed to Rollback the site collection {0} from the destination content Database. The source site collection remains in its initial state.", new object[] { url }), ex4);
						throw;
					}
				}
				finally
				{
					if (!string.IsNullOrEmpty(text2))
					{
						this.Log.DebugTag(2459859U, string.Format(CultureInfo.InvariantCulture, "A failed attempt to move site {0} took {1}.", new object[]
						{
							url,
							DateTime.Now - now
						}));
						throw new SPException(text2);
					}
					try
					{
						if (!copy && !isReadOnly)
						{
							msite.Delete();
						}
					}
					catch (Exception ex5)
					{
						this.Log.ErrorTag(2459857U, string.Format(CultureInfo.InvariantCulture, "Failed to delete site {0}.", new object[] { url }), ex5);
					}
					if (!copy)
					{
						msite.AddSiteToConfigDB(this.ToContentDatabase, spsiteLookupInfo);
					}
					else
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RenameSite(newSiteId, SPUtility.ServerUrlToStoreUrl(msite.ServerRelativeUrl), SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(this.NewSiteUri.AbsolutePath, false)), this.NewSiteUri.ToString(), new bool?(this.HostHeaderAsSiteName)))
						{
							this.ToContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
							if (spsqlCommand.ReturnValue != 0)
							{
								throw new SPException("Cannot rename old site " + url + " on copy.", (int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue));
							}
						}
						if (flag2)
						{
							SPDeletedSite.RemoveSiteFromDeletionQueue(this.ToContentDatabase, newSiteId.Value);
						}
						if (!this.m_copyingFromSiteMaster)
						{
							this.ToContentDatabase.RestoreSiteMap(this.ToContentDatabase.WebApplication, false, newSiteId.Value);
						}
					}
					if (!msite.Deleted)
					{
						SPSiteCollectionCopier.AddSiteChangeToken(this.ToContentDatabase, newSiteId.Value);
						if (copy)
						{
							this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
							{
								extension.PostSiteCopy(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Success);
							}, false);
						}
						else
						{
							this.ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
							{
								extension.PostSiteMove(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Success);
							}, false);
						}
					}
					this.Log.DebugTag(2459858U, string.Format(CultureInfo.InvariantCulture, "It took site {0} {1} to be moved.", new object[]
					{
						url,
						DateTime.Now - now
					}));
				}
			}
		}

		// Token: 0x0601EDE9 RID: 126441 RVA: 0x00AA2D78 File Offset: 0x00AA0F78
		private void UpdateSchemaBeforeCopy(SqlSchema coreSchema, bool bSiteMasterCopy)
		{
			if (coreSchema == null)
			{
				throw new ArgumentNullException("coreSchema");
			}
			if (bSiteMasterCopy)
			{
				coreSchema.Tables["DocStreams"].HasCustomCopySql = true;
				coreSchema.Tables["SiteVersions"].BackupSetting &= ~PartitionOptions.PreserveIdentity;
				coreSchema.Tables["SiteVersions"].HasCustomCopySql = true;
				coreSchema.Tables["AllFileFragments"].BackupSetting = PartitionOptions.None;
				if (!SPKillSwitch.IsActivated(new Guid("790F40E8-AC8F-47A4-B5BE-D10B8D0FE974"), "10/17/2016", "DisableSkipActivitiesTableForCopySite") && coreSchema.Tables.ContainsKey("Activities"))
				{
					coreSchema.Tables["Activities"].BackupSetting = PartitionOptions.None;
					return;
				}
			}
			else
			{
				coreSchema.Tables["DocStreams"].HasCustomCopySql = true;
				coreSchema.Tables["AllDocs"].HasCustomCopySql = true;
				coreSchema.Tables["AllDocVersions"].HasCustomCopySql = true;
				coreSchema.Tables["AllUserData"].HasCustomCopySql = true;
			}
		}

		// Token: 0x0601EDEA RID: 126442 RVA: 0x00AA2EA8 File Offset: 0x00AA10A8
		private SPSqlPartitionManager CreatePartitionManager(IEnumerable<SqlSchema> allSchemas, Guid newSiteId, Guid oldSiteId, bool bCreateDeleted, SPSiteCopyParameters param, bool copy)
		{
			SqlSchema sqlSchema = allSchemas.Single<SqlSchema>((SqlSchema schema) => schema is SPSqlSchema);
			SPSqlPartitionManager spsqlPartitionManager = new SPSqlPartitionManager(allSchemas, this.Log);
			spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("RbsId"), "NULL");
			if (newSiteId != oldSiteId)
			{
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSId"), "NULL");
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSInfo"), "NULL");
				if (!SPKillSwitch.IsActivated(new Guid("6a1eed37-7fa2-4fcc-abc9-c2f78324e73b"), "5/2/2017", "SetAbsLocatorIdToNullOnSiteCopy"))
				{
					spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSLocatorId"), "NULL");
				}
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["EventReceivers"], sqlSchema.Tables["EventReceivers"].LookupPhysicalColumns("HostId"), string.Format(CultureInfo.InvariantCulture, "CASE WHEN HostId = '{0}' THEN '{1}' ELSE HostId END", new object[] { oldSiteId, newSiteId }));
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AuditData"], sqlSchema.Tables["AuditData"].LookupPhysicalColumns("ItemId"), string.Format(CultureInfo.InvariantCulture, "CASE WHEN ItemId = '{0}' THEN '{1}' ELSE ItemId END", new object[] { oldSiteId, newSiteId }));
			}
			if (this.m_copyingFromSiteMaster)
			{
				this.ApplySiteMasterCopyModifications(spsqlPartitionManager, sqlSchema, param);
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPSkipAppDatabaseRowsInSiteCopy, null, null) && copy)
			{
				ULS.SendTraceTag(6127958U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping copy of AppDatabaseMetadata from old site: {0} to new site: {1}", new object[] { oldSiteId, newSiteId });
				spsqlPartitionManager.AddFilterPredicate(sqlSchema.Tables["AppDatabaseMetadata"], "0=1");
			}
			if (bCreateDeleted)
			{
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("Deleted"), "1");
			}
			if (this.m_dbFrom.SchemaVersion >= new Version("16.0.14.0"))
			{
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("DateRowAdded"), "GETUTCDATE()");
			}
			else
			{
				spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("LastContentChange"), "GETUTCDATE()");
			}
			spsqlPartitionManager.SetupPartitionReplacementRule(newSiteId, SqlPartitionType.SiteId);
			return spsqlPartitionManager;
		}

		// Token: 0x0601EDEB RID: 126443 RVA: 0x00AA31D0 File Offset: 0x00AA13D0
		private HashSet<string> GetSchemasWithNonEmptyTablesForPartitionId(SPContentDatabase contentDatabase, Guid siteId, IEnumerable<SqlSchema> allSchemas)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			SPStoredProceduresContent.tvpTwoStringColumnsTable tvpTwoStringColumnsTable;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetTablesWithNonEmptyPartitionIdRows(new Guid?(siteId), out tvpTwoStringColumnsTable))
			{
				foreach (SqlSchema sqlSchema in allSchemas)
				{
					foreach (Table table in sqlSchema.Tables.Values)
					{
						if (table.PartitionColumn != null && !string.IsNullOrEmpty(table.PartitionColumn.Name))
						{
							string text = SqlSession.QuoteIdentifier(sqlSchema.SchemaName) + "." + SqlSession.QuoteIdentifier(table.Name);
							tvpTwoStringColumnsTable.Add(text, table.PartitionColumn.Name);
						}
					}
				}
				using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						hashSet.Add(sqlDataReader.GetString(0));
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0601EDEC RID: 126444 RVA: 0x00AA332C File Offset: 0x00AA152C
		private void ApplySiteMasterCopyModifications(SPSqlPartitionManager spm, SqlSchema spSchema, SPSiteCopyParameters param)
		{
			spm.AddFilterPredicate(spSchema.Tables["SiteMasters"], "0=1");
			spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubscriptionId"), "NULL");
			if (this.m_dbFrom.SupportsPermMaskGroupId && param != null)
			{
				string text = param.DenyPermMaskGroupId;
				if (text != null)
				{
					text = SqlSession.QuoteString(text);
					text = "N'" + text + "'";
				}
				else
				{
					text = "NULL";
				}
				spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("DenyPermMaskGroupId"), text);
			}
			if (this.m_dbFrom.SupportsPermMaskGroupId)
			{
				spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("DenyPermMaskTenantSync"), "NULL");
			}
			if (this.m_dbFrom.SupportsSubSettingsCache)
			{
				spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubSettingsCacheRefresh"), "NULL");
				spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubSettingsCacheFlags"), "NULL");
			}
			string[,] array = new string[8, 2];
			array[0, 0] = "AllSites";
			array[0, 1] = "TimeCreated";
			array[1, 0] = "AllSites";
			array[1, 1] = "LastContentChange";
			array[2, 0] = "AllSites";
			array[2, 1] = "LastSecurityChange";
			array[3, 0] = "AllWebs";
			array[3, 1] = "TimeCreated";
			array[4, 0] = "AllWebs";
			array[4, 1] = "LastMetadataChange";
			array[5, 0] = "AllLists";
			array[5, 1] = "tp_LastSecurityChange";
			array[6, 0] = "AllWebParts";
			array[6, 1] = "tp_CreationTime";
			array[7, 0] = "Features";
			array[7, 1] = "TimeActivated";
			string[,] array2 = array;
			int upperBound = array2.GetUpperBound(0);
			for (int i = 0; i <= upperBound; i++)
			{
				string text2 = array2[i, 0];
				string text3 = array2[i, 1];
				spm.ReplaceSourceColumnValue(spSchema.Tables[text2], spSchema.Tables[text2].LookupPhysicalColumns(text3), "GETUTCDATE()");
			}
		}

		// Token: 0x0601EDED RID: 126445 RVA: 0x00AA35F8 File Offset: 0x00AA17F8
		private void ValidateDatabases(bool copy, bool batchTableCopy)
		{
			if (!copy && this.FromContentDatabase.Id == this.ToContentDatabase.Id)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "DBMergeSameDatabase", new object[0]));
			}
			if (this.ToContentDatabase.IsReadOnly)
			{
				throw new SPException(SPResource.GetString("DatabaseIsReadOnly", new object[] { this.ToContentDatabase.Name }));
			}
			if (!copy && this.FromContentDatabase.IsReadOnly)
			{
				throw new SPException(SPResource.GetString("DatabaseIsReadOnly", new object[] { this.FromContentDatabase.Name }));
			}
			if (SPDatabase.AreDatabasesOnTheSameServer(this.FromContentDatabase, this.ToContentDatabase))
			{
				if (this.FromContentDatabase.Id != this.ToContentDatabase.Id || !batchTableCopy)
				{
					if (batchTableCopy)
					{
						ULS.SendTraceTag(17168012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ValidateDatabases(): Schema validation: FromDB [{0}, {1}], ToDB [{2}, {3}]", new object[]
						{
							this.FromContentDatabase.Id,
							this.FromContentDatabase.Name,
							this.ToContentDatabase.Id,
							this.ToContentDatabase.Name
						});
					}
					Version schemaVersion = this.FromContentDatabase.SchemaVersion;
					Version schemaVersion2 = this.ToContentDatabase.SchemaVersion;
					if (!SPFarm.CheckFlag(ServerDebugFlags.RequireExactSchemaVersionMatchOnSiteCopy))
					{
						if (!SPContentDatabase.AreContentDatabasesCompatibleForCopy(this.FromContentDatabase, this.ToContentDatabase))
						{
							ULS.SendTraceTag(6320146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Version Mismatch" + schemaVersion.ToString() + schemaVersion2.ToString());
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException", new object[0]) + schemaVersion.ToString() + " " + schemaVersion2.ToString());
						}
						return;
					}
					else
					{
						if (schemaVersion != schemaVersion2)
						{
							ULS.SendTraceTag(4466836U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Version Mismatch" + schemaVersion.ToString() + schemaVersion2.ToString());
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException", new object[0]) + schemaVersion.ToString() + " " + schemaVersion2.ToString());
						}
						List<SPContentDatabaseExtension> list = new List<SPContentDatabaseExtension>(this.FromContentDatabase.DatabaseExtensions);
						List<SPContentDatabaseExtension> list2 = new List<SPContentDatabaseExtension>(this.ToContentDatabase.DatabaseExtensions);
						Dictionary<Type, SPContentDatabaseExtension> dictionary = list2.ToDictionary<SPContentDatabaseExtension, Type>((SPContentDatabaseExtension extension) => extension.GetType());
						if (list.Count != list2.Count)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException", new object[0]),
								" From:",
								list.GetType().ToString(),
								".Count = ",
								list.Count.ToString(CultureInfo.InvariantCulture),
								", To:",
								list2.GetType().ToString(),
								".Count = ",
								list2.Count.ToString(CultureInfo.InvariantCulture)
							}));
						}
						using (List<SPContentDatabaseExtension>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPContentDatabaseExtension spcontentDatabaseExtension = enumerator.Current;
								SPContentDatabaseExtension spcontentDatabaseExtension2;
								bool flag = dictionary.TryGetValue(spcontentDatabaseExtension.GetType(), out spcontentDatabaseExtension2);
								if (!flag || spcontentDatabaseExtension2.Version != spcontentDatabaseExtension.Version)
								{
									string text = "";
									text += "FromExtensions:";
									foreach (SPContentDatabaseExtension spcontentDatabaseExtension3 in list)
									{
										string text2 = text;
										text = string.Concat(new string[]
										{
											text2,
											"\n",
											spcontentDatabaseExtension3.GetType().ToString(),
											": ",
											spcontentDatabaseExtension3.Version.ToString()
										});
									}
									text += "\nToExtensions:";
									foreach (SPContentDatabaseExtension spcontentDatabaseExtension4 in list2)
									{
										string text3 = text;
										text = string.Concat(new string[]
										{
											text3,
											"\n",
											spcontentDatabaseExtension4.GetType().ToString(),
											": ",
											spcontentDatabaseExtension4.Version.ToString()
										});
									}
									throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException", new object[0]) + text);
								}
							}
							return;
						}
					}
				}
				ULS.SendTraceTag(17168013U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ValidateDatabases(): Schema validation skipped for {0} since source and destination databases are the same", new object[] { this.ToContentDatabase.Name });
				return;
			}
			if (copy)
			{
				throw new SPException(SPResource.GetString("CopyDiffDbServerException", new object[0]));
			}
			throw new SPException(SPResource.GetString("DBMergeDifferentServers", new object[0]));
		}

		// Token: 0x0601EDEE RID: 126446 RVA: 0x00AA3B7C File Offset: 0x00AA1D7C
		private void ValidateSiteCollection(SPSiteCollectionCopier.SPMigratableSite msite, bool copy)
		{
			if (!SPSiteCollectionCopier.SiteExists(this.FromContentDatabase, msite))
			{
				string @string = SPResource.GetString("DBMoveSiteNotInDatabase", new object[]
				{
					msite.Url,
					this.FromContentDatabase.Name
				});
				this.Log.DebugTag(8988504U, @string);
				throw new SPException(@string);
			}
			if (!copy && SPSiteCollectionCopier.SiteExists(this.ToContentDatabase, msite))
			{
				string string2 = SPResource.GetString("DBMoveSiteExistsInDatabase", new object[]
				{
					msite.Url,
					this.ToContentDatabase.Name
				});
				this.Log.DebugTag(2459861U, string2);
				throw new SPException(string2);
			}
			if (msite.Upgrading)
			{
				string string3 = SPResource.GetString("DBMoveSiteInUse", new object[] { msite.Url });
				this.Log.DebugTag(4044575U, string3);
				throw new SPException(string3);
			}
		}

		// Token: 0x0601EDEF RID: 126447 RVA: 0x00AA3C70 File Offset: 0x00AA1E70
		private void PreSiteMove(SqlSession fromSqlSession, Guid siteId)
		{
			if (this.RbsProviderMap == null)
			{
				return;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CheckStreamsForPreSiteMove(new Guid?(siteId), this.FromRbsProviderIds))
			{
				fromSqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					break;
				case 1:
					ULS.SendTraceTag(407047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RBS must be upgraded to perform a shallow move of an SPSite.");
					throw new NotSupportedException();
				case 2:
					ULS.SendTraceTag(407048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Each RBS pool in the source must have a provider with a corresponding provider in the destination in order to perform a shallow move of an SPSite.");
					throw new NotSupportedException();
				case 3:
					ULS.SendTraceTag(407049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "All streams in the which are stored in RBS must have been created after Microsoft SharePoint Foundation 14 SP1 in order to perform a shallow move of an SPSite.");
					throw new NotSupportedException();
				default:
					ULS.SendTraceTag(407050U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "proc_CheckStreamsForPreSiteMove failed unexpectedly with error code {0}.", new object[] { spsqlCommand.ReturnValue });
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x0601EDF0 RID: 126448 RVA: 0x00AA3D68 File Offset: 0x00AA1F68
		private void ShallowCopyContentStreams(SqlSession fromSqlSession, Guid siteId)
		{
			if (this.RbsProviderMap == null)
			{
				return;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ShallowCopyRbsBlobs(new Guid?(siteId), this.FromRbsProviderIds, this.ToRbsProviderIds, this.ToContentDatabase.Name))
			{
				fromSqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					ULS.SendTraceTag(2482313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "proc_ShallowCopyRbsBlobs failed unexpectedly with error code {0}.", new object[] { spsqlCommand.ReturnValue });
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x0601EDF1 RID: 126449 RVA: 0x00AA3E04 File Offset: 0x00AA2004
		private void DeepCopyContentStreams(Guid siteId, Guid newSiteId, bool bForceCopy)
		{
			int num = 0;
			int num2 = 0;
			string text = "\r\n            SELECT \r\n                COUNT(1)\r\n            FROM\r\n                TVF_DocStreams_SiteId(@SiteId) AS DS    \r\n            WHERE\r\n                (DS.Content IS NULL AND DS.RBSId IS NULL AND DS.ABSId IS NULL)\r\n            ";
			SPRbsCollectionId sprbsCollectionId = SPSiteStreamBackup.EnsureSiteRbsCollection(this.ToContentDatabase, newSiteId, true);
			SPSiteStreamCopier spsiteStreamCopier = new SPSiteStreamCopier(newSiteId, this.FromContentDatabase, this.ToContentDatabase);
			ULS.SendTraceTag(8988505U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "start deep  copy of DocStreams from old site: {0} to new site: {1}", new object[] { siteId, newSiteId });
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				using (SqlDataReader sqlDataReader = this.FromContentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							num2 = sqlDataReader.GetInt32(0);
						}
					}
				}
			}
			if (num2 > 0)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Before  Deep copy, there are have  empty DocStreams rows in  Site {0}.", new object[] { siteId });
				ULS.SendTraceTag(8988506U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				throw new SPException(text2);
			}
			if (this.FromContentDatabase.SupportsPagedCopySite)
			{
				Guid guid = Guid.Empty;
				byte b = 0;
				long num3 = 0L;
				int num4;
				do
				{
					num4 = 0;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetStreamsForSitePaged(new int?(0), new int?(10), new Guid?(siteId), new Guid?(guid), new byte?(b), new long?(num3), new bool?(true), new bool?(bForceCopy), new bool?(false)))
					{
						using (SqlDataReader sqlDataReader2 = this.FromContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader2.Read())
							{
								num4++;
								num3 = (long)sqlDataReader2[4];
								guid = (Guid)sqlDataReader2[1];
								b = (byte)sqlDataReader2[3];
								spsiteStreamCopier.CopyFromReaderToDestinationDb(sqlDataReader2, ContentStorage.AutoDetect, sprbsCollectionId, true);
							}
						}
					}
				}
				while (num4 != 0);
			}
			else
			{
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetStreamsForSite(new Guid?(siteId), new bool?(true), new bool?(false), new int?(64320)))
				{
					using (SqlDataReader sqlDataReader3 = this.FromContentDatabase.SqlSession.ExecuteReader(spsqlCommand2))
					{
						while (sqlDataReader3.Read())
						{
							bool flag = !sqlDataReader3.IsDBNull(10);
							if (!flag || bForceCopy)
							{
								spsiteStreamCopier.CopyFromReaderToDestinationDb(sqlDataReader3, ContentStorage.AutoDetect, sprbsCollectionId, true);
							}
						}
					}
				}
			}
			using (SqlCommand sqlCommand2 = new SqlCommand(text))
			{
				sqlCommand2.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = newSiteId;
				using (SqlDataReader sqlDataReader4 = this.ToContentDatabase.SqlSession.ExecuteReader(sqlCommand2, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader4.Read())
					{
						if (!sqlDataReader4.IsDBNull(0))
						{
							num = sqlDataReader4.GetInt32(0);
						}
					}
				}
			}
			if (num > 0)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "After Deep copy, there are have  empty DocStreams rows in  Site {0}.", new object[] { newSiteId });
				ULS.SendTraceTag(8988507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
				throw new SPException(text3);
			}
		}

		// Token: 0x0601EDF2 RID: 126450 RVA: 0x00AA41BC File Offset: 0x00AA23BC
		private static void AddSiteChangeToken(SPContentDatabase database, Guid siteId)
		{
			database.LogChange(siteId, SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site, null);
		}

		// Token: 0x0601EDF3 RID: 126451 RVA: 0x00AA41E0 File Offset: 0x00AA23E0
		private static bool SiteExists(SPContentDatabase database, SPSiteCollectionCopier.SPMigratableSite msite)
		{
			return database.SiteExists(msite.ID, null);
		}

		// Token: 0x04019601 RID: 103937
		private const int nThroughput = 10;

		// Token: 0x04019602 RID: 103938
		private const string queryCopyEvent = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n                )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n";

		// Token: 0x04019603 RID: 103939
		private const string queryCopyEventWithNewColsAndEventCacheEx = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";

		// Token: 0x04019604 RID: 103940
		private const string queryCopyEventWithNewColsAndEventCacheEx2 = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";

		// Token: 0x04019605 RID: 103941
		private SPContentDatabase m_dbFrom;

		// Token: 0x04019606 RID: 103942
		private SPContentDatabase m_dbTo;

		// Token: 0x04019607 RID: 103943
		private List<SPSite> m_colSites;

		// Token: 0x04019608 RID: 103944
		private List<SPDeletedSite> m_colDeletedSites;

		// Token: 0x04019609 RID: 103945
		private SPLog m_log;

		// Token: 0x0401960A RID: 103946
		private SiteLockModifier m_SourceSiteLockType;

		// Token: 0x0401960B RID: 103947
		private byte[] m_SourceRbsProviderIds;

		// Token: 0x0401960C RID: 103948
		private byte[] m_TargetRbsProviderIds;

		// Token: 0x0401960D RID: 103949
		private bool m_copyingFromSiteMaster;

		// Token: 0x0401960E RID: 103950
		private static ConcurrentDictionary<string, SPSqlSchema> s_SiteMasterSchemaCache = new ConcurrentDictionary<string, SPSqlSchema>();

		// Token: 0x0200336A RID: 13162
		private class SPMigratableSite
		{
			// Token: 0x0601EDF8 RID: 126456 RVA: 0x00AA420E File Offset: 0x00AA240E
			internal SPMigratableSite(SPSite site)
			{
				this.m_site = site;
			}

			// Token: 0x0601EDF9 RID: 126457 RVA: 0x00AA421D File Offset: 0x00AA241D
			internal SPMigratableSite(SPDeletedSite dsite)
			{
				this.m_dsite = dsite;
				this.m_bDeleted = true;
			}

			// Token: 0x17009FA2 RID: 40866
			// (get) Token: 0x0601EDFA RID: 126458 RVA: 0x00AA4233 File Offset: 0x00AA2433
			internal bool Deleted
			{
				get
				{
					return this.m_bDeleted;
				}
			}

			// Token: 0x17009FA3 RID: 40867
			// (set) Token: 0x0601EDFB RID: 126459 RVA: 0x00AA423B File Offset: 0x00AA243B
			internal bool AdministratorOperationMode
			{
				set
				{
					if (!this.m_bDeleted)
					{
						this.m_site.AdministratorOperationMode = value;
					}
				}
			}

			// Token: 0x17009FA4 RID: 40868
			// (get) Token: 0x0601EDFC RID: 126460 RVA: 0x00AA4251 File Offset: 0x00AA2451
			internal string Url
			{
				get
				{
					if (!this.m_bDeleted)
					{
						return this.m_site.Url;
					}
					return this.m_dsite.Path;
				}
			}

			// Token: 0x17009FA5 RID: 40869
			// (get) Token: 0x0601EDFD RID: 126461 RVA: 0x00AA4272 File Offset: 0x00AA2472
			internal string ServerRelativeUrl
			{
				get
				{
					if (!this.m_bDeleted)
					{
						return this.m_site.ServerRelativeUrl;
					}
					return this.m_dsite.Path;
				}
			}

			// Token: 0x17009FA6 RID: 40870
			// (get) Token: 0x0601EDFE RID: 126462 RVA: 0x00AA4293 File Offset: 0x00AA2493
			internal Guid ID
			{
				get
				{
					if (!this.m_bDeleted)
					{
						return this.m_site.ID;
					}
					return this.m_dsite.SiteId;
				}
			}

			// Token: 0x17009FA7 RID: 40871
			// (get) Token: 0x0601EDFF RID: 126463 RVA: 0x00AA42B4 File Offset: 0x00AA24B4
			internal SqlPartitionKey PartitionKey
			{
				get
				{
					if (!this.m_bDeleted)
					{
						return this.m_site.PartitionKey;
					}
					return this.m_dsite.PartitionKey;
				}
			}

			// Token: 0x17009FA8 RID: 40872
			// (get) Token: 0x0601EE00 RID: 126464 RVA: 0x00AA42D5 File Offset: 0x00AA24D5
			internal bool Upgrading
			{
				get
				{
					return !this.m_bDeleted && this.m_site.Upgrading;
				}
			}

			// Token: 0x0601EE01 RID: 126465 RVA: 0x00AA42EC File Offset: 0x00AA24EC
			internal void Delete()
			{
				if (!this.m_bDeleted)
				{
					this.m_site.Delete(SPSiteDeleteFlags.ExpireInRecycleBin | SPSiteDeleteFlags.DeleteIsForMigration);
					return;
				}
				this.m_dsite.DeleteForMigration();
			}

			// Token: 0x0601EE02 RID: 126466 RVA: 0x00AA4310 File Offset: 0x00AA2510
			internal int LockBeforeCopy(SPContentDatabase db, SiteLockModifier lockSource, SPLog log)
			{
				int num = -1;
				if (!this.m_bDeleted)
				{
					num = SPSiteLockAndQuota.ModifyLock(db.SqlSession, this.ID, SPSiteLockAndQuota.HigherLockType(lockSource, SPSiteLockAndQuota.s_SiteLockFlagReadOnly), log);
				}
				else
				{
					SPDeletedSite.Lock(db, this.ID, true);
				}
				return num;
			}

			// Token: 0x0601EE03 RID: 126467 RVA: 0x00AA4358 File Offset: 0x00AA2558
			internal void UnlockAfterCopy(bool fromReadOnly, SPContentDatabase dbFrom, SPContentDatabase dbTo, Guid newSiteId, SiteLockModifier lockSource, int lockFlags, SPLog log)
			{
				if (!this.m_bDeleted)
				{
					if (!fromReadOnly)
					{
						if (lockSource != SiteLockModifier.NoChange)
						{
							SPSiteLockAndQuota.ModifyLock(dbFrom.SqlSession, this.ID, SPSiteLockAndQuota.HigherLockType(lockSource, lockFlags), log);
						}
						else
						{
							SPSiteLockAndQuota.SetLock(dbFrom.SqlSession, this.ID, lockFlags, log);
						}
					}
					if (lockFlags != -1)
					{
						SPSiteLockAndQuota.SetLock(dbTo.SqlSession, newSiteId, lockFlags, log);
						return;
					}
				}
				else
				{
					if (!fromReadOnly)
					{
						SPDeletedSite.Lock(dbFrom, this.ID, false);
					}
					SPDeletedSite.Lock(dbTo, this.ID, false);
				}
			}

			// Token: 0x0601EE04 RID: 126468 RVA: 0x00AA43DC File Offset: 0x00AA25DC
			internal void UnlockOnThrow(SPContentDatabase dbFrom, int lockFlags, SPLog log)
			{
				if (!this.m_bDeleted)
				{
					SPSiteLockAndQuota.SetLock(dbFrom.SqlSession, this.ID, lockFlags, log);
					return;
				}
				SPDeletedSite.Lock(dbFrom, this.ID, false);
			}

			// Token: 0x0601EE05 RID: 126469 RVA: 0x00AA4408 File Offset: 0x00AA2608
			internal void AddSiteToConfigDB(SPContentDatabase db, SPSiteLookupInfo siteInfo)
			{
				try
				{
					if (!this.m_bDeleted)
					{
						db.ConfigurationDatabase.AddSite(db.WebApplication, db, this.ID, siteInfo.SiteSubscriptionId, siteInfo.HostHeaderIsSiteName, ((ISPSiteLookupInfo)siteInfo).HostHeaderSiteUriScheme, siteInfo.Path, ((ISPSiteLookupInfo)siteInfo).SubscriptionName, ((ISPSiteLookupInfo)siteInfo).AppSiteDomainId, ((ISPSiteLookupInfo)siteInfo).SiteUrls, false);
					}
					else
					{
						db.ConfigurationDatabase.AddDeletedSite(db.WebApplication, db, this.ID, this.m_dsite.DeletedSiteLookupInfo.SiteSubscriptionId, this.m_dsite.DeletedSiteLookupInfo.HostHeaderIsSiteName, this.m_dsite.DeletedSiteLookupInfo.HostHeaderSiteUriScheme, this.m_dsite.DeletedSiteLookupInfo.Path, this.m_dsite.DeletedSiteLookupInfo.DeletionTime, this.m_dsite.DeletedSiteLookupInfo.SubscriptionName, this.m_dsite.DeletedSiteLookupInfo.AppSiteDomainId, this.m_dsite.DeletedSiteLookupInfo.SiteUrls, null, null);
					}
				}
				catch (SPDatabaseException ex)
				{
					ULS.SendTraceTag(2462041U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "A SPDatabaseException was caught: {0}. Error code is {1}", new object[]
					{
						ex.ToString(),
						ex.ErrorCode
					});
					if (ex.ErrorCode != 1356)
					{
						throw;
					}
					if (!this.m_bDeleted)
					{
						string text;
						db.ConfigurationDatabase.RetryAddSiteOnDuplicateAppSiteDomainId(db.WebApplication, db, this.ID, siteInfo.SiteSubscriptionId, siteInfo.HostHeaderIsSiteName, ((ISPSiteLookupInfo)siteInfo).HostHeaderSiteUriScheme, siteInfo.Path, DateTime.MinValue, ((ISPSiteLookupInfo)siteInfo).SubscriptionName, ((ISPSiteLookupInfo)siteInfo).AppSiteDomainId, ((ISPSiteLookupInfo)siteInfo).SiteUrls, null, this.m_bDeleted, false, null, out text);
					}
					else
					{
						string text;
						db.ConfigurationDatabase.RetryAddSiteOnDuplicateAppSiteDomainId(db.WebApplication, db, this.ID, this.m_dsite.DeletedSiteLookupInfo.SiteSubscriptionId, this.m_dsite.DeletedSiteLookupInfo.HostHeaderIsSiteName, this.m_dsite.DeletedSiteLookupInfo.HostHeaderSiteUriScheme, this.m_dsite.DeletedSiteLookupInfo.Path, this.m_dsite.DeletedSiteLookupInfo.DeletionTime, this.m_dsite.DeletedSiteLookupInfo.SubscriptionName, this.m_dsite.DeletedSiteLookupInfo.AppSiteDomainId, this.m_dsite.DeletedSiteLookupInfo.SiteUrls, null, this.m_bDeleted, false, null, out text);
					}
				}
			}

			// Token: 0x04019615 RID: 103957
			private SPSite m_site;

			// Token: 0x04019616 RID: 103958
			private SPDeletedSite m_dsite;

			// Token: 0x04019617 RID: 103959
			private bool m_bDeleted;
		}
	}
}
