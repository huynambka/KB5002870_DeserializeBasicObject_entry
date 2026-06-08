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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200081A RID: 2074
	[Guid("4FFCB8E5-7B15-4b81-AC4E-99A2181AD33E")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPContentDatabaseCollection : SPBaseCollection
	{
		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x06005530 RID: 21808 RVA: 0x002928E6 File Offset: 0x00290AE6
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Databases.Count;
			}
		}

		// Token: 0x170017DF RID: 6111
		public SPContentDatabase this[int i]
		{
			get
			{
				if (this.m_DatabaseList == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (this.m_DatabaseList == null)
						{
							SPContentDatabase[] array = new SPContentDatabase[this.m_Databases.Count];
							this.m_Databases.Values.CopyTo(array, 0);
							this.m_DatabaseList = array;
						}
					}
				}
				return this.RefreshFromCache(this.m_DatabaseList[i]);
			}
		}

		// Token: 0x170017E0 RID: 6112
		public SPContentDatabase this[Guid id]
		{
			get
			{
				SPContentDatabase spcontentDatabase;
				if (!this.m_Databases.TryGetValue(id, out spcontentDatabase))
				{
					ULS.SendTraceTag(6956546U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database with Id {0} was not found in database collection. Returning null.", new object[] { id });
					return null;
				}
				return this.RefreshFromCache(spcontentDatabase);
			}
		}

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x06005533 RID: 21811 RVA: 0x002929B9 File Offset: 0x00290BB9
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005534 RID: 21812 RVA: 0x002929BC File Offset: 0x00290BBC
		public SPContentDatabaseCollection(SPVirtualServer vs)
		{
			this.m_ContainingObject = vs.WebApplication;
			foreach (SPContentDatabase spcontentDatabase in vs.WebApplication.ContentDatabases)
			{
				if (spcontentDatabase != null)
				{
					this.m_Databases[spcontentDatabase.Id] = spcontentDatabase;
				}
			}
		}

		// Token: 0x06005535 RID: 21813 RVA: 0x00292A40 File Offset: 0x00290C40
		public SPContentDatabaseCollection()
		{
		}

		// Token: 0x06005536 RID: 21814 RVA: 0x00292A53 File Offset: 0x00290C53
		internal SPContentDatabaseCollection(SPWebApplication app)
		{
			this.m_ContainingObject = app;
		}

		// Token: 0x06005537 RID: 21815 RVA: 0x00292A70 File Offset: 0x00290C70
		public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool flushChangeLog)
		{
			return this.Add(strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, flushChangeLog, false);
		}

		// Token: 0x06005538 RID: 21816 RVA: 0x00292A94 File Offset: 0x00290C94
		public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool flushChangeLog, bool changeSyncKnowledge)
		{
			int num = 2;
			if (flushChangeLog)
			{
				num |= 4;
			}
			if (changeSyncKnowledge)
			{
				num |= 16;
			}
			return this.Add(strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, true, Guid.Empty, num);
		}

		// Token: 0x06005539 RID: 21817 RVA: 0x00292ACC File Offset: 0x00290CCC
		public SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status)
		{
			return this.Add(Guid.Empty, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, true, Guid.Empty, 2);
		}

		// Token: 0x0600553A RID: 21818 RVA: 0x00292AF8 File Offset: 0x00290CF8
		internal SPContentDatabase Add(string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
		{
			return this.Add(Guid.Empty, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, warningSiteCount, maximumSiteCount, status, provision, lockId, addFlags);
		}

		// Token: 0x0600553B RID: 21819 RVA: 0x00292B24 File Offset: 0x00290D24
		internal SPContentDatabase Add(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
		{
			return this.Add(newDatabaseId, strDatabaseServer, strDatabaseName, strDatabaseUsername, strDatabasePassword, null, warningSiteCount, maximumSiteCount, status, provision, lockId, addFlags);
		}

		// Token: 0x0600553C RID: 21820 RVA: 0x00292B4C File Offset: 0x00290D4C
		internal SPContentDatabase Add(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int warningSiteCount, int maximumSiteCount, int status, bool provision, Guid lockId, int addFlags)
		{
			SPFarm farm = this.m_ContainingObject.ConfigurationDatabase.Farm;
			bool flag = SqlSession.DataSourceLooksLikeAzure(strDatabaseServer);
			if (warningSiteCount < 0 || maximumSiteCount < 0 || maximumSiteCount <= warningSiteCount)
			{
				throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange", new object[0]));
			}
			if (flag && farm.HasFarmLevelAzureCredentials)
			{
				strDatabaseUsername = farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
				strDatabasePassword = farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password;
			}
			bool flag2;
			SPDatabaseServiceInstance.ValidateDatabaseServer(strDatabaseServer, strDatabaseUsername, strDatabasePassword, out flag2);
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(strDatabaseServer, out text, out text2);
			string text3 = strDatabaseName;
			SPServer spserver = farm.Servers[text];
			if (spserver == null)
			{
				spserver = new SPServer(text, farm, Guid.NewGuid(), flag2);
				farm.Servers.Ensure(spserver);
			}
			else
			{
				spserver.IsSqlAzure = flag2;
				spserver.Update();
			}
			SPDatabaseServiceInstance spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, farm.Services.GetValue<SPDatabaseService>());
			spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
			if (strDatabaseUsername != null && strDatabaseUsername.Length > 0 && (spdatabaseServiceInstance.SecureDBCredential.Username != strDatabaseUsername || spdatabaseServiceInstance.SecureDBCredential.Password != strDatabasePassword || spdatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth))
			{
				if (spdatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
				{
					spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
				}
				if (!farm.HasFarmLevelAzureCredentials)
				{
					spdatabaseServiceInstance.SecureDBCredential.Username = strDatabaseUsername;
					spdatabaseServiceInstance.SecureDBCredential.Password = strDatabasePassword;
					spdatabaseServiceInstance.SecureDBCredential.Update(true);
				}
				spdatabaseServiceInstance.Update();
			}
			bool flag3;
			if (string.IsNullOrEmpty(text3))
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
				sqlConnectionStringBuilder.DataSource = strDatabaseServer;
				sqlConnectionStringBuilder.InitialCatalog = "WSS_Content";
				if (strDatabaseUsername != null && strDatabaseUsername.Length > 0)
				{
					sqlConnectionStringBuilder.IntegratedSecurity = false;
					sqlConnectionStringBuilder.UserID = strDatabaseUsername;
					sqlConnectionStringBuilder.Password = strDatabasePassword;
				}
				else
				{
					sqlConnectionStringBuilder.IntegratedSecurity = true;
				}
				SPDatabase.GenerateRandomName(ref sqlConnectionStringBuilder);
				text3 = sqlConnectionStringBuilder.InitialCatalog;
				flag3 = false;
			}
			else
			{
				flag3 = (addFlags & 4) != 0;
			}
			SPContentDatabase spcontentDatabase;
			try
			{
				spcontentDatabase = new SPContentDatabase(spdatabaseServiceInstance, text3, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, flag2);
				SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
				if (spwebApplication.UseLatestDatabaseSchema)
				{
					addFlags |= 128;
				}
				spcontentDatabase.AddFlags = addFlags;
				if (newDatabaseId != Guid.Empty)
				{
					if (provision)
					{
						spcontentDatabase.Provision();
					}
					spcontentDatabase.Id = newDatabaseId;
					spcontentDatabase.DatabaseId = spcontentDatabase.Id;
					SPDocumentChangeProcessingJob.FixChangeToken<SPAntivirusScanningChangeJob>(spcontentDatabase);
					SPDocumentChangeProcessingJob.FixChangeToken<SPHighVolumeWriteAntivirusIncJob>(spcontentDatabase);
					if (provision)
					{
						spcontentDatabase.Update();
						provision = false;
					}
				}
				else if (spcontentDatabase.Exists)
				{
					Guid databaseId = spcontentDatabase.DatabaseId;
					if (databaseId != Guid.Empty)
					{
						if (SPFarm.Local.GetObject(databaseId) != null)
						{
							throw new SPException(SPResource.GetString("CannotAttachContentDatabase", new object[0]));
						}
						spcontentDatabase.Id = spcontentDatabase.DatabaseId;
					}
				}
				if (flag3)
				{
					spcontentDatabase.FlushChangeLog();
				}
				this.Add(spcontentDatabase, provision, lockId, addFlags);
				if (spwebApplication != null)
				{
					spwebApplication.ClearSPSiteCache();
					spwebApplication.RefreshDMS();
				}
			}
			catch (SqlException ex)
			{
				bool flag4 = false;
				foreach (object obj in ex.Errors)
				{
					SqlError sqlError = (SqlError)obj;
					if (sqlError.Number == 5170)
					{
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					throw;
				}
				text3 = string.Format(CultureInfo.InvariantCulture, "WSS_Content_{0}", new object[] { Guid.NewGuid() });
				spcontentDatabase = new SPContentDatabase(spdatabaseServiceInstance, text3, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, flag2);
				if (newDatabaseId != Guid.Empty)
				{
					if (provision)
					{
						spcontentDatabase.Provision();
					}
					spcontentDatabase.Id = newDatabaseId;
					spcontentDatabase.DatabaseId = spcontentDatabase.Id;
					if (provision)
					{
						spcontentDatabase.Update();
						provision = false;
					}
				}
				else if (spcontentDatabase.Exists)
				{
					Guid databaseId2 = spcontentDatabase.DatabaseId;
					if (databaseId2 != Guid.Empty)
					{
						if (SPFarm.Local.GetObject(databaseId2) != null)
						{
							throw new SPException(SPResource.GetString("CannotAttachContentDatabase", new object[0]));
						}
						spcontentDatabase.Id = spcontentDatabase.DatabaseId;
					}
				}
				this.Add(spcontentDatabase, provision, lockId, addFlags);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "DatabaseName", strDatabaseName },
				{
					"WebApplication",
					(this.m_ContainingObject != null) ? this.m_ContainingObject.DisplayName : "null"
				}
			};
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Add", spcontentDatabase.DisplayName, dictionary);
			return spcontentDatabase;
		}

		// Token: 0x0600553D RID: 21821 RVA: 0x00293048 File Offset: 0x00291248
		internal SPContentDatabase AddDatabaseObjectOnly(Guid newDatabaseId, string strDatabaseServer, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int warningSiteCount, int maximumSiteCount, bool isSqlAzure, int status, Guid lockId, bool skipWebApplicationUpdate)
		{
			SPFarm farm = this.m_ContainingObject.ConfigurationDatabase.Farm;
			if (warningSiteCount < 0 || maximumSiteCount < 0 || maximumSiteCount <= warningSiteCount)
			{
				throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange", new object[0]));
			}
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(strDatabaseServer, out text, out text2);
			SPServer spserver = farm.Servers[text];
			if (spserver == null)
			{
				spserver = new SPServer(text, farm, Guid.NewGuid(), isSqlAzure);
				farm.Servers.Ensure(spserver);
			}
			else
			{
				spserver.IsSqlAzure = isSqlAzure;
				spserver.Update();
			}
			SPDatabaseServiceInstance spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, farm.Services.GetValue<SPDatabaseService>());
			spdatabaseServiceInstance.EnsurePermissionsOnUpdate = false;
			spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
			if (strDatabaseUsername != null && strDatabaseUsername.Length > 0 && (spdatabaseServiceInstance.SecureDBCredential.Username != strDatabaseUsername || spdatabaseServiceInstance.SecureDBCredential.Password != strDatabasePassword || spdatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth))
			{
				spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
				spdatabaseServiceInstance.SecureDBCredential.Username = strDatabaseUsername;
				spdatabaseServiceInstance.SecureDBCredential.Password = strDatabasePassword;
				spdatabaseServiceInstance.SecureDBCredential.Update(true);
				spdatabaseServiceInstance.EnsurePermissionsOnUpdate = false;
				spdatabaseServiceInstance.Update();
			}
			SPContentDatabase spcontentDatabase;
			try
			{
				spcontentDatabase = new SPContentDatabase(spdatabaseServiceInstance, strDatabaseName, strDatabaseUsername, strDatabasePassword, strDatabaseFailOverServer, warningSiteCount, maximumSiteCount, (SPObjectStatus)status, isSqlAzure);
				spcontentDatabase.Id = newDatabaseId;
				this.AddDatabaseObjectOnly(spcontentDatabase, lockId, skipWebApplicationUpdate);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(4322448U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed of creating SPContentDatabase Object with exception: {0}", new object[] { ex.ToString() });
				throw;
			}
			return spcontentDatabase;
		}

		// Token: 0x0600553E RID: 21822 RVA: 0x00293204 File Offset: 0x00291404
		public void Add(SPContentDatabase database)
		{
			this.Add(database, true, Guid.Empty, 2);
		}

		// Token: 0x0600553F RID: 21823 RVA: 0x00293214 File Offset: 0x00291414
		public void Delete(Guid gDatabaseId)
		{
			SPContentDatabase spcontentDatabase;
			if (this.m_Databases.TryGetValue(gDatabaseId, out spcontentDatabase))
			{
				this.m_Databases.Remove(gDatabaseId);
				this.UpdateParent();
				spcontentDatabase.Delete();
				this.m_DatabaseList = null;
				SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
				if (spwebApplication != null)
				{
					spwebApplication.ClearSPSiteCache();
				}
			}
		}

		// Token: 0x06005540 RID: 21824 RVA: 0x0029326C File Offset: 0x0029146C
		internal void Clear()
		{
			Dictionary<Guid, SPContentDatabase> databases = this.m_Databases;
			this.m_Databases = new Dictionary<Guid, SPContentDatabase>();
			this.UpdateParent();
			foreach (SPContentDatabase spcontentDatabase in databases.Values)
			{
				spcontentDatabase.Delete();
			}
			this.m_DatabaseList = null;
		}

		// Token: 0x06005541 RID: 21825 RVA: 0x0029344C File Offset: 0x0029164C
		public new IEnumerator<SPContentDatabase> GetEnumerator()
		{
			SPContentDatabase[] list = new SPContentDatabase[this.m_Databases.Count];
			this.m_Databases.Values.CopyTo(list, 0);
			foreach (SPContentDatabase db in list)
			{
				if (db != null)
				{
					yield return this.RefreshFromCache(db);
				}
			}
			yield break;
		}

		// Token: 0x06005542 RID: 21826 RVA: 0x00293468 File Offset: 0x00291668
		internal override void Undirty()
		{
		}

		// Token: 0x06005543 RID: 21827 RVA: 0x0029346A File Offset: 0x0029166A
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x06005544 RID: 21828 RVA: 0x00293474 File Offset: 0x00291674
		private SPContentDatabase RefreshFromCache(SPContentDatabase db)
		{
			SPContentDatabase spcontentDatabase = null;
			if (db != null && !SPKillSwitch.IsActivated(SPContentDatabaseCollection.s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheKillSwitch, "05/19/2016", "refreshSPContentDatabaseFromCache"))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(19161762U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Refreshing database [{0}] [{1}] from the SPContentDatabaseCollection.", new object[] { db.Name, db.Id });
				}
				SPConfigurationDatabase spconfigurationDatabase = db.PersistedStoreProvider as SPConfigurationDatabase;
				if (spconfigurationDatabase != null)
				{
					spcontentDatabase = (SPContentDatabase)spconfigurationDatabase.GetObject(db.Id);
				}
				if (!SPKillSwitch.IsActivated(SPContentDatabaseCollection.s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheLoggingKillSwitch, "05/25/2016", "refreshSPContentDatabaseFromCacheLogging"))
				{
					if (spcontentDatabase == null)
					{
						ULS.SendTraceTag(19161763U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database [{0}] [{1}] was in the SPContentDatabaseCollection, but could not be loaded from the config cache.", new object[] { db.Name, db.Id });
					}
					else if (!object.ReferenceEquals(spcontentDatabase, db))
					{
						ULS.SendTraceTag(19161792U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The instance of database [{0}] [{1}] in the SPContentDatabaseCollection is potentially stale compared to the config cache -- local version [{2}] vs. cache version [{3}].", new object[] { db.Name, db.Id, db.Version, spcontentDatabase.Version });
					}
				}
			}
			if (!(spcontentDatabase != null))
			{
				return db;
			}
			return spcontentDatabase;
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x00293604 File Offset: 0x00291804
		internal void Add(SPContentDatabase database, bool provision, Guid webApplicationLockId, int addFlags)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating Content Database ({0} on {1})", new object[]
			{
				database.Name,
				database.ServiceInstance.NormalizedDataSource
			})))
			{
				bool flag = false;
				SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
				if (spwebApplication == null)
				{
					throw new SPException(SPResource.GetString("WebApplicationNotExists", new object[0]));
				}
				bool flag2 = false;
				bool flag3 = (addFlags & 2) != 0;
				bool flag4;
				try
				{
					flag4 = null != database.WebApplication && spwebApplication.UseClaimsAuthentication != database.WebApplication.UseClaimsAuthentication;
					if (database.Exists)
					{
						SPDatabase.FarmAccountTakeOwnership(database);
						SPDatabase.WebApplicationTakeOwnership(spwebApplication, database);
						database.PromoteProperties();
					}
					flag2 = database.Exists && !database.IsEmpty();
					if (flag2)
					{
						database.Invalidate();
						if (!flag3 && database.NeedsUpgrade && database.IsBackwardsCompatible == TriState.False)
						{
							throw new SPUpgradeException(SPResource.GetString("NoContentDatabaseUpgrade", new object[0]));
						}
						if (flag3 && database.NeedsUpgrade && !database.CanUpgrade && database.IsBackwardsCompatible == TriState.False)
						{
							throw new SPUpgradeException(database.UpgradeDeniedMessage);
						}
						if (database.IsBackwardsCompatible == TriState.NA)
						{
							throw new SPUpgradeException(SPResource.GetString("UnSupportedContentDatabase", new object[0]));
						}
						string text = Convert.ToString(SPThreadContext.Get("IsWebAppProvision"));
						if (text == null || text != "1")
						{
							SPContentDatabaseExtensionValidator.VerifyDatabaseCompatibility(database);
						}
						if ((addFlags & 16) != 0)
						{
							database.LastModifiedTimeForSync = DateTime.Now;
						}
						database.RestoredTime = DateTime.Now;
					}
					if (provision && !flag2)
					{
						if ((addFlags & 512) != 0)
						{
							throw new InvalidOperationException(SPResource.GetString("DatabaseDoesNotExistValidationErrorMessage", new object[0]));
						}
						database.Provision();
					}
					database.Update();
					database.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, spwebApplication.Id);
					if (flag2)
					{
						if ((addFlags & 256) == 0 && (spwebApplication is SPAdministrationWebApplication || database.NeedsRefreshSiteMapOnAttach(SPFarm.Local.Id, spwebApplication.Id)))
						{
							database.RestoreSiteMap(spwebApplication, true);
							database.RestoreExtensionMap();
						}
						database.RemoteBlobStorageSettings.OnAttach();
					}
					database.LogRestoreEvent();
					this.m_Databases.Add(database.Id, database);
					flag = true;
					this.m_DatabaseList = null;
					SQM.DpIncrementOne(SQMDP.DATAID_NUMCONTENTDBATTACH);
					SPDatabase.WebApplicationTakeOwnership(spwebApplication, database);
					this.UpdateParent();
					if (flag2)
					{
						database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
						{
							extension.PostDatabaseMount(database);
						}, true);
					}
					else
					{
						database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
						{
							extension.PostDatabaseCreate(database);
						}, false);
					}
				}
				catch
				{
					try
					{
						database.Delete();
						database.UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, spwebApplication.Id);
					}
					catch
					{
					}
					if (flag)
					{
						this.m_Databases.Remove(database.Id);
					}
					this.m_DatabaseList = null;
					throw;
				}
				if (flag2 && database.NeedsUpgrade && flag3 && database.IsBackwardsCompatible == TriState.False)
				{
					SPContentDatabase spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(database.Id);
					SPLock.ReleaseObjectLock(webApplicationLockId);
					spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] = spwebApplication;
					spcontentDatabase.Invalidate();
					SPManager instance = SPManager.Instance;
					SPUpgradeOperationFlags spupgradeOperationFlags = SPUpgradeOperationFlags.ConsoleOutput;
					if ((addFlags & 1) != 0)
					{
						spupgradeOperationFlags |= SPUpgradeOperationFlags.ForceOverride;
					}
					if ((addFlags & 8) == 0)
					{
						spupgradeOperationFlags |= SPUpgradeOperationFlags.VisualUpgrade;
					}
					if ((addFlags & 32) != 0)
					{
						spcontentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = "true";
					}
					if ((addFlags & 64) == 0)
					{
						spupgradeOperationFlags |= SPUpgradeOperationFlags.Recursive;
					}
					try
					{
						instance.RunUpgradeSession(spcontentDatabase, spcontentDatabase, spupgradeOperationFlags);
						goto IL_04F2;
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
							this.m_Databases.Remove(database.Id);
							this.m_DatabaseList = null;
							throw;
						}
						goto IL_04F2;
					}
				}
				database.UpdateAlternateAccessMapping(spwebApplication.AlternateUrls);
				IL_04F2:
				database.CleanupAfterMount("dbo");
				if (flag4)
				{
					string name = WindowsIdentity.GetCurrent().Name;
					NTAccount ntaccount = new NTAccount(name);
					database.WebApplication.MigrateUsersToClaims(ntaccount, true);
				}
				SPUserCodeService.OnContentDatabaseAdd(database);
			}
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x00293BD8 File Offset: 0x00291DD8
		internal void AddDatabaseObjectOnly(SPContentDatabase database, Guid webApplicationLockId, bool skipWebApplicationUpdate)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating Content Database Object({0} on {1})", new object[]
			{
				database.Name,
				database.ServiceInstance.NormalizedDataSource
			})))
			{
				bool flag = false;
				SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
				if (spwebApplication == null)
				{
					throw new SPException(SPResource.GetString("WebApplicationNotExists", new object[0]));
				}
				bool flag2;
				try
				{
					flag2 = null != database.WebApplication && spwebApplication.UseClaimsAuthentication != database.WebApplication.UseClaimsAuthentication;
					database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.RemoteBlobStorageSettingsUpdate);
					database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote);
					database.SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.ContentDatabaseObjectGeneralUpdate);
					database.UpdateWithNoObjectCallbackCheck();
					database.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, spwebApplication.Id);
					this.m_Databases.Add(database.Id, database);
					flag = true;
					this.m_DatabaseList = null;
					database.WebApplication = spwebApplication;
					SQM.DpIncrementOne(SQMDP.DATAID_NUMCONTENTDBATTACH);
					if (!skipWebApplicationUpdate)
					{
						this.UpdateParent();
					}
				}
				catch
				{
					try
					{
						database.Delete();
						database.UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, spwebApplication.Id);
					}
					catch
					{
					}
					if (flag)
					{
						this.m_Databases.Remove(database.Id);
					}
					this.m_DatabaseList = null;
					throw;
				}
				finally
				{
					SPLock.ReleaseObjectLock(webApplicationLockId);
				}
				if (flag2)
				{
					string name = WindowsIdentity.GetCurrent().Name;
					NTAccount ntaccount = new NTAccount(name);
					database.WebApplication.MigrateUsersToClaims(ntaccount, true);
				}
			}
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x00293DBC File Offset: 0x00291FBC
		internal SPContentDatabase FindBestContentDatabaseForSiteCreation(SPSiteCreationParameters siteCreationParameters)
		{
			return this.FindBestContentDatabaseForSiteCreation(siteCreationParameters, Guid.Empty, null, null);
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x00293DCC File Offset: 0x00291FCC
		internal SPContentDatabase FindBestContentDatabaseForSiteCreation(SPSiteCreationParameters siteCreationParameters, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
		{
			if (siteCreationParameters == null)
			{
				throw new ArgumentNullException("siteCreationParameters");
			}
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			foreach (SPContentDatabase spcontentDatabase in this.m_Databases.Values)
			{
				if (siteCreationParameters.ServiceInstance != null)
				{
					if (object.Equals(spcontentDatabase.ServiceInstance.Id, siteCreationParameters.ServiceInstance.Id))
					{
						list.Add(spcontentDatabase);
					}
				}
				else
				{
					list.Add(spcontentDatabase);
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
					ULS.SendTraceTag(1714649393U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling the site creation provider of type '{0}' to select content databases for site creation.", new object[] { siteCreationProvider.GetType().FullName });
					enumerable = siteCreationProvider.SelectContentDatabases(siteCreationParameters, enumerable);
					if (enumerable == null)
					{
						ULS.SendTraceTag(1714649394U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The site creation provider returned a null value when selecting content databases.");
						throw new InvalidOperationException();
					}
					this.ValidateDatabaseSelection(enumerable);
				}
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NonGMSiteCreationProviderLookup))
			{
				return SPContentDatabaseCollection.FindBestContentDatabaseForSiteCreation(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
			}
			if (SPGlobal.IsSPO)
			{
				return SPContentDatabaseCollection.FindBestContentDatabaseForSiteCreationInSPO(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
			}
			return SPContentDatabaseCollection.FindBestContentDatabaseForSiteCreation(enumerable, siteIdToAvoid, database, databaseTheSiteWillBeDeletedFrom);
		}

		// Token: 0x06005549 RID: 21833 RVA: 0x00293F54 File Offset: 0x00292154
		private static SPContentDatabase FindBestContentDatabaseForSiteCreation(IEnumerable<SPContentDatabase> contentDatabases, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
		{
			SPContentDatabase spcontentDatabase = null;
			SPContentDatabase spcontentDatabase2 = null;
			int num = 0;
			int num2 = 0;
			bool flag = siteIdToAvoid != Guid.Empty;
			bool flag2 = false;
			foreach (SPContentDatabase spcontentDatabase3 in contentDatabases)
			{
				ULS.SendTraceTag(20231776U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "FindBestContentDatabaseForSiteCreation: New Content database [{0}].", new object[] { spcontentDatabase3.Name });
				if (spcontentDatabase3.Status == SPObjectStatus.Online && (!(database != null) || !(spcontentDatabase3.Id != database.Id)))
				{
					if (spcontentDatabase3.IsReadOnly)
					{
						ULS.SendTraceTag(20231777U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreation: IsReadOnly True. Content database [{0}].", new object[] { spcontentDatabase3.Name });
					}
					else
					{
						int num3 = spcontentDatabase3.WarningSiteCount - spcontentDatabase3.CurrentSiteCount;
						int num4 = spcontentDatabase3.MaximumSiteCount - spcontentDatabase3.CurrentSiteCount;
						bool flag3 = false;
						if (flag)
						{
							flag3 = spcontentDatabase3.ContainsSite(siteIdToAvoid);
						}
						if (flag && !flag2)
						{
							flag2 = spcontentDatabase3.IsSiteScheduledForDeletion(siteIdToAvoid);
						}
						bool flag4 = databaseTheSiteWillBeDeletedFrom != null && databaseTheSiteWillBeDeletedFrom.Id == spcontentDatabase3.Id;
						if ((spcontentDatabase == null || num3 > num) && (!flag3 || flag4))
						{
							spcontentDatabase = spcontentDatabase3;
							num = num3;
						}
						if ((spcontentDatabase2 == null || num4 > num2) && (!flag3 || flag4))
						{
							spcontentDatabase2 = spcontentDatabase3;
							num2 = num4;
						}
					}
				}
			}
			if (num > 0)
			{
				return spcontentDatabase;
			}
			if (num2 > 0)
			{
				return spcontentDatabase2;
			}
			if (!flag && !(spcontentDatabase2 == null))
			{
				return spcontentDatabase2;
			}
			if (flag2)
			{
				throw new InvalidOperationException(SPResource.GetString("NoContentDatabaseSiteScheduledForDeletion", new object[0]));
			}
			throw new InvalidOperationException(SPResource.GetString("NoContentDatabaseForSiteCreation", new object[0]));
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x0029413C File Offset: 0x0029233C
		private static SPContentDatabase FindBestContentDatabaseForSiteCreationInSPO(IEnumerable<SPContentDatabase> contentDatabases, Guid siteIdToAvoid, SPContentDatabase database, SPContentDatabase databaseTheSiteWillBeDeletedFrom)
		{
			bool flag = siteIdToAvoid != Guid.Empty;
			bool flag2 = false;
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			if (database != null)
			{
				using (IEnumerator<SPContentDatabase> enumerator = contentDatabases.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPContentDatabase spcontentDatabase = enumerator.Current;
						if (spcontentDatabase.Id == database.Id)
						{
							list.Add(spcontentDatabase);
							break;
						}
					}
					goto IL_0069;
				}
			}
			list.AddRange(contentDatabases);
			IL_0069:
			SPContentDatabase spcontentDatabase2 = null;
			Random random = new Random();
			while (list.Count > 0)
			{
				int num = random.Next(list.Count);
				SPContentDatabase spcontentDatabase3 = list[num];
				if (spcontentDatabase3.IsReadOnly)
				{
					ULS.SendTraceTag(20231809U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] is set to read-only. Trying to pick another DB.", new object[] { spcontentDatabase3.Name });
					list.RemoveAt(num);
				}
				else
				{
					bool flag3 = false;
					if (flag)
					{
						flag3 = spcontentDatabase3.ContainsSite(siteIdToAvoid);
					}
					if (flag && !flag2)
					{
						flag2 = spcontentDatabase3.IsSiteScheduledForDeletion(siteIdToAvoid);
					}
					bool flag4 = databaseTheSiteWillBeDeletedFrom != null && databaseTheSiteWillBeDeletedFrom.Id == spcontentDatabase3.Id;
					if (flag3 && !flag4)
					{
						ULS.SendTraceTag(20231810U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] contains the site or web and is not set for deletion. Trying to pick another DB.", new object[] { spcontentDatabase3.Name });
						list.RemoveAt(num);
					}
					else
					{
						int num2 = spcontentDatabase3.MaximumSiteCount - spcontentDatabase3.CurrentSiteCount;
						if (num2 > 0 || !(spcontentDatabase2 == null))
						{
							ULS.SendTraceTag(20231812U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] is suitable for site placement. It has [{1}] sites which is less th max site count [{2}].", new object[] { spcontentDatabase3.Name, spcontentDatabase3.CurrentSiteCount, spcontentDatabase3.MaximumSiteCount });
							spcontentDatabase2 = spcontentDatabase3;
							break;
						}
						spcontentDatabase2 = spcontentDatabase3;
						ULS.SendTraceTag(20231811U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "FindBestContentDatabaseForSiteCreationInSPO: Content database [{0}] has site count [{1}] which is over max site count [{2}]. Picking this DB as backup if no other DB is suitable.", new object[] { spcontentDatabase3.Name, spcontentDatabase3.CurrentSiteCount, spcontentDatabase3.MaximumSiteCount });
						list.RemoveAt(num);
					}
				}
			}
			return spcontentDatabase2;
		}

		// Token: 0x0600554B RID: 21835 RVA: 0x00294384 File Offset: 0x00292584
		private void ValidateDatabaseSelection(IEnumerable<SPContentDatabase> selectedDatabases)
		{
			if (selectedDatabases == null)
			{
				throw new ArgumentNullException("selectedDatabases");
			}
			foreach (SPContentDatabase spcontentDatabase in selectedDatabases)
			{
				if (!this.m_Databases.ContainsValue(spcontentDatabase))
				{
					ULS.SendTraceTag(1714649395U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The database '{0}' returned by the site creation provider cannot be used for site creation in this web application.", new object[] { spcontentDatabase.ToString() });
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x00294410 File Offset: 0x00292610
		internal IList<Guid> CheckIntegrity(bool repair)
		{
			ULS.SendTraceTag(590402068U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "CheckIntegrity: called with [Repair={0}].", new object[] { repair });
			List<Guid> list = new List<Guid>();
			bool flag = false;
			SPConfigurationDatabase spconfigurationDatabaseOrThrow = SPDatabase.GetSPConfigurationDatabaseOrThrow();
			Guid[] array = new Guid[this.m_Databases.Keys.Count];
			this.m_Databases.Keys.CopyTo(array, 0);
			foreach (Guid guid in array)
			{
				if (this.m_Databases.ContainsKey(guid) && this.m_Databases[guid] == null)
				{
					list.Add(guid);
					ULS.SendTraceTag(590402067U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "CheckIntegrity: SPContentDatabaseCollection[{0}] is corrupted with a null SPContentDatabase value.", new object[] { guid });
					SPContentDatabase spcontentDatabase = spconfigurationDatabaseOrThrow.GetObject(guid, false, false, true) as SPContentDatabase;
					if (spcontentDatabase != null)
					{
						ULS.SendTraceTag(590402066U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase [Id={0}; Name={1}] exists in ConfigDB.", new object[] { spcontentDatabase.Id, spcontentDatabase.Name });
					}
					if (repair)
					{
						flag = true;
						if (spcontentDatabase != null)
						{
							this.m_Databases[guid] = spcontentDatabase;
							ULS.SendTraceTag(590402065U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase [Id={0}; Name={1}] will replace the current null value.", new object[] { spcontentDatabase.Id, spcontentDatabase.Name });
						}
						else
						{
							bool flag2 = this.m_Databases.Remove(guid);
							ULS.SendTraceTag(590402064U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CheckIntegrity: The SPContentDatabase does not exist. Removing Id=[{0}] from the collection. Result=[{1}]", new object[] { guid, flag2 });
						}
					}
				}
			}
			if (flag)
			{
				this.UpdateParent();
				this.m_DatabaseList = null;
			}
			return list;
		}

		// Token: 0x04003438 RID: 13368
		[Persisted]
		private Dictionary<Guid, SPContentDatabase> m_Databases = new Dictionary<Guid, SPContentDatabase>();

		// Token: 0x04003439 RID: 13369
		private SPContentDatabase[] m_DatabaseList;

		// Token: 0x0400343A RID: 13370
		private static readonly Guid s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheKillSwitch = new Guid("25DF3269-F507-4E7C-9965-62A631DE12FD");

		// Token: 0x0400343B RID: 13371
		private static readonly Guid s_SPEED_ConfigDB_refreshSPContentDatabaseFromCacheLoggingKillSwitch = new Guid("96318CC9-26E7-440F-8615-C3C1FEF6AEC1");
	}
}
