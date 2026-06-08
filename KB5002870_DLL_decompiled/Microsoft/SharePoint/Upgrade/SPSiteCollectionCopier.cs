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

namespace Microsoft.SharePoint.Upgrade;

internal class SPSiteCollectionCopier
{
	private class SPMigratableSite
	{
		private SPSite m_site;

		private SPDeletedSite m_dsite;

		private bool m_bDeleted;

		internal bool Deleted => m_bDeleted;

		internal bool AdministratorOperationMode
		{
			set
			{
				if (!m_bDeleted)
				{
					m_site.AdministratorOperationMode = value;
				}
			}
		}

		internal string Url
		{
			get
			{
				if (!m_bDeleted)
				{
					return m_site.Url;
				}
				return m_dsite.Path;
			}
		}

		internal string ServerRelativeUrl
		{
			get
			{
				if (!m_bDeleted)
				{
					return m_site.ServerRelativeUrl;
				}
				return m_dsite.Path;
			}
		}

		internal Guid ID
		{
			get
			{
				if (!m_bDeleted)
				{
					return m_site.ID;
				}
				return m_dsite.SiteId;
			}
		}

		internal SqlPartitionKey PartitionKey
		{
			get
			{
				if (!m_bDeleted)
				{
					return m_site.PartitionKey;
				}
				return m_dsite.PartitionKey;
			}
		}

		internal bool Upgrading
		{
			get
			{
				if (m_bDeleted)
				{
					return false;
				}
				return m_site.Upgrading;
			}
		}

		internal SPMigratableSite(SPSite site)
		{
			m_site = site;
		}

		internal SPMigratableSite(SPDeletedSite dsite)
		{
			m_dsite = dsite;
			m_bDeleted = true;
		}

		internal void Delete()
		{
			if (!m_bDeleted)
			{
				m_site.Delete(SPSiteDeleteFlags.ExpireInRecycleBin | SPSiteDeleteFlags.DeleteIsForMigration);
			}
			else
			{
				m_dsite.DeleteForMigration();
			}
		}

		internal int LockBeforeCopy(SPContentDatabase db, SiteLockModifier lockSource, SPLog log)
		{
			int result = -1;
			if (!m_bDeleted)
			{
				result = SPSiteLockAndQuota.ModifyLock(db.SqlSession, ID, SPSiteLockAndQuota.HigherLockType(lockSource, SPSiteLockAndQuota.s_SiteLockFlagReadOnly), log);
			}
			else
			{
				SPDeletedSite.Lock(db, ID, bLock: true);
			}
			return result;
		}

		internal void UnlockAfterCopy(bool fromReadOnly, SPContentDatabase dbFrom, SPContentDatabase dbTo, Guid newSiteId, SiteLockModifier lockSource, int lockFlags, SPLog log)
		{
			if (!m_bDeleted)
			{
				if (!fromReadOnly)
				{
					if (lockSource != SiteLockModifier.NoChange)
					{
						SPSiteLockAndQuota.ModifyLock(dbFrom.SqlSession, ID, SPSiteLockAndQuota.HigherLockType(lockSource, lockFlags), log);
					}
					else
					{
						SPSiteLockAndQuota.SetLock(dbFrom.SqlSession, ID, lockFlags, log);
					}
				}
				if (lockFlags != -1)
				{
					SPSiteLockAndQuota.SetLock(dbTo.SqlSession, newSiteId, lockFlags, log);
				}
			}
			else
			{
				if (!fromReadOnly)
				{
					SPDeletedSite.Lock(dbFrom, ID, bLock: false);
				}
				SPDeletedSite.Lock(dbTo, ID, bLock: false);
			}
		}

		internal void UnlockOnThrow(SPContentDatabase dbFrom, int lockFlags, SPLog log)
		{
			if (!m_bDeleted)
			{
				SPSiteLockAndQuota.SetLock(dbFrom.SqlSession, ID, lockFlags, log);
			}
			else
			{
				SPDeletedSite.Lock(dbFrom, ID, bLock: false);
			}
		}

