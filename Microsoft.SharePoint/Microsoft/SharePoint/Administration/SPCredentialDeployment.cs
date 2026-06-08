using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000822 RID: 2082
	internal static class SPCredentialDeployment
	{
		// Token: 0x06005593 RID: 21907 RVA: 0x00297220 File Offset: 0x00295420
		internal static void DeployWindowsServiceCredentials(SPWindowsService winSvc)
		{
			ULS.SendTraceTag(926036852U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.DeployWindowsServiceCredentials({0})", new object[] { winSvc.Name }) });
			SPCredentialDeployment.ProvisionWindowsServiceCredentials(winSvc);
			new SPWindowsServiceCredentialDeploymentJobDefinition(winSvc)
			{
				Schedule = new SPOneTimeSchedule(DateTime.Now)
			}.Update();
			ULS.SendTraceTag(926245486U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.DeployWindowsServiceCredentials" });
		}

		// Token: 0x06005594 RID: 21908 RVA: 0x002972B8 File Offset: 0x002954B8
		internal static void DeployContentAppPoolCredentials(SPApplicationPool pool)
		{
			ULS.SendTraceTag(926036855U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.DeployContentAppPoolCredentials({0})", new object[] { pool.Name }) });
			SPWebService spwebService = pool.Parent as SPWebService;
			SPCredentialDeployment.GrantDatabaseAccess(spwebService, pool);
			SPCredentialDeployment.ProvisionApplicationPoolCredentials(pool);
			new SPContentAppPoolCredentialDeploymentJobDefinition(pool)
			{
				Schedule = new SPOneTimeSchedule(DateTime.Now)
			}.Update();
			ULS.SendTraceTag(926245487U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.DeployContentAppPoolCredentials" });
		}

		// Token: 0x06005595 RID: 21909 RVA: 0x00297368 File Offset: 0x00295568
		internal static void DeployFarmEncryptionKey(byte[] rgbFarmEncryptionKey, SPFarm farm, bool force)
		{
			ULS.SendTraceTag(926245488U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entered SPCredentialDeployment.DeployAdminAppPoolCredentials" });
			SPFarmEncryptionData farmEncryptionData = farm.FarmEncryptionData;
			SPMasterPassphraseDeploymentJobDefinition spmasterPassphraseDeploymentJobDefinition = null;
			if (force)
			{
				spmasterPassphraseDeploymentJobDefinition = farm.TimerService.JobDefinitions.GetValue<SPMasterPassphraseDeploymentJobDefinition>("job-admin-passphrase-change");
				if (farmEncryptionData.OldStoredFarmEncryptionKey == null)
				{
					throw new SPException(SPResource.GetString("NoPendingFarmEncryptionKeyUpdate", new object[0]));
				}
			}
			else if (farmEncryptionData.OldStoredFarmEncryptionKey != null)
			{
				throw new SPException(SPResource.GetString("FoundPendingFarmEncryptionKeyUpdate", new object[0]));
			}
			if (null == spmasterPassphraseDeploymentJobDefinition)
			{
				spmasterPassphraseDeploymentJobDefinition = new SPMasterPassphraseDeploymentJobDefinition(farm);
				spmasterPassphraseDeploymentJobDefinition.IsDisabled = true;
			}
			try
			{
				spmasterPassphraseDeploymentJobDefinition.Update();
			}
			catch (SPDuplicateObjectException)
			{
				if (farmEncryptionData.OldStoredFarmEncryptionKey != null)
				{
					throw new SPException(SPResource.GetString("LockFoundDuringFarmEncryptionKeyUpdateResume", new object[0]));
				}
				throw new SPException(SPResource.GetString("LockFoundDuringFarmEncryptionKeyUpdate", new object[0]));
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock", new object[0]) + " " + ex.Message);
			}
			ULS.SendTraceTag(946681967U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "SPCredentialDeployment.DeployFarmEncryptionKey: Acquired credential lock" });
			if (!force)
			{
				farmEncryptionData.DoBackup();
			}
			bool flag = true;
			try
			{
				byte[] array = null;
				if (force && farmEncryptionData.OldStoredFarmEncryptionKey != null)
				{
					array = SPCredentialManager.DecryptWithRegistryPassphraseKey(farmEncryptionData.OldStoredFarmEncryptionKey);
				}
				foreach (SPEncryptedString spencryptedString in farm.EncryptedStrings)
				{
					try
					{
						spencryptedString.GetAndCacheSecureStringValue(array);
					}
					catch
					{
						ULSEvent.eventULS5588.Send(SPResource.GetString("CredentialDeployFEKDecryption", new object[]
						{
							spencryptedString.Id.ToString(),
							spencryptedString.OwnerId.ToString()
						}));
					}
				}
				ULS.SendTraceTag(926245490U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "SPCredentialDeployment.DeployFarmEncryptionKey: Decrypted all encrypted strings" });
				SPCredentialManager.StoreFarmEncryptionKey(rgbFarmEncryptionKey, SPCredentialManager.MasterKey, farm);
				farm.Update();
				foreach (SPEncryptedString spencryptedString2 in farm.EncryptedStrings)
				{
					try
					{
						spencryptedString2.UpdateCachedSecureStringValue();
					}
					catch (Exception ex2)
					{
						flag = false;
						ULSEvent.eventULS5589.Send(SPResource.GetString("CredentialDeployFEKReencryption", new object[]
						{
							spencryptedString2.Id.ToString(),
							spencryptedString2.OwnerId.ToString()
						}) + " " + ex2.Message);
					}
				}
				farm.FarmEncryptionData.ClearBackup();
				spmasterPassphraseDeploymentJobDefinition.Delete();
			}
			catch (Exception ex3)
			{
				spmasterPassphraseDeploymentJobDefinition.Delete();
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployFEK", new object[0]) + " " + ex3.Message);
			}
			if (!flag)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployFEK", new object[0]));
			}
			ULS.SendTraceTag(946692660U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.DeployFarmEncryptionKey" });
		}

		// Token: 0x06005596 RID: 21910 RVA: 0x00297764 File Offset: 0x00295964
		internal static void DeployPassphrase(SecureString sstrPassphrase, SPFarm farm)
		{
			ULS.SendTraceTag(946692661U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entered SPCredentialDeployment.DeployPassphrase" });
			SPMasterPassphraseDeploymentJobDefinition spmasterPassphraseDeploymentJobDefinition = new SPMasterPassphraseDeploymentJobDefinition(farm);
			spmasterPassphraseDeploymentJobDefinition.IsDisabled = true;
			try
			{
				spmasterPassphraseDeploymentJobDefinition.Update();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock", new object[0]) + " " + ex.Message);
			}
			ULS.SendTraceTag(946692662U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "SPCredentialDeployment.DeployPassphrase: Acquired credential lock" });
			try
			{
				byte[] array = SPCredentialManager.EncryptWithKey(sstrPassphrase, SPCredentialManager.MasterKey);
				SPCredentialManager.CreateMasterKey(true, sstrPassphrase);
				farm.OnMasterPassphraseUpdate();
				if (SPServer.LocalServerRole != SPServerRole.SingleServer)
				{
					spmasterPassphraseDeploymentJobDefinition.EncryptedPassphrase = array;
					spmasterPassphraseDeploymentJobDefinition.IsDisabled = false;
					spmasterPassphraseDeploymentJobDefinition.Update();
				}
				else
				{
					spmasterPassphraseDeploymentJobDefinition.Delete();
				}
			}
			catch (Exception ex2)
			{
				spmasterPassphraseDeploymentJobDefinition.Delete();
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployMasterPassphrase", new object[0]) + " " + ex2.Message);
			}
			ULS.SendTraceTag(946692664U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.DeployPassphrase" });
		}

		// Token: 0x06005597 RID: 21911 RVA: 0x002978B4 File Offset: 0x00295AB4
		internal static void SetRunningInTimer()
		{
			SPCredentialDeployment.s_IsRunningInTimer = true;
		}

		// Token: 0x06005598 RID: 21912 RVA: 0x002978BC File Offset: 0x00295ABC
		internal static void DeployAdminAppPoolCredentials(SPApplicationPool pool)
		{
			ULS.SendTraceTag(946692665U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entered SPCredentialDeployment.DeployAdminAppPoolCredentials" });
			SPFarm farm = pool.Farm;
			SPManagedAccount managedAccount = pool.ManagedAccount;
			SPAdminAppPoolCredentialDeploymentJobDefinition spadminAppPoolCredentialDeploymentJobDefinition = new SPAdminAppPoolCredentialDeploymentJobDefinition(farm);
			spadminAppPoolCredentialDeploymentJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			spadminAppPoolCredentialDeploymentJobDefinition.IsDisabled = true;
			try
			{
				spadminAppPoolCredentialDeploymentJobDefinition.Update();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock", new object[0]) + " " + ex.Message);
			}
			ULS.SendTraceTag(926245489U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "SPCredentialDeployment.DeployAdminAppPoolCredentials: Acquired credential lock" });
			bool flag = true;
			try
			{
				bool flag2 = false;
				bool flag3 = pool.CurrentIdentityType == IdentityType.SpecificUser;
				bool flag4 = SPCredentialDeployment.s_IsRunningInTimer;
				if (null == managedAccount)
				{
					if (!SPCredentialDeployment.ProvisionFarmAdminCredentials(null, flag2, flag3, flag4))
					{
						flag = false;
					}
				}
				else if (!managedAccount.DeployFarmAdminCredentials(flag2, flag4))
				{
					flag = false;
				}
				foreach (SPService spservice in farm.Services)
				{
					SPWebService spwebService = spservice as SPWebService;
					if (spwebService != null && !SPCredentialDeployment.GrantDatabaseAccess(spwebService, pool))
					{
						flag = false;
					}
				}
				if (SPServer.LocalServerRole != SPServerRole.SingleServer)
				{
					spadminAppPoolCredentialDeploymentJobDefinition.Account = managedAccount;
					spadminAppPoolCredentialDeploymentJobDefinition.IsDisabled = false;
					spadminAppPoolCredentialDeploymentJobDefinition.Update();
				}
				else
				{
					spadminAppPoolCredentialDeploymentJobDefinition.Delete();
				}
			}
			catch (Exception ex2)
			{
				spadminAppPoolCredentialDeploymentJobDefinition.Delete();
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPool", new object[0]) + " " + ex2.Message);
			}
			if (!flag)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPool", new object[0]));
			}
			ULS.SendTraceTag(926245491U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.DeployAdminAppPoolCredentials" });
		}

		// Token: 0x06005599 RID: 21913 RVA: 0x00297AC8 File Offset: 0x00295CC8
		internal static bool UpdateAccountPassword(string username, SecureString securePassword, bool setNonAdmin, out bool isIisresetNeeded)
		{
			bool flag = true;
			isIisresetNeeded = false;
			SPFarm.ValidateLogonAccount(ref username, securePassword);
			if (!setNonAdmin)
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if (local != null && local.ApplicationPool.Username.Equals(username, StringComparison.CurrentCultureIgnoreCase))
				{
					throw new SPException(SPResource.GetString("UpdateAccountPasswordSeparate", new object[0]));
				}
			}
			SPFarm local2 = SPFarm.Local;
			SPFarmProcessIdentityCollection spfarmProcessIdentityCollection = new SPFarmProcessIdentityCollection(local2);
			foreach (SPProcessIdentity spprocessIdentity in spfarmProcessIdentityCollection)
			{
				if (spprocessIdentity.IsCredentialUpdateEnabled && spprocessIdentity.IsCredentialDeploymentEnabled && spprocessIdentity.Username.Equals(username, StringComparison.CurrentCultureIgnoreCase) && spprocessIdentity is SPApplicationPool)
				{
					isIisresetNeeded = true;
					break;
				}
			}
			SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(local2);
			SPManagedAccount spmanagedAccount = spfarmManagedAccountCollection[username];
			if (null != spmanagedAccount)
			{
				spmanagedAccount.PropagatePassword(securePassword, SPManagedAccount.EventProcessingOptions.None);
			}
			return flag;
		}

		// Token: 0x0600559A RID: 21914 RVA: 0x00297BBC File Offset: 0x00295DBC
		private static SPApplicationPool GetAdminAppPool()
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdateFarmCredentialsNoAdminPool", new object[0]));
			}
			return local.ApplicationPool;
		}

		// Token: 0x0600559B RID: 21915 RVA: 0x00297BF4 File Offset: 0x00295DF4
		internal static void UpdateFarmUser(IdentityType identityType, string username, bool setLocalOnly)
		{
			SPManagedAccount spmanagedAccount = null;
			SPFarm local = SPFarm.Local;
			if (identityType == IdentityType.NetworkService && local.TimerService.Instances.Count > 1)
			{
				throw new ArgumentException(SPResource.GetString("UpdateFarmCredentialsUserRequired", new object[0]));
			}
			if (IdentityType.SpecificUser == identityType)
			{
				SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
				spmanagedAccount = spfarmManagedAccountCollection[username];
				if (null == spmanagedAccount)
				{
					throw new ArgumentException(SPResource.GetString("UserCouldNotBeFound", new object[] { username }));
				}
			}
			SPApplicationPool adminAppPool = SPCredentialDeployment.GetAdminAppPool();
			if (!setLocalOnly)
			{
				adminAppPool.CurrentIdentityType = identityType;
				adminAppPool.ManagedAccount = spmanagedAccount;
				adminAppPool.Update();
				adminAppPool.Deploy();
				return;
			}
			if (IdentityType.SpecificUser == identityType)
			{
				spmanagedAccount.DeployFarmAdminCredentials(false, false);
				return;
			}
			SPCredentialDeployment.ProvisionFarmAdminCredentials(null, false, adminAppPool.CurrentIdentityType == IdentityType.SpecificUser, false);
		}

		// Token: 0x0600559C RID: 21916 RVA: 0x00297CB8 File Offset: 0x00295EB8
		internal static void UpdateFarmCredentials(IdentityType identityType, string username, SecureString securePassword, bool setLocalOnly, bool setKeyOnly)
		{
			if (identityType == IdentityType.SpecificUser)
			{
				SPFarm.ValidateLogonAccount(ref username, securePassword);
			}
			if (setLocalOnly && setKeyOnly)
			{
				SPApplicationPool adminAppPool = SPCredentialDeployment.GetAdminAppPool();
				SPCredentialManager.CreateMasterKey(adminAppPool.CurrentIdentityType != IdentityType.SpecificUser, securePassword);
				return;
			}
			SPManagedAccount spmanagedAccount = null;
			bool flag = false;
			if (!setLocalOnly && IdentityType.SpecificUser == identityType)
			{
				SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(SPFarm.Local);
				bool flag2;
				spmanagedAccount = spfarmManagedAccountCollection.FindOrCreateAccount(username, out flag2);
				flag = spmanagedAccount.SetPassword(securePassword);
				if (!flag2 || flag)
				{
					spmanagedAccount.Update();
				}
			}
			SPCredentialDeployment.UpdateFarmUser(identityType, username, setLocalOnly);
			if (!setLocalOnly && flag)
			{
				bool flag3;
				spmanagedAccount.PropagateNonFarmCredentials(securePassword, SPManagedAccount.EventProcessingOptions.None, out flag3);
			}
		}

		// Token: 0x0600559D RID: 21917 RVA: 0x00297D40 File Offset: 0x00295F40
		internal static void ProvisionWindowsServiceCredentials(SPWindowsService winSvc)
		{
			ULS.SendTraceTag(926245492U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.ProvisionWindowsServiceCredentials({0})", new object[] { winSvc.Name }) });
			winSvc.ProvisionCredentials();
			SPServer local = SPServer.Local;
			SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
			foreach (SPServiceInstance spserviceInstance in serviceInstances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online && spserviceInstance.Service.Id.Equals(winSvc.Id))
				{
					SPWindowsServiceInstance spwindowsServiceInstance = spserviceInstance as SPWindowsServiceInstance;
					if (spwindowsServiceInstance != null)
					{
						spwindowsServiceInstance.ProvisionCredentials();
						break;
					}
				}
			}
			ULS.SendTraceTag(926245493U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.ProvisionWindowsServiceCredentials" });
		}

		// Token: 0x0600559E RID: 21918 RVA: 0x00297E48 File Offset: 0x00296048
		internal static void ProvisionApplicationPoolCredentials(SPApplicationPool pool)
		{
			ULS.SendTraceTag(926245494U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.ProvisionApplicationPoolCredentials({0})", new object[] { pool.Id }) });
			SPWebService spwebService = pool.Parent as SPWebService;
			SPServer local = SPServer.Local;
			SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
			foreach (SPServiceInstance spserviceInstance in serviceInstances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online && spserviceInstance.Service.Id.Equals(spwebService.Id) && spserviceInstance is SPWebServiceInstance)
				{
					pool.Provision();
					break;
				}
			}
			ULS.SendTraceTag(926245495U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.ProvisionApplicationPoolCredentials" });
		}

		// Token: 0x0600559F RID: 21919 RVA: 0x00297F50 File Offset: 0x00296150
		internal static bool ProvisionAdminApplicationPoolCredentials(SecureString sstrPassword)
		{
			ULS.SendTraceTag(929445473U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entered SPCredentialDeployment.ProvisionAdminApplicationPoolCredentials");
			bool flag = false;
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null)
			{
				SPApplicationPool applicationPool = local.ApplicationPool;
				SPWebService spwebService = applicationPool.Parent as SPWebService;
				SPServer local2 = SPServer.Local;
				SPServiceInstanceCollection serviceInstances = local2.ServiceInstances;
				foreach (SPServiceInstance spserviceInstance in serviceInstances)
				{
					if (spserviceInstance.Status == SPObjectStatus.Online && spserviceInstance.Service.Id.Equals(spwebService.Id) && spserviceInstance is SPWebServiceInstance)
					{
						applicationPool.ProvisionInternal(sstrPassword);
						flag = true;
						break;
					}
				}
			}
			ULS.SendTraceTag(929445474U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.ProvisionAdminApplicationPoolCredentials" });
			return flag;
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x0029804C File Offset: 0x0029624C
		internal static bool ProvisionFarmAdminCredentials(SecureString sstrPassword, bool throwIfNoAdminPool, bool isSpecificUser, bool isRunningInTimer)
		{
			bool flag = true;
			if (!SPCredentialDeployment.ProvisionAdminApplicationPoolCredentials(sstrPassword) && throwIfNoAdminPool)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolProvision", new object[0]));
			}
			try
			{
				SPWriterServiceInstance local = SPWriterServiceInstance.Local;
				if (local != null)
				{
					local.ProvisionInternal(sstrPassword);
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULSEvent.eventULS6594.Send(SPResource.GetString("CredentialDeployAdminPoolVssWriter", new object[0]) + " " + ex.Message);
			}
			try
			{
				SPTimerServiceInstance local2 = SPTimerServiceInstance.Local;
				local2.ProvisionInternal(sstrPassword, isRunningInTimer);
				local2.Start();
			}
			catch (Exception ex2)
			{
				flag = false;
				ULSEvent.eventULS5766.Send(SPResource.GetString("CredentialDeployAdminPoolTimer", new object[0]) + " " + ex2.Message);
			}
			return flag;
		}

		// Token: 0x060055A1 RID: 21921 RVA: 0x00298128 File Offset: 0x00296328
		private static bool GrantDatabaseAccess(SPWebService webSvc, SPApplicationPool pool)
		{
			bool flag = true;
			bool flag2 = pool.Parent.Name == SPConstants.AdminObjectName;
			if (flag2)
			{
				using (IEnumerator<SPServer> enumerator = webSvc.Farm.Servers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServer spserver = enumerator.Current;
						SPDatabaseServiceInstanceCollection spdatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(spserver);
						foreach (SPDatabaseServiceInstance spdatabaseServiceInstance in spdatabaseServiceInstanceCollection)
						{
							foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
							{
								try
								{
									SPCredentialDeployment.GrantIdentityAccess(spdatabase, pool, flag2);
								}
								catch (Exception ex)
								{
									flag = false;
									ULSEvent.eventULS5592.Send(SPResource.GetString("CredentialDeployAdminPoolDBAccess", new object[] { spdatabase.Id.ToString() }), ex.Message);
								}
							}
						}
					}
					return flag;
				}
			}
			foreach (SPWebApplication spwebApplication in webSvc.WebApplications)
			{
				if (pool.Id.Equals(spwebApplication.ApplicationPool.Id))
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
					{
						try
						{
							SPCredentialDeployment.GrantIdentityAccess(spcontentDatabase, pool, flag2);
						}
						catch (Exception ex2)
						{
							flag = false;
							ULSEvent.eventULS5592.Send(SPResource.GetString("CredentialDeployAdminPoolDBAccess", new object[] { spcontentDatabase.Id.ToString() }), ex2.Message);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060055A2 RID: 21922 RVA: 0x00298374 File Offset: 0x00296574
		private static void GrantIdentityAccess(SPDatabase db, SPApplicationPool pool, bool isAdminAppPool)
		{
			ULS.SendTraceTag(926245496U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.GrantIdentityAccess({0},{1})", new object[] { db.Name, pool.Name }) });
			if (!string.IsNullOrEmpty(db.Username))
			{
				return;
			}
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = pool.GetMachineRelativeSecurityIdentifier(db.ServiceInstance.Server, out flag);
			try
			{
				db.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
				if (isAdminAppPool)
				{
					db.GrantServerAccess(machineRelativeSecurityIdentifier, "dbcreator");
					db.GrantServerAccess(machineRelativeSecurityIdentifier, "securityadmin");
				}
			}
			catch
			{
				if (!flag)
				{
					throw;
				}
			}
			ULS.SendTraceTag(926245497U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPCredentialDeployment.GrantIdentityAccess" });
		}

		// Token: 0x060055A3 RID: 21923 RVA: 0x00298458 File Offset: 0x00296658
		internal static bool UpdateIdentityPassword(SPProcessIdentity pi, SecureString securePassword)
		{
			bool flag = false;
			bool flag2;
			try
			{
				if (!pi.IsCredentialUpdateEnabled)
				{
					ULS.SendTraceTag(1714648937U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping UpdateIdentityPassword because credential update disabled for {0}", new object[] { pi.Name });
					flag2 = flag;
				}
				else
				{
					pi.SetPassword(securePassword);
					pi.Update();
					flag = true;
					if (!pi.IsCredentialDeploymentEnabled)
					{
						ULS.SendTraceTag(1714648938U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping deploy in UpdateIdentityPassword because credential deployment disabled for {0}", new object[] { pi.Name });
						flag2 = flag;
					}
					else
					{
						pi.Deploy();
						flag2 = flag;
					}
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS5767.Send(SPResource.GetString("ProcessIdentityUpdatePasswordError", new object[] { pi.Id.ToString() }) + " " + ex.Message);
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x0400347C RID: 13436
		private static bool s_IsRunningInTimer;
	}
}
