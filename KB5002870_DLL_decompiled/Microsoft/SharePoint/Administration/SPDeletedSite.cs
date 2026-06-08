using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDeletedSite
{
	private const string sqlstrAddSite = "\r\n            DECLARE @DeletionTime datetime\r\n            SET @DeletionTime = DATEADD(DAY, -@DateOffset, GETUTCDATE())\r\n\r\n            DECLARE @HostHeaderForLog nvarchar(255)\r\n            DECLARE @FullUrlForLog nvarchar(260)\r\n\r\n            SELECT TOP 1\r\n                @HostHeaderForLog = S.HostHeader,\r\n                @FullUrlForLog = AW.FullUrl\r\n            FROM\r\n                TVF_Sites_Id(@SiteId) AS S\r\n            OUTER APPLY\r\n                TVF_AllWebs_Id(S.Id, S.RootWebId) AS AW\r\n            OPTION (FORCE ORDER)\r\n        \r\n            BEGIN TRAN\r\n\r\n            UPDATE\r\n                ALLS\r\n            SET\r\n                ALLS.Deleted = 1\r\n            FROM\r\n                TVF_AllSites_Id(@SiteId) AS ALLS\r\n            \r\n            INSERT INTO SiteDeletion( \r\n                SiteId,\r\n                DeletionTime,\r\n                Restorable,\r\n                DeleteIsForMigration)\r\n            VALUES( \r\n                @SiteId,\r\n                @DeletionTime,\r\n                0,\r\n                @DeleteIsForMigration)\r\n\r\n            IF (@LogChange = 1)\r\n            BEGIN\r\n                EXEC proc_LogChangeEx \r\n                    @SiteId, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,\r\n                    @FullUrlForLog, @HostHeaderForLog, 16384, 8, \r\n                    NULL, NULL, NULL, NULL, NULL, NULL, NULL\r\n            END\r\n\r\n            COMMIT    \r\n            ";

	private const string sqlstrRemoveSite = "\r\n            BEGIN TRAN\r\n\r\n            DELETE FROM\r\n                SiteDeletion\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                InDeletion = 0\r\n            \r\n            IF (@@ROWCOUNT != 0)\r\n            BEGIN\r\n                UPDATE\r\n                    AllSites\r\n                SET\r\n                    Deleted = 0\r\n                WHERE\r\n                    Id = @SiteId\r\n            END\r\n\r\n            COMMIT    \r\n            ";

	private SPContentDatabase m_db;

	private SPDeletedSiteLookupInfo m_dsli;

	public Guid WebApplicationId => m_db.WebApplication.Id;

	public Guid DatabaseId => m_dsli.DatabaseId;

	public Guid SiteSubscriptionId => m_dsli.SiteSubscriptionId;

	public Guid SiteId => m_dsli.SiteId;

	public string Path => m_dsli.Path;

	public SPHostHeaderSiteUriScheme Scheme => m_dsli.HostHeaderSiteUriScheme;

	public Uri Url
	{
		get
		{
			if (m_dsli.HostHeaderIsSiteName)
			{
				SPHostHeaderSiteUriScheme sPHostHeaderSiteUriScheme = m_dsli.HostHeaderSiteUriScheme;
				if (sPHostHeaderSiteUriScheme == (SPHostHeaderSiteUriScheme)0)
				{
					sPHostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
				}
				string schemeString = SPHostHeaderSiteUri.GetSchemeString(sPHostHeaderSiteUriScheme);
				string uriString = schemeString + Uri.SchemeDelimiter + Path;
				return new Uri(uriString);
			}
			SPUrlZone zone = ((SPContext.Current != null && SPContext.Current.Site != null) ? SPContext.Current.Site.Zone : SPUrlZone.Default);
			return m_db.WebApplication.GetResponseUri(zone, Path);
		}
	}

	public DateTime DeletionTime => m_dsli.DeletionTime;

	internal SqlPartitionKey PartitionKey
	{
		get
		{
			SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(SiteId);
			sqlPartitionKey.PartitionType = SqlPartitionType.SiteId;
			return sqlPartitionKey;
		}
	}

	internal SPDeletedSiteLookupInfo DeletedSiteLookupInfo => m_dsli;

	internal SPContentDatabase ContentDatabase => m_db;

	internal SPDeletedSite(SPContentDatabase db, SPDeletedSiteLookupInfo dsli)
	{
		m_db = db;
		m_dsli = dsli;
	}

	internal SPDeletedSite(SPContentDatabase db, Guid siteId)
	{
		m_db = db;
		m_dsli = m_db.ConfigurationDatabase.GetDeletedSite(db, siteId);
		if (m_dsli == null)
		{
			throw new FileNotFoundException();
		}
	}

	public void Restore()
	{
		if (m_db == null)
		{
			throw new FileNotFoundException();
		}
		if (!m_db.IsSiteRestoreCapable || !m_db.ConfigurationDatabase.IsSiteRestoreCapable)
		{
			throw new NotSupportedException();
		}
		if (m_db.ConfigurationDatabase.LookupSite(m_db.WebApplication, Path) != null || m_db.ConfigurationDatabase.LookupSite(SiteId) != null || m_db.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(Path, Scheme).SiteId != Guid.Empty)
		{
			throw new SPException(SPResource.GetString("SiteAlreadyExists", -2147024713));
		}
		if (!IsFarmOrTenantAdmin())
		{
			SPSiteSubscription sPSiteSubscription = SPSiteSubscription.Create(SiteSubscriptionId);
			if (sPSiteSubscription != null && !SPTenantAdmin.IsCurrentUserTenantAdministrator(sPSiteSubscription))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
		}
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_RestoreSite"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			m_db.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 212:
				throw new SPException(SPResource.GetString("SiteLockedForMove"), -2147024684);
			default:
				throw new FileNotFoundException();
			case 0:
				break;
			}
		}
		m_db.ConfigurationDatabase.RestoreSite(SiteId, m_db.Id);
		new SPEmailMap().RefreshEmailEnabledLists(m_db, SiteId);
		SPSite restoredSite = new SPSite(SiteId);
		try
		{
			if (restoredSite.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && restoredSite.SiteSubscription != null)
			{
				SPTenantAdmin.SetTenantAdministrationSiteId(restoredSite.SiteSubscription, SiteId);
			}
			restoredSite.ContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PostSiteRestore(restoredSite);
			});
		}
		finally
		{
			if (restoredSite != null)
			{
				((IDisposable)restoredSite).Dispose();
			}
		}
	}

	public void Delete()
	{
		Delete(isForMigration: false);
	}

	private void Delete(bool isForMigration)
	{
		if (m_db == null)
		{
			throw new FileNotFoundException();
		}
		if (!m_db.IsSiteRestoreCapable || !m_db.ConfigurationDatabase.IsSiteRestoreCapable)
		{
			throw new NotSupportedException();
		}
		if (!IsFarmOrTenantAdmin())
		{
			SPSiteSubscription sPSiteSubscription = SPSiteSubscription.Create(SiteSubscriptionId);
			if (sPSiteSubscription != null && !SPTenantAdmin.IsCurrentUserTenantAdministrator(sPSiteSubscription))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
		}
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_ExpireSiteRetentionPeriod"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			if (m_db.SchemaVersion >= new Version(15, 0, 136, 0))
			{
				sqlCommand.Parameters.AddWithValue("@SetDeleteForMigration", isForMigration);
			}
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			m_db.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 212:
				throw new SPException(SPResource.GetString("SiteLockedForMove"), -2147024684);
			default:
				throw new FileNotFoundException();
			case 0:
				break;
			}
		}
		m_db.ConfigurationDatabase.RemoveSite(SiteId, m_db.Id);
	}

	internal void DeleteForMigration()
	{
		Delete(isForMigration: true);
	}

	public void Move(SPContentDatabase dbDestination, Dictionary<string, string> rbsProviderMap)
	{
		if (m_db == null)
		{
			throw new FileNotFoundException();
		}
		if (!m_db.IsSiteRestoreCapable || !m_db.ConfigurationDatabase.IsSiteRestoreCapable)
		{
			throw new NotSupportedException();
		}
		if (!m_db.WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IsDeletedSiteLocked(SiteId))
		{
			m_db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue > 0)
			{
				throw new SPException(SPResource.GetString("SiteLockedForMove"), -2147024684);
			}
		}
		Dictionary<SPSite, string> failedSites = null;
		Dictionary<SPDeletedSite, string> failedDeletedSites = null;
		List<SPDeletedSite> list = new List<SPDeletedSite>();
		list.Add(this);
		try
		{
			m_db.Move(dbDestination, null, list, rbsProviderMap, out failedSites, out failedDeletedSites);
		}
		finally
		{
			if (failedDeletedSites != null && failedDeletedSites.Count > 0)
			{
				throw new SPException(failedDeletedSites[this]);
			}
		}
	}

	internal static void Lock(SPContentDatabase db, Guid siteId, bool bLock)
	{
		if (db == null)
		{
			throw new FileNotFoundException();
		}
		if (!db.IsSiteRestoreCapable || !db.ConfigurationDatabase.IsSiteRestoreCapable)
		{
			throw new NotSupportedException();
		}
		if (!db.WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_LockDeletedSite(siteId, bLock);
		db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new FileNotFoundException();
		}
	}

	private bool IsFarmOrTenantAdmin()
	{
		if (m_db.WebApplication.Farm.CurrentUserIsAdministrator())
		{
			return true;
		}
		if (SiteSubscriptionId != Guid.Empty && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.SiteSubscription != null && SiteSubscriptionId == SPContext.Current.Site.SiteSubscription.Id && SPTenantAdmin.IsCurrentUserTenantAdministrator())
		{
			return true;
		}
		return false;
	}

	internal static void AddToSiteDeletionQueue(SPContentDatabase db, Guid siteId, int retentionPeriod, bool bLogChange, bool bDeleteIsForMigration = false)
	{
		if (db == null)
		{
			throw new FileNotFoundException();
		}
		if (!ExtendedDeletionQueueSupport(db))
		{
			throw new NotSupportedException();
		}
		if (retentionPeriod < 0)
		{
			throw new ArgumentException("retentionPeriod");
		}
		int num = ((db.WebApplication.RecycleBinRetentionPeriod > retentionPeriod) ? (db.WebApplication.RecycleBinRetentionPeriod - retentionPeriod) : 0);
		using SqlCommand sqlCommand = new SqlCommand("\r\n            DECLARE @DeletionTime datetime\r\n            SET @DeletionTime = DATEADD(DAY, -@DateOffset, GETUTCDATE())\r\n\r\n            DECLARE @HostHeaderForLog nvarchar(255)\r\n            DECLARE @FullUrlForLog nvarchar(260)\r\n\r\n            SELECT TOP 1\r\n                @HostHeaderForLog = S.HostHeader,\r\n                @FullUrlForLog = AW.FullUrl\r\n            FROM\r\n                TVF_Sites_Id(@SiteId) AS S\r\n            OUTER APPLY\r\n                TVF_AllWebs_Id(S.Id, S.RootWebId) AS AW\r\n            OPTION (FORCE ORDER)\r\n        \r\n            BEGIN TRAN\r\n\r\n            UPDATE\r\n                ALLS\r\n            SET\r\n                ALLS.Deleted = 1\r\n            FROM\r\n                TVF_AllSites_Id(@SiteId) AS ALLS\r\n            \r\n            INSERT INTO SiteDeletion( \r\n                SiteId,\r\n                DeletionTime,\r\n                Restorable,\r\n                DeleteIsForMigration)\r\n            VALUES( \r\n                @SiteId,\r\n                @DeletionTime,\r\n                0,\r\n                @DeleteIsForMigration)\r\n\r\n            IF (@LogChange = 1)\r\n            BEGIN\r\n                EXEC proc_LogChangeEx \r\n                    @SiteId, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,\r\n                    @FullUrlForLog, @HostHeaderForLog, 16384, 8, \r\n                    NULL, NULL, NULL, NULL, NULL, NULL, NULL\r\n            END\r\n\r\n            COMMIT    \r\n            ");
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		sqlCommand.Parameters.Add("@DateOffset", SqlDbType.Int).Value = num;
		sqlCommand.Parameters.Add("@LogChange", SqlDbType.Bit).Value = bLogChange;
		sqlCommand.Parameters.Add("@DeleteIsForMigration", SqlDbType.Bit).Value = bDeleteIsForMigration;
		db.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal static void RemoveSiteFromDeletionQueue(SPContentDatabase db, Guid siteId)
	{
		if (db == null)
		{
			throw new FileNotFoundException();
		}
		if (!ExtendedDeletionQueueSupport(db))
		{
			throw new NotSupportedException();
		}
		using SqlCommand sqlCommand = new SqlCommand("\r\n            BEGIN TRAN\r\n\r\n            DELETE FROM\r\n                SiteDeletion\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                InDeletion = 0\r\n            \r\n            IF (@@ROWCOUNT != 0)\r\n            BEGIN\r\n                UPDATE\r\n                    AllSites\r\n                SET\r\n                    Deleted = 0\r\n                WHERE\r\n                    Id = @SiteId\r\n            END\r\n\r\n            COMMIT    \r\n            ");
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		db.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal static bool ExtendedDeletionQueueSupport(SPContentDatabase db)
	{
		if (db == null)
		{
			return false;
		}
		Version schemaVersion = db.SchemaVersion;
		Version version = new Version("15.0.135.0");
		if (schemaVersion < version)
		{
			return false;
		}
		return true;
	}
}
