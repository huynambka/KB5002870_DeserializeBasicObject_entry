using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A78 RID: 2680
	[Guid("45AD2BF2-4E3E-46A1-B477-126944C0ACEF")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebService : SPService, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x170020B0 RID: 8368
		// (get) Token: 0x060071AA RID: 29098 RVA: 0x00349B64 File Offset: 0x00347D64
		private string[] DatabaseRoles
		{
			get
			{
				return new string[] { "SiteMap" };
			}
		}

		// Token: 0x170020B1 RID: 8369
		// (get) Token: 0x060071AB RID: 29099 RVA: 0x00349B84 File Offset: 0x00347D84
		internal bool IsPrebaked
		{
			get
			{
				bool flag = base.Farm.InitializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", string.Empty).Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase);
				this.m_IsPrebaked = base.Farm.InitializationSettings.GetValueOrDefault<bool>("IsPrebakedEnabled", false) && flag;
				return this.m_IsPrebaked;
			}
		}

		// Token: 0x170020B2 RID: 8370
		// (get) Token: 0x060071AC RID: 29100 RVA: 0x00349BDF File Offset: 0x00347DDF
		internal ISet<string> TemplatesEnabledForSiteMaster
		{
			get
			{
				if (this.m_TemplatesEnabledForSiteMaster == null)
				{
					this.m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
				}
				return this.m_TemplatesEnabledForSiteMaster;
			}
		}

		// Token: 0x170020B3 RID: 8371
		// (get) Token: 0x060071AD RID: 29101 RVA: 0x00349BFF File Offset: 0x00347DFF
		// (set) Token: 0x060071AE RID: 29102 RVA: 0x00349C07 File Offset: 0x00347E07
		internal SPSiteMasterMode SiteMasterMode
		{
			get
			{
				return this.m_SiteMasterMode;
			}
			set
			{
				this.m_SiteMasterMode = value;
			}
		}

		// Token: 0x170020B4 RID: 8372
		// (get) Token: 0x060071AF RID: 29103 RVA: 0x00349C10 File Offset: 0x00347E10
		// (set) Token: 0x060071B0 RID: 29104 RVA: 0x00349C18 File Offset: 0x00347E18
		internal uint SiteMasterValidationIntervalInHours
		{
			get
			{
				return this.m_SiteMasterValidationIntervalInHours;
			}
			set
			{
				this.m_SiteMasterValidationIntervalInHours = value;
				if (this.m_SiteMasterValidationIntervalInHours == 0U)
				{
					this.m_SiteMasterValidationIntervalInHours = 1U;
				}
			}
		}

		// Token: 0x170020B5 RID: 8373
		// (get) Token: 0x060071B1 RID: 29105 RVA: 0x00349C30 File Offset: 0x00347E30
		// (set) Token: 0x060071B2 RID: 29106 RVA: 0x00349C38 File Offset: 0x00347E38
		internal bool DefaultActivateOnSiteMasterValue
		{
			get
			{
				return this.m_DefaultActivateOnSiteMasterValue;
			}
			set
			{
				this.m_DefaultActivateOnSiteMasterValue = value;
			}
		}

		// Token: 0x170020B6 RID: 8374
		// (get) Token: 0x060071B3 RID: 29107 RVA: 0x00349C41 File Offset: 0x00347E41
		// (set) Token: 0x060071B4 RID: 29108 RVA: 0x00349C49 File Offset: 0x00347E49
		internal uint MaxTenantStoreValueLength
		{
			get
			{
				return this.m_MaxTenantStoreValueLength;
			}
			set
			{
				this.m_MaxTenantStoreValueLength = value;
			}
		}

		// Token: 0x170020B7 RID: 8375
		// (get) Token: 0x060071B5 RID: 29109 RVA: 0x00349C52 File Offset: 0x00347E52
		// (set) Token: 0x060071B6 RID: 29110 RVA: 0x00349C5A File Offset: 0x00347E5A
		internal uint MaxSiteSubscriptionSettingsValueLength
		{
			get
			{
				return this.m_MaxSiteSubscriptionSettingsValueLength;
			}
			set
			{
				this.m_MaxSiteSubscriptionSettingsValueLength = value;
			}
		}

		// Token: 0x170020B8 RID: 8376
		// (get) Token: 0x060071B7 RID: 29111 RVA: 0x00349C63 File Offset: 0x00347E63
		// (set) Token: 0x060071B8 RID: 29112 RVA: 0x00349C71 File Offset: 0x00347E71
		internal SPSiteMapDatabase SiteMapDatabase
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_SiteMapDatabase;
			}
			set
			{
				this.CheckForContentWebService();
				this.m_SiteMapDatabase = value;
			}
		}

		// Token: 0x170020B9 RID: 8377
		// (get) Token: 0x060071B9 RID: 29113 RVA: 0x00349C80 File Offset: 0x00347E80
		internal SPDatabase InternalSiteMapProviderDatabase
		{
			get
			{
				if (!(this.SiteMapDatabase == null))
				{
					return this.SiteMapDatabase;
				}
				return base.ConfigurationDatabase;
			}
		}

		// Token: 0x170020BA RID: 8378
		// (get) Token: 0x060071BA RID: 29114 RVA: 0x00349C9D File Offset: 0x00347E9D
		// (set) Token: 0x060071BB RID: 29115 RVA: 0x00349CAB File Offset: 0x00347EAB
		internal SPTimerServiceDatabase TimerServiceDatabase
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_TimerServiceDatabase;
			}
			set
			{
				this.CheckForContentWebService();
				this.m_TimerServiceDatabase = value;
			}
		}

		// Token: 0x170020BB RID: 8379
		// (get) Token: 0x060071BC RID: 29116 RVA: 0x00349CBA File Offset: 0x00347EBA
		internal SPComplianceSettings ComplianceSettings
		{
			get
			{
				this.EnsureComplianceSettings();
				return base.GetChild<SPComplianceSettings>();
			}
		}

		// Token: 0x170020BC RID: 8380
		// (get) Token: 0x060071BD RID: 29117 RVA: 0x00349CC8 File Offset: 0x00347EC8
		// (set) Token: 0x060071BE RID: 29118 RVA: 0x00349CF3 File Offset: 0x00347EF3
		internal string DefaultAuditLogTrimmingCallout
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_DefaultAuditLogTrimmingCallout))
				{
					return this.m_DefaultAuditLogTrimmingCallout;
				}
				return base.Farm.InitializationSettings.GetValue<string>("AuditLogTrimmingReportCalloutAssemblyQualifedName");
			}
			set
			{
				this.m_DefaultAuditLogTrimmingCallout = value;
			}
		}

		// Token: 0x170020BD RID: 8381
		// (get) Token: 0x060071BF RID: 29119 RVA: 0x00349CFC File Offset: 0x00347EFC
		// (set) Token: 0x060071C0 RID: 29120 RVA: 0x00349D0A File Offset: 0x00347F0A
		public bool BrowserCEIPEnabled
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_BrowserSqmEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.CheckForContentWebService();
				this.m_BrowserSqmEnabled = value;
			}
		}

		// Token: 0x170020BE RID: 8382
		// (get) Token: 0x060071C1 RID: 29121 RVA: 0x00349D3C File Offset: 0x00347F3C
		public SPDeveloperDashboardSettings DeveloperDashboardSettings
		{
			get
			{
				this.CheckForContentWebService();
				SPDeveloperDashboardSettings spdeveloperDashboardSettings = base.GetChild<SPDeveloperDashboardSettings>();
				if (spdeveloperDashboardSettings == null)
				{
					spdeveloperDashboardSettings = new SPDeveloperDashboardSettings(this);
				}
				return spdeveloperDashboardSettings;
			}
		}

		// Token: 0x170020BF RID: 8383
		// (get) Token: 0x060071C2 RID: 29122 RVA: 0x00349D67 File Offset: 0x00347F67
		// (set) Token: 0x060071C3 RID: 29123 RVA: 0x00349D84 File Offset: 0x00347F84
		public SPSiteCreationProvider SiteCreationProvider
		{
			get
			{
				this.CheckForContentWebService();
				if (this.m_SiteCreationProviderInstance == null)
				{
					this.InitializeSiteCreationProvider();
				}
				return this.m_SiteCreationProviderInstance;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SiteCreationProviderType = ((value == null) ? null : value.GetType());
				this.InitializeSiteCreationProvider();
			}
		}

		// Token: 0x170020C0 RID: 8384
		// (get) Token: 0x060071C4 RID: 29124 RVA: 0x00349DD2 File Offset: 0x00347FD2
		// (set) Token: 0x060071C5 RID: 29125 RVA: 0x00349DDA File Offset: 0x00347FDA
		public bool CollectSPRequestAllocationCallStacks
		{
			get
			{
				return this.m_CollectSPRequestAllocationCallStacks;
			}
			set
			{
				this.CheckForContentWebService();
				this.m_CollectSPRequestAllocationCallStacks = value;
			}
		}

		// Token: 0x170020C1 RID: 8385
		// (get) Token: 0x060071C6 RID: 29126 RVA: 0x00349DE9 File Offset: 0x00347FE9
		public SPContentDatabaseExtensionTypeCollection RegisteredDatabaseExtensionTypes
		{
			get
			{
				if (this.m_RegisteredDatabaseExtensionTypes == null)
				{
					this.m_RegisteredDatabaseExtensionTypes = new SPContentDatabaseExtensionTypeCollection();
				}
				return this.m_RegisteredDatabaseExtensionTypes;
			}
		}

		// Token: 0x170020C2 RID: 8386
		// (get) Token: 0x060071C7 RID: 29127 RVA: 0x00349E04 File Offset: 0x00348004
		// (set) Token: 0x060071C8 RID: 29128 RVA: 0x00349E0C File Offset: 0x0034800C
		public bool RemoteAdministratorAccessDenied
		{
			get
			{
				return this.m_RemoteAdministratorAccessDenied;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_RemoteAdministratorAccessDenied = value;
			}
		}

		// Token: 0x170020C3 RID: 8387
		// (get) Token: 0x060071C9 RID: 29129 RVA: 0x00349E3E File Offset: 0x0034803E
		// (set) Token: 0x060071CA RID: 29130 RVA: 0x00349E46 File Offset: 0x00348046
		public bool ViewStateOnServer
		{
			get
			{
				return this.m_ViewStateOnServer;
			}
			set
			{
				this.m_ViewStateOnServer = value;
			}
		}

		// Token: 0x170020C4 RID: 8388
		// (get) Token: 0x060071CB RID: 29131 RVA: 0x00349E4F File Offset: 0x0034804F
		// (set) Token: 0x060071CC RID: 29132 RVA: 0x00349E57 File Offset: 0x00348057
		public string O365CommunityUrl
		{
			get
			{
				return this.m_O365CommunityUrl;
			}
			set
			{
				this.m_O365CommunityUrl = value;
			}
		}

		// Token: 0x170020C5 RID: 8389
		// (get) Token: 0x060071CD RID: 29133 RVA: 0x00349E60 File Offset: 0x00348060
		// (set) Token: 0x060071CE RID: 29134 RVA: 0x00349E68 File Offset: 0x00348068
		public string OfficeSupportUrl
		{
			get
			{
				return this.m_OfficeSupportUrl;
			}
			set
			{
				this.m_OfficeSupportUrl = value;
			}
		}

		// Token: 0x170020C6 RID: 8390
		// (get) Token: 0x060071CF RID: 29135 RVA: 0x00349E71 File Offset: 0x00348071
		// (set) Token: 0x060071D0 RID: 29136 RVA: 0x00349E79 File Offset: 0x00348079
		public string CommunitySearchUrl
		{
			get
			{
				return this.m_CommunitySearchUrl;
			}
			set
			{
				this.m_CommunitySearchUrl = value;
			}
		}

		// Token: 0x170020C7 RID: 8391
		// (get) Token: 0x060071D1 RID: 29137 RVA: 0x00349E82 File Offset: 0x00348082
		// (set) Token: 0x060071D2 RID: 29138 RVA: 0x00349EA0 File Offset: 0x003480A0
		public SPSiteLookupProvider ExternalSiteMapProvider
		{
			get
			{
				this.CheckForContentWebService();
				if (this.m_ExternalSiteMapProviderInstance == null)
				{
					this.InitializeExternalSiteMapProvider();
				}
				return this.m_ExternalSiteMapProviderInstance;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ExternalSiteMapProviderType = ((value == null) ? null : value.GetType());
				this.InitializeExternalSiteMapProvider();
			}
		}

		// Token: 0x170020C8 RID: 8392
		// (get) Token: 0x060071D3 RID: 29139 RVA: 0x00349EEE File Offset: 0x003480EE
		// (set) Token: 0x060071D4 RID: 29140 RVA: 0x00349EFC File Offset: 0x003480FC
		public bool CacheSiteLookup
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_CacheSiteLookup;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_CacheSiteLookup = value;
			}
		}

		// Token: 0x170020C9 RID: 8393
		// (get) Token: 0x060071D5 RID: 29141 RVA: 0x00349F30 File Offset: 0x00348130
		internal SPPersistedCustomWebTemplateCollection GalleryCustomTemplates
		{
			get
			{
				if (base.Id != SPWebService.ContentService.Id)
				{
					throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
				}
				SPPersistedCustomWebTemplateCollection sppersistedCustomWebTemplateCollection = SPWebService.m_GalleryCustomTemplates;
				if (sppersistedCustomWebTemplateCollection == null)
				{
					sppersistedCustomWebTemplateCollection = new SPPersistedCustomWebTemplateCollection(this);
					SPWebService.m_GalleryCustomTemplates = sppersistedCustomWebTemplateCollection;
				}
				return sppersistedCustomWebTemplateCollection;
			}
		}

		// Token: 0x170020CA RID: 8394
		// (get) Token: 0x060071D6 RID: 29142 RVA: 0x00349F81 File Offset: 0x00348181
		public SPWellKnownAppPrincipalCollection WellKnownAppPrincipals
		{
			get
			{
				if (this.m_wellKnownAppPrincipals == null)
				{
					this.m_wellKnownAppPrincipals = new SPWellKnownAppPrincipalCollection(this);
				}
				return this.m_wellKnownAppPrincipals;
			}
		}

		// Token: 0x170020CB RID: 8395
		// (get) Token: 0x060071D7 RID: 29143 RVA: 0x00349F9D File Offset: 0x0034819D
		internal SPFileServiceKnownAppIdCollection FileServiceKnownAppIdCollection
		{
			get
			{
				if (this.m_fileServiceKnownAppIdCollection == null)
				{
					this.m_fileServiceKnownAppIdCollection = new SPFileServiceKnownAppIdCollection(this);
				}
				return this.m_fileServiceKnownAppIdCollection;
			}
		}

		// Token: 0x170020CC RID: 8396
		// (get) Token: 0x060071D8 RID: 29144 RVA: 0x00349FBC File Offset: 0x003481BC
		internal List<SPFileServiceKnownAppId> FileWopiKnownAppIds
		{
			get
			{
				List<SPFileServiceKnownAppId> list = new List<SPFileServiceKnownAppId>();
				foreach (SPFileServiceKnownAppId spfileServiceKnownAppId in this.FileServiceKnownAppIdCollection)
				{
					string appScope = spfileServiceKnownAppId.AppScope;
					if (appScope.Equals("wopi", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(appScope))
					{
						list.Add(spfileServiceKnownAppId);
					}
				}
				return list;
			}
		}

		// Token: 0x170020CD RID: 8397
		// (get) Token: 0x060071D9 RID: 29145 RVA: 0x0034A030 File Offset: 0x00348230
		internal List<SPFileServiceKnownAppId> FileStreamsKnownAppIds
		{
			get
			{
				List<SPFileServiceKnownAppId> list = new List<SPFileServiceKnownAppId>();
				foreach (SPFileServiceKnownAppId spfileServiceKnownAppId in this.FileServiceKnownAppIdCollection)
				{
					string appScope = spfileServiceKnownAppId.AppScope;
					if (appScope.Equals("fileStreams", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(spfileServiceKnownAppId);
					}
				}
				return list;
			}
		}

		// Token: 0x060071DA RID: 29146 RVA: 0x0034A09C File Offset: 0x0034829C
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			this.EnsureExternalApplicationSettings();
			this.CreateSiteMapDatabase();
			this.LoadDefaultDatabaseExtensionTypes();
			this.InitializeMembershipUserKeyType();
			this.ConfigureGridSiteCreationProvider();
			this.EnableGridSiteCollectionSchemeBehavior();
			if (base.Farm.InitializationSettings.ContainsKey("BrowserCEIPEnabled"))
			{
				this.m_BrowserSqmEnabled = base.Farm.InitializationSettings.GetValue<bool>("BrowserCEIPEnabled");
			}
			this.ConfigureContentDeliveryNetwork();
			if (this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(5283840U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPWebService {0}", new object[] { this.Name }));
				if (base.Farm.InitializationSettings.ContainsKey("SetScopeEveryoneToSiteCollectionOnly"))
				{
					this.m_ScopeEveryoneToSiteCollectionOnly = base.Farm.InitializationSettings.GetValue<bool>("SetScopeEveryoneToSiteCollectionOnly");
					ULS.SendTraceTag(5283841U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "m_ScopeEveryoneToSiteCollectionOnly {0}", new object[] { this.m_ScopeEveryoneToSiteCollectionOnly }));
				}
			}
			this.AntivirusSettings.InitializeSettingsFromFarm(base.Farm);
			this.RegisteredDatabaseExtensionTypes.EnsureAdded(typeof(SPGlobalExtension));
		}

		// Token: 0x060071DB RID: 29147 RVA: 0x0034A1E0 File Offset: 0x003483E0
		internal void ConfigureContentDeliveryNetwork()
		{
			if (this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				string value = base.Farm.InitializationSettings.GetValue<string>("ExternalService_SharePointContentDeliveryNetworkUri");
				if (!string.IsNullOrWhiteSpace(value))
				{
					string text;
					if (value.IndexOf("static", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						text = "bld";
					}
					else
					{
						text = base.Farm.InitializationSettings.GetValue<string>("GridFarmId");
						if (!SPKillSwitch.IsActivated(SPWebService.s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
						{
							StackTrace stackTrace = new StackTrace(true);
							ULS.SendTraceTag(18675168U, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Unexpected, "ExternalService_SharePointContentDeliveryNetworkUri should use static CDN instead. Actual value=[{0}], farmId=[{1}], stackTrace=[{2}].", new object[]
							{
								value,
								text,
								(stackTrace == null) ? "null" : stackTrace.ToString()
							});
						}
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						this.CdnPrefix = value + "/" + text;
						this.EnableCdn = true;
					}
				}
			}
		}

		// Token: 0x060071DC RID: 29148 RVA: 0x0034A2CC File Offset: 0x003484CC
		private void InitializeMembershipUserKeyType()
		{
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (SPGlobal.GetIsSPO(true))
			{
				this.MembershipUserKeyType = initializationSettings.GetValueOrDefault<SPMembershipUserKeyType>("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.ProviderUserKey);
				ULS.SendTraceTag(8726240U, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Medium, "Setting MembershipUserKeyType for SPO. Value: '{0}'.", new object[] { this.MembershipUserKeyType });
				return;
			}
			this.MembershipUserKeyType = initializationSettings.GetValueOrDefault<SPMembershipUserKeyType>("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.UserName);
			ULS.SendTraceTag(8726241U, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Medium, "Setting MembershipUserKeyType for SharePoint. Value: '{0}'.", new object[] { this.MembershipUserKeyType });
		}

		// Token: 0x060071DD RID: 29149 RVA: 0x0034A36C File Offset: 0x0034856C
		protected override void OnPostCreate()
		{
			base.OnPostCreate();
			SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(this);
			spalertTemplateCollection.EnsureDefaultAlertTemplates();
			if (base.Farm.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				this.CreateWellKnownAppPrincipals();
			}
		}

		// Token: 0x060071DE RID: 29150 RVA: 0x0034A3AC File Offset: 0x003485AC
		internal void CreateSiteMapDatabase()
		{
			if (!this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(4469765U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Skipping sitemap db creation for the {0} SPWebService.", new object[] { this.Name }));
				return;
			}
			SPFarm spfarm = (SPFarm)base.Parent;
			SqlConnectionStringBuilder siteMapDatabaseConnectionString = this.m_SiteMapDatabaseConnectionString;
			if (siteMapDatabaseConnectionString == null)
			{
				ULS.SendTraceTag(4469766U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SiteMap db connection string not set for the {0} SPWebService.  Skipping creation.", new object[] { this.Name }));
				return;
			}
			SPSiteMapDatabase spsiteMapDatabase = null;
			try
			{
				ULS.SendTraceTag(4469767U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating dedicated sitemap db {0} for site lookup service.", new object[] { siteMapDatabaseConnectionString.InitialCatalog }));
				spsiteMapDatabase = new SPSiteMapDatabaseFactory(this.DatabaseRoles, siteMapDatabaseConnectionString.UserID, siteMapDatabaseConnectionString.Password)
				{
					databaseParameters = siteMapDatabaseConnectionString
				}.Create(this.IsPrebaked);
				this.SiteMapDatabase = spsiteMapDatabase;
				spfarm.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(spsiteMapDatabase);
				ULS.SendTraceTag(4469769U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Sitemap db {0} of Id {1} for site lookup service is provisioned.", new object[] { spsiteMapDatabase.Name, spsiteMapDatabase.Id }));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4469770U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Sitemap db provisioning failed with the following exception thrown: {0}", new object[] { ex.ToString() }));
				if (spsiteMapDatabase != null)
				{
					spsiteMapDatabase.Delete();
				}
				throw;
			}
		}

		// Token: 0x060071DF RID: 29151 RVA: 0x0034A564 File Offset: 0x00348764
		internal void CreateTimerServiceDatabase()
		{
			if (!this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(25002904U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Skipping timerservice db creation for the {0} SPWebService.", new object[] { this.Name }));
				return;
			}
			SPFarm spfarm = (SPFarm)base.Parent;
			SqlConnectionStringBuilder timerServiceDatabaseConnectionString = this.m_TimerServiceDatabaseConnectionString;
			if (timerServiceDatabaseConnectionString == null)
			{
				ULS.SendTraceTag(25002905U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "TimerService db connection string not set for the {0} SPWebService.  Skipping creation.", new object[] { this.Name }));
				return;
			}
			SPTimerServiceDatabase sptimerServiceDatabase = null;
			try
			{
				ULS.SendTraceTag(25002906U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating dedicated timerservice db {0}", new object[] { timerServiceDatabaseConnectionString.InitialCatalog }));
				sptimerServiceDatabase = new SPTimerServiceDatabaseFactory(SPTimerServiceDatabase.DatabaseRoles, timerServiceDatabaseConnectionString.UserID, timerServiceDatabaseConnectionString.Password)
				{
					databaseParameters = timerServiceDatabaseConnectionString
				}.Create();
				this.TimerServiceDatabase = sptimerServiceDatabase;
				ULS.SendTraceTag(25002907U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "TimerService db {0} of Id {1} is provisioned.", new object[] { sptimerServiceDatabase.Name, sptimerServiceDatabase.Id }));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25002908U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "TimerService db provisioning failed with the following exception thrown: {0}", new object[] { ex.ToString() }));
				if (sptimerServiceDatabase != null)
				{
					sptimerServiceDatabase.Delete();
				}
				throw;
			}
		}

		// Token: 0x060071E0 RID: 29152 RVA: 0x0034A704 File Offset: 0x00348904
		internal void LoadDefaultDatabaseExtensionTypes()
		{
			if (!this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				return;
			}
			this.RegisteredDatabaseExtensionTypes.LoadDefault(base.Farm);
		}

		// Token: 0x060071E1 RID: 29153 RVA: 0x0034A72C File Offset: 0x0034892C
		internal void ConfigureGridSiteCreationProvider()
		{
			if (base.Farm.InitializationSettings.IsEnabled)
			{
				string value = base.Farm.InitializationSettings.GetValue<string>("GridSiteCreationProviderType");
				if (!string.IsNullOrWhiteSpace(value))
				{
					try
					{
						Type type = Type.GetType(value);
						if (type != null)
						{
							this.m_SiteCreationProviderType = type;
							ULS.SendTraceTag(4842369U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set SiteCreationProvider with provider type: {0}", new object[] { value }));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4842370U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Set SiteCreationProvider failed with the following exception thrown: {0}", new object[] { ex.ToString() }));
					}
				}
			}
		}

		// Token: 0x060071E2 RID: 29154 RVA: 0x0034A7F8 File Offset: 0x003489F8
		internal void EnableGridSiteCollectionSchemeBehavior()
		{
			if (base.Farm.InitializationSettings.IsEnabled && base.Farm.InitializationSettings.ContainsKey("EnableGridSiteCollectionSchemeBehavior"))
			{
				try
				{
					bool value = base.Farm.InitializationSettings.GetValue<bool>("EnableGridSiteCollectionSchemeBehavior");
					if (value)
					{
						this.m_RequestRoutingMode = SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl;
						ULS.SendTraceTag(4842371U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set ContentService.RequestRoutingMode to HostHeaderSiteBasedMultiUrl.", new object[0]));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4842372U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Set ContentService.RequestRoutingMode failed with the following exception thrown: {0}", new object[] { ex.ToString() }));
				}
			}
		}

		// Token: 0x170020CE RID: 8398
		// (get) Token: 0x060071E3 RID: 29155 RVA: 0x0034A8C0 File Offset: 0x00348AC0
		public SPApplicationPoolCollection ApplicationPools
		{
			get
			{
				SPApplicationPoolCollection spapplicationPoolCollection = this.m_ApplicationPools;
				if (spapplicationPoolCollection == null)
				{
					spapplicationPoolCollection = new SPApplicationPoolCollection(this);
					this.m_ApplicationPools = spapplicationPoolCollection;
				}
				return spapplicationPoolCollection;
			}
		}

		// Token: 0x170020CF RID: 8399
		// (get) Token: 0x060071E4 RID: 29156 RVA: 0x0034A8E8 File Offset: 0x00348AE8
		public SPWebApplicationCollection WebApplications
		{
			get
			{
				SPWebApplicationCollection spwebApplicationCollection = this.m_Applications;
				if (spwebApplicationCollection == null)
				{
					spwebApplicationCollection = new SPWebApplicationCollection(this);
					this.m_Applications = spwebApplicationCollection;
				}
				return spwebApplicationCollection;
			}
		}

		// Token: 0x170020D0 RID: 8400
		// (get) Token: 0x060071E5 RID: 29157 RVA: 0x0034A910 File Offset: 0x00348B10
		public static SPWebService ContentService
		{
			get
			{
				SPWebService spwebService;
				try
				{
					if (SPFarm.Local == null)
					{
						spwebService = null;
					}
					else
					{
						spwebService = SPFarm.Local.Services.GetValue<SPWebService>();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667918901U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An error occured while initializing SPWebService.ContentService. {0}", new object[] { ex.ToString() });
					spwebService = null;
				}
				return spwebService;
			}
		}

		// Token: 0x170020D1 RID: 8401
		// (get) Token: 0x060071E6 RID: 29158 RVA: 0x0034A980 File Offset: 0x00348B80
		public static SPWebService AdministrationService
		{
			get
			{
				SPWebService spwebService;
				try
				{
					if (SPFarm.Local == null)
					{
						spwebService = null;
					}
					else
					{
						spwebService = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1667918902U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An error occured while initializing SPWebService.AdministrationService. {0}", new object[] { ex.ToString() });
					spwebService = null;
				}
				return spwebService;
			}
		}

		// Token: 0x170020D2 RID: 8402
		// (get) Token: 0x060071E7 RID: 29159 RVA: 0x0034A9F4 File Offset: 0x00348BF4
		public SPExternalApplicationSettings ExternalApplicationSettings
		{
			get
			{
				return this.m_ExternalApplicationSettings;
			}
		}

		// Token: 0x170020D3 RID: 8403
		// (get) Token: 0x060071E8 RID: 29160 RVA: 0x0034A9FC File Offset: 0x00348BFC
		// (set) Token: 0x060071E9 RID: 29161 RVA: 0x0034AA04 File Offset: 0x00348C04
		public bool SiteRedirectionEnabled
		{
			get
			{
				return this.m_SiteRedirectionEnabled;
			}
			set
			{
				this.m_SiteRedirectionEnabled = value;
			}
		}

		// Token: 0x170020D4 RID: 8404
		// (get) Token: 0x060071EA RID: 29162 RVA: 0x0034AA0D File Offset: 0x00348C0D
		// (set) Token: 0x060071EB RID: 29163 RVA: 0x0034AA15 File Offset: 0x00348C15
		public int WebUpgradeBatchSize
		{
			get
			{
				return this.m_WebUpgradeBatchSize;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_WebUpgradeBatchSize = value;
			}
		}

		// Token: 0x170020D5 RID: 8405
		// (get) Token: 0x060071EC RID: 29164 RVA: 0x0034AA28 File Offset: 0x00348C28
		// (set) Token: 0x060071ED RID: 29165 RVA: 0x0034AA30 File Offset: 0x00348C30
		public bool OnlineHelpEnabled
		{
			get
			{
				return this.m_OnlineHelpEnabled;
			}
			set
			{
				this.m_OnlineHelpEnabled = value;
			}
		}

		// Token: 0x170020D6 RID: 8406
		// (get) Token: 0x060071EE RID: 29166 RVA: 0x0034AA3C File Offset: 0x00348C3C
		// (set) Token: 0x060071EF RID: 29167 RVA: 0x0034AA7A File Offset: 0x00348C7A
		public bool CreateActiveDirectoryAccounts
		{
			get
			{
				SPWebService value = base.Farm.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
				return !(value.Id == base.Id) && this.m_CreateActiveDirectoryAccounts;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_CreateActiveDirectoryAccounts = value;
			}
		}

		// Token: 0x170020D7 RID: 8407
		// (get) Token: 0x060071F0 RID: 29168 RVA: 0x0034AAA6 File Offset: 0x00348CA6
		// (set) Token: 0x060071F1 RID: 29169 RVA: 0x0034AAAE File Offset: 0x00348CAE
		public string ActiveDirectoryDomain
		{
			get
			{
				return this.m_ActiveDirectoryDomain;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ActiveDirectoryDomain = value;
			}
		}

		// Token: 0x170020D8 RID: 8408
		// (get) Token: 0x060071F2 RID: 29170 RVA: 0x0034AADA File Offset: 0x00348CDA
		// (set) Token: 0x060071F3 RID: 29171 RVA: 0x0034AAE2 File Offset: 0x00348CE2
		public string ActiveDirectoryOrganizationalUnit
		{
			get
			{
				return this.m_ActiveDirectoryOrganizationalUnit;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ActiveDirectoryOrganizationalUnit = value;
			}
		}

		// Token: 0x170020D9 RID: 8409
		// (get) Token: 0x060071F4 RID: 29172 RVA: 0x0034AB0E File Offset: 0x00348D0E
		// (set) Token: 0x060071F5 RID: 29173 RVA: 0x0034AB16 File Offset: 0x00348D16
		public SPDatabaseServiceInstance DefaultDatabaseInstance
		{
			get
			{
				return this.m_DefaultDatabaseInstance;
			}
			set
			{
				this.m_DefaultDatabaseInstance = value;
			}
		}

		// Token: 0x170020DA RID: 8410
		// (get) Token: 0x060071F6 RID: 29174 RVA: 0x0034AB1F File Offset: 0x00348D1F
		// (set) Token: 0x060071F7 RID: 29175 RVA: 0x0034AB27 File Offset: 0x00348D27
		public string DefaultDatabaseUsername
		{
			get
			{
				return this.m_DefaultDatabaseUsername;
			}
			set
			{
				this.m_DefaultDatabaseUsername = value;
			}
		}

		// Token: 0x170020DB RID: 8411
		// (get) Token: 0x060071F8 RID: 29176 RVA: 0x0034AB30 File Offset: 0x00348D30
		// (set) Token: 0x060071F9 RID: 29177 RVA: 0x0034AB38 File Offset: 0x00348D38
		public string DefaultDatabasePassword
		{
			get
			{
				return this.m_DefaultDatabasePassword;
			}
			set
			{
				this.m_DefaultDatabasePassword = value;
			}
		}

		// Token: 0x170020DC RID: 8412
		// (get) Token: 0x060071FA RID: 29178 RVA: 0x0034AB41 File Offset: 0x00348D41
		public SPAntivirusSettings AntivirusSettings
		{
			get
			{
				return this.m_AntivirusSettings;
			}
		}

		// Token: 0x170020DD RID: 8413
		// (get) Token: 0x060071FB RID: 29179 RVA: 0x0034AB49 File Offset: 0x00348D49
		public SPHtmlTransformSettings HtmlTransformSettings
		{
			get
			{
				return this.m_HtmlTransformSettings;
			}
		}

		// Token: 0x170020DE RID: 8414
		// (get) Token: 0x060071FC RID: 29180 RVA: 0x0034AB51 File Offset: 0x00348D51
		public SPIrmSettings IrmSettings
		{
			get
			{
				return this.m_IrmSettings;
			}
		}

		// Token: 0x170020DF RID: 8415
		// (get) Token: 0x060071FD RID: 29181 RVA: 0x0034AB59 File Offset: 0x00348D59
		public SPPrefixCollection HostHeaderPrefixes
		{
			get
			{
				if (this.m_HostHeaderPrefixes == null)
				{
					ULS.SendTraceTag(1647522168U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Host header prefix collection is null.  Creating a new prefix collection.");
					this.m_HostHeaderPrefixes = new SPPrefixCollection(this);
				}
				return this.m_HostHeaderPrefixes;
			}
		}

		// Token: 0x170020E0 RID: 8416
		// (get) Token: 0x060071FE RID: 29182 RVA: 0x0034AB8B File Offset: 0x00348D8B
		// (set) Token: 0x060071FF RID: 29183 RVA: 0x0034AB8E File Offset: 0x00348D8E
		[Obsolete("This property is obsolete.")]
		public SPFileOperationSetting FileOperationSettings
		{
			get
			{
				return SPFileOperationSetting.AlwaysDirectToShredded;
			}
			set
			{
				if (value != SPFileOperationSetting.AlwaysDirectToShredded)
				{
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x170020E1 RID: 8417
		// (get) Token: 0x06007200 RID: 29184 RVA: 0x0034AB9A File Offset: 0x00348D9A
		// (set) Token: 0x06007201 RID: 29185 RVA: 0x0034ABA2 File Offset: 0x00348DA2
		public int MaximumFileFillersPerOperation
		{
			get
			{
				return this.m_maxFileFillers;
			}
			set
			{
				this.m_maxFileFillers = value;
			}
		}

		// Token: 0x170020E2 RID: 8418
		// (get) Token: 0x06007202 RID: 29186 RVA: 0x0034ABAB File Offset: 0x00348DAB
		// (set) Token: 0x06007203 RID: 29187 RVA: 0x0034ABB3 File Offset: 0x00348DB3
		internal int DraintoAbsTimeoutms
		{
			get
			{
				return this.m_DraintoAbsTimeoutms;
			}
			set
			{
				this.m_DraintoAbsTimeoutms = value;
			}
		}

		// Token: 0x170020E3 RID: 8419
		// (get) Token: 0x06007204 RID: 29188 RVA: 0x0034ABBC File Offset: 0x00348DBC
		// (set) Token: 0x06007205 RID: 29189 RVA: 0x0034ABC4 File Offset: 0x00348DC4
		public int LargeFileChunkSize
		{
			get
			{
				return this.m_LargeFileChunkSize;
			}
			set
			{
				this.m_LargeFileChunkSize = value;
			}
		}

		// Token: 0x170020E4 RID: 8420
		// (get) Token: 0x06007206 RID: 29190 RVA: 0x0034ABCD File Offset: 0x00348DCD
		// (set) Token: 0x06007207 RID: 29191 RVA: 0x0034ABD5 File Offset: 0x00348DD5
		public int FileReadChunkSize
		{
			get
			{
				return this.m_FileReadChunkSize;
			}
			set
			{
				if (value <= 0)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
				}
				this.m_FileReadChunkSize = value;
			}
		}

		// Token: 0x170020E5 RID: 8421
		// (get) Token: 0x06007208 RID: 29192 RVA: 0x0034ABED File Offset: 0x00348DED
		// (set) Token: 0x06007209 RID: 29193 RVA: 0x0034ABF5 File Offset: 0x00348DF5
		public int FileWriteChunkSize
		{
			get
			{
				return this.m_FileWriteChunkSize;
			}
			set
			{
				if (value <= 0)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
				}
				this.m_FileWriteChunkSize = value;
			}
		}

		// Token: 0x170020E6 RID: 8422
		// (get) Token: 0x0600720A RID: 29194 RVA: 0x0034AC0D File Offset: 0x00348E0D
		// (set) Token: 0x0600720B RID: 29195 RVA: 0x0034AC15 File Offset: 0x00348E15
		public long FeatureCacheHighWaterMark
		{
			get
			{
				return this.m_FeatureCacheHighWaterMark;
			}
			set
			{
				this.m_FeatureCacheHighWaterMark = value;
			}
		}

		// Token: 0x170020E7 RID: 8423
		// (get) Token: 0x0600720C RID: 29196 RVA: 0x0034AC1E File Offset: 0x00348E1E
		// (set) Token: 0x0600720D RID: 29197 RVA: 0x0034AC26 File Offset: 0x00348E26
		public long FeatureCacheLowWaterMark
		{
			get
			{
				return this.m_FeatureCacheLowWaterMark;
			}
			set
			{
				this.m_FeatureCacheLowWaterMark = value;
			}
		}

		// Token: 0x170020E8 RID: 8424
		// (get) Token: 0x0600720E RID: 29198 RVA: 0x0034AC2F File Offset: 0x00348E2F
		// (set) Token: 0x0600720F RID: 29199 RVA: 0x0034AC37 File Offset: 0x00348E37
		public int FeatureCacheTrimInterval
		{
			get
			{
				return this.m_FeatureCacheTrimInterval;
			}
			set
			{
				this.m_FeatureCacheTrimInterval = value;
			}
		}

		// Token: 0x170020E9 RID: 8425
		// (get) Token: 0x06007210 RID: 29200 RVA: 0x0034AC40 File Offset: 0x00348E40
		// (set) Token: 0x06007211 RID: 29201 RVA: 0x0034AC48 File Offset: 0x00348E48
		public int MaxTemplateDocumentSize
		{
			get
			{
				return this.m_MaxTemplateDocumentSize;
			}
			set
			{
				if (value <= 0 || value > this.m_MaxMaxTemplateDocumentSize)
				{
					string @string = SPResource.GetString("InvalidMaxTemplateDocumentSize", new object[] { this.m_MaxMaxTemplateDocumentSize });
					throw new ArgumentException(@string);
				}
				this.m_MaxTemplateDocumentSize = value;
			}
		}

		// Token: 0x170020EA RID: 8426
		// (get) Token: 0x06007212 RID: 29202 RVA: 0x0034AC94 File Offset: 0x00348E94
		[Obsolete("Deprecated method. Do not use except for upgrade scenarios.", false)]
		public SPUsageSettings UsageSettings
		{
			get
			{
				return base.GetChild<SPUsageSettings>();
			}
		}

		// Token: 0x170020EB RID: 8427
		// (get) Token: 0x06007213 RID: 29203 RVA: 0x0034ACA9 File Offset: 0x00348EA9
		// (set) Token: 0x06007214 RID: 29204 RVA: 0x0034ACB1 File Offset: 0x00348EB1
		public bool ShowUserNameOnAccessDenied
		{
			get
			{
				return this.m_ShowUserNameOnAccessDenied;
			}
			set
			{
				this.m_ShowUserNameOnAccessDenied = value;
			}
		}

		// Token: 0x170020EC RID: 8428
		// (get) Token: 0x06007215 RID: 29205 RVA: 0x0034ACBA File Offset: 0x00348EBA
		// (set) Token: 0x06007216 RID: 29206 RVA: 0x0034ACC9 File Offset: 0x00348EC9
		public TimeSpan TokenTimeout
		{
			get
			{
				return new TimeSpan(0, this.m_TokenTimeoutMinutes, 0);
			}
			set
			{
				this.m_TokenTimeoutMinutes = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x170020ED RID: 8429
		// (get) Token: 0x06007217 RID: 29207 RVA: 0x0034ACDD File Offset: 0x00348EDD
		// (set) Token: 0x06007218 RID: 29208 RVA: 0x0034ACEC File Offset: 0x00348EEC
		public TimeSpan DynamicClaimCacheTimeout
		{
			get
			{
				return new TimeSpan(0, this.m_DynamicClaimCacheTimeoutMinutes, 0);
			}
			set
			{
				this.m_DynamicClaimCacheTimeoutMinutes = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x170020EE RID: 8430
		// (get) Token: 0x06007219 RID: 29209 RVA: 0x0034AD00 File Offset: 0x00348F00
		// (set) Token: 0x0600721A RID: 29210 RVA: 0x0034AD08 File Offset: 0x00348F08
		public bool ScopeEveryoneToSiteCollectionOnly
		{
			get
			{
				return this.m_ScopeEveryoneToSiteCollectionOnly;
			}
			set
			{
				this.m_ScopeEveryoneToSiteCollectionOnly = value;
			}
		}

		// Token: 0x170020EF RID: 8431
		// (get) Token: 0x0600721B RID: 29211 RVA: 0x0034AD11 File Offset: 0x00348F11
		public SPFeatureCollection Features
		{
			get
			{
				if (string.Compare(this.Name, SPConstants.DefaultLocalObjectName, true, CultureInfo.InvariantCulture) == 0)
				{
					return new SPFeatureCollection(this);
				}
				return new SPFeatureCollection(SPWebService.ContentService);
			}
		}

		// Token: 0x0600721C RID: 29212 RVA: 0x0034AD3C File Offset: 0x00348F3C
		private static SPFeatureScope GetFeatureScope(Guid featureId)
		{
			SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId];
			if (null == spfeatureDefinition)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", new object[] { featureId.ToString() }));
			}
			return spfeatureDefinition.Scope;
		}

		// Token: 0x0600721D RID: 29213 RVA: 0x0034AD94 File Offset: 0x00348F94
		public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, SPFarm.Local);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x0600721E RID: 29214 RVA: 0x0034ADC4 File Offset: 0x00348FC4
		public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId, Version featureVersion)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, SPFarm.Local);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x0600721F RID: 29215 RVA: 0x0034ADF4 File Offset: 0x00348FF4
		public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId, bool needsUpgrade)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, SPFarm.Local);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06007220 RID: 29216 RVA: 0x0034AE24 File Offset: 0x00349024
		public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(SPFeatureScope scope, bool needsUpgrade)
		{
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, SPFarm.Local);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06007221 RID: 29217 RVA: 0x0034AE4C File Offset: 0x0034904C
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06007222 RID: 29218 RVA: 0x0034AE78 File Offset: 0x00349078
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06007223 RID: 29219 RVA: 0x0034AEA4 File Offset: 0x003490A4
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
		{
			SPFeatureScope featureScope = SPWebService.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06007224 RID: 29220 RVA: 0x0034AED0 File Offset: 0x003490D0
		public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
		{
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x170020F0 RID: 8432
		// (get) Token: 0x06007225 RID: 29221 RVA: 0x0034AEF4 File Offset: 0x003490F4
		public Dictionary<string, SPDocumentParser> PluggableParsers
		{
			get
			{
				return this.m_DocumentParsers;
			}
		}

		// Token: 0x170020F1 RID: 8433
		// (get) Token: 0x06007226 RID: 29222 RVA: 0x0034AEFC File Offset: 0x003490FC
		internal IDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider> AlternateStreamProviders
		{
			get
			{
				if (this.m_AlternateStreamProviders == null)
				{
					this.m_AlternateStreamProviders = SPWebService.InitializeAlternateStreamProviders();
				}
				return this.m_AlternateStreamProviders;
			}
		}

		// Token: 0x170020F2 RID: 8434
		// (get) Token: 0x06007227 RID: 29223 RVA: 0x0034AF17 File Offset: 0x00349117
		// (set) Token: 0x06007228 RID: 29224 RVA: 0x0034AF1F File Offset: 0x0034911F
		internal ISPLabelProvider LabelProvider
		{
			get
			{
				return this.m_LabelProvider;
			}
			set
			{
				this.m_LabelProvider = value;
			}
		}

		// Token: 0x06007229 RID: 29225 RVA: 0x0034AF28 File Offset: 0x00349128
		private static SPWebService.SPFileAlternateStreamProviderDict InitializeAlternateStreamProviders()
		{
			return new SPWebService.SPFileAlternateStreamProviderDict();
		}

		// Token: 0x170020F3 RID: 8435
		// (get) Token: 0x0600722A RID: 29226 RVA: 0x0034AF2F File Offset: 0x0034912F
		public SPQuotaTemplateCollection QuotaTemplates
		{
			get
			{
				this.m_QuotaTemplates.SetService(this);
				return this.m_QuotaTemplates;
			}
		}

		// Token: 0x170020F4 RID: 8436
		// (get) Token: 0x0600722B RID: 29227 RVA: 0x0034AF43 File Offset: 0x00349143
		public Collection<SPWebConfigModification> WebConfigModifications
		{
			get
			{
				return this.m_WebConfigModifications;
			}
		}

		// Token: 0x170020F5 RID: 8437
		// (get) Token: 0x0600722C RID: 29228 RVA: 0x0034AF4B File Offset: 0x0034914B
		// (set) Token: 0x0600722D RID: 29229 RVA: 0x0034AF53 File Offset: 0x00349153
		public string DiscoPage
		{
			get
			{
				return this.m_DiscoPage;
			}
			set
			{
				this.m_DiscoPage = value;
			}
		}

		// Token: 0x170020F6 RID: 8438
		// (get) Token: 0x0600722E RID: 29230 RVA: 0x0034AF5C File Offset: 0x0034915C
		public override string TypeName
		{
			get
			{
				if (this.Name == SPConstants.AdminObjectName)
				{
					return SPResource.GetString("CentralAdministrationDisplayName", new object[0]);
				}
				return SPResource.GetString("WssServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x170020F7 RID: 8439
		// (get) Token: 0x0600722F RID: 29231 RVA: 0x0034AF91 File Offset: 0x00349191
		public override string Description
		{
			get
			{
				if (!(this.Name == SPConstants.AdminObjectName))
				{
					return SPResource.GetString("WebApplicationServiceDescription", new object[0]);
				}
				return SPResource.GetString("CentralAdministrationServiceDescription", new object[0]);
			}
		}

		// Token: 0x170020F8 RID: 8440
		// (get) Token: 0x06007230 RID: 29232 RVA: 0x0034AFC6 File Offset: 0x003491C6
		public override bool AutoProvision
		{
			get
			{
				return !(this.Name == SPConstants.AdminObjectName) && base.AutoProvision;
			}
		}

		// Token: 0x170020F9 RID: 8441
		// (get) Token: 0x06007231 RID: 29233 RVA: 0x0034AFE2 File Offset: 0x003491E2
		public override bool Required
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170020FA RID: 8442
		// (get) Token: 0x06007232 RID: 29234 RVA: 0x0034AFE5 File Offset: 0x003491E5
		// (set) Token: 0x06007233 RID: 29235 RVA: 0x0034AFED File Offset: 0x003491ED
		public string AlternateContentEditorScript
		{
			get
			{
				return this.m_AlternateContentEditorScript;
			}
			set
			{
				this.m_AlternateContentEditorScript = value;
			}
		}

		// Token: 0x170020FB RID: 8443
		// (get) Token: 0x06007234 RID: 29236 RVA: 0x0034AFF8 File Offset: 0x003491F8
		internal static bool IsContentWebServiceRunning
		{
			get
			{
				SPWebService contentService = SPWebService.ContentService;
				if (contentService != null)
				{
					foreach (SPServiceInstance spserviceInstance in contentService.Instances)
					{
						if (spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online)
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x170020FC RID: 8444
		// (get) Token: 0x06007235 RID: 29237 RVA: 0x0034B068 File Offset: 0x00349268
		// (set) Token: 0x06007236 RID: 29238 RVA: 0x0034B070 File Offset: 0x00349270
		public int WorkflowCPUThrottle
		{
			get
			{
				return this.m_WorkflowCPUThrottle;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowCPUThrottle", new object[0]));
				}
				this.m_WorkflowCPUThrottle = value;
			}
		}

		// Token: 0x170020FD RID: 8445
		// (get) Token: 0x06007237 RID: 29239 RVA: 0x0034B098 File Offset: 0x00349298
		// (set) Token: 0x06007238 RID: 29240 RVA: 0x0034B0A0 File Offset: 0x003492A0
		public int WorkflowTimerJobCPUThrottle
		{
			get
			{
				return this.m_WorkflowTimerJobCPUThrottle;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowCPUThrottle", new object[0]));
				}
				this.m_WorkflowTimerJobCPUThrottle = value;
			}
		}

		// Token: 0x170020FE RID: 8446
		// (get) Token: 0x06007239 RID: 29241 RVA: 0x0034B0C8 File Offset: 0x003492C8
		// (set) Token: 0x0600723A RID: 29242 RVA: 0x0034B0D0 File Offset: 0x003492D0
		public int WorkflowEventDeliveryBatchSize
		{
			get
			{
				return this.m_WorkflowEventDeliveryBatchSize;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize", new object[0]));
				}
				if (this.m_WorkflowEventDeliveryBatchSize == value)
				{
					return;
				}
				this.m_WorkflowEventDeliveryBatchSize = value;
				foreach (SPServer spserver in base.Farm.Servers)
				{
					SPWorkflowTimerServiceInstance value2 = spserver.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);
					if (value2 != null && value2.BatchSize != this.m_WorkflowEventDeliveryBatchSize)
					{
						value2.BatchSize = this.m_WorkflowEventDeliveryBatchSize;
						value2.Update();
					}
				}
			}
		}

		// Token: 0x170020FF RID: 8447
		// (get) Token: 0x0600723B RID: 29243 RVA: 0x0034B180 File Offset: 0x00349380
		// (set) Token: 0x0600723C RID: 29244 RVA: 0x0034B188 File Offset: 0x00349388
		public int WorkflowEventDeliveryThrottle
		{
			get
			{
				return this.m_WorkflowEventDeliveryThrottle;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle", new object[0]));
				}
				this.m_WorkflowEventDeliveryThrottle = value;
			}
		}

		// Token: 0x17002100 RID: 8448
		// (get) Token: 0x0600723D RID: 29245 RVA: 0x0034B1AB File Offset: 0x003493AB
		// (set) Token: 0x0600723E RID: 29246 RVA: 0x0034B1B3 File Offset: 0x003493B3
		internal bool DFWPAutoRefreshEnabled
		{
			get
			{
				return this.m_DFWPAutoRefreshEnabled;
			}
			set
			{
				this.m_DFWPAutoRefreshEnabled = value;
			}
		}

		// Token: 0x17002101 RID: 8449
		// (get) Token: 0x0600723F RID: 29247 RVA: 0x0034B1BC File Offset: 0x003493BC
		// (set) Token: 0x06007240 RID: 29248 RVA: 0x0034B1CC File Offset: 0x003493CC
		public TimeSpan WorkflowTimeoutMinutes
		{
			get
			{
				return TimeSpan.FromMinutes((double)this.m_WorkflowTimeoutMinutes);
			}
			set
			{
				int num = (int)value.TotalMinutes;
				if (num < 1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowTimeoutMinutes", new object[0]));
				}
				this.m_WorkflowTimeoutMinutes = num;
			}
		}

		// Token: 0x17002102 RID: 8450
		// (get) Token: 0x06007241 RID: 29249 RVA: 0x0034B203 File Offset: 0x00349403
		// (set) Token: 0x06007242 RID: 29250 RVA: 0x0034B20B File Offset: 0x0034940B
		public int WorkItemEventDeliveryBatchSize
		{
			get
			{
				return this.m_WorkItemEventDeliveryBatchSize;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize", new object[0]));
				}
				this.m_WorkItemEventDeliveryBatchSize = value;
			}
		}

		// Token: 0x17002103 RID: 8451
		// (get) Token: 0x06007243 RID: 29251 RVA: 0x0034B22E File Offset: 0x0034942E
		// (set) Token: 0x06007244 RID: 29252 RVA: 0x0034B236 File Offset: 0x00349436
		public int WorkItemEventDeliveryThrottle
		{
			get
			{
				return this.m_WorkItemEventDeliveryThrottle;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle", new object[0]));
				}
				this.m_WorkItemEventDeliveryThrottle = value;
			}
		}

		// Token: 0x17002104 RID: 8452
		// (get) Token: 0x06007245 RID: 29253 RVA: 0x0034B259 File Offset: 0x00349459
		// (set) Token: 0x06007246 RID: 29254 RVA: 0x0034B261 File Offset: 0x00349461
		public SPMembershipUserKeyType MembershipUserKeyType
		{
			get
			{
				return this.m_MembershipUserKeyType;
			}
			set
			{
				this.m_MembershipUserKeyType = value;
			}
		}

		// Token: 0x17002105 RID: 8453
		// (get) Token: 0x06007247 RID: 29255 RVA: 0x0034B26A File Offset: 0x0034946A
		public SPBackgroundFileSyncThrottlingSettings BackgroundFileSyncThrottlingSettings
		{
			get
			{
				if (this.m_backgroundFileSyncSettings == null)
				{
					this.m_backgroundFileSyncSettings = SPBackgroundFileSyncThrottlingSettings.GetDefault(base.Farm);
				}
				return this.m_backgroundFileSyncSettings;
			}
		}

		// Token: 0x17002106 RID: 8454
		// (get) Token: 0x06007248 RID: 29256 RVA: 0x0034B28B File Offset: 0x0034948B
		public SPFileNotFoundErrorThrottlingSettings FileNotFoundErrorThrottlingSettings
		{
			get
			{
				if (this.m_fileNotFoundErrorThrottlingSettings == null)
				{
					this.m_fileNotFoundErrorThrottlingSettings = SPFileNotFoundErrorThrottlingSettings.GetDefault(base.Farm);
				}
				return this.m_fileNotFoundErrorThrottlingSettings;
			}
		}

		// Token: 0x17002107 RID: 8455
		// (get) Token: 0x06007249 RID: 29257 RVA: 0x0034B2AC File Offset: 0x003494AC
		// (set) Token: 0x0600724A RID: 29258 RVA: 0x0034B2B4 File Offset: 0x003494B4
		internal bool VhresultEnabled
		{
			get
			{
				return this.m_VhresultEnabled;
			}
			set
			{
				this.m_VhresultEnabled = value;
			}
		}

		// Token: 0x17002108 RID: 8456
		// (get) Token: 0x0600724B RID: 29259 RVA: 0x0034B2BD File Offset: 0x003494BD
		// (set) Token: 0x0600724C RID: 29260 RVA: 0x0034B2C5 File Offset: 0x003494C5
		internal bool LockOrderEnabled
		{
			get
			{
				return this.m_LockOrderEnabled;
			}
			set
			{
				this.m_LockOrderEnabled = value;
			}
		}

		// Token: 0x17002109 RID: 8457
		// (get) Token: 0x0600724D RID: 29261 RVA: 0x0034B2CE File Offset: 0x003494CE
		// (set) Token: 0x0600724E RID: 29262 RVA: 0x0034B2D6 File Offset: 0x003494D6
		internal bool RefCountTrackingEnabled
		{
			get
			{
				return this.m_RefCountTrackingEnabled;
			}
			set
			{
				this.m_RefCountTrackingEnabled = value;
			}
		}

		// Token: 0x1700210A RID: 8458
		// (get) Token: 0x0600724F RID: 29263 RVA: 0x0034B2DF File Offset: 0x003494DF
		// (set) Token: 0x06007250 RID: 29264 RVA: 0x0034B2E7 File Offset: 0x003494E7
		internal bool RefCountCallStackTrackingEnabled
		{
			get
			{
				return this.m_RefCountCallStackTrackingEnabled;
			}
			set
			{
				this.m_RefCountCallStackTrackingEnabled = value;
			}
		}

		// Token: 0x1700210B RID: 8459
		// (get) Token: 0x06007251 RID: 29265 RVA: 0x0034B2F0 File Offset: 0x003494F0
		// (set) Token: 0x06007252 RID: 29266 RVA: 0x0034B2F8 File Offset: 0x003494F8
		internal bool RefCountTrackingAutoReleaseEnabled
		{
			get
			{
				return this.m_RefCountTrackingAutoReleaseEnabled;
			}
			set
			{
				this.m_RefCountTrackingAutoReleaseEnabled = value;
			}
		}

		// Token: 0x1700210C RID: 8460
		// (get) Token: 0x06007253 RID: 29267 RVA: 0x0034B301 File Offset: 0x00349501
		// (set) Token: 0x06007254 RID: 29268 RVA: 0x0034B309 File Offset: 0x00349509
		internal int RefCountTrackingMaxCallStacks
		{
			get
			{
				return this.m_RefCountTrackingMaxCallStacks;
			}
			set
			{
				this.m_RefCountTrackingMaxCallStacks = value;
			}
		}

		// Token: 0x1700210D RID: 8461
		// (get) Token: 0x06007255 RID: 29269 RVA: 0x0034B314 File Offset: 0x00349514
		public SPRestrictedObjectModel RestrictedObjectModel
		{
			get
			{
				SPRestrictedObjectModel sprestrictedObjectModel = this.m_RestrictedObjectModel;
				if (sprestrictedObjectModel == null)
				{
					sprestrictedObjectModel = new SPRestrictedObjectModel();
					this.m_RestrictedObjectModel = sprestrictedObjectModel;
				}
				return sprestrictedObjectModel;
			}
		}

		// Token: 0x1700210E RID: 8462
		// (get) Token: 0x06007256 RID: 29270 RVA: 0x0034B339 File Offset: 0x00349539
		// (set) Token: 0x06007257 RID: 29271 RVA: 0x0034B341 File Offset: 0x00349541
		public bool DeclarativeWorkflowAutostartOnEmailEnabled
		{
			get
			{
				return this.m_declarativeWorkflowAutostartOnEmailEnabled;
			}
			set
			{
				this.m_declarativeWorkflowAutostartOnEmailEnabled = value;
			}
		}

		// Token: 0x1700210F RID: 8463
		// (get) Token: 0x06007258 RID: 29272 RVA: 0x0034B34C File Offset: 0x0034954C
		public SPClientRequestServiceSettings ClientRequestServiceSettings
		{
			get
			{
				SPClientRequestServiceSettings spclientRequestServiceSettings = this.m_ClientRequestServiceSettings;
				if (spclientRequestServiceSettings == null)
				{
					spclientRequestServiceSettings = new SPClientRequestServiceSettings();
					this.m_ClientRequestServiceSettings = spclientRequestServiceSettings;
				}
				return spclientRequestServiceSettings;
			}
		}

		// Token: 0x17002110 RID: 8464
		// (get) Token: 0x06007259 RID: 29273 RVA: 0x0034B371 File Offset: 0x00349571
		public SPRemoteEventServiceSettings RemoteEventServiceSettings
		{
			get
			{
				if (this.m_RemoteEventServiceSettings == null)
				{
					this.m_RemoteEventServiceSettings = new SPRemoteEventServiceSettings();
				}
				return this.m_RemoteEventServiceSettings;
			}
		}

		// Token: 0x17002111 RID: 8465
		// (get) Token: 0x0600725A RID: 29274 RVA: 0x0034B38C File Offset: 0x0034958C
		public Dictionary<string, SPWcfServiceSettings> WcfServiceSettings
		{
			get
			{
				Dictionary<string, SPWcfServiceSettings> dictionary = this.m_WcfServiceSettings;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, SPWcfServiceSettings>();
					this.m_WcfServiceSettings = dictionary;
				}
				return dictionary;
			}
		}

		// Token: 0x17002112 RID: 8466
		// (get) Token: 0x0600725B RID: 29275 RVA: 0x0034B3B1 File Offset: 0x003495B1
		// (set) Token: 0x0600725C RID: 29276 RVA: 0x0034B3B9 File Offset: 0x003495B9
		public bool DisableCoauthoring
		{
			get
			{
				return this.m_DisableCoauthoring;
			}
			set
			{
				this.m_DisableCoauthoring = value;
			}
		}

		// Token: 0x17002113 RID: 8467
		// (get) Token: 0x0600725D RID: 29277 RVA: 0x0034B3C2 File Offset: 0x003495C2
		// (set) Token: 0x0600725E RID: 29278 RVA: 0x0034B3CC File Offset: 0x003495CC
		public int CoauthoringMaxAuthors
		{
			get
			{
				return this.m_CoauthoringMaxAuthors;
			}
			set
			{
				if (value < 2 || value > 99)
				{
					string @string = SPResource.GetString("InvalidCoauthoringMaxAuthors", new object[] { 1, 100 });
					throw new ArgumentException(@string);
				}
				this.m_CoauthoringMaxAuthors = value;
			}
		}

		// Token: 0x17002114 RID: 8468
		// (get) Token: 0x0600725F RID: 29279 RVA: 0x0034B416 File Offset: 0x00349616
		// (set) Token: 0x06007260 RID: 29280 RVA: 0x0034B41E File Offset: 0x0034961E
		public int CoauthoringVersionPeriod
		{
			get
			{
				return this.m_CoauthoringVersionPeriod;
			}
			set
			{
				if (value < -1)
				{
					this.m_CoauthoringVersionPeriod = -1;
					return;
				}
				this.m_CoauthoringVersionPeriod = value;
			}
		}

		// Token: 0x17002115 RID: 8469
		// (get) Token: 0x06007261 RID: 29281 RVA: 0x0034B433 File Offset: 0x00349633
		// (set) Token: 0x06007262 RID: 29282 RVA: 0x0034B43B File Offset: 0x0034963B
		public bool AllowAggregationCalendar
		{
			get
			{
				return this.m_allowAggregationCalendar;
			}
			set
			{
				this.m_allowAggregationCalendar = value;
			}
		}

		// Token: 0x17002116 RID: 8470
		// (get) Token: 0x06007263 RID: 29283 RVA: 0x0034B444 File Offset: 0x00349644
		// (set) Token: 0x06007264 RID: 29284 RVA: 0x0034B44C File Offset: 0x0034964C
		public TimeSpan SMTPTimeout
		{
			get
			{
				return this.m_SMTPTimeout;
			}
			set
			{
				this.m_SMTPTimeout = value;
			}
		}

		// Token: 0x17002117 RID: 8471
		// (get) Token: 0x06007265 RID: 29285 RVA: 0x0034B455 File Offset: 0x00349655
		// (set) Token: 0x06007266 RID: 29286 RVA: 0x0034B45D File Offset: 0x0034965D
		internal bool ManageAxdScripts
		{
			get
			{
				return this.m_ManageAxdScripts;
			}
			set
			{
				this.m_ManageAxdScripts = value;
			}
		}

		// Token: 0x17002118 RID: 8472
		// (get) Token: 0x06007267 RID: 29287 RVA: 0x0034B466 File Offset: 0x00349666
		// (set) Token: 0x06007268 RID: 29288 RVA: 0x0034B46E File Offset: 0x0034966E
		public uint ResourceTag
		{
			get
			{
				return this.m_ResourceTag;
			}
			set
			{
				this.m_ResourceTag = value;
			}
		}

		// Token: 0x17002119 RID: 8473
		// (get) Token: 0x06007269 RID: 29289 RVA: 0x0034B477 File Offset: 0x00349677
		// (set) Token: 0x0600726A RID: 29290 RVA: 0x0034B47F File Offset: 0x0034967F
		public bool EnableAjaxBundling
		{
			get
			{
				return this.m_EnableAjaxBundling;
			}
			set
			{
				this.m_EnableAjaxBundling = value;
			}
		}

		// Token: 0x1700211A RID: 8474
		// (get) Token: 0x0600726B RID: 29291 RVA: 0x0034B488 File Offset: 0x00349688
		// (set) Token: 0x0600726C RID: 29292 RVA: 0x0034B490 File Offset: 0x00349690
		public bool EnableCdn
		{
			get
			{
				return this.m_EnableCdn;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWebService.s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
				{
					StackTrace stackTrace = new StackTrace(true);
					ULS.SendTraceTag(18675169U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.EnableCdn.setter: value=[{0}], stackTrace=[{1}]", new object[]
					{
						value,
						(stackTrace == null) ? "null" : stackTrace.ToString()
					});
				}
				this.m_EnableCdn = value;
			}
		}

		// Token: 0x1700211B RID: 8475
		// (get) Token: 0x0600726D RID: 29293 RVA: 0x0034B4FB File Offset: 0x003496FB
		// (set) Token: 0x0600726E RID: 29294 RVA: 0x0034B504 File Offset: 0x00349704
		public string CdnPrefix
		{
			get
			{
				return this.m_cdnPrefix;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWebService.s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
				{
					StackTrace stackTrace = new StackTrace(true);
					ULS.SendTraceTag(18675170U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.CdnPrefix.setter: value=[{0}], stackTrace=[{1}]", new object[]
					{
						value,
						(stackTrace == null) ? "null" : stackTrace.ToString()
					});
				}
				this.m_cdnPrefix = value;
			}
		}

		// Token: 0x1700211C RID: 8476
		// (get) Token: 0x0600726F RID: 29295 RVA: 0x0034B56A File Offset: 0x0034976A
		// (set) Token: 0x06007270 RID: 29296 RVA: 0x0034B574 File Offset: 0x00349774
		public bool EnableSideBySide
		{
			get
			{
				return this.m_EnableSideBySide;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWebService.s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
				{
					StackTrace stackTrace = new StackTrace(true);
					ULS.SendTraceTag(18675171U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.EnableSideBySide.setter: value=[{0}], stackTrace=[{1}]", new object[]
					{
						value,
						(stackTrace == null) ? "null" : stackTrace.ToString()
					});
				}
				this.m_EnableSideBySide = value;
			}
		}

		// Token: 0x1700211D RID: 8477
		// (get) Token: 0x06007271 RID: 29297 RVA: 0x0034B5DF File Offset: 0x003497DF
		// (set) Token: 0x06007272 RID: 29298 RVA: 0x0034B5E8 File Offset: 0x003497E8
		public string SideBySideToken
		{
			get
			{
				return this.m_SideBySideToken;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWebService.s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
				{
					StackTrace stackTrace = new StackTrace(true);
					ULS.SendTraceTag(18675200U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.SideBySideToken.setter: value=[{0}], stackTrace=[{1}]", new object[]
					{
						value,
						(stackTrace == null) ? "null" : stackTrace.ToString()
					});
				}
				if (!string.IsNullOrEmpty(value) && !SPWebService.IsSideBySideTokenPattern(value))
				{
					throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "SideBySideToken" }));
				}
				this.m_SideBySideToken = value;
			}
		}

		// Token: 0x1700211E RID: 8478
		// (get) Token: 0x06007273 RID: 29299 RVA: 0x0034B67E File Offset: 0x0034987E
		// (set) Token: 0x06007274 RID: 29300 RVA: 0x0034B686 File Offset: 0x00349886
		public string AppCacheToken
		{
			get
			{
				return this.m_AppCacheToken;
			}
			set
			{
				this.m_AppCacheToken = value;
			}
		}

		// Token: 0x1700211F RID: 8479
		// (get) Token: 0x06007275 RID: 29301 RVA: 0x0034B68F File Offset: 0x0034988F
		// (set) Token: 0x06007276 RID: 29302 RVA: 0x0034B697 File Offset: 0x00349897
		public int ImagingDownloadSizeLimit
		{
			get
			{
				return this.m_ImagingDownloadSizeLimit;
			}
			set
			{
				this.m_ImagingDownloadSizeLimit = value;
			}
		}

		// Token: 0x17002120 RID: 8480
		// (get) Token: 0x06007277 RID: 29303 RVA: 0x0034B6A0 File Offset: 0x003498A0
		// (set) Token: 0x06007278 RID: 29304 RVA: 0x0034B6AC File Offset: 0x003498AC
		public bool EnableHostHeaderSiteBasedSchemeSelection
		{
			get
			{
				throw new NotSupportedException("EnableHostHeaderSiteBasedSchemeSelection is no longer supported. Use RequestRoutingMode instead.");
			}
			set
			{
				throw new NotSupportedException("EnableHostHeaderSiteBasedSchemeSelection is no longer supported. Use RequestRoutingMode instead.");
			}
		}

		// Token: 0x17002121 RID: 8481
		// (get) Token: 0x06007279 RID: 29305 RVA: 0x0034B6B8 File Offset: 0x003498B8
		// (set) Token: 0x0600727A RID: 29306 RVA: 0x0034B6D0 File Offset: 0x003498D0
		public SPRequestRoutingMode RequestRoutingMode
		{
			get
			{
				this.CheckForContentWebService();
				if (this.m_EnableHostHeaderSiteBasedSchemeSelection)
				{
					return SPRequestRoutingMode.HostHeaderSiteBasedSchemeSelection;
				}
				return this.m_RequestRoutingMode;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.m_EnableHostHeaderSiteBasedSchemeSelection = false;
				this.m_RequestRoutingMode = value;
			}
		}

		// Token: 0x17002122 RID: 8482
		// (get) Token: 0x0600727B RID: 29307 RVA: 0x0034B6F9 File Offset: 0x003498F9
		// (set) Token: 0x0600727C RID: 29308 RVA: 0x0034B707 File Offset: 0x00349907
		public bool SupportMultipleAppDomains
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_bSupportMultipleAppDomains;
			}
			set
			{
				this.CheckForContentWebService();
				this.m_bSupportMultipleAppDomains = value;
			}
		}

		// Token: 0x17002123 RID: 8483
		// (get) Token: 0x0600727D RID: 29309 RVA: 0x0034B716 File Offset: 0x00349916
		// (set) Token: 0x0600727E RID: 29310 RVA: 0x0034B71E File Offset: 0x0034991E
		public bool PeoplePickerSearchInMultipleForests
		{
			get
			{
				return this.m_fPeoplePickerSearchInMultipleForests;
			}
			set
			{
				this.m_fPeoplePickerSearchInMultipleForests = value;
			}
		}

		// Token: 0x17002124 RID: 8484
		// (get) Token: 0x0600727F RID: 29311 RVA: 0x0034B727 File Offset: 0x00349927
		// (set) Token: 0x06007280 RID: 29312 RVA: 0x0034B72F File Offset: 0x0034992F
		public string PeoplePickerSearchReplicatedMasterSIDPropertyName
		{
			get
			{
				return this.m_PeoplePickerSearchReplicatedMasterSIDPropertyName;
			}
			set
			{
				this.m_PeoplePickerSearchReplicatedMasterSIDPropertyName = value;
			}
		}

		// Token: 0x17002125 RID: 8485
		// (get) Token: 0x06007281 RID: 29313 RVA: 0x0034B738 File Offset: 0x00349938
		// (set) Token: 0x06007282 RID: 29314 RVA: 0x0034B740 File Offset: 0x00349940
		public SPPeoplePickerSearchActiveDirectoryDomain IncomingEmailAccountToModifyAD
		{
			get
			{
				return this.m_IncomingEmailAccountToModifyAD;
			}
			set
			{
				this.m_IncomingEmailAccountToModifyAD = value;
			}
		}

		// Token: 0x17002126 RID: 8486
		// (get) Token: 0x06007283 RID: 29315 RVA: 0x0034B749 File Offset: 0x00349949
		// (set) Token: 0x06007284 RID: 29316 RVA: 0x0034B757 File Offset: 0x00349957
		public int MaxListsAccessedByApp
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_MaxListsAccessedByApp;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.m_MaxListsAccessedByApp = value;
			}
		}

		// Token: 0x17002127 RID: 8487
		// (get) Token: 0x06007285 RID: 29317 RVA: 0x0034B779 File Offset: 0x00349979
		// (set) Token: 0x06007286 RID: 29318 RVA: 0x0034B787 File Offset: 0x00349987
		public int CorporateCuratedGalleryAppQueryInterval
		{
			get
			{
				this.CheckForContentWebService();
				return this.m_CorporateCuratedGalleryAppQueryInterval;
			}
			set
			{
				this.CheckForContentWebService();
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.m_CorporateCuratedGalleryAppQueryInterval = ((value > 0) ? value : 0);
			}
		}

		// Token: 0x17002128 RID: 8488
		// (get) Token: 0x06007287 RID: 29319 RVA: 0x0034B7B0 File Offset: 0x003499B0
		// (set) Token: 0x06007288 RID: 29320 RVA: 0x0034B7B8 File Offset: 0x003499B8
		public bool AllowDeclarativeWorkflowAutostartOnEmailAsAuthor
		{
			get
			{
				return this.m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor = value;
			}
		}

		// Token: 0x17002129 RID: 8489
		// (get) Token: 0x06007289 RID: 29321 RVA: 0x0034B7D4 File Offset: 0x003499D4
		// (set) Token: 0x0600728A RID: 29322 RVA: 0x0034B7E3 File Offset: 0x003499E3
		public TimeSpan DenyPermissionsMaskRefreshInterval
		{
			get
			{
				return new TimeSpan(0, this.m_DenyPermissionsMaskRefreshInMinutes, 0);
			}
			set
			{
				this.m_DenyPermissionsMaskRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x1700212A RID: 8490
		// (get) Token: 0x0600728B RID: 29323 RVA: 0x0034B7F7 File Offset: 0x003499F7
		// (set) Token: 0x0600728C RID: 29324 RVA: 0x0034B806 File Offset: 0x00349A06
		public TimeSpan SiteSubscriptionCacheRefreshInterval
		{
			get
			{
				return new TimeSpan(0, this.m_SiteSubscriptionCacheRefreshInMinutes, 0);
			}
			set
			{
				this.m_SiteSubscriptionCacheRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x1700212B RID: 8491
		// (get) Token: 0x0600728D RID: 29325 RVA: 0x0034B81A File Offset: 0x00349A1A
		// (set) Token: 0x0600728E RID: 29326 RVA: 0x0034B829 File Offset: 0x00349A29
		public TimeSpan PersonalSiteQuotaRefreshInterval
		{
			get
			{
				return new TimeSpan(0, this.m_PersonalSiteQuotaRefreshInMinutes, 0);
			}
			set
			{
				this.m_PersonalSiteQuotaRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x1700212C RID: 8492
		// (get) Token: 0x0600728F RID: 29327 RVA: 0x0034B83D File Offset: 0x00349A3D
		// (set) Token: 0x06007290 RID: 29328 RVA: 0x0034B845 File Offset: 0x00349A45
		internal bool UserAccountDirectoryPathIsImmutable
		{
			get
			{
				return this.m_UserAccountDirectoryPathIsImmutable;
			}
			set
			{
				this.m_UserAccountDirectoryPathIsImmutable = value;
			}
		}

		// Token: 0x1700212D RID: 8493
		// (get) Token: 0x06007291 RID: 29329 RVA: 0x0034B850 File Offset: 0x00349A50
		public SPFileStoreSettings SPFileStoreSettings
		{
			get
			{
				SPFileStoreSettings spfileStoreSettings = this.m_SPFileStoreSettings;
				if (spfileStoreSettings == null)
				{
					spfileStoreSettings = new SPFileStoreSettings();
					this.m_SPFileStoreSettings = spfileStoreSettings;
				}
				return spfileStoreSettings;
			}
		}

		// Token: 0x1700212E RID: 8494
		// (get) Token: 0x06007292 RID: 29330 RVA: 0x0034B875 File Offset: 0x00349A75
		// (set) Token: 0x06007293 RID: 29331 RVA: 0x0034B87D File Offset: 0x00349A7D
		public int TransmitBufferSize
		{
			get
			{
				return this.m_TransmitBufferSize;
			}
			set
			{
				if (value < 1024 || value > 8388608)
				{
					throw new ArgumentOutOfRangeException("TransmitBufferSize value must be between 1024 and 8 * 1024 * 1024 bytes");
				}
				this.m_TransmitBufferSize = value;
			}
		}

		// Token: 0x06007294 RID: 29332 RVA: 0x0034B8A4 File Offset: 0x00349AA4
		public SPWebService()
		{
		}

		// Token: 0x06007295 RID: 29333 RVA: 0x0034BAE4 File Offset: 0x00349CE4
		public SPWebService(string name, SPFarm farm)
			: base(name, farm)
		{
			if (farm == null || farm.ConfigurationDatabase == null)
			{
				throw new ArgumentNullException("farm");
			}
			this.m_DefaultDatabaseInstance = farm.ConfigurationDatabase.ServiceInstance;
			this.m_DefaultDatabaseUsername = farm.ConfigurationDatabase.Username;
			this.m_DefaultDatabasePassword = farm.ConfigurationDatabase.Password;
			this.m_AntivirusSettings = new SPAntivirusSettings();
			this.m_HtmlTransformSettings = new SPHtmlTransformSettings();
			this.m_QuotaTemplates = new SPQuotaTemplateCollection();
			this.m_DocumentParsers = SPDocumentParser.InitializePluggableParsers();
			this.m_AlternateStreamProviders = SPWebService.InitializeAlternateStreamProviders();
			this.m_WebConfigModifications = new Collection<SPWebConfigModification>();
			this.m_IrmSettings = new SPIrmSettings();
			this.m_HostHeaderPrefixes = new SPPrefixCollection(this);
			this.EnsureExternalApplicationSettings();
			SPWcfServiceSettings spwcfServiceSettings = new SPWcfServiceSettings();
			spwcfServiceSettings.MaxReceivedMessageSize = 10485760;
			this.WcfServiceSettings["listdata.svc"] = spwcfServiceSettings;
			this.m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
		}

		// Token: 0x06007296 RID: 29334 RVA: 0x0034BE0C File Offset: 0x0034A00C
		public void ApplyWebConfigModifications()
		{
			if (base.Farm.TimerService.Instances.Count > 1)
			{
				SPWebConfigJobDefinition spwebConfigJobDefinition = new SPWebConfigJobDefinition(this);
				spwebConfigJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				try
				{
					spwebConfigJobDefinition.Update();
					return;
				}
				catch (Exception ex)
				{
					if (ex is SPDuplicateObjectException)
					{
						throw new InvalidOperationException(SPResource.GetString("WebconfigModificationAlreadyRunning", new object[0]), ex);
					}
					throw;
				}
			}
			string text = string.Empty;
			foreach (SPWebApplication spwebApplication in this.WebApplications)
			{
				ULS.SendTraceTag(943220838U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Apply web config modifications to web app {0} ", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
				try
				{
					spwebApplication.ApplyWebConfigModifications();
				}
				catch (SPException ex2)
				{
					text = text + SPResource.GetString("WebConfigModificationErrorAtWebApp", new object[] { spwebApplication.Id.ToString() }) + "\r\n";
					text = text + ex2.Message + "\r\n\r\n";
				}
			}
			if (text.Length > 0)
			{
				throw new SPException(text);
			}
		}

		// Token: 0x06007297 RID: 29335 RVA: 0x0034BF70 File Offset: 0x0034A170
		public override void Update()
		{
			base.Update();
			if (this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				this.InitializeExternalSiteMapProvider();
			}
			SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
			this.EnsureComplianceSettings();
		}

		// Token: 0x06007298 RID: 29336 RVA: 0x0034BFA0 File Offset: 0x0034A1A0
		public void ApplyApplicationContentToLocalServer()
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(4318934U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping applying application content to local server since IISBlast is enabled.");
				return;
			}
			foreach (SPWebApplication spwebApplication in this.WebApplications)
			{
				ULS.SendTraceTag(943157113U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying dlls and web.config modifications for web {0}.", new object[] { spwebApplication.Name });
				foreach (SPIisWebSite spiisWebSite in spwebApplication.GetLocalIisWebSites())
				{
					using (spiisWebSite)
					{
						if (SPManager.Instance.NeedsUpgrade(spiisWebSite, false))
						{
							ULS.SendTraceTag(943157114U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The site with instance id {0} needs upgrade. Will continue to copy dlls and making webconfig modifications.", new object[] { spiisWebSite.InstanceId });
						}
						DirectoryInfo rootVirtualDirectoryPhysicalPath = spiisWebSite.GetRootVirtualDirectoryPhysicalPath();
						if (spwebApplication is SPAdministrationWebApplication)
						{
							SPAdministrationWebApplication.CopyAdminAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
						}
						SPWebApplication.CopyAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
						string text = rootVirtualDirectoryPhysicalPath + "\\web.config";
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(text);
						using (new SPMonitoredScope("Merge web.config"))
						{
							ULS.SendTraceTag(4318935U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAspConfigurationFile.Copy: Merging web.config for file '{0}'.", new object[] { text });
							SPAspConfigurationFile.MergeWebConfig(xmlDocument);
							xmlDocument.Save(text);
						}
					}
				}
			}
		}

		// Token: 0x06007299 RID: 29337 RVA: 0x0034C1B4 File Offset: 0x0034A3B4
		private void CheckForContentWebService()
		{
			if (!this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(SPResource.GetString("ValueRestrictedToContentService", new object[0]));
			}
		}

		// Token: 0x0600729A RID: 29338 RVA: 0x0034C1E0 File Offset: 0x0034A3E0
		private void CreateWellKnownAppPrincipals()
		{
			SPWellKnownAppPrincipal.Create("00000006-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Manage\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("67e3df25-268a-4324-a550-0de1c7f97287", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"Write\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000007-0000-0000-c000-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000015-0000-0000-c000-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000007-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("2d4d3d8e-2be3-4bef-9f87-7875a61c29de", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000005-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("80ccca67-54bd-44ab-8625-4b79c4dc7775", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/taxonomy\" Right=\"Read\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000002-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000004-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", this);
			SPWellKnownAppPrincipal.Create("00000009-0000-0000-c000-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", this);
			if (!SPKillSwitch.IsActivated(new Guid("{E29DE57B-3CE3-468C-9491-00B5443030AE}"), "3/3/2017", "Use well known app principal for PowerBI Fairfax"))
			{
				SPWellKnownAppPrincipal.Create("fc4979e5-0aa5-429f-b13a-5d1365be5566", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", this);
			}
		}

		// Token: 0x0600729B RID: 29339 RVA: 0x0034C2D4 File Offset: 0x0034A4D4
		internal void EnsureExternalApplicationSettings()
		{
			if (this.m_ExternalApplicationSettings == null)
			{
				SPExternalApplicationSettings spexternalApplicationSettings = new SPExternalApplicationSettings();
				byte[] array = new byte[16];
				RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
				randomNumberGenerator.GetBytes(array);
				spexternalApplicationSettings.Salt = array;
				this.m_ExternalApplicationSettings = spexternalApplicationSettings;
			}
		}

		// Token: 0x0600729C RID: 29340 RVA: 0x0034C314 File Offset: 0x0034A514
		internal void GetContentDatabaseInfo(Dictionary<string, string> dsns, Dictionary<string, Guid> ids, ISet<Guid> idFilter)
		{
			foreach (SPWebApplication spwebApplication in this.WebApplications)
			{
				SPWebApplication spwebApplication2 = spwebApplication;
				if (null != spwebApplication2)
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication2.ContentDatabases)
					{
						if (idFilter == null || idFilter.Contains(spcontentDatabase.Id))
						{
							string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(spcontentDatabase.Server, spcontentDatabase.ServiceInstance.Name);
							string text = normalizedDataSource + "#" + spcontentDatabase.Name;
							if (!dsns.ContainsKey(text))
							{
								dsns.Add(text, spcontentDatabase.DatabaseConnectionString);
								ids.Add(text, spcontentDatabase.Id);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600729D RID: 29341 RVA: 0x0034C410 File Offset: 0x0034A610
		internal void EnsureComplianceSettings()
		{
			SPComplianceSettings spcomplianceSettings = base.GetChild<SPComplianceSettings>();
			if (spcomplianceSettings == null)
			{
				spcomplianceSettings = new SPComplianceSettings(this);
				spcomplianceSettings.Update(true);
			}
		}

		// Token: 0x0600729E RID: 29342 RVA: 0x0034C43C File Offset: 0x0034A63C
		private void UpdateSiteMapDatabase(SPSiteMapDatabase sitemapDb)
		{
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
				{
					if (spcontentDatabase != null)
					{
						spcontentDatabase.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, spwebApplication.Id, sitemapDb);
						spcontentDatabase.RefreshSitesInConfigurationDatabase(sitemapDb, true, false);
					}
				}
			}
		}

		// Token: 0x0600729F RID: 29343 RVA: 0x0034C4E4 File Offset: 0x0034A6E4
		private void UpdateConfigurationDatabase(SPConfigurationDatabase configDb)
		{
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
				{
					if (spcontentDatabase != null)
					{
						spcontentDatabase.RefreshSitesInConfigurationDatabase(configDb, true, false);
					}
				}
			}
		}

		// Token: 0x060072A0 RID: 29344 RVA: 0x0034C578 File Offset: 0x0034A778
		private void InitializeSiteCreationProvider()
		{
			if (!(null != this.m_SiteCreationProviderType))
			{
				this.m_SiteCreationProviderInstance = null;
				return;
			}
			ConstructorInfo constructor = this.m_SiteCreationProviderType.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", new object[] { this.m_SiteCreationProviderType.FullName }));
			}
			this.m_SiteCreationProviderInstance = (SPSiteCreationProvider)constructor.Invoke(new object[0]);
		}

		// Token: 0x060072A1 RID: 29345 RVA: 0x0034C5F4 File Offset: 0x0034A7F4
		private void InitializeExternalSiteMapProvider()
		{
			if (this.m_ExternalSiteMapProviderType != null)
			{
				ConstructorInfo constructor = this.m_ExternalSiteMapProviderType.GetConstructor(new Type[0]);
				if (constructor == null)
				{
					throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", new object[] { this.m_ExternalSiteMapProviderType.FullName }));
				}
				this.m_ExternalSiteMapProviderInstance = (SPSiteLookupProvider)constructor.Invoke(new object[0]);
			}
			else
			{
				this.m_ExternalSiteMapProviderInstance = null;
			}
			if (this.m_ExternalSiteMapProviderInstance != null)
			{
				base.ConfigurationDatabase.SiteLookupProvider = this.m_ExternalSiteMapProviderInstance;
				return;
			}
			if (this.m_SiteMapDatabase != null)
			{
				base.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(this.m_SiteMapDatabase);
				return;
			}
			base.ConfigurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(base.ConfigurationDatabase);
		}

		// Token: 0x060072A2 RID: 29346 RVA: 0x0034C6C5 File Offset: 0x0034A8C5
		internal void InitializeHostHeaderPrefixCollection()
		{
			if (this.m_HostHeaderPrefixes == null)
			{
				this.m_HostHeaderPrefixes = new SPPrefixCollection(this);
			}
		}

		// Token: 0x060072A3 RID: 29347 RVA: 0x0034C6DC File Offset: 0x0034A8DC
		internal void MountSiteMapDatabase(SPSiteMapDatabase sitemapDb)
		{
			try
			{
				ULS.SendTraceTag(4249031U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db {0} of Id {1} is created. Start provisioning sitemap db.", new object[]
				{
					sitemapDb.Name,
					sitemapDb.Id.ToString()
				});
				sitemapDb.Provision();
				ULS.SendTraceTag(4249032U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db provision is done. Start refreshing sitemap db.");
				this.UpdateSiteMapDatabase(sitemapDb);
				ULS.SendTraceTag(4249033U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db has been refreshed.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4249034U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db mounting failed with the following exception thrown: {0}.", new object[] { ex.ToString() });
				throw;
			}
			try
			{
				ULS.SendTraceTag(4249035U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with new sitemap db and replacing the SiteLookupProvider with sitemap db.");
				this.SiteMapDatabase = sitemapDb;
				this.Update();
				base.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapDb);
				base.ConfigurationDatabase.Update();
				ULS.SendTraceTag(4249036U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with new sitemap db and replaced the SiteLookupProvider with sitemap db.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4249037U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap lookup provider switching failed with the following exception thrown: {0}.", new object[] { ex2.ToString() });
				this.SiteMapDatabase = null;
				this.Update();
				base.ConfigurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(base.ConfigurationDatabase);
				base.ConfigurationDatabase.Update();
				throw;
			}
		}

		// Token: 0x060072A4 RID: 29348 RVA: 0x0034C860 File Offset: 0x0034AA60
		internal void DismountSiteMapDatabase()
		{
			SPSiteMapDatabase siteMapDatabase = SPWebService.ContentService.SiteMapDatabase;
			SPConfigurationDatabase configurationDatabase = SPWebService.ContentService.ConfigurationDatabase;
			try
			{
				ULS.SendTraceTag(4249038U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start refreshing config db {0}.", new object[] { configurationDatabase.Id.ToString() });
				this.UpdateConfigurationDatabase(configurationDatabase);
				ULS.SendTraceTag(4249039U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with removing sitemap DB and replacing the SiteLookupProvider with config DB.");
				this.SiteMapDatabase = null;
				this.Update();
				configurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(configurationDatabase);
				ULS.SendTraceTag(4249040U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with removing sitemap DB and replaced the SiteLookupProvider with config DB.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4249041U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db dismounting failed with the following exception thrown: {0}.", new object[] { ex.ToString() });
				throw;
			}
			try
			{
				ULS.SendTraceTag(4249042U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start deleting sitemap db {0}.", new object[] { siteMapDatabase.Id.ToString() });
				siteMapDatabase.Delete();
				ULS.SendTraceTag(4249043U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleted sitemap db {0}.", new object[] { siteMapDatabase.Id.ToString() });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4249044U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db dismounting failed with the following exception thrown: {0}.", new object[] { ex2.ToString() });
				throw;
			}
		}

		// Token: 0x060072A5 RID: 29349 RVA: 0x0034C9FC File Offset: 0x0034ABFC
		internal void MountTimerServiceDatabase(SPTimerServiceDatabase timerserviceDb)
		{
			try
			{
				ULS.SendTraceTag(25002910U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService db {0} of Id {1} is created. Start provisioning timerservice db.", new object[]
				{
					timerserviceDb.Name,
					timerserviceDb.Id.ToString()
				});
				timerserviceDb.Provision();
				ULS.SendTraceTag(25002911U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService db {0} of Id {1} provisioning is done.", new object[]
				{
					timerserviceDb.Name,
					timerserviceDb.Id.ToString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25002912U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db mounting failed with the following exception thrown: {0}.", new object[] { ex.ToString() });
				throw;
			}
			try
			{
				ULS.SendTraceTag(25002913U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with new TimerService db.");
				this.TimerServiceDatabase = timerserviceDb;
				this.Update();
				ULS.SendTraceTag(25002914U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with new TimerService db.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25002915U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Updating SPWebService with new TimerService db failed with the following exception thrown: {0}.", new object[] { ex2.ToString() });
				this.TimerServiceDatabase = null;
				this.Update();
				throw;
			}
		}

		// Token: 0x060072A6 RID: 29350 RVA: 0x0034CB50 File Offset: 0x0034AD50
		internal void DismountTimerServiceDatabase()
		{
			SPTimerServiceDatabase timerServiceDatabase = SPWebService.ContentService.TimerServiceDatabase;
			try
			{
				ULS.SendTraceTag(25002945U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with removing TimerService DB.");
				this.TimerServiceDatabase = null;
				this.Update();
				ULS.SendTraceTag(25002946U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with removing TimerService DB.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25002947U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db dismounting failed with the following exception thrown: {0}.", new object[] { ex.ToString() });
				throw;
			}
			try
			{
				ULS.SendTraceTag(25002948U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start deleting TimerService db {0}.", new object[] { timerServiceDatabase.Id.ToString() });
				timerServiceDatabase.Delete();
				ULS.SendTraceTag(25002949U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleted TimerService db {0}.", new object[] { timerServiceDatabase.Id.ToString() });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25002950U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db dismounting failed with the following exception thrown: {0}.", new object[] { ex2.ToString() });
				throw;
			}
		}

		// Token: 0x060072A7 RID: 29351 RVA: 0x0034CC90 File Offset: 0x0034AE90
		internal static bool IsSideBySideTokenPattern(string token)
		{
			return !string.IsNullOrEmpty(token) && Regex.IsMatch(token, "^\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}$", RegexOptions.Compiled);
		}

		// Token: 0x060072A8 RID: 29352 RVA: 0x0034CCA8 File Offset: 0x0034AEA8
		internal static bool ContainsSideBySideTokenPattern(string token)
		{
			return !string.IsNullOrEmpty(token) && Regex.IsMatch(token, "\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}", RegexOptions.Compiled);
		}

		// Token: 0x1700212F RID: 8495
		// (get) Token: 0x060072A9 RID: 29353 RVA: 0x0034CCC0 File Offset: 0x0034AEC0
		bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060072AA RID: 29354 RVA: 0x0034CCC3 File Offset: 0x0034AEC3
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x17002130 RID: 8496
		// (get) Token: 0x060072AB RID: 29355 RVA: 0x0034CCC6 File Offset: 0x0034AEC6
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x060072AC RID: 29356 RVA: 0x0034CCCA File Offset: 0x0034AECA
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x060072AD RID: 29357 RVA: 0x0034CCD0 File Offset: 0x0034AED0
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 20;
			if (SPWebService.AdministrationService != null && SPWebService.AdministrationService.Id == base.Id)
			{
				info.SetParameter("IsAdministrationService", "true");
				foreach (SPWebApplication spwebApplication in this.WebApplications)
				{
					if (spwebApplication is SPAdministrationWebApplication)
					{
						info.SetParameter("OutboundMailCodePage", spwebApplication.OutboundMailCodePage);
						info.SetParameter("OutboundMailSenderAddress", spwebApplication.OutboundMailSenderAddress);
						info.SetParameter("OutboundMailReplyToAddress", spwebApplication.OutboundMailReplyToAddress);
						if (spwebApplication.OutboundMailServiceInstance != null)
						{
							info.SetParameter("OutboundMailServer", spwebApplication.OutboundMailServiceInstance.Server.Name);
						}
					}
				}
			}
			try
			{
				string text = info.GenerateFileMapping("Features.xml");
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					SPWebApplication.BackupFeatures(this.Features, Path.Combine(info.Location, text));
				}
			}
			catch
			{
				throw;
			}
			info.CurrentProgress = 80;
			return true;
		}

		// Token: 0x060072AE RID: 29358 RVA: 0x0034CE2C File Offset: 0x0034B02C
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x060072AF RID: 29359 RVA: 0x0034CE48 File Offset: 0x0034B048
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.Initializing)
			{
				SPWebService liveWebService = SPWebService.GetLiveWebService(info);
				if (liveWebService == null)
				{
					throw new SPException("Cannot find the Service to attach to");
				}
				if (info.Children != null)
				{
					for (int i = 0; i < info.Children.Count; i++)
					{
						SPBackupRestoreObject spbackupRestoreObject = info.Children[i];
						if (spbackupRestoreObject != null)
						{
							SPPersistedObject sppersistedObject = spbackupRestoreObject.IBackupRestore as SPPersistedObject;
							if (sppersistedObject != null)
							{
								sppersistedObject.ParentId = base.Id;
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060072B0 RID: 29360 RVA: 0x0034CED8 File Offset: 0x0034B0D8
		internal static SPWebService GetLiveWebService(SPRestoreInformation info)
		{
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("IsAdministrationService");
			if (parameterObject != null && parameterObject.Value == "true")
			{
				return SPWebService.AdministrationService;
			}
			return SPWebService.ContentService;
		}

		// Token: 0x060072B1 RID: 29361 RVA: 0x0034CF14 File Offset: 0x0034B114
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPWebService liveWebService = SPWebService.GetLiveWebService(info);
			if (liveWebService == null)
			{
				throw new SPException(SPResource.GetString("RestoreWebServiceLiveServiceNotFound", new object[0]));
			}
			info.MergeSPPersistedObjectState(liveWebService);
			liveWebService.Update();
			info.CurrentProgress = 50;
			SPWebApplication local = SPAdministrationWebApplication.Local;
			if (info.RestoreMethod == SPRestoreMethodType.Overwrite && local != null && liveWebService.Id == SPWebService.AdministrationService.Id)
			{
				bool flag = false;
				string text = info.GetParameter("OutboundMailCodePage");
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						int num = int.Parse(text, CultureInfo.InvariantCulture);
						local.OutboundMailCodePage = num;
						flag = true;
					}
					catch (FormatException)
					{
					}
				}
				text = info.GetParameter("OutboundMailSenderAddress");
				if (!string.IsNullOrEmpty(text))
				{
					local.OutboundMailSenderAddress = text;
					flag = true;
				}
				text = info.GetParameter("OutboundMailReplyToAddress");
				if (!string.IsNullOrEmpty(text))
				{
					local.OutboundMailReplyToAddress = text;
					flag = true;
				}
				SPBackupRestoreParameter parameterObject = info.GetParameterObject("OutboundMailServer");
				try
				{
					if (parameterObject != null && !string.IsNullOrEmpty(parameterObject.Value))
					{
						SPServer spserver = new SPServer(parameterObject.Value);
						spserver = SPFarm.Local.Servers.Ensure(spserver);
						SPOutboundMailServiceInstance spoutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, spserver);
						spoutboundMailServiceInstance.Update(true);
						local.SetOutboundMailServiceInstance(spoutboundMailServiceInstance, true);
					}
				}
				catch (Exception ex)
				{
					string text2 = SPResource.GetString("RestoreWebApplicationCreatingOutboundMailServiceFailed", new object[] { parameterObject.Value }) + "\n\t" + ex.Message;
					info.Log(SPBackupRestoreLogSeverity.Error, text2);
					info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				}
				if (flag)
				{
					local.Update();
				}
			}
			info.CurrentProgress = 80;
			return true;
		}

		// Token: 0x060072B2 RID: 29362 RVA: 0x0034D0EC File Offset: 0x0034B2EC
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPWebService liveWebService = SPWebService.GetLiveWebService(info);
			if (liveWebService == null)
			{
				throw new SPException(SPResource.GetString("RestoreWebServiceLiveServiceNotFound", new object[0]));
			}
			string parameter = info.GetParameter("Features.xml");
			if (!string.IsNullOrEmpty(parameter))
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFeatures", new object[0]));
				Thread.Sleep(10000);
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						SPWebApplication.RestoreFeatures(liveWebService.Features, info, Path.Combine(info.Location, parameter));
					}
				}
				catch
				{
					throw;
				}
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x17002131 RID: 8497
		// (get) Token: 0x060072B3 RID: 29363 RVA: 0x0034D1B8 File Offset: 0x0034B3B8
		// (set) Token: 0x060072B4 RID: 29364 RVA: 0x0034D1C0 File Offset: 0x0034B3C0
		public bool CanSelectForBackup
		{
			get
			{
				return this.m_CanSelectForBackup;
			}
			set
			{
				this.m_CanSelectForBackup = value;
			}
		}

		// Token: 0x17002132 RID: 8498
		// (get) Token: 0x060072B5 RID: 29365 RVA: 0x0034D1C9 File Offset: 0x0034B3C9
		// (set) Token: 0x060072B6 RID: 29366 RVA: 0x0034D1D1 File Offset: 0x0034B3D1
		public bool CanSelectForRestore
		{
			get
			{
				return this.m_CanSelectForRestore;
			}
			set
			{
				this.m_CanSelectForRestore = value;
			}
		}

		// Token: 0x17002133 RID: 8499
		// (get) Token: 0x060072B7 RID: 29367 RVA: 0x0034D1DA File Offset: 0x0034B3DA
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060072B8 RID: 29368 RVA: 0x0034D1E0 File Offset: 0x0034B3E0
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("WssServiceDescription", new object[0]));
			foreach (SPWebApplication spwebApplication in this.WebApplications)
			{
				IBackupRestore backupRestore = spwebApplication;
				if (backupRestore != null)
				{
					backupRestore.AddBackupObjects(spbackupRestoreObject);
					if (spwebApplication is SPAdministrationWebApplication)
					{
						this.CanSelectForBackup = false;
						this.CanSelectForRestore = false;
					}
				}
			}
			foreach (SPServiceInstance spserviceInstance in base.Instances)
			{
				IBackupRestore backupRestore2 = spserviceInstance as IBackupRestore;
				if (backupRestore2 != null)
				{
					backupRestore2.AddBackupObjects(spbackupRestoreObject);
				}
			}
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x060072B9 RID: 29369 RVA: 0x0034D2D8 File Offset: 0x0034B4D8
		protected override void OnDeserialization()
		{
			Dictionary<string, SPDocumentParser> dictionary = new Dictionary<string, SPDocumentParser>(this.m_DocumentParsers, StringComparer.InvariantCultureIgnoreCase);
			this.m_DocumentParsers = dictionary;
			base.OnDeserialization();
			if (this.Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
			{
				this.InitializeSiteCreationProvider();
				this.InitializeExternalSiteMapProvider();
				SPSiteCache.Enabled = this.m_CacheSiteLookup;
				SPRequest.s_CollectStackTraceOnCreate = this.m_CollectSPRequestAllocationCallStacks;
			}
			SPConfigurationDatabase.s_ObjectsInNativeConfigurationCache[base.Id] = true;
		}

		// Token: 0x040041FB RID: 16891
		internal const string WebServiceMembershipUserKeyTypeConfigurationKey = "WebServiceMembershipUserKeyType";

		// Token: 0x040041FC RID: 16892
		private const string s_SideBySideTokenCoreRegExp = "\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}";

		// Token: 0x040041FD RID: 16893
		private const string s_SideBySideTokenRegExp = "^\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}$";

		// Token: 0x040041FE RID: 16894
		private SPWebApplicationCollection m_Applications;

		// Token: 0x040041FF RID: 16895
		private SPApplicationPoolCollection m_ApplicationPools;

		// Token: 0x04004200 RID: 16896
		private static SPPersistedCustomWebTemplateCollection m_GalleryCustomTemplates;

		// Token: 0x04004201 RID: 16897
		private SPWellKnownAppPrincipalCollection m_wellKnownAppPrincipals;

		// Token: 0x04004202 RID: 16898
		private SPFileServiceKnownAppIdCollection m_fileServiceKnownAppIdCollection;

		// Token: 0x04004203 RID: 16899
		internal static bool s_InvalidateNativeCacheOnNextRequest;

		// Token: 0x04004204 RID: 16900
		internal static bool s_InvalidateSiteCachesOnNextRequest;

		// Token: 0x04004205 RID: 16901
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		internal int m_GalleryCustomTemplateRefCount;

		// Token: 0x04004206 RID: 16902
		[Persisted]
		private bool m_CreateActiveDirectoryAccounts;

		// Token: 0x04004207 RID: 16903
		[Persisted]
		private string m_ActiveDirectoryDomain;

		// Token: 0x04004208 RID: 16904
		[Persisted]
		private string m_ActiveDirectoryOrganizationalUnit;

		// Token: 0x04004209 RID: 16905
		[Persisted]
		private bool m_RemoteAdministratorAccessDenied = true;

		// Token: 0x0400420A RID: 16906
		[Persisted]
		private SPContentDatabaseExtensionTypeCollection m_RegisteredDatabaseExtensionTypes;

		// Token: 0x0400420B RID: 16907
		[Persisted]
		private bool m_ViewStateOnServer = true;

		// Token: 0x0400420C RID: 16908
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPDatabaseServiceInstance m_DefaultDatabaseInstance;

		// Token: 0x0400420D RID: 16909
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_DefaultDatabaseUsername;

		// Token: 0x0400420E RID: 16910
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_DefaultDatabasePassword;

		// Token: 0x0400420F RID: 16911
		[Persisted]
		private SPAntivirusSettings m_AntivirusSettings;

		// Token: 0x04004210 RID: 16912
		[Persisted]
		private SPHtmlTransformSettings m_HtmlTransformSettings;

		// Token: 0x04004211 RID: 16913
		[Persisted]
		private bool m_CollectSPRequestAllocationCallStacks;

		// Token: 0x04004212 RID: 16914
		[Persisted]
		private SPQuotaTemplateCollection m_QuotaTemplates;

		// Token: 0x04004213 RID: 16915
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Dictionary<string, SPDocumentParser> m_DocumentParsers;

		// Token: 0x04004214 RID: 16916
		[Persisted]
		private SPWebService.SPFileAlternateStreamProviderDict m_AlternateStreamProviders;

		// Token: 0x04004215 RID: 16917
		[Persisted]
		private ISPLabelProvider m_LabelProvider;

		// Token: 0x04004216 RID: 16918
		[Persisted]
		private Collection<SPWebConfigModification> m_WebConfigModifications;

		// Token: 0x04004217 RID: 16919
		[Persisted]
		private SPIrmSettings m_IrmSettings;

		// Token: 0x04004218 RID: 16920
		[Persisted]
		private SPPrefixCollection m_HostHeaderPrefixes;

		// Token: 0x04004219 RID: 16921
		[Persisted]
		private int m_maxFileFillers = 3;

		// Token: 0x0400421A RID: 16922
		[Persisted]
		private int m_DraintoAbsTimeoutms = 60000;

		// Token: 0x0400421B RID: 16923
		[Persisted]
		private int m_LargeFileChunkSize = 5209920;

		// Token: 0x0400421C RID: 16924
		[Persisted]
		private int m_FileReadChunkSize = 64320;

		// Token: 0x0400421D RID: 16925
		[Persisted]
		private int m_FileWriteChunkSize = 64320;

		// Token: 0x0400421E RID: 16926
		[Persisted]
		private long m_FeatureCacheHighWaterMark = 10485760L;

		// Token: 0x0400421F RID: 16927
		[Persisted]
		private long m_FeatureCacheLowWaterMark = 5242880L;

		// Token: 0x04004220 RID: 16928
		[Persisted]
		private int m_FeatureCacheTrimInterval = 180000;

		// Token: 0x04004221 RID: 16929
		[Persisted]
		private int m_MaxTemplateDocumentSize = 52428800;

		// Token: 0x04004222 RID: 16930
		private int m_MaxMaxTemplateDocumentSize = 524288000;

		// Token: 0x04004223 RID: 16931
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_SiteRedirectionEnabled;

		// Token: 0x04004224 RID: 16932
		[Persisted]
		private int m_WebUpgradeBatchSize = 500;

		// Token: 0x04004225 RID: 16933
		[Persisted]
		private bool m_ShowUserNameOnAccessDenied = true;

		// Token: 0x04004226 RID: 16934
		[Persisted]
		private int m_TokenTimeoutMinutes = 1440;

		// Token: 0x04004227 RID: 16935
		[Persisted]
		private int m_DynamicClaimCacheTimeoutMinutes = 5;

		// Token: 0x04004228 RID: 16936
		[Persisted]
		internal bool m_ScopeEveryoneToSiteCollectionOnly;

		// Token: 0x04004229 RID: 16937
		[Persisted]
		private string m_DiscoPage = "spdisco.aspx";

		// Token: 0x0400422A RID: 16938
		[Persisted]
		internal bool m_DFWPAutoRefreshEnabled = true;

		// Token: 0x0400422B RID: 16939
		[Persisted]
		private int m_WorkflowCPUThrottle = 70;

		// Token: 0x0400422C RID: 16940
		[Persisted]
		private int m_WorkflowTimerJobCPUThrottle = 70;

		// Token: 0x0400422D RID: 16941
		[Persisted]
		private int m_WorkflowEventDeliveryBatchSize = 100;

		// Token: 0x0400422E RID: 16942
		[Persisted]
		private int m_WorkflowEventDeliveryThrottle = 15;

		// Token: 0x0400422F RID: 16943
		[Persisted]
		private int m_WorkflowTimeoutMinutes = 5;

		// Token: 0x04004230 RID: 16944
		[Persisted]
		private int m_WorkItemEventDeliveryBatchSize = 100;

		// Token: 0x04004231 RID: 16945
		[Persisted]
		private int m_WorkItemEventDeliveryThrottle;

		// Token: 0x04004232 RID: 16946
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPMembershipUserKeyType m_MembershipUserKeyType;

		// Token: 0x04004233 RID: 16947
		[Persisted]
		private bool m_VhresultEnabled = true;

		// Token: 0x04004234 RID: 16948
		[Persisted]
		private bool m_LockOrderEnabled;

		// Token: 0x04004235 RID: 16949
		[Persisted]
		private bool m_RefCountTrackingEnabled = true;

		// Token: 0x04004236 RID: 16950
		[Persisted]
		private bool m_RefCountCallStackTrackingEnabled;

		// Token: 0x04004237 RID: 16951
		[Persisted]
		private bool m_RefCountTrackingAutoReleaseEnabled = true;

		// Token: 0x04004238 RID: 16952
		[Persisted]
		private int m_RefCountTrackingMaxCallStacks = 32;

		// Token: 0x04004239 RID: 16953
		[Persisted]
		private string m_AlternateContentEditorScript = "";

		// Token: 0x0400423A RID: 16954
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Type m_SiteCreationProviderType;

		// Token: 0x0400423B RID: 16955
		private SPSiteCreationProvider m_SiteCreationProviderInstance;

		// Token: 0x0400423C RID: 16956
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Type m_ExternalSiteMapProviderType;

		// Token: 0x0400423D RID: 16957
		private SPSiteLookupProvider m_ExternalSiteMapProviderInstance;

		// Token: 0x0400423E RID: 16958
		[Persisted]
		private SPRestrictedObjectModel m_RestrictedObjectModel;

		// Token: 0x0400423F RID: 16959
		[Persisted]
		private SPClientRequestServiceSettings m_ClientRequestServiceSettings;

		// Token: 0x04004240 RID: 16960
		[Persisted]
		private SPRemoteEventServiceSettings m_RemoteEventServiceSettings;

		// Token: 0x04004241 RID: 16961
		[Persisted]
		private Dictionary<string, SPWcfServiceSettings> m_WcfServiceSettings;

		// Token: 0x04004242 RID: 16962
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_OnlineHelpEnabled = true;

		// Token: 0x04004243 RID: 16963
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPExternalApplicationSettings m_ExternalApplicationSettings;

		// Token: 0x04004244 RID: 16964
		[Persisted]
		private bool m_declarativeWorkflowAutostartOnEmailEnabled;

		// Token: 0x04004245 RID: 16965
		[Persisted]
		private bool m_CacheSiteLookup = true;

		// Token: 0x04004246 RID: 16966
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_BrowserSqmEnabled = true;

		// Token: 0x04004247 RID: 16967
		[Persisted]
		private bool m_DisableCoauthoring;

		// Token: 0x04004248 RID: 16968
		[Persisted]
		private int m_CoauthoringMaxAuthors = 99;

		// Token: 0x04004249 RID: 16969
		[Persisted]
		private int m_CoauthoringVersionPeriod = 30;

		// Token: 0x0400424A RID: 16970
		[Persisted]
		private bool m_allowAggregationCalendar = true;

		// Token: 0x0400424B RID: 16971
		[Persisted]
		private TimeSpan m_SMTPTimeout = TimeSpan.FromSeconds(90.0);

		// Token: 0x0400424C RID: 16972
		[Persisted]
		private bool m_ManageAxdScripts = true;

		// Token: 0x0400424D RID: 16973
		[Persisted]
		private uint m_ResourceTag;

		// Token: 0x0400424E RID: 16974
		[Persisted]
		private bool m_EnableAjaxBundling = true;

		// Token: 0x0400424F RID: 16975
		[Persisted]
		private bool m_EnableCdn;

		// Token: 0x04004250 RID: 16976
		[Persisted]
		private string m_cdnPrefix = string.Empty;

		// Token: 0x04004251 RID: 16977
		[Persisted]
		private bool m_EnableSideBySide;

		// Token: 0x04004252 RID: 16978
		[Persisted]
		private string m_SideBySideToken = string.Empty;

		// Token: 0x04004253 RID: 16979
		[Persisted]
		private string m_AppCacheToken = string.Empty;

		// Token: 0x04004254 RID: 16980
		[Persisted]
		private int m_ImagingDownloadSizeLimit = 57671680;

		// Token: 0x04004255 RID: 16981
		[Persisted]
		private bool m_EnableHostHeaderSiteBasedSchemeSelection;

		// Token: 0x04004256 RID: 16982
		[Persisted]
		private SPRequestRoutingMode m_RequestRoutingMode = SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl;

		// Token: 0x04004257 RID: 16983
		[Persisted]
		private bool m_bSupportMultipleAppDomains;

		// Token: 0x04004258 RID: 16984
		[Persisted]
		private bool m_fPeoplePickerSearchInMultipleForests;

		// Token: 0x04004259 RID: 16985
		[Persisted]
		private string m_PeoplePickerSearchReplicatedMasterSIDPropertyName = "msexchmasteraccountsid";

		// Token: 0x0400425A RID: 16986
		[Persisted]
		private SPPeoplePickerSearchActiveDirectoryDomain m_IncomingEmailAccountToModifyAD;

		// Token: 0x0400425B RID: 16987
		[Persisted]
		private int m_MaxListsAccessedByApp;

		// Token: 0x0400425C RID: 16988
		[Persisted]
		private int m_CorporateCuratedGalleryAppQueryInterval = 1800;

		// Token: 0x0400425D RID: 16989
		[Persisted]
		private SPBackgroundFileSyncThrottlingSettings m_backgroundFileSyncSettings;

		// Token: 0x0400425E RID: 16990
		[Persisted]
		private SPFileNotFoundErrorThrottlingSettings m_fileNotFoundErrorThrottlingSettings;

		// Token: 0x0400425F RID: 16991
		[Persisted]
		private bool m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;

		// Token: 0x04004260 RID: 16992
		[Persisted]
		private int m_DenyPermissionsMaskRefreshInMinutes = 1440;

		// Token: 0x04004261 RID: 16993
		[Persisted]
		private int m_SiteSubscriptionCacheRefreshInMinutes = 60;

		// Token: 0x04004262 RID: 16994
		[Persisted]
		private int m_PersonalSiteQuotaRefreshInMinutes = 1440;

		// Token: 0x04004263 RID: 16995
		[Persisted]
		private bool m_UserAccountDirectoryPathIsImmutable;

		// Token: 0x04004264 RID: 16996
		[Persisted]
		private HashSet<string> m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);

		// Token: 0x04004265 RID: 16997
		[Persisted]
		private SPSiteMasterMode m_SiteMasterMode = SPSiteMasterMode.On;

		// Token: 0x04004266 RID: 16998
		[Persisted]
		private uint m_SiteMasterValidationIntervalInHours = 24U;

		// Token: 0x04004267 RID: 16999
		[Persisted]
		private bool m_DefaultActivateOnSiteMasterValue;

		// Token: 0x04004268 RID: 17000
		[Persisted]
		private SPSiteMapDatabase m_SiteMapDatabase;

		// Token: 0x04004269 RID: 17001
		[Persisted]
		private string m_O365CommunityUrl = "http://community.office365.com/{0}/default.aspx";

		// Token: 0x0400426A RID: 17002
		[Persisted]
		private string m_OfficeSupportUrl = "http://office.microsoft.com/{0}/support";

		// Token: 0x0400426B RID: 17003
		[Persisted]
		private string m_CommunitySearchUrl = "https://communitysearch-public.sharepoint.com";

		// Token: 0x0400426C RID: 17004
		private bool m_IsPrebaked;

		// Token: 0x0400426D RID: 17005
		internal SqlConnectionStringBuilder m_SiteMapDatabaseConnectionString;

		// Token: 0x0400426E RID: 17006
		[Persisted]
		private uint m_MaxTenantStoreValueLength = 100000U;

		// Token: 0x0400426F RID: 17007
		[Persisted]
		private uint m_MaxSiteSubscriptionSettingsValueLength = 5000U;

		// Token: 0x04004270 RID: 17008
		[Persisted]
		private string m_DefaultAuditLogTrimmingCallout;

		// Token: 0x04004271 RID: 17009
		[Persisted]
		private SPFileStoreSettings m_SPFileStoreSettings;

		// Token: 0x04004272 RID: 17010
		[Persisted]
		private SPTimerServiceDatabase m_TimerServiceDatabase;

		// Token: 0x04004273 RID: 17011
		[Persisted]
		private int m_TransmitBufferSize = 1048576;

		// Token: 0x04004274 RID: 17012
		private static Guid s_cdnSxSConfigLoggingKillSwitch = new Guid("8184E8E0-D223-481A-84E7-88703A9550DF");

		// Token: 0x04004275 RID: 17013
		internal SqlConnectionStringBuilder m_TimerServiceDatabaseConnectionString;

		// Token: 0x04004276 RID: 17014
		private bool m_CanSelectForBackup = true;

		// Token: 0x04004277 RID: 17015
		private bool m_CanSelectForRestore = true;

		// Token: 0x02000A79 RID: 2681
		private class SPFileAlternateStreamProviderDict : SPDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider>
		{
			// Token: 0x060072BB RID: 29371 RVA: 0x0034D35A File Offset: 0x0034B55A
			public SPFileAlternateStreamProviderDict()
				: base(new SPAlternateStreamProviderKey.SPAlternateStreamProviderKeyComparer())
			{
			}

			// Token: 0x060072BC RID: 29372 RVA: 0x0034D368 File Offset: 0x0034B568
			public override void Validate(SPAlternateStreamProviderKey key, SPAlternateStreamProvider value)
			{
				if (key == null || key.Extension == null || key.StreamType == null)
				{
					throw new ArgumentException("key");
				}
				if (PartitionDefinition.Get(key.StreamType) == null)
				{
					throw new ArgumentException("key StreamType");
				}
				if (value == null || value.AssemblyName == null || value.TypeName == null)
				{
					throw new ArgumentException("value");
				}
				base.Validate(key, value);
			}
		}

		// Token: 0x02000A7A RID: 2682
		internal static class SPWellKnownAppPrincipals
		{
			// Token: 0x04004278 RID: 17016
			internal const string ExchangeAppPrincipalId = "00000002-0000-0ff1-ce00-000000000000";

			// Token: 0x04004279 RID: 17017
			internal const string ExchangeAppPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

			// Token: 0x0400427A RID: 17018
			internal const string CrmClientId = "00000007-0000-0000-c000-000000000000";

			// Token: 0x0400427B RID: 17019
			internal const string CrmPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

			// Token: 0x0400427C RID: 17020
			internal const string O365PortalClientId = "00000006-0000-0ff1-ce00-000000000000";

			// Token: 0x0400427D RID: 17021
			internal const string O365PortalPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Manage\" /></AppPermissionRequests>";

			// Token: 0x0400427E RID: 17022
			internal const string WacClientId = "67e3df25-268a-4324-a550-0de1c7f97287";

			// Token: 0x0400427F RID: 17023
			internal const string WacPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"Write\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

			// Token: 0x04004280 RID: 17024
			internal const string DynamicsAXClientId = "00000015-0000-0000-c000-000000000000";

			// Token: 0x04004281 RID: 17025
			internal const string DynamicsAXPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

			// Token: 0x04004282 RID: 17026
			internal const string EopClientId = "00000007-0000-0ff1-ce00-000000000000";

			// Token: 0x04004283 RID: 17027
			internal const string EopPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

			// Token: 0x04004284 RID: 17028
			internal const string OneNoteClientId = "2d4d3d8e-2be3-4bef-9f87-7875a61c29de";

			// Token: 0x04004285 RID: 17029
			internal const string OneNotePermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

			// Token: 0x04004286 RID: 17030
			internal const string YammerClientId = "00000005-0000-0ff1-ce00-000000000000";

			// Token: 0x04004287 RID: 17031
			internal const string YammerPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /></AppPermissionRequests>";

			// Token: 0x04004288 RID: 17032
			internal const string ComplianceCenterClientId = "80ccca67-54bd-44ab-8625-4b79c4dc7775";

			// Token: 0x04004289 RID: 17033
			internal const string ComplianceCenterPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/taxonomy\" Right=\"Read\" /></AppPermissionRequests>";

			// Token: 0x0400428A RID: 17034
			internal const string GraphAggregatorClientId = "00000003-0000-0000-c000-000000000000";

			// Token: 0x0400428B RID: 17035
			internal const string LyncClientId = "00000004-0000-0ff1-ce00-000000000000";

			// Token: 0x0400428C RID: 17036
			internal const string LyncPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

			// Token: 0x0400428D RID: 17037
			internal const string PowerBIClientId = "00000009-0000-0000-c000-000000000000";

			// Token: 0x0400428E RID: 17038
			internal const string PowerBIFairfaxClientId = "fc4979e5-0aa5-429f-b13a-5d1365be5566";

			// Token: 0x0400428F RID: 17039
			internal const string PowerBIPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

			// Token: 0x04004290 RID: 17040
			internal const string OutlookClientId = "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21";
		}
	}
}
