using System;
using System.Globalization;
using System.Security;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPCredentialDeployment
{
	private static bool s_IsRunningInTimer;

	internal static void DeployWindowsServiceCredentials(SPWindowsService winSvc)
	{
		ULS.SendTraceTag(926036852u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.DeployWindowsServiceCredentials({0})", new object[1] { winSvc.Name }));
		ProvisionWindowsServiceCredentials(winSvc);
		SPWindowsServiceCredentialDeploymentJobDefinition sPWindowsServiceCredentialDeploymentJobDefinition = new SPWindowsServiceCredentialDeploymentJobDefinition(winSvc);
		sPWindowsServiceCredentialDeploymentJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
		sPWindowsServiceCredentialDeploymentJobDefinition.Update();
		ULS.SendTraceTag(926245486u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.DeployWindowsServiceCredentials");
	}

	internal static void DeployContentAppPoolCredentials(SPApplicationPool pool)
	{
		ULS.SendTraceTag(926036855u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.DeployContentAppPoolCredentials({0})", new object[1] { pool.Name }));
		SPWebService webSvc = pool.Parent as SPWebService;
		GrantDatabaseAccess(webSvc, pool);
		ProvisionApplicationPoolCredentials(pool);
		SPContentAppPoolCredentialDeploymentJobDefinition sPContentAppPoolCredentialDeploymentJobDefinition = new SPContentAppPoolCredentialDeploymentJobDefinition(pool);
		sPContentAppPoolCredentialDeploymentJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
		sPContentAppPoolCredentialDeploymentJobDefinition.Update();
		ULS.SendTraceTag(926245487u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.DeployContentAppPoolCredentials");
	}

	internal static void DeployFarmEncryptionKey(byte[] rgbFarmEncryptionKey, SPFarm farm, bool force)
	{
		ULS.SendTraceTag(926245488u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entered SPCredentialDeployment.DeployAdminAppPoolCredentials");
		SPFarmEncryptionData farmEncryptionData = farm.FarmEncryptionData;
		SPMasterPassphraseDeploymentJobDefinition sPMasterPassphraseDeploymentJobDefinition = null;
		if (force)
		{
			sPMasterPassphraseDeploymentJobDefinition = farm.TimerService.JobDefinitions.GetValue<SPMasterPassphraseDeploymentJobDefinition>("job-admin-passphrase-change");
			if (farmEncryptionData.OldStoredFarmEncryptionKey == null)
			{
				throw new SPException(SPResource.GetString("NoPendingFarmEncryptionKeyUpdate"));
			}
		}
		else if (farmEncryptionData.OldStoredFarmEncryptionKey != null)
		{
			throw new SPException(SPResource.GetString("FoundPendingFarmEncryptionKeyUpdate"));
		}
		if (null == sPMasterPassphraseDeploymentJobDefinition)
		{
			sPMasterPassphraseDeploymentJobDefinition = new SPMasterPassphraseDeploymentJobDefinition(farm);
			sPMasterPassphraseDeploymentJobDefinition.IsDisabled = true;
		}
		try
		{
			sPMasterPassphraseDeploymentJobDefinition.Update();
		}
		catch (SPDuplicateObjectException)
		{
			if (farmEncryptionData.OldStoredFarmEncryptionKey != null)
			{
				throw new SPException(SPResource.GetString("LockFoundDuringFarmEncryptionKeyUpdateResume"));
			}
			throw new SPException(SPResource.GetString("LockFoundDuringFarmEncryptionKeyUpdate"));
		}
		catch (Exception ex2)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock") + " " + ex2.Message);
		}
		ULS.SendTraceTag(946681967u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "SPCredentialDeployment.DeployFarmEncryptionKey: Acquired credential lock");
		if (!force)
		{
			farmEncryptionData.DoBackup();
		}
		bool flag = true;
		try
		{
			byte[] rgbAlternateKey = null;
			if (force && farmEncryptionData.OldStoredFarmEncryptionKey != null)
			{
				rgbAlternateKey = SPCredentialManager.DecryptWithRegistryPassphraseKey(farmEncryptionData.OldStoredFarmEncryptionKey);
			}
			foreach (SPEncryptedString encryptedString in farm.EncryptedStrings)
			{
				try
				{
					encryptedString.GetAndCacheSecureStringValue(rgbAlternateKey);
				}
				catch
				{
					ULSEvent.eventULS5588.Send(SPResource.GetString("CredentialDeployFEKDecryption", encryptedString.Id.ToString(), encryptedString.OwnerId.ToString()));
				}
			}
			ULS.SendTraceTag(926245490u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "SPCredentialDeployment.DeployFarmEncryptionKey: Decrypted all encrypted strings");
			SPCredentialManager.StoreFarmEncryptionKey(rgbFarmEncryptionKey, SPCredentialManager.MasterKey, farm);
			farm.Update();
			foreach (SPEncryptedString encryptedString2 in farm.EncryptedStrings)
			{
				try
				{
					encryptedString2.UpdateCachedSecureStringValue();
				}
				catch (Exception ex3)
				{
					flag = false;
					ULSEvent.eventULS5589.Send(SPResource.GetString("CredentialDeployFEKReencryption", encryptedString2.Id.ToString(), encryptedString2.OwnerId.ToString()) + " " + ex3.Message);
				}
			}
			farm.FarmEncryptionData.ClearBackup();
			sPMasterPassphraseDeploymentJobDefinition.Delete();
		}
		catch (Exception ex4)
		{
			sPMasterPassphraseDeploymentJobDefinition.Delete();
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployFEK") + " " + ex4.Message);
		}
		if (!flag)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployFEK"));
		}
		ULS.SendTraceTag(946692660u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.DeployFarmEncryptionKey");
	}

	internal static void DeployPassphrase(SecureString sstrPassphrase, SPFarm farm)
	{
		ULS.SendTraceTag(946692661u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entered SPCredentialDeployment.DeployPassphrase");
		SPMasterPassphraseDeploymentJobDefinition sPMasterPassphraseDeploymentJobDefinition = new SPMasterPassphraseDeploymentJobDefinition(farm);
		sPMasterPassphraseDeploymentJobDefinition.IsDisabled = true;
		try
		{
			sPMasterPassphraseDeploymentJobDefinition.Update();
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock") + " " + ex.Message);
		}
		ULS.SendTraceTag(946692662u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "SPCredentialDeployment.DeployPassphrase: Acquired credential lock");
		try
		{
			byte[] encryptedPassphrase = SPCredentialManager.EncryptWithKey(sstrPassphrase, SPCredentialManager.MasterKey);
			SPCredentialManager.CreateMasterKey(generateKeyIfNeeded: true, sstrPassphrase);
			farm.OnMasterPassphraseUpdate();
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				sPMasterPassphraseDeploymentJobDefinition.EncryptedPassphrase = encryptedPassphrase;
				sPMasterPassphraseDeploymentJobDefinition.IsDisabled = false;
				sPMasterPassphraseDeploymentJobDefinition.Update();
			}
			else
			{
				sPMasterPassphraseDeploymentJobDefinition.Delete();
			}
		}
		catch (Exception ex2)
		{
			sPMasterPassphraseDeploymentJobDefinition.Delete();
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployMasterPassphrase") + " " + ex2.Message);
		}
		ULS.SendTraceTag(946692664u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.DeployPassphrase");
	}

	internal static void SetRunningInTimer()
	{
		s_IsRunningInTimer = true;
	}

	internal static void DeployAdminAppPoolCredentials(SPApplicationPool pool)
	{
		ULS.SendTraceTag(946692665u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entered SPCredentialDeployment.DeployAdminAppPoolCredentials");
		SPFarm farm = pool.Farm;
		SPManagedAccount managedAccount = pool.ManagedAccount;
		SPAdminAppPoolCredentialDeploymentJobDefinition sPAdminAppPoolCredentialDeploymentJobDefinition = new SPAdminAppPoolCredentialDeploymentJobDefinition(farm);
		sPAdminAppPoolCredentialDeploymentJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
		sPAdminAppPoolCredentialDeploymentJobDefinition.IsDisabled = true;
		try
		{
			sPAdminAppPoolCredentialDeploymentJobDefinition.Update();
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolLock") + " " + ex.Message);
		}
		ULS.SendTraceTag(926245489u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "SPCredentialDeployment.DeployAdminAppPoolCredentials: Acquired credential lock");
		bool flag = true;
		try
		{
			bool throwIfNoAdminPool = false;
			bool isSpecificUser = pool.CurrentIdentityType == IdentityType.SpecificUser;
			bool isRunningInTimer = s_IsRunningInTimer;
			if (null == managedAccount)
			{
				if (!ProvisionFarmAdminCredentials(null, throwIfNoAdminPool, isSpecificUser, isRunningInTimer))
				{
					flag = false;
				}
			}
			else if (!managedAccount.DeployFarmAdminCredentials(throwIfNoAdminPool, isRunningInTimer))
			{
				flag = false;
			}
			foreach (SPService service in farm.Services)
			{
				SPWebService sPWebService = service as SPWebService;
				if (sPWebService != null && !GrantDatabaseAccess(sPWebService, pool))
				{
					flag = false;
				}
			}
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				sPAdminAppPoolCredentialDeploymentJobDefinition.Account = managedAccount;
				sPAdminAppPoolCredentialDeploymentJobDefinition.IsDisabled = false;
				sPAdminAppPoolCredentialDeploymentJobDefinition.Update();
			}
			else
			{
				sPAdminAppPoolCredentialDeploymentJobDefinition.Delete();
			}
		}
		catch (Exception ex2)
		{
			sPAdminAppPoolCredentialDeploymentJobDefinition.Delete();
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPool") + " " + ex2.Message);
		}
		if (!flag)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPool"));
		}
		ULS.SendTraceTag(926245491u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.DeployAdminAppPoolCredentials");
	}

	internal static bool UpdateAccountPassword(string username, SecureString securePassword, bool setNonAdmin, out bool isIisresetNeeded)
	{
		bool result = true;
		isIisresetNeeded = false;
		SPFarm.ValidateLogonAccount(ref username, securePassword);
		if (!setNonAdmin)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null && local.ApplicationPool.Username.Equals(username, StringComparison.CurrentCultureIgnoreCase))
			{
				throw new SPException(SPResource.GetString("UpdateAccountPasswordSeparate"));
			}
		}
		SPFarm local2 = SPFarm.Local;
		SPFarmProcessIdentityCollection sPFarmProcessIdentityCollection = new SPFarmProcessIdentityCollection(local2);
		foreach (SPProcessIdentity item in sPFarmProcessIdentityCollection)
		{
			if (item.IsCredentialUpdateEnabled && item.IsCredentialDeploymentEnabled && item.Username.Equals(username, StringComparison.CurrentCultureIgnoreCase) && item is SPApplicationPool)
			{
				isIisresetNeeded = true;
				break;
			}
		}
		SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(local2);
		SPManagedAccount sPManagedAccount = sPFarmManagedAccountCollection[username];
		if (null != sPManagedAccount)
		{
			sPManagedAccount.PropagatePassword(securePassword, SPManagedAccount.EventProcessingOptions.None);
		}
		return result;
	}

	private static SPApplicationPool GetAdminAppPool()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("UpdateFarmCredentialsNoAdminPool"));
		}
		return local.ApplicationPool;
	}

	internal static void UpdateFarmUser(IdentityType identityType, string username, bool setLocalOnly)
	{
		SPManagedAccount sPManagedAccount = null;
		SPFarm local = SPFarm.Local;
		if (identityType == IdentityType.NetworkService && local.TimerService.Instances.Count > 1)
		{
			throw new ArgumentException(SPResource.GetString("UpdateFarmCredentialsUserRequired"));
		}
		if (IdentityType.SpecificUser == identityType)
		{
			SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
			sPManagedAccount = sPFarmManagedAccountCollection[username];
			if (null == sPManagedAccount)
			{
				throw new ArgumentException(SPResource.GetString("UserCouldNotBeFound", username));
			}
		}
		SPApplicationPool adminAppPool = GetAdminAppPool();
		if (setLocalOnly)
		{
			if (IdentityType.SpecificUser == identityType)
			{
				sPManagedAccount.DeployFarmAdminCredentials(throwIfNoAdminPool: false, isRunningInTimer: false);
			}
			else
			{
				ProvisionFarmAdminCredentials(null, throwIfNoAdminPool: false, adminAppPool.CurrentIdentityType == IdentityType.SpecificUser, isRunningInTimer: false);
			}
		}
		else
		{
			adminAppPool.CurrentIdentityType = identityType;
			adminAppPool.ManagedAccount = sPManagedAccount;
			adminAppPool.Update();
			adminAppPool.Deploy();
		}
	}

	internal static void UpdateFarmCredentials(IdentityType identityType, string username, SecureString securePassword, bool setLocalOnly, bool setKeyOnly)
	{
		if (identityType == IdentityType.SpecificUser)
		{
			SPFarm.ValidateLogonAccount(ref username, securePassword);
		}
		if (setLocalOnly && setKeyOnly)
		{
			SPApplicationPool adminAppPool = GetAdminAppPool();
			SPCredentialManager.CreateMasterKey(adminAppPool.CurrentIdentityType != IdentityType.SpecificUser, securePassword);
			return;
		}
		SPManagedAccount sPManagedAccount = null;
		bool flag = false;
		if (!setLocalOnly && IdentityType.SpecificUser == identityType)
		{
			SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(SPFarm.Local);
			sPManagedAccount = sPFarmManagedAccountCollection.FindOrCreateAccount(username, out var alreadyExists);
			flag = sPManagedAccount.SetPassword(securePassword);
			if (!alreadyExists || flag)
			{
				sPManagedAccount.Update();
			}
		}
		UpdateFarmUser(identityType, username, setLocalOnly);
		if (!setLocalOnly && flag)
		{
			sPManagedAccount.PropagateNonFarmCredentials(securePassword, SPManagedAccount.EventProcessingOptions.None, out var _);
		}
	}

	internal static void ProvisionWindowsServiceCredentials(SPWindowsService winSvc)
	{
		ULS.SendTraceTag(926245492u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.ProvisionWindowsServiceCredentials({0})", new object[1] { winSvc.Name }));
		winSvc.ProvisionCredentials();
		SPServer local = SPServer.Local;
		SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
		foreach (SPServiceInstance item in serviceInstances)
		{
			if (item.Status == SPObjectStatus.Online && item.Service.Id.Equals(winSvc.Id))
			{
				SPWindowsServiceInstance sPWindowsServiceInstance = item as SPWindowsServiceInstance;
				if (sPWindowsServiceInstance != null)
				{
					sPWindowsServiceInstance.ProvisionCredentials();
					break;
				}
			}
		}
		ULS.SendTraceTag(926245493u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.ProvisionWindowsServiceCredentials");
	}

	internal static void ProvisionApplicationPoolCredentials(SPApplicationPool pool)
	{
		ULS.SendTraceTag(926245494u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.ProvisionApplicationPoolCredentials({0})", new object[1] { pool.Id }));
		SPWebService sPWebService = pool.Parent as SPWebService;
		SPServer local = SPServer.Local;
		SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
		foreach (SPServiceInstance item in serviceInstances)
		{
			if (item.Status == SPObjectStatus.Online && item.Service.Id.Equals(sPWebService.Id) && item is SPWebServiceInstance)
			{
				pool.Provision();
				break;
			}
		}
		ULS.SendTraceTag(926245495u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.ProvisionApplicationPoolCredentials");
	}

	internal static bool ProvisionAdminApplicationPoolCredentials(SecureString sstrPassword)
	{
		ULS.SendTraceTag(929445473u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entered SPCredentialDeployment.ProvisionAdminApplicationPoolCredentials");
		bool result = false;
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local != null)
		{
			SPApplicationPool applicationPool = local.ApplicationPool;
			SPWebService sPWebService = applicationPool.Parent as SPWebService;
			SPServer local2 = SPServer.Local;
			SPServiceInstanceCollection serviceInstances = local2.ServiceInstances;
			foreach (SPServiceInstance item in serviceInstances)
			{
				if (item.Status == SPObjectStatus.Online && item.Service.Id.Equals(sPWebService.Id) && item is SPWebServiceInstance)
				{
					applicationPool.ProvisionInternal(sstrPassword);
					result = true;
					break;
				}
			}
		}
		ULS.SendTraceTag(929445474u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.ProvisionAdminApplicationPoolCredentials");
		return result;
	}

	internal static bool ProvisionFarmAdminCredentials(SecureString sstrPassword, bool throwIfNoAdminPool, bool isSpecificUser, bool isRunningInTimer)
	{
		bool result = true;
		if (!ProvisionAdminApplicationPoolCredentials(sstrPassword) && throwIfNoAdminPool)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialDeployAdminAppPoolProvision"));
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
			result = false;
			ULSEvent.eventULS6594.Send(SPResource.GetString("CredentialDeployAdminPoolVssWriter") + " " + ex.Message);
		}
		try
		{
			SPTimerServiceInstance local2 = SPTimerServiceInstance.Local;
			local2.ProvisionInternal(sstrPassword, isRunningInTimer);
			local2.Start();
		}
		catch (Exception ex2)
		{
			result = false;
			ULSEvent.eventULS5766.Send(SPResource.GetString("CredentialDeployAdminPoolTimer") + " " + ex2.Message);
		}
		return result;
	}

	private static bool GrantDatabaseAccess(SPWebService webSvc, SPApplicationPool pool)
	{
		bool result = true;
		bool flag = pool.Parent.Name == SPConstants.AdminObjectName;
		if (flag)
		{
			foreach (SPServer server in webSvc.Farm.Servers)
			{
				SPDatabaseServiceInstanceCollection sPDatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(server);
				foreach (SPDatabaseServiceInstance item in sPDatabaseServiceInstanceCollection)
				{
					foreach (SPDatabase database in item.Databases)
					{
						try
						{
							GrantIdentityAccess(database, pool, flag);
						}
						catch (Exception ex)
						{
							result = false;
							ULSEvent.eventULS5592.Send(SPResource.GetString("CredentialDeployAdminPoolDBAccess", database.Id.ToString()), ex.Message);
						}
					}
				}
			}
		}
		else
		{
			foreach (SPWebApplication webApplication in webSvc.WebApplications)
			{
				if (!pool.Id.Equals(webApplication.ApplicationPool.Id))
				{
					continue;
				}
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					try
					{
						GrantIdentityAccess(contentDatabase, pool, flag);
					}
					catch (Exception ex2)
					{
						result = false;
						ULSEvent.eventULS5592.Send(SPResource.GetString("CredentialDeployAdminPoolDBAccess", contentDatabase.Id.ToString()), ex2.Message);
					}
				}
			}
		}
		return result;
	}

	private static void GrantIdentityAccess(SPDatabase db, SPApplicationPool pool, bool isAdminAppPool)
	{
		ULS.SendTraceTag(926245496u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPCredentialDeployment.GrantIdentityAccess({0},{1})", new object[2] { db.Name, pool.Name }));
		if (!string.IsNullOrEmpty(db.Username))
		{
			return;
		}
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = pool.GetMachineRelativeSecurityIdentifier(db.ServiceInstance.Server, out isMachineAccount);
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
			if (!isMachineAccount)
			{
				throw;
			}
		}
		ULS.SendTraceTag(926245497u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPCredentialDeployment.GrantIdentityAccess");
	}

	internal static bool UpdateIdentityPassword(SPProcessIdentity pi, SecureString securePassword)
	{
		bool result = false;
		try
		{
			if (!pi.IsCredentialUpdateEnabled)
			{
				ULS.SendTraceTag(1714648937u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping UpdateIdentityPassword because credential update disabled for {0}", pi.Name);
				return result;
			}
			pi.SetPassword(securePassword);
			pi.Update();
			result = true;
			if (!pi.IsCredentialDeploymentEnabled)
			{
				ULS.SendTraceTag(1714648938u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping deploy in UpdateIdentityPassword because credential deployment disabled for {0}", pi.Name);
				return result;
			}
			pi.Deploy();
			return result;
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS5767.Send(SPResource.GetString("ProcessIdentityUpdatePasswordError", pi.Id.ToString()) + " " + ex.Message);
			return result;
		}
	}
}