		internal void AddSiteToConfigDB(SPContentDatabase db, SPSiteLookupInfo siteInfo)
		{
			try
			{
				if (!m_bDeleted)
				{
					db.ConfigurationDatabase.AddSite(db.WebApplication, db, ID, siteInfo.SiteSubscriptionId, siteInfo.HostHeaderIsSiteName, ((ISPSiteLookupInfo)siteInfo).HostHeaderSiteUriScheme, siteInfo.Path, ((ISPSiteLookupInfo)siteInfo).SubscriptionName, ((ISPSiteLookupInfo)siteInfo).AppSiteDomainId, ((ISPSiteLookupInfo)siteInfo).SiteUrls, bResyncMode: false);
				}
				else
				{
					db.ConfigurationDatabase.AddDeletedSite(db.WebApplication, db, ID, m_dsite.DeletedSiteLookupInfo.SiteSubscriptionId, m_dsite.DeletedSiteLookupInfo.HostHeaderIsSiteName, m_dsite.DeletedSiteLookupInfo.HostHeaderSiteUriScheme, m_dsite.DeletedSiteLookupInfo.Path, m_dsite.DeletedSiteLookupInfo.DeletionTime, m_dsite.DeletedSiteLookupInfo.SubscriptionName, m_dsite.DeletedSiteLookupInfo.AppSiteDomainId, m_dsite.DeletedSiteLookupInfo.SiteUrls, null, null);
				}
			}
			catch (Microsoft.SharePoint.Administration.SPDatabaseException ex)
			{
				ULS.SendTraceTag(2462041u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "A SPDatabaseException was caught: {0}. Error code is {1}", ex.ToString(), ex.ErrorCode);
				if (ex.ErrorCode != 1356)
				{
					throw;
				}
				string newAppSiteDomainId;
				if (!m_bDeleted)
				{
					db.ConfigurationDatabase.RetryAddSiteOnDuplicateAppSiteDomainId(db.WebApplication, db, ID, siteInfo.SiteSubscriptionId, siteInfo.HostHeaderIsSiteName, ((ISPSiteLookupInfo)siteInfo).HostHeaderSiteUriScheme, siteInfo.Path, DateTime.MinValue, ((ISPSiteLookupInfo)siteInfo).SubscriptionName, ((ISPSiteLookupInfo)siteInfo).AppSiteDomainId, ((ISPSiteLookupInfo)siteInfo).SiteUrls, null, m_bDeleted, isResyncMode: false, null, out newAppSiteDomainId);
				}
				else
				{
					db.ConfigurationDatabase.RetryAddSiteOnDuplicateAppSiteDomainId(db.WebApplication, db, ID, m_dsite.DeletedSiteLookupInfo.SiteSubscriptionId, m_dsite.DeletedSiteLookupInfo.HostHeaderIsSiteName, m_dsite.DeletedSiteLookupInfo.HostHeaderSiteUriScheme, m_dsite.DeletedSiteLookupInfo.Path, m_dsite.DeletedSiteLookupInfo.DeletionTime, m_dsite.DeletedSiteLookupInfo.SubscriptionName, m_dsite.DeletedSiteLookupInfo.AppSiteDomainId, m_dsite.DeletedSiteLookupInfo.SiteUrls, null, m_bDeleted, isResyncMode: false, null, out newAppSiteDomainId);
				}
			}
		}
	}

	private const int nThroughput = 10;

