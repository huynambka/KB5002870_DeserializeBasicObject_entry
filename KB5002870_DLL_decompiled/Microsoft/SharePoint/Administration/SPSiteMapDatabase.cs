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

namespace Microsoft.SharePoint.Administration;

[Guid("8A3B513F-E434-48CC-9807-2A2538D92BB0")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteMapDatabase : SPDatabase
{
	private const string SPSiteMapDatabaseSqlScript = "Template\\sql\\sitemapdb.sql";

	private static readonly string[] s_AdminSprocsUsedByContentApplications = new string[49]
	{
		"proc_dropSiteMap", "proc_putDeletedSiteMap", "proc_dropSiteMap2", "proc_hideSiteMap", "proc_unhideSiteMap", "proc_getDeletedSitesByUrl", "proc_getDeletedSitesByQuery", "proc_getDeletedSitesBySiteId", "proc_getDeletedSite", "proc_getSiteCount",
		"proc_GetSiteInfoFromAppSiteDomainPrefix", "proc_getSiteInfoOfHostHeaderSite", "proc_getSiteIds", "proc_getSiteIdAndZoneOfHostHeaderSite", "proc_getSiteMap", "proc_getSiteMapById", "proc_getSiteNames", "proc_getSubscriptionIds", "proc_putSiteMap", "proc_setSubscription",
		"proc_setSourceSiteId", "proc_getEvalSites", "proc_SetAppSiteDomainPrefix", "proc_addUrlToSite", "proc_setZoneForUrl", "proc_getUrlsForSite", "proc_setSubscriptionName", "proc_getContentDatabaseIdsWithSubscriptionName", "proc_getContentDatabaseIds", "proc_createNewAppSiteDomainIds",
		"proc_getSiteSubscriptionsInWebApplication", "proc_getSiteInfoDatabases", "proc_getDiskUsedDatabases", "proc_setDatabaseRegistration", "proc_dropDatabaseRegistration", "proc_getSiteSubscriptionsInContentDB", "proc_DeleteExtensionMap", "proc_GetAllExtensionMap", "proc_GetExtensionMap", "proc_SetExtensionMap",
		"proc_ResetExtensionMap", "proc_RestoreExtensionMap", "proc_GetDefaultExtensionDataHost", "proc_checkSubscriptionIdExistsInFarm", "proc_checkSubscriptionIdExistsInWebApplication", "proc_checkSubscriptionIdExistsInContentDB", "proc_getSiteCountBySubscriptionIdAndPathPrefix", "proc_SetExtensionMapV2", "proc_ResetExtensionMapV2"
	};

	private static readonly string[] s_AdminTablesUsedByContentApplications = new string[1] { "[dbo].[Versions]" };

	private static readonly string[] s_AdminTvpsUsedByContentApplications = new string[2] { "tvpSiteUrls2", "tvpArrayOfGuids" };

	internal override SqlPartitionKey PartitionKey => null;

	internal Version StoredProceduresSchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("0DECA304-F1D8-4625-ADF6-2B538B3FCDD2")];
		}
	}

	internal SPSiteMapDBSqlSchema Schema => SPSiteMapDBSqlSchema.GetSchemaForVersion(SchemaVersion);

	internal Version SchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A")];
		}
	}

	internal bool SupportsNewTVFsForSiteOrphanCheck => SchemaVersion >= new Version("16.0.3.0");

	internal bool SupportFarmIdFilterForDualMount => StoredProceduresSchemaVersion >= new Version(16, 0, 1, 0);

	internal bool SupportsFunSiteFilterParam => StoredProceduresSchemaVersion >= new Version(16, 0, 2, 0);

	internal bool SupportsSingletonSubscriptionLookups => StoredProceduresSchemaVersion >= new Version("16.0.5.0");

	internal bool SupportsGetContentDatabaseIds => StoredProceduresSchemaVersion >= new Version("16.0.7.0");

	internal bool SupportsGetSiteCountBySubscriptionIdAndPathPrefix => StoredProceduresSchemaVersion >= new Version("16.0.9.0");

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

	public bool SupportsRetrievingDeletedSiteInfoDatabases => StoredProceduresSchemaVersion >= new Version("16.0.6.0");

	public bool SupportsExcludePathFilterInGetSiteInfoDatabases => StoredProceduresSchemaVersion >= new Version("16.0.8.0");

	public SPSiteMapDatabase()
	{
	}

	internal SPSiteMapDatabase(SPDatabaseParameters databaseParameters)
		: base(databaseParameters)
	{
	}

	internal static SPSiteMapDatabase Create(SPDatabaseParameters databaseParameters)
	{
		databaseParameters.EnsureServiceInstance();
		SPSiteMapDatabase sPSiteMapDatabase = new SPSiteMapDatabase(databaseParameters);
		sPSiteMapDatabase.NeedsUpgrade = true;
		try
		{
			sPSiteMapDatabase.Update();
			return sPSiteMapDatabase;
		}
		catch
		{
			ULS.SendTraceTag(4071641u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[1] { sPSiteMapDatabase.Name }));
			throw;
		}
	}

	public override void Provision()
	{
		ULS.SendTraceTag(4071642u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Entering SPSiteMapDatabase::Provision()");
		Status = SPObjectStatus.Provisioning;
		ULS.SendTraceTag(4071643u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning SiteMap Database with Connection String '{0}'", new object[1] { SqlSession.GetConnectionStringForLogging(base.AdminSqlSession.ConnectionString) }));
		ULS.SendTraceTag(4071644u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning SiteMap Database with SQL script at '{0}'", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\sitemapdb.sql", 15) }));
		bool flag = false;
		bool exists = base.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = IsEmpty();
			flag = TableExists("DatabaseRegistration");
		}
		if (!exists || (exists && flag2))
		{
			Update();
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			ULS.SendTraceTag(4071645u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.AdminSqlSession.ConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\sitemapdb.sql", 15), dictionary);
			ULS.SendTraceTag(4071646u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database has been provisioned.");
			NeedsUpgrade = false;
		}
		else
		{
			if (!flag)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Database {0} at Server {1} is at invalid state and cannot be used for SiteMap database.", new object[2]
				{
					Name,
					base.Server.Address
				}));
			}
			UpdateWithNoObjectCallbackCheck();
			if (NeedsUpgrade && !base.ShouldDeferUpgradeActions && IsBackwardsCompatible == TriState.False)
			{
				try
				{
					ULS.SendTraceTag(4071647u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database contains valid schema, invalidating.");
					Invalidate();
					ULS.SendTraceTag(4071648u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Upgrading the SiteMap database to present schema.");
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, bRecursive: true);
					ULS.SendTraceTag(4071649u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database upgraded to present schema.");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(4071650u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Upgrade of SiteMap Database '{0}' failed during DB attach.", Name);
					throw;
				}
			}
		}
		GrantOwnerAccessToDatabaseAccount();
		try
		{
			CreateContentSafeStoredProcedureRole();
			EnsureTimerServiceAccess();
			EnsureApplicationPoolAccess();
		}
		catch (SqlException ex2)
		{
			if (ex2.Number != 3906)
			{
				throw;
			}
			ULS.SendTraceTag(4071651u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SiteMap database '{0}' failed.", Name);
		}
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(4071680u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSiteMapDatabase::Provision()");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(4071681u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned the SiteMap database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Unprovision();
		ULS.SendTraceTag(4071682u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database unprovisioned.");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(4071683u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting SiteMap database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Delete();
		ULS.SendTraceTag(4071684u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SiteMap Database deleted.");
	}

	internal void CreateContentSafeStoredProcedureRole()
	{
		CreateContentSafeStoredProcedureRole(base.SqlSession);
	}

	internal static void CreateContentSafeStoredProcedureRole(SqlSession session)
	{
		ULS.SendTraceTag(4071685u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Ensuring that the sql role, {0}, exists in the sitemap database.", SPConstants.ContentApplicationSqlRole);
		if (!SPDatabase.ExistsRole(SPConstants.ContentApplicationSqlRole, session))
		{
			SPDatabase.AddRole(SPConstants.ContentApplicationSqlRole, session);
		}
		ULS.SendTraceTag(4071686u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some stored procedures in the sitemap database.", SPConstants.ContentApplicationSqlRole);
		string[] array = s_AdminSprocsUsedByContentApplications;
		foreach (string text in array)
		{
			try
			{
				SPDatabase.GrantStoredProcedureAccess(SPConstants.ContentApplicationSqlRole, text, session);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 15151)
				{
					ULS.SendTraceTag(6832205u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The sproc {0} is missing from sitemap database.", text);
					continue;
				}
				throw;
			}
		}
		ULS.SendTraceTag(4071687u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some tables in the sitemap database.", SPConstants.ContentApplicationSqlRole);
		string[] array2 = s_AdminTablesUsedByContentApplications;
		foreach (string table in array2)
		{
			SPDatabase.GrantTableSelectAccess(SPConstants.ContentApplicationSqlRole, table, session);
		}
		ULS.SendTraceTag(4071688u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some table value functions in the sitemap database.", SPConstants.ContentApplicationSqlRole);
		string[] array3 = s_AdminTvpsUsedByContentApplications;
		foreach (string tvp in array3)
		{
			SPDatabase.GrantTableValuedParameterAccess(SPConstants.ContentApplicationSqlRole, tvp, session);
		}
	}

	internal void EnsureTimerServiceAccess()
	{
		SPTimerService timerService = base.Farm.TimerService;
		if (!(timerService == null) && !(timerService.ProcessIdentity == null))
		{
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			bool isMachineAccount;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out isMachineAccount);
			GrantAccess(machineRelativeSecurityIdentifier, SPConstants.ContentApplicationSqlRole);
		}
	}

	internal void EnsureApplicationPoolAccess()
	{
		if (!(SPWebService.ContentService != null) || SPWebService.ContentService.ApplicationPools == null)
		{
			return;
		}
		foreach (SPApplicationPool applicationPool in SPWebService.ContentService.ApplicationPools)
		{
			if (applicationPool.CurrentIdentityType == IdentityType.SpecificUser && applicationPool.ManagedAccount != null)
			{
				GrantAccess(applicationPool.ManagedAccount.Sid, SPConstants.ContentApplicationSqlRole);
			}
		}
	}

	internal void AddShellAccessRoleAdminDB(string user)
	{
		try
		{
			AddUserToShellAccessRole(user);
			SyncShellAccessRoleToAdminContent(user);
		}
		catch (Exception)
		{
		}
	}

	public void RemoveObsoletedSiteMapDatabaseRegistrationEntries(List<Guid> farmGuidsToKeep)
	{
		if (farmGuidsToKeep == null || farmGuidsToKeep.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "DELETE FROM [{0}].[dbo].[DatabaseRegistration] WHERE ", new object[1] { Name }));
		for (int i = 0; i < farmGuidsToKeep.Count; i++)
		{
			if (i == farmGuidsToKeep.Count - 1)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "FarmId <> '{0}' ", new object[1] { farmGuidsToKeep[i].ToString() }));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "FarmId <> '{0}' AND ", new object[1] { farmGuidsToKeep[i].ToString() }));
			}
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		ULS.SendTraceTag(6149971u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Try to clean up SiteMap database [{0}] with SQL script [{1}].", Name, stringBuilder.ToString());
		sPSqlCommand.SetQuery(stringBuilder.ToString());
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		ULS.SendTraceTag(6149972u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Successfully executed clean up SQL script on SiteMap database [{0}].", Name);
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", "SiteMap Databse");
		sPBackupRestoreObject.Information.SetParameter("SPDescription", "Dedicated SiteMap Database for Site Lookup Service");
	}
}
