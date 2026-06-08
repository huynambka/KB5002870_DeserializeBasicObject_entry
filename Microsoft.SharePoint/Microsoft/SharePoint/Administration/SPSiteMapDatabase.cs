using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D6 RID: 2518
	[Guid("8A3B513F-E434-48CC-9807-2A2538D92BB0")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSiteMapDatabase : SPDatabase
	{
		// Token: 0x17001DB3 RID: 7603
		// (get) Token: 0x06006899 RID: 26777 RVA: 0x00314738 File Offset: 0x00312938
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001DB4 RID: 7604
		// (get) Token: 0x0600689A RID: 26778 RVA: 0x0031473C File Offset: 0x0031293C
		internal Version StoredProceduresSchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("0DECA304-F1D8-4625-ADF6-2B538B3FCDD2")];
			}
		}

		// Token: 0x17001DB5 RID: 7605
		// (get) Token: 0x0600689B RID: 26779 RVA: 0x00314767 File Offset: 0x00312967
		internal SPSiteMapDBSqlSchema Schema
		{
			get
			{
				return SPSiteMapDBSqlSchema.GetSchemaForVersion(this.SchemaVersion, null, null);
			}
		}

		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x0600689C RID: 26780 RVA: 0x00314778 File Offset: 0x00312978
		internal Version SchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A")];
			}
		}

		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x0600689D RID: 26781 RVA: 0x003147A3 File Offset: 0x003129A3
		internal bool SupportsNewTVFsForSiteOrphanCheck
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.3.0");
			}
		}

		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x0600689E RID: 26782 RVA: 0x003147BA File Offset: 0x003129BA
		internal bool SupportFarmIdFilterForDualMount
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version(16, 0, 1, 0);
			}
		}

		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x0600689F RID: 26783 RVA: 0x003147D1 File Offset: 0x003129D1
		internal bool SupportsFunSiteFilterParam
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version(16, 0, 2, 0);
			}
		}

		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x060068A0 RID: 26784 RVA: 0x003147E8 File Offset: 0x003129E8
		internal bool SupportsSingletonSubscriptionLookups
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.5.0");
			}
		}

		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x060068A1 RID: 26785 RVA: 0x003147FF File Offset: 0x003129FF
		internal bool SupportsGetContentDatabaseIds
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.7.0");
			}
		}

		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x060068A2 RID: 26786 RVA: 0x00314816 File Offset: 0x00312A16
		internal bool SupportsGetSiteCountBySubscriptionIdAndPathPrefix
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.9.0");
			}
		}

		// Token: 0x060068A3 RID: 26787 RVA: 0x0031482D File Offset: 0x00312A2D
		public SPSiteMapDatabase()
		{
		}

		// Token: 0x060068A4 RID: 26788 RVA: 0x00314835 File Offset: 0x00312A35
		internal SPSiteMapDatabase(SPDatabaseParameters databaseParameters)
			: base(databaseParameters)
		{
		}

		// Token: 0x060068A5 RID: 26789 RVA: 0x00314840 File Offset: 0x00312A40
		internal static SPSiteMapDatabase Create(SPDatabaseParameters databaseParameters)
		{
			databaseParameters.EnsureServiceInstance();
			SPSiteMapDatabase spsiteMapDatabase = new SPSiteMapDatabase(databaseParameters);
			spsiteMapDatabase.NeedsUpgrade = true;
			try
			{
				spsiteMapDatabase.Update();
			}
			catch
			{
				ULS.SendTraceTag(4071641U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[] { spsiteMapDatabase.Name }));
				throw;
			}
			return spsiteMapDatabase;
		}

		// Token: 0x060068A6 RID: 26790 RVA: 0x003148B0 File Offset: 0x00312AB0
		public override void Provision()
		{
			ULS.SendTraceTag(4071642U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Entering SPSiteMapDatabase::Provision()");
			this.Status = SPObjectStatus.Provisioning;
			ULS.SendTraceTag(4071643U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning SiteMap Database with Connection String '{0}'", new object[] { SqlSession.GetConnectionStringForLogging(base.AdminSqlSession.ConnectionString) }));
			ULS.SendTraceTag(4071644U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning SiteMap Database with SQL script at '{0}'", new object[] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\sitemapdb.sql", 15) }));
			bool flag = false;
			bool exists = base.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = base.IsEmpty();
				flag = base.TableExists("DatabaseRegistration");
			}
			if (exists && (!exists || !flag2))
			{
				if (flag)
				{
					this.UpdateWithNoObjectCallbackCheck();
					if (!this.NeedsUpgrade || base.ShouldDeferUpgradeActions || this.IsBackwardsCompatible != TriState.False)
					{
						goto IL_0215;
					}
					try
					{
						ULS.SendTraceTag(4071647U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database contains valid schema, invalidating.");
						this.Invalidate();
						ULS.SendTraceTag(4071648U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Upgrading the SiteMap database to present schema.");
						SPManager instance = SPManager.Instance;
						instance.RunUpgradeSession(this, true);
						ULS.SendTraceTag(4071649U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database upgraded to present schema.");
						goto IL_0215;
					}
					catch (SPUpgradeException)
					{
						ULS.SendTraceTag(4071650U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Upgrade of SiteMap Database '{0}' failed during DB attach.", new object[] { this.Name });
						throw;
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Database {0} at Server {1} is at invalid state and cannot be used for SiteMap database.", new object[]
				{
					this.Name,
					base.Server.Address
				}));
			}
			this.Update();
			Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
			dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
			ULS.SendTraceTag(4071645U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.AdminSqlSession.ConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\sitemapdb.sql", 15), dictionary);
			ULS.SendTraceTag(4071646U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database has been provisioned.");
			this.NeedsUpgrade = false;
			IL_0215:
			base.GrantOwnerAccessToDatabaseAccount();
			try
			{
				this.CreateContentSafeStoredProcedureRole();
				this.EnsureTimerServiceAccess();
				this.EnsureApplicationPoolAccess();
			}
			catch (SqlException ex)
			{
				if (ex.Number != 3906)
				{
					throw;
				}
				ULS.SendTraceTag(4071651U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SiteMap database '{0}' failed.", new object[] { this.Name });
			}
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(4071680U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSiteMapDatabase::Provision()");
		}

		// Token: 0x060068A7 RID: 26791 RVA: 0x00314B6C File Offset: 0x00312D6C
		public override void Unprovision()
		{
			ULS.SendTraceTag(4071681U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned the SiteMap database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Unprovision();
			ULS.SendTraceTag(4071682U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database unprovisioned.");
		}

		// Token: 0x060068A8 RID: 26792 RVA: 0x00314BC0 File Offset: 0x00312DC0
		public override void Delete()
		{
			ULS.SendTraceTag(4071683U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting SiteMap database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Delete();
			ULS.SendTraceTag(4071684U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database deleted.");
		}

		// Token: 0x060068A9 RID: 26793 RVA: 0x00314C12 File Offset: 0x00312E12
		internal void CreateContentSafeStoredProcedureRole()
		{
			SPSiteMapDatabase.CreateContentSafeStoredProcedureRole(base.SqlSession);
		}

		// Token: 0x060068AA RID: 26794 RVA: 0x00314C20 File Offset: 0x00312E20
		internal static void CreateContentSafeStoredProcedureRole(SqlSession session)
		{
			ULS.SendTraceTag(4071685U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Ensuring that the sql role, {0}, exists in the sitemap database.", new object[] { SPConstants.ContentApplicationSqlRole });
			if (!SPDatabase.ExistsRole(SPConstants.ContentApplicationSqlRole, session))
			{
				SPDatabase.AddRole(SPConstants.ContentApplicationSqlRole, session);
			}
			ULS.SendTraceTag(4071686U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some stored procedures in the sitemap database.", new object[] { SPConstants.ContentApplicationSqlRole });
			foreach (string text in SPSiteMapDatabase.s_AdminSprocsUsedByContentApplications)
			{
				try
				{
					SPDatabase.GrantStoredProcedureAccess(SPConstants.ContentApplicationSqlRole, text, session);
				}
				catch (SqlException ex)
				{
					if (ex.Number != 15151)
					{
						throw;
					}
					ULS.SendTraceTag(6832205U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The sproc {0} is missing from sitemap database.", new object[] { text });
				}
			}
			ULS.SendTraceTag(4071687U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some tables in the sitemap database.", new object[] { SPConstants.ContentApplicationSqlRole });
			foreach (string text2 in SPSiteMapDatabase.s_AdminTablesUsedByContentApplications)
			{
				SPDatabase.GrantTableSelectAccess(SPConstants.ContentApplicationSqlRole, text2, session);
			}
			ULS.SendTraceTag(4071688U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some table value functions in the sitemap database.", new object[] { SPConstants.ContentApplicationSqlRole });
			foreach (string text3 in SPSiteMapDatabase.s_AdminTvpsUsedByContentApplications)
			{
				SPDatabase.GrantTableValuedParameterAccess(SPConstants.ContentApplicationSqlRole, text3, session);
			}
		}

		// Token: 0x060068AB RID: 26795 RVA: 0x00314DB8 File Offset: 0x00312FB8
		internal void EnsureTimerServiceAccess()
		{
			SPTimerService timerService = base.Farm.TimerService;
			if (timerService == null || timerService.ProcessIdentity == null)
			{
				return;
			}
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out flag);
			base.GrantAccess(machineRelativeSecurityIdentifier, SPConstants.ContentApplicationSqlRole);
		}

		// Token: 0x060068AC RID: 26796 RVA: 0x00314E10 File Offset: 0x00313010
		internal void EnsureApplicationPoolAccess()
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.ApplicationPools != null)
			{
				foreach (SPApplicationPool spapplicationPool in SPWebService.ContentService.ApplicationPools)
				{
					if (spapplicationPool.CurrentIdentityType == IdentityType.SpecificUser && spapplicationPool.ManagedAccount != null)
					{
						base.GrantAccess(spapplicationPool.ManagedAccount.Sid, SPConstants.ContentApplicationSqlRole);
					}
				}
			}
		}

		// Token: 0x060068AD RID: 26797 RVA: 0x00314EA0 File Offset: 0x003130A0
		internal void AddShellAccessRoleAdminDB(string user)
		{
			try
			{
				base.AddUserToShellAccessRole(user);
				base.SyncShellAccessRoleToAdminContent(user);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060068AE RID: 26798 RVA: 0x00314ED0 File Offset: 0x003130D0
		public void RemoveObsoletedSiteMapDatabaseRegistrationEntries(List<Guid> farmGuidsToKeep)
		{
			if (farmGuidsToKeep == null || farmGuidsToKeep.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "DELETE FROM [{0}].[dbo].[DatabaseRegistration] WHERE ", new object[] { this.Name }));
			for (int i = 0; i < farmGuidsToKeep.Count; i++)
			{
				if (i == farmGuidsToKeep.Count - 1)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "FarmId <> '{0}' ", new object[] { farmGuidsToKeep[i].ToString() }));
				}
				else
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "FarmId <> '{0}' AND ", new object[] { farmGuidsToKeep[i].ToString() }));
				}
			}
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				ULS.SendTraceTag(6149971U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Try to clean up SiteMap database [{0}] with SQL script [{1}].", new object[]
				{
					this.Name,
					stringBuilder.ToString()
				});
				spsqlCommand.SetQuery(stringBuilder.ToString());
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				ULS.SendTraceTag(6149972U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Successfully executed clean up SQL script on SiteMap database [{0}].", new object[] { this.Name });
			}
		}

		// Token: 0x060068AF RID: 26799 RVA: 0x0031504C File Offset: 0x0031324C
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", "SiteMap Databse");
			spbackupRestoreObject.Information.SetParameter("SPDescription", "Dedicated SiteMap Database for Site Lookup Service");
		}

		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x060068B0 RID: 26800 RVA: 0x0031508B File Offset: 0x0031328B
		// (set) Token: 0x060068B1 RID: 26801 RVA: 0x0031508E File Offset: 0x0031328E
		public override bool CanSelectForRestore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x060068B2 RID: 26802 RVA: 0x00315090 File Offset: 0x00313290
		// (set) Token: 0x060068B3 RID: 26803 RVA: 0x00315093 File Offset: 0x00313293
		public override bool CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x060068B4 RID: 26804 RVA: 0x00315095 File Offset: 0x00313295
		public bool SupportsRetrievingDeletedSiteInfoDatabases
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.6.0");
			}
		}

		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x060068B5 RID: 26805 RVA: 0x003150AC File Offset: 0x003132AC
		public bool SupportsExcludePathFilterInGetSiteInfoDatabases
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.8.0");
			}
		}

		// Token: 0x04003DE5 RID: 15845
		private const string SPSiteMapDatabaseSqlScript = "Template\\sql\\sitemapdb.sql";

		// Token: 0x04003DE6 RID: 15846
		private static readonly string[] s_AdminSprocsUsedByContentApplications = new string[]
		{
			"proc_dropSiteMap", "proc_putDeletedSiteMap", "proc_dropSiteMap2", "proc_hideSiteMap", "proc_unhideSiteMap", "proc_getDeletedSitesByUrl", "proc_getDeletedSitesByQuery", "proc_getDeletedSitesBySiteId", "proc_getDeletedSite", "proc_getSiteCount",
			"proc_GetSiteInfoFromAppSiteDomainPrefix", "proc_getSiteInfoOfHostHeaderSite", "proc_getSiteIds", "proc_getSiteIdAndZoneOfHostHeaderSite", "proc_getSiteMap", "proc_getSiteMapById", "proc_getSiteNames", "proc_getSubscriptionIds", "proc_putSiteMap", "proc_setSubscription",
			"proc_setSourceSiteId", "proc_getEvalSites", "proc_SetAppSiteDomainPrefix", "proc_addUrlToSite", "proc_setZoneForUrl", "proc_getUrlsForSite", "proc_setSubscriptionName", "proc_getContentDatabaseIdsWithSubscriptionName", "proc_getContentDatabaseIds", "proc_createNewAppSiteDomainIds",
			"proc_getSiteSubscriptionsInWebApplication", "proc_getSiteInfoDatabases", "proc_getDiskUsedDatabases", "proc_setDatabaseRegistration", "proc_dropDatabaseRegistration", "proc_getSiteSubscriptionsInContentDB", "proc_DeleteExtensionMap", "proc_GetAllExtensionMap", "proc_GetExtensionMap", "proc_SetExtensionMap",
			"proc_ResetExtensionMap", "proc_RestoreExtensionMap", "proc_GetDefaultExtensionDataHost", "proc_checkSubscriptionIdExistsInFarm", "proc_checkSubscriptionIdExistsInWebApplication", "proc_checkSubscriptionIdExistsInContentDB", "proc_getSiteCountBySubscriptionIdAndPathPrefix", "proc_SetExtensionMapV2", "proc_ResetExtensionMapV2"
		};

		// Token: 0x04003DE7 RID: 15847
		private static readonly string[] s_AdminTablesUsedByContentApplications = new string[] { "[dbo].[Versions]" };

		// Token: 0x04003DE8 RID: 15848
		private static readonly string[] s_AdminTvpsUsedByContentApplications = new string[] { "tvpSiteUrls2", "tvpArrayOfGuids" };
	}
}