	private const string queryCopyEvent = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n                )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n";

	private const string queryCopyEventWithNewColsAndEventCacheEx = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";

	private const string queryCopyEventWithNewColsAndEventCacheEx2 = "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n";

	private SPContentDatabase m_dbFrom;

	private SPContentDatabase m_dbTo;

	private List<SPSite> m_colSites;

	private List<SPDeletedSite> m_colDeletedSites;

	private SPLog m_log;

	private SiteLockModifier m_SourceSiteLockType;

	private byte[] m_SourceRbsProviderIds;

	private byte[] m_TargetRbsProviderIds;

	private bool m_copyingFromSiteMaster;

	private static ConcurrentDictionary<string, SPSqlSchema> s_SiteMasterSchemaCache = new ConcurrentDictionary<string, SPSqlSchema>();

	private SPContentDatabase FromContentDatabase => m_dbFrom;

	private SPContentDatabase ToContentDatabase => m_dbTo;

	private List<SPSite> Sites => m_colSites;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	private Dictionary<int, int> RbsProviderMap { get; set; }

	private byte[] FromRbsProviderIds => m_SourceRbsProviderIds;

	private byte[] ToRbsProviderIds => m_TargetRbsProviderIds;

	private SiteLockModifier SourceSiteLockType
	{
		get
		{
			return m_SourceSiteLockType;
		}
		set
		{
			m_SourceSiteLockType = value;
		}
	}

	private Uri NewSiteUri { get; set; }

	private bool HostHeaderAsSiteName { get; set; }

	public SPSiteCollectionCopier(SPContentDatabase dbFrom, SPContentDatabase dbTo, List<SPSite> colSites, List<SPDeletedSite> colDeletedSites)
	{
		m_dbFrom = dbFrom;
		m_dbTo = dbTo;
		m_colSites = colSites;
		m_colDeletedSites = colDeletedSites;
	}

	public SPSiteCollectionCopier(SPContentDatabase dbFrom, SPContentDatabase dbTo, SPSite site, bool copyingFromSiteMaster)
	{
		m_dbFrom = dbFrom;
		m_dbTo = dbTo;
		m_colSites = new List<SPSite>();
		m_colSites.Add(site);
		m_copyingFromSiteMaster = copyingFromSiteMaster;
	}

	public Guid Copy(Uri newSiteUri, SPSiteCopyParameters param, bool bUseTransaction)
	{
		bool hostHeaderAsSiteName = param.HostHeaderAsSiteName;
		Guid? newSiteId = param.NewSiteId;
		NewSiteUri = newSiteUri;
		RbsProviderMap = null;
		HostHeaderAsSiteName = hostHeaderAsSiteName;
		if (!newSiteId.HasValue)
		{
			newSiteId = Guid.NewGuid();
		}
		if (Sites != null && Sites.Count != 0)
		{
			SPMigratableSite sPMigratableSite = new SPMigratableSite(Sites[0]);
			try
			{
				ULS.SendTraceTag(5293902u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying SPSite [{0},{1},{2}] to [{3},{4},{5}]", sPMigratableSite.Url, sPMigratableSite.ID, FromContentDatabase.Name, param.NewSiteUrl, param.NewSiteId, ToContentDatabase.Name);
				CopyOrMoveSite(sPMigratableSite, copy: true, copyEvents: false, bUseTransaction, bCallerDoesCleanUp: true, newSiteId, param);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5293903u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error copying SPSite [{0},{1},{2}] to [{3},{4},{5}]. {6}", sPMigratableSite.Url, sPMigratableSite.ID, FromContentDatabase.Name, param.NewSiteUrl, param.NewSiteId, ToContentDatabase.Name, ex);
				try
				{
					ToContentDatabase.ForceDeleteSite(newSiteId.Value, !bUseTransaction, restorable: false);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(5293904u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not force delete SPSite {0} in {1} due to copy error. {2}", newSiteId.Value, ToContentDatabase.Name, ex2);
				}
				newSiteId = Guid.Empty;
				throw;
			}
		}
		return newSiteId.Value;
	}

	public void Move(SiteLockModifier sourceSiteLockType, Dictionary<int, int> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites)
	{
		MoveInternal(sourceSiteLockType, rbsProviderMap, out failedSites, out failedDeletedSites, copyEvents: false);
	}

	internal void MoveInternal(SiteLockModifier sourceSiteLockType, Dictionary<int, int> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites, bool copyEvents)
	{
		RbsProviderMap = rbsProviderMap;
		SourceSiteLockType = sourceSiteLockType;
		ValidateDatabases(copy: false, batchTableCopy: false);
		failedSites = new Dictionary<SPSite, string>();
		failedDeletedSites = new Dictionary<SPDeletedSite, string>();
		DateTime now = DateTime.Now;
		Log.DebugTag(2459851u, string.Format(CultureInfo.InvariantCulture, "Moving sites from database {0} to database {1}.", new object[2] { FromContentDatabase, ToContentDatabase }));
		if (Sites != null)
		{
			foreach (SPSite site in Sites)
			{
				try
				{
					SPMigratableSite msite = new SPMigratableSite(site);
					CopyOrMoveSite(msite, copy: false, copyEvents, bUseTransaction: true, bCallerDoesCleanUp: false);
				}
				catch (SPException ex)
				{
					failedSites.Add(site, ex.Message);
				}
			}
		}
		if (m_colDeletedSites != null)
		{
			foreach (SPDeletedSite colDeletedSite in m_colDeletedSites)
			{
				try
				{
					SPMigratableSite msite2 = new SPMigratableSite(colDeletedSite);
					CopyOrMoveSite(msite2, copy: false, copyEvents, bUseTransaction: true, bCallerDoesCleanUp: false);
				}
				catch (SPException ex2)
				{
					failedDeletedSites.Add(colDeletedSite, ex2.Message);
				}
			}
		}
		Log.DebugTag(2459852u, string.Format(CultureInfo.InvariantCulture, "It took a total of {0} to move all sites.", new object[1] { DateTime.Now - now }));
	}

	private void CopyOrMoveSite(SPMigratableSite msite, bool copy, bool copyEvents, bool bUseTransaction, bool bCallerDoesCleanUp, Guid? newSiteId = null, SPSiteCopyParameters param = null)
	{
		if (copy && msite.Deleted)
		{
			throw new NotSupportedException();
		}
		bool isReadOnly = FromContentDatabase.IsReadOnly;
		bool flag = FromContentDatabase.Farm.CurrentUserIsAdministrator();
		bool flag2 = copy && !bUseTransaction && SPDeletedSite.ExtendedDeletionQueueSupport(ToContentDatabase);
		ValidateDatabases(copy, param != null && param.BatchTableCopy);
		if (RbsProviderMap != null)
		{
			SPRemoteBlobStorageSettings.GetProviderIdsFromMap(RbsProviderMap, out m_SourceRbsProviderIds, out m_TargetRbsProviderIds);
		}
		if (flag)
		{
			msite.AdministratorOperationMode = true;
		}
		DateTime now = DateTime.Now;
		using (new SPMonitoredScope("Calling ValidateSiteCollection() for site copy"))
		{
			ValidateSiteCollection(msite, copy);
		}
		Guid siteId = msite.ID;
		string url = msite.Url;
		SPSiteLookupInfo sPSiteLookupInfo = null;
		if (!msite.Deleted)
		{
			sPSiteLookupInfo = SPSiteCache.LookupById(siteId, FromContentDatabase.Farm);
			if (!copy && sPSiteLookupInfo != null && sPSiteLookupInfo.HostHeaderIsSiteName)
			{
				List<SPSiteUrl> urlsForHostHeaderSite = FromContentDatabase.ConfigurationDatabase.GetUrlsForHostHeaderSite(siteId);
				Uri primaryUri = new Uri(SPHostHeaderSiteUri.GetSchemeStringFromSiteInfo(FromContentDatabase.WebApplication, sPSiteLookupInfo) + Uri.SchemeDelimiter + sPSiteLookupInfo.Path);
				urlsForHostHeaderSite.RemoveAll((SPSiteUrl spSiteUrl) => spSiteUrl.Url.Equals(primaryUri));
				((ISPSiteLookupInfo)sPSiteLookupInfo).SiteUrls = urlsForHostHeaderSite;
			}
		}
		SqlPartitionKey partitionKey = msite.PartitionKey;
		if (copy && !newSiteId.HasValue)
		{
			ref Guid? reference = ref newSiteId;
			reference = Guid.NewGuid();
		}
		else if (!copy)
		{
			ref Guid? reference2 = ref newSiteId;
			reference2 = siteId;
		}
		IEnumerable<SqlSchema> enumerable = null;
		if (m_copyingFromSiteMaster)
		{
			SPSqlSchema sPSqlSchema = null;
			string key = FromContentDatabase.SchemaVersion.ToString();
			if (s_SiteMasterSchemaCache.ContainsKey(key))
			{
				sPSqlSchema = s_SiteMasterSchemaCache[key];
			}
			else
			{
				sPSqlSchema = FromContentDatabase.Schema;
				UpdateSchemaBeforeCopy(sPSqlSchema, bSiteMasterCopy: true);
				s_SiteMasterSchemaCache[key] = sPSqlSchema;
			}
			List<SqlSchema> list = new List<SqlSchema>();
			list.Add(sPSqlSchema);
			enumerable = list;
		}
		else
		{
			enumerable = FromContentDatabase.GetSchemasIncludingExtensions();
			SqlSchema coreSchema = enumerable.Single((SqlSchema schema) => schema is SPSqlSchema);
			UpdateSchemaBeforeCopy(coreSchema, bSiteMasterCopy: false);
		}
		SPSqlPartitionManager sPSqlPartitionManager = CreatePartitionManager(enumerable, newSiteId.Value, siteId, flag2, param, copy);
		Log.DebugTag(2459853u, string.Format(CultureInfo.InvariantCulture, "{0} {1}.", new object[2]
		{
			copy ? "Copying" : "Moving",
			url
		}));
		int lockFlags = -1;
		if (!isReadOnly && !m_copyingFromSiteMaster)
		{
			lockFlags = msite.LockBeforeCopy(FromContentDatabase, SourceSiteLockType, Log);
		}
		if (copy)
		{
			ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreSiteCopy(siteId);
			});
		}
		else
		{
			ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreSiteMove(siteId);
			});
		}
		if (flag2)
		{
			SPDeletedSite.AddToSiteDeletionQueue(ToContentDatabase, newSiteId.Value, 2, bLogChange: false, bDeleteIsForMigration: true);
		}
		string text = null;
		using TransactionalSqlSession transactionalSqlSession = FromContentDatabase.CreateTransactionalSession();
		try
		{
			SqlSession sqlSession = ((!bUseTransaction) ? FromContentDatabase.SqlSession : transactionalSqlSession);
			PreSiteMove(sqlSession, newSiteId.Value);
			bool flag3 = SPFarm.CheckFlag((ServerDebugFlags)30);
			HashSet<string> validSchemaTables = null;
			try
			{
				if (m_copyingFromSiteMaster && flag3 && FromContentDatabase.SupportsGetTablesWithNonEmptyPartitionIdRows)
				{
					validSchemaTables = GetSchemasWithNonEmptyTablesForPartitionId(FromContentDatabase, siteId, enumerable);
				}
			}
			catch (Exception exception)
			{
				Log.ErrorTag(5562523u, string.Format(CultureInfo.InvariantCulture, "Failed to get tables with non-empty rows for partition Id:  {0}.", new object[1] { siteId }), exception);
			}
			if (validSchemaTables == null)
			{
				sPSqlPartitionManager.Copy(sqlSession, FromContentDatabase, ToContentDatabase, partitionKey, !bUseTransaction, param != null && param.BatchTableCopy, delegate(SqlSchema schema, Table table)
				{
					if (param == null || param.TablesToExcludeForCopy == null)
					{
						return true;
					}
					string item = SqlSession.QuoteIdentifier(schema.SchemaName) + "." + SqlSession.QuoteIdentifier(table.Name);
					return !param.TablesToExcludeForCopy.Contains(item);
				});
			}
			else
			{
				sPSqlPartitionManager.Copy(sqlSession, FromContentDatabase, ToContentDatabase, partitionKey, !bUseTransaction, delegate(SqlSchema schema, Table table)
				{
					if (validSchemaTables == null)
					{
						return true;
					}
					string item = SqlSession.QuoteIdentifier(schema.SchemaName) + "." + SqlSession.QuoteIdentifier(table.Name);
					return validSchemaTables.Contains(item) ? true : false;
				});
			}
			if (RbsProviderMap != null)
			{
				ShallowCopyContentStreams(sqlSession, newSiteId.Value);
			}
			if (bUseTransaction)
			{
				transactionalSqlSession.ChangeToDatabase(ToContentDatabase.Name);
				SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(transactionalSqlSession, newSiteId.Value);
				transactionalSqlSession.ChangeToDatabase(FromContentDatabase.Name);
			}
			else
			{
				SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(ToContentDatabase.SqlSession, newSiteId.Value);
			}
			if (copyEvents)
			{
				string databaseInformation = ToContentDatabase.GetDatabaseInformation("MaxId_For_SplitDB");
				long result = 0L;
				if (databaseInformation != null && long.TryParse(databaseInformation, out result))
				{
					string text2 = ((FromContentDatabase.SchemaVersion >= new Version("16.0.72.0")) ? "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1,\r\n                Text0,\r\n                OriginatorId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0,\r\n                Text0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n" : ((!(FromContentDatabase.SchemaVersion >= new Version("16.0.5.0"))) ? "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n                )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n" : "\r\n            USE [master]\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] ON\r\n            INSERT INTO [{targetDB}]..[EventCache] (\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0, \r\n                Guid1\r\n            )\r\n            SELECT\r\n                EventTime,\r\n                Id,\r\n                SiteId,\r\n                WebId,\r\n                ListId,\r\n                ItemId,\r\n                DocId,\r\n                Guid0,\r\n                Int0,\r\n                Int1,\r\n                ContentTypeId,\r\n                ItemName,\r\n                ItemFullUrl,\r\n                EventType,\r\n                ObjectType,\r\n                ModifiedBy,\r\n                TimeLastModified,\r\n                EventData,\r\n                ACL,\r\n                DocClientId,\r\n                CorrelationId,\r\n                TinyInt0,\r\n                Guid1\r\n            FROM\r\n                [{sourceDB}]..[EventCache] WITH (INDEX=EventCache_SiteId, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                Id > @MaxId\r\n            SET @RETURN_VALUE = @@ROWCOUNT\r\n            SET IDENTITY_INSERT [{targetDB}]..[EventCache] OFF\r\n\r\n            INSERT INTO [{targetDB}]..[EventCacheEx] (\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            )\r\n            SELECT\r\n                Id,\r\n                SiteId,\r\n                Guid0,\r\n                Guid1,\r\n                TinyInt0,\r\n                Int0\r\n            FROM\r\n                [{sourceDB}]..[EventCacheEx] WITH (INDEX=EventCacheEx_SiteNCI, FORCESEEK)\r\n            WHERE\r\n                SiteId = @SiteId\r\n"));
					text2 = text2.Replace("{sourceDB}", FromContentDatabase.Name);
					text2 = text2.Replace("{targetDB}", ToContentDatabase.Name);
					using SqlCommand sqlCommand = new SqlCommand(text2);
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Parameters.Add(new SqlParameter("@MaxId", SqlDbType.BigInt)).Value = result;
					sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = siteId;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					sqlSession.ExecuteNonQuery(sqlCommand);
					ULS.SendTraceTag(3248972u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteCollectionCopier.CopyOrMoveSite: {0} EventCache rows were copied.", (int)sqlParameter.Value);
				}
			}
			if (bUseTransaction)
			{
				transactionalSqlSession.Commit();
			}
			bool flag4 = copy && newSiteId.Value != siteId;
			if (RbsProviderMap == null || flag4)
			{
				DeepCopyContentStreams(siteId, newSiteId.Value, flag4);
			}
			if (!SiteExists(FromContentDatabase, msite))
			{
				string text3 = SPResource.GetString("DBMoveSiteNotInDatabase", msite.Url, FromContentDatabase.Name);
				Log.DebugTag(2459860u, text3);
				throw new SPException(text3);
			}
			if (!m_copyingFromSiteMaster)
			{
				msite.UnlockAfterCopy(isReadOnly, FromContentDatabase, ToContentDatabase, newSiteId.Value, SourceSiteLockType, lockFlags, Log);
			}
		}
		catch (Exception ex)
		{
			Log.ErrorTag(2459854u, string.Format(CultureInfo.InvariantCulture, "Failed moving site {0}.", new object[1] { url }), ex);
			text = ex.Message;
			if (ex is SqlException ex2 && (ex2.Number == 2627 || ex2.Number == 2601))
			{
				text = SPResource.GetString(CultureInfo.InvariantCulture, "DBMoveSiteExistsInDatabase", msite.Url, ToContentDatabase.Name);
				Log.ErrorTag(2459855u, text);
			}
			if (!isReadOnly && !m_copyingFromSiteMaster)
			{
				msite.UnlockOnThrow(FromContentDatabase, lockFlags, Log);
			}
			if (copy)
			{
				ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PostSiteCopy(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Failure);
				});
			}
			else
			{
				ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PostSiteMove(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Failure);
				});
			}
			try
			{
				if (bUseTransaction)
				{
					transactionalSqlSession.Rollback();
				}
				else if (!bCallerDoesCleanUp)
				{
					ToContentDatabase.ForceDeleteSite(newSiteId.Value, gradualDelete: true, restorable: false);
				}
			}
			catch (Exception exception2)
			{
				Log.ErrorTag(2459856u, string.Format(CultureInfo.InvariantCulture, "Failed to Rollback the site collection {0} from the destination content Database. The source site collection remains in its initial state.", new object[1] { url }), exception2);
				throw;
			}
		}
		finally
		{
			if (!string.IsNullOrEmpty(text))
			{
				Log.DebugTag(2459859u, string.Format(CultureInfo.InvariantCulture, "A failed attempt to move site {0} took {1}.", new object[2]
				{
					url,
					DateTime.Now - now
				}));
				throw new SPException(text);
			}
			try
			{
				if (!copy && !isReadOnly)
				{
					msite.Delete();
				}
			}
			catch (Exception exception3)
			{
				Log.ErrorTag(2459857u, string.Format(CultureInfo.InvariantCulture, "Failed to delete site {0}.", new object[1] { url }), exception3);
			}
			if (!copy)
			{
				msite.AddSiteToConfigDB(ToContentDatabase, sPSiteLookupInfo);
			}
			else
			{
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RenameSite(newSiteId, Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(msite.ServerRelativeUrl), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(NewSiteUri.AbsolutePath, allowHashParameter: false)), NewSiteUri.ToString(), HostHeaderAsSiteName))
				{
					ToContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw new SPException("Cannot rename old site " + url + " on copy.", (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
					}
				}
				if (flag2)
				{
					SPDeletedSite.RemoveSiteFromDeletionQueue(ToContentDatabase, newSiteId.Value);
				}
				if (!m_copyingFromSiteMaster)
				{
					ToContentDatabase.RestoreSiteMap(ToContentDatabase.WebApplication, resyncMode: false, newSiteId.Value);
				}
			}
			if (!msite.Deleted)
			{
				AddSiteChangeToken(ToContentDatabase, newSiteId.Value);
				if (copy)
				{
					ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostSiteCopy(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Success);
					});
				}
				else
				{
					ToContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostSiteMove(siteId, newSiteId.Value, SPContentDatabaseExtension.PostOperationResult.Success);
					});
				}
			}
			Log.DebugTag(2459858u, string.Format(CultureInfo.InvariantCulture, "It took site {0} {1} to be moved.", new object[2]
			{
				url,
				DateTime.Now - now
			}));
		}
	}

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

	private SPSqlPartitionManager CreatePartitionManager(IEnumerable<SqlSchema> allSchemas, Guid newSiteId, Guid oldSiteId, bool bCreateDeleted, SPSiteCopyParameters param, bool copy)
	{
		SqlSchema sqlSchema = allSchemas.Single((SqlSchema schema) => schema is SPSqlSchema);
		SPSqlPartitionManager sPSqlPartitionManager = new SPSqlPartitionManager(allSchemas, Log);
		sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("RbsId"), "NULL");
		if (newSiteId != oldSiteId)
		{
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSId"), "NULL");
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSInfo"), "NULL");
			if (!SPKillSwitch.IsActivated(new Guid("6a1eed37-7fa2-4fcc-abc9-c2f78324e73b"), "5/2/2017", "SetAbsLocatorIdToNullOnSiteCopy"))
			{
				sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["DocStreams"], sqlSchema.Tables["DocStreams"].LookupPhysicalColumns("ABSLocatorId"), "NULL");
			}
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["EventReceivers"], sqlSchema.Tables["EventReceivers"].LookupPhysicalColumns("HostId"), string.Format(CultureInfo.InvariantCulture, "CASE WHEN HostId = '{0}' THEN '{1}' ELSE HostId END", new object[2] { oldSiteId, newSiteId }));
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AuditData"], sqlSchema.Tables["AuditData"].LookupPhysicalColumns("ItemId"), string.Format(CultureInfo.InvariantCulture, "CASE WHEN ItemId = '{0}' THEN '{1}' ELSE ItemId END", new object[2] { oldSiteId, newSiteId }));
		}
		if (m_copyingFromSiteMaster)
		{
			ApplySiteMasterCopyModifications(sPSqlPartitionManager, sqlSchema, param);
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPSkipAppDatabaseRowsInSiteCopy, null, null) && copy)
		{
			ULS.SendTraceTag(6127958u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping copy of AppDatabaseMetadata from old site: {0} to new site: {1}", oldSiteId, newSiteId);
			sPSqlPartitionManager.AddFilterPredicate(sqlSchema.Tables["AppDatabaseMetadata"], "0=1");
		}
		if (bCreateDeleted)
		{
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("Deleted"), "1");
		}
		if (m_dbFrom.SchemaVersion >= new Version("16.0.14.0"))
		{
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("DateRowAdded"), "GETUTCDATE()");
		}
		else
		{
			sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("LastContentChange"), "GETUTCDATE()");
		}
		sPSqlPartitionManager.SetupPartitionReplacementRule(newSiteId, SqlPartitionType.SiteId);
		return sPSqlPartitionManager;
	}

	private HashSet<string> GetSchemasWithNonEmptyTablesForPartitionId(SPContentDatabase contentDatabase, Guid siteId, IEnumerable<SqlSchema> allSchemas)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		SPStoredProceduresContent.tvpTwoStringColumnsTable tables;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetTablesWithNonEmptyPartitionIdRows(siteId, out tables);
		foreach (SqlSchema allSchema in allSchemas)
		{
			foreach (Table value in allSchema.Tables.Values)
			{
				if (value.PartitionColumn != null && !string.IsNullOrEmpty(value.PartitionColumn.Name))
				{
					string @string = SqlSession.QuoteIdentifier(allSchema.SchemaName) + "." + SqlSession.QuoteIdentifier(value.Name);
					tables.Add(@string, value.PartitionColumn.Name);
				}
			}
		}
		using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			hashSet.Add(sqlDataReader.GetString(0));
		}
		return hashSet;
	}

	private void ApplySiteMasterCopyModifications(SPSqlPartitionManager spm, SqlSchema spSchema, SPSiteCopyParameters param)
	{
		spm.AddFilterPredicate(spSchema.Tables["SiteMasters"], "0=1");
		spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubscriptionId"), "NULL");
		if (m_dbFrom.SupportsPermMaskGroupId && param != null)
		{
			string denyPermMaskGroupId = param.DenyPermMaskGroupId;
			if (denyPermMaskGroupId != null)
			{
				denyPermMaskGroupId = SqlSession.QuoteString(denyPermMaskGroupId);
				denyPermMaskGroupId = "N'" + denyPermMaskGroupId + "'";
			}
			else
			{
				denyPermMaskGroupId = "NULL";
			}
			spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("DenyPermMaskGroupId"), denyPermMaskGroupId);
		}
		if (m_dbFrom.SupportsPermMaskGroupId)
		{
			spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("DenyPermMaskTenantSync"), "NULL");
		}
		if (m_dbFrom.SupportsSubSettingsCache)
		{
			spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubSettingsCacheRefresh"), "NULL");
			spm.ReplaceSourceColumnValue(spSchema.Tables["AllSites"], spSchema.Tables["AllSites"].LookupPhysicalColumns("SubSettingsCacheFlags"), "NULL");
		}
		string[,] array = new string[8, 2]
		{
			{ "AllSites", "TimeCreated" },
			{ "AllSites", "LastContentChange" },
			{ "AllSites", "LastSecurityChange" },
			{ "AllWebs", "TimeCreated" },
			{ "AllWebs", "LastMetadataChange" },
			{ "AllLists", "tp_LastSecurityChange" },
			{ "AllWebParts", "tp_CreationTime" },
			{ "Features", "TimeActivated" }
		};
		int upperBound = array.GetUpperBound(0);
		for (int i = 0; i <= upperBound; i++)
		{
			string key = array[i, 0];
			string colName = array[i, 1];
			spm.ReplaceSourceColumnValue(spSchema.Tables[key], spSchema.Tables[key].LookupPhysicalColumns(colName), "GETUTCDATE()");
		}
	}

	private void ValidateDatabases(bool copy, bool batchTableCopy)
	{
		if (!copy && FromContentDatabase.Id == ToContentDatabase.Id)
		{
			throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "DBMergeSameDatabase"));
		}
		if (ToContentDatabase.IsReadOnly)
		{
			throw new SPException(SPResource.GetString("DatabaseIsReadOnly", ToContentDatabase.Name));
		}
		if (!copy && FromContentDatabase.IsReadOnly)
		{
			throw new SPException(SPResource.GetString("DatabaseIsReadOnly", FromContentDatabase.Name));
		}
		if (!SPDatabase.AreDatabasesOnTheSameServer(FromContentDatabase, ToContentDatabase))
		{
			if (copy)
			{
				throw new SPException(SPResource.GetString("CopyDiffDbServerException"));
			}
			throw new SPException(SPResource.GetString("DBMergeDifferentServers"));
		}
		if (FromContentDatabase.Id != ToContentDatabase.Id || !batchTableCopy)
		{
			if (batchTableCopy)
			{
				ULS.SendTraceTag(17168012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ValidateDatabases(): Schema validation: FromDB [{0}, {1}], ToDB [{2}, {3}]", FromContentDatabase.Id, FromContentDatabase.Name, ToContentDatabase.Id, ToContentDatabase.Name);
			}
			Version schemaVersion = FromContentDatabase.SchemaVersion;
			Version schemaVersion2 = ToContentDatabase.SchemaVersion;
			if (SPFarm.CheckFlag((ServerDebugFlags)31000))
			{
				if (schemaVersion != schemaVersion2)
				{
					ULS.SendTraceTag(4466836u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Version Mismatch" + schemaVersion.ToString() + schemaVersion2.ToString());
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException") + schemaVersion.ToString() + " " + schemaVersion2.ToString());
				}
				List<SPContentDatabaseExtension> list = new List<SPContentDatabaseExtension>(FromContentDatabase.DatabaseExtensions);
				List<SPContentDatabaseExtension> list2 = new List<SPContentDatabaseExtension>(ToContentDatabase.DatabaseExtensions);
				Dictionary<Type, SPContentDatabaseExtension> dictionary = list2.ToDictionary((SPContentDatabaseExtension extension) => extension.GetType());
				if (list.Count != list2.Count)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException") + " From:" + list.GetType().ToString() + ".Count = " + list.Count.ToString(CultureInfo.InvariantCulture) + ", To:" + list2.GetType().ToString() + ".Count = " + list2.Count.ToString(CultureInfo.InvariantCulture));
				}
				{
					foreach (SPContentDatabaseExtension item in list)
					{
						if (dictionary.TryGetValue(item.GetType(), out var value) && !(value.Version != item.Version))
						{
							continue;
						}
						string text = "";
						text += "FromExtensions:";
						foreach (SPContentDatabaseExtension item2 in list)
						{
							string text2 = text;
							text = text2 + "\n" + item2.GetType().ToString() + ": " + item2.Version.ToString();
						}
						text += "\nToExtensions:";
						foreach (SPContentDatabaseExtension item3 in list2)
						{
							string text3 = text;
							text = text3 + "\n" + item3.GetType().ToString() + ": " + item3.Version.ToString();
						}
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException") + text);
					}
					return;
				}
			}
			if (!SPContentDatabase.AreContentDatabasesCompatibleForCopy(FromContentDatabase, ToContentDatabase))
			{
				ULS.SendTraceTag(6320146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Version Mismatch" + schemaVersion.ToString() + schemaVersion2.ToString());
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CopyMergeVersionException") + schemaVersion.ToString() + " " + schemaVersion2.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(17168013u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ValidateDatabases(): Schema validation skipped for {0} since source and destination databases are the same", ToContentDatabase.Name);
		}
	}

	private void ValidateSiteCollection(SPMigratableSite msite, bool copy)
	{
		if (!SiteExists(FromContentDatabase, msite))
		{
			string text = SPResource.GetString("DBMoveSiteNotInDatabase", msite.Url, FromContentDatabase.Name);
			Log.DebugTag(8988504u, text);
			throw new SPException(text);
		}
		if (!copy && SiteExists(ToContentDatabase, msite))
		{
			string text2 = SPResource.GetString("DBMoveSiteExistsInDatabase", msite.Url, ToContentDatabase.Name);
			Log.DebugTag(2459861u, text2);
			throw new SPException(text2);
		}
		if (msite.Upgrading)
		{
			string text3 = SPResource.GetString("DBMoveSiteInUse", msite.Url);
			Log.DebugTag(4044575u, text3);
			throw new SPException(text3);
		}
	}

	private void PreSiteMove(SqlSession fromSqlSession, Guid siteId)
	{
		if (RbsProviderMap == null)
		{
			return;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CheckStreamsForPreSiteMove(siteId, FromRbsProviderIds);
		fromSqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 1:
			ULS.SendTraceTag(407047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RBS must be upgraded to perform a shallow move of an SPSite.");
			throw new NotSupportedException();
		case 2:
			ULS.SendTraceTag(407048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Each RBS pool in the source must have a provider with a corresponding provider in the destination in order to perform a shallow move of an SPSite.");
			throw new NotSupportedException();
		case 3:
			ULS.SendTraceTag(407049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "All streams in the which are stored in RBS must have been created after Microsoft SharePoint Foundation 14 SP1 in order to perform a shallow move of an SPSite.");
			throw new NotSupportedException();
		default:
			ULS.SendTraceTag(407050u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "proc_CheckStreamsForPreSiteMove failed unexpectedly with error code {0}.", sPSqlCommand.ReturnValue);
			throw new NotSupportedException();
		case 0:
			break;
		}
	}

	private void ShallowCopyContentStreams(SqlSession fromSqlSession, Guid siteId)
	{
		if (RbsProviderMap == null)
		{
			return;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ShallowCopyRbsBlobs(siteId, FromRbsProviderIds, ToRbsProviderIds, ToContentDatabase.Name);
		fromSqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(2482313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "proc_ShallowCopyRbsBlobs failed unexpectedly with error code {0}.", sPSqlCommand.ReturnValue);
			throw new NotSupportedException();
		}
	}

	private void DeepCopyContentStreams(Guid siteId, Guid newSiteId, bool bForceCopy)
	{
		int num = 0;
		int num2 = 0;
		string cmdText = "\r\n            SELECT \r\n                COUNT(1)\r\n            FROM\r\n                TVF_DocStreams_SiteId(@SiteId) AS DS    \r\n            WHERE\r\n                (DS.Content IS NULL AND DS.RBSId IS NULL AND DS.ABSId IS NULL)\r\n            ";
		SPRbsCollectionId rbsCollectionId = SPSiteStreamBackup.EnsureSiteRbsCollection(ToContentDatabase, newSiteId, fForce: true);
		SPSiteStreamCopier sPSiteStreamCopier = new SPSiteStreamCopier(newSiteId, FromContentDatabase, ToContentDatabase);
		ULS.SendTraceTag(8988505u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "start deep  copy of DocStreams from old site: {0} to new site: {1}", siteId, newSiteId);
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
			using SqlDataReader sqlDataReader = FromContentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					num2 = sqlDataReader.GetInt32(0);
				}
			}
		}
		if (num2 > 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Before  Deep copy, there are have  empty DocStreams rows in  Site {0}.", new object[1] { siteId });
			ULS.SendTraceTag(8988506u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			throw new SPException(text);
		}
		if (FromContentDatabase.SupportsPagedCopySite)
		{
			Guid value = Guid.Empty;
			byte value2 = 0;
			long value3 = 0L;
			int num3;
			do
			{
				num3 = 0;
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsForSitePaged(0, 10, siteId, value, value2, value3, true, bForceCopy, false);
				using SqlDataReader sqlDataReader2 = FromContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader2.Read())
				{
					num3++;
					value3 = (long)sqlDataReader2[4];
					value = (Guid)sqlDataReader2[1];
					value2 = (byte)sqlDataReader2[3];
					sPSiteStreamCopier.CopyFromReaderToDestinationDb(sqlDataReader2, ContentStorage.AutoDetect, rbsCollectionId, overwriteStream: true);
				}
			}
			while (num3 != 0);
		}
		else
		{
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_GetStreamsForSite(siteId, true, false, 64320);
			using SqlDataReader sqlDataReader3 = FromContentDatabase.SqlSession.ExecuteReader(sPSqlCommand2);
			while (sqlDataReader3.Read())
			{
				if (sqlDataReader3.IsDBNull(10) || bForceCopy)
				{
					sPSiteStreamCopier.CopyFromReaderToDestinationDb(sqlDataReader3, ContentStorage.AutoDetect, rbsCollectionId, overwriteStream: true);
				}
			}
		}
		using (SqlCommand sqlCommand2 = new SqlCommand(cmdText))
		{
			sqlCommand2.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = newSiteId;
			using SqlDataReader sqlDataReader4 = ToContentDatabase.SqlSession.ExecuteReader(sqlCommand2, CommandBehavior.CloseConnection);
			while (sqlDataReader4.Read())
			{
				if (!sqlDataReader4.IsDBNull(0))
				{
					num = sqlDataReader4.GetInt32(0);
				}
			}
		}
		if (num > 0)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "After Deep copy, there are have  empty DocStreams rows in  Site {0}.", new object[1] { newSiteId });
			ULS.SendTraceTag(8988507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
			throw new SPException(text2);
		}
	}

	private static void AddSiteChangeToken(SPContentDatabase database, Guid siteId)
	{
		database.LogChange(siteId, SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site);
	}

	private static bool SiteExists(SPContentDatabase database, SPMigratableSite msite)
	{
		return database.SiteExists(msite.ID, null);
	}
}
