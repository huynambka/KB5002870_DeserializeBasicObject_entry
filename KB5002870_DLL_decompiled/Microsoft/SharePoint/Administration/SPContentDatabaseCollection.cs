using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("4FFCB8E5-7B15-4b81-AC4E-99A2181AD33E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPContentDatabaseCollection : SPBaseCollection
{
	[Persisted]
	private Dictionary<Guid, SPContentDatabase> m_Databases = new Dictionary<Guid, SPContentDatabase>();

	private SPContentDatabase[] m_DatabaseList;

	private static readonly Guid s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheKillSwitch = new Guid("25DF3269-F507-4E7C-9965-62A631DE12FD");

	private static readonly Guid s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheLoggingKillSwitch = new Guid("96318CC9-26E7-440F-8615-C3C1FEF6AEC1");

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Databases.Count;
		}
	}

	public SPContentDatabase this[int i]
	{
		get
		{
			if (m_DatabaseList == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (m_DatabaseList == null)
					{
						SPContentDatabase[] array = new SPContentDatabase[m_Databases.Count];
						m_Databases.Values.CopyTo(array, 0);
						m_DatabaseList = array;
					}
				}
			}
			return RefreshFromCache(m_DatabaseList[i]);
		}
	}

	public SPContentDatabase this[Guid id]
	{
		get
		{
			if (!m_Databases.TryGetValue(id, out var value))
			{
				ULS.SendTraceTag(6956546u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database with Id {0} was not found in database collection. Returning null.", id);
				return null;
			}
			return RefreshFromCache(value);
		}
	}

	internal override bool IsDirty => false;

	public SPContentDatabaseCollection(SPVirtualServer vs)
	{
		m_ContainingObject = vs.WebApplication;
		foreach (SPContentDatabase contentDatabase in vs.WebApplication.ContentDatabases)
		{
			if (contentDatabase != null)
			{
				m_Databases[contentDatabase.Id] = contentDatabase;
			}
		}
	}

	public SPContentDatabaseCollection()
	{
	}

	internal SPContentDatabaseCollection(SPWebApplication app)
	{
		m_ContainingObject = app;
	}

	public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool flushChangeLog)
	{
		return Add(strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, flushChangeLog, changeSyncKnowledge: false);
	}

	public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool flushChangeLog, bool changeSyncKnowledge)
	{
		int num = 2;
		if (flushChangeLog)
		{
			num |= 4;
		}
		if (changeSyncKnowledge)
		{
			num |= 0x10;
		}
		return Add(strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, provision: true, Guid.Empty, num);
	}

	public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status)
	{
		return Add(Guid.Empty, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, provision: true, Guid.Empty, 2);
	}

	internal SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
	{
		return Add(Guid.Empty, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, provision, lockId, addFlags);
	}

	internal SPContentDatabase Add(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
	{
		return Add(newDatabaseId, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, null, warningSiteCount, maximumSiteCount, status, provision, lockId, addFlags);
	}

	internal SPContentDatabase Add(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
	{
		SPFarm farm = m_ContainingObject.ConfigurationDatabase.Farm;
		bool flag = SqlSession.DataSourceLooksLikeAzure(strDatabaseServer);
		if (warningSiteCount < 0 || maximumSiteCount < 0 || maximumSiteCount <= warningSiteCount)
		{
			throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange"));
		}
		if (flag && farm.HasFarmLevelAzureCredentials)
		{
			strDatabaseUsername = farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
			strDatabasePassword = farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password;
		}
		SPDatabaseServiceInstance.ValidateDatabaseServer(strDatabaseServer, strDatabaseUsername, strDatabasePassword, out var bIsSQLAzure);
		SPSqlConnectionString.SplitServerAndInstance(strDatabaseServer, out var server, out var instance);
		string text = strDatabaseName;
		SPServer sPServer = farm.Servers[server];
		if (sPServer == null)
		{
			sPServer = new SPServer(server, farm, Guid.NewGuid(), bIsSQLAzure);
			farm.Servers.Ensure(sPServer);
		}
		else
		{
			sPServer.IsSqlAzure = bIsSQLAzure;
			sPServer.Update();
		}
		SPDatabaseServiceInstance newObj = new SPDatabaseServiceInstance(instance, sPServer, farm.Services.GetValue<SPDatabaseService>());
		newObj = (SPDatabaseServiceInstance)sPServer.ServiceInstances.Ensure(newObj);
		if (strDatabaseUsername != null && strDatabaseUsername.Length > 0 && (newObj.SecureDBCredential.Username != strDatabaseUsername || newObj.SecureDBCredential.Password != strDatabasePassword || newObj.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth))
		{
			if (newObj.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
			{
				newObj.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
			}
			if (!farm.HasFarmLevelAzureCredentials)
			{
				newObj.SecureDBCredential.Username = strDatabaseUsername;
				newObj.SecureDBCredential.Password = strDatabasePassword;
				newObj.SecureDBCredential.Update(ensure: true);
			}
			newObj.Update();
		}
		bool flag2;
		if (string.IsNullOrEmpty(text))
		{
			SqlConnectionStringBuilder suggestedConnectionString = new SqlConnectionStringBuilder();
			suggestedConnectionString.DataSource = strDatabaseServer;
			suggestedConnectionString.InitialCatalog = "WSS_Content";
			if (strDatabaseUsername != null && strDatabaseUsername.Length > 0)
			{
				suggestedConnectionString.IntegratedSecurity = false;
				suggestedConnectionString.UserID = strDatabaseUsername;
				suggestedConnectionString.Password = strDatabasePassword;
			}
			else
			{
				suggestedConnectionString.IntegratedSecurity = true;
			}
			SPDatabase.GenerateRandomName(ref suggestedConnectionString);
			text = suggestedConnectionString.InitialCatalog;
			flag2 = false;
		}
		else
		{
			flag2 = (addFlags & 4) != 0;
		}
		SPContentDatabase sPContentDatabase;
		try
		{
			sPContentDatabase = new SPContentDatabase(newObj, text, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, bIsSQLAzure);
			SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
			if (sPWebApplication.UseLatestDatabaseSchema)
			{
				addFlags |= 0x80;
			}
			sPContentDatabase.AddFlags = addFlags;
			if (newDatabaseId != Guid.Empty)
			{
				if (provision)
				{
					sPContentDatabase.Provision();
				}
				sPContentDatabase.Id = newDatabaseId;
				sPContentDatabase.DatabaseId = sPContentDatabase.Id;
				SPDocumentChangeProcessingJob.FixChangeToken<SPAntivirusScanningChangeJob>(sPContentDatabase);
				SPDocumentChangeProcessingJob.FixChangeToken<SPHighVolumeWriteAntivirusIncJob>(sPContentDatabase);
				if (provision)
				{
					sPContentDatabase.Update();
					provision = false;
				}
			}
			else if (sPContentDatabase.Exists)
			{
				Guid databaseId = sPContentDatabase.DatabaseId;
				if (databaseId != Guid.Empty)
				{
					if (SPFarm.Local.GetObject(databaseId) != null)
					{
						throw new SPException(SPResource.GetString("CannotAttachContentDatabase"));
					}
					sPContentDatabase.Id = sPContentDatabase.DatabaseId;
				}
			}
			if (flag2)
			{
				sPContentDatabase.FlushChangeLog();
			}
			Add(sPContentDatabase, provision, lockId, addFlags);
			if (sPWebApplication != null)
			{
				sPWebApplication.ClearSPSiteCache();
				sPWebApplication.RefreshDMS();
			}
		}
		catch (SqlException ex)
		{
			bool flag3 = false;
			foreach (SqlError error in ex.Errors)
			{
				if (error.Number == 5170)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				throw;
			}
			text = string.Format(CultureInfo.InvariantCulture, "WSS_Content_{0}", new object[1] { Guid.NewGuid() });
			sPContentDatabase = new SPContentDatabase(newObj, text, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, bIsSQLAzure);
			if (newDatabaseId != Guid.Empty)
			{
				if (provision)
				{
					sPContentDatabase.Provision();
				}
				sPContentDatabase.Id = newDatabaseId;
				sPContentDatabase.DatabaseId = sPContentDatabase.Id;
				if (provision)
				{
					sPContentDatabase.Update();
					provision = false;
				}
			}
			else if (sPContentDatabase.Exists)
			{
				Guid databaseId2 = sPContentDatabase.DatabaseId;
				if (databaseId2 != Guid.Empty)
				{
					if (SPFarm.Local.GetObject(databaseId2) != null)
					{
						throw new SPException(SPResource.GetString("CannotAttachContentDatabase"));
					}
					sPContentDatabase.Id = sPContentDatabase.DatabaseId;
				}
			}
			Add(sPContentDatabase, provision, lockId, addFlags);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("DatabaseName", strDatabaseName);
		dictionary.Add("WebApplication", (m_ContainingObject != null) ? m_ContainingObject.DisplayName : "null");
		Dictionary<string, string> details = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Add", sPContentDatabase.DisplayName, details);
		return sPContentDatabase;
	}

	internal SPContentDatabase AddDatabaseObjectOnly(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int warningSiteCount, int maximumSiteCount, bool isSqlAzure, int status, Guid lockId, bool skipWebApplicationUpdate)
	{
		SPFarm farm = m_ContainingObject.ConfigurationDatabase.Farm;
		if (warningSiteCount < 0 || maximumSiteCount < 0 || maximumSiteCount <= warningSiteCount)
		{
			throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange"));
		}
		SPSqlConnectionString.SplitServerAndInstance(strDatabaseServer, out var server, out var instance);
		SPServer sPServer = farm.Servers[server];
		if (sPServer == null)
		{
			sPServer = new SPServer(server, farm, Guid.NewGuid(), isSqlAzure);
			farm.Servers.Ensure(sPServer);
		}
		else
		{
			sPServer.IsSqlAzure = isSqlAzure;
			sPServer.Update();
		}
		SPDatabaseServiceInstance sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instance, sPServer, farm.Services.GetValue<SPDatabaseService>());
		sPDatabaseServiceInstance.EnsurePermissionsOnUpdate = false;
		sPDatabaseServiceInstance = (SPDatabaseServiceInstance)sPServer.ServiceInstances.Ensure(sPDatabaseServiceInstance);
		if (strDatabaseUsername != null && strDatabaseUsername.Length > 0 && (sPDatabaseServiceInstance.SecureDBCredential.Username != strDatabaseUsername || sPDatabaseServiceInstance.SecureDBCredential.Password != strDatabasePassword || sPDatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth))
		{
			sPDatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
			sPDatabaseServiceInstance.SecureDBCredential.Username = strDatabaseUsername;
			sPDatabaseServiceInstance.SecureDBCredential.Password = strDatabasePassword;
			sPDatabaseServiceInstance.SecureDBCredential.Update(ensure: true);
			sPDatabaseServiceInstance.EnsurePermissionsOnUpdate = false;
			sPDatabaseServiceInstance.Update();
		}
		try
		{
			SPContentDatabase sPContentDatabase = new SPContentDatabase(sPDatabaseServiceInstance, strDatabaseName, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, isSqlAzure);
			sPContentDatabase.Id = newDatabaseId;
			AddDatabaseObjectOnly(sPContentDatabase, lockId, skipWebApplicationUpdate);
			return sPContentDatabase;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4322448u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed of creating SPContentDatabase Object with exception: {0}", ex.ToString());
			throw;
		}
	}

	public void Add(SPContentDatabase database)
	{
		Add(database, provision: true, Guid.Empty, 2);
	}

	public void Delete(Guid gDatabaseId)
	{
		if (m_Databases.TryGetValue(gDatabaseId, out var value))
		{
			m_Databases.Remove(gDatabaseId);
			UpdateParent();
			value.Delete();
			m_DatabaseList = null;
			SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
			if (sPWebApplication != null)
			{
				sPWebApplication.ClearSPSiteCache();
			}
		}
	}

	internal void Clear()
	{
		Dictionary<Guid, SPContentDatabase> databases = m_Databases;
		m_Databases = new Dictionary<Guid, SPContentDatabase>();
		UpdateParent();
		foreach (SPContentDatabase value in databases.Values)
		{
			value.Delete();
		}
		m_DatabaseList = null;
	}

	public new IEnumerator<SPContentDatabase> GetEnumerator()
	{
		SPContentDatabase[] list = new SPContentDatabase[m_Databases.Count];
		m_Databases.Values.CopyTo(list, 0);
		try
		{
			SPContentDatabase[] array = list;
			foreach (SPContentDatabase db in array)
			{
				if (db != null)
				{
					yield return RefreshFromCache(db);
				}
			}
		}
		finally
		{
		}
	}

	internal override void Undirty()
	{
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	private SPContentDatabase RefreshFromCache(SPContentDatabase db)
	{
		SPContentDatabase sPContentDatabase = null;
		if (db != null && !SPKillSwitch.IsActivated(s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheKillSwitch, "05/19/2016", "refreshSPContentDatabaseFromCache"))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(19161762u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Refreshing database [{0}] [{1}] from the SPContentDatabaseCollection.", db.Name, db.Id);
			}
			SPConfigurationDatabase sPConfigurationDatabase = db.PersistedStoreProvider as SPConfigurationDatabase;
			if (sPConfigurationDatabase != null)
			{
				sPContentDatabase = (SPContentDatabase)sPConfigurationDatabase.GetObject(db.Id);
			}
			if (!SPKillSwitch.IsActivated(s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheLoggingKillSwitch, "05/25/2016", "refreshSPContentDatabaseFromCacheLogging"))
			{
				if (sPContentDatabase == null)
				{
					ULS.SendTraceTag(19161763u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database [{0}] [{1}] was in the SPContentDatabaseCollection, but could not be loaded from the config cache.", db.Name, db.Id);
				}
				else if (!object.ReferenceEquals(sPContentDatabase, db))
				{
					ULS.SendTraceTag(19161792u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The instance of database [{0}] [{1}] in the SPContentDatabaseCollection is potentially stale compared to the config cache -- local version [{2}] vs. cache version [{3}].", db.Name, db.Id, db.Version, sPContentDatabase.Version);
				}
			}
		}
		if (!(sPContentDatabase != null))
		{
			return db;
		}
		return sPContentDatabase;
	}

	internal void Add(SPContentDatabase database, bool provision, Guid webApplicationLockId, int addFlags)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating Content Database ({0} on {1})", new object[2]
		{
			database.Name,
			database.ServiceInstance.NormalizedDataSource
		})))
		{
			bool flag = false;
			SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
			if (sPWebApplication == null)
			{
				throw new SPException(SPResource.GetString("WebApplicationNotExists"));
			}
			bool flag2 = false;
			bool flag3 = (addFlags & 2) != 0;
			bool flag4;
			try
			{
				flag4 = null != database.WebApplication && sPWebApplication.UseClaimsAuthentication != database.WebApplication.UseClaimsAuthentication;
				if (database.Exists)
				{
					SPDatabase.FarmAccountTakeOwnership(database);
					SPDatabase.WebApplicationTakeOwnership(sPWebApplication, database);
					database.PromoteProperties();
				}
				flag2 = database.Exists && !database.IsEmpty();
				if (flag2)
				{
					database.Invalidate();
					if (!flag3 && database.NeedsUpgrade && database.IsBackwardsCompatible == TriState.False)
					{
						throw new SPUpgradeException(SPResource.GetString("NoContentDatabaseUpgrade"));
					}
					if (flag3 && database.NeedsUpgrade && !database.CanUpgrade && database.IsBackwardsCompatible == TriState.False)
					{
						throw new SPUpgradeException(database.UpgradeDeniedMessage);
					}
					if (database.IsBackwardsCompatible == TriState.NA)
					{
						throw new SPUpgradeException(SPResource.GetString("UnSupportedContentDatabase"));
					}
					string text = Convert.ToString(SPThreadContext.Get("IsWebAppProvision"));
					if (text == null || text != "1")
					{
						SPContentDatabaseExtensionValidator.VerifyDatabaseCompatibility(database);
					}
					if ((addFlags & 0x10) != 0)
					{
						database.LastModifiedTimeForSync = DateTime.Now;
					}
					database.RestoredTime = DateTime.Now;
				}
				if (provision && !flag2)
				{
					if ((addFlags & 0x200) != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("DatabaseDoesNotExistValidationErrorMessage"));
					}
					database.Provision();
				}
				database.Update();
				database.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, sPWebApplication.Id);
				if (flag2)
				{
					if ((addFlags & 0x100) == 0 && (sPWebApplication is SPAdministrationWebApplication || database.NeedsRefreshSiteMapOnAttach(SPFarm.Local.Id, sPWebApplication.Id)))
					{
						database.RestoreSiteMap(sPWebApplication, resyncMode: true);
						database.RestoreExtensionMap();
					}
					database.RemoteBlobStorageSettings.OnAttach();
				}
				database.LogRestoreEvent();
				m_Databases.Add(database.Id, database);
				flag = true;
				m_DatabaseList = null;
				SQM.DpIncrementOne(SQMDP.DATAID_NUMCONTENTDBATTACH);
				SPDatabase.WebApplicationTakeOwnership(sPWebApplication, database);
				UpdateParent();
				if (flag2)
				{
					database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostDatabaseMount(database);
					}, noThrow: true);
				}
				else
				{
					database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostDatabaseCreate(database);
					});
				}
			}
			catch
			{
				try
				{
					database.Delete();
					database.UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, sPWebApplication.Id);
				}
				catch
				{
				}
				if (flag)
				{
					m_Databases.Remove(database.Id);
				}
				m_DatabaseList = null;
				throw;
			}
			if (flag2 && database.NeedsUpgrade && flag3 && database.IsBackwardsCompatible == TriState.False)
			{
				SPContentDatabase sPContentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(database.Id);
				SPLock.ReleaseObjectLock(webApplicationLockId);
				sPContentDatabase.UpgradeContext[typeof(SPWebApplication)] = sPWebApplication;
				sPContentDatabase.Invalidate();
				SPManager instance = SPManager.Instance;
				SPUpgradeOperationFlags sPUpgradeOperationFlags = SPUpgradeOperationFlags.ConsoleOutput;
				if ((addFlags & 1) != 0)
				{
					sPUpgradeOperationFlags |= SPUpgradeOperationFlags.ForceOverride;
				}
				if ((addFlags & 8) == 0)
				{
					sPUpgradeOperationFlags |= SPUpgradeOperationFlags.VisualUpgrade;
				}
				if ((addFlags & 0x20) != 0)
				{
					sPContentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = "true";
				}
				if ((addFlags & 0x40) == 0)
				{
					sPUpgradeOperationFlags |= SPUpgradeOperationFlags.Recursive;
				}
				try
				{
					instance.RunUpgradeSession(sPContentDatabase, sPContentDatabase, sPUpgradeOperationFlags);
				}
				catch
				{
					if (database.NeedsUpgrade)
					{
						try
						{
							database.Delete();
						}
						catch
						{
						}
						m_Databases.Remove(database.Id);
						m_DatabaseList = null;
						throw;
					}
				}
			}
			else
			{
				database.UpdateAlternateAccessMapping(sPWebApplication.AlternateUrls);
			}
			database.CleanupAfterMount("dbo");
			if (flag4)
			{
				string name = WindowsIdentity.GetCurrent().Name;
				NTAccount account = new NTAccount(name);
				database.WebApplication.MigrateUsersToClaims(account, removePermissionsAfter: true);
			}
			SPUserCodeService.OnContentDatabaseAdd(database);
		}
	}

	internal void AddDatabaseObjectOnly(SPContentDatabase database, Guid webApplicationLockId, bool skipWebApplicationUpdate)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating Content Database Object({0} on {1})", new object[2]
		{
			database.Name,
			database.ServiceInstance.NormalizedDataSource
		})))
		{
			bool flag = false;
			SPWebApplication sPWebApplication = m_ContainingObject as SPWebApplication;
			if (sPWebApplication == null)
			{
				throw new SPException(SPResource.GetString("WebApplicationNotExists"));
			}
			bool flag2;
			try
			{
				flag2 = null != database.WebApplication && sPWebApplication.UseClaimsAuthentication != database.WebApplication.UseClaimsAuthentication;
				database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.RemoteBlobStorageSettingsUpdate);
				database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote);
				database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate);
				database.UpdateWithNoObjectCallbackCheck();
				database.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, sPWebApplication.Id);
				m_Databases.Add(database.Id, database);
				flag = true;
				m_DatabaseList = null;
				database.WebApplication = sPWebApplication;
				SQM.DpIncrementOne(SQMDP.DATAID_NUMCONTENTDBATTACH);
				if (!skipWebApplicationUpdate)
				{
					UpdateParent();
				}
			}
			catch
			{
				try
				{
					database.Delete();
					database.UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, sPWebApplication.Id);
				}
				catch
				{
				}
				if (flag)
				{
					m_Databases.Remove(database.Id);
				}
				m_DatabaseList = null;
				throw;
			}
			finally
			{
				SPLock.ReleaseObjectLock(webApplicationLockId);
			}
			if (flag2)
			{
				string name = WindowsIdentity.GetCurrent().Name;
				NTAccount account = new NTAccount(name);
				database.WebApplication.MigrateUsersToClaims(account, removePermissionsAfter: true);
			}
		}
	}

	internal SPContentDatabase FindBestContentDatabaseForSiteCreation(SPSiteCreationParameters siteCreationParameters)
	{
		return FindBestContentDatabaseForSiteCreation(siteCreationParameters, Guid.Empty, null, null);
	}

	internal SPContentDatabase FindBestContentDatabaseForSiteCreation(SPSiteCreationParameters siteCreationParameters, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
	{
		if (siteCreationParameters == null)
		{
			throw new ArgumentNullException("siteCreationParameters");
		}
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		foreach (SPContentDatabase value in m_Databases.Values)
		{
			if (siteCreationParameters.ServiceInstance != null)
			{
				if (object.Equals(value.ServiceInstance.Id, siteCreationParameters.ServiceInstance.Id))
				{
					list.Add(value);
				}
			}
			else
			{
				list.Add(value);
			}
		}
		IEnumerable<SPContentDatabase> enumerable = list;
		SPWebApplication webApplication = siteCreationParameters.WebApplication;
		if (webApplication.WebService.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			SPWebService contentService = SPWebService.ContentService;
			if (null == contentService)
			{
				throw new InvalidOperationException();
			}
			SPSiteCreationProvider siteCreationProvider = contentService.SiteCreationProvider;
			if (siteCreationProvider != null)
			{
				ULS.SendTraceTag(1714649393u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling the site creation provider of type '{0}' to select content databases for site creation.", siteCreationProvider.GetType().FullName);
				enumerable = siteCreationProvider.SelectContentDatabases(siteCreationParameters, enumerable);
				if (enumerable == null)
				{
					ULS.SendTraceTag(1714649394u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The site creation provider returned a null value when selecting content databases.");
					throw new InvalidOperationException();
				}
				ValidateDatabaseSelection(enumerable);
			}
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NonGMSiteCreationProviderLookup))
		{
			if (SPGlobal.IsSPO)
			{
				return FindBestContentDatabaseForSiteCreationInSPO(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
			}
			return FindBestContentDatabaseForSiteCreation(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
		}
		return FindBestContentDatabaseForSiteCreation(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
	}

	private static SPContentDatabase FindBestContentDatabaseForSiteCreation(IEnumerable<SPContentDatabase> contentDatabases, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
	{
		SPContentDatabase sPContentDatabase = null;
		SPContentDatabase sPContentDatabase2 = null;
		int num = 0;
		int num2 = 0;
		bool flag = siteIdToAvoid != Guid.Empty;
		bool flag2 = false;
		foreach (SPContentDatabase contentDatabase in contentDatabases)
		{
			ULS.SendTraceTag(20231776u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "FindBestContentDatabaseForSiteCreation: New Content database [{0}].", contentDatabase.Name);
			if (contentDatabase.Status != SPObjectStatus.Online || (database != null && contentDatabase.Id != database.Id))
			{
				continue;
			}
			if (contentDatabase.IsReadOnly)
			{
				ULS.SendTraceTag(20231777u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreation: IsReadOnly True. Content database [{0}].", contentDatabase.Name);
				continue;
			}
			int num3 = contentDatabase.WarningSiteCount - contentDatabase.CurrentSiteCount;
			int num4 = contentDatabase.MaximumSiteCount - contentDatabase.CurrentSiteCount;
			bool flag3 = false;
			if (flag)
			{
				flag3 = contentDatabase.ContainsSite(siteIdToAvoid);
			}
			if (flag && !flag2)
			{
				flag2 = contentDatabase.IsSiteScheduledForDeletion(siteIdToAvoid);
			}
			bool flag4 = databaseTheSiteWillBeDeletedFrom != null && databaseTheSiteWillBeDeletedFrom.Id == contentDatabase.Id;
			if ((sPContentDatabase == null || num3 > num) && (!flag3 || flag4))
			{
				sPContentDatabase = contentDatabase;
				num = num3;
			}
			if ((sPContentDatabase2 == null || num4 > num2) && (!flag3 || flag4))
			{
				sPContentDatabase2 = contentDatabase;
				num2 = num4;
			}
		}
		if (num <= 0)
		{
			if (num2 <= 0)
			{
				if (flag || sPContentDatabase2 == null)
				{
					if (flag2)
					{
						throw new InvalidOperationException(SPResource.GetString("NoContentDatabaseSiteScheduledForDeletion"));
					}
					throw new InvalidOperationException(SPResource.GetString("NoContentDatabaseForSiteCreation"));
				}
				return sPContentDatabase2;
			}
			return sPContentDatabase2;
		}
		return sPContentDatabase;
	}

	private static SPContentDatabase FindBestContentDatabaseForSiteCreationInSPO(IEnumerable<SPContentDatabase> contentDatabases, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
	{
		bool flag = siteIdToAvoid != Guid.Empty;
		bool flag2 = false;
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		if (database != null)
		{
			foreach (SPContentDatabase contentDatabase in contentDatabases)
			{
				if (contentDatabase.Id == database.Id)
				{
					list.Add(contentDatabase);
					break;
				}
			}
		}
		else
		{
			list.AddRange(contentDatabases);
		}
		SPContentDatabase sPContentDatabase = null;
		Random random = new Random();
		while (list.Count > 0)
		{
			int index = random.Next(list.Count);
			SPContentDatabase sPContentDatabase2 = list[index];
			if (sPContentDatabase2.IsReadOnly)
			{
				ULS.SendTraceTag(20231809u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] is set to read-only. Trying to pick another DB.", sPContentDatabase2.Name);
				list.RemoveAt(index);
				continue;
			}
			bool flag3 = false;
			if (flag)
			{
				flag3 = sPContentDatabase2.ContainsSite(siteIdToAvoid);
			}
			if (flag && !flag2)
			{
				flag2 = sPContentDatabase2.IsSiteScheduledForDeletion(siteIdToAvoid);
			}
			bool flag4 = databaseTheSiteWillBeDeletedFrom != null && databaseTheSiteWillBeDeletedFrom.Id == sPContentDatabase2.Id;
			if (flag3 && !flag4)
			{
				ULS.SendTraceTag(20231810u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] contains the site or web and is not set for deletion. Trying to pick another DB.", sPContentDatabase2.Name);
				list.RemoveAt(index);
				continue;
			}
			int num = sPContentDatabase2.MaximumSiteCount - sPContentDatabase2.CurrentSiteCount;
			if (num <= 0 && sPContentDatabase == null)
			{
				sPContentDatabase = sPContentDatabase2;
				ULS.SendTraceTag(20231811u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] has site count [{1}] which is over max site count [{2}]. Picking this DB as backup if no other DB is suitable.", sPContentDatabase2.Name, sPContentDatabase2.CurrentSiteCount, sPContentDatabase2.MaximumSiteCount);
				list.RemoveAt(index);
				continue;
			}
			ULS.SendTraceTag(20231812u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] is suitable for site placement. It has [{1}] sites which is less th max site count [{2}].", sPContentDatabase2.Name, sPContentDatabase2.CurrentSiteCount, sPContentDatabase2.MaximumSiteCount);
			sPContentDatabase = sPContentDatabase2;
			break;
		}
		return sPContentDatabase;
	}

	private void ValidateDatabaseSelection(IEnumerable<SPContentDatabase> selectedDatabases)
	{
		if (selectedDatabases == null)
		{
			throw new ArgumentNullException("selectedDatabases");
		}
		foreach (SPContentDatabase selectedDatabase in selectedDatabases)
		{
			if (!m_Databases.ContainsValue(selectedDatabase))
			{
				ULS.SendTraceTag(1714649395u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The database '{0}' returned by the site creation provider cannot be used for site creation in this web application.", selectedDatabase.ToString());
				throw new InvalidOperationException();
			}
		}
	}

	internal IList<Guid> CheckIntegrity(bool repair)
	{
		ULS.SendTraceTag(590402068u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "CheckIntegrity: called with [Repair={0}].", repair);
		List<Guid> list = new List<Guid>();
		bool flag = false;
		SPConfigurationDatabase sPConfigurationDatabaseOrThrow = SPDatabase.GetSPConfigurationDatabaseOrThrow();
		Guid[] array = new Guid[m_Databases.Keys.Count];
		m_Databases.Keys.CopyTo(array, 0);
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			if (!m_Databases.ContainsKey(guid) || !(m_Databases[guid] == null))
			{
				continue;
			}
			list.Add(guid);
			ULS.SendTraceTag(590402067u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "CheckIntegrity: SPContentDatabaseCollection[{0}] is corrupted with a null SPContentDatabase value.", guid);
			SPContentDatabase sPContentDatabase = sPConfigurationDatabaseOrThrow.GetObject(guid, checkInMemoryCache: false, checkFileSystemCache: false, checkDatabase: true) as SPContentDatabase;
			if (sPContentDatabase != null)
			{
				ULS.SendTraceTag(590402066u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase [Id={0}; Name={1}] exists in ConfigDB.", sPContentDatabase.Id, sPContentDatabase.Name);
			}
			if (repair)
			{
				flag = true;
				if (sPContentDatabase != null)
				{
					m_Databases[guid] = sPContentDatabase;
					ULS.SendTraceTag(590402065u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase [Id={0}; Name={1}] will replace the current null value.", sPContentDatabase.Id, sPContentDatabase.Name);
				}
				else
				{
					bool flag2 = m_Databases.Remove(guid);
					ULS.SendTraceTag(590402064u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase does not exist. Removing Id=[{0}] from the collection. Result=[{1}]", guid, flag2);
				}
			}
		}
		if (flag)
		{
			UpdateParent();
			m_DatabaseList = null;
		}
		return list;
	}
}
