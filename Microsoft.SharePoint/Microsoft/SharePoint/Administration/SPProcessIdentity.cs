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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200072E RID: 1838
	[Guid("E98B581E-6AEC-491f-AC4A-8E2DB794C33E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPProcessIdentity : SPPersistedObject
	{
		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x060047AD RID: 18349 RVA: 0x00234314 File Offset: 0x00232514
		// (set) Token: 0x060047AE RID: 18350 RVA: 0x0023431C File Offset: 0x0023251C
		public IdentityType CurrentIdentityType
		{
			get
			{
				return this.m_IdentityType;
			}
			set
			{
				if (this is SPApplicationPool && (value == IdentityType.LocalSystem || value == IdentityType.LocalService))
				{
					throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount", new object[0]));
				}
				if (base.WasCreated && this.m_FormerUsername == null)
				{
					this.m_FormerUsername = this.Username;
				}
				this.m_IdentityType = value;
				this.m_CurrentSecurityIdentifier = null;
			}
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x00234378 File Offset: 0x00232578
		public SecurityIdentifier CurrentSecurityIdentifier
		{
			get
			{
				if (null == this.m_CurrentSecurityIdentifier)
				{
					this.m_CurrentSecurityIdentifier = this.GetCurrentSecurityIdentifier();
				}
				return this.m_CurrentSecurityIdentifier;
			}
		}

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x060047B0 RID: 18352 RVA: 0x0023439A File Offset: 0x0023259A
		// (set) Token: 0x060047B1 RID: 18353 RVA: 0x002343A2 File Offset: 0x002325A2
		public SPManagedAccount ManagedAccount
		{
			get
			{
				return this.m_ManagedAccount;
			}
			set
			{
				if (null != value)
				{
					this.CheckNewAccount(value.Sid);
				}
				this.m_ManagedAccount = value;
			}
		}

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x060047B2 RID: 18354 RVA: 0x002343C0 File Offset: 0x002325C0
		// (set) Token: 0x060047B3 RID: 18355 RVA: 0x002343C8 File Offset: 0x002325C8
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
				bool flag = value.IdentityType == IdentityType.SpecificUser && (null == this.ManagedAccount || 0 != this.GetCurrentSecurityIdentifier().CompareTo(value.SecurityIdentifier));
				this.CurrentIdentityType = value.IdentityType;
				if (flag)
				{
					this.m_UpdateManagedAccount = true;
					this.ManagedAccount = value.FindOrCreateManagedAccount();
				}
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccountIdentityType(value.IdentityType))
				{
					if (value.IdentityType == IdentityType.ApplicationPoolIdentity && this is SPApplicationPool)
					{
						this.m_Username = SPUserUtility.GetIisAppPoolVirtualAccountName(this.Name);
					}
					else if (value.IdentityType == IdentityType.WindowsServiceVirtualAccount && base.Parent != null && base.Parent is SPWindowsService)
					{
						this.m_Username = SPUserUtility.GetNTServiceVirtualAccountName(base.Parent.Name);
					}
					this.ManagedAccount = null;
				}
			}
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x002344B4 File Offset: 0x002326B4
		internal void UpgradeToV4ManagedAccount()
		{
			if (IdentityType.SpecificUser != this.CurrentIdentityType)
			{
				if (null != this.m_Password)
				{
					this.m_Password = null;
					this.Update();
				}
				return;
			}
			try
			{
				if (!(null != this.ManagedAccount))
				{
					this.m_UpgradingToManagedAccount = true;
					this.Username = this.m_Username;
					SPCredentialManager.FallBackToV3RegKey = true;
					try
					{
						this.SetPassword(this.m_Password.SecureStringValue);
					}
					catch (Win32Exception ex)
					{
						if (5 != ex.NativeErrorCode)
						{
							throw;
						}
						if (base.Parent is SPTimerService)
						{
							SPManager.Instance.Session.Log.ErrorTag(2467087U, SPResource.GetString("RunUpgradeWithWait", new object[] { this.m_Username, "PSConfig.exe -cmd helpcollections -installall -cmd secureresources -cmd services -install -provision -cmd installfeatures -cmd upgrade -inplace v2v -passphrase YourPassphrase -wait -cmd applicationcontent -install" }));
						}
						SPManager.Instance.Session.Log.ErrorTag(2467088U, SPResource.GetString("BadPasswordDuringUpgrade", new object[] { this.m_Username }));
						ULS.SendTraceTag(1664710704U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error during upgrade to v4 account for {0}: {1}", new object[] { this.m_Username, ex.Message });
						this.ManagedAccount.SetSecurePasswordWithoutValidation(this.m_Password.SecureStringValue);
					}
					this.Update();
				}
			}
			finally
			{
				SPCredentialManager.FallBackToV3RegKey = false;
				this.m_UpgradingToManagedAccount = false;
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x060047B5 RID: 18357 RVA: 0x00234644 File Offset: 0x00232844
		// (set) Token: 0x060047B6 RID: 18358 RVA: 0x0023464C File Offset: 0x0023284C
		public string Username
		{
			get
			{
				return this.GetCurrentUsername();
			}
			set
			{
				if (!this.m_UpgradingToManagedAccount && base.WasCreated && this.m_FormerUsername == null)
				{
					this.m_FormerUsername = this.Username;
				}
				if (string.IsNullOrEmpty(value))
				{
					this.ManagedAccount = null;
					return;
				}
				this.CheckNewAccount(SPUserUtility.AccountNameToSid(value));
				if (new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value == value)
				{
					this.CurrentIdentityType = IdentityType.LocalService;
					this.ManagedAccount = null;
					return;
				}
				if (new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value == value)
				{
					this.CurrentIdentityType = IdentityType.LocalSystem;
					this.ManagedAccount = null;
					return;
				}
				if (new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value == value)
				{
					this.CurrentIdentityType = IdentityType.NetworkService;
					this.ManagedAccount = null;
					return;
				}
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsIISAppPoolVirtualAccount(value))
				{
					this.CurrentIdentityType = IdentityType.ApplicationPoolIdentity;
					this.m_Username = value;
					this.ManagedAccount = null;
					return;
				}
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccount(value))
				{
					this.CurrentIdentityType = IdentityType.WindowsServiceVirtualAccount;
					this.m_Username = value;
					this.ManagedAccount = null;
					return;
				}
				SPFarm farm = base.Farm;
				SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(farm);
				bool flag;
				SPManagedAccount spmanagedAccount = spfarmManagedAccountCollection.FindOrCreateAccount(value, out flag);
				if (!flag)
				{
					this.m_UpdateManagedAccount = true;
				}
				this.ManagedAccount = spmanagedAccount;
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x060047B7 RID: 18359 RVA: 0x002347A6 File Offset: 0x002329A6
		internal byte[] RawSid
		{
			get
			{
				return this.m_Sid;
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x060047B8 RID: 18360 RVA: 0x002347AE File Offset: 0x002329AE
		// (set) Token: 0x060047B9 RID: 18361 RVA: 0x002347B5 File Offset: 0x002329B5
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

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x060047BA RID: 18362 RVA: 0x002347BC File Offset: 0x002329BC
		// (set) Token: 0x060047BB RID: 18363 RVA: 0x002347C3 File Offset: 0x002329C3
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

		// Token: 0x060047BC RID: 18364 RVA: 0x002347CC File Offset: 0x002329CC
		internal SecureString V3SecurePassword()
		{
			SecureString secureString = null;
			bool fallBackToV3RegKey = SPCredentialManager.FallBackToV3RegKey;
			try
			{
				SPCredentialManager.FallBackToV3RegKey = true;
				if (null != this.m_Password)
				{
					secureString = this.m_Password.SecureStringValue;
				}
			}
			finally
			{
				SPCredentialManager.FallBackToV3RegKey = fallBackToV3RegKey;
			}
			return secureString;
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x0023481C File Offset: 0x00232A1C
		public bool SetPassword(SecureString value)
		{
			if (!(null == this.ManagedAccount))
			{
				bool flag = this.ManagedAccount.SetPassword(value);
				this.m_IsPasswordSet = true;
				this.m_UpdateManagedAccount = true;
				return flag;
			}
			if (IdentityType.SpecificUser == this.m_IdentityType)
			{
				throw new InvalidOperationException();
			}
			return false;
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x060047BE RID: 18366 RVA: 0x00234864 File Offset: 0x00232A64
		// (set) Token: 0x060047BF RID: 18367 RVA: 0x0023486C File Offset: 0x00232A6C
		public bool IsCredentialUpdateEnabled
		{
			get
			{
				return this.m_IsCredentialUpdateEnabled;
			}
			set
			{
				this.m_IsCredentialUpdateEnabled = value;
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x060047C0 RID: 18368 RVA: 0x00234875 File Offset: 0x00232A75
		// (set) Token: 0x060047C1 RID: 18369 RVA: 0x0023487D File Offset: 0x00232A7D
		public bool IsCredentialDeploymentEnabled
		{
			get
			{
				return this.m_IsCredentialDeploymentEnabled;
			}
			set
			{
				this.m_IsCredentialDeploymentEnabled = value;
			}
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x060047C2 RID: 18370 RVA: 0x00234886 File Offset: 0x00232A86
		// (set) Token: 0x060047C3 RID: 18371 RVA: 0x002348A9 File Offset: 0x00232AA9
		internal bool CanMonitorPerformanceCounters
		{
			get
			{
				if (!this.m_HasCheckedMemberShip)
				{
					this.m_CanMonitorPerfCounter = this.CanReadPerfCounters();
					this.m_HasCheckedMemberShip = true;
				}
				return this.m_CanMonitorPerfCounter;
			}
			set
			{
				if (this.CurrentIdentityType == IdentityType.SpecificUser || this.CurrentIdentityType == IdentityType.NetworkService)
				{
					if (value)
					{
						this.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
						return;
					}
					this.RemoveFromBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
				}
			}
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x002348D1 File Offset: 0x00232AD1
		public SPProcessIdentity()
		{
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x002348E7 File Offset: 0x00232AE7
		public SPProcessIdentity(string name, SPPersistedObject persistedObject)
			: base(name, persistedObject)
		{
			this.m_IdentityType = IdentityType.LocalService;
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x00234908 File Offset: 0x00232B08
		public override void Update()
		{
			ULS.SendTraceTag(943219563U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProcessIdentity.Update({0},{1})", new object[] { this.CurrentIdentityType, this.Username }) });
			this.m_Sid = this.GetCurrentSid();
			bool wasCreated = base.WasCreated;
			if (IdentityType.SpecificUser != this.CurrentIdentityType)
			{
				this.ManagedAccount = null;
			}
			if (null != this.ManagedAccount)
			{
				this.m_Password = null;
				if (this.m_UpdateManagedAccount)
				{
					this.ManagedAccount.Update();
					this.m_UpdateManagedAccount = false;
				}
			}
			base.Update();
			bool flag = !wasCreated || (this.m_FormerUsername != null && !string.Equals(this.m_FormerUsername, this.Username, StringComparison.InvariantCultureIgnoreCase));
			if (flag || this.m_IsPasswordSet)
			{
				this.UpdateCredentialsInternal(this.m_FormerUsername);
			}
			if (flag && !(base.Parent is SPDatabaseService) && !(base.Parent is SPTimerService))
			{
				this.GrantIdentityDatabaseAccess();
			}
			this.m_FormerUsername = null;
			this.m_IsPasswordSet = false;
			ULS.SendTraceTag(943219564U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProcessIdentity.Update" });
		}

		// Token: 0x060047C7 RID: 18375 RVA: 0x00234A54 File Offset: 0x00232C54
		public override void Provision()
		{
			if (null == this.ManagedAccount)
			{
				this.ProvisionInternal(null, false);
				return;
			}
			this.ManagedAccount.Deploy(this, false);
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x00234A7C File Offset: 0x00232C7C
		public void Deploy()
		{
			if (base.Parent is SPDatabaseService)
			{
				return;
			}
			string text = "Unexpected";
			switch (this.CurrentIdentityType)
			{
			case IdentityType.LocalSystem:
				text = "LocalSystem";
				break;
			case IdentityType.LocalService:
				text = "LocalService";
				break;
			case IdentityType.NetworkService:
				text = "NetworkService";
				break;
			case IdentityType.SpecificUser:
				if (this.ManagedAccount != null)
				{
					text = this.ManagedAccount.DisplayName;
				}
				break;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SPWindowsService spwindowsService = base.Parent as SPWindowsService;
			if (spwindowsService != null)
			{
				SPCredentialDeployment.DeployWindowsServiceCredentials(spwindowsService);
				dictionary["Type"] = "Windows Service";
				dictionary["Service"] = base.Parent.DisplayName;
				dictionary["CurrentIdentityType"] = Convert.ToString(this.CurrentIdentityType);
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", text, dictionary);
				return;
			}
			SPApplicationPool spapplicationPool = this as SPApplicationPool;
			if (spapplicationPool == null)
			{
				return;
			}
			SPWebService spwebService = base.Parent as SPWebService;
			if (spwebService == null)
			{
				return;
			}
			if (spwebService.Name == SPConstants.AdminObjectName)
			{
				SPCredentialDeployment.DeployAdminAppPoolCredentials(spapplicationPool);
				dictionary["Type"] = "Farm Account";
				dictionary["Service"] = this.Name;
				dictionary["CurrentIdentityType"] = Convert.ToString(this.CurrentIdentityType);
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", text, dictionary);
				return;
			}
			SPCredentialDeployment.DeployContentAppPoolCredentials(spapplicationPool);
			dictionary["Type"] = "Web Application Pool";
			dictionary["Service"] = base.Parent.DisplayName;
			dictionary["CurrentIdentityType"] = Convert.ToString(this.CurrentIdentityType);
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", text, dictionary);
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x00234C40 File Offset: 0x00232E40
		private string GetCurrentUsername()
		{
			switch (this.CurrentIdentityType)
			{
			case IdentityType.LocalSystem:
				return new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value;
			case IdentityType.LocalService:
				return new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
			case IdentityType.NetworkService:
				return new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value;
			case IdentityType.SpecificUser:
				if (null == this.ManagedAccount && this.m_Username != null)
				{
					return this.m_Username;
				}
				return this.ManagedAccount.Username;
			case IdentityType.ApplicationPoolIdentity:
				return this.m_Username;
			case IdentityType.WindowsServiceVirtualAccount:
				if (!string.IsNullOrEmpty(this.m_Username))
				{
					return this.m_Username;
				}
				if (base.Parent != null && base.Parent is SPWindowsService)
				{
					return SPUserUtility.GetNTServiceVirtualAccountName(base.Parent.Name);
				}
				return null;
			}
			throw new ArgumentException();
		}

		// Token: 0x060047CA RID: 18378 RVA: 0x00234D5C File Offset: 0x00232F5C
		private byte[] GetCurrentSid()
		{
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccountIdentityType(this.m_IdentityType))
			{
				return new byte[0];
			}
			SecurityIdentifier currentSecurityIdentifier = this.GetCurrentSecurityIdentifier();
			byte[] array = new byte[currentSecurityIdentifier.BinaryLength];
			currentSecurityIdentifier.GetBinaryForm(array, 0);
			return array;
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x00234DA0 File Offset: 0x00232FA0
		internal SecurityIdentifier GetCurrentSecurityIdentifier()
		{
			IdentityType currentIdentityType = this.CurrentIdentityType;
			SecurityIdentifier securityIdentifier = SPProcessIdentity.IdentityTypeToWellKnownSecurityIdentifier(currentIdentityType);
			if (null == securityIdentifier)
			{
				if (IdentityType.SpecificUser == currentIdentityType)
				{
					securityIdentifier = this.ManagedAccount.Sid;
				}
				else if (currentIdentityType == IdentityType.ApplicationPoolIdentity)
				{
					securityIdentifier = SPUserUtility.AccountNameToSid(this.m_Username);
				}
				else
				{
					if (currentIdentityType != IdentityType.WindowsServiceVirtualAccount)
					{
						throw new ArgumentException();
					}
					securityIdentifier = SPUserUtility.AccountNameToSid(this.m_Username);
				}
			}
			return securityIdentifier;
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x00234E04 File Offset: 0x00233004
		internal static SecurityIdentifier IdentityTypeToWellKnownSecurityIdentifier(IdentityType type)
		{
			switch (type)
			{
			case IdentityType.LocalSystem:
				return new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
			case IdentityType.LocalService:
				return new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
			case IdentityType.NetworkService:
				return new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
			case IdentityType.SpecificUser:
				return null;
			case IdentityType.ApplicationPoolIdentity:
				return null;
			case IdentityType.WindowsServiceVirtualAccount:
				return null;
			}
			return null;
		}

		// Token: 0x060047CD RID: 18381 RVA: 0x00234E7C File Offset: 0x0023307C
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

		// Token: 0x060047CE RID: 18382 RVA: 0x00234EC4 File Offset: 0x002330C4
		internal void ProvisionInternal(SecureString sstrPassword, bool isRunningInTimer)
		{
			SPPersistedObject parent = base.Parent;
			if (parent is SPDatabaseService)
			{
				return;
			}
			bool flag = parent is SPWindowsService;
			SPTimerService sptimerService = parent as SPTimerService;
			bool flag2 = sptimerService != null && sptimerService.Name == SPConstants.TimerServiceName;
			bool flag3 = flag2 && isRunningInTimer;
			SPWebService spwebService = parent as SPWebService;
			bool flag4 = flag2 || (spwebService != null && spwebService.Name == SPConstants.AdminObjectName);
			bool flag5 = false;
			if (parent != null && (this.CurrentIdentityType == IdentityType.SpecificUser || SPUserUtility.IsVirtualAccountIdentityType(this.CurrentIdentityType)))
			{
				flag5 = parent.GetType().IsDefined(typeof(LaunchOnBehalfOfPrivilegeAttribute), true) || (spwebService != null && !flag4);
			}
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !flag3)
			{
				SPProvisioningAssistant.ProvisionProcessIdentity(this.Username, sstrPassword, this.CurrentIdentityType, flag4, flag, flag5, parent.Name, flag3);
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				try
				{
					if (!administrationOperation.DoProvisionProcessIdentity(this.Username, SPSecureString.ToString(sstrPassword), (int)this.CurrentIdentityType, flag4, flag, flag5, parent.Name, flag3))
					{
						throw new InvalidOperationException(SPResource.GetString("ProcessIdentityProvisionFailed", new object[0]));
					}
				}
				catch (RemotingException)
				{
					throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
				}
				catch (Exception ex)
				{
					if (flag)
					{
						ULSEvent.eventULS7040.Send(SPResource.GetString("WindowsServiceProvisionEvent", new object[]
						{
							parent.Name,
							Microsoft.SharePoint.Utilities.SPUtilityInternal.CurrentUserIdentity.Name
						}), ex.Message);
					}
					throw;
				}
			}
			if (flag)
			{
				ULSEvent.eventULS7041.Send(SPResource.GetString("WindowsServiceProvisionEvent", new object[]
				{
					parent.Name,
					Microsoft.SharePoint.Utilities.SPUtilityInternal.CurrentUserIdentity.Name
				}));
			}
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x002350C0 File Offset: 0x002332C0
		private void UpdateCredentialsInternal(string formerUsername)
		{
			SPPersistedObject parent = base.Parent;
			if (parent is SPDatabaseService)
			{
				return;
			}
			SPWindowsService spwindowsService = parent as SPWindowsService;
			if (spwindowsService != null)
			{
				spwindowsService.UpdateCredentials(formerUsername);
				return;
			}
			SPApplicationPool spapplicationPool = this as SPApplicationPool;
			if (spapplicationPool != null)
			{
				spapplicationPool.UpdateCredentials(formerUsername);
			}
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x0023510C File Offset: 0x0023330C
		protected virtual void GrantIdentityDatabaseAccess()
		{
			SPConfigurationDatabase configurationDatabase = base.ConfigurationDatabase;
			if (!string.IsNullOrEmpty(configurationDatabase.Username))
			{
				return;
			}
			if (SPServer.LocalServerRole != SPServerRole.SingleServer && (this.CurrentIdentityType == IdentityType.LocalService || this.CurrentIdentityType == IdentityType.NetworkService || this.CurrentIdentityType == IdentityType.LocalSystem || this.CurrentIdentityType == IdentityType.ApplicationPoolIdentity || this.CurrentIdentityType == IdentityType.WindowsServiceVirtualAccount))
			{
				return;
			}
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = this.GetMachineRelativeSecurityIdentifier(configurationDatabase.Server, out flag);
			try
			{
				ULS.SendTraceTag(946108793U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The {0} process on the machine, {1}, is about to grant the account {2} of type {3} access to the {4} database.\n{5}", new object[]
				{
					Process.GetCurrentProcess().ProcessName,
					Environment.MachineName,
					this.Username,
					this.CurrentIdentityType.ToString(),
					configurationDatabase.DatabaseConnectionString,
					string.Empty
				});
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
						ULS.SendTraceTag(947483190U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The Farm Account could not be added to the dbcreator or securityadmin roles on the configuration database server.  Some features such as content database creation may not work until the Farm Account is manually added to these server roles.  This condition is expected if clean databases are being created manually.");
					}
					using (IEnumerator<SPServiceInstance> enumerator = configurationDatabase.ServiceInstance.Service.Instances.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SPServiceInstance spserviceInstance = enumerator.Current;
							SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
							try
							{
								spdatabaseServiceInstance.GrantViewServerStatePermission(machineRelativeSecurityIdentifier);
							}
							catch
							{
							}
						}
						goto IL_0187;
					}
				}
				this.GrantAccessToConfigurationDatabaseStoredProcedures(machineRelativeSecurityIdentifier);
				IL_0187:;
			}
			catch
			{
				if (!flag)
				{
					throw;
				}
			}
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x00235310 File Offset: 0x00233510
		internal string GetRelativeApplicationPoolIdentity(SPServer server, out bool isMachineAccount)
		{
			SecurityIdentifier machineRelativeSecurityIdentifier = this.GetMachineRelativeSecurityIdentifier(server, out isMachineAccount);
			return ((NTAccount)machineRelativeSecurityIdentifier.Translate(typeof(NTAccount))).Value;
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x00235340 File Offset: 0x00233540
		internal SecurityIdentifier GetMachineRelativeSecurityIdentifier(SPServer server, out bool isMachineAccount)
		{
			isMachineAccount = true;
			string machineAccount = SPServer.MachineAccount;
			if (this.CurrentIdentityType == IdentityType.SpecificUser || this.CurrentIdentityType == IdentityType.LocalService || SPServer.IsLocalAddress(server.Address, true) || machineAccount == null)
			{
				isMachineAccount = false;
				return this.GetCurrentSecurityIdentifier();
			}
			return SPUserUtility.AccountNameToSid(machineAccount);
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x00235389 File Offset: 0x00233589
		private void GrantAccessToConfigurationDatabaseStoredProcedures(SecurityIdentifier sid)
		{
			SPProcessIdentity.GrantAccessToConfigurationDatabaseStoredProcedures(sid, base.Farm);
		}

		// Token: 0x060047D4 RID: 18388 RVA: 0x00235398 File Offset: 0x00233598
		internal static void GrantAccessToConfigurationDatabaseStoredProcedures(SecurityIdentifier sid, SPFarm farm)
		{
			ULS.SendTraceTag(959722611U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Granting {0} read access to the configuration database, {1}.", new object[]
			{
				sid.ToString(),
				farm.ConfigurationDatabase.Name
			});
			farm.ConfigurationDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
			SPDatabase siteMapDatabase = SPWebService.ContentService.SiteMapDatabase;
			if (siteMapDatabase != null)
			{
				siteMapDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
			}
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(farm);
			SPContentDatabase spcontentDatabase = null;
			if (instanceLocalToFarm != null)
			{
				using (SPSite spsite = instanceLocalToFarm.Sites["/"])
				{
					if (spsite != null)
					{
						spcontentDatabase = spsite.ContentDatabase;
					}
				}
			}
			if (spcontentDatabase != null)
			{
				spcontentDatabase.GrantAccess(sid, SPConstants.ContentApplicationSqlRole);
			}
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x00235470 File Offset: 0x00233670
		internal bool CanReadPerfCounters()
		{
			bool flag = false;
			if (this.CurrentIdentityType == IdentityType.LocalSystem || this.CurrentIdentityType == IdentityType.LocalService)
			{
				flag = true;
			}
			else if (this.CurrentIdentityType == IdentityType.SpecificUser)
			{
				flag = this.IsMemberOfPerfMonUserOrAdminGroup();
			}
			return flag;
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x002354A5 File Offset: 0x002336A5
		private void CheckNewAccount(SecurityIdentifier sid)
		{
			SPUserUtility.WarnIfLocalAccountOnFarm(sid, this.Name);
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x002354B4 File Offset: 0x002336B4
		internal void AddToBuiltInGroup(WellKnownSidType sidType)
		{
			string wellKnownAccountName = SPProvisioningAssistant.GetWellKnownAccountName(sidType);
			try
			{
				SPNetApi32.NetLocalGroupAddMember(wellKnownAccountName, this.GetCurrentUsername());
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(892744292U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to add user to the {0} Group with {1}.", new object[] { wellKnownAccountName, ex.Message });
			}
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x00235514 File Offset: 0x00233714
		internal void RemoveFromBuiltInGroup(WellKnownSidType sidType)
		{
			string wellKnownAccountName = SPProvisioningAssistant.GetWellKnownAccountName(sidType);
			try
			{
				SPNetApi32.NetLocalGroupDelMember(wellKnownAccountName, this.Username);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(892744293U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to remove user from the {0} Group with {1}", new object[] { wellKnownAccountName, ex.Message });
			}
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x00235574 File Offset: 0x00233774
		internal WindowsIdentity GetWindowsIdentity()
		{
			WindowsIdentity windowsIdentity = null;
			SecurityIdentifier currentSecurityIdentifier = this.GetCurrentSecurityIdentifier();
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			if (currentSecurityIdentifier.Equals(current.User))
			{
				windowsIdentity = current;
			}
			else if (this.ManagedAccount != null)
			{
				try
				{
					if (this.ManagedAccount.UPNName != null)
					{
						windowsIdentity = new WindowsIdentity(this.ManagedAccount.UPNName);
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(892744294U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to logon user {0} with error {1} ", new object[]
					{
						this.ManagedAccount.UPNName,
						ex.Message
					});
				}
				catch (SecurityException ex2)
				{
					ULS.SendTraceTag(892744295U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The caller does not have the correct permissions to create WindowsIdentity for {0} with error {1}.", new object[]
					{
						this.ManagedAccount.UPNName,
						ex2.Message
					});
				}
				catch (InvalidOperationException ex3)
				{
					ULS.SendTraceTag(897150061U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to translate {0} to its UPN name. {1}", new object[]
					{
						this.ManagedAccount.Username,
						ex3.Message
					});
				}
				catch (Win32Exception ex4)
				{
					ULS.SendTraceTag(897150062U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to translate {0} to its UPN name. {1}", new object[]
					{
						this.ManagedAccount.Username,
						ex4.Message
					});
				}
			}
			return windowsIdentity;
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x00235708 File Offset: 0x00233908
		internal bool IsMemberOfAdminGroup()
		{
			bool flag;
			using (WindowsIdentity windowsIdentity = this.GetWindowsIdentity())
			{
				if (windowsIdentity != null)
				{
					WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
					flag = windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x00235754 File Offset: 0x00233954
		internal bool IsMemberOfPerfMonUserOrAdminGroup()
		{
			new SecurityIdentifier(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid, null);
			bool flag = false;
			WindowsIdentity windowsIdentity = null;
			try
			{
				windowsIdentity = this.GetWindowsIdentity();
				if (windowsIdentity != null)
				{
					WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
					if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
					{
						this.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceLoggingUsersSid);
					}
				}
			}
			finally
			{
				if (windowsIdentity != null)
				{
					windowsIdentity.Dispose();
				}
			}
			return flag;
		}

		// Token: 0x04002CF0 RID: 11504
		[Persisted]
		private IdentityType m_IdentityType;

		// Token: 0x04002CF1 RID: 11505
		[Persisted]
		private string m_Username;

		// Token: 0x04002CF2 RID: 11506
		[Persisted]
		private SPEncryptedString m_Password;

		// Token: 0x04002CF3 RID: 11507
		[Persisted]
		private SPManagedAccount m_ManagedAccount;

		// Token: 0x04002CF4 RID: 11508
		[Persisted]
		private byte[] m_Sid;

		// Token: 0x04002CF5 RID: 11509
		[Persisted]
		private bool m_IsCredentialUpdateEnabled = true;

		// Token: 0x04002CF6 RID: 11510
		[Persisted]
		private bool m_IsCredentialDeploymentEnabled = true;

		// Token: 0x04002CF7 RID: 11511
		private string m_FormerUsername;

		// Token: 0x04002CF8 RID: 11512
		private bool m_IsPasswordSet;

		// Token: 0x04002CF9 RID: 11513
		private bool m_UpgradingToManagedAccount;

		// Token: 0x04002CFA RID: 11514
		private bool m_UpdateManagedAccount;

		// Token: 0x04002CFB RID: 11515
		private bool m_HasCheckedMemberShip;

		// Token: 0x04002CFC RID: 11516
		private bool m_CanMonitorPerfCounter;

		// Token: 0x04002CFD RID: 11517
		private SecurityIdentifier m_CurrentSecurityIdentifier;
	}
}
