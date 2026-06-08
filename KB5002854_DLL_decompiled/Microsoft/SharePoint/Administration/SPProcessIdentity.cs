using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("E98B581E-6AEC-491f-AC4A-8E2DB794C33E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPProcessIdentity : SPPersistedObject
{
	[Persisted]
	private IdentityType m_IdentityType;

	[Persisted]
	private string m_Username;

	[Persisted]
	private SPEncryptedString m_Password;

	[Persisted]
	private SPManagedAccount m_ManagedAccount;

	[Persisted]
	private byte[] m_Sid;

	[Persisted]
	private bool m_IsCredentialUpdateEnabled = true;

	[Persisted]
	private bool m_IsCredentialDeploymentEnabled = true;

	private string m_FormerUsername;

	private bool m_IsPasswordSet;

	private bool m_UpgradingToManagedAccount;

	private bool m_UpdateManagedAccount;

	private bool m_HasCheckedMemberShip;

	private bool m_CanMonitorPerfCounter;

	private SecurityIdentifier m_CurrentSecurityIdentifier;

	public IdentityType CurrentIdentityType
	{
		get
		{
			return m_IdentityType;
		}
		set
		{
			if (this is SPApplicationPool && (value == IdentityType.LocalSystem || value == IdentityType.LocalService))
			{
				throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount"));
			}
			if (base.WasCreated && m_FormerUsername == null)
			{
				m_FormerUsername = Username;
			}
			m_IdentityType = value;
			m_CurrentSecurityIdentifier = null;
		}
	}

	public SecurityIdentifier CurrentSecurityIdentifier
	{
		get
		{
			if (null == m_CurrentSecurityIdentifier)
			{
				m_CurrentSecurityIdentifier = GetCurrentSecurityIdentifier();
			}
			return m_CurrentSecurityIdentifier;
		}
	}

	public SPManagedAccount ManagedAccount
	{
		get
		{
			return m_ManagedAccount;
		}
		set
		{
			if (null != value)
			{
				CheckNewAccount(value.Sid);
			}
			m_ManagedAccount = value;
		}
	}

	public SPProcessAccount ProcessAccount
	{
		get
		{
			return new SPProcessAccount(this);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			bool flag = value.IdentityType == IdentityType.SpecificUser && (null == ManagedAccount || 0 != GetCurrentSecurityIdentifier().CompareTo(value.SecurityIdentifier));
			CurrentIdentityType = value.IdentityType;
			if (flag)
			{
				m_UpdateManagedAccount = true;
				ManagedAccount = value.FindOrCreateManagedAccount();
			}
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccountIdentityType(value.IdentityType))
			{
				if (value.IdentityType == IdentityType.ApplicationPoolIdentity && this is SPApplicationPool)
				{
					m_Username = SPUserUtility.GetIisAppPoolVirtualAccountName(Name);
				}
				else if (value.IdentityType == IdentityType.WindowsServiceVirtualAccount && base.Parent != null && base.Parent is SPWindowsService)
				{
					m_Username = SPUserUtility.GetNTServiceVirtualAccountName(base.Parent.Name);
				}
				ManagedAccount = null;
			}
		}
	}

	public string Username
	{
		get
		{
			return GetCurrentUsername();
		}
		set
		{
			if (!m_UpgradingToManagedAccount && base.WasCreated && m_FormerUsername == null)
			{
				m_FormerUsername = Username;
			}
			if (string.IsNullOrEmpty(value))
			{
				ManagedAccount = null;
				return;
			}
			CheckNewAccount(SPUserUtility.AccountNameToSid(value));
			if (new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value == value)
			{
				CurrentIdentityType = IdentityType.LocalService;
				ManagedAccount = null;
				return;
			}
			if (new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value == value)
			{
				CurrentIdentityType = IdentityType.LocalSystem;
				ManagedAccount = null;
				return;
			}
			if (new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value == value)
			{
				CurrentIdentityType = IdentityType.NetworkService;
				ManagedAccount = null;
				return;
			}
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsIISAppPoolVirtualAccount(value))
			{
				CurrentIdentityType = IdentityType.ApplicationPoolIdentity;
				m_Username = value;
				ManagedAccount = null;
				return;
			}
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccount(value))
			{
				CurrentIdentityType = IdentityType.WindowsServiceVirtualAccount;
				m_Username = value;
				ManagedAccount = null;
				return;
			}
			SPFarm farm = base.Farm;
			SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(farm);
			bool alreadyExists;
			SPManagedAccount managedAccount = sPFarmManagedAccountCollection.FindOrCreateAccount(value, out alreadyExists);
			if (!alreadyExists)
			{
				m_UpdateManagedAccount = true;
			}
			ManagedAccount = managedAccount;
		}
	}

	internal byte[] RawSid => m_Sid;

	[Obsolete("Use the SetPassword and Provision methods instead.")]
	public string Password
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	[Obsolete("Use the SetPassword and Provision methods instead.")]
	public SecureString SecurePassword
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public bool IsCredentialUpdateEnabled
	{
		get
		{
			return m_IsCredentialUpdateEnabled;
		}
		set
		{
			m_IsCredentialUpdateEnabled = value;
		}
	}

	public bool IsCredentialDeploymentEnabled
	{
		get
		{
			return m_IsCredentialDeploymentEnabled;
		}
		set
		{
			m_IsCredentialDeploymentEnabled = value;
		}
	}

	internal bool CanMonitorPerformanceCounters
	{
		get
		{
			if (!m_HasCheckedMemberShip)
			{
				m_CanMonitorPerfCounter = CanReadPerfCounters();
				m_HasCheckedMemberShip = true;
			}
			return m_CanMonitorPerfCounter;
		}
		set
		{
			if (CurrentIdentityType == IdentityType.SpecificUser || CurrentIdentityType == IdentityType.NetworkService)
			{
				if (value)
				{
					AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
				}
				else
				{
					RemoveFromBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
				}
			}
		}
	}

	internal void UpgradeToV4ManagedAccount()
	{
		if (IdentityType.SpecificUser != CurrentIdentityType)
		{
			if (null != m_Password)
			{
				m_Password = null;
				Update();
			}
			return;
		}
		try
		{
			if (null != ManagedAccount)
			{
				return;
			}
			m_UpgradingToManagedAccount = true;
			Username = m_Username;
			SPCredentialManager.FallBackToV3RegKey = true;
			try
			{
				SetPassword(m_Password.SecureStringValue);
			}
			catch (Win32Exception ex)
			{
				if (5 != ex.NativeErrorCode)
				{
					throw;
				}
				if (base.Parent is SPTimerService)
				{
					SPManager.Instance.Session.Log.ErrorTag(2467087u, SPResource.GetString("RunUpgradeWithWait", m_Username, "PSConfig.exe -cmd helpcollections -installall -cmd secureresources -cmd services -install -provision -cmd installfeatures -cmd upgrade -inplace v2v -passphrase YourPassphrase -wait -cmd applicationcontent -install"));
				}
				SPManager.Instance.Session.Log.ErrorTag(2467088u, SPResource.GetString("BadPasswordDuringUpgrade", m_Username));
				ULS.SendTraceTag(1664710704u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error during upgrade to v4 account for {0}: {1}", m_Username, ex.Message);
				ManagedAccount.SetSecurePasswordWithoutValidation(m_Password.SecureStringValue);
			}
			Update();
		}
		finally
		{
			SPCredentialManager.FallBackToV3RegKey = false;
			m_UpgradingToManagedAccount = false;
		}
	}

	internal SecureString V3SecurePassword()
	{
		SecureString result = null;
		bool fallBackToV3RegKey = SPCredentialManager.FallBackToV3RegKey;
		try
		{
			SPCredentialManager.FallBackToV3RegKey = true;
			if (null != m_Password)
			{
				result = m_Password.SecureStringValue;
			}
		}
		finally
		{
			SPCredentialManager.FallBackToV3RegKey = fallBackToV3RegKey;
		}
		return result;
	}

	public bool SetPassword(SecureString value)
	{
		if (null == ManagedAccount)
		{
			if (IdentityType.SpecificUser == m_IdentityType)
			{
				throw new InvalidOperationException();
			}
			return false;
		}
		bool result = ManagedAccount.SetPassword(value);
		m_IsPasswordSet = true;
		m_UpdateManagedAccount = true;
		return result;
	}

	public SPProcessIdentity()
	{
	}

	public SPProcessIdentity(string name, SPPersistedObject persistedObject)
		: base(name, persistedObject)
	{
		m_IdentityType = IdentityType.LocalService;
	}

	public override void Update()
	{
		ULS.SendTraceTag(943219563u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProcessIdentity.Update({0},{1})", new object[2] { CurrentIdentityType, Username }));
		m_Sid = GetCurrentSid();
		bool wasCreated = base.WasCreated;
		if (IdentityType.SpecificUser != CurrentIdentityType)
		{
			ManagedAccount = null;
		}
		if (null != ManagedAccount)
		{
			m_Password = null;
			if (m_UpdateManagedAccount)
			{
				ManagedAccount.Update();
				m_UpdateManagedAccount = false;
			}
		}
		base.Update();
		bool flag = !wasCreated || (m_FormerUsername != null && !string.Equals(m_FormerUsername, Username, StringComparison.InvariantCultureIgnoreCase));
		if (flag || m_IsPasswordSet)
		{
			UpdateCredentialsInternal(m_FormerUsername);
		}
		if (flag && !(base.Parent is SPDatabaseService) && !(base.Parent is SPTimerService))
		{
			GrantIdentityDatabaseAccess();
		}
		m_FormerUsername = null;
		m_IsPasswordSet = false;
		ULS.SendTraceTag(943219564u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProcessIdentity.Update");
	}

	public override void Provision()
	{
		if (null == ManagedAccount)
		{
			ProvisionInternal(null, isRunningInTimer: false);
		}
		else
		{
			ManagedAccount.Deploy(this, isRunningInTimer: false);
		}
	}

	public void Deploy()
	{
		if (base.Parent is SPDatabaseService)
		{
			return;
		}
		string target = "Unexpected";
		switch (CurrentIdentityType)
		{
		case IdentityType.NetworkService:
			target = "NetworkService";
			break;
		case IdentityType.LocalService:
			target = "LocalService";
			break;
		case IdentityType.LocalSystem:
			target = "LocalSystem";
			break;
		case IdentityType.SpecificUser:
			if (ManagedAccount != null)
			{
				target = ManagedAccount.DisplayName;
			}
			break;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SPWindowsService sPWindowsService = base.Parent as SPWindowsService;
		if (sPWindowsService != null)
		{
			SPCredentialDeployment.DeployWindowsServiceCredentials(sPWindowsService);
			dictionary["Type"] = "Windows Service";
			dictionary["Service"] = base.Parent.DisplayName;
			dictionary["CurrentIdentityType"] = Convert.ToString(CurrentIdentityType);
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", target, dictionary);
			return;
		}
		SPApplicationPool sPApplicationPool = this as SPApplicationPool;
		if (sPApplicationPool == null)
		{
			return;
		}
		SPWebService sPWebService = base.Parent as SPWebService;
		if (!(sPWebService == null))
		{
			if (sPWebService.Name == SPConstants.AdminObjectName)
			{
				SPCredentialDeployment.DeployAdminAppPoolCredentials(sPApplicationPool);
				dictionary["Type"] = "Farm Account";
				dictionary["Service"] = Name;
				dictionary["CurrentIdentityType"] = Convert.ToString(CurrentIdentityType);
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", target, dictionary);
			}
			else
			{
				SPCredentialDeployment.DeployContentAppPoolCredentials(sPApplicationPool);
				dictionary["Type"] = "Web Application Pool";
				dictionary["Service"] = base.Parent.DisplayName;
				dictionary["CurrentIdentityType"] = Convert.ToString(CurrentIdentityType);
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", target, dictionary);
			}
		}
	}

	private string GetCurrentUsername()
	{
		switch (CurrentIdentityType)
		{
		case IdentityType.LocalService:
			return new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
		case IdentityType.LocalSystem:
			return new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value;
		case IdentityType.NetworkService:
			return new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value;
		case IdentityType.SpecificUser:
			if (null == ManagedAccount && m_Username != null)
			{
				return m_Username;
			}
			return ManagedAccount.Username;
		case IdentityType.ApplicationPoolIdentity:
			return m_Username;
		case IdentityType.WindowsServiceVirtualAccount:
			if (!string.IsNullOrEmpty(m_Username))
			{
				return m_Username;
			}
			if (base.Parent != null && base.Parent is SPWindowsService)
			{
				return SPUserUtility.GetNTServiceVirtualAccountName(base.Parent.Name);
			}
			return null;
		default:
			throw new ArgumentException();
		}
	}

	private byte[] GetCurrentSid()
	{
		if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccountIdentityType(m_IdentityType))
		{
			return new byte[0];
		}
		SecurityIdentifier currentSecurityIdentifier = GetCurrentSecurityIdentifier();
		byte[] array = new byte[currentSecurityIdentifier.BinaryLength];
		currentSecurityIdentifier.GetBinaryForm(array, 0);
		return array;
	}

	internal SecurityIdentifier GetCurrentSecurityIdentifier()
	{
		IdentityType currentIdentityType = CurrentIdentityType;
		SecurityIdentifier securityIdentifier = IdentityTypeToWellKnownSecurityIdentifier(currentIdentityType);
		if (null == securityIdentifier)
		{
			securityIdentifier = ((IdentityType.SpecificUser == currentIdentityType) ? ManagedAccount.Sid : (currentIdentityType switch
			{
				IdentityType.ApplicationPoolIdentity => SPUserUtility.AccountNameToSid(m_Username), 
				IdentityType.WindowsServiceVirtualAccount => SPUserUtility.AccountNameToSid(m_Username), 
				_ => throw new ArgumentException(), 
			}));
		}
		return securityIdentifier;
	}

	internal static SecurityIdentifier IdentityTypeToWellKnownSecurityIdentifier(IdentityType type)
	{
		SecurityIdentifier securityIdentifier = null;
		return type switch
		{
			IdentityType.LocalService => new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), 
			IdentityType.LocalSystem => new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), 
			IdentityType.NetworkService => new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), 
			IdentityType.SpecificUser => null, 
			IdentityType.ApplicationPoolIdentity => null, 
			IdentityType.WindowsServiceVirtualAccount => null, 
			_ => null, 
		};
	}

	internal static IdentityType GetIdentityType(string username)
	{
		SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(username);
		if (SPUserUtility.VirtualAccountEnabled)
		{
			return SPUserUtility.GetIdentityType(securityIdentifier);
		}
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

	internal void ProvisionInternal(SecureString sstrPassword, bool isRunningInTimer)
	{
		SPPersistedObject parent = base.Parent;
		if (parent is SPDatabaseService)
		{
			return;
		}
		bool flag = parent is SPWindowsService;
		SPTimerService sPTimerService = parent as SPTimerService;
		bool flag2 = sPTimerService != null && sPTimerService.Name == SPConstants.TimerServiceName;
		bool flag3 = flag2 && isRunningInTimer;
		SPWebService sPWebService = parent as SPWebService;
		bool flag4 = flag2 || (sPWebService != null && sPWebService.Name == SPConstants.AdminObjectName);
		bool flag5 = false;
		if (parent != null && (CurrentIdentityType == IdentityType.SpecificUser || SPUserUtility.IsVirtualAccountIdentityType(CurrentIdentityType)))
		{
			flag5 = parent.GetType().IsDefined(typeof(LaunchOnBehalfOfPrivilegeAttribute), inherit: true) || (sPWebService != null && !flag4);
		}
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !flag3)
		{
			SPProvisioningAssistant.ProvisionProcessIdentity(Username, sstrPassword, CurrentIdentityType, flag4, flag, flag5, parent.Name, flag3);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				if (!administrationOperation.DoProvisionProcessIdentity(Username, SPSecureString.ToString(sstrPassword), (int)CurrentIdentityType, flag4, flag, flag5, parent.Name, flag3))
				{
					throw new InvalidOperationException(SPResource.GetString("ProcessIdentityProvisionFailed"));
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
			catch (Exception ex2)
			{
				if (flag)
				{
					ULSEvent.eventULS7040.Send(SPResource.GetString("WindowsServiceProvisionEvent", parent.Name, SPUtilityInternal.CurrentUserIdentity.Name), ex2.Message);
				}
				throw;
			}
		}
		if (flag)
		{
			ULSEvent.eventULS7041.Send(SPResource.GetString("WindowsServiceProvisionEvent", parent.Name, SPUtilityInternal.CurrentUserIdentity.Name));
		}
	}

	private void UpdateCredentialsInternal(string formerUsername)
	{
		SPPersistedObject parent = base.Parent;
		if (parent is SPDatabaseService)
		{
			return;
		}
		SPWindowsService sPWindowsService = parent as SPWindowsService;
		if (sPWindowsService != null)
		{
			sPWindowsService.UpdateCredentials(formerUsername);
			return;
		}
		SPApplicationPool sPApplicationPool = this as SPApplicationPool;
		if (sPApplicationPool != null)
		{
			sPApplicationPool.UpdateCredentials(formerUsername);
		}
	}

	protected virtual void GrantIdentityDatabaseAccess()
	{
		SPConfigurationDatabase configurationDatabase = base.ConfigurationDatabase;
		if (!string.IsNullOrEmpty(configurationDatabase.Username) || (SPServer.LocalServerRole != SPServerRole.SingleServer && (CurrentIdentityType == IdentityType.LocalService || CurrentIdentityType == IdentityType.NetworkService || CurrentIdentityType == IdentityType.LocalSystem || CurrentIdentityType == IdentityType.ApplicationPoolIdentity || CurrentIdentityType == IdentityType.WindowsServiceVirtualAccount)))
		{
			return;
		}
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = GetMachineRelativeSecurityIdentifier(configurationDatabase.Server, out isMachineAccount);
		try
		{
			ULS.SendTraceTag(946108793u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The {0} process on the machine, {1}, is about to grant the account {2} of type {3} access to the {4} database.\n{5}", Process.GetCurrentProcess().ProcessName, Environment.MachineName, Username, CurrentIdentityType.ToString(), configurationDatabase.DatabaseConnectionString, string.Empty);
			if (base.Parent is SPWebService && base.Parent.Name == SPConstants.AdminObjectName)
			{
				configurationDatabase.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
				configurationDatabase.GrantAccess(machineRelativeSecurityIdentifier, "db_accessadmin");
				try
				{
					configurationDatabase.GrantServerAccess(machineRelativeSecurityIdentifier, "dbcreator");
					configurationDatabase.GrantServerAccess(machineRelativeSecurityIdentifier, "securityadmin");
				}
				catch
				{
					ULS.SendTraceTag(947483190u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The Farm Account could not be added to the dbcreator or securityadmin roles on the configuration database server.  Some features such as content database creation may not work until the Farm Account is manually added to these server roles.  This condition is expected if clean databases are being created manually.");
				}
				{
					foreach (SPDatabaseServiceInstance instance in configurationDatabase.ServiceInstance.Service.Instances)
					{
						try
						{
							instance.GrantViewServerStatePermission(machineRelativeSecurityIdentifier);
						}
						catch
						{
						}
					}
					return;
				}
			}
			GrantAccessToConfigurationDatabaseStoredProcedures(machineRelativeSecurityIdentifier);
		}
		catch
		{
			if (!isMachineAccount)
			{
				throw;
			}
		}
	}

	internal string GetRelativeApplicationPoolIdentity(SPServer server, out bool isMachineAccount)
	{
		SecurityIdentifier machineRelativeSecurityIdentifier = GetMachineRelativeSecurityIdentifier(server, out isMachineAccount);
		return ((NTAccount)machineRelativeSecurityIdentifier.Translate(typeof(NTAccount))).Value;
	}

	internal SecurityIdentifier GetMachineRelativeSecurityIdentifier(SPServer server, out bool isMachineAccount)
	{
		isMachineAccount = true;
		string machineAccount = SPServer.MachineAccount;
		if (CurrentIdentityType == IdentityType.SpecificUser || CurrentIdentityType == IdentityType.LocalService || SPServer.IsLocalAddress(server.Address) || machineAccount == null)
		{
			isMachineAccount = false;
			return GetCurrentSecurityIdentifier();
		}
		return SPUserUtility.AccountNameToSid(machineAccount);
	}

	private void GrantAccessToConfigurationDatabaseStoredProcedures(SecurityIdentifier sid)
	{
		GrantAccessToConfigurationDatabaseStoredProcedures(sid, base.Farm);
	}

	internal static void GrantAccessToConfigurationDatabaseStoredProcedures(SecurityIdentifier sid, SPFarm farm)
	{
		ULS.SendTraceTag(959722611u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Granting {0} read access to the configuration database, {1}.", sid.ToString(), farm.ConfigurationDatabase.Name);
		farm.ConfigurationDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
		SPDatabase siteMapDatabase = SPWebService.ContentService.SiteMapDatabase;
		if (siteMapDatabase != null)
		{
			siteMapDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
		}
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(farm);
		SPContentDatabase sPContentDatabase = null;
		if (instanceLocalToFarm != null)
		{
			using SPSite sPSite = instanceLocalToFarm.Sites["/"];
			if (sPSite != null)
			{
				sPContentDatabase = sPSite.ContentDatabase;
			}
		}
		if (sPContentDatabase != null)
		{
			sPContentDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
		}
	}

	internal bool CanReadPerfCounters()
	{
		bool result = false;
		if (CurrentIdentityType == IdentityType.LocalSystem || CurrentIdentityType == IdentityType.LocalService)
		{
			result = true;
		}
		else if (CurrentIdentityType == IdentityType.SpecificUser)
		{
			result = IsMemberOfPerfMonUserOrAdminGroup();
		}
		return result;
	}

	private void CheckNewAccount(SecurityIdentifier sid)
	{
		SPUserUtility.WarnIfLocalAccountOnFarm(sid, Name);
	}

	internal void AddToBuiltInGroup(WellKnownSidType sidType)
	{
		string wellKnownAccountName = SPProvisioningAssistant.GetWellKnownAccountName(sidType);
		try
		{
			SPNetApi32.NetLocalGroupAddMember(wellKnownAccountName, GetCurrentUsername());
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(892744292u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to add user to the {0} Group with {1}.", wellKnownAccountName, ex.Message);
		}
	}

	internal void RemoveFromBuiltInGroup(WellKnownSidType sidType)
	{
		string wellKnownAccountName = SPProvisioningAssistant.GetWellKnownAccountName(sidType);
		try
		{
			SPNetApi32.NetLocalGroupDelMember(wellKnownAccountName, Username);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(892744293u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to remove user from the {0} Group with {1}", wellKnownAccountName, ex.Message);
		}
	}

	internal WindowsIdentity GetWindowsIdentity()
	{
		WindowsIdentity result = null;
		SecurityIdentifier currentSecurityIdentifier = GetCurrentSecurityIdentifier();
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (currentSecurityIdentifier.Equals(current.User))
		{
			result = current;
		}
		else if (ManagedAccount != null)
		{
			try
			{
				if (ManagedAccount.UPNName != null)
				{
					result = new WindowsIdentity(ManagedAccount.UPNName);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(892744294u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to logon user {0} with error {1} ", ManagedAccount.UPNName, ex.Message);
			}
			catch (SecurityException ex2)
			{
				ULS.SendTraceTag(892744295u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The caller does not have the correct permissions to create WindowsIdentity for {0} with error {1}.", ManagedAccount.UPNName, ex2.Message);
			}
			catch (InvalidOperationException ex3)
			{
				ULS.SendTraceTag(897150061u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to translate {0} to its UPN name. {1}", ManagedAccount.Username, ex3.Message);
			}
			catch (Win32Exception ex4)
			{
				ULS.SendTraceTag(897150062u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to translate {0} to its UPN name. {1}", ManagedAccount.Username, ex4.Message);
			}
		}
		return result;
	}

	internal bool IsMemberOfAdminGroup()
	{
		using WindowsIdentity windowsIdentity = GetWindowsIdentity();
		if (windowsIdentity != null)
		{
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
			return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
		}
		return false;
	}

	internal bool IsMemberOfPerfMonUserOrAdminGroup()
	{
		new SecurityIdentifier(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid, null);
		bool result = false;
		WindowsIdentity windowsIdentity = null;
		try
		{
			windowsIdentity = GetWindowsIdentity();
			if (windowsIdentity != null)
			{
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
				if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
				{
					AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceLoggingUsersSid);
				}
			}
		}
		finally
		{
			windowsIdentity?.Dispose();
		}
		return result;
	}
}
