using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("E77AAF47-3CAC-4001-BC6B-5BCCB6486318")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public sealed class SPServer : SPPersistedUpgradableObject
{
	private const string c_strVssAccessControlPath = "SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl";

	private static Guid s_RegistryServerId;

	private static int? s_RegistryEncodedServerId;

	private static string s_DomainName;

	private int m_PartitionBucketId;

	[Persisted]
	private SPServerRole m_ServerRole;

	[Persisted]
	private bool m_autoUpdateEnabled;

	[Persisted]
	private int m_EncodedServerId = int.MaxValue;

	[Persisted]
	private uint m_CacheHostApproachingThrottlingThresholdPercentage = 85u;

	[Persisted]
	private bool m_IsSqlAzureSet;

	[Persisted]
	private bool m_IsSqlAzure;

	private Lazy<Dictionary<string, string>> m_RoleDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private Dictionary<string, string> RoleDetails => m_RoleDetails.Value;

	internal bool AutoUpdateEnabled
	{
		get
		{
			return m_autoUpdateEnabled;
		}
		set
		{
			m_autoUpdateEnabled = value;
		}
	}

	public string Address
	{
		get
		{
			return Name;
		}
		set
		{
			ValidateAddress(value);
			foreach (SPServiceInstance serviceInstance in ServiceInstances)
			{
				SPDatabaseServiceInstance sPDatabaseServiceInstance = serviceInstance as SPDatabaseServiceInstance;
				if (!(sPDatabaseServiceInstance != null))
				{
					continue;
				}
				foreach (SPDatabase database in sPDatabaseServiceInstance.Databases)
				{
					database.InvalidateConnectionString();
				}
			}
			Name = value;
		}
	}

	public bool IsSqlAzure
	{
		get
		{
			if (m_IsSqlAzureSet)
			{
				return m_IsSqlAzure;
			}
			ULS.SendTraceTag(959657572u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server {0} don't know if it is SQL Azure server or not, we should set if the server is SQL Azure or not when we are here.", Name);
			m_IsSqlAzure = false;
			foreach (SPServiceInstance serviceInstance in ServiceInstances)
			{
				try
				{
					SPDatabaseServiceInstance sPDatabaseServiceInstance = serviceInstance as SPDatabaseServiceInstance;
					if (!(sPDatabaseServiceInstance != null))
					{
						continue;
					}
					m_IsSqlAzure = true;
					using IEnumerator<SPDatabase> enumerator2 = sPDatabaseServiceInstance.Databases.GetEnumerator();
					if (enumerator2.MoveNext())
					{
						SPDatabase current2 = enumerator2.Current;
						m_IsSqlAzure = current2.SqlSession.IsSqlAzure;
					}
				}
				catch
				{
				}
			}
			m_IsSqlAzureSet = true;
			return m_IsSqlAzure;
		}
		set
		{
			if (m_IsSqlAzure != value)
			{
				m_IsSqlAzure = value;
			}
			if (!m_IsSqlAzureSet)
			{
				m_IsSqlAzureSet = true;
			}
		}
	}

	public static SPServer Local
	{
		get
		{
			Guid registryServerId = RegistryServerId;
			if (registryServerId == Guid.Empty || SPFarm.Local == null)
			{
				return null;
			}
			return SPFarm.Local.Servers[registryServerId];
		}
	}

	public int EncodedServerId
	{
		get
		{
			return m_EncodedServerId;
		}
		internal set
		{
			m_EncodedServerId = value;
		}
	}

	public uint CacheHostApproachingThrottlingThresholdPercentage
	{
		get
		{
			return m_CacheHostApproachingThrottlingThresholdPercentage;
		}
		set
		{
			if (value == 0 || value >= 100)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "value should be between 0 and 100"));
			}
			m_CacheHostApproachingThrottlingThresholdPercentage = value;
		}
	}

	internal static SPServer LocalOrThrow
	{
		get
		{
			SPServer local = Local;
			if (null == local)
			{
				throw new SPException(SPResource.GetString("FarmNotFoundExceptionMessage"));
			}
			return local;
		}
	}

	public SPServiceInstanceCollection ServiceInstances => new SPServiceInstanceCollection(this);

	internal static string Domain
	{
		get
		{
			if (s_DomainName == null)
			{
				using DirectoryEntry directoryEntry = new DirectoryEntry("WinNT://" + Environment.MachineName).Parent;
				s_DomainName = directoryEntry.Name;
			}
			return s_DomainName;
		}
	}

	internal static string MachineAccount => GetMachineAccount(Environment.MachineName);

	internal static NTAccount UserProcessGroup => new NTAccount(SPConstants.WorkerProcessGroupName);

	internal static NTAccount AdminProcessGroup => new NTAccount(SPConstants.AdminWorkerProcessGroupName);

	internal static NTAccount FarmAdminGroup => new NTAccount(SPConstants.FarmAdminGroupName);

	internal int PartitionBucketId
	{
		get
		{
			return m_PartitionBucketId;
		}
		set
		{
			m_PartitionBucketId = value;
		}
	}

	public static SPServerRole LocalServerRole
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		get
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS");
					string text = (string)registryKey.GetValue("ServerRole");
					if (text == null)
					{
						return SPServerRole.Invalid;
					}
					if (SPUtilityInternal.StsCompareStrings("WFE", text))
					{
						return SPServerRole.WebFrontEnd;
					}
					if (SPUtilityInternal.StsCompareStrings("APPLICATION", text))
					{
						return SPServerRole.Application;
					}
					if (SPUtilityInternal.StsCompareStrings("SINGLESERVER", text))
					{
						ULS.SendTraceTag(7905491u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
						return SPServerRole.SingleServer;
					}
					throw new ArgumentException();
				}
			}
			catch
			{
				throw;
			}
		}
	}

	internal static int RegistryEncodedServerId
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		get
		{
			try
			{
				if (!s_RegistryEncodedServerId.HasValue)
				{
					using (SecurityContext.RevertToSelf())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS");
						s_RegistryEncodedServerId = (int)registryKey.GetValue("EncodedServerId", 0);
					}
				}
				return s_RegistryEncodedServerId.Value;
			}
			catch
			{
				throw;
			}
		}
		set
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "EncodedServerId", value);
			s_RegistryEncodedServerId = value;
		}
	}

	public SPServerRole Role
	{
		get
		{
			return m_ServerRole;
		}
		set
		{
			ValidateServerRole(value);
			SetServerRoleInternal(value);
		}
	}

	internal static Guid RegistryServerId
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		get
		{
			Guid guid = s_RegistryServerId;
			if (guid == Guid.Empty)
			{
				string text = null;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName);
						if (registryKey != null)
						{
							text = (string)registryKey.GetValue(SPConstants.ServerIdValueName);
						}
					}
				}
				catch
				{
					throw;
				}
				if (text == null)
				{
					return Guid.Empty;
				}
				guid = (s_RegistryServerId = new Guid(text));
			}
			return guid;
		}
		set
		{
			string value2 = value.ToString();
			SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName, SPConstants.ServerIdValueName, value2);
			s_RegistryServerId = Guid.Empty;
		}
	}

	public override string TypeName => SPResource.GetString("ServerTypeName");

	internal bool AlwaysRouteToSelf
	{
		get
		{
			if (Status != SPObjectStatus.Patching && Status != SPObjectStatus.Upgrading)
			{
				if (base.Properties.ContainsKey(SPConstants.AlwaysRouteToSelf) && base.Properties[SPConstants.AlwaysRouteToSelf].GetType() == typeof(bool))
				{
					return (bool)base.Properties[SPConstants.AlwaysRouteToSelf];
				}
				return false;
			}
			return true;
		}
	}

	public bool? CompliantWithMinRole => SPServerRoleManager.IsServerCompliantWithRole(this);

	internal static void EnsureUniqueEncodedServerIds()
	{
		SPFarm local = SPFarm.Local;
		if (local.InitializationSettings.IsEnabled && local.InitializationSettings.GetValueOrDefault("GridVMachineId", -1) != -1)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			int encodedServerId = server.EncodedServerId;
			if (hashSet.Contains(encodedServerId) || encodedServerId == int.MaxValue)
			{
				flag = true;
				break;
			}
			hashSet.Add(server.EncodedServerId);
		}
		if (flag && (SPSecurity.CurrentProcessIsTimerService() || SPFarm.Local.CurrentUserIsAdministrator()))
		{
			EnsureSPServerEncodedIdIsUniqueJobDefinition ensureSPServerEncodedIdIsUniqueJobDefinition = SPFarm.Local.TimerService.GetChild<EnsureSPServerEncodedIdIsUniqueJobDefinition>("job-Ensure-unique-encodedServerId");
			if (ensureSPServerEncodedIdIsUniqueJobDefinition == null)
			{
				ensureSPServerEncodedIdIsUniqueJobDefinition = new EnsureSPServerEncodedIdIsUniqueJobDefinition("job-Ensure-unique-encodedServerId");
			}
			ensureSPServerEncodedIdIsUniqueJobDefinition.Update();
			ensureSPServerEncodedIdIsUniqueJobDefinition.RunNow();
		}
	}

	internal static string GetMachineAccount(string machineName)
	{
		if (Domain == null)
		{
			return null;
		}
		return Domain + "\\" + machineName + "$";
	}

	internal static void SetLocalServerRole(SPServerRole role)
	{
		string value;
		switch (role)
		{
		case SPServerRole.Application:
			value = "APPLICATION";
			break;
		case SPServerRole.WebFrontEnd:
			value = "WFE";
			break;
		case SPServerRole.SingleServer:
			ULS.SendTraceTag(7905492u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			value = "SINGLESERVER";
			break;
		default:
			throw new ArgumentException();
		}
		SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "ServerRole", value);
	}

	public SPServer()
	{
	}

	public SPServer(string address)
		: this(address, SPFarm.Local)
	{
	}

	internal SPServer(string address, bool bIsSQlAzure)
		: this(address, SPFarm.Local, Guid.NewGuid(), bIsSQlAzure)
	{
	}

	public SPServer(string address, SPFarm farm)
		: this(address, farm, Guid.NewGuid())
	{
	}

	internal SPServer(string address, SPFarm farm, Guid id)
		: base(address.Trim(), farm, id)
	{
		ValidateAddress(Address);
		SetEncodedServerId(farm, id);
	}

	internal SPServer(string address, SPFarm farm, Guid id, bool bIsSQlAzure)
		: base(address.Trim(), farm, id)
	{
		ValidateAddress(Address);
		m_IsSqlAzure = bIsSQlAzure;
		m_IsSqlAzureSet = true;
		SetEncodedServerId(farm, id);
	}

	public override void Update()
	{
		base.Update();
		if (RoleDetails.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Role.Update", DisplayName, RoleDetails);
		}
	}

	public override void Delete()
	{
		try
		{
			if (!(base.ConfigurationDatabase != null))
			{
				return;
			}
			try
			{
				DeleteJobDefinitions();
				SPTimerStore.DeleteTargetInstance(base.Id);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3446290u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while attempting to delete job definitions associated with the SPServer, {0}.  This may prevent the SPServer from being successfully deleted.  {1}.", Name, ex.ToString());
			}
			SPServerProductInfo.RemoveProductInfoInDatabase(base.Id);
			SPSolution.RemoveServerReference(base.Farm, base.Id);
			if (base.ConfigurationDatabase.Server.Id == base.Id)
			{
				m_ServerRole = SPServerRole.Invalid;
				Update();
				SPDatabaseServiceInstance serviceInstance = base.ConfigurationDatabase.ServiceInstance;
				{
					foreach (SPServiceInstance serviceInstance2 in ServiceInstances)
					{
						if (!(serviceInstance2.Id != serviceInstance.Id))
						{
							continue;
						}
						SPDistributedCacheServiceInstance sPDistributedCacheServiceInstance = serviceInstance2 as SPDistributedCacheServiceInstance;
						if (sPDistributedCacheServiceInstance != null)
						{
							try
							{
								sPDistributedCacheServiceInstance.Unprovision();
								sPDistributedCacheServiceInstance.RemoveSPDistributedCacheHost(bForce: true);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(19797398u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error was encountered while attempting to cleanup the SPDistributedCacheServiceInstance: {0}", ex2.ToString());
							}
						}
						SPSecurityTokenServiceInstance sPSecurityTokenServiceInstance = serviceInstance2 as SPSecurityTokenServiceInstance;
						if (null != sPSecurityTokenServiceInstance)
						{
							sPSecurityTokenServiceInstance.InternalDelete();
						}
						else
						{
							serviceInstance2.Delete();
						}
					}
					return;
				}
			}
			foreach (SPServiceInstance serviceInstance3 in ServiceInstances)
			{
				SPOutboundMailServiceInstance sPOutboundMailServiceInstance = serviceInstance3 as SPOutboundMailServiceInstance;
				if (sPOutboundMailServiceInstance != null)
				{
					sPOutboundMailServiceInstance.RemoveAllReferences();
				}
				SPDistributedCacheServiceInstance sPDistributedCacheServiceInstance2 = serviceInstance3 as SPDistributedCacheServiceInstance;
				if (sPDistributedCacheServiceInstance2 != null)
				{
					try
					{
						sPDistributedCacheServiceInstance2.Unprovision();
						sPDistributedCacheServiceInstance2.RemoveSPDistributedCacheHost(bForce: true);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(19797399u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error was encountered while attempting to cleanup the SPDistributedCacheServiceInstance: {0}", ex3.ToString());
					}
				}
				SPSecurityTokenServiceInstance sPSecurityTokenServiceInstance2 = serviceInstance3 as SPSecurityTokenServiceInstance;
				if (null != sPSecurityTokenServiceInstance2)
				{
					sPSecurityTokenServiceInstance2.InternalDelete();
				}
				else
				{
					serviceInstance3.Delete();
				}
			}
			base.Delete();
		}
		catch (SqlException)
		{
		}
	}

	private void SetEncodedServerId(SPFarm farm, Guid id)
	{
		int num = -1;
		if (farm.InitializationSettings.IsEnabled)
		{
			num = farm.InitializationSettings.GetValueOrDefault("GridVMachineId", -1);
		}
		if (num == -1)
		{
			m_EncodedServerId = GetIdFromGuid(id);
		}
		else
		{
			m_EncodedServerId = num & 0xFFFFF;
		}
	}

	private void DeleteJobDefinitions()
	{
		ULS.SendTraceTag(959657573u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Deleting the job definitions associated with the SPServer, {0}.", Name);
		if (SPTimerServiceInstance.Local != null)
		{
			SPTimerStore.ClearTimerStoreServer(this);
		}
		SPPersistedDependencyCollection<SPJobDefinition> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPJobDefinition>(this);
		foreach (SPJobDefinition item in sPPersistedDependencyCollection)
		{
			item.Delete();
		}
	}

	public override void Unprovision()
	{
		using (new SPMonitoredScope("SPServer.Unprovision"))
		{
			foreach (SPServiceInstance serviceInstance in ServiceInstances)
			{
				try
				{
					if (!(serviceInstance is SPDatabaseServiceInstance) && !(serviceInstance is SPOutboundMailServiceInstance) && !(serviceInstance is SPTracingServiceInstance))
					{
						ULS.SendTraceTag(929445754u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to unprovision the {0} instance of the {1} service.", serviceInstance.Name, serviceInstance.Service.Name);
						SPSecurityTokenServiceInstance sPSecurityTokenServiceInstance = serviceInstance as SPSecurityTokenServiceInstance;
						if (null != sPSecurityTokenServiceInstance)
						{
							sPSecurityTokenServiceInstance.InternalUnprovision();
						}
						else
						{
							serviceInstance.Unprovision();
						}
						ULS.SendTraceTag(929445936u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The {0} instance of the {1} service was unprovisioned successfully.", serviceInstance.Name, serviceInstance.Service.Name);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(929445937u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to unprovision the {0} instance of the {1} service: {2}", serviceInstance.Name, serviceInstance.Service.Name, ex.ToString());
				}
			}
			try
			{
				SPIisWebServiceSettings.Default.UnprovisionLocal();
				ULS.SendTraceTag(1731343226u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SharePoint Web Service settings have been unprovisioned successfully.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1731343408u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while unprovisioning SharePoint Web Service settings: {0}", ex2.ToString());
			}
			base.Unprovision();
		}
	}

	public static void GrantVssAccess(string account)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", writable: true);
			if (registryKey == null)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl");
				registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", writable: true);
				if (registryKey == null)
				{
					throw new InvalidOperationException(SPResource.GetString("GrantVssAccess_FailedToCreateKey"));
				}
			}
			registryKey.SetValue(account, 1);
			return;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoGrantVssAccess(account))
			{
				throw new InvalidOperationException(SPResource.GetString("GrantVssAccess_SPAdminOperationFailed"));
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	internal static void ProvisionFarmCreationPrerequisites()
	{
		EnsureLocalSecurityGroups();
		using (CreateRegistryKey(Registry.LocalMachine, SPUtilityInternal.VKEY_FPSEVerSecureGlobal))
		{
		}
	}

	internal static void StaticProvision(SPConfigurationDatabase configurationDatabase)
	{
		ULS.SendTraceTag(846082915u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Securing local server resources.");
		SetThreadPoolSettings();
		try
		{
			using SPRequestAny sPRequestAny = SPFarm.RequestAny;
			foreach (KeyValuePair<string, UserLicenseInfo> item in configurationDatabase.Farm.UserLicensableEntityMappingManager.UserLicenseInformation)
			{
				ULS.SendTraceTag(1386591u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Registering {0} ({1}) license with UAL", item.Key, item.Value);
				if (!sPRequestAny.Request.RegisterUALRole("SharePoint", item.Key, item.Value.Id))
				{
					ULS.SendTraceTag(1386592u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "UAL reporting not enabled");
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1386593u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while enabling UAL reporting: {0}", ex.Message);
		}
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(configurationDatabase.Farm);
		EnsureLocalSecurityGroups();
		EnsureReadAccessToSCManagerAndCryptSvc();
		CreateDirectory(configurationDatabase.CachePath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		SPSiteCache.FSCache.InvalidateCache(initializeOnly: true);
		DirectoryInfo di = CreateDirectory(SPUserCodeService.RootDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
		GivePermissions(di, WellKnownSidType.WorldSid, FileSystemRights.ReadAndExecute | FileSystemRights.Synchronize);
		ResetAcl(new DirectoryInfo(GetWindowsTempDirectory()), SPAclGroupAccessLevel.WSSWPG_ReadExecute, append: true);
		EnsureRegistryKey(Registry.LocalMachine, SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
		localMachineRegistryValue = Environment.ExpandEnvironmentVariables(localMachineRegistryValue);
		CreateDirectory(localMachineRegistryValue, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		ResetAcl(new DirectoryInfo(localMachineRegistryValue), SPAclGroupAccessLevel.WSSWPG_ReadExecute, append: true);
		try
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, (instanceLocalToFarm.GetResponseUri(SPUrlZone.Default) == null) ? string.Empty : instanceLocalToFarm.GetResponseUri(SPUrlZone.Default).ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(959935024u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error updating registry key {0}\\{1}={2}. {3}.", SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, (instanceLocalToFarm.GetResponseUri(SPUrlZone.Default) == null) ? string.Empty : instanceLocalToFarm.GetResponseUri(SPUrlZone.Default).ToString(), ex2.Message);
		}
		string[] array = new string[4]
		{
			Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH),
			Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH),
			Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH),
			Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SOAP_PATH)
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			ULS.SendTraceTag(19257349u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "provisioning dir read/execute permissions: " + text);
			ResetAcl(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute, append: true);
		}
		string rootSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.COMPMGR_PATH);
		di = CreateDirectory(rootSetupPath, SPAclGroupAccessLevel.AppBinFolder);
		ResetAcl(di, SPAclGroupAccessLevel.WSSWPG_Full, append: true);
		GivePermissions(di, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
		di = new DirectoryInfo(localMachineRegistryValue);
		GivePermissions(di, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
		di = new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath("14"));
		GivePermissions(di, (SecurityIdentifier)AdminProcessGroup.Translate(typeof(SecurityIdentifier)), FileSystemRights.Modify);
		di = new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath("16"));
		GivePermissions(di, (SecurityIdentifier)AdminProcessGroup.Translate(typeof(SecurityIdentifier)), FileSystemRights.Modify);
		if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSMaxLoggingGapInMilliseconds"))
		{
			Environment.SetEnvironmentVariable("_ULS_MAX_LOGGING_GAP_IN_MILLISECONDS_", configurationDatabase.Farm.InitializationSettings.GetValueOrDefault("ULSMaxLoggingGapInMilliseconds", 50).ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
		}
		if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSExpandForcedMessages"))
		{
			Environment.SetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_MESSAGES_", configurationDatabase.Farm.InitializationSettings.GetValue<bool>("ULSExpandForcedMessages").ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
		}
		if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSExpandCachedMessages"))
		{
			Environment.SetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_CACHED_MESSAGES_", configurationDatabase.Farm.InitializationSettings.GetValue<bool>("ULSExpandCachedMessages").ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
		}
	}

	internal static void EnsureLocalSecurityGroups()
	{
		ULS.SendTraceTag(943219565u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring local security groups.");
		SPNetApi32.NetLocalGroupAdd(AdminProcessGroup.Value, SPResource.GetString("AdminProcessGroupDescription"));
		SPNetApi32.NetLocalGroupAdd(FarmAdminGroup.Value, SPResource.GetString("FarmAdminGroupDescription"));
		SPNetApi32.NetLocalGroupAdd(UserProcessGroup.Value, SPResource.GetString("UserProcessGroupDescription"));
	}

	internal static void EnsureReadAccessToSCManagerAndCryptSvc()
	{
		ULS.SendTraceTag(1651652205u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring WSS_WPG read access to cryptsvc service.");
		GrantRevokeReadAccessToSCManagerAndCryptSvc(bGrant: true);
	}

	internal static void RevokeReadAccessToSCManagerAndCryptSvc()
	{
		ULS.SendTraceTag(1664561202u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Revoking WSS_WPG read access to cryptsvc service.");
		GrantRevokeReadAccessToSCManagerAndCryptSvc(bGrant: false);
	}

	internal static void GrantRevokeReadAccessToSCManagerAndCryptSvc(bool bGrant)
	{
		using SPAdvApi32.SPServiceSafeHandle sPServiceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS);
		if (sPServiceSafeHandle.IsInvalid)
		{
			ULS.SendTraceTag(1664561203u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open SCManager.");
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		GrantRevokeReadAccessToSvc(bGrant, sPServiceSafeHandle);
		using SPAdvApi32.SPServiceSafeHandle sPServiceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(sPServiceSafeHandle, "CRYPTSVC", 393216u);
		if (sPServiceSafeHandle2.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			ULS.SendTraceTag(1651652207u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open cryptsvc service: {0}.", lastWin32Error);
			throw new Win32Exception(lastWin32Error);
		}
		GrantRevokeReadAccessToSvc(bGrant, sPServiceSafeHandle2);
	}

	internal static void GrantRevokeReadAccessToSvc(bool bGrant, SPAdvApi32.SPServiceSafeHandle sch)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr NewAcl = IntPtr.Zero;
		try
		{
			intPtr = Marshal.AllocHGlobal(1);
			uint cbBytesNeeded = 0u;
			if (SPAdvApi32.UnsafeNativeMethods.QueryServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr, 0u, out cbBytesNeeded) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 122)
				{
					ULS.SendTraceTag(1651652208u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected error calling QueryServiceObjectSecurity: {0}.", lastWin32Error);
					throw new Win32Exception(lastWin32Error);
				}
				uint cbBufSize = cbBytesNeeded;
				intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(cbBytesNeeded));
				if (SPAdvApi32.UnsafeNativeMethods.QueryServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr, cbBufSize, out cbBytesNeeded) == 0)
				{
					lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652209u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to QueryServiceObjectSecurity with required buffer size: {0}.", lastWin32Error);
					throw new Win32Exception(lastWin32Error);
				}
			}
			IntPtr pDacl = IntPtr.Zero;
			if (SPAdvApi32.UnsafeNativeMethods.GetSecurityDescriptorDacl(intPtr, out var _, ref pDacl, out var _) == 0)
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1651652210u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to GetSecurityDescriptorDacl: {0}.", lastWin32Error2);
				throw new Win32Exception(lastWin32Error2);
			}
			IntPtr intPtr3 = Marshal.AllocHGlobal(SPAdvApi32.EXPLICIT_ACCESS.SizeOf);
			if (bGrant)
			{
				SPAdvApi32.UnsafeNativeMethods.BuildExplicitAccessWithName(intPtr3, SPConstants.WorkerProcessGroupName, 2147483648u, SPAdvApi32.ACCESS_MODE.GRANT_ACCESS, SPAdvApi32.INHERITANCE_MODE.NO_INHERITANCE);
			}
			else
			{
				SPAdvApi32.UnsafeNativeMethods.BuildExplicitAccessWithName(intPtr3, SPConstants.WorkerProcessGroupName, 2147483648u, SPAdvApi32.ACCESS_MODE.REVOKE_ACCESS, SPAdvApi32.INHERITANCE_MODE.NO_INHERITANCE);
			}
			SPAdvApi32.EXPLICIT_ACCESS structure = new SPAdvApi32.EXPLICIT_ACCESS();
			Marshal.PtrToStructure(intPtr3, (object)structure);
			if (SPAdvApi32.UnsafeNativeMethods.SetEntriesInAcl(1u, intPtr3, pDacl, out NewAcl) != 0)
			{
				int lastWin32Error3 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1651652211u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetEntriesInAcl: {0}.", lastWin32Error3);
				throw new Win32Exception(lastWin32Error3);
			}
			intPtr2 = Marshal.AllocHGlobal(SPAdvApi32.SECURITY_DESCRIPTOR.SizeOf);
			if (SPAdvApi32.UnsafeNativeMethods.InitializeSecurityDescriptor(intPtr2, SPAdvApi32.SecurityDescriptorRevision.SECURITY_DESCRIPTOR_REVISION) == 0)
			{
				int lastWin32Error4 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1651652212u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to InitializeSecurityDescriptor: {0}.", lastWin32Error4);
				throw new Win32Exception(lastWin32Error4);
			}
			if (SPAdvApi32.UnsafeNativeMethods.SetSecurityDescriptorDacl(intPtr2, 1, NewAcl, 0) == 0)
			{
				int lastWin32Error5 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1651652213u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetSecurityDescriptorDacl: {0}.", lastWin32Error5);
				throw new Win32Exception(lastWin32Error5);
			}
			if (SPAdvApi32.UnsafeNativeMethods.SetServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr2) == 0)
			{
				int lastWin32Error6 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1651652214u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetServiceObjectSecurity: {0}.", lastWin32Error6);
				throw new Win32Exception(lastWin32Error6);
			}
		}
		finally
		{
			if (NewAcl != IntPtr.Zero)
			{
				SPAdvApi32.UnsafeNativeMethods.LocalFree(NewAcl);
			}
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr2);
			}
		}
	}

	private static string GetWindowsDirectory()
	{
		return SPAdministrationServiceUtilities.GetWindowsDirectory();
	}

	internal static string GetWindowsTempDirectory()
	{
		return SPAdministrationServiceUtilities.GetWindowsTempDirectory();
	}

	public static void StaticUnprovision()
	{
		using (new SPMonitoredScope("SPServer.StaticUnprovision"))
		{
			ULS.SendTraceTag(929445938u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cleaning up additional server resources.");
			SPConfigurationDatabase.CleanRegistryKey();
			try
			{
				if (SPServerRole.SingleServer != LocalServerRole)
				{
					try
					{
						Registry.LocalMachine.DeleteSubKey(SPConstants.FarmAdminKeyName, throwOnMissingSubKey: false);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(929445939u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the FarmAdminKey: {0}", ex.ToString());
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17946081u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to lookup the LocalServerRole: {0}", ex2.ToString());
			}
			bool flag = OtherVersionsAreInstalled();
			CleanupFileSystem(!flag);
			RevokeReadAccessToSCManagerAndCryptSvc();
			DeleteLocalSecurityGroups(flag);
			CleanRegistryValue();
			SPDistributedCacheClusterConfigHelper.CleanUpRegistry();
			SPDistributedCacheClusterConfigHelper.RemoveCustomProviderSettingsFromRegistry();
			try
			{
				ULS.SendTraceTag(929445940u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing isapi extension restrictions.");
				SPProvisioningAssistant.RemoveIsapiExtensionRestriction();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(929445941u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to remove isapi extension restrictions: {0}", ex3.ToString());
			}
			try
			{
				if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					SPApplicationHostConfiguration.RemoveGlobalConfiguration();
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(963016759u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to remove the owssvr global module entry from the applicationHost.config file: {0}", ex4.ToString());
			}
		}
	}

	internal static void EnsureRegistryKey(RegistryKey parentKey, string subKeyName)
	{
		SecurityContext.RunAsProcess(delegate
		{
			using RegistryKey registryKey = parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default);
			RegistrySecurity registrySecurity = registryKey.GetAccessControl();
			if (!registrySecurity.AreAccessRulesCanonical)
			{
				registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
			}
			registrySecurity.AddAccessRule(new RegistryAccessRule(AdminProcessGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(UserProcessGroup, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			if (!SPNetApi32.CanAddMembersToLocalGroups)
			{
				registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			}
			registryKey.SetAccessControl(registrySecurity);
		});
	}

	internal static RegistryKey CreateRegistryKey(RegistryKey parentKey, string subKeyName)
	{
		RegistrySecurity registrySecurity = new RegistrySecurity();
		if (!registrySecurity.AreAccessRulesCanonical)
		{
			registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
		}
		registrySecurity.AddAccessRule(new RegistryAccessRule(AdminProcessGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		registrySecurity.AddAccessRule(new RegistryAccessRule(UserProcessGroup, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		if (!SPNetApi32.CanAddMembersToLocalGroups)
		{
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		}
		return parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default, registrySecurity);
	}

	internal static RegistryKey CreateFarmAdminRegistryKey(RegistryKey parentKey, string subKeyName)
	{
		RegistrySecurity registrySecurity = new RegistrySecurity();
		if (!registrySecurity.AreAccessRulesCanonical)
		{
			registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
		}
		SPNetApi32.NetLocalGroupAdd(FarmAdminGroup.Value, SPResource.GetString("FarmAdminGroupDescription"));
		registrySecurity.AddAccessRule(new RegistryAccessRule(FarmAdminGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		if (!SPNetApi32.CanAddMembersToLocalGroups)
		{
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		}
		return parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default, registrySecurity);
	}

	internal static bool IsLocalAddress(string address, bool tryDnsLookup = true)
	{
		string text = address;
		text = text.Trim('"');
		if (SPUtilityInternal.StsCompareStrings(text, Environment.MachineName))
		{
			return true;
		}
		UriBuilder uriBuilder = new UriBuilder("http", text);
		Uri uri = uriBuilder.Uri;
		if (uri.IsLoopback)
		{
			return true;
		}
		if (uri.HostNameType == UriHostNameType.IPv4 || uri.HostNameType == UriHostNameType.IPv6)
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
			foreach (IPAddress iPAddress in hostAddresses)
			{
				if (SPUtilityInternal.StsCompareStrings(text, iPAddress.ToString()))
				{
					return true;
				}
			}
		}
		if (tryDnsLookup)
		{
			try
			{
				if (Dns.GetHostEntry(address).HostName.Equals(Dns.GetHostEntry(Environment.MachineName).HostName, StringComparison.Ordinal))
				{
					return true;
				}
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	internal void RequireLocal()
	{
		if (this != Local)
		{
			throw new SPException(SPResource.GetString("MustBeLocalServer"));
		}
	}

	internal void SetServerRoleInternal(SPServerRole serverRole)
	{
		if (m_ServerRole != SPServerRole.Invalid && serverRole == SPServerRole.Invalid)
		{
			throw new ArgumentException("ServerRole cannot be Invalid", "serverRole");
		}
		if (m_ServerRole != serverRole)
		{
			RoleDetails["Role"] = Convert.ToString(serverRole);
			m_ServerRole = serverRole;
		}
	}

	public static bool OtherVersionsAreInstalled()
	{
		using (RegistryKey registryKey = Registry.LocalMachine)
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions");
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				int num = text.IndexOf('.');
				if (num != -1 && int.TryParse(text.Substring(0, num), out var result) && result != 16)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void DeleteLocalSecurityGroups(bool otherVersionsAreInstalled)
	{
		try
		{
			ULS.SendTraceTag(929445942u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Cleaning up worker process groups.");
			if (!otherVersionsAreInstalled)
			{
				SPNetApi32.NetLocalGroupDelete(AdminProcessGroup.Value);
				SPNetApi32.NetLocalGroupDelete(UserProcessGroup.Value);
			}
			SPNetApi32.NetLocalGroupDelete(FarmAdminGroup.Value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929445943u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered when cleaning up worker process groups: {0}", ex.ToString());
		}
	}

	internal static void AddMemberToLocalWorkerProcessGroup(string userName)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPNetApi32.NetLocalGroupAddMember(SPConstants.WorkerProcessGroupName, userName);
			SPNetApi32.NetLocalGroupAddMember(SPNetApi32.IisWorkerProcessGroupName, userName);
			return;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			List<string> list = new List<string>();
			list.Add(userName);
			administrationOperation.DoUpdateGroupMembers(list.ToArray(), (string[])null, 0);
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	public static void EnsureWebServiceApplicationPoolAcountIsMemberOfLocalWorkerProcessGroup(SPIisWebServiceApplicationPool appPool)
	{
		AddMemberToLocalWorkerProcessGroup(appPool.ProcessAccount.LookupName());
	}

	internal static void AddMemberToLocalAdministrationWorkerProcessGroup(string userName)
	{
		ULS.SendTraceTag(913584178u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Adding {0} to the local {1} group.", new object[2]
		{
			userName,
			SPConstants.AdminWorkerProcessGroupName
		}));
		SPNetApi32.NetLocalGroupAddMember(SPConstants.AdminWorkerProcessGroupName, userName);
	}

	internal static void RemoveMemberFromLocalWorkerProcessGroup(string userName)
	{
		RemoveMemberFromLocalAdministrationWorkerProcessGroup(userName);
		SPNetApi32.NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, userName);
	}

	internal static void RemoveMemberFromLocalAdministrationWorkerProcessGroup(string userName)
	{
		SPNetApi32.NetLocalGroupDelMember(SPConstants.AdminWorkerProcessGroupName, userName);
	}

	internal static void SetMemberInLocalFarmAdministrationGroup(string userName)
	{
		SPNetApi32.NetLocalGroupSetMember(SPConstants.FarmAdminGroupName, userName);
	}

	internal static void ValidateAddress(string address)
	{
		if (address == null)
		{
			throw new ArgumentNullException("address");
		}
		UriHostNameType uriHostNameType = Uri.CheckHostName(address);
		if (uriHostNameType == UriHostNameType.Unknown)
		{
			throw new ArgumentException(SPResource.GetString("InvalidServerAddress", address));
		}
		Uri uri = ((uriHostNameType != UriHostNameType.IPv6 || address.Length <= 0 || address[0] == '[' || address[address.Length - 1] == ']') ? new Uri("http://" + address) : new Uri("http://[" + address + "]"));
		if (uri.IsLoopback)
		{
			throw new ArgumentException(SPResource.GetString("InvalidServerAddress", address));
		}
	}

	internal static int GetIdFromGuid(Guid guid)
	{
		byte[] array = guid.ToByteArray();
		return (Convert.ToInt32(array[13] & 0xF) << 16) + (Convert.ToInt32(array[14]) << 8) + Convert.ToInt32(array[15]);
	}

	internal static bool IsValidAbsolutePath(string path)
	{
		try
		{
			return Path.IsPathRooted(path);
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	private static void CleanRegistryValue()
	{
		try
		{
			ULS.SendTraceTag(929445944u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Cleaning up registry values.");
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName, writable: true))
			{
				registryKey.DeleteValue(SPConstants.ServerIdValueName, throwOnMissingValue: false);
				registryKey.DeleteValue(SPConstants.AdminServerLocationName, throwOnMissingValue: false);
				registryKey.DeleteValue(SPConstants.VersionName, throwOnMissingValue: false);
				registryKey.DeleteSubKey(SPUtilityInternal.VKEY_Secure.Substring(1), throwOnMissingSubKey: false);
			}
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", writable: true);
			registryKey2.DeleteValue(SPConstants.CentralAdministrationURLValueName, throwOnMissingValue: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929445945u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered when cleaning up registry values: {0}", ex.ToString());
		}
		finally
		{
			s_RegistryServerId = Guid.Empty;
		}
	}

	private static void CleanupFileSystem(bool cleanupCrossVersionSharedFiles)
	{
		ULS.SendTraceTag(7611035u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cleaning up SPServer file system.");
		if (cleanupCrossVersionSharedFiles)
		{
			try
			{
				DirectoryInfo fi = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Microsoft\\SharePoint\\");
				DeleteFileOrDirectory(fi);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946824804u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the configuration cache: {0}", ex.ToString());
			}
		}
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			try
			{
				if (cleanupCrossVersionSharedFiles)
				{
					DirectoryInfo fi2 = new DirectoryInfo(SPAdministrationServiceUtilities.LocalSettingsPath);
					DeleteFileOrDirectory(fi2);
				}
				FileInfo fi3 = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
				DeleteFileOrDirectory(fi3);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(929445985u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", ex2.ToString());
			}
			try
			{
				FileInfo fi4 = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
				DeleteFileOrDirectory(fi4);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(946824805u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", ex3.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(7611036u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping removal of local settings path and web.config files since IISBlast is enabled.");
		}
		try
		{
			FileInfo fi5 = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
			DeleteFileOrDirectory(fi5);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(7611037u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", ex4.ToString());
		}
	}

	private static void SetThreadPoolSettings()
	{
		try
		{
			Configuration configuration = WebConfigurationManager.OpenMachineConfiguration();
			if (configuration.GetSection("system.web/processModel") is ProcessModelSection processModelSection)
			{
				processModelSection.AutoConfig = false;
				processModelSection.MinIOThreads = 50;
				processModelSection.MinWorkerThreads = 50;
				processModelSection.MaxIOThreads = 100;
				processModelSection.MaxWorkerThreads = 100;
				configuration.Save();
			}
			else
			{
				ULS.SendTraceTag(4740120u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while setting thread pool settings: couldn't find ProcessModel section of machine.config");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4740121u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while setting thread pool settings: {0}", ex.Message);
		}
	}

	private void ValidateServerRole(SPServerRole proposedServerRole)
	{
		if (m_ServerRole == SPServerRole.Invalid && proposedServerRole != SPServerRole.Invalid)
		{
			ULS.SendTraceTag(8701662u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role from Invalid to others.");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleFromInvalid"));
		}
		if (m_ServerRole == SPServerRole.SingleServer && proposedServerRole != SPServerRole.SingleServer)
		{
			ULS.SendTraceTag(8701663u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role from SingleServer to others.");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleFromSingleServer"));
		}
		switch (proposedServerRole)
		{
		case SPServerRole.Invalid:
			ULS.SendTraceTag(8701664u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change any server role to Invalid");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToInvalid"));
		case SPServerRole.SingleServer:
			ULS.SendTraceTag(8701665u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change any server role to SingleServer");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToSingleServer"));
		case SPServerRole.SingleServerFarm:
		{
			int num = base.Farm.Servers.Count((SPServer s) => s.Role != SPServerRole.Invalid);
			if (num > 1)
			{
				ULS.SendTraceTag(8701666u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role to SingleServerFarm because there is more than one SharePoint servers in the farm.");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToSingleServerFarm"));
			}
			break;
		}
		}
	}

	internal static int GetDelay(int attempt)
	{
		return SPProvisioningAssistant.GetDelay(attempt);
	}

	internal static FileStream OpenFile(FileInfo fi, bool forWriting)
	{
		FileStream result = null;
		int num = 0;
		while (true)
		{
			try
			{
				if (forWriting)
				{
					result = fi.OpenWrite();
					break;
				}
				try
				{
					fi.Refresh();
					if (!fi.Exists)
					{
						return null;
					}
					using (SecurityContext.RevertToSelf())
					{
						result = fi.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
			catch (DirectoryNotFoundException)
			{
				throw;
			}
			catch (IOException)
			{
				if (num > SPConstants.MaxFileAccessAttempts)
				{
					throw;
				}
				Thread.Sleep(GetDelay(num));
				goto IL_0060;
			}
			break;
			IL_0060:
			num++;
		}
		return result;
	}

	internal static void DeleteFileOrDirectory(FileSystemInfo fi)
	{
		SPProvisioningAssistant.DeleteFileOrDirectory(fi);
	}

	internal static void EmptyFileOrDirectory(FileSystemInfo fi)
	{
		SPProvisioningAssistant.EmptyFileOrDirectory(fi);
	}

	internal static void MoveFileOrDirectory(FileSystemInfo fi, string newPath)
	{
		SPProvisioningAssistant.MoveFileOrDirectory(fi, newPath);
	}

	internal static void ReplaceFile(FileInfo fi, string newPath)
	{
		ReplaceFile(fi, newPath, newPath + ".bak", ignoreMetadataErrors: true);
	}

	internal static void ReplaceFile(FileInfo fi, string newPath, string newPathBackup, bool ignoreMetadataErrors)
	{
		SPProvisioningAssistant.ReplaceFile(fi, newPath, newPathBackup, ignoreMetadataErrors);
	}

	internal static void CopyFile(FileInfo fi, string newPath, bool overwrite)
	{
		SPProvisioningAssistant.CopyFile(fi, newPath, overwrite);
	}

	internal static void CopyDirectory(DirectoryInfo di, string newPath, SPAclGroupAccessLevel accessLevel, bool recursive, SPProvisioningAssistant.OverwriteSetting over)
	{
		SPProvisioningAssistant.CopyDirectory(di, newPath, accessLevel, recursive, over);
	}

	internal static void ResetAcl(FileSystemInfo fi, SPAclGroupAccessLevel accessLevel, bool append)
	{
		SPProvisioningAssistant.ResetAcl(fi, accessLevel, append);
	}

	internal static DirectoryInfo CreateApplicationDirectory(string path)
	{
		return CreateDirectory(path, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
	}

	internal static DirectoryInfo CreateDirectory(string path, SPAclGroupAccessLevel userGroupAccessLevel)
	{
		ULS.SendTraceTag(913584179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPServer.CreateDirectory({0})", new object[1] { path }));
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			ULS.SendTraceTag(2020369519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The current user is a machine administrator.  Creating the directory in-proc.");
			return SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(path), userGroupAccessLevel);
		}
		ULS.SendTraceTag(2020369520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The current user is not machine administrator.  Creating the directory in the admin service.");
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoDirectoryCreate(path, false, (int)userGroupAccessLevel))
			{
				throw new IOException();
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
		ULS.SendTraceTag(2020369521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Directory creation succeeded.");
		return new DirectoryInfo(path);
	}

	internal static void GivePermissions(DirectoryInfo di, WellKnownSidType sid, FileSystemRights rights)
	{
		GivePermissions(di, new SecurityIdentifier(sid, null), rights);
	}

	internal static void GivePermissions(DirectoryInfo di, SecurityIdentifier si, FileSystemRights rights, bool blockParent = false)
	{
		DirectorySecurity directorySecurity = di.GetAccessControl();
		FileSystemAccessRule rule = new FileSystemAccessRule(si, rights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
		}
		directorySecurity.AddAccessRule(rule);
		if (blockParent)
		{
			directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		}
		di.SetAccessControl(directorySecurity);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public static DirectoryInfo CreateSecureDirectory(string path)
	{
		return CreateDirectory(path, SPAclGroupAccessLevel.None);
	}

	public static void CreateFileShare(string name, string description, string path)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			CreateDirectory(path, SPAclGroupAccessLevel.None);
			SPNetApi32.CreateFileShare(name, description, path);
			return;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoCreateFileShare(name, description, path))
			{
				throw new IOException();
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	public static void DeleteFileShare(string name)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPNetApi32.DeleteFileShare(name);
			return;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoDeleteFileShare(name))
			{
				throw new IOException();
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}
}
