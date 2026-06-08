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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000853 RID: 2131
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDeletedSite
	{
		// Token: 0x06005758 RID: 22360 RVA: 0x002A2236 File Offset: 0x002A0436
		internal SPDeletedSite(SPContentDatabase db, SPDeletedSiteLookupInfo dsli)
		{
			this.m_db = db;
			this.m_dsli = dsli;
		}

		// Token: 0x06005759 RID: 22361 RVA: 0x002A224C File Offset: 0x002A044C
		internal SPDeletedSite(SPContentDatabase db, Guid siteId)
		{
			this.m_db = db;
			this.m_dsli = this.m_db.ConfigurationDatabase.GetDeletedSite(db, siteId);
			if (this.m_dsli == null)
			{
				throw new FileNotFoundException();
			}
		}

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x0600575A RID: 22362 RVA: 0x002A2281 File Offset: 0x002A0481
		public Guid WebApplicationId
		{
			get
			{
				return this.m_db.WebApplication.Id;
			}
		}

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x0600575B RID: 22363 RVA: 0x002A2293 File Offset: 0x002A0493
		public Guid DatabaseId
		{
			get
			{
				return this.m_dsli.DatabaseId;
			}
		}

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x0600575C RID: 22364 RVA: 0x002A22A0 File Offset: 0x002A04A0
		public Guid SiteSubscriptionId
		{
			get
			{
				return this.m_dsli.SiteSubscriptionId;
			}
		}

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x0600575D RID: 22365 RVA: 0x002A22AD File Offset: 0x002A04AD
		public Guid SiteId
		{
			get
			{
				return this.m_dsli.SiteId;
			}
		}

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x0600575E RID: 22366 RVA: 0x002A22BA File Offset: 0x002A04BA
		public string Path
		{
			get
			{
				return this.m_dsli.Path;
			}
		}

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x0600575F RID: 22367 RVA: 0x002A22C7 File Offset: 0x002A04C7
		public SPHostHeaderSiteUriScheme Scheme
		{
			get
			{
				return this.m_dsli.HostHeaderSiteUriScheme;
			}
		}

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x06005760 RID: 22368 RVA: 0x002A22D4 File Offset: 0x002A04D4
		public Uri Url
		{
			get
			{
				Uri uri;
				if (this.m_dsli.HostHeaderIsSiteName)
				{
					SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = this.m_dsli.HostHeaderSiteUriScheme;
					if (sphostHeaderSiteUriScheme == (SPHostHeaderSiteUriScheme)0)
					{
						sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
					}
					string schemeString = SPHostHeaderSiteUri.GetSchemeString(sphostHeaderSiteUriScheme);
					string text = schemeString + Uri.SchemeDelimiter + this.Path;
					uri = new Uri(text);
				}
				else
				{
					SPUrlZone spurlZone;
					if (SPContext.Current != null && SPContext.Current.Site != null)
					{
						spurlZone = SPContext.Current.Site.Zone;
					}
					else
					{
						spurlZone = SPUrlZone.Default;
					}
					uri = this.m_db.WebApplication.GetResponseUri(spurlZone, this.Path);
				}
				return uri;
			}
		}

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x06005761 RID: 22369 RVA: 0x002A2364 File Offset: 0x002A0564
		public DateTime DeletionTime
		{
			get
			{
				return this.m_dsli.DeletionTime;
			}
		}

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x06005762 RID: 22370 RVA: 0x002A2374 File Offset: 0x002A0574
		internal SqlPartitionKey PartitionKey
		{
			get
			{
				return new SqlPartitionKey(this.SiteId)
				{
					PartitionType = SqlPartitionType.SiteId
				};
			}
		}

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x06005763 RID: 22371 RVA: 0x002A2395 File Offset: 0x002A0595
		internal SPDeletedSiteLookupInfo DeletedSiteLookupInfo
		{
			get
			{
				return this.m_dsli;
			}
		}

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x06005764 RID: 22372 RVA: 0x002A239D File Offset: 0x002A059D
		internal SPContentDatabase ContentDatabase
		{
			get
			{
				return this.m_db;
			}
		}

		// Token: 0x06005765 RID: 22373 RVA: 0x002A23BC File Offset: 0x002A05BC
		public void Restore()
		{
			if (this.m_db == null)
			{
				throw new FileNotFoundException();
			}
			if (!this.m_db.IsSiteRestoreCapable || !this.m_db.ConfigurationDatabase.IsSiteRestoreCapable)
			{
				throw new NotSupportedException();
			}
			if (this.m_db.ConfigurationDatabase.LookupSite(this.m_db.WebApplication, this.Path) != null || this.m_db.ConfigurationDatabase.LookupSite(this.SiteId) != null || this.m_db.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(this.Path, this.Scheme).SiteId != Guid.Empty)
			{
				throw new SPException(SPResource.GetString("SiteAlreadyExists", new object[] { -2147024713 }));
			}
			if (!this.IsFarmOrTenantAdmin())
			{
				SPSiteSubscription spsiteSubscription = SPSiteSubscription.Create(this.SiteSubscriptionId);
				if (spsiteSubscription != null && !SPTenantAdmin.IsCurrentUserTenantAdministrator(spsiteSubscription))
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
			}
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_RestoreSite"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				this.m_db.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					if (num == 212)
					{
						throw new SPException(SPResource.GetString("SiteLockedForMove", new object[0]), -2147024684);
					}
					throw new FileNotFoundException();
				}
			}
			this.m_db.ConfigurationDatabase.RestoreSite(this.SiteId, this.m_db.Id);
			new SPEmailMap().RefreshEmailEnabledLists(this.m_db, new Guid?(this.SiteId));
			using (SPSite restoredSite = new SPSite(this.SiteId))
			{
				if (restoredSite.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && restoredSite.SiteSubscription != null)
				{
					SPTenantAdmin.SetTenantAdministrationSiteId(restoredSite.SiteSubscription, this.SiteId);
				}
				restoredSite.ContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PostSiteRestore(restoredSite);
				}, false);
			}
		}

		// Token: 0x06005766 RID: 22374 RVA: 0x002A2654 File Offset: 0x002A0854
		public void Delete()
		{
			this.Delete(false);
		}

		// Token: 0x06005767 RID: 22375 RVA: 0x002A2660 File Offset: 0x002A0860
		private void Delete(bool isForMigration)
		{
			if (this.m_db == null)
			{
				throw new FileNotFoundException();
			}
			if (!this.m_db.IsSiteRestoreCapable || !this.m_db.ConfigurationDatabase.IsSiteRestoreCapable)
			{
				throw new NotSupportedException();
			}
			if (!this.IsFarmOrTenantAdmin())
			{
				SPSiteSubscription spsiteSubscription = SPSiteSubscription.Create(this.SiteSubscriptionId);
				if (spsiteSubscription != null && !SPTenantAdmin.IsCurrentUserTenantAdministrator(spsiteSubscription))
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
			}
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_ExpireSiteRetentionPeriod"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
				if (this.m_db.SchemaVersion >= new Version(15, 0, 136, 0))
				{
					sqlCommand.Parameters.AddWithValue("@SetDeleteForMigration", isForMigration);
				}
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				this.m_db.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					if (num == 212)
					{
						throw new SPException(SPResource.GetString("SiteLockedForMove", new object[0]), -2147024684);
					}
					throw new FileNotFoundException();
				}
			}
			this.m_db.ConfigurationDatabase.RemoveSite(this.SiteId, this.m_db.Id);
		}

		// Token: 0x06005768 RID: 22376 RVA: 0x002A27E4 File Offset: 0x002A09E4
		internal void DeleteForMigration()
		{
			this.Delete(true);
		}

		// Token: 0x06005769 RID: 22377 RVA: 0x002A27F0 File Offset: 0x002A09F0
		public void Move(SPContentDatabase dbDestination, Dictionary<string, string> rbsProviderMap)
		{
			if (this.m_db == null)
			{
				throw new FileNotFoundException();
			}
			if (!this.m_db.IsSiteRestoreCapable || !this.m_db.ConfigurationDatabase.IsSiteRestoreCapable)
			{
				throw new NotSupportedException();
			}
			if (!this.m_db.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsDeletedSiteLocked(new Guid?(this.SiteId)))
			{
				this.m_db.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue > 0)
				{
					throw new SPException(SPResource.GetString("SiteLockedForMove", new object[0]), -2147024684);
				}
			}
			Dictionary<SPSite, string> dictionary = null;
			Dictionary<SPDeletedSite, string> dictionary2 = null;
			List<SPDeletedSite> list = new List<SPDeletedSite>();
			list.Add(this);
			try
			{
				this.m_db.Move(dbDestination, null, list, rbsProviderMap, out dictionary, out dictionary2, false);
			}
			finally
			{
				if (dictionary2 != null && dictionary2.Count > 0)
				{
					throw new SPException(dictionary2[this]);
				}
			}
		}

		// Token: 0x0600576A RID: 22378 RVA: 0x002A2918 File Offset: 0x002A0B18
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
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_LockDeletedSite(new Guid?(siteId), new bool?(bLock)))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new FileNotFoundException();
				}
			}
		}

		// Token: 0x0600576B RID: 22379 RVA: 0x002A29C8 File Offset: 0x002A0BC8
		private bool IsFarmOrTenantAdmin()
		{
			return this.m_db.WebApplication.Farm.CurrentUserIsAdministrator() || (this.SiteSubscriptionId != Guid.Empty && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.SiteSubscription != null && this.SiteSubscriptionId == SPContext.Current.Site.SiteSubscription.Id && SPTenantAdmin.IsCurrentUserTenantAdministrator());
		}

		// Token: 0x0600576C RID: 22380 RVA: 0x002A2A54 File Offset: 0x002A0C54
		internal static void AddToSiteDeletionQueue(SPContentDatabase db, Guid siteId, int retentionPeriod, bool bLogChange, bool bDeleteIsForMigration = false)
		{
			if (db == null)
			{
				throw new FileNotFoundException();
			}
			if (!SPDeletedSite.ExtendedDeletionQueueSupport(db))
			{
				throw new NotSupportedException();
			}
			if (retentionPeriod < 0)
			{
				throw new ArgumentException("retentionPeriod");
			}
			int num;
			if (db.WebApplication.RecycleBinRetentionPeriod > retentionPeriod)
			{
				num = db.WebApplication.RecycleBinRetentionPeriod - retentionPeriod;
			}
			else
			{
				num = 0;
			}
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            DECLARE @DeletionTime datetime\r\n            SET @DeletionTime = DATEADD(DAY, -@DateOffset, GETUTCDATE())\r\n\r\n            DECLARE @HostHeaderForLog nvarchar(255)\r\n            DECLARE @FullUrlForLog nvarchar(260)\r\n\r\n            SELECT TOP 1\r\n                @HostHeaderForLog = S.HostHeader,\r\n                @FullUrlForLog = AW.FullUrl\r\n            FROM\r\n                TVF_Sites_Id(@SiteId) AS S\r\n            OUTER APPLY\r\n                TVF_AllWebs_Id(S.Id, S.RootWebId) AS AW\r\n            OPTION (FORCE ORDER)\r\n        \r\n            BEGIN TRAN\r\n\r\n            UPDATE\r\n                ALLS\r\n            SET\r\n                ALLS.Deleted = 1\r\n            FROM\r\n                TVF_AllSites_Id(@SiteId) AS ALLS\r\n            \r\n            INSERT INTO SiteDeletion( \r\n                SiteId,\r\n                DeletionTime,\r\n                Restorable,\r\n                DeleteIsForMigration)\r\n            VALUES( \r\n                @SiteId,\r\n                @DeletionTime,\r\n                0,\r\n                @DeleteIsForMigration)\r\n\r\n            IF (@LogChange = 1)\r\n            BEGIN\r\n                EXEC proc_LogChangeEx \r\n                    @SiteId, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,\r\n                    @FullUrlForLog, @HostHeaderForLog, 16384, 8, \r\n                    NULL, NULL, NULL, NULL, NULL, NULL, NULL\r\n            END\r\n\r\n            COMMIT    \r\n            "))
			{
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				sqlCommand.Parameters.Add("@DateOffset", SqlDbType.Int).Value = num;
				sqlCommand.Parameters.Add("@LogChange", SqlDbType.Bit).Value = bLogChange;
				sqlCommand.Parameters.Add("@DeleteIsForMigration", SqlDbType.Bit).Value = bDeleteIsForMigration;
				db.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0600576D RID: 22381 RVA: 0x002A2B54 File Offset: 0x002A0D54
		internal static void RemoveSiteFromDeletionQueue(SPContentDatabase db, Guid siteId)
		{
			if (db == null)
			{
				throw new FileNotFoundException();
			}
			if (!SPDeletedSite.ExtendedDeletionQueueSupport(db))
			{
				throw new NotSupportedException();
			}
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            BEGIN TRAN\r\n\r\n            DELETE FROM\r\n                SiteDeletion\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                InDeletion = 0\r\n            \r\n            IF (@@ROWCOUNT != 0)\r\n            BEGIN\r\n                UPDATE\r\n                    AllSites\r\n                SET\r\n                    Deleted = 0\r\n                WHERE\r\n                    Id = @SiteId\r\n            END\r\n\r\n            COMMIT    \r\n            "))
			{
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				db.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0600576E RID: 22382 RVA: 0x002A2BD0 File Offset: 0x002A0DD0
		internal static bool ExtendedDeletionQueueSupport(SPContentDatabase db)
		{
			if (db == null)
			{
				return false;
			}
			Version schemaVersion = db.SchemaVersion;
			Version version = new Version("15.0.135.0");
			return !(schemaVersion < version);
		}

		// Token: 0x04003528 RID: 13608
		private const string sqlstrAddSite = "\r\n            DECLARE @DeletionTime datetime\r\n            SET @DeletionTime = DATEADD(DAY, -@DateOffset, GETUTCDATE())\r\n\r\n            DECLARE @HostHeaderForLog nvarchar(255)\r\n            DECLARE @FullUrlForLog nvarchar(260)\r\n\r\n            SELECT TOP 1\r\n                @HostHeaderForLog = S.HostHeader,\r\n                @FullUrlForLog = AW.FullUrl\r\n            FROM\r\n                TVF_Sites_Id(@SiteId) AS S\r\n            OUTER APPLY\r\n                TVF_AllWebs_Id(S.Id, S.RootWebId) AS AW\r\n            OPTION (FORCE ORDER)\r\n        \r\n            BEGIN TRAN\r\n\r\n            UPDATE\r\n                ALLS\r\n            SET\r\n                ALLS.Deleted = 1\r\n            FROM\r\n                TVF_AllSites_Id(@SiteId) AS ALLS\r\n            \r\n            INSERT INTO SiteDeletion( \r\n                SiteId,\r\n                DeletionTime,\r\n                Restorable,\r\n                DeleteIsForMigration)\r\n            VALUES( \r\n                @SiteId,\r\n                @DeletionTime,\r\n                0,\r\n                @DeleteIsForMigration)\r\n\r\n            IF (@LogChange = 1)\r\n            BEGIN\r\n                EXEC proc_LogChangeEx \r\n                    @SiteId, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,\r\n                    @FullUrlForLog, @HostHeaderForLog, 16384, 8, \r\n                    NULL, NULL, NULL, NULL, NULL, NULL, NULL\r\n            END\r\n\r\n            COMMIT    \r\n            ";

		// Token: 0x04003529 RID: 13609
		private const string sqlstrRemoveSite = "\r\n            BEGIN TRAN\r\n\r\n            DELETE FROM\r\n                SiteDeletion\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                InDeletion = 0\r\n            \r\n            IF (@@ROWCOUNT != 0)\r\n            BEGIN\r\n                UPDATE\r\n                    AllSites\r\n                SET\r\n                    Deleted = 0\r\n                WHERE\r\n                    Id = @SiteId\r\n            END\r\n\r\n            COMMIT    \r\n            ";

		// Token: 0x0400352A RID: 13610
		private SPContentDatabase m_db;

		// Token: 0x0400352B RID: 13611
		private SPDeletedSiteLookupInfo m_dsli;
	}
}
