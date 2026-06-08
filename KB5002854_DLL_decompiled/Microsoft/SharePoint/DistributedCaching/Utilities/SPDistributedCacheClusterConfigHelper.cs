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

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

public static class SPDistributedCacheClusterConfigHelper
{
	internal static string DistributedCacheConfigFileLocation
	{
		get
		{
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\");
					if (registryKey == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "AppFabric caching components is not installed"));
					}
					return registryKey.GetValue("InstallPath").ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36538058u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "DistributedCacheConfigFileLocation failed with error: '{0}'", ex.ToString());
			}
			return string.Empty;
		}
	}

	public static string SPDistributedCacheClusterName => "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();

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
							ULS.SendTraceTag(83288u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.");
							return false;
						}
					}
					using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\");
					if (registryKey2 == null)
					{
						ULS.SendTraceTag(83289u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "could not find registry key '{0}'. Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.", "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\");
						return false;
					}
					object value = registryKey2.GetValue("DCA");
					if (value == null)
					{
						ULS.SendTraceTag(83290u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Cache Admin Component of AppFabric 1.1 for Windows Server not installed.");
						ULS.SendTraceTag(83291u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Please make sure that Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed.");
						return false;
					}
					int num = (int)value;
					if (num != 1)
					{
						ULS.SendTraceTag(83292u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Cache Admin Component of AppFabric 1.1 for Windows Server is not installed.");
						return false;
					}
					object value2 = registryKey2.GetValue("DCS");
					if (value2 == null)
					{
						ULS.SendTraceTag(83293u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Service Component of AppFabric 1.1 for Windows Server is not installed.");
						return false;
					}
					int num2 = (int)value2;
					if (num2 != 1)
					{
						ULS.SendTraceTag(83294u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Service Component of AppFabric 1.1 for Windows Server is not installed.");
						return false;
					}
					object value3 = registryKey2.GetValue("DCC");
					if (value3 == null)
					{
						ULS.SendTraceTag(83295u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Client Component of AppFabric 1.1 for Windows Server is not installed.");
						return false;
					}
					int num3 = (int)value3;
					if (num3 != 1)
					{
						ULS.SendTraceTag(83296u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Caching Client Component of AppFabric 1.1 for Windows Server is not installed.");
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83297u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while reading AppFabric setup registry, exception '{0}'", ex.ToString());
				return false;
			}
			ULS.SendTraceTag(83298u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Admin,Caching Service,Caching Client, components of AppFabric 1.1 for Windows Server are installed properly");
			return true;
		}
	}

	internal static bool IsCacheClusterInitialized(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
	{
		try
		{
			if (!SPVelocityPowerShellWrapper.IsCacheClusterIntialized(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString))
			{
				ULS.SendTraceTag(83271u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "AppFabric 1.1 for Windows Server is installed but cluster is not configured");
				return false;
			}
			ULS.SendTraceTag(83272u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "AppFabric 1.1 for Windows Server is installed and the cluster is configured");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83273u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in IsCacheClusterInitialized. Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void InitSPDistributedCacheCluster(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string size)
	{
		try
		{
			SPVelocityPowerShellWrapper.CreateNewCacheCluster(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, size);
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(6374287u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "InitSPDistributedCacheCluster - SPDistributedCacheClusterInfoManager is null.");
				throw new InvalidOperationException("InitSPDistributedCacheCluster - SPDistributedCacheClusterInfoManager is null.");
			}
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
			if (sPDistributedCacheClusterInfo == null)
			{
				ULS.SendTraceTag(6374288u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "InitSPDistributedCacheCluster - SPDistributedCacheClusterInfo is null.");
				throw new InvalidOperationException("InitSPDistributedCacheCluster - SPDistributedCacheClusterInfo is null.");
			}
			if (sPDistributedCacheClusterInfo.IsDataCacheSecurityEnabled)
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
			ULS.SendTraceTag(83277u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in InitSPDistributedCacheCluster Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void CreateSPDistributedCacheHost(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHostInfo)
	{
		SPDistributedCacheConfigurationStep sPDistributedCacheConfigurationStep = SPDistributedCacheConfigurationStep.None;
		try
		{
			switch (GetVelocityServiceConfigStateForProvider(cacheConfigStorageLocation.Provider))
			{
			case SPDistributedCacheServiceState.ReadyToConfigure:
				SPVelocityPowerShellWrapper.RegisterCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.ServiceAccount, cacheHostInfo.CachePort, cacheHostInfo.ClusterPort, cacheHostInfo.ArbitrationPort, cacheHostInfo.ReplicationPort, cacheHostInfo.HostName, cacheHostInfo.CacheSizeInMB);
				sPDistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.RegisterCacheHost;
				SPVelocityPowerShellWrapper.AddCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.ServiceAccount);
				sPDistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.AddCacheHost;
				SPVelocityPowerShellWrapper.AddCacheAdmin(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
				sPDistributedCacheConfigurationStep |= SPDistributedCacheConfigurationStep.AddCacheAdmin;
				break;
			case SPDistributedCacheServiceState.ConfiguredForSPProvider:
				ULS.SendTraceTag(83278u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed cache service is already configured for SP provider");
				break;
			default:
				throw new InvalidOperationException("distributed cache service is in invalid state");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83279u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in CreateSPDistributedCacheHost - Exception '{0}'.", ex.ToString());
			RollBack(cacheConfigStorageLocation, cacheHostInfo, sPDistributedCacheConfigurationStep);
			throw;
		}
	}

	private static void RollBack(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHostInfo, SPDistributedCacheConfigurationStep stepsToRollback)
	{
		try
		{
			if ((stepsToRollback & SPDistributedCacheConfigurationStep.RegisterCacheHost) == SPDistributedCacheConfigurationStep.RegisterCacheHost)
			{
				ULS.SendTraceTag(83280u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback registerCacheHost step.");
				SPVelocityPowerShellWrapper.UnregisterCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHostInfo.HostName);
			}
			if ((stepsToRollback & SPDistributedCacheConfigurationStep.AddCacheHost) == SPDistributedCacheConfigurationStep.AddCacheHost)
			{
				ULS.SendTraceTag(83281u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback AddCacheHost step.");
				SPVelocityPowerShellWrapper.RemoveCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
			}
			if ((stepsToRollback & SPDistributedCacheConfigurationStep.AddCacheAdmin) == SPDistributedCacheConfigurationStep.AddCacheAdmin)
			{
				ULS.SendTraceTag(83282u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Rollback AddCacheAdmin step.");
				SPVelocityPowerShellWrapper.RemoveCacheAdmin(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83283u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Rollback of cache host - Exception '{0}' ", ex.ToString());
			throw;
		}
		finally
		{
			CleanUpRegistry();
		}
	}

	internal static void StartSPDistributedCacheHost(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
	{
		try
		{
			SPVelocityPowerShellWrapper.StartCacheHost(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83284u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in StartSPCacheHost - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void CreateSPDistributedItemContainers(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedItemsContainerCollection itemsContainerInfoCollection, bool enableHA)
	{
		List<string> list = new List<string>();
		try
		{
			foreach (SPDistributedItemsContainerInfo item in itemsContainerInfoCollection)
			{
				list.Add(item.Name);
				SPVelocityPowerShellWrapper.CreateSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, item.Name, item.Attributes, enableHA);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83285u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in CreateSPDistributedItemContainers - Exception '{0}'.", ex.ToString());
			RollBackSPDistributedItemContainers(cacheConfigStorageLocation, list);
			throw;
		}
	}

	private static void RollBackSPDistributedItemContainers(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, List<string> itemContainersToRollBack)
	{
		try
		{
			foreach (string item in itemContainersToRollBack)
			{
				SPVelocityPowerShellWrapper.RemoveSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83286u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in RollBackSPDistributedItemContainers - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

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
				RemoveCustomProviderSettingsFromRegistry();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83287u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in RemoveSPDistributedCacheHost - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static bool EnableHA()
	{
		SPKernel32.OSVersionAndEditionInfo oSEdition = SPKernel32.GetOSEdition();
		if (oSEdition.MajorVersion >= 6)
		{
			switch (oSEdition.Edition)
			{
			case 8:
			case 10:
			case 12:
			case 14:
			case 37:
			case 38:
			case 39:
			case 41:
				return true;
			default:
				return false;
			}
		}
		return false;
	}

	internal static void UpdateRegistryKeyPermissions()
	{
		using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
		{
			using RegistryKey registryKey = Registry.LocalMachine;
			using RegistryKey registryKey2 = registryKey.OpenSubKey(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, writable: true);
			if (registryKey2 != null)
			{
				RegistrySecurity accessControl = registryKey2.GetAccessControl();
				accessControl.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				registryKey2.SetAccessControl(accessControl);
				registryKey2.Close();
				ULS.SendTraceTag(909890u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully updated the permissions config registry.");
			}
		}
	}

	internal static void UpdateRemoteAccessRegistryKeyPermission()
	{
		string subkey = "SYSTEM\\CurrentControlSet\\Control\\SecurePipeServers\\winreg\\";
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subkey);
				if (registryKey == null)
				{
					ULS.SendTraceTag(509089870u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Fail to create winreg registry key.");
					throw new InvalidOperationException("Fail to create winreg registry key.");
				}
				RegistrySecurity accessControl = registryKey.GetAccessControl();
				accessControl.AddAccessRule(new RegistryAccessRule(SPServer.UserProcessGroup, RegistryRights.ExecuteKey, AccessControlType.Allow));
				registryKey.SetAccessControl(accessControl);
				registryKey.Close();
				ULS.SendTraceTag(509101838u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully grant WSS_WPG read permission to winreg.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(509101837u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
		}
	}

	internal static void EnsureCustomProviderSettingsToRegistry()
	{
		ULS.SendTraceTag(262947u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering PushCustomProviderSettingsToRegistry");
		string text = "SPDistributedCacheClusterProvider";
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\", writable: true);
				if (registryKey == null)
				{
					ULS.SendTraceTag(262976u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Invalid AppFabric registry '{0}'", "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\");
					throw new InvalidOperationException("Invalid AppFabric registry");
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.DistributedCaching.Utilities.SPDistributedCacheClusterCustomProvider, Microsoft.SharePoint, Version={0}.0.0.0, Culture=neutral, PublicKeyToken={1}", new object[2] { "16", "71e9bce111e9429c" });
				using (RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: true))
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
			ULS.SendTraceTag(262977u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed PushCustomProviderSettingsToRegistry");
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(262978u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
			throw;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(262979u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex2.ToString());
			throw;
		}
		ULS.SendTraceTag(262980u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting PushCustomProviderSettingsToRegistry");
	}

	internal static void CleanUpRegistry()
	{
		ULS.SendTraceTag(2365313u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering CleanUpRegistry");
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration", writable: true);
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
			ULS.SendTraceTag(2365314u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed CleanUpRegistry");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2365315u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
		}
		ULS.SendTraceTag(2365316u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting CleanUpRegistry");
	}

	internal static void RemoveCustomProviderSettingsFromRegistry()
	{
		ULS.SendTraceTag(909891u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering RemoveCustomProviderSettingsFromRegistry");
		string subkey = "SPDistributedCacheClusterProvider";
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\", writable: true);
				if (registryKey == null)
				{
					ULS.SendTraceTag(909892u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Invalid AppFabric registry '{0}'", "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\");
					throw new InvalidOperationException("Invalid AppFabric registry");
				}
				registryKey.DeleteSubKey(subkey, throwOnMissingSubKey: false);
				registryKey.Close();
			}
			ULS.SendTraceTag(909893u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed RemoveCustomProviderSettingsFromRegistry");
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(909894u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex.ToString());
			throw;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(909895u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, ex2.ToString());
			throw;
		}
		ULS.SendTraceTag(909896u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting RemoveCustomProviderSettingsFromRegistry");
	}

	internal static IdentityType GetIdentityType(string username)
	{
		SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(username);
		if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
		{
			return IdentityType.LocalService;
		}
		if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
		{
			return IdentityType.LocalSystem;
		}
		if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			return IdentityType.NetworkService;
		}
		return IdentityType.SpecificUser;
	}

	internal static void SetServiceStartUpModeToAuto(string serviceName, string startMode)
	{
		ULS.SendTraceTag(299151u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SetServiceStartUpModeToAuto");
		string queryString = string.Format(CultureInfo.InvariantCulture, "SELECT * FROM Win32_Service WHERE Name = '{0}'", new object[1] { serviceName });
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString);
			if (managementObjectSearcher == null)
			{
				return;
			}
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				ManagementBaseObject methodParameters = item.GetMethodParameters("ChangeStartMode");
				methodParameters["startmode"] = startMode;
				ManagementBaseObject managementBaseObject = item.InvokeMethod("ChangeStartMode", methodParameters, null);
				if (Convert.ToUInt16(managementBaseObject.Properties["ReturnValue"].Value, CultureInfo.InvariantCulture) == 0)
				{
					ULS.SendTraceTag(299152u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully updated service startup mode.");
				}
				else
				{
					ULS.SendTraceTag(299153u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unable to update service startup mode.");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(299154u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in SetServiceStartUpModeToAuto - Exception {0}.", ex.ToString());
		}
	}

	internal static void EnableFirewallRules()
	{
		SPFirewallAssistant.EnableFirewallRule("AppFabric Caching Service (TCP-In)", SPDistributedCacheConstants.VelocityFirewallRuleTcpInTranslatedNames);
		SPFirewallAssistant.EnableFirewallRule("AppFabric Caching Service (TCP-Out)", SPDistributedCacheConstants.VelocityFirewallRuleTcpOutTranslatedNames);
		SPFirewallAssistant.EnableFirewallRules("@FirewallAPI.dll,-29502");
	}

	internal static void HandleRenameForSPDistributedCacheSvcInstance(string oldServerName, string newServerName)
	{
		try
		{
			ULS.SendTraceTag(909898u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Renaming Old server name '{0}' to New server name '{1}'.", oldServerName, newServerName);
			SPFarm local = SPFarm.Local;
			SPServer local2 = SPServer.Local;
			SPDistributedCacheService value = local.Services.GetValue<SPDistributedCacheService>(string.Empty);
			if (!(value != null))
			{
				return;
			}
			SPDistributedCacheServiceInstance value2 = local2.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>("");
			if (!(value2 != null) || string.Compare(value2.HostName, newServerName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = value.SPDistributedCacheClusterInfoManager;
				string clusterName = "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();
				SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = sPDistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(clusterName);
				string dataSource = value.ConfigurationDatabase.ConnectionString.DataSource;
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
				sqlConnectionStringBuilder.DataSource = dataSource;
				sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString = sqlConnectionStringBuilder.ToString();
				sPDistributedCacheClusterInfo.Update();
				value2 = new SPDistributedCacheServiceInstance(newServerName.ToUpperInvariant(), string.Empty, local2, local.Services.GetValue<SPDistributedCacheService>(string.Empty));
				value2.Status = SPObjectStatus.Online;
				local2.ServiceInstances.Ensure(value2);
				value2.EnsureCacheHost();
				value2.Provision();
				Collection<CacheInfo> allCaches = SPVelocityPowerShellWrapper.GetAllCaches(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
				if (allCaches == null || allCaches.Count == 0)
				{
					CreateSPDistributedItemContainers(sPDistributedCacheClusterInfo.CacheConfigStorageLocation, sPDistributedCacheClusterInfo.DistributedItemsContainersInfo, sPDistributedCacheClusterInfo.HAEnabled);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909899u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while renaming  cache host. exception '{0}'", ex.ToString());
			throw;
		}
	}

	internal static bool ShouldUseDistributedCache()
	{
		bool result = false;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine;
				using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				if (registryKey2 != null)
				{
					object value = registryKey2.GetValue("DisableDistributedCacheForToken");
					if (value == null)
					{
						result = true;
						ULS.SendTraceTag(909900u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is enabled.");
					}
					else
					{
						int num = (int)value;
						if (num == 1)
						{
							result = false;
							ULS.SendTraceTag(909901u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is disabled.");
						}
						else
						{
							result = true;
							ULS.SendTraceTag(909902u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Distributed Caching is enabled.");
						}
					}
					registryKey2.Close();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909903u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseDistributedCache Exception '{0}'.", ex.ToString());
		}
		return result;
	}

	internal static bool ShouldUseWeakRefCache()
	{
		bool result = false;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine;
				using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				if (registryKey2 != null)
				{
					object value = registryKey2.GetValue("DisableWeakRefCacheForToken");
					if (value == null)
					{
						result = true;
						ULS.SendTraceTag(909904u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is enabled.");
					}
					else
					{
						int num = (int)value;
						if (num == 1)
						{
							result = false;
							ULS.SendTraceTag(909905u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is disabled.");
						}
						else
						{
							result = true;
							ULS.SendTraceTag(909906u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "WeakRefCache is enabled.");
						}
					}
					registryKey2.Close();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909907u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseWeakRefCache Exception '{0}'.", ex.ToString());
		}
		return result;
	}

	internal static bool ShouldUseDistributedCacheLocks()
	{
		bool result = false;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine;
				using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				if (registryKey2 != null)
				{
					object value = registryKey2.GetValue("DisableDistributedCacheLocks");
					if (value == null)
					{
						result = true;
						ULS.SendTraceTag(1951623u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are enabled.");
					}
					else
					{
						int num = (int)value;
						if (num == 1)
						{
							result = false;
							ULS.SendTraceTag(1951624u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are disabled.");
						}
						else
						{
							result = true;
							ULS.SendTraceTag(1951625u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheLocks are enabled.");
						}
					}
					registryKey2.Close();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1951626u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ShouldUseDistributedCacheLocks  Exception '{0}'.", ex.ToString());
		}
		return result;
	}

	internal static void GrantAccessToClientAccount(string account)
	{
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		if (local == null)
		{
			ULS.SendTraceTag(909908u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
			throw new InvalidOperationException("SPDistributedCacheManager::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
		}
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
		if (sPDistributedCacheClusterInfo == null)
		{
			ULS.SendTraceTag(909909u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
			throw new InvalidOperationException("SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
		}
		SPVelocityPowerShellWrapper.GrantAccessToClientAccount(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
	}

	internal static void RevokeAccessToClientAccount(string account)
	{
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		if (local == null)
		{
			ULS.SendTraceTag(909910u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
			throw new InvalidOperationException("SPDistributedCacheManager::RevokeAccessToClientAccount - SPDistributedCacheClusterInfoManager is null.");
		}
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
		if (sPDistributedCacheClusterInfo == null)
		{
			ULS.SendTraceTag(909911u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheHelper::GrantAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
			throw new InvalidOperationException("SPDistributedCacheHelper::RevokeAccessToClientAccount - SPDistributedCacheClusterInfo is null.");
		}
		SPVelocityPowerShellWrapper.RevokeAccessToClientAccount(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
	}

	internal static SPDistributedCacheServiceState GetVelocityServiceConfigStateForProvider(string provider)
	{
		try
		{
			int num = 0;
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration");
				if (registryKey == null)
				{
					ULS.SendTraceTag(83299u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Invalid state of the registry '{0}'", "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration");
					return SPDistributedCacheServiceState.Invalid;
				}
				object value = registryKey.GetValue("ServiceConfigured");
				if (value == null)
				{
					ULS.SendTraceTag(83328u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is in Invalid state.");
					return SPDistributedCacheServiceState.Invalid;
				}
				num = (int)value;
				if (num == 1)
				{
					object value2 = registryKey.GetValue("Provider");
					string text = (string)value2;
					if (string.IsNullOrWhiteSpace(text))
					{
						return SPDistributedCacheServiceState.ReadyToConfigure;
					}
					if (string.Compare(text, provider, StringComparison.OrdinalIgnoreCase) == 0)
					{
						ULS.SendTraceTag(83329u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is configured for SP Provider '{0}'.", text);
						return SPDistributedCacheServiceState.ConfiguredForSPProvider;
					}
					ULS.SendTraceTag(83330u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is configured For a different Provider '{0}'.", text);
					return SPDistributedCacheServiceState.ConfiguredForDifferentProvider;
				}
				ULS.SendTraceTag(83331u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Service is ready to be configured.");
				return SPDistributedCacheServiceState.ReadyToConfigure;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83332u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while reading AppFabric cache Service registry, exception '{0}'", ex.ToString());
			throw;
		}
	}

	internal static void HandleDistributedCacheHostStop(string hostName)
	{
		ULS.SendTraceTag(1442056u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStop");
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
		SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
		if (sPDistributedCacheHostInfo == null)
		{
			ULS.SendTraceTag(1442057u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop. cacheHostInfo is null for host '{0}'.", hostName);
			throw new InvalidOperationException("cacheHostInfo is null");
		}
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				SPVelocityPowerShellWrapper.StopCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort);
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
				sPDistributedCacheHostInfo.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442058u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop while starting locally. Exception: '{0}'.", ex.ToString());
				throw;
			}
		}
		else
		{
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.StopCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort))
				{
					throw new InvalidOperationException("Failed to stop the cache host.");
				}
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
				sPDistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1442059u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStop. Exception: '{0}'.", ex3.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(1442060u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStop");
	}

	internal static void HandleDistributedCacheHostStart(string hostName, bool bAccountChange)
	{
		ULS.SendTraceTag(1442061u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStart");
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
		SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
		if (sPDistributedCacheHostInfo == null)
		{
			ULS.SendTraceTag(1442062u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. cacheHostInfo is null for host '{0}'.", hostName);
			throw new InvalidOperationException("cacheHostInfo is null");
		}
		if (sPDistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
		{
			return;
		}
		SPWindowsServiceInstance.Enable(SPConstants.CacheServiceName, autoStart: true);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				if (bAccountChange)
				{
					SPVelocityPowerShellWrapper.EnsureCacheHostStart(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort);
				}
				else
				{
					SPVelocityPowerShellWrapper.StartCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort);
				}
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				sPDistributedCacheHostInfo.Update();
			}
			catch (Exception ex)
			{
				Exception innerException = ex.InnerException;
				DataCacheException ex2 = (DataCacheException)(object)((innerException is DataCacheException) ? innerException : null);
				if (ex2 == null)
				{
					ULS.SendTraceTag(1442063u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart while starting locally. Exception: '{0}'.", ex.ToString());
					throw;
				}
				if (ex2.ErrorCode == 12003 && ex2.SubStatus == -1)
				{
					sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					sPDistributedCacheHostInfo.Update();
				}
			}
		}
		else
		{
			try
			{
				if (bAccountChange)
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation.EnsureCacheHostStart(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort))
					{
						throw new InvalidOperationException("Failed to start the cache host.");
					}
				}
				else
				{
					SPAdministrationOperation administrationOperation2 = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation2.StartCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort))
					{
						throw new InvalidOperationException("Failed to start the cache host.");
					}
				}
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				sPDistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				SPWindowsServiceInstance.Disable(SPConstants.CacheServiceName);
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
			catch (Exception ex4)
			{
				Exception innerException2 = ex4.InnerException;
				DataCacheException ex5 = (DataCacheException)(object)((innerException2 is DataCacheException) ? innerException2 : null);
				if (ex5 == null)
				{
					ULS.SendTraceTag(1442064u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. Exception: '{0}'.", ex4.ToString());
					throw;
				}
				if (ex5.ErrorCode == 12003 && ex5.SubStatus == -1)
				{
					sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					sPDistributedCacheHostInfo.Update();
				}
			}
		}
		ULS.SendTraceTag(1442065u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStart");
	}

	internal static void HandleDistributedCacheHostStartAfterAccountChange(string hostName)
	{
		ULS.SendTraceTag(1442066u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostStart");
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
		SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
		if (sPDistributedCacheHostInfo == null)
		{
			ULS.SendTraceTag(1442067u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. cacheHostInfo is null for host '{0}'.", hostName);
			throw new InvalidOperationException("cacheHostInfo is null");
		}
		if (sPDistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
		{
			return;
		}
		SPWindowsServiceInstance.Enable(SPConstants.CacheServiceName, autoStart: true);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				SPVelocityPowerShellWrapper.EnsureCacheHostStart(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort);
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				sPDistributedCacheHostInfo.Update();
			}
			catch (Exception ex)
			{
				Exception innerException = ex.InnerException;
				DataCacheException ex2 = (DataCacheException)(object)((innerException is DataCacheException) ? innerException : null);
				if (ex2 == null)
				{
					ULS.SendTraceTag(1442068u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart while starting locally. Exception: '{0}'.", ex.ToString());
					throw;
				}
				if (ex2.ErrorCode == 12003 && ex2.SubStatus == -1)
				{
					sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					sPDistributedCacheHostInfo.Update();
				}
			}
		}
		else
		{
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.StartCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort))
				{
					throw new InvalidOperationException("Failed to start the cache host.");
				}
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				sPDistributedCacheHostInfo.Update();
			}
			catch (RemotingException)
			{
				SPWindowsServiceInstance.Disable(SPConstants.CacheServiceName);
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
			catch (Exception ex4)
			{
				SPWindowsServiceInstance.Disable(SPConstants.CacheServiceName);
				ULS.SendTraceTag(1442069u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostStart. Exception: '{0}'.", ex4.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(1442070u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostStart");
	}

	internal static void HandleDistributedCacheHostAccountChanges(string hostName, string account)
	{
		try
		{
			ULS.SendTraceTag(1442071u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering HandleDistributedCacheHostAccountChanges.");
			HandleDistributedCacheHostStop(hostName);
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(hostName);
			if (sPDistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442072u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnCredentialsChange. cacheHostInfo is null for host '{0}'.", hostName);
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			SPVelocityPowerShellWrapper.UnregisterCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName);
			SPVelocityPowerShellWrapper.RemoveCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
			SPVelocityPowerShellWrapper.RegisterCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.ServiceAccount, sPDistributedCacheHostInfo.CachePort, sPDistributedCacheHostInfo.ClusterPort, sPDistributedCacheHostInfo.ArbitrationPort, sPDistributedCacheHostInfo.ReplicationPort, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CacheSizeInMB);
			SPVelocityPowerShellWrapper.AddCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, account);
			HandleDistributedCacheHostStart(hostName, bAccountChange: true);
			ULS.SendTraceTag(1442073u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting HandleDistributedCacheHostAccountChanges.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442074u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in HandleDistributedCacheHostAccountChanges. Exception '{0}'", ex.ToString());
			throw;
		}
	}

	internal static void UpdateCacheHostAllowedVersions(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
	{
		try
		{
			SPVelocityPowerShellWrapper.UpdateCacheHostAllowedVersions(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, "3");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1624159u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in UpdateCacheHostAllowedVersions - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void FixIRIParsingSettings(string fullPath)
	{
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				if (File.Exists(fullPath))
				{
					ULS.SendTraceTag(1880203u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling FixIRIParsingSettings to fix File'{0}'.", fullPath);
					bool flag = false;
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(fullPath);
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("uri");
					for (int num = elementsByTagName.Count - 1; num >= 0; num--)
					{
						flag = true;
						if (elementsByTagName[num].ParentNode != null)
						{
							elementsByTagName[num].ParentNode.RemoveChild(elementsByTagName[num]);
						}
					}
					if (flag)
					{
						xmlDocument.Save(fullPath);
						ULS.SendTraceTag(1880204u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: Successfully Fixed  File '{0}'.", fullPath);
					}
					else
					{
						ULS.SendTraceTag(1880205u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: No need to fix File '{0}'.", fullPath);
					}
				}
				else
				{
					ULS.SendTraceTag(1880206u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "FixIRIParsingSettings:: file '{0} 'does not exists.", fullPath);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1880207u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in FixIRIParsingSettings for file '{0}' - Exception '{1}'.", fullPath, ex.ToString());
		}
	}

	internal static Collection<HostConfig> GetCacheHostConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
	{
		try
		{
			return SPVelocityPowerShellWrapper.GetCacheHostConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1878175u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheHostConfig - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void SetCacheHostConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedCacheHostInfo cacheHost)
	{
		try
		{
			SPVelocityPowerShellWrapper.SetCacheHostConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheHost.HostName, cacheHost.CachePort, cacheHost.CacheSizeInMB);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2451659u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SetCacheHostConfig - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static Collection<CacheConfig> GetCacheConfig(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string cacheName)
	{
		try
		{
			return SPVelocityPowerShellWrapper.GetCacheConfig(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1878176u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheConfig - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static Collection<NamedCacheStats> GetCacheStatistics(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, string cacheName)
	{
		try
		{
			return SPVelocityPowerShellWrapper.GetCacheStatistics(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, cacheName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1878177u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheStatistics - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static Collection<ClusterHealth> GetCacheClusterHealth(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation)
	{
		try
		{
			return SPVelocityPowerShellWrapper.GetCacheClusterHealth(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1878178u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in GetCacheClusterHealth - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static void SetServiceRecoveryOptionsToAlwaysRestartAfterFailure(string serviceName, uint resetFailureCountAfterSeconds, uint restartServiceAfterMs)
	{
		ULS.SendTraceTag(6321872u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering SetServiceRecoveryOptionsToAlwaysRestartAfterFailure");
		int num = -1;
		try
		{
			using Process process = new Process();
			ProcessStartInfo startInfo = process.StartInfo;
			startInfo.FileName = "sc";
			startInfo.WindowStyle = ProcessWindowStyle.Hidden;
			startInfo.Arguments = string.Format(CultureInfo.InvariantCulture, "failure \"{0}\" reset= {1} actions= restart/{2}", new object[3] { serviceName, resetFailureCountAfterSeconds, restartServiceAfterMs });
			ULS.SendTraceTag(6321873u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Setting Recovery Options for service {0} : {1}.", serviceName, startInfo.Arguments);
			process.Start();
			process.WaitForExit();
			num = process.ExitCode;
			if (num != 0)
			{
				ULS.SendTraceTag(6321874u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unable to set the Recovery Options: sc.exe exitcode is {0}.", num);
			}
			ULS.SendTraceTag(6321875u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Executed SetServiceRecoveryOptionsToAlwaysRestartAfterFailure successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6321876u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in SetServiceRecoveryOptionsToAlwaysRestartAfterFailure - Exception {0}.", ex.ToString());
		}
	}

	internal static void ReserveEphemeralPort(int portNo)
	{
		ULS.SendTraceTag(6337300u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering ReserveEphemeralPort");
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				List<string> list = null;
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\", writable: true);
				if (registryKey != null)
				{
					string[] collection = (string[])registryKey.GetValue("ReservedPorts");
					list = new List<string>(collection);
					string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { portNo, portNo });
					foreach (string item in list)
					{
						if (item.Contains(text))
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
					ULS.SendTraceTag(6337301u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReserveEphemeralPort - unable to open the regkey {0}:", "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\");
				}
			}
			ULS.SendTraceTag(6337302u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed ReserveEphemeralPort");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6337303u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReserveEphemeralPort - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal static void ReservePortsForAppfabricCachingService()
	{
		ULS.SendTraceTag(6337304u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Entering ReservePortsForAppfabricCachingService");
		try
		{
			ReserveEphemeralPort(22233);
			ReserveEphemeralPort(22234);
			ReserveEphemeralPort(22235);
			ReserveEphemeralPort(22236);
			ULS.SendTraceTag(6337305u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed ReservePortsForAppfabricCachingService");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6337306u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in ReservePortsForAppfabricCachingService - Exception {0}.", ex.ToString());
		}
	}

	internal static void EnsureSPDistributedItemContainer(SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation, SPDistributedItemsContainerInfo containerInfo, bool enableHA)
	{
		try
		{
			SPVelocityPowerShellWrapper.EnsureSPDistributedItemContainer(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString, containerInfo.Name, containerInfo.Attributes, enableHA);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20063494u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occured in EnsureSPDistributedItemContainer - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static bool TryEnablingBackgroundGC()
	{
		try
		{
			if (IsBackgroundGCEnabled())
			{
				ULS.SendTraceTag(36538059u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "TryEnablingBackgroundGC: BackGroundGC is already enabled.");
				return true;
			}
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				string distributedCacheConfigFileLocation = DistributedCacheConfigFileLocation;
				string text = Path.Combine(distributedCacheConfigFileLocation, "DistributedCacheService.exe.config");
				string text2 = DateTime.Now.ToString("MM_dd_yyyy-hh_mm_ss", CultureInfo.InvariantCulture);
				string path = "DistributedCacheService.exe.config_" + text2;
				string destFileName = Path.Combine(distributedCacheConfigFileLocation, path);
				File.Copy(text, destFileName, overwrite: false);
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
				ULS.SendTraceTag(36538060u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "TryEnablingBackgroundGC: Successfully enabled backgroundGC.");
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36538061u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "TryEnablingBackgroundGC failed with error: '{0}'", ex.ToString());
		}
		return false;
	}

	internal static bool IsBackgroundGCEnabled()
	{
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				string distributedCacheConfigFileLocation = DistributedCacheConfigFileLocation;
				string filename = Path.Combine(distributedCacheConfigFileLocation, "DistributedCacheService.exe.config");
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(filename);
				XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("configuration/appSettings/add[@key ='backgroundGC']");
				if (xmlElement != null && xmlElement.GetAttribute("key") == "backgroundGC" && xmlElement.GetAttribute("value") == "true")
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36538062u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "IsBackgroundGCEnabled failed with error: '{0}'", ex.ToString());
		}
		return false;
	}
}
