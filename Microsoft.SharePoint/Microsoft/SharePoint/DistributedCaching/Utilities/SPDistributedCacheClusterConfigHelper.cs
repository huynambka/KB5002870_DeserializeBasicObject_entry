using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Runtime.Remoting;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Xml;
using Microsoft.ApplicationServer.Caching;
using Microsoft.ApplicationServer.Caching.AdminApi;
using Microsoft.ApplicationServer.Caching.Commands;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A52 RID: 6738
	public static class SPDistributedCacheClusterConfigHelper
	{
		// Token: 0x06010E27 RID: 69159 RVA: 0x006883EC File Offset: 0x006865EC
		internal static bool IsCacheClusterInitialized(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
		{
			bool flag;
			try
			{
				if (!SPVelocityPowerShellWrapper.IsCacheClusterIntialized(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString))
				{
					ULS.SendTraceTag(83271U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "AppFabric 1.1 for Windows Server is installed but cluster is not configured");
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(83272U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "AppFabric 1.1 for Windows Server is installed and the cluster is configured");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83273U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in IsCacheClusterInitialized. Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return flag;
		}

		// Token: 0x06010E28 RID: 69160 RVA: 0x0068847C File Offset: 0x0068667C
		internal static void InitSPDistributedCacheCluster(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string size)
		{
			try
			{
				SPVelocityPowerShellWrapper.CreateNewCacheCluster(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, size);
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				if (local == null)
				{
					ULS.SendTraceTag(6374287U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "InitSPDistributedCacheCluster - SPDistributedCacheClusterInfoManager is null.");
					throw new InvalidOperationException("InitSPDistributedCacheCluster - SPDistributedCacheClusterInfoManager is null.");
				}
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				if (spdistributedCacheClusterInfo == null)
				{
					ULS.SendTraceTag(6374288U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "InitSPDistributedCacheCluster - SPDistributedCacheClusterInfo is null.");
					throw new InvalidOperationException("InitSPDistributedCacheCluster - SPDistributedCacheClusterInfo is null.");
				}
				if (spdistributedCacheClusterInfo.IsDataCacheSecurityEnabled)
				{
					SPVelocityPowerShellWrapper.SetCacheClusterSecurity(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, "Transport", "EncryptAndSign");
				}
				else
				{
					SPVelocityPowerShellWrapper.SetCacheClusterSecurity(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, "none", "none");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83277U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in InitSPDistributedCacheCluster Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E29 RID: 69161 RVA: 0x00688580 File Offset: 0x00686780
		internal static void CreateSPDistributedCacheHost(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHostInfo)
		{
			SPDistributedCacheConfigurationStep spdistributedCacheConfigurationStep = SPDistributedCacheConfigurationStep.None;
			try
			{
				SPDistributedCacheServiceState velocityServiceConfigStateForProvider = SPDistributedCacheClusterConfigHelper.GetVelocityServiceConfigStateForProvider(cacheConfigStorageLocation.Provider);
				if (velocityServiceConfigStateForProvider == SPDistributedCacheServiceState.ReadyToConfigure)
				{
					SPVelocityPowerShellWrapper.RegisterCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.ServiceAccount, cacheHostInfo.CachePort, cacheHostInfo.ClusterPort, cacheHostInfo.ArbitrationPort, cacheHostInfo.ReplicationPort, cacheHostInfo.HostName, cacheHostInfo.CacheSizeInMB);
					spdistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.RegisterCacheHost;
					SPVelocityPowerShellWrapper.AddCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.ServiceAccount);
					spdistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.AddCacheHost;
					SPVelocityPowerShellWrapper.AddCacheAdmin(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
					spdistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.AddCacheAdmin;
				}
				else
				{
					if (velocityServiceConfigStateForProvider != SPDistributedCacheServiceState.ConfiguredForSPProvider)
					{
						throw new InvalidOperationException("distributed cache service is in invalid state");
					}
					ULS.SendTraceTag(83278U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed cache service is already configured for SP provider");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83279U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in CreateSPDistributedCacheHost - Exception '{0}'.", new object[] { ex.ToString() });
				SPDistributedCacheClusterConfigHelper.RollBack(cacheConfigStorageLocation, cacheHostInfo, spdistributedCacheConfigurationStep);
				throw;
			}
		}

		// Token: 0x06010E2A RID: 69162 RVA: 0x0068867C File Offset: 0x0068687C
		private static void RollBack(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHostInfo, SPDistributedCacheConfigurationStep stepsToRollback)
		{
			try
			{
				if ((stepsToRollback & SPDistributedCacheConfigurationStep.RegisterCacheHost) == SPDistributedCacheConfigurationStep.RegisterCacheHost)
				{
					ULS.SendTraceTag(83280U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback registerCacheHost step.");
					SPVelocityPowerShellWrapper.UnregisterCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.HostName);
				}
				if ((stepsToRollback & SPDistributedCacheConfigurationStep.AddCacheHost) == SPDistributedCacheConfigurationStep.AddCacheHost)
				{
					ULS.SendTraceTag(83281U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback AddCacheHost step.");
					SPVelocityPowerShellWrapper.RemoveCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
				}
				if ((stepsToRollback & SPDistributedCacheConfigurationStep.AddCacheAdmin) == SPDistributedCacheConfigurationStep.AddCacheAdmin)
				{
					ULS.SendTraceTag(83282U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback AddCacheAdmin step.");
					SPVelocityPowerShellWrapper.RemoveCacheAdmin(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83283U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Rollback of cache host - Exception '{0}' ", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				SPDistributedCacheClusterConfigHelper.CleanUpRegistry();
			}
		}

		// Token: 0x06010E2B RID: 69163 RVA: 0x00688768 File Offset: 0x00686968
		internal static void StartSPDistributedCacheHost(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
		{
			try
			{
				SPVelocityPowerShellWrapper.StartCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83284U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in StartSPCacheHost - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E2C RID: 69164 RVA: 0x006887D0 File Offset: 0x006869D0
		internal static void CreateSPDistributedItemContainers(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedItemsContainerCollection itemsContainerInfoCollection, bool enableHA)
		{
			List<string> list = new List<string>();
			try
			{
				foreach (SPDistributedItemsContainerInfo spdistributedItemsContainerInfo in itemsContainerInfoCollection)
				{
					list.Add(spdistributedItemsContainerInfo.Name);
					SPVelocityPowerShellWrapper.CreateSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, spdistributedItemsContainerInfo.Name, spdistributedItemsContainerInfo.Attributes, enableHA);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83285U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in CreateSPDistributedItemContainers - Exception '{0}'.", new object[] { ex.ToString() });
				SPDistributedCacheClusterConfigHelper.RollBackSPDistributedItemContainers(cacheConfigStorageLocation, list);
				throw;
			}
		}

		// Token: 0x06010E2D RID: 69165 RVA: 0x00688884 File Offset: 0x00686A84
		private static void RollBackSPDistributedItemContainers(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, List<string> itemContainersToRollBack)
		{
			try
			{
				foreach (string text in itemContainersToRollBack)
				{
					SPVelocityPowerShellWrapper.RemoveSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83286U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in RollBackSPDistributedItemContainers - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E2E RID: 69166 RVA: 0x00688918 File Offset: 0x00686B18
		internal static void RemoveSPDistributedCacheHost(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHostInfo, bool bForce, bool bRemoveLocalServer)
		{
			try
			{
				if (!bForce && SPVelocityPowerShellWrapper.GetCountOfRunningCacheHosts(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString) <= 1)
				{
					throw new InvalidOperationException("Cannot remove the cachehost , cluster must have one host to be running");
				}
				SPVelocityPowerShellWrapper.UnregisterCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.HostName);
				if (bRemoveLocalServer)
				{
					SPVelocityPowerShellWrapper.RemoveCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
					SPVelocityPowerShellWrapper.RemoveCacheAdmin(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
					SPDistributedCacheClusterConfigHelper.RemoveCustomProviderSettingsFromRegistry();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83287U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in RemoveSPDistributedCacheHost - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E2F RID: 69167 RVA: 0x006889C4 File Offset: 0x00686BC4
		internal static bool EnableHA()
		{
			SPKernel32.OSVersionAndEditionInfo osedition = SPKernel32.GetOSEdition();
			if (osedition.MajorVersion >= 6U)
			{
				int edition = osedition.Edition;
				switch (edition)
				{
				case 8:
				case 10:
				case 12:
				case 14:
					break;
				case 9:
				case 11:
				case 13:
					return false;
				default:
					switch (edition)
					{
					case 37:
					case 38:
					case 39:
					case 41:
						break;
					case 40:
						return false;
					default:
						return false;
					}
					break;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06010E30 RID: 69168 RVA: 0x00688A30 File Offset: 0x00686C30
		internal static void UpdateRegistryKeyPermissions()
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using (RegistryKey localMachine = Registry.LocalMachine)
				{
					using (RegistryKey registryKey = localMachine.OpenSubKey(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVerSecureGlobal, true))
					{
						if (registryKey != null)
						{
							RegistrySecurity accessControl = registryKey.GetAccessControl();
							accessControl.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
							registryKey.SetAccessControl(accessControl);
							registryKey.Close();
							ULS.SendTraceTag(909890U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully updated the permissions config registry.");
						}
					}
				}
			}
		}

		// Token: 0x06010E31 RID: 69169 RVA: 0x00688AEC File Offset: 0x00686CEC
		internal static void UpdateRemoteAccessRegistryKeyPermission()
		{
			string text = "SYSTEM\\CurrentControlSet\\Control\\SecurePipeServers\\winreg\\";
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(text))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(509089870U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Fail to create winreg registry key.");
							throw new InvalidOperationException("Fail to create winreg registry key.");
						}
						RegistrySecurity accessControl = registryKey.GetAccessControl();
						accessControl.AddAccessRule(new RegistryAccessRule(SPServer.UserProcessGroup, RegistryRights.ExecuteKey, AccessControlType.Allow));
						registryKey.SetAccessControl(accessControl);
						registryKey.Close();
						ULS.SendTraceTag(509101838U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully grant WSS_WPG read permission to winreg.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(509101837U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
			}
		}

		// Token: 0x06010E32 RID: 69170 RVA: 0x00688BD4 File Offset: 0x00686DD4
		internal static void EnsureCustomProviderSettingsToRegistry()
		{
			ULS.SendTraceTag(262947U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering PushCustomProviderSettingsToRegistry");
			string text = "SPDistributedCacheClusterProvider";
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\", true))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(262976U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Invalid AppFabric registry '{0}'", new object[] { "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\" });
							throw new InvalidOperationException("Invalid AppFabric registry");
						}
						string text2 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.DistributedCaching.Utilities.SPDistributedCacheClusterCustomProvider, Microsoft.SharePoint, Version={0}.0.0.0, Culture=neutral, PublicKeyToken={1}", new object[] { "16", "71e9bce111e9429c" });
						using (RegistryKey registryKey2 = registryKey.OpenSubKey(text, true))
						{
							if (registryKey2 != null)
							{
								if ((string)registryKey2.GetValue("Type") == text2)
								{
									return;
								}
								registryKey.DeleteSubKey(text);
							}
						}
						using (RegistryKey registryKey3 = registryKey.CreateSubKey(text))
						{
							if (registryKey3 != null)
							{
								registryKey3.SetValue("DisplayName", "Microsoft SharePoint AppFabric Caching Service Configuration Store Provider");
								registryKey3.SetValue("Type", text2);
								registryKey3.Close();
							}
						}
						registryKey.Close();
					}
				}
				ULS.SendTraceTag(262977U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed PushCustomProviderSettingsToRegistry");
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(262978U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
				throw;
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(262979U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex2.ToString());
				throw;
			}
			ULS.SendTraceTag(262980U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting PushCustomProviderSettingsToRegistry");
		}

		// Token: 0x17005365 RID: 21349
		// (get) Token: 0x06010E33 RID: 69171 RVA: 0x00688E10 File Offset: 0x00687010
		internal static string DistributedCacheConfigFileLocation
		{
			get
			{
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\"))
						{
							if (registryKey == null)
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "AppFabric caching components is not installed", new object[0]));
							}
							return registryKey.GetValue("InstallPath").ToString();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36538058U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "DistributedCacheConfigFileLocation failed with error: '{0}'", new object[] { ex.ToString() });
				}
				return string.Empty;
			}
		}

		// Token: 0x06010E34 RID: 69172 RVA: 0x00688ED4 File Offset: 0x006870D4
		internal static void CleanUpRegistry()
		{
			ULS.SendTraceTag(2365313U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering CleanUpRegistry");
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration", true))
					{
						if (registryKey == null)
						{
							return;
						}
						registryKey.SetValue("ServiceConfigured", 0);
						registryKey.SetValue("AdminConfigured", 0);
						registryKey.SetValue("ConnectionString", string.Empty);
						registryKey.SetValue("Provider", string.Empty);
						registryKey.Close();
					}
				}
				ULS.SendTraceTag(2365314U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed CleanUpRegistry");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2365315U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
			}
			ULS.SendTraceTag(2365316U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting CleanUpRegistry");
		}

		// Token: 0x06010E35 RID: 69173 RVA: 0x00688FE8 File Offset: 0x006871E8
		internal static void RemoveCustomProviderSettingsFromRegistry()
		{
			ULS.SendTraceTag(909891U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering RemoveCustomProviderSettingsFromRegistry");
			string text = "SPDistributedCacheClusterProvider";
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\", true))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(909892U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Invalid AppFabric registry '{0}'", new object[] { "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\" });
							throw new InvalidOperationException("Invalid AppFabric registry");
						}
						registryKey.DeleteSubKey(text, false);
						registryKey.Close();
					}
				}
				ULS.SendTraceTag(909893U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed RemoveCustomProviderSettingsFromRegistry");
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(909894U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
				throw;
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(909895U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex2.ToString());
				throw;
			}
			ULS.SendTraceTag(909896U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting RemoveCustomProviderSettingsFromRegistry");
		}

		// Token: 0x06010E36 RID: 69174 RVA: 0x00689120 File Offset: 0x00687320
		internal static Microsoft.SharePoint.Administration.IdentityType GetIdentityType(string username)
		{
			SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(username);
			if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				return Microsoft.SharePoint.Administration.IdentityType.LocalService;
			}
			if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				return Microsoft.SharePoint.Administration.IdentityType.LocalSystem;
			}
			if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				return Microsoft.SharePoint.Administration.IdentityType.NetworkService;
			}
			return Microsoft.SharePoint.Administration.IdentityType.SpecificUser;
		}

		// Token: 0x06010E37 RID: 69175 RVA: 0x0068915C File Offset: 0x0068735C
		internal static void SetServiceStartUpModeToAuto(string serviceName, string startMode)
		{
			ULS.SendTraceTag(299151U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SetServiceStartUpModeToAuto");
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT * FROM Win32_Service WHERE Name = '{0}'", new object[] { serviceName });
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text);
				if (managementObjectSearcher != null)
				{
					ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
					foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
					{
						ManagementObject managementObject = (ManagementObject)managementBaseObject;
						ManagementBaseObject methodParameters = managementObject.GetMethodParameters("ChangeStartMode");
						methodParameters["startmode"] = startMode;
						ManagementBaseObject managementBaseObject2 = managementObject.InvokeMethod("ChangeStartMode", methodParameters, null);
						if (Convert.ToUInt16(managementBaseObject2.Properties["ReturnValue"].Value, CultureInfo.InvariantCulture) == 0)
						{
							ULS.SendTraceTag(299152U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully updated service startup mode.");
						}
						else
						{
							ULS.SendTraceTag(299153U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unable to update service startup mode.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(299154U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in SetServiceStartUpModeToAuto - Exception {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010E38 RID: 69176 RVA: 0x006892B4 File Offset: 0x006874B4
		internal static void EnableFirewallRules()
		{
			Microsoft.SharePoint.Administration.SPFirewallAssistant.EnableFirewallRule("AppFabric Caching Service (TCP-In)", SPDistributedCacheConstants.VelocityFirewallRuleTcpInTranslatedNames);
			Microsoft.SharePoint.Administration.SPFirewallAssistant.EnableFirewallRule("AppFabric Caching Service (TCP-Out)", SPDistributedCacheConstants.VelocityFirewallRuleTcpOutTranslatedNames);
			Microsoft.SharePoint.Administration.SPFirewallAssistant.EnableFirewallRules("@FirewallAPI.dll,-29502");
		}

		// Token: 0x06010E39 RID: 69177 RVA: 0x006892E0 File Offset: 0x006874E0
		internal static void HandleRenameForSPDistributedCacheSvcInstance(string oldServerName, string newServerName)
		{
			try
			{
				ULS.SendTraceTag(909898U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Renaming Old server name '{0}' to New server name '{1}'.", new object[] { oldServerName, newServerName });
				SPFarm local = SPFarm.Local;
				SPServer local2 = SPServer.Local;
				SPDistributedCacheService value = local.Services.GetValue<SPDistributedCacheService>(string.Empty);
				if (value != null)
				{
					SPDistributedCacheServiceInstance spdistributedCacheServiceInstance = local2.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>("");
					if (!(spdistributedCacheServiceInstance != null) || string.Compare(spdistributedCacheServiceInstance.HostName, newServerName, StringComparison.OrdinalIgnoreCase) != 0)
					{
						SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = value.SPDistributedCacheClusterInfoManager;
						string text = "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();
						SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(text);
						string dataSource = value.ConfigurationDatabase.ConnectionString.DataSource;
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
						sqlConnectionStringBuilder.DataSource = dataSource;
						spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString = sqlConnectionStringBuilder.ToString();
						spdistributedCacheClusterInfo.Update();
						spdistributedCacheServiceInstance = new SPDistributedCacheServiceInstance(newServerName.ToUpperInvariant(), string.Empty, local2, local.Services.GetValue<SPDistributedCacheService>(string.Empty));
						spdistributedCacheServiceInstance.Status = SPObjectStatus.Online;
						local2.ServiceInstances.Ensure(spdistributedCacheServiceInstance);
						spdistributedCacheServiceInstance.EnsureCacheHost(0);
						spdistributedCacheServiceInstance.Provision();
						Collection<CacheInfo> allCaches = SPVelocityPowerShellWrapper.GetAllCaches(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
						if (allCaches == null || allCaches.Count == 0)
						{
							SPDistributedCacheClusterConfigHelper.CreateSPDistributedItemContainers(spdistributedCacheClusterInfo.CacheConfigStorageLocation, spdistributedCacheClusterInfo.DistributedItemsContainersInfo, spdistributedCacheClusterInfo.HAEnabled);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909899U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while renaming  cache host. exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E3A RID: 69178 RVA: 0x006894C4 File Offset: 0x006876C4
		internal static bool ShouldUseDistributedCache()
		{
			bool flag = false;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey localMachine = Registry.LocalMachine)
					{
						using (RegistryKey registryKey = localMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
						{
							if (registryKey != null)
							{
								object value = registryKey.GetValue("DisableDistributedCacheForToken");
								if (value == null)
								{
									flag = true;
									ULS.SendTraceTag(909900U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is enabled.");
								}
								else
								{
									int num = (int)value;
									if (num == 1)
									{
										flag = false;
										ULS.SendTraceTag(909901U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is disabled.");
									}
									else
									{
										flag = true;
										ULS.SendTraceTag(909902U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is enabled.");
									}
								}
								registryKey.Close();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909903U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseDistributedCache Exception '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06010E3B RID: 69179 RVA: 0x006895EC File Offset: 0x006877EC
		internal static bool ShouldUseWeakRefCache()
		{
			bool flag = false;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey localMachine = Registry.LocalMachine)
					{
						using (RegistryKey registryKey = localMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
						{
							if (registryKey != null)
							{
								object value = registryKey.GetValue("DisableWeakRefCacheForToken");
								if (value == null)
								{
									flag = true;
									ULS.SendTraceTag(909904U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is enabled.");
								}
								else
								{
									int num = (int)value;
									if (num == 1)
									{
										flag = false;
										ULS.SendTraceTag(909905U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is disabled.");
									}
									else
									{
										flag = true;
										ULS.SendTraceTag(909906U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is enabled.");
									}
								}
								registryKey.Close();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909907U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseWeakRefCache Exception '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06010E3C RID: 69180 RVA: 0x00689714 File Offset: 0x00687914
		internal static bool ShouldUseDistributedCacheLocks()
		{
			bool flag = false;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey localMachine = Registry.LocalMachine)
					{
						using (RegistryKey registryKey = localMachine.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
						{
							if (registryKey != null)
							{
								object value = registryKey.GetValue("DisableDistributedCacheLocks");
								if (value == null)
								{
									flag = true;
									ULS.SendTraceTag(1951623U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are enabled.");
								}
								else
								{
									int num = (int)value;
									if (num == 1)
									{
										flag = false;
										ULS.SendTraceTag(1951624U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are disabled.");
									}
									else
									{
										flag = true;
										ULS.SendTraceTag(1951625U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are enabled.");
									}
								}
								registryKey.Close();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1951626U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseDistributedCacheLocks  Exception '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x17005366 RID: 21350
		// (get) Token: 0x06010E3D RID: 69181 RVA: 0x0068983C File Offset: 0x00687A3C
		public static string SPDistributedCacheClusterName
		{
			get
			{
				return "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();
			}
		}

		// Token: 0x06010E3E RID: 69182 RVA: 0x0068986C File Offset: 0x00687A6C
		internal static void GrantAccessToClientAccount(string account)
		{
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(909908U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
				throw new InvalidOperationException("SPDistributedCacheManager::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
			}
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (spdistributedCacheClusterInfo == null)
			{
				ULS.SendTraceTag(909909U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
				throw new InvalidOperationException("SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
			}
			SPVelocityPowerShellWrapper.GrantAccessToClientAccount(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
		}

		// Token: 0x06010E3F RID: 69183 RVA: 0x006898FC File Offset: 0x00687AFC
		internal static void RevokeAccessToClientAccount(string account)
		{
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(909910U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
				throw new InvalidOperationException("SPDistributedCacheManager::RevokeAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
			}
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (spdistributedCacheClusterInfo == null)
			{
				ULS.SendTraceTag(909911U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
				throw new InvalidOperationException("SPDistributedCacheHelper::RevokeAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
			}
			SPVelocityPowerShellWrapper.RevokeAccessToClientAccount(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
		}

		// Token: 0x17005367 RID: 21351
		// (get) Token: 0x06010E40 RID: 69184 RVA: 0x0068998C File Offset: 0x00687B8C
		internal static bool IsVelocityInstalled
		{
			get
			{
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\"))
						{
							if (registryKey == null)
							{
								ULS.SendTraceTag(83288U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.");
								return false;
							}
						}
						using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\"))
						{
							if (registryKey2 == null)
							{
								ULS.SendTraceTag(83289U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "could not find registry key '{0}'. Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.", new object[] { "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\" });
								return false;
							}
							object value = registryKey2.GetValue("DCA");
							if (value == null)
							{
								ULS.SendTraceTag(83290U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Cache Admin Component of AppFabric 1.1 for Windows Server not installed.");
								ULS.SendTraceTag(83291U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.");
								return false;
							}
							int num = (int)value;
							if (num != 1)
							{
								ULS.SendTraceTag(83292U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Cache Admin Component of AppFabric 1.1 for Windows Server is not installed.");
								return false;
							}
							object value2 = registryKey2.GetValue("DCS");
							if (value2 == null)
							{
								ULS.SendTraceTag(83293U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Service Component of AppFabric 1.1 for Windows Server is not installed.");
								return false;
							}
							int num2 = (int)value2;
							if (num2 != 1)
							{
								ULS.SendTraceTag(83294U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Service Component of AppFabric 1.1 for Windows Server is not installed.");
								return false;
							}
							object value3 = registryKey2.GetValue("DCC");
							if (value3 == null)
							{
								ULS.SendTraceTag(83295U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Client Component of AppFabric 1.1 for Windows Server is not installed.");
								return false;
							}
							int num3 = (int)value3;
							if (num3 != 1)
							{
								ULS.SendTraceTag(83296U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Client Component of AppFabric 1.1 for Windows Server is not installed.");
								return false;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(83297U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while reading AppFabric setup registry, exception '{0}'", new object[] { ex.ToString() });
					return false;
				}
				ULS.SendTraceTag(83298U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed properly");
				return true;
			}
		}

		// Token: 0x06010E41 RID: 69185 RVA: 0x00689C0C File Offset: 0x00687E0C
		internal static SPDistributedCacheServiceState GetVelocityServiceConfigStateForProvider(string provider)
		{
			SPDistributedCacheServiceState spdistributedCacheServiceState;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration"))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(83299U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Invalid state of the registry '{0}'", new object[] { "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration" });
							spdistributedCacheServiceState = SPDistributedCacheServiceState.Invalid;
						}
						else
						{
							object value = registryKey.GetValue("ServiceConfigured");
							if (value == null)
							{
								ULS.SendTraceTag(83328U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is in Invalid state.");
								spdistributedCacheServiceState = SPDistributedCacheServiceState.Invalid;
							}
							else
							{
								int num = (int)value;
								if (num == 1)
								{
									object value2 = registryKey.GetValue("Provider");
									string text = (string)value2;
									if (string.IsNullOrWhiteSpace(text))
									{
										spdistributedCacheServiceState = SPDistributedCacheServiceState.ReadyToConfigure;
									}
									else if (string.Compare(text, provider, StringComparison.OrdinalIgnoreCase) == 0)
									{
										ULS.SendTraceTag(83329U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is configured for SP Provider '{0}'.", new object[] { text });
										spdistributedCacheServiceState = SPDistributedCacheServiceState.ConfiguredForSPProvider;
									}
									else
									{
										ULS.SendTraceTag(83330U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is configured For a different Provider '{0}'.", new object[] { text });
										spdistributedCacheServiceState = SPDistributedCacheServiceState.ConfiguredForDifferentProvider;
									}
								}
								else
								{
									ULS.SendTraceTag(83331U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is ready to be configured.");
									spdistributedCacheServiceState = SPDistributedCacheServiceState.ReadyToConfigure;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83332U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while reading AppFabric cache Service registry, exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
			return spdistributedCacheServiceState;
		}

		// Token: 0x06010E42 RID: 69186 RVA: 0x00689DD8 File Offset: 0x00687FD8
		internal static void HandleDistributedCacheHostStop(string hostName)
		{
			ULS.SendTraceTag(1442056U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStop");
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
			if (spdistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442057U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop. cacheHostInfo is null for host '{0}'.", new object[] { hostName });
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					SPVelocityPowerShellWrapper.StopCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort);
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
					spdistributedCacheHostInfo.Update();
					goto IL_0168;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1442058U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop while starting locally. Exception: '{0}'.", new object[] { ex.ToString() });
					throw;
				}
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.StopCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort))
				{
					throw new InvalidOperationException("Failed to stop the cache host.");
				}
				spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
				spdistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1442059U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop. Exception: '{0}'.", new object[] { ex2.ToString() });
				throw;
			}
			IL_0168:
			ULS.SendTraceTag(1442060U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStop");
		}

		// Token: 0x06010E43 RID: 69187 RVA: 0x00689F8C File Offset: 0x0068818C
		internal static void HandleDistributedCacheHostStart(string hostName, bool bAccountChange)
		{
			ULS.SendTraceTag(1442061U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStart");
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
			if (spdistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442062U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. cacheHostInfo is null for host '{0}'.", new object[] { hostName });
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			if (spdistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
			{
				return;
			}
			SPWindowsServiceInstance.Enable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName, true);
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					if (bAccountChange)
					{
						SPVelocityPowerShellWrapper.EnsureCacheHostStart(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort);
					}
					else
					{
						SPVelocityPowerShellWrapper.StartCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort);
					}
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					spdistributedCacheHostInfo.Update();
					goto IL_0270;
				}
				catch (Exception ex)
				{
					DataCacheException ex2 = ex.InnerException as DataCacheException;
					if (ex2 != null)
					{
						if (ex2.ErrorCode == 12003 && ex2.SubStatus == -1)
						{
							spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
							spdistributedCacheHostInfo.Update();
						}
						goto IL_0270;
					}
					ULS.SendTraceTag(1442063U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart while starting locally. Exception: '{0}'.", new object[] { ex.ToString() });
					throw;
				}
			}
			try
			{
				if (bAccountChange)
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation.EnsureCacheHostStart(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort))
					{
						throw new InvalidOperationException("Failed to start the cache host.");
					}
				}
				else
				{
					SPAdministrationOperation administrationOperation2 = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation2.StartCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort))
					{
						throw new InvalidOperationException("Failed to start the cache host.");
					}
				}
				spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				spdistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				SPWindowsServiceInstance.Disable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName);
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			catch (Exception ex3)
			{
				DataCacheException ex4 = ex3.InnerException as DataCacheException;
				if (ex4 == null)
				{
					ULS.SendTraceTag(1442064U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. Exception: '{0}'.", new object[] { ex3.ToString() });
					throw;
				}
				if (ex4.ErrorCode == 12003 && ex4.SubStatus == -1)
				{
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					spdistributedCacheHostInfo.Update();
				}
			}
			IL_0270:
			ULS.SendTraceTag(1442065U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStart");
		}

		// Token: 0x06010E44 RID: 69188 RVA: 0x0068A248 File Offset: 0x00688448
		internal static void HandleDistributedCacheHostStartAfterAccountChange(string hostName)
		{
			ULS.SendTraceTag(1442066U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStart");
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
			if (spdistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442067U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. cacheHostInfo is null for host '{0}'.", new object[] { hostName });
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			if (spdistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
			{
				return;
			}
			SPWindowsServiceInstance.Enable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName, true);
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					SPVelocityPowerShellWrapper.EnsureCacheHostStart(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort);
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					spdistributedCacheHostInfo.Update();
					goto IL_01D0;
				}
				catch (Exception ex)
				{
					DataCacheException ex2 = ex.InnerException as DataCacheException;
					if (ex2 != null)
					{
						if (ex2.ErrorCode == 12003 && ex2.SubStatus == -1)
						{
							spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
							spdistributedCacheHostInfo.Update();
						}
						goto IL_01D0;
					}
					ULS.SendTraceTag(1442068U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart while starting locally. Exception: '{0}'.", new object[] { ex.ToString() });
					throw;
				}
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.StartCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort))
				{
					throw new InvalidOperationException("Failed to start the cache host.");
				}
				spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				spdistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				SPWindowsServiceInstance.Disable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName);
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			catch (Exception ex3)
			{
				SPWindowsServiceInstance.Disable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName);
				ULS.SendTraceTag(1442069U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. Exception: '{0}'.", new object[] { ex3.ToString() });
				throw;
			}
			IL_01D0:
			ULS.SendTraceTag(1442070U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStart");
		}

		// Token: 0x06010E45 RID: 69189 RVA: 0x0068A464 File Offset: 0x00688664
		internal static void HandleDistributedCacheHostAccountChanges(string hostName, string account)
		{
			try
			{
				ULS.SendTraceTag(1442071U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostAccountChanges.");
				SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStop(hostName);
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
				if (spdistributedCacheHostInfo == null)
				{
					ULS.SendTraceTag(1442072U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnCredentialsChange. cacheHostInfo is null for host '{0}'.", new object[] { hostName });
					throw new InvalidOperationException("cacheHostInfo is null");
				}
				SPVelocityPowerShellWrapper.UnregisterCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName);
				SPVelocityPowerShellWrapper.RemoveCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
				SPVelocityPowerShellWrapper.RegisterCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.ServiceAccount, spdistributedCacheHostInfo.CachePort, spdistributedCacheHostInfo.ClusterPort, spdistributedCacheHostInfo.ArbitrationPort, spdistributedCacheHostInfo.ReplicationPort, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CacheSizeInMB);
				SPVelocityPowerShellWrapper.AddCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
				SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStart(hostName, true);
				ULS.SendTraceTag(1442073U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostAccountChanges.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442074U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostAccountChanges. Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E46 RID: 69190 RVA: 0x0068A5E8 File Offset: 0x006887E8
		internal static void UpdateCacheHostAllowedVersions(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
		{
			try
			{
				SPVelocityPowerShellWrapper.UpdateCacheHostAllowedVersions(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, "3");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1624159U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in UpdateCacheHostAllowedVersions - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E47 RID: 69191 RVA: 0x0068A648 File Offset: 0x00688848
		internal static void FixIRIParsingSettings(string fullPath)
		{
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					if (File.Exists(fullPath))
					{
						ULS.SendTraceTag(1880203U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling FixIRIParsingSettings to fix File'{0}'.", new object[] { fullPath });
						bool flag = false;
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(fullPath);
						XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("uri");
						for (int i = elementsByTagName.Count - 1; i >= 0; i--)
						{
							flag = true;
							if (elementsByTagName[i].ParentNode != null)
							{
								elementsByTagName[i].ParentNode.RemoveChild(elementsByTagName[i]);
							}
						}
						if (flag)
						{
							xmlDocument.Save(fullPath);
							ULS.SendTraceTag(1880204U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: Successfully Fixed  File '{0}'.", new object[] { fullPath });
						}
						else
						{
							ULS.SendTraceTag(1880205U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: No need to fix File '{0}'.", new object[] { fullPath });
						}
					}
					else
					{
						ULS.SendTraceTag(1880206U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: file '{0} 'does not exists.", new object[] { fullPath });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1880207U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in FixIRIParsingSettings for file '{0}' - Exception '{1}'.", new object[]
				{
					fullPath,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010E48 RID: 69192 RVA: 0x0068A7DC File Offset: 0x006889DC
		internal static Collection<HostConfig> GetCacheHostConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
		{
			Collection<HostConfig> cacheHostConfig;
			try
			{
				cacheHostConfig = SPVelocityPowerShellWrapper.GetCacheHostConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878175U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheHostConfig - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return cacheHostConfig;
		}

		// Token: 0x06010E49 RID: 69193 RVA: 0x0068A844 File Offset: 0x00688A44
		internal static void SetCacheHostConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
		{
			try
			{
				SPVelocityPowerShellWrapper.SetCacheHostConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort, cacheHost.CacheSizeInMB);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2451659U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SetCacheHostConfig - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E4A RID: 69194 RVA: 0x0068A8B0 File Offset: 0x00688AB0
		internal static Collection<CacheConfig> GetCacheConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string cacheName)
		{
			Collection<CacheConfig> cacheConfig;
			try
			{
				cacheConfig = SPVelocityPowerShellWrapper.GetCacheConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878176U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheConfig - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return cacheConfig;
		}

		// Token: 0x06010E4B RID: 69195 RVA: 0x0068A910 File Offset: 0x00688B10
		internal static Collection<NamedCacheStats> GetCacheStatistics(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string cacheName)
		{
			Collection<NamedCacheStats> cacheStatistics;
			try
			{
				cacheStatistics = SPVelocityPowerShellWrapper.GetCacheStatistics(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878177U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheStatistics - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return cacheStatistics;
		}

		// Token: 0x06010E4C RID: 69196 RVA: 0x0068A970 File Offset: 0x00688B70
		internal static Collection<ClusterHealth> GetCacheClusterHealth(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
		{
			Collection<ClusterHealth> cacheClusterHealth;
			try
			{
				cacheClusterHealth = SPVelocityPowerShellWrapper.GetCacheClusterHealth(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878178U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheClusterHealth - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return cacheClusterHealth;
		}

		// Token: 0x06010E4D RID: 69197 RVA: 0x0068A9CC File Offset: 0x00688BCC
		internal static void SetServiceRecoveryOptionsToAlwaysRestartAfterFailure(string serviceName, uint resetFailureCountAfterSeconds, uint restartServiceAfterMs)
		{
			ULS.SendTraceTag(6321872U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering SetServiceRecoveryOptionsToAlwaysRestartAfterFailure");
			try
			{
				using (Process process = new Process())
				{
					ProcessStartInfo startInfo = process.StartInfo;
					startInfo.FileName = "sc";
					startInfo.WindowStyle = ProcessWindowStyle.Hidden;
					startInfo.Arguments = string.Format(CultureInfo.InvariantCulture, "failure \"{0}\" reset= {1} actions= restart/{2}", new object[] { serviceName, resetFailureCountAfterSeconds, restartServiceAfterMs });
					ULS.SendTraceTag(6321873U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Setting Recovery Options for service {0} : {1}.", new object[] { serviceName, startInfo.Arguments });
					process.Start();
					process.WaitForExit();
					int exitCode = process.ExitCode;
					if (exitCode != 0)
					{
						ULS.SendTraceTag(6321874U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unable to set the Recovery Options: sc.exe exitcode is {0}.", new object[] { exitCode });
					}
					ULS.SendTraceTag(6321875U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Executed SetServiceRecoveryOptionsToAlwaysRestartAfterFailure successfully.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6321876U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in SetServiceRecoveryOptionsToAlwaysRestartAfterFailure - Exception {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010E4E RID: 69198 RVA: 0x0068AB28 File Offset: 0x00688D28
		internal static void ReserveEphemeralPort(int portNo)
		{
			ULS.SendTraceTag(6337300U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering ReserveEphemeralPort");
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					List<string> list = null;
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\", true))
					{
						if (registryKey != null)
						{
							string[] array = (string[])registryKey.GetValue("ReservedPorts");
							list = new List<string>(array);
							string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { portNo, portNo });
							foreach (string text2 in list)
							{
								if (text2.Contains(text))
								{
									return;
								}
							}
							list.Add(text);
							registryKey.SetValue("ReservedPorts", list.ToArray());
							registryKey.Close();
						}
						else
						{
							ULS.SendTraceTag(6337301U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReserveEphemeralPort - unable to open the regkey {0}:", new object[] { "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\" });
						}
					}
				}
				ULS.SendTraceTag(6337302U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed ReserveEphemeralPort");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6337303U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReserveEphemeralPort - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E4F RID: 69199 RVA: 0x0068ACFC File Offset: 0x00688EFC
		internal static void ReservePortsForAppfabricCachingService()
		{
			ULS.SendTraceTag(6337304U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering ReservePortsForAppfabricCachingService");
			try
			{
				SPDistributedCacheClusterConfigHelper.ReserveEphemeralPort(22233);
				SPDistributedCacheClusterConfigHelper.ReserveEphemeralPort(22234);
				SPDistributedCacheClusterConfigHelper.ReserveEphemeralPort(22235);
				SPDistributedCacheClusterConfigHelper.ReserveEphemeralPort(22236);
				ULS.SendTraceTag(6337305U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed ReservePortsForAppfabricCachingService");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6337306U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReservePortsForAppfabricCachingService - Exception {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010E50 RID: 69200 RVA: 0x0068AD9C File Offset: 0x00688F9C
		internal static void EnsureSPDistributedItemContainer(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedItemsContainerInfo containerInfo, bool enableHA)
		{
			try
			{
				SPVelocityPowerShellWrapper.EnsureSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, containerInfo.Name, containerInfo.Attributes, enableHA);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20063494U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in EnsureSPDistributedItemContainer - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E51 RID: 69201 RVA: 0x0068AE04 File Offset: 0x00689004
		internal static bool TryEnablingBackgroundGC()
		{
			try
			{
				if (SPDistributedCacheClusterConfigHelper.IsBackgroundGCEnabled())
				{
					ULS.SendTraceTag(36538059U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "TryEnablingBackgroundGC: BackGroundGC is already enabled.");
					return true;
				}
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					string distributedCacheConfigFileLocation = SPDistributedCacheClusterConfigHelper.DistributedCacheConfigFileLocation;
					string text = Path.Combine(distributedCacheConfigFileLocation, "DistributedCacheService.exe.config");
					string text2 = DateTime.Now.ToString("MM_dd_yyyy-hh_mm_ss", CultureInfo.InvariantCulture);
					string text3 = "DistributedCacheService.exe.config_" + text2;
					string text4 = Path.Combine(distributedCacheConfigFileLocation, text3);
					File.Copy(text, text4, false);
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(text);
					XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("configuration");
					XmlElement xmlElement2 = (XmlElement)xmlDocument.SelectSingleNode("configuration/appSettings");
					if (xmlElement2 == null)
					{
						xmlElement2 = xmlDocument.CreateElement("appSettings");
						XmlElement xmlElement3 = xmlDocument.CreateElement("add");
						xmlElement3.SetAttribute("key", "backgroundGC");
						xmlElement3.SetAttribute("value", "true");
						xmlElement2.AppendChild(xmlElement3);
						xmlElement.AppendChild(xmlElement2);
					}
					else
					{
						XmlElement xmlElement4 = (XmlElement)xmlDocument.SelectSingleNode("configuration/appSettings/add[@key ='backgroundGC']");
						if (xmlElement4 == null)
						{
							xmlElement4 = xmlDocument.CreateElement("add");
							xmlElement2.AppendChild(xmlElement4);
						}
						xmlElement4.SetAttribute("key", "backgroundGC");
						xmlElement4.SetAttribute("value", "true");
					}
					xmlDocument.Save(text);
					ULS.SendTraceTag(36538060U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "TryEnablingBackgroundGC: Successfully enabled backgroundGC.");
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36538061U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "TryEnablingBackgroundGC failed with error: '{0}'", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06010E52 RID: 69202 RVA: 0x0068AFFC File Offset: 0x006891FC
		internal static bool IsBackgroundGCEnabled()
		{
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					string distributedCacheConfigFileLocation = SPDistributedCacheClusterConfigHelper.DistributedCacheConfigFileLocation;
					string text = Path.Combine(distributedCacheConfigFileLocation, "DistributedCacheService.exe.config");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(text);
					XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("configuration/appSettings/add[@key ='backgroundGC']");
					if (xmlElement != null && xmlElement.GetAttribute("key") == "backgroundGC" && xmlElement.GetAttribute("value") == "true")
					{
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36538062U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "IsBackgroundGCEnabled failed with error: '{0}'", new object[] { ex.ToString() });
			}
			return false;
		}
	}
}
