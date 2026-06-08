using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B37 RID: 2871
	[Guid("F9338406-BA5D-456B-8502-E9E195DDC328")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIisWebServiceApplicationPool : SPPersistedObject
	{
		// Token: 0x06007B15 RID: 31509 RVA: 0x0038A4D0 File Offset: 0x003886D0
		public SPIisWebServiceApplicationPool()
		{
		}

		// Token: 0x06007B16 RID: 31510 RVA: 0x0038A4D8 File Offset: 0x003886D8
		private SPIisWebServiceApplicationPool(string name, SPIisWebServiceSettings parent, IdentityType identityType, SPManagedAccount managedAccount, SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions options)
			: base(name, parent)
		{
			if (string.IsNullOrEmpty("name"))
			{
				throw new ArgumentNullException("name");
			}
			if (null == managedAccount && IdentityType.SpecificUser == identityType)
			{
				throw new ArgumentException();
			}
			if (null != managedAccount && IdentityType.SpecificUser != identityType)
			{
				throw new ArgumentException();
			}
			this.m_IdentityType = identityType;
			this.m_ManagedAccount = managedAccount;
			this.m_Options = options;
		}

		// Token: 0x06007B17 RID: 31511 RVA: 0x0038A543 File Offset: 0x00388743
		internal static SPIisWebServiceApplicationPool Create(SPFarm farm, string name, SPProcessAccount processAccount)
		{
			return SPIisWebServiceApplicationPool.Create(farm, name, processAccount, SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.None);
		}

		// Token: 0x06007B18 RID: 31512 RVA: 0x0038A550 File Offset: 0x00388750
		internal static SPIisWebServiceApplicationPool Create(SPFarm farm, string name, SPProcessAccount processAccount, SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions options)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			if (string.IsNullOrEmpty("name"))
			{
				throw new ArgumentNullException("name");
			}
			if (processAccount == null)
			{
				throw new ArgumentNullException("processAccount");
			}
			SPIisWebServiceSettings orCreateDefault = SPIisWebServiceSettings.GetOrCreateDefault(farm);
			IdentityType identityType;
			SPManagedAccount spmanagedAccount;
			if (processAccount.IdentityType == IdentityType.ApplicationPoolIdentity)
			{
				identityType = processAccount.IdentityType;
				spmanagedAccount = null;
			}
			else if (processAccount.SecurityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				identityType = IdentityType.NetworkService;
				spmanagedAccount = null;
			}
			else if (processAccount.SecurityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				identityType = IdentityType.LocalService;
				spmanagedAccount = null;
			}
			else if (processAccount.SecurityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				identityType = IdentityType.LocalSystem;
				spmanagedAccount = null;
			}
			else
			{
				identityType = IdentityType.SpecificUser;
				spmanagedAccount = processAccount.FindOrCreateManagedAccount();
			}
			return new SPIisWebServiceApplicationPool(name, orCreateDefault, identityType, spmanagedAccount, options);
		}

		// Token: 0x06007B19 RID: 31513 RVA: 0x0038A604 File Offset: 0x00388804
		internal static SPIisWebServiceApplicationPool GetInstance(SPFarm farm, string name)
		{
			SPIisWebServiceSettings @default = SPIisWebServiceSettings.GetDefault(farm);
			if (null == @default)
			{
				return null;
			}
			return @default.GetChild<SPIisWebServiceApplicationPool>(name);
		}

		// Token: 0x06007B1A RID: 31514 RVA: 0x0038A62C File Offset: 0x0038882C
		public static SPIisWebServiceApplicationPool UpgradeFromProcessIdentity(SPProcessIdentity processIdentity, string name)
		{
			if (null == processIdentity)
			{
				throw new ArgumentNullException("processIdentity");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (!SPManager.PeekIsUpgradeRunning())
			{
				throw new InvalidOperationException();
			}
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(localOrThrow, name);
			if (null == spiisWebServiceApplicationPool)
			{
				NTAccount ntaccount = new NTAccount(processIdentity.Username);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905496U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					IdentityType identityType = SPProcessAccount.GetIdentityType(securityIdentifier);
					if (IdentityType.LocalService == identityType)
					{
						securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
					}
				}
				SPProcessAccount spprocessAccount = SPProcessAccount.LookupManagedAccount(securityIdentifier);
				spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(localOrThrow, name, spprocessAccount);
				spiisWebServiceApplicationPool.Update();
			}
			return spiisWebServiceApplicationPool;
		}

		// Token: 0x06007B1B RID: 31515 RVA: 0x0038A6F3 File Offset: 0x003888F3
		internal static SPIisWebServiceApplicationPool EnsureSystemDefault()
		{
			return SPIisWebServiceApplicationPool.Ensure(SPFarm.Local, "SharePoint Web Services System");
		}

		// Token: 0x06007B1C RID: 31516 RVA: 0x0038A704 File Offset: 0x00388904
		internal static SPIisWebServiceApplicationPool Ensure(SPFarm farm, string name)
		{
			if (null == farm)
			{
				return null;
			}
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(farm, name);
			if (null == spiisWebServiceApplicationPool)
			{
				SPProcessIdentity spprocessIdentity = null;
				string text = string.Format(CultureInfo.InvariantCulture, "{0}__ConfigureWithAppPoolAccount", new object[] { name.Replace(' ', '_') });
				if (SPUserUtility.VirtualAccountEnabled)
				{
					spprocessIdentity = SPIisWebServiceApplicationPool.GetApplicationPoolIdentityVirtualAccount(farm, name);
				}
				else if (farm.InitializationSettings.GetValue<bool>(text))
				{
					spprocessIdentity = SPIisWebServiceApplicationPool.GetApplicationPoolIdentity(farm);
				}
				if (spprocessIdentity == null)
				{
					SPTimerService timerService = farm.TimerService;
					if (null == timerService)
					{
						return null;
					}
					spprocessIdentity = timerService.ProcessIdentity;
					if (null == spprocessIdentity)
					{
						return null;
					}
					ULS.SendTraceTag(5256786U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating app pool with timer service credential.");
				}
				spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(farm, name, new SPProcessAccount(spprocessIdentity), SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.UseObjectNameAsIisObjectName);
				spiisWebServiceApplicationPool.Update(true);
			}
			return spiisWebServiceApplicationPool;
		}

		// Token: 0x06007B1D RID: 31517 RVA: 0x0038A7DC File Offset: 0x003889DC
		private static SPProcessIdentity GetApplicationPoolIdentityVirtualAccount(SPFarm farm, string appPoolName)
		{
			ULS.SendTraceTag(25486595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating app pool '{0}' using ApplicationPoolIdentity.", new object[] { appPoolName });
			SPProcessIdentity spprocessIdentity = new SPProcessIdentity(string.Empty, farm);
			spprocessIdentity.CurrentIdentityType = IdentityType.ApplicationPoolIdentity;
			spprocessIdentity.Username = SPUserUtility.GetIisAppPoolVirtualAccountName(appPoolName);
			spprocessIdentity.IsCredentialDeploymentEnabled = false;
			spprocessIdentity.IsCredentialUpdateEnabled = false;
			spprocessIdentity.Update(true);
			return spprocessIdentity;
		}

		// Token: 0x06007B1E RID: 31518 RVA: 0x0038A844 File Offset: 0x00388A44
		private static SPProcessIdentity GetApplicationPoolIdentity(SPFarm farm)
		{
			SPProcessIdentity spprocessIdentity = null;
			PSCredential pscredential = null;
			if (farm.InitializationSettings.TryGetSecret<PSCredential>("SPIisWebServiceApplicationPool", out pscredential))
			{
				ULS.SendTraceTag(5256787U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating app pool with configured credential.  UserName: {0}.", new object[] { pscredential.UserName });
				spprocessIdentity = new SPProcessIdentity(string.Empty, farm);
				spprocessIdentity.CurrentIdentityType = IdentityType.SpecificUser;
				spprocessIdentity.Username = pscredential.UserName;
				spprocessIdentity.SetPassword(pscredential.Password);
				spprocessIdentity.Update(true);
			}
			return spprocessIdentity;
		}

		// Token: 0x06007B1F RID: 31519 RVA: 0x0038A8C4 File Offset: 0x00388AC4
		internal static SPIisWebServiceApplicationPool EnsureSecurityTokenServiceDefault()
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(local, "SecurityTokenServiceApplicationPool");
			if (null == spiisWebServiceApplicationPool)
			{
				SPProcessAccount spprocessAccount;
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905497U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					spprocessAccount = SPProcessAccount.LocalSystem;
				}
				else if (SPUserUtility.VirtualAccountEnabled)
				{
					spprocessAccount = new SPProcessAccount(IdentityType.ApplicationPoolIdentity, null, null);
				}
				else
				{
					SPTimerService timerService = local.TimerService;
					if (null == timerService)
					{
						return null;
					}
					SPProcessIdentity processIdentity = timerService.ProcessIdentity;
					if (null == processIdentity)
					{
						return null;
					}
					spprocessAccount = new SPProcessAccount(processIdentity);
				}
				SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions spiisWebServiceApplicationPoolOptions = SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.RecycleDaily;
				spiisWebServiceApplicationPoolOptions |= SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.UseObjectNameAsIisObjectName;
				spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(local, "SecurityTokenServiceApplicationPool", spprocessAccount, spiisWebServiceApplicationPoolOptions);
				spiisWebServiceApplicationPool.Update(true);
			}
			return spiisWebServiceApplicationPool;
		}

		// Token: 0x170023D2 RID: 9170
		// (get) Token: 0x06007B20 RID: 31520 RVA: 0x0038A982 File Offset: 0x00388B82
		public new string Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x170023D3 RID: 9171
		// (get) Token: 0x06007B21 RID: 31521 RVA: 0x0038A98C File Offset: 0x00388B8C
		internal string IisObjectName
		{
			get
			{
				string text;
				if ((SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.UseObjectNameAsIisObjectName & this.m_Options) > SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.None)
				{
					text = this.Name;
				}
				else
				{
					text = base.Id.ToString("N");
				}
				return text;
			}
		}

		// Token: 0x170023D4 RID: 9172
		// (get) Token: 0x06007B22 RID: 31522 RVA: 0x0038A9C4 File Offset: 0x00388BC4
		internal IdentityType CurrentIdentityType
		{
			get
			{
				return this.m_IdentityType;
			}
		}

		// Token: 0x170023D5 RID: 9173
		// (get) Token: 0x06007B23 RID: 31523 RVA: 0x0038A9CC File Offset: 0x00388BCC
		internal SPManagedAccount ManagedAccount
		{
			get
			{
				return this.m_ManagedAccount;
			}
		}

		// Token: 0x170023D6 RID: 9174
		// (get) Token: 0x06007B24 RID: 31524 RVA: 0x0038A9D4 File Offset: 0x00388BD4
		// (set) Token: 0x06007B25 RID: 31525 RVA: 0x0038AA43 File Offset: 0x00388C43
		public SPProcessAccount ProcessAccount
		{
			get
			{
				SPProcessAccount spprocessAccount;
				if (null != this.m_ManagedAccount)
				{
					spprocessAccount = new SPProcessAccount(this.m_ManagedAccount);
				}
				else if (IdentityType.ApplicationPoolIdentity == this.m_IdentityType)
				{
					SecurityIdentifier securityIdentifier = this.TryGetSecurityIdentifier();
					spprocessAccount = new SPProcessAccount(IdentityType.ApplicationPoolIdentity, securityIdentifier, null);
				}
				else if (IdentityType.WindowsServiceVirtualAccount == this.m_IdentityType)
				{
					SecurityIdentifier securityIdentifier2 = this.TryGetSecurityIdentifier();
					spprocessAccount = new SPProcessAccount(IdentityType.WindowsServiceVirtualAccount, securityIdentifier2, null);
				}
				else
				{
					spprocessAccount = new SPProcessAccount(this.GetSecurityIdentifier(), null);
				}
				return spprocessAccount;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ManagedAccount = value.ManagedAccount;
				this.m_IdentityType = value.IdentityType;
				this.m_IdentityChanged = true;
			}
		}

		// Token: 0x06007B26 RID: 31526 RVA: 0x0038AA74 File Offset: 0x00388C74
		public SecurityIdentifier GetSecurityIdentifier()
		{
			SecurityIdentifier securityIdentifier;
			if (IdentityType.SpecificUser == this.m_IdentityType && null != this.m_ManagedAccount)
			{
				securityIdentifier = this.m_ManagedAccount.Sid;
			}
			else if (IdentityType.NetworkService == this.m_IdentityType)
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
			}
			else if (IdentityType.LocalService == this.m_IdentityType)
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
			}
			else if (this.m_IdentityType == IdentityType.LocalSystem)
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
			}
			else
			{
				if (IdentityType.ApplicationPoolIdentity != this.m_IdentityType)
				{
					throw new NotSupportedException();
				}
				securityIdentifier = SPUserUtility.GetIisAppPoolVirtualAccountSid(this.IisObjectName);
			}
			return securityIdentifier;
		}

		// Token: 0x06007B27 RID: 31527 RVA: 0x0038AB00 File Offset: 0x00388D00
		internal SecurityIdentifier TryGetSecurityIdentifier()
		{
			SecurityIdentifier securityIdentifier = null;
			try
			{
				securityIdentifier = this.GetSecurityIdentifier();
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(25486596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to get security identifier for App pool '{0}'. Exception {1}.", new object[] { this.IisObjectName, ex });
				securityIdentifier = null;
			}
			return securityIdentifier;
		}

		// Token: 0x06007B28 RID: 31528 RVA: 0x0038AB5C File Offset: 0x00388D5C
		public override void Update()
		{
			if (!base.Parent.WasCreated)
			{
				base.Parent.Update(true);
			}
			if (null != this.m_ManagedAccount && !this.m_ManagedAccount.WasCreated)
			{
				this.m_ManagedAccount.Update(true);
			}
			base.Update();
			if (this.m_IdentityChanged)
			{
				this.m_IdentityChanged = false;
				this.RaiseProcessIdentityChangedEvent();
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
			case IdentityType.ApplicationPoolIdentity:
				text = SPUserUtility.GetIisAppPoolVirtualAccountName(this.IisObjectName);
				break;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "Type", "Service Application Pool" },
				{ "Service", this.Name },
				{
					"CurrentIdentityType",
					Convert.ToString(this.CurrentIdentityType)
				}
			};
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ServiceAccount.Update", text, dictionary);
		}

		// Token: 0x06007B29 RID: 31529 RVA: 0x0038AC7D File Offset: 0x00388E7D
		internal void BeginProvision(SPIisWebServiceApplicationPoolProvisioningOptions options)
		{
			this.ProvisionLocal(options);
			SPIisWebServiceApplicationPoolProvisioningJobDefinition.ScheduleJobNow(this, options);
		}

		// Token: 0x06007B2A RID: 31530 RVA: 0x0038AC8D File Offset: 0x00388E8D
		internal void ProvisionLocal()
		{
			this.ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions.None);
		}

		// Token: 0x06007B2B RID: 31531 RVA: 0x0038AC98 File Offset: 0x00388E98
		internal void ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions options)
		{
			if (!base.WasCreated)
			{
				throw new InvalidOperationException("Object must be updated before it can be provisioned.");
			}
			SPIisApplicationPoolSettings spiisApplicationPoolSettings = new SPIisApplicationPoolSettings();
			spiisApplicationPoolSettings.IdleTimeout = TimeSpan.Zero;
			spiisApplicationPoolSettings.PeriodicRestartTime = TimeSpan.Zero;
			spiisApplicationPoolSettings.GrantCreateProcessPrivileges = true;
			if ((this.m_Options & SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.RecycleDaily) == SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions.RecycleDaily)
			{
				Random random = new Random();
				int num = random.Next(1, 3);
				int num2 = random.Next(0, 59);
				TimeSpan timeSpan = new TimeSpan(num, num2, 0);
				ULS.SendTraceTag(4740995U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Setting app pool to recycle daily. App pool name: {0} Time: {1}", new object[]
				{
					this.IisObjectName,
					timeSpan.ToString()
				});
				spiisApplicationPoolSettings.PeriodicRestartSchedule = new TimeSpan?(timeSpan);
			}
			if (SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly == options)
			{
				spiisApplicationPoolSettings.UpdateOnly = true;
			}
			if (null == this.m_ManagedAccount)
			{
				SPIisManager.ProvisionApplicationPool(this.IisObjectName, this.GetSecurityIdentifier(), spiisApplicationPoolSettings);
				return;
			}
			SPIisManager.ProvisionApplicationPool(this.IisObjectName, this.m_ManagedAccount, spiisApplicationPoolSettings);
		}

		// Token: 0x06007B2C RID: 31532 RVA: 0x0038AD8F File Offset: 0x00388F8F
		internal void UnprovisionLocal()
		{
		}

		// Token: 0x06007B2D RID: 31533 RVA: 0x0038AD94 File Offset: 0x00388F94
		internal void UpdateDependentApplications()
		{
			lock (SPIisWebServiceApplicationPool.s_SynchronizationLock)
			{
				SPPersistedDependencyCollection<SPIisWebServiceApplication> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPIisWebServiceApplication>(this);
				SecurityIdentifier securityIdentifier = this.GetSecurityIdentifier();
				foreach (SPIisWebServiceApplication spiisWebServiceApplication in sppersistedDependencyCollection)
				{
					try
					{
						spiisWebServiceApplication.RaiseOnProcessIdentityChangedEvent(securityIdentifier);
					}
					catch (Exception ex)
					{
						ULSEvent.eventWSS_OnProcessIdentityChangedEventFailure.Send(spiisWebServiceApplication.DisplayName, ex.Message);
						ULS.SendExceptionTag(1702311539U, ULSCat.msoulscat_WSS_Topology, ex);
					}
				}
			}
		}

		// Token: 0x06007B2E RID: 31534 RVA: 0x0038AE54 File Offset: 0x00389054
		private void RaiseProcessIdentityChangedEvent()
		{
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905498U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				this.UpdateDependentApplications();
				return;
			}
			SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition.ScheduleNowAndWait(this);
		}

		// Token: 0x04004580 RID: 17792
		private const string DefaultSystemApplicationPoolName = "SharePoint Web Services System";

		// Token: 0x04004581 RID: 17793
		private static readonly object s_SynchronizationLock = new object();

		// Token: 0x04004582 RID: 17794
		[Persisted]
		private IdentityType m_IdentityType;

		// Token: 0x04004583 RID: 17795
		[Persisted]
		private SPManagedAccount m_ManagedAccount;

		// Token: 0x04004584 RID: 17796
		[Persisted]
		private SPIisWebServiceApplicationPool.SPIisWebServiceApplicationPoolOptions m_Options;

		// Token: 0x04004585 RID: 17797
		private bool m_IdentityChanged;

		// Token: 0x02000B38 RID: 2872
		[Flags]
		internal enum SPIisWebServiceApplicationPoolOptions
		{
			// Token: 0x04004587 RID: 17799
			None = 0,
			// Token: 0x04004588 RID: 17800
			UseObjectNameAsIisObjectName = 1,
			// Token: 0x04004589 RID: 17801
			RecycleDaily = 2
		}
	}
}
