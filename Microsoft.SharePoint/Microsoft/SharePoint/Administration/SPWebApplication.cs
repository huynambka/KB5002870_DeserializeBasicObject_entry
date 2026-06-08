using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.PrincipalMigration;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A64 RID: 2660
	[Guid("113FB569-7520-4651-8FC4-E9F4F5887618")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebApplication : SPPersistedUpgradableObject, IBackupRestore, IMigratable
	{
		// Token: 0x17001F7F RID: 8063
		// (get) Token: 0x06006ED9 RID: 28377 RVA: 0x0033B00C File Offset: 0x0033920C
		protected internal virtual string[] DatabaseRoles
		{
			get
			{
				return new string[] { "RootContent", "Content" };
			}
		}

		// Token: 0x17001F80 RID: 8064
		// (get) Token: 0x06006EDA RID: 28378 RVA: 0x0033B034 File Offset: 0x00339234
		internal bool IsPrebaked
		{
			get
			{
				bool flag = base.Farm.InitializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", string.Empty).Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase);
				this.m_IsPrebaked = base.Farm.InitializationSettings.GetValueOrDefault<bool>("IsPrebakedEnabled", false) && flag;
				return this.m_IsPrebaked;
			}
		}

		// Token: 0x17001F81 RID: 8065
		// (get) Token: 0x06006EDB RID: 28379 RVA: 0x0033B08F File Offset: 0x0033928F
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x17001F82 RID: 8066
		// (get) Token: 0x06006EDC RID: 28380 RVA: 0x0033B09C File Offset: 0x0033929C
		private Dictionary<string, string> SecurityWebPartDetails
		{
			get
			{
				return this.m_SecurityWebPartDetails.Value;
			}
		}

		// Token: 0x17001F83 RID: 8067
		// (get) Token: 0x06006EDD RID: 28381 RVA: 0x0033B0A9 File Offset: 0x003392A9
		public Dictionary<SPUrlZone, List<Uri>> SiteDataServers
		{
			get
			{
				if (this.m_siteDataServers == null)
				{
					this.m_siteDataServers = new Dictionary<SPUrlZone, List<Uri>>();
				}
				return this.m_siteDataServers;
			}
		}

		// Token: 0x17001F84 RID: 8068
		// (get) Token: 0x06006EDE RID: 28382 RVA: 0x0033B0C4 File Offset: 0x003392C4
		public Dictionary<SPUrlZone, SPIisSettings> IisSettings
		{
			get
			{
				return this.m_IisSettings;
			}
		}

		// Token: 0x17001F85 RID: 8069
		// (get) Token: 0x06006EDF RID: 28383 RVA: 0x0033B0CC File Offset: 0x003392CC
		// (set) Token: 0x06006EE0 RID: 28384 RVA: 0x0033B0D4 File Offset: 0x003392D4
		public SPApplicationPool ApplicationPool
		{
			get
			{
				return this.m_ApplicationPool;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (base.WasCreated)
				{
					if (this.m_FormerAppPoolUsername == null && this.m_ApplicationPool != null)
					{
						this.m_FormerAppPoolUsername = this.m_ApplicationPool.Username;
					}
					this.m_IsAppPoolPasswordSet = true;
				}
				this.m_ApplicationPool = value;
			}
		}

		// Token: 0x06006EE1 RID: 28385 RVA: 0x0033B144 File Offset: 0x00339344
		public void RenameApplicationPool(string newName)
		{
			SPApplicationPool applicationPool = this.ApplicationPool;
			this.ApplicationPool = new SPApplicationPool(newName, this.WebService);
			this.ApplicationPool.CurrentIdentityType = applicationPool.CurrentIdentityType;
			if (applicationPool.CurrentIdentityType == IdentityType.SpecificUser)
			{
				this.ApplicationPool.ManagedAccount = applicationPool.ManagedAccount;
			}
			this.ApplicationPool.IsCredentialUpdateEnabled = applicationPool.IsCredentialUpdateEnabled;
			this.ApplicationPool.IsCredentialDeploymentEnabled = applicationPool.IsCredentialDeploymentEnabled;
			this.ApplicationPool.Update();
			this.Update();
			this.ProvisionGlobally();
			SPPersistedDependencyCollection<SPPersistedObject> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPPersistedObject>(applicationPool);
			if (sppersistedDependencyCollection.Count == 0)
			{
				applicationPool.UnprovisionGlobally();
			}
		}

		// Token: 0x17001F86 RID: 8070
		// (get) Token: 0x06006EE2 RID: 28386 RVA: 0x0033B1E3 File Offset: 0x003393E3
		public SPWebService WebService
		{
			get
			{
				return base.Parent as SPWebService;
			}
		}

		// Token: 0x17001F87 RID: 8071
		// (get) Token: 0x06006EE3 RID: 28387 RVA: 0x0033B1F0 File Offset: 0x003393F0
		public SPAlternateUrlCollection AlternateUrls
		{
			get
			{
				return this.m_AlternateUrlCollection;
			}
		}

		// Token: 0x17001F88 RID: 8072
		// (get) Token: 0x06006EE4 RID: 28388 RVA: 0x0033B1F8 File Offset: 0x003393F8
		internal SPAppDomainCollection AppDomains
		{
			get
			{
				if (this.m_AppDomainCollection == null)
				{
					this.m_AppDomainCollection = new SPAppDomainCollection(this);
				}
				return this.m_AppDomainCollection;
			}
		}

		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x06006EE5 RID: 28389 RVA: 0x0033B214 File Offset: 0x00339414
		// (set) Token: 0x06006EE6 RID: 28390 RVA: 0x0033B21C File Offset: 0x0033941C
		public bool SafeCheckSensitiveProperty
		{
			get
			{
				return this.m_safeCheckSensitiveProperty;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_safeCheckSensitiveProperty = value;
			}
		}

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x06006EE7 RID: 28391 RVA: 0x0033B248 File Offset: 0x00339448
		// (set) Token: 0x06006EE8 RID: 28392 RVA: 0x0033B250 File Offset: 0x00339450
		public bool AlwaysProcessDocuments
		{
			get
			{
				return this.m_AlwaysProcessDocuments;
			}
			set
			{
				this.m_AlwaysProcessDocuments = value;
			}
		}

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x06006EE9 RID: 28393 RVA: 0x0033B25C File Offset: 0x0033945C
		protected virtual DirectoryInfo[] LocalPaths
		{
			get
			{
				List<DirectoryInfo> list = new List<DirectoryInfo>();
				foreach (SPIisWebSite spiisWebSite in this.GetLocalIisWebSites())
				{
					using (spiisWebSite)
					{
						list.Add(spiisWebSite.GetRootVirtualDirectoryPhysicalPath());
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x06006EEA RID: 28394 RVA: 0x0033B2DC File Offset: 0x003394DC
		public virtual string DefaultServerComment
		{
			get
			{
				return SPConstants.AllUnassignedWebSiteHostName;
			}
		}

		// Token: 0x06006EEB RID: 28395 RVA: 0x0033B2E4 File Offset: 0x003394E4
		private static SPVolatileCache<Guid, SPWebApplication> AcquireAlternateUrlCache(SPFarm farm)
		{
			SPVolatileCache<Guid, SPWebApplication> spvolatileCache = SPWebApplication.s_AlternateUrlCache;
			if (spvolatileCache == null)
			{
				spvolatileCache = new SPVolatileCache<Guid, SPWebApplication>("Web Application Lookup Cache");
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(farm);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						Guid id = spwebApplication.AlternateUrls.Id;
						spvolatileCache[id] = spwebApplication;
					}
				}
				SPWebApplication.s_AlternateUrlCache = spvolatileCache;
			}
			return spvolatileCache;
		}

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x06006EEC RID: 28396 RVA: 0x0033B3A0 File Offset: 0x003395A0
		public Collection<SPWebConfigModification> WebConfigModifications
		{
			get
			{
				return this.m_WebConfigModifications;
			}
		}

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x06006EED RID: 28397 RVA: 0x0033B3A8 File Offset: 0x003395A8
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("WebApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x06006EEE RID: 28398 RVA: 0x0033B3BA File Offset: 0x003395BA
		public SPContentDatabaseCollection ContentDatabases
		{
			get
			{
				return this.m_ContentDatabases;
			}
		}

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x06006EEF RID: 28399 RVA: 0x0033B3C2 File Offset: 0x003395C2
		// (set) Token: 0x06006EF0 RID: 28400 RVA: 0x0033B3CD File Offset: 0x003395CD
		public bool PolicyLoggingEnabled
		{
			get
			{
				return !this.m_bDisablePolicyLogging;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bDisablePolicyLogging = !value;
			}
		}

		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x06006EF1 RID: 28401 RVA: 0x0033B3FC File Offset: 0x003395FC
		// (set) Token: 0x06006EF2 RID: 28402 RVA: 0x0033B404 File Offset: 0x00339604
		public bool SelfServiceSiteCreationEnabled
		{
			get
			{
				return this.m_SelfServiceSiteCreationEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SelfServiceSiteCreationEnabled = value;
			}
		}

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x06006EF3 RID: 28403 RVA: 0x0033B430 File Offset: 0x00339630
		// (set) Token: 0x06006EF4 RID: 28404 RVA: 0x0033B438 File Offset: 0x00339638
		public bool SelfServiceSiteCreationOnlineEnabled
		{
			get
			{
				return this.m_SelfServiceSiteCreationOnlineEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SelfServiceSiteCreationOnlineEnabled = value;
			}
		}

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x06006EF5 RID: 28405 RVA: 0x0033B464 File Offset: 0x00339664
		// (set) Token: 0x06006EF6 RID: 28406 RVA: 0x0033B46C File Offset: 0x0033966C
		public SiteCreationUserExperienceVersion SiteCreationUserExperienceVersion
		{
			get
			{
				return this.m_SiteCreationUserExperienceVersion;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SiteCreationUserExperienceVersion = value;
			}
		}

		// Token: 0x17001F94 RID: 8084
		// (get) Token: 0x06006EF7 RID: 28407 RVA: 0x0033B498 File Offset: 0x00339698
		// (set) Token: 0x06006EF8 RID: 28408 RVA: 0x0033B4A0 File Offset: 0x003396A0
		public bool ShowNewGroupMenuItem
		{
			get
			{
				return this.m_ShowNewGroupMenuItem;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ShowNewGroupMenuItem = value;
			}
		}

		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x06006EF9 RID: 28409 RVA: 0x0033B4CC File Offset: 0x003396CC
		// (set) Token: 0x06006EFA RID: 28410 RVA: 0x0033B4D4 File Offset: 0x003396D4
		public bool ShowStartASiteMenuItem
		{
			get
			{
				return this.m_ShowStartASiteMenuItem;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ShowStartASiteMenuItem = value;
			}
		}

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x06006EFB RID: 28411 RVA: 0x0033B500 File Offset: 0x00339700
		// (set) Token: 0x06006EFC RID: 28412 RVA: 0x0033B508 File Offset: 0x00339708
		public string SelfServiceSiteCustomFormUrl
		{
			get
			{
				return this.m_SelfServiceSiteCustomFormUrl;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				Uri uri = null;
				if (!string.IsNullOrEmpty(value))
				{
					if (Uri.TryCreate(value, UriKind.Absolute, out uri))
					{
						if (!string.Equals(uri.Scheme, "http", StringComparison.OrdinalIgnoreCase) && !string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
						{
							throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
						}
					}
					else if (!Uri.TryCreate(value, UriKind.Relative, out uri) || !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
					}
				}
				this.m_SelfServiceSiteCustomFormUrl = value;
			}
		}

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x06006EFD RID: 28413 RVA: 0x0033B5C4 File Offset: 0x003397C4
		// (set) Token: 0x06006EFE RID: 28414 RVA: 0x0033B5CC File Offset: 0x003397CC
		public bool SelfServiceCreateIndividualSite
		{
			get
			{
				return this.m_SelfServiceCreateIndividualSite;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				this.m_SelfServiceCreateIndividualSite = value;
			}
		}

		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x06006EFF RID: 28415 RVA: 0x0033B5FD File Offset: 0x003397FD
		// (set) Token: 0x06006F00 RID: 28416 RVA: 0x0033B605 File Offset: 0x00339805
		public string SelfServiceCreationManagedPath
		{
			get
			{
				return this.m_SelfServiceCreationManagedPath;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				this.m_SelfServiceCreationManagedPath = value;
			}
		}

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x06006F01 RID: 28417 RVA: 0x0033B636 File Offset: 0x00339836
		// (set) Token: 0x06006F02 RID: 28418 RVA: 0x0033B63E File Offset: 0x0033983E
		public string SelfServiceCreationAlternateUrl
		{
			get
			{
				return this.m_SelfServiceCreationAlternateUrl;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				this.m_SelfServiceCreationAlternateUrl = value;
			}
		}

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x06006F03 RID: 28419 RVA: 0x0033B66F File Offset: 0x0033986F
		// (set) Token: 0x06006F04 RID: 28420 RVA: 0x0033B678 File Offset: 0x00339878
		public string SelfServiceCreationParentSiteUrl
		{
			get
			{
				return this.m_SelfServiceCreationParentSiteUrl;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				if (value != null)
				{
					Uri uri = null;
					if (!Uri.TryCreate(value, UriKind.Relative, out uri) || !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
					}
				}
				this.m_SelfServiceCreationParentSiteUrl = value;
			}
		}

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x06006F05 RID: 28421 RVA: 0x0033B6E8 File Offset: 0x003398E8
		// (set) Token: 0x06006F06 RID: 28422 RVA: 0x0033B6F0 File Offset: 0x003398F0
		public string SelfServiceCreationQuotaTemplate
		{
			get
			{
				return this.m_SelfServiceCreationQuotaTemplate;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
				}
				this.m_SelfServiceCreationQuotaTemplate = value;
			}
		}

		// Token: 0x06006F07 RID: 28423 RVA: 0x0033B724 File Offset: 0x00339924
		public string GetSelfServiceCreationPageUrl(SPWeb contextWeb)
		{
			string text = string.Empty;
			string selfServiceSiteCustomFormUrl = this.SelfServiceSiteCustomFormUrl;
			if (string.IsNullOrEmpty(selfServiceSiteCustomFormUrl))
			{
				text = SPUrlUtility.CombineUrl(contextWeb.ServerRelativeUrl, "/_layouts/15/SelfServiceCreate.aspx");
			}
			else
			{
				text = selfServiceSiteCustomFormUrl;
			}
			return text;
		}

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x06006F08 RID: 28424 RVA: 0x0033B75C File Offset: 0x0033995C
		// (set) Token: 0x06006F09 RID: 28425 RVA: 0x0033B764 File Offset: 0x00339964
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool IsPaired { get; set; }

		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x06006F0A RID: 28426 RVA: 0x0033B76D File Offset: 0x0033996D
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool CanMigrate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001F9E RID: 8094
		// (get) Token: 0x06006F0B RID: 28427 RVA: 0x0033B770 File Offset: 0x00339970
		public SPFeatureCollection Features
		{
			get
			{
				return new SPFeatureCollection(this);
			}
		}

		// Token: 0x17001F9F RID: 8095
		// (get) Token: 0x06006F0C RID: 28428 RVA: 0x0033B778 File Offset: 0x00339978
		// (set) Token: 0x06006F0D RID: 28429 RVA: 0x0033B780 File Offset: 0x00339980
		public int PingProcessDelay
		{
			get
			{
				return this.s_PingProcessDelay;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.s_PingProcessDelay = value;
			}
		}

		// Token: 0x17001FA0 RID: 8096
		// (get) Token: 0x06006F0E RID: 28430 RVA: 0x0033B7AC File Offset: 0x003399AC
		// (set) Token: 0x06006F0F RID: 28431 RVA: 0x0033B7B4 File Offset: 0x003399B4
		public string PingTimeAvailable
		{
			get
			{
				return this.s_PingTimeAvailable;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.s_PingTimeAvailable = value;
			}
		}

		// Token: 0x17001FA1 RID: 8097
		// (get) Token: 0x06006F10 RID: 28432 RVA: 0x0033B7E0 File Offset: 0x003399E0
		// (set) Token: 0x06006F11 RID: 28433 RVA: 0x0033B7E8 File Offset: 0x003399E8
		public string PingWarmupPage
		{
			get
			{
				return this.s_PingWarmupPage;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.s_PingWarmupPage = value;
			}
		}

		// Token: 0x17001FA2 RID: 8098
		// (get) Token: 0x06006F12 RID: 28434 RVA: 0x0033B814 File Offset: 0x00339A14
		internal static bool IsSpo
		{
			get
			{
				if (SPWebApplication.s_IsSpo == null)
				{
					SPWebApplication.s_IsSpo = new bool?(SPGlobal.IsSPO);
				}
				return SPWebApplication.s_IsSpo.Value;
			}
		}

		// Token: 0x06006F13 RID: 28435 RVA: 0x0033B83C File Offset: 0x00339A3C
		private SPFeatureScope GetFeatureScope(Guid featureId, int compatibilityLevel)
		{
			SPFeatureDefinition spfeatureDefinition = base.Farm.FeatureDefinitions[featureId, compatibilityLevel];
			if (null == spfeatureDefinition)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", new object[] { featureId.ToString() }));
			}
			SPFeatureScope scope = spfeatureDefinition.Scope;
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope && SPFeatureScope.WebApplication != scope)
			{
				throw new SPException(SPResource.GetString("FarmScopedFeaturesNotSupported", new object[0]));
			}
			return scope;
		}

		// Token: 0x06006F14 RID: 28436 RVA: 0x0033B8B8 File Offset: 0x00339AB8
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId, 15);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
			IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06006F15 RID: 28437 RVA: 0x0033B8E8 File Offset: 0x00339AE8
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId, 15);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
			IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06006F16 RID: 28438 RVA: 0x0033B918 File Offset: 0x00339B18
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId, 15);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06006F17 RID: 28439 RVA: 0x0033B948 File Offset: 0x00339B48
		public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
		{
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope && SPFeatureScope.WebApplication != scope)
			{
				throw new SPException(SPResource.GetString("FarmScopedFeaturesNotSupported", new object[0]));
			}
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x17001FA3 RID: 8099
		// (get) Token: 0x06006F18 RID: 28440 RVA: 0x0033B98E File Offset: 0x00339B8E
		// (set) Token: 0x06006F19 RID: 28441 RVA: 0x0033B99E File Offset: 0x00339B9E
		public TimeSpan EventLogRetentionPeriod
		{
			get
			{
				return new TimeSpan(this.m_EventLogRetentionPeriod, 0, 0, 0);
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_EventLogRetentionPeriod = value.Days;
			}
		}

		// Token: 0x17001FA4 RID: 8100
		// (get) Token: 0x06006F1A RID: 28442 RVA: 0x0033B9D0 File Offset: 0x00339BD0
		// (set) Token: 0x06006F1B RID: 28443 RVA: 0x0033B9E0 File Offset: 0x00339BE0
		public TimeSpan ChangeLogRetentionPeriod
		{
			get
			{
				return new TimeSpan(this.m_ChangeLogRetentionPeriod, 0, 0, 0);
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ChangeLogRetentionPeriod = value.Days;
			}
		}

		// Token: 0x17001FA5 RID: 8101
		// (get) Token: 0x06006F1C RID: 28444 RVA: 0x0033BA12 File Offset: 0x00339C12
		// (set) Token: 0x06006F1D RID: 28445 RVA: 0x0033BA1A File Offset: 0x00339C1A
		public bool DocumentLibraryCalloutOfficeWebAppPreviewersDisabled
		{
			get
			{
				return this.m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;
			}
			set
			{
				this.m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled = value;
			}
		}

		// Token: 0x17001FA6 RID: 8102
		// (get) Token: 0x06006F1E RID: 28446 RVA: 0x0033BA23 File Offset: 0x00339C23
		// (set) Token: 0x06006F1F RID: 28447 RVA: 0x0033BA2B File Offset: 0x00339C2B
		public bool ChangeLogExpirationEnabled
		{
			get
			{
				return this.m_ChangeLogExpirationEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ChangeLogExpirationEnabled = value;
			}
		}

		// Token: 0x17001FA7 RID: 8103
		// (get) Token: 0x06006F20 RID: 28448 RVA: 0x0033BA57 File Offset: 0x00339C57
		// (set) Token: 0x06006F21 RID: 28449 RVA: 0x0033BA5F File Offset: 0x00339C5F
		public bool AlertsEnabled
		{
			get
			{
				return this.m_AlertsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AlertsEnabled = value;
			}
		}

		// Token: 0x17001FA8 RID: 8104
		// (get) Token: 0x06006F22 RID: 28450 RVA: 0x0033BA8B File Offset: 0x00339C8B
		// (set) Token: 0x06006F23 RID: 28451 RVA: 0x0033BA93 File Offset: 0x00339C93
		public bool AlertsLimited
		{
			get
			{
				return this.m_AlertsLimited;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AlertsLimited = value;
			}
		}

		// Token: 0x17001FA9 RID: 8105
		// (get) Token: 0x06006F24 RID: 28452 RVA: 0x0033BABF File Offset: 0x00339CBF
		// (set) Token: 0x06006F25 RID: 28453 RVA: 0x0033BAC7 File Offset: 0x00339CC7
		public int AlertsMaximum
		{
			get
			{
				return this.m_AlertsMaximum;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AlertsMaximum = value;
			}
		}

		// Token: 0x17001FAA RID: 8106
		// (get) Token: 0x06006F26 RID: 28454 RVA: 0x0033BAF3 File Offset: 0x00339CF3
		// (set) Token: 0x06006F27 RID: 28455 RVA: 0x0033BAFB File Offset: 0x00339CFB
		public bool UseExternalUrlZoneForAlerts
		{
			get
			{
				return this.m_useExternalUrlZoneForAlerts;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_useExternalUrlZoneForAlerts = value;
			}
		}

		// Token: 0x17001FAB RID: 8107
		// (get) Token: 0x06006F28 RID: 28456 RVA: 0x0033BB27 File Offset: 0x00339D27
		// (set) Token: 0x06006F29 RID: 28457 RVA: 0x0033BB2B File Offset: 0x00339D2B
		[Obsolete("Use MaximumFileSize instead.")]
		public long MaxSizePerCellStorageOperation
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		// Token: 0x17001FAC RID: 8108
		// (get) Token: 0x06006F2A RID: 28458 RVA: 0x0033BB2D File Offset: 0x00339D2D
		// (set) Token: 0x06006F2B RID: 28459 RVA: 0x0033BB3A File Offset: 0x00339D3A
		public uint MaxItemsPerThrottledOperation
		{
			get
			{
				return this.LargeListThrottleSettings.MaximumResultSet;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.MaximumResultSet = value;
			}
		}

		// Token: 0x17001FAD RID: 8109
		// (get) Token: 0x06006F2C RID: 28460 RVA: 0x0033BB6C File Offset: 0x00339D6C
		internal uint MaxItemsPerFieldIndexOperation
		{
			get
			{
				uint maxItemsPerThrottledOperation = this.MaxItemsPerThrottledOperation;
				uint num = 5000U;
				return Math.Max(4U * Math.Min(maxItemsPerThrottledOperation, num), maxItemsPerThrottledOperation);
			}
		}

		// Token: 0x17001FAE RID: 8110
		// (get) Token: 0x06006F2D RID: 28461 RVA: 0x0033BB97 File Offset: 0x00339D97
		// (set) Token: 0x06006F2E RID: 28462 RVA: 0x0033BBA4 File Offset: 0x00339DA4
		public uint MaxItemsPerThrottledOperationWarningLevel
		{
			get
			{
				return this.LargeListThrottleSettings.WarningLevelItems;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.WarningLevelItems = value;
			}
		}

		// Token: 0x17001FAF RID: 8111
		// (get) Token: 0x06006F2F RID: 28463 RVA: 0x0033BBD5 File Offset: 0x00339DD5
		// (set) Token: 0x06006F30 RID: 28464 RVA: 0x0033BBE2 File Offset: 0x00339DE2
		public uint MaxItemsPerThrottledOperationOverride
		{
			get
			{
				return this.LargeListThrottleSettings.MaximumResultSetOverride;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.MaximumResultSetOverride = value;
			}
		}

		// Token: 0x17001FB0 RID: 8112
		// (get) Token: 0x06006F31 RID: 28465 RVA: 0x0033BC13 File Offset: 0x00339E13
		// (set) Token: 0x06006F32 RID: 28466 RVA: 0x0033BC20 File Offset: 0x00339E20
		public bool AllowOMCodeOverrideThrottleSettings
		{
			get
			{
				return this.LargeListThrottleSettings.AllowOMOverride;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.AllowOMOverride = value;
			}
		}

		// Token: 0x17001FB1 RID: 8113
		// (get) Token: 0x06006F33 RID: 28467 RVA: 0x0033BC51 File Offset: 0x00339E51
		// (set) Token: 0x06006F34 RID: 28468 RVA: 0x0033BC5E File Offset: 0x00339E5E
		public bool UnthrottledPrivilegedOperationWindowEnabled
		{
			get
			{
				return this.LargeListThrottleSettings.UnthrottledWindowEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.UnthrottledWindowEnabled = value;
			}
		}

		// Token: 0x17001FB2 RID: 8114
		// (get) Token: 0x06006F35 RID: 28469 RVA: 0x0033BC8F File Offset: 0x00339E8F
		// (set) Token: 0x06006F36 RID: 28470 RVA: 0x0033BC9C File Offset: 0x00339E9C
		public uint MaxQueryLookupFields
		{
			get
			{
				return this.LargeListThrottleSettings.MaximumQueryLookupFields;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.MaximumQueryLookupFields = value;
			}
		}

		// Token: 0x17001FB3 RID: 8115
		// (get) Token: 0x06006F37 RID: 28471 RVA: 0x0033BCCD File Offset: 0x00339ECD
		// (set) Token: 0x06006F38 RID: 28472 RVA: 0x0033BCD0 File Offset: 0x00339ED0
		[Obsolete("MaxListItemRowStorage is obsolete.")]
		public uint MaxListItemRowStorage
		{
			get
			{
				return 1U;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
			}
		}

		// Token: 0x17001FB4 RID: 8116
		// (get) Token: 0x06006F39 RID: 28473 RVA: 0x0033BCF5 File Offset: 0x00339EF5
		// (set) Token: 0x06006F3A RID: 28474 RVA: 0x0033BD02 File Offset: 0x00339F02
		public uint MaxUniquePermScopesPerList
		{
			get
			{
				return this.LargeListThrottleSettings.MaxUniquePermScopesPerList;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.MaxUniquePermScopesPerList = value;
			}
		}

		// Token: 0x17001FB5 RID: 8117
		// (get) Token: 0x06006F3B RID: 28475 RVA: 0x0033BD34 File Offset: 0x00339F34
		// (set) Token: 0x06006F3C RID: 28476 RVA: 0x0033BD7C File Offset: 0x00339F7C
		public uint DailyStartUnthrottledPrivilegedOperationsHour
		{
			get
			{
				uint num;
				if (this.DefaultTimeZone > 0)
				{
					SPTimeZone sptimeZone = new SPTimeZone((ushort)this.DefaultTimeZone);
					num = this.LargeListThrottleSettings.StartHourInTimeZone(sptimeZone);
				}
				else
				{
					num = this.LargeListThrottleSettings.StartHourInTimeZone(global::System.TimeZone.CurrentTimeZone);
				}
				return num;
			}
			set
			{
				if (value > 23U)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowHourOutOfRange", new object[0]));
				}
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.DefaultTimeZone > 0)
				{
					SPTimeZone sptimeZone = new SPTimeZone((ushort)this.DefaultTimeZone);
					uint num = this.LargeListThrottleSettings.StartMinuteInTimeZone(sptimeZone);
					this.LargeListThrottleSettings.SetValues(value, num, this.LargeListThrottleSettings.DurationHour, sptimeZone);
					return;
				}
				global::System.TimeZone currentTimeZone = global::System.TimeZone.CurrentTimeZone;
				uint num2 = this.LargeListThrottleSettings.StartMinuteInTimeZone(currentTimeZone);
				this.LargeListThrottleSettings.SetValues(value, num2, this.LargeListThrottleSettings.DurationHour, currentTimeZone);
			}
		}

		// Token: 0x17001FB6 RID: 8118
		// (get) Token: 0x06006F3D RID: 28477 RVA: 0x0033BE34 File Offset: 0x0033A034
		// (set) Token: 0x06006F3E RID: 28478 RVA: 0x0033BE7C File Offset: 0x0033A07C
		public uint DailyStartUnthrottledPrivilegedOperationsMinute
		{
			get
			{
				uint num;
				if (this.DefaultTimeZone >= 0)
				{
					SPTimeZone sptimeZone = new SPTimeZone((ushort)this.DefaultTimeZone);
					num = this.LargeListThrottleSettings.StartMinuteInTimeZone(sptimeZone);
				}
				else
				{
					num = this.LargeListThrottleSettings.StartMinuteInTimeZone(global::System.TimeZone.CurrentTimeZone);
				}
				return num;
			}
			set
			{
				if (value > 59U)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowMinuteOutOfRange", new object[0]));
				}
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.DefaultTimeZone > 0)
				{
					SPTimeZone sptimeZone = new SPTimeZone((ushort)this.DefaultTimeZone);
					uint num = this.LargeListThrottleSettings.StartHourInTimeZone(sptimeZone);
					this.LargeListThrottleSettings.SetValues(num, value, this.LargeListThrottleSettings.DurationHour, sptimeZone);
					return;
				}
				global::System.TimeZone currentTimeZone = global::System.TimeZone.CurrentTimeZone;
				uint num2 = this.LargeListThrottleSettings.StartHourInTimeZone(currentTimeZone);
				this.LargeListThrottleSettings.SetValues(num2, value, this.LargeListThrottleSettings.DurationHour, currentTimeZone);
			}
		}

		// Token: 0x17001FB7 RID: 8119
		// (get) Token: 0x06006F3F RID: 28479 RVA: 0x0033BF34 File Offset: 0x0033A134
		// (set) Token: 0x06006F40 RID: 28480 RVA: 0x0033BF44 File Offset: 0x0033A144
		public uint DailyUnthrottledPrivilegedOperationsDuration
		{
			get
			{
				return this.LargeListThrottleSettings.DurationHour;
			}
			set
			{
				if (value > 24U)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowDurationOutOfRange", new object[0]));
				}
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.LargeListThrottleSettings.DurationHour = value;
			}
		}

		// Token: 0x17001FB8 RID: 8120
		// (get) Token: 0x06006F41 RID: 28481 RVA: 0x0033BF9B File Offset: 0x0033A19B
		// (set) Token: 0x06006F42 RID: 28482 RVA: 0x0033BFA3 File Offset: 0x0033A1A3
		public int CascadeDeleteTimeoutMultiplier
		{
			get
			{
				return this.m_CascadeDeleteTimeoutMultiplier;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_CascadeDeleteTimeoutMultiplier = value;
			}
		}

		// Token: 0x17001FB9 RID: 8121
		// (get) Token: 0x06006F43 RID: 28483 RVA: 0x0033BFCF File Offset: 0x0033A1CF
		// (set) Token: 0x06006F44 RID: 28484 RVA: 0x0033BFD7 File Offset: 0x0033A1D7
		public int CascadeDeleteMaximumItemLimit
		{
			get
			{
				return this.m_CascadeDeleteMaximumItemLimit;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_CascadeDeleteMaximumItemLimit = value;
			}
		}

		// Token: 0x17001FBA RID: 8122
		// (get) Token: 0x06006F45 RID: 28485 RVA: 0x0033C003 File Offset: 0x0033A203
		// (set) Token: 0x06006F46 RID: 28486 RVA: 0x0033C00B File Offset: 0x0033A20B
		public int AlertsMaximumQuerySet
		{
			get
			{
				return this.m_AlertsMaximumQuerySet;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AlertsMaximumQuerySet = value;
			}
		}

		// Token: 0x17001FBB RID: 8123
		// (get) Token: 0x06006F47 RID: 28487 RVA: 0x0033C037 File Offset: 0x0033A237
		// (set) Token: 0x06006F48 RID: 28488 RVA: 0x0033C03A File Offset: 0x0033A23A
		[Obsolete("This property has no effect.  Remove all callers.")]
		public int AlertsEventBatchSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17001FBC RID: 8124
		// (get) Token: 0x06006F49 RID: 28489 RVA: 0x0033C03C File Offset: 0x0033A23C
		// (set) Token: 0x06006F4A RID: 28490 RVA: 0x0033C03F File Offset: 0x0033A23F
		[Obsolete("This property has no effect.  Remove all callers.")]
		public uint AlertFlags
		{
			get
			{
				return 0U;
			}
			set
			{
			}
		}

		// Token: 0x17001FBD RID: 8125
		// (get) Token: 0x06006F4B RID: 28491 RVA: 0x0033C041 File Offset: 0x0033A241
		// (set) Token: 0x06006F4C RID: 28492 RVA: 0x0033C04C File Offset: 0x0033A24C
		public string DefaultQuotaTemplate
		{
			get
			{
				return this.m_DefaultQuotaTemplate;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_DefaultQuotaTemplate != value)
				{
					this.m_DefaultQuotaTemplate = value;
					this.Details["DefaultQuotaTemplate"] = value;
				}
			}
		}

		// Token: 0x17001FBE RID: 8126
		// (get) Token: 0x06006F4D RID: 28493 RVA: 0x0033C0A2 File Offset: 0x0033A2A2
		// (set) Token: 0x06006F4E RID: 28494 RVA: 0x0033C0AA File Offset: 0x0033A2AA
		public bool SendUnusedSiteCollectionNotifications
		{
			get
			{
				return this.m_SendUnusedSiteCollectionNotifications;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SendUnusedSiteCollectionNotifications = value;
			}
		}

		// Token: 0x17001FBF RID: 8127
		// (get) Token: 0x06006F4F RID: 28495 RVA: 0x0033C0D6 File Offset: 0x0033A2D6
		// (set) Token: 0x06006F50 RID: 28496 RVA: 0x0033C0DE File Offset: 0x0033A2DE
		public bool AutomaticallyDeleteUnusedSiteCollections
		{
			get
			{
				return this.m_AutomaticallyDeleteUnusedSiteCollections;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AutomaticallyDeleteUnusedSiteCollections = value;
			}
		}

		// Token: 0x17001FC0 RID: 8128
		// (get) Token: 0x06006F51 RID: 28497 RVA: 0x0033C10A File Offset: 0x0033A30A
		// (set) Token: 0x06006F52 RID: 28498 RVA: 0x0033C11C File Offset: 0x0033A31C
		public TimeSpan UnusedSiteNotificationPeriod
		{
			get
			{
				return new TimeSpan(this.m_UnusedSiteNotificationPeriod, 0, 0, 0);
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value.TotalDays < 30.0 || value.TotalDays > 365.0)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("NotifyAfterOutOfRange", new object[0]));
				}
				this.m_UnusedSiteNotificationPeriod = value.Days;
			}
		}

		// Token: 0x17001FC1 RID: 8129
		// (get) Token: 0x06006F53 RID: 28499 RVA: 0x0033C193 File Offset: 0x0033A393
		// (set) Token: 0x06006F54 RID: 28500 RVA: 0x0033C19C File Offset: 0x0033A39C
		public int UnusedSiteNotificationsBeforeDeletion
		{
			get
			{
				return this.m_UnusedSiteNotificationsBeforeDeletion;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				SPJobDefinition value2 = this.JobDefinitions.GetValue<SPDeadSiteDeleteJobDefinition>("job-dead-site-delete");
				if (value2 == null)
				{
					if (value < 2 || value > 168)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					this.m_UnusedSiteNotificationsBeforeDeletion = value;
					return;
				}
				else if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsStartsWith(value2.Recurrence, "daily"))
				{
					if (value < 28 || value > 168)
					{
						throw new ArgumentOutOfRangeException(SPResource.GetString("DailyNotificationsOutOfRange", new object[0]));
					}
					this.m_UnusedSiteNotificationsBeforeDeletion = value;
					return;
				}
				else if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsStartsWith(value2.Recurrence, "weekly"))
				{
					if (value < 4 || value > 24)
					{
						throw new ArgumentOutOfRangeException(SPResource.GetString("WeeklyNotificationsOutOfRange", new object[0]));
					}
					this.m_UnusedSiteNotificationsBeforeDeletion = value;
					return;
				}
				else if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsStartsWith(value2.Recurrence, "monthly"))
				{
					if (value < 2 || value > 6)
					{
						throw new ArgumentOutOfRangeException(SPResource.GetString("MonthlyNotificationsOutOfRange", new object[0]));
					}
					this.m_UnusedSiteNotificationsBeforeDeletion = value;
					return;
				}
				else
				{
					if (value < 2 || value > 168)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					this.m_UnusedSiteNotificationsBeforeDeletion = value;
					return;
				}
			}
		}

		// Token: 0x17001FC2 RID: 8130
		// (get) Token: 0x06006F55 RID: 28501 RVA: 0x0033C2D4 File Offset: 0x0033A4D4
		public SPFormDigestSettings FormDigestSettings
		{
			get
			{
				SPFormDigestSettings spformDigestSettings = this.m_FormDigestSettings;
				if (spformDigestSettings == null)
				{
					spformDigestSettings = new SPFormDigestSettings();
					this.m_FormDigestSettings = spformDigestSettings;
					this.m_FormDigestSettings.m_ContainingObject = this;
				}
				return spformDigestSettings;
			}
		}

		// Token: 0x17001FC3 RID: 8131
		// (get) Token: 0x06006F56 RID: 28502 RVA: 0x0033C308 File Offset: 0x0033A508
		public SPHttpStrictTransportSecuritySettings HttpStrictTransportSecuritySettings
		{
			get
			{
				SPHttpStrictTransportSecuritySettings sphttpStrictTransportSecuritySettings = this.m_HttpStrictTransportSecuritySettings;
				if (sphttpStrictTransportSecuritySettings == null)
				{
					sphttpStrictTransportSecuritySettings = new SPHttpStrictTransportSecuritySettings(this);
					this.m_HttpStrictTransportSecuritySettings = sphttpStrictTransportSecuritySettings;
				}
				return sphttpStrictTransportSecuritySettings;
			}
		}

		// Token: 0x17001FC4 RID: 8132
		// (get) Token: 0x06006F57 RID: 28503 RVA: 0x0033C330 File Offset: 0x0033A530
		public SPWnsConfigurationSettings WnsConfigurationSettings
		{
			get
			{
				SPWnsConfigurationSettings spwnsConfigurationSettings = base.GetChild<SPWnsConfigurationSettings>("Wns Configuration Settings");
				if (spwnsConfigurationSettings == null)
				{
					spwnsConfigurationSettings = new SPWnsConfigurationSettings("Wns Configuration Settings", this);
				}
				return spwnsConfigurationSettings;
			}
		}

		// Token: 0x17001FC5 RID: 8133
		// (get) Token: 0x06006F58 RID: 28504 RVA: 0x0033C35F File Offset: 0x0033A55F
		// (set) Token: 0x06006F59 RID: 28505 RVA: 0x0033C367 File Offset: 0x0033A567
		public bool RequireContactForSelfServiceSiteCreation
		{
			get
			{
				return this.m_RequireContactForSelfServiceSiteCreation;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_RequireContactForSelfServiceSiteCreation = value;
			}
		}

		// Token: 0x17001FC6 RID: 8134
		// (get) Token: 0x06006F5A RID: 28506 RVA: 0x0033C393 File Offset: 0x0033A593
		// (set) Token: 0x06006F5B RID: 28507 RVA: 0x0033C39B File Offset: 0x0033A59B
		public int StorageMetricsProcessingDuration
		{
			get
			{
				return this.m_StorageMetricsProcessingDuration;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_StorageMetricsProcessingDuration = value;
			}
		}

		// Token: 0x17001FC7 RID: 8135
		// (get) Token: 0x06006F5C RID: 28508 RVA: 0x0033C3C7 File Offset: 0x0033A5C7
		// (set) Token: 0x06006F5D RID: 28509 RVA: 0x0033C3CF File Offset: 0x0033A5CF
		[Obsolete("Use V3 style events")]
		public bool EventHandlersEnabled
		{
			get
			{
				return this.m_EventHandlersEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_EventHandlersEnabled = value;
			}
		}

		// Token: 0x17001FC8 RID: 8136
		// (get) Token: 0x06006F5E RID: 28510 RVA: 0x0033C3FB File Offset: 0x0033A5FB
		// (set) Token: 0x06006F5F RID: 28511 RVA: 0x0033C403 File Offset: 0x0033A603
		public bool SendLoginCredentialsByEmail
		{
			get
			{
				return this.m_SendLoginCredentialsByEmail;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SendLoginCredentialsByEmail = value;
			}
		}

		// Token: 0x17001FC9 RID: 8137
		// (get) Token: 0x06006F60 RID: 28512 RVA: 0x0033C42F File Offset: 0x0033A62F
		// (set) Token: 0x06006F61 RID: 28513 RVA: 0x0033C438 File Offset: 0x0033A638
		public SPBasePermissions RightsMask
		{
			get
			{
				return this.m_RightsMask;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_RightsMask != value)
				{
					this.Details["SecurityPolicyChanged"] = "true";
					this.m_bSecurityPolicyChanged = true;
				}
				this.m_RightsMask = value;
			}
		}

		// Token: 0x17001FCA RID: 8138
		// (get) Token: 0x06006F62 RID: 28514 RVA: 0x0033C494 File Offset: 0x0033A694
		// (set) Token: 0x06006F63 RID: 28515 RVA: 0x0033C49C File Offset: 0x0033A69C
		public SPBasePermissions ApplicationPrincipalMaxRights
		{
			get
			{
				return this.m_ApplicationPrincipalMaxRights;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ApplicationPrincipalMaxRights = value;
			}
		}

		// Token: 0x17001FCB RID: 8139
		// (get) Token: 0x06006F64 RID: 28516 RVA: 0x0033C4C8 File Offset: 0x0033A6C8
		public SPSiteCollection Sites
		{
			get
			{
				return new SPSiteCollection(this, SPUrlZone.Default);
			}
		}

		// Token: 0x17001FCC RID: 8140
		// (get) Token: 0x06006F65 RID: 28517 RVA: 0x0033C4D1 File Offset: 0x0033A6D1
		public SPDataRetrievalProvider DataRetrievalProvider
		{
			get
			{
				return this.m_DataRetrievalProvider;
			}
		}

		// Token: 0x17001FCD RID: 8141
		// (get) Token: 0x06006F66 RID: 28518 RVA: 0x0033C4D9 File Offset: 0x0033A6D9
		// (set) Token: 0x06006F67 RID: 28519 RVA: 0x0033C4E1 File Offset: 0x0033A6E1
		public bool PresenceEnabled
		{
			get
			{
				return this.m_PresenceEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_PresenceEnabled = value;
			}
		}

		// Token: 0x17001FCE RID: 8142
		// (get) Token: 0x06006F68 RID: 28520 RVA: 0x0033C50D File Offset: 0x0033A70D
		// (set) Token: 0x06006F69 RID: 28521 RVA: 0x0033C514 File Offset: 0x0033A714
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public string PublicFolderRootUrl
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17001FCF RID: 8143
		// (get) Token: 0x06006F6A RID: 28522 RVA: 0x0033C516 File Offset: 0x0033A716
		// (set) Token: 0x06006F6B RID: 28523 RVA: 0x0033C520 File Offset: 0x0033A720
		public bool AllowContributorsToEditScriptableParts
		{
			get
			{
				return this.m_AllowContributorsToEditScriptableParts;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_AllowContributorsToEditScriptableParts != value)
				{
					this.m_AllowContributorsToEditScriptableParts = value;
					this.SecurityWebPartDetails["AllowContributorsToEditScriptableParts"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x17001FD0 RID: 8144
		// (get) Token: 0x06006F6C RID: 28524 RVA: 0x0033C576 File Offset: 0x0033A776
		// (set) Token: 0x06006F6D RID: 28525 RVA: 0x0033C57E File Offset: 0x0033A77E
		public bool CustomMarkupInCalculatedFieldDisabled
		{
			get
			{
				return this.m_customMarkupInCalculatedFieldDisabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_customMarkupInCalculatedFieldDisabled != value)
				{
					this.m_customMarkupInCalculatedFieldDisabled = value;
				}
			}
		}

		// Token: 0x17001FD1 RID: 8145
		// (get) Token: 0x06006F6E RID: 28526 RVA: 0x0033C5B3 File Offset: 0x0033A7B3
		// (set) Token: 0x06006F6F RID: 28527 RVA: 0x0033C5BB File Offset: 0x0033A7BB
		public bool AllowCustomMarkupInCalculatedField
		{
			get
			{
				return this.m_allowCustomMarkupInCalculatedField;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_allowCustomMarkupInCalculatedField != value)
				{
					this.m_allowCustomMarkupInCalculatedField = value;
				}
			}
		}

		// Token: 0x17001FD2 RID: 8146
		// (get) Token: 0x06006F70 RID: 28528 RVA: 0x0033C5F0 File Offset: 0x0033A7F0
		// (set) Token: 0x06006F71 RID: 28529 RVA: 0x0033C5F8 File Offset: 0x0033A7F8
		public bool AllowPartToPartCommunication
		{
			get
			{
				return this.m_AllowPartToPartCommunication;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_AllowPartToPartCommunication != value)
				{
					this.m_AllowPartToPartCommunication = value;
					this.SecurityWebPartDetails["AllowPartToPartCommunication"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x17001FD3 RID: 8147
		// (get) Token: 0x06006F72 RID: 28530 RVA: 0x0033C64E File Offset: 0x0033A84E
		// (set) Token: 0x06006F73 RID: 28531 RVA: 0x0033C658 File Offset: 0x0033A858
		public bool AllowAccessToWebPartCatalog
		{
			get
			{
				return this.m_AllowAccessToWebPartCatalog;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_AllowAccessToWebPartCatalog != value)
				{
					this.m_AllowAccessToWebPartCatalog = value;
					this.SecurityWebPartDetails["AllowAccessToWebPartCatalog"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x17001FD4 RID: 8148
		// (get) Token: 0x06006F74 RID: 28532 RVA: 0x0033C6AE File Offset: 0x0033A8AE
		public ICollection<string> AllowedInlineDownloadedMimeTypes
		{
			get
			{
				if (this.m_AllowedInlineDownloadedMimeTypes == null)
				{
					this.m_AllowedInlineDownloadedMimeTypes = SPMimeTypeSet.GetDefaultAllowedInlineDownloadedMimeTypes();
				}
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					return this.m_AllowedInlineDownloadedMimeTypes.AsReadOnly();
				}
				return this.m_AllowedInlineDownloadedMimeTypes;
			}
		}

		// Token: 0x17001FD5 RID: 8149
		// (get) Token: 0x06006F75 RID: 28533 RVA: 0x0033C6E2 File Offset: 0x0033A8E2
		public SPMimeMappingCollection MimeMappings
		{
			get
			{
				if (this.m_MimeTypeDictionary == null)
				{
					this.m_MimeTypeDictionary = SPMimeMappingCollection.GetDefaultMimeMappings();
				}
				return new SPMimeMappingCollection(this.m_MimeTypeDictionary, !base.Farm.CurrentUserIsAdministrator());
			}
		}

		// Token: 0x17001FD6 RID: 8150
		// (get) Token: 0x06006F76 RID: 28534 RVA: 0x0033C710 File Offset: 0x0033A910
		public Collection<string> BlockedFileExtensions
		{
			get
			{
				return this.InternalBlockedFileExtensions;
			}
		}

		// Token: 0x17001FD7 RID: 8151
		// (get) Token: 0x06006F77 RID: 28535 RVA: 0x0033C718 File Offset: 0x0033A918
		// (set) Token: 0x06006F78 RID: 28536 RVA: 0x0033C764 File Offset: 0x0033A964
		public bool? SharingEmailUseSharePoint2016Templates
		{
			get
			{
				if (this.m_SharingEmailUseSharePoint2016TemplatesInitialized)
				{
					return new bool?(this.m_SharingEmailUseSharePoint2016Templates);
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.SharingEmailUseSharePoint2016Templates;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					this.m_SharingEmailUseSharePoint2016TemplatesInitialized = false;
					return;
				}
				this.m_SharingEmailUseSharePoint2016TemplatesInitialized = true;
				this.m_SharingEmailUseSharePoint2016Templates = value.Value;
			}
		}

		// Token: 0x17001FD8 RID: 8152
		// (get) Token: 0x06006F79 RID: 28537 RVA: 0x0033C7BC File Offset: 0x0033A9BC
		// (set) Token: 0x06006F7A RID: 28538 RVA: 0x0033C828 File Offset: 0x0033AA28
		internal SPFileExtensionsCollection InternalBlockedFileExtensions
		{
			get
			{
				if (this.m_InternalBlockedFileExtensions == null)
				{
					lock (this.m_BlockedFileExtensionsLockObject)
					{
						if (this.m_InternalBlockedFileExtensions == null)
						{
							this.m_InternalBlockedFileExtensions = new SPFileExtensionsCollection(this.m_BlockedFileExtensions, true);
						}
					}
				}
				return this.m_InternalBlockedFileExtensions;
			}
			set
			{
				lock (this.m_BlockedFileExtensionsLockObject)
				{
					this.m_InternalBlockedFileExtensions = value;
				}
			}
		}

		// Token: 0x17001FD9 RID: 8153
		// (get) Token: 0x06006F7B RID: 28539 RVA: 0x0033C86C File Offset: 0x0033AA6C
		public Collection<string> BlockedViewAuditFileExtensions
		{
			get
			{
				return this.InternalBlockedViewAuditFileExtensions;
			}
		}

		// Token: 0x17001FDA RID: 8154
		// (get) Token: 0x06006F7C RID: 28540 RVA: 0x0033C874 File Offset: 0x0033AA74
		// (set) Token: 0x06006F7D RID: 28541 RVA: 0x0033C8F4 File Offset: 0x0033AAF4
		internal SPFileExtensionsCollection InternalBlockedViewAuditFileExtensions
		{
			get
			{
				if (this.m_InternalBlockedViewAuditFileExtensions == null)
				{
					lock (this.m_BlockedViewAuditFileExtensionsLockObject)
					{
						if (this.m_InternalBlockedViewAuditFileExtensions == null)
						{
							if (this.m_DefaultBlockedViewAuditFileExtensions == null)
							{
								this.m_DefaultBlockedViewAuditFileExtensions = this.InitializeBlockedViewAuditFileExtensions();
							}
							this.m_InternalBlockedViewAuditFileExtensions = new SPFileExtensionsCollection(this.m_DefaultBlockedViewAuditFileExtensions, true);
						}
					}
				}
				return this.m_InternalBlockedViewAuditFileExtensions;
			}
			set
			{
				lock (this.m_BlockedViewAuditFileExtensionsLockObject)
				{
					this.m_InternalBlockedViewAuditFileExtensions = value;
				}
			}
		}

		// Token: 0x17001FDB RID: 8155
		// (get) Token: 0x06006F7E RID: 28542 RVA: 0x0033C938 File Offset: 0x0033AB38
		public Collection<string> WebFileExtensions
		{
			get
			{
				return this.InternalWebFileExtensions;
			}
		}

		// Token: 0x17001FDC RID: 8156
		// (get) Token: 0x06006F7F RID: 28543 RVA: 0x0033C940 File Offset: 0x0033AB40
		internal SPFileExtensionsCollection InternalWebFileExtensions
		{
			get
			{
				if (this.m_InternalWebFileExtensions == null)
				{
					lock (this.m_WebFileExtensionLockObject)
					{
						if (this.m_InternalWebFileExtensions == null)
						{
							if (this.m_WebFileExtensions == null)
							{
								this.m_WebFileExtensions = SPFileExtensionUtil.GetDefaultWebFileExtensionList();
							}
							this.m_InternalWebFileExtensions = new SPFileExtensionsCollection(this.m_WebFileExtensions, true);
						}
					}
				}
				return this.m_InternalWebFileExtensions;
			}
		}

		// Token: 0x17001FDD RID: 8157
		// (get) Token: 0x06006F80 RID: 28544 RVA: 0x0033C9C0 File Offset: 0x0033ABC0
		public Collection<string> FileSavePostProcessExtensions
		{
			get
			{
				return this.InternalFileSavePostProcessExtensions;
			}
		}

		// Token: 0x17001FDE RID: 8158
		// (get) Token: 0x06006F81 RID: 28545 RVA: 0x0033C9C8 File Offset: 0x0033ABC8
		internal SPFileExtensionsCollection InternalFileSavePostProcessExtensions
		{
			get
			{
				if (this.m_InternalFileSavePostProcessExtensions == null)
				{
					lock (this.m_FileSavePostProcessExtensionsLockObject)
					{
						if (this.m_InternalFileSavePostProcessExtensions == null)
						{
							if (this.m_FileSavePostProcessExtensions == null)
							{
								this.m_FileSavePostProcessExtensions = new Collection<string>();
							}
							this.m_InternalFileSavePostProcessExtensions = new SPFileExtensionsCollection(this.m_FileSavePostProcessExtensions, true);
						}
					}
				}
				return this.m_InternalFileSavePostProcessExtensions;
			}
		}

		// Token: 0x17001FDF RID: 8159
		// (get) Token: 0x06006F82 RID: 28546 RVA: 0x0033CA48 File Offset: 0x0033AC48
		public ICollection<string> BlockedAspNetExtensions
		{
			get
			{
				return this.InternalBlockedAspNetExtensions;
			}
		}

		// Token: 0x17001FE0 RID: 8160
		// (get) Token: 0x06006F83 RID: 28547 RVA: 0x0033CA50 File Offset: 0x0033AC50
		internal SPFileExtensionsCollection InternalBlockedAspNetExtensions
		{
			get
			{
				if (this.m_InternalBlockedAspNetExtensions == null)
				{
					lock (this.m_BlockedAspNetExtensionsLockObject)
					{
						if (this.m_InternalBlockedAspNetExtensions == null)
						{
							if (this.m_BlockedAspNetExtensions == null)
							{
								this.m_BlockedAspNetExtensions = this.InitializeBlockedAspNetExtensions();
							}
							this.m_InternalBlockedAspNetExtensions = new SPFileExtensionsCollection(this.m_BlockedAspNetExtensions, true);
						}
					}
				}
				return this.m_InternalBlockedAspNetExtensions;
			}
		}

		// Token: 0x17001FE1 RID: 8161
		// (get) Token: 0x06006F84 RID: 28548 RVA: 0x0033CAD0 File Offset: 0x0033ACD0
		// (set) Token: 0x06006F85 RID: 28549 RVA: 0x0033CAD8 File Offset: 0x0033ACD8
		public bool AllowSpecialCharactersInFileFolderNames
		{
			get
			{
				return this.m_AllowPoundPercentInPath;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AllowPoundPercentInPath = value;
			}
		}

		// Token: 0x17001FE2 RID: 8162
		// (get) Token: 0x06006F86 RID: 28550 RVA: 0x0033CB04 File Offset: 0x0033AD04
		// (set) Token: 0x06006F87 RID: 28551 RVA: 0x0033CB0C File Offset: 0x0033AD0C
		public SPBrowserFileHandling BrowserFileHandling
		{
			get
			{
				return this.m_BrowserFileHandling;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_BrowserFileHandling = value;
			}
		}

		// Token: 0x17001FE3 RID: 8163
		// (get) Token: 0x06006F88 RID: 28552 RVA: 0x0033CB38 File Offset: 0x0033AD38
		// (set) Token: 0x06006F89 RID: 28553 RVA: 0x0033CB40 File Offset: 0x0033AD40
		public int DaysToShowNewIndicator
		{
			get
			{
				return this.m_DaysToShowNewIndicator;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_DaysToShowNewIndicator = value;
			}
		}

		// Token: 0x17001FE4 RID: 8164
		// (get) Token: 0x06006F8A RID: 28554 RVA: 0x0033CB6C File Offset: 0x0033AD6C
		// (set) Token: 0x06006F8B RID: 28555 RVA: 0x0033CB74 File Offset: 0x0033AD74
		public int MaximumFileSize
		{
			get
			{
				return this.m_MaximumFileSize;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value < 0)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
				}
				this.m_MaximumFileSize = value;
			}
		}

		// Token: 0x17001FE5 RID: 8165
		// (get) Token: 0x06006F8C RID: 28556 RVA: 0x0033CBAF File Offset: 0x0033ADAF
		// (set) Token: 0x06006F8D RID: 28557 RVA: 0x0033CBB7 File Offset: 0x0033ADB7
		public int MaxAuditLogTrimmingRetention
		{
			get
			{
				return this.m_MaxAuditLogTrimmingRetention;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value < 0)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
				}
				this.m_MaxAuditLogTrimmingRetention = value;
			}
		}

		// Token: 0x17001FE6 RID: 8166
		// (get) Token: 0x06006F8E RID: 28558 RVA: 0x0033CBF2 File Offset: 0x0033ADF2
		// (set) Token: 0x06006F8F RID: 28559 RVA: 0x0033CBFA File Offset: 0x0033ADFA
		public bool TrimAuditLogEnforced
		{
			get
			{
				return this.m_TrimAuditLogEnforced;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_TrimAuditLogEnforced = value;
			}
		}

		// Token: 0x17001FE7 RID: 8167
		// (get) Token: 0x06006F90 RID: 28560 RVA: 0x0033CC26 File Offset: 0x0033AE26
		// (set) Token: 0x06006F91 RID: 28561 RVA: 0x0033CC2E File Offset: 0x0033AE2E
		public bool ListViewAuditEnabled
		{
			get
			{
				return this.m_ListViewAuditEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_ListViewAuditEnabled = value;
			}
		}

		// Token: 0x17001FE8 RID: 8168
		// (get) Token: 0x06006F92 RID: 28562 RVA: 0x0033CC5A File Offset: 0x0033AE5A
		[Obsolete("MaximumFileSizePerExtension is not supported in the current version of SharePoint. Call MaximumFileSize instead.")]
		public IDictionary<string, int> MaximumFileSizePerExtension
		{
			get
			{
				return this.m_MaxSizePerExtension;
			}
		}

		// Token: 0x06006F93 RID: 28563 RVA: 0x0033CC64 File Offset: 0x0033AE64
		internal ulong GetMaxFileSizeForExtensionInBytes(string extension)
		{
			int num;
			if (extension == null)
			{
				num = this.m_MaximumFileSize;
				using (IEnumerator<int> enumerator = this.m_MaxSizePerExtension.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int num2 = enumerator.Current;
						num = Math.Max(num2, num);
					}
					goto IL_0064;
				}
			}
			if (this.m_MaxSizePerExtension.ContainsKey(extension))
			{
				num = this.m_MaxSizePerExtension[extension];
			}
			else
			{
				num = this.m_MaximumFileSize;
			}
			IL_0064:
			return (ulong)((long)num * 1024L * 1024L);
		}

		// Token: 0x17001FE9 RID: 8169
		// (get) Token: 0x06006F94 RID: 28564 RVA: 0x0033CCF8 File Offset: 0x0033AEF8
		// (set) Token: 0x06006F95 RID: 28565 RVA: 0x0033CD32 File Offset: 0x0033AF32
		public SPOutboundMailServiceInstance OutboundMailServiceInstance
		{
			get
			{
				if (this.m_OutboundMailServiceInstance != null)
				{
					return this.m_OutboundMailServiceInstance;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailServiceInstance;
				}
				return null;
			}
			set
			{
				this.SetOutboundMailServiceInstance(value, false);
			}
		}

		// Token: 0x06006F96 RID: 28566 RVA: 0x0033CD3C File Offset: 0x0033AF3C
		internal void SetOutboundMailServiceInstance(SPOutboundMailServiceInstance instance, bool isRestore)
		{
			if (base.Farm.CurrentUserIsAdministrator())
			{
				this.m_OutboundMailServiceInstance = instance;
				return;
			}
			if (isRestore && WindowsIdentity.GetCurrent().User != base.Farm.TimerService.ProcessIdentity.GetCurrentSecurityIdentifier())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x17001FEA RID: 8170
		// (get) Token: 0x06006F97 RID: 28567 RVA: 0x0033CDB2 File Offset: 0x0033AFB2
		// (set) Token: 0x06006F98 RID: 28568 RVA: 0x0033CDE6 File Offset: 0x0033AFE6
		public string OutboundMailSenderAddress
		{
			get
			{
				if (this.m_OutboundMailSenderAddress != null)
				{
					return this.m_OutboundMailSenderAddress;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailSenderAddress;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OutboundMailSenderAddress = value;
			}
		}

		// Token: 0x17001FEB RID: 8171
		// (get) Token: 0x06006F99 RID: 28569 RVA: 0x0033CE12 File Offset: 0x0033B012
		// (set) Token: 0x06006F9A RID: 28570 RVA: 0x0033CE46 File Offset: 0x0033B046
		public string OutboundMailReplyToAddress
		{
			get
			{
				if (this.m_OutboundMailReplyToAddress != null)
				{
					return this.m_OutboundMailReplyToAddress;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailReplyToAddress;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OutboundMailReplyToAddress = value;
			}
		}

		// Token: 0x17001FEC RID: 8172
		// (get) Token: 0x06006F9B RID: 28571 RVA: 0x0033CE72 File Offset: 0x0033B072
		// (set) Token: 0x06006F9C RID: 28572 RVA: 0x0033CEA6 File Offset: 0x0033B0A6
		public int OutboundMailCodePage
		{
			get
			{
				if (this.m_OutboundMailCodePage != 0)
				{
					return this.m_OutboundMailCodePage;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailCodePage;
				}
				return 0;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OutboundMailCodePage = value;
			}
		}

		// Token: 0x17001FED RID: 8173
		// (get) Token: 0x06006F9D RID: 28573 RVA: 0x0033CED2 File Offset: 0x0033B0D2
		// (set) Token: 0x06006F9E RID: 28574 RVA: 0x0033CF06 File Offset: 0x0033B106
		public int OutboundMailPort
		{
			get
			{
				if (this.m_OutboundMailPort != 0)
				{
					return this.m_OutboundMailPort;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailPort;
				}
				return 0;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OutboundMailPort = value;
			}
		}

		// Token: 0x17001FEE RID: 8174
		// (get) Token: 0x06006F9F RID: 28575 RVA: 0x0033CF34 File Offset: 0x0033B134
		// (set) Token: 0x06006FA0 RID: 28576 RVA: 0x0033CF80 File Offset: 0x0033B180
		public bool? OutboundMailEnableSsl
		{
			get
			{
				if (this.m_OutboundMailEnableSslInitialized)
				{
					return new bool?(this.m_OutboundMailEnableSsl);
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailEnableSsl;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					this.m_OutboundMailEnableSslInitialized = false;
					return;
				}
				this.m_OutboundMailEnableSslInitialized = true;
				this.m_OutboundMailEnableSsl = value.Value;
			}
		}

		// Token: 0x17001FEF RID: 8175
		// (get) Token: 0x06006FA1 RID: 28577 RVA: 0x0033CFD8 File Offset: 0x0033B1D8
		// (set) Token: 0x06006FA2 RID: 28578 RVA: 0x0033D02D File Offset: 0x0033B22D
		public string OutboundMailUserName
		{
			get
			{
				if (this.m_OutboundMailServiceInstance != null || this.m_OutboundMailSenderAddress != null || this.m_OutboundMailReplyToAddress != null)
				{
					return this.m_OutboundMailUserName;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailUserName;
				}
				return null;
			}
			private set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OutboundMailSmtpAuthentication))
				{
					this.m_OutboundMailUserName = value;
				}
			}
		}

		// Token: 0x17001FF0 RID: 8176
		// (get) Token: 0x06006FA3 RID: 28579 RVA: 0x0033D068 File Offset: 0x0033B268
		// (set) Token: 0x06006FA4 RID: 28580 RVA: 0x0033D14C File Offset: 0x0033B34C
		public SecureString OutboundMailPassword
		{
			get
			{
				if ((this.m_OutboundMailServiceInstance != null || this.m_OutboundMailSenderAddress != null || this.m_OutboundMailReplyToAddress != null) && this.m_OutboundMailPassword != null)
				{
					try
					{
						return SPCredentialManager.DecryptWithApplicationCredentialKey(this.m_OutboundMailPassword);
					}
					catch
					{
						ULS.SendTraceTag(35399823U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Can't retrieve the SMTP password for the \"{0}\" web application. The application credential key wasn't found on the local server or it doesn't match the application credential key originally used to encrypt the SMTP password.", new object[] { this.DisplayName });
						throw new InvalidOperationException(SPResource.GetString("OutboundMailPasswordDecryptionFailure", new object[0]) + Environment.NewLine + Environment.NewLine + SPResource.GetString("OutboundMailPasswordApplicationCredentialKeyInstructions", new object[] { "Set-SPApplicationCredentialKey" }));
					}
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailPassword;
				}
				return null;
			}
			private set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OutboundMailSmtpAuthentication))
				{
					if (value != null)
					{
						try
						{
							this.m_OutboundMailPassword = SPCredentialManager.EncryptWithApplicationCredentialKey(value);
							return;
						}
						catch
						{
							ULS.SendTraceTag(35399824U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Can't store the SMTP password for the \"{0}\" web application. The application credential key wasn't found on the local server or there was an encryption error.", new object[] { this.DisplayName });
							throw new InvalidOperationException(SPResource.GetString("OutboundMailPasswordEncryptionFailure", new object[0]) + Environment.NewLine + Environment.NewLine + SPResource.GetString("OutboundMailPasswordApplicationCredentialKeyInstructions", new object[] { "Set-SPApplicationCredentialKey" }));
						}
					}
					this.m_OutboundMailPassword = null;
				}
			}
		}

		// Token: 0x17001FF1 RID: 8177
		// (get) Token: 0x06006FA5 RID: 28581 RVA: 0x0033D218 File Offset: 0x0033B418
		// (set) Token: 0x06006FA6 RID: 28582 RVA: 0x0033D24C File Offset: 0x0033B44C
		public string OutboundMailCertificateThumbprint
		{
			get
			{
				if (this.m_OutboundMailCertificateThumbprint != null)
				{
					return this.m_OutboundMailCertificateThumbprint;
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailCertificateThumbprint;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value != null && !SPWebApplication.OutboundMailCertificateThumbprintValidator.IsMatch(value))
				{
					throw new ArgumentException(SPResource.GetString("WebApplicationOutboundMailInvalidCertificateThumbprint", new object[0]), "value");
				}
				this.m_OutboundMailCertificateThumbprint = value;
			}
		}

		// Token: 0x17001FF2 RID: 8178
		// (get) Token: 0x06006FA7 RID: 28583 RVA: 0x0033D2B0 File Offset: 0x0033B4B0
		// (set) Token: 0x06006FA8 RID: 28584 RVA: 0x0033D2FC File Offset: 0x0033B4FC
		public bool? OutboundMailOverrideEnvelopeSender
		{
			get
			{
				if (this.m_OutboundMailOverrideEnvelopeSenderInitialized)
				{
					return new bool?(this.m_OutboundMailOverrideEnvelopeSender);
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMailOverrideEnvelopeSender;
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					this.m_OutboundMailOverrideEnvelopeSenderInitialized = false;
					return;
				}
				this.m_OutboundMailOverrideEnvelopeSenderInitialized = true;
				this.m_OutboundMailOverrideEnvelopeSender = value.Value;
			}
		}

		// Token: 0x17001FF3 RID: 8179
		// (get) Token: 0x06006FA9 RID: 28585 RVA: 0x0033D351 File Offset: 0x0033B551
		public SPMobileMessagingAccount OutboundMmsServiceAccount
		{
			get
			{
				if (this.m_OutboundMmsServiceAccount != null)
				{
					return new SPMobileMessagingAccount(this.m_OutboundMmsServiceAccount);
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundMmsServiceAccount;
				}
				return null;
			}
		}

		// Token: 0x17001FF4 RID: 8180
		// (get) Token: 0x06006FAA RID: 28586 RVA: 0x0033D390 File Offset: 0x0033B590
		public SPMobileMessagingAccount OutboundSmsServiceAccount
		{
			get
			{
				if (this.m_OutboundSmsServiceAccount != null)
				{
					return new SPMobileMessagingAccount(this.m_OutboundSmsServiceAccount);
				}
				if (base.GetType() != typeof(SPAdministrationWebApplication))
				{
					return SPAdministrationWebApplication.Local.OutboundSmsServiceAccount;
				}
				return null;
			}
		}

		// Token: 0x17001FF5 RID: 8181
		// (get) Token: 0x06006FAB RID: 28587 RVA: 0x0033D3CF File Offset: 0x0033B5CF
		// (set) Token: 0x06006FAC RID: 28588 RVA: 0x0033D3D7 File Offset: 0x0033B5D7
		public string IncomingEmailServerAddress
		{
			get
			{
				return this.m_IncomingEmailServerAddress;
			}
			set
			{
				this.m_IncomingEmailServerAddress = value;
			}
		}

		// Token: 0x17001FF6 RID: 8182
		// (get) Token: 0x06006FAD RID: 28589 RVA: 0x0033D3E0 File Offset: 0x0033B5E0
		// (set) Token: 0x06006FAE RID: 28590 RVA: 0x0033D40C File Offset: 0x0033B60C
		public SPUrlZone? ExternalUrlZone
		{
			get
			{
				if (!this.m_ExternalUrlZoneInitialized)
				{
					return null;
				}
				return new SPUrlZone?(this.m_ExternalUrlZone);
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					this.m_ExternalUrlZoneInitialized = false;
					return;
				}
				this.m_ExternalUrlZoneInitialized = true;
				this.m_ExternalUrlZone = value.Value;
			}
		}

		// Token: 0x17001FF7 RID: 8183
		// (get) Token: 0x06006FAF RID: 28591 RVA: 0x0033D461 File Offset: 0x0033B661
		public SPPolicyCollection Policies
		{
			get
			{
				return this.m_SecurityPolicies[-1];
			}
		}

		// Token: 0x06006FB0 RID: 28592 RVA: 0x0033D46F File Offset: 0x0033B66F
		public SPPolicyCollection ZonePolicies(SPUrlZone zone)
		{
			return this.m_SecurityPolicies[(int)zone];
		}

		// Token: 0x06006FB1 RID: 28593 RVA: 0x0033D47D File Offset: 0x0033B67D
		private void EnsureUrlZoneFlags()
		{
			if (this.m_UrlZoneFlags == null)
			{
				this.m_UrlZoneFlags = new Dictionary<int, int>();
			}
		}

		// Token: 0x06006FB2 RID: 28594 RVA: 0x0033D492 File Offset: 0x0033B692
		public bool RequireDynamicCanary(SPUrlZone zone)
		{
			this.EnsureUrlZoneFlags();
			return this.m_UrlZoneFlags.ContainsKey((int)zone) && (this.m_UrlZoneFlags[(int)zone] & 1) == 1;
		}

		// Token: 0x06006FB3 RID: 28595 RVA: 0x0033D4BC File Offset: 0x0033B6BC
		public void SetRequireDynamicCanary(SPUrlZone zone, bool value)
		{
			this.EnsureUrlZoneFlags();
			if (!this.m_UrlZoneFlags.ContainsKey((int)zone))
			{
				if (value)
				{
					this.m_UrlZoneFlags[(int)zone] = 1;
				}
				return;
			}
			if (value)
			{
				Dictionary<int, int> urlZoneFlags;
				(urlZoneFlags = this.m_UrlZoneFlags)[(int)zone] = urlZoneFlags[(int)zone] | 1;
				return;
			}
			Dictionary<int, int> urlZoneFlags2;
			(urlZoneFlags2 = this.m_UrlZoneFlags)[(int)zone] = urlZoneFlags2[(int)zone] & -2;
		}

		// Token: 0x17001FF8 RID: 8184
		// (get) Token: 0x06006FB4 RID: 28596 RVA: 0x0033D525 File Offset: 0x0033B725
		public SPPolicyRoleCollection PolicyRoles
		{
			get
			{
				return this.m_SecurityPolicyRoles;
			}
		}

		// Token: 0x17001FF9 RID: 8185
		// (get) Token: 0x06006FB5 RID: 28597 RVA: 0x0033D52D File Offset: 0x0033B72D
		// (set) Token: 0x06006FB6 RID: 28598 RVA: 0x0033D535 File Offset: 0x0033B735
		internal WebPartConfiguration WebPartConfiguration
		{
			get
			{
				return this.m_WebPartConfiguration;
			}
			set
			{
				this.m_WebPartConfiguration = value;
			}
		}

		// Token: 0x17001FFA RID: 8186
		// (get) Token: 0x06006FB7 RID: 28599 RVA: 0x0033D53E File Offset: 0x0033B73E
		// (set) Token: 0x06006FB8 RID: 28600 RVA: 0x0033D548 File Offset: 0x0033B748
		public int DefaultTimeZone
		{
			get
			{
				return this.m_DefaultTimeZone;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_DefaultTimeZone != value)
				{
					this.m_DefaultTimeZone = value;
					this.Details["DefaultTimeZone"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x17001FFB RID: 8187
		// (get) Token: 0x06006FB9 RID: 28601 RVA: 0x0033D59E File Offset: 0x0033B79E
		// (set) Token: 0x06006FBA RID: 28602 RVA: 0x0033D5A8 File Offset: 0x0033B7A8
		public bool InheritDataRetrievalSettings
		{
			get
			{
				return this.m_InheritDataRetrievalSettings;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value && base.GetType() == typeof(SPAdministrationWebApplication))
				{
					throw new InvalidOperationException(SPResource.GetString("AdminApplicationNoSelfInherit", new object[0]));
				}
				this.m_InheritDataRetrievalSettings = value;
			}
		}

		// Token: 0x17001FFC RID: 8188
		// (get) Token: 0x06006FBB RID: 28603 RVA: 0x0033D60F File Offset: 0x0033B80F
		// (set) Token: 0x06006FBC RID: 28604 RVA: 0x0033D617 File Offset: 0x0033B817
		internal string ViewStateValidationKey
		{
			get
			{
				return this.m_ViewStateValidationKey;
			}
			set
			{
				this.m_ViewStateValidationKey = value;
			}
		}

		// Token: 0x17001FFD RID: 8189
		// (get) Token: 0x06006FBD RID: 28605 RVA: 0x0033D620 File Offset: 0x0033B820
		// (set) Token: 0x06006FBE RID: 28606 RVA: 0x0033D628 File Offset: 0x0033B828
		internal string ViewStateDecryptionKey
		{
			get
			{
				return this.m_ViewStateDecryptionKey;
			}
			set
			{
				this.m_ViewStateDecryptionKey = value;
			}
		}

		// Token: 0x17001FFE RID: 8190
		// (get) Token: 0x06006FBF RID: 28607 RVA: 0x0033D631 File Offset: 0x0033B831
		// (set) Token: 0x06006FC0 RID: 28608 RVA: 0x0033D63C File Offset: 0x0033B83C
		public bool RecycleBinEnabled
		{
			get
			{
				return this.m_RecycleBinEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_RecycleBinEnabled != value)
				{
					if (!value)
					{
						for (int i = 0; i < this.Sites.Count; i++)
						{
							using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this.Sites[i]))
							{
								spsiteAdministration.RecycleBinDeleteAll();
							}
						}
					}
					this.m_RecycleBinEnabled = value;
				}
			}
		}

		// Token: 0x17001FFF RID: 8191
		// (get) Token: 0x06006FC1 RID: 28609 RVA: 0x0033D6CC File Offset: 0x0033B8CC
		// (set) Token: 0x06006FC2 RID: 28610 RVA: 0x0033D6D4 File Offset: 0x0033B8D4
		public bool RecycleBinCleanupEnabled
		{
			get
			{
				return this.m_RecycleBinCleanupEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_RecycleBinCleanupEnabled = value;
			}
		}

		// Token: 0x17002000 RID: 8192
		// (get) Token: 0x06006FC3 RID: 28611 RVA: 0x0033D700 File Offset: 0x0033B900
		// (set) Token: 0x06006FC4 RID: 28612 RVA: 0x0033D708 File Offset: 0x0033B908
		public int RecycleBinRetentionPeriod
		{
			get
			{
				return this.m_RecycleBinRetentionPeriod;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value <= 0 || value > 10000)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RecycleBinRetentionPeriod = value;
			}
		}

		// Token: 0x17002001 RID: 8193
		// (get) Token: 0x06006FC5 RID: 28613 RVA: 0x0033D756 File Offset: 0x0033B956
		// (set) Token: 0x06006FC6 RID: 28614 RVA: 0x0033D760 File Offset: 0x0033B960
		public int SecondStageRecycleBinQuota
		{
			get
			{
				return this.m_SecondStageRecycleBinQuota;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value < 0 || value > 500)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.m_SecondStageRecycleBinQuota > 0 && value == 0)
				{
					foreach (object obj in this.Sites)
					{
						SPSite spsite = (SPSite)obj;
						spsite.RecycleBin.DeleteAllSecondStageItems();
					}
				}
				this.m_SecondStageRecycleBinQuota = value;
			}
		}

		// Token: 0x17002002 RID: 8194
		// (get) Token: 0x06006FC7 RID: 28615 RVA: 0x0033D80C File Offset: 0x0033BA0C
		// (set) Token: 0x06006FC8 RID: 28616 RVA: 0x0033D849 File Offset: 0x0033BA49
		public Uri OfficialFileUrl
		{
			get
			{
				string text = this.m_OfficialFileUrl;
				if (string.IsNullOrEmpty(text))
				{
					text = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm).m_OfficialFileUrl;
				}
				if (!string.IsNullOrEmpty(text))
				{
					return new Uri(text);
				}
				return null;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OfficialFileUrl = ((value == null) ? null : value.AbsoluteUri);
			}
		}

		// Token: 0x17002003 RID: 8195
		// (get) Token: 0x06006FC9 RID: 28617 RVA: 0x0033D888 File Offset: 0x0033BA88
		// (set) Token: 0x06006FCA RID: 28618 RVA: 0x0033D8B6 File Offset: 0x0033BAB6
		public string OfficialFileName
		{
			get
			{
				string text = this.m_OfficialFileName;
				if (string.IsNullOrEmpty(text))
				{
					text = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm).m_OfficialFileName;
				}
				return text;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_OfficialFileName = value;
			}
		}

		// Token: 0x17002004 RID: 8196
		// (get) Token: 0x06006FCB RID: 28619 RVA: 0x0033D8E2 File Offset: 0x0033BAE2
		public Collection<SPOfficialFileHost> OfficialFileHosts
		{
			get
			{
				if (this.m_OfficialFileHosts == null)
				{
					this.m_OfficialFileHosts = new Collection<SPOfficialFileHost>();
				}
				return this.m_OfficialFileHosts;
			}
		}

		// Token: 0x17002005 RID: 8197
		// (get) Token: 0x06006FCC RID: 28620 RVA: 0x0033D8FD File Offset: 0x0033BAFD
		// (set) Token: 0x06006FCD RID: 28621 RVA: 0x0033D924 File Offset: 0x0033BB24
		public bool ScopeExternalConnectionsToSiteSubscriptions
		{
			get
			{
				return this.m_ScopeConnectionsToSiteGroup || base.Farm.FeatureDefinitions[SPWebApplication.SpoMarkerFeatureId] != null;
			}
			set
			{
				this.m_ScopeConnectionsToSiteGroup = value;
			}
		}

		// Token: 0x17002006 RID: 8198
		// (get) Token: 0x06006FCE RID: 28622 RVA: 0x0033D92D File Offset: 0x0033BB2D
		// (set) Token: 0x06006FCF RID: 28623 RVA: 0x0033D938 File Offset: 0x0033BB38
		[Obsolete("This member is obsolete.", false)]
		public bool DocumentConversionsEnabled
		{
			get
			{
				return this.m_fDocTransformsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				try
				{
					SPWssDocConversionsWIJD spwssDocConversionsWIJD = this.JobDefinitions.GetValue<SPWssDocConversionsWIJD>(SPWssDocConversionsWIJD.DefaultName);
					if (value)
					{
						if (spwssDocConversionsWIJD == null)
						{
							spwssDocConversionsWIJD = new SPWssDocConversionsWIJD(this);
						}
						spwssDocConversionsWIJD.Schedule = SPSchedule.FromString(this.m_DocTransformsSchedule);
						spwssDocConversionsWIJD.Update();
					}
					else if (spwssDocConversionsWIJD != null)
					{
						spwssDocConversionsWIJD.Delete();
					}
				}
				catch (ArgumentException)
				{
				}
				this.m_fDocTransformsEnabled = value;
			}
		}

		// Token: 0x17002007 RID: 8199
		// (get) Token: 0x06006FD0 RID: 28624 RVA: 0x0033D9D0 File Offset: 0x0033BBD0
		[Obsolete("This member is obsolete.", false)]
		public string DocumentConversionsLoadBalancerUrl
		{
			get
			{
				if (this.DocumentConversionsLoadBalancerServerId == Guid.Empty)
				{
					return string.Empty;
				}
				SPServer value = base.Farm.Servers.GetValue<SPServer>(this.DocumentConversionsLoadBalancerServerId);
				if (value != null)
				{
					foreach (SPServiceInstance spserviceInstance in value.ServiceInstances)
					{
						SPLoadBalancerServiceInstance sploadBalancerServiceInstance = spserviceInstance as SPLoadBalancerServiceInstance;
						if (sploadBalancerServiceInstance != null && sploadBalancerServiceInstance.Server.Id == this.DocumentConversionsLoadBalancerServerId)
						{
							return sploadBalancerServiceInstance.Url;
						}
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17002008 RID: 8200
		// (get) Token: 0x06006FD1 RID: 28625 RVA: 0x0033DA8C File Offset: 0x0033BC8C
		// (set) Token: 0x06006FD2 RID: 28626 RVA: 0x0033DA94 File Offset: 0x0033BC94
		[Obsolete("This member is obsolete.", false)]
		public string DocumentConversionsSchedule
		{
			get
			{
				return this.m_DocTransformsSchedule;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_DocTransformsSchedule = value;
				try
				{
					SPWssDocConversionsWIJD value2 = this.JobDefinitions.GetValue<SPWssDocConversionsWIJD>(SPWssDocConversionsWIJD.DefaultName);
					if (value2 != null)
					{
						value2.Schedule = SPSchedule.FromString(this.m_DocTransformsSchedule);
						value2.Update();
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}

		// Token: 0x17002009 RID: 8201
		// (get) Token: 0x06006FD3 RID: 28627 RVA: 0x0033DB14 File Offset: 0x0033BD14
		// (set) Token: 0x06006FD4 RID: 28628 RVA: 0x0033DB1C File Offset: 0x0033BD1C
		[Obsolete("This member is obsolete.", false)]
		public Guid DocumentConversionsLoadBalancerServerId
		{
			get
			{
				return this.m_DocTransformsLoadBalancerServerId;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_DocTransformsLoadBalancerServerId = value;
			}
		}

		// Token: 0x1700200A RID: 8202
		// (get) Token: 0x06006FD5 RID: 28629 RVA: 0x0033DB48 File Offset: 0x0033BD48
		[Obsolete("This member is obsolete.", false)]
		public SPDocumentConverterCollection DocumentConverters
		{
			get
			{
				return new SPDocumentConverterCollection(this);
			}
		}

		// Token: 0x1700200B RID: 8203
		// (get) Token: 0x06006FD6 RID: 28630 RVA: 0x0033DB50 File Offset: 0x0033BD50
		public SPPrefixCollection Prefixes
		{
			get
			{
				return this.m_Prefixes;
			}
		}

		// Token: 0x1700200C RID: 8204
		// (get) Token: 0x06006FD7 RID: 28631 RVA: 0x0033DB58 File Offset: 0x0033BD58
		// (set) Token: 0x06006FD8 RID: 28632 RVA: 0x0033DB60 File Offset: 0x0033BD60
		public bool SyndicationEnabled
		{
			get
			{
				return this.m_SyndicationEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SyndicationEnabled = value;
			}
		}

		// Token: 0x1700200D RID: 8205
		// (get) Token: 0x06006FD9 RID: 28633 RVA: 0x0033DB8C File Offset: 0x0033BD8C
		// (set) Token: 0x06006FDA RID: 28634 RVA: 0x0033DB9E File Offset: 0x0033BD9E
		public bool UserDefinedWorkflowsEnabled
		{
			get
			{
				return this.SharePoint2010WorkflowsEnabled && this.m_bUserDefinedWorkflowsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bUserDefinedWorkflowsEnabled = value;
			}
		}

		// Token: 0x1700200E RID: 8206
		// (get) Token: 0x06006FDB RID: 28635 RVA: 0x0033DBCA File Offset: 0x0033BDCA
		// (set) Token: 0x06006FDC RID: 28636 RVA: 0x0033DBD2 File Offset: 0x0033BDD2
		public bool SharePoint2010WorkflowsEnabled
		{
			get
			{
				return this.m_bSharepoint2010WorkflowsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bSharepoint2010WorkflowsEnabled = value;
			}
		}

		// Token: 0x1700200F RID: 8207
		// (get) Token: 0x06006FDD RID: 28637 RVA: 0x0033DBFE File Offset: 0x0033BDFE
		// (set) Token: 0x06006FDE RID: 28638 RVA: 0x0033DC06 File Offset: 0x0033BE06
		public bool EmailToNoPermissionWorkflowParticipantsEnabled
		{
			get
			{
				return this.m_bEmailToNoPermissionWorkflowUsers;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bEmailToNoPermissionWorkflowUsers = value;
			}
		}

		// Token: 0x17002010 RID: 8208
		// (get) Token: 0x06006FDF RID: 28639 RVA: 0x0033DC32 File Offset: 0x0033BE32
		// (set) Token: 0x06006FE0 RID: 28640 RVA: 0x0033DC3A File Offset: 0x0033BE3A
		public bool ExternalWorkflowParticipantsEnabled
		{
			get
			{
				return this.m_bExternalWorkflowUsersEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bExternalWorkflowUsersEnabled = value;
			}
		}

		// Token: 0x17002011 RID: 8209
		// (get) Token: 0x06006FE1 RID: 28641 RVA: 0x0033DC68 File Offset: 0x0033BE68
		// (set) Token: 0x06006FE2 RID: 28642 RVA: 0x0033DC98 File Offset: 0x0033BE98
		public uint? UserDefinedWorkflowMaximumComplexity
		{
			get
			{
				if (this.m_userDefinedWorkflowMaximumComplexity < 0)
				{
					return null;
				}
				return new uint?(Convert.ToUInt32(this.m_userDefinedWorkflowMaximumComplexity));
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					this.m_userDefinedWorkflowMaximumComplexity = -1;
					return;
				}
				this.m_userDefinedWorkflowMaximumComplexity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17002012 RID: 8210
		// (get) Token: 0x06006FE3 RID: 28643 RVA: 0x0033DCEF File Offset: 0x0033BEEF
		// (set) Token: 0x06006FE4 RID: 28644 RVA: 0x0033DCF7 File Offset: 0x0033BEF7
		internal bool BlockMalformedXOMLWorkflows
		{
			get
			{
				return this.m_blockMalformedXOMLWorkflows;
			}
			set
			{
				this.m_blockMalformedXOMLWorkflows = value;
			}
		}

		// Token: 0x17002013 RID: 8211
		// (get) Token: 0x06006FE5 RID: 28645 RVA: 0x0033DD00 File Offset: 0x0033BF00
		// (set) Token: 0x06006FE6 RID: 28646 RVA: 0x0033DD08 File Offset: 0x0033BF08
		public bool BlockNewContentDatabaseWhenMounting
		{
			get
			{
				return this.m_blockNewContentDatabaseWhenMounting;
			}
			set
			{
				this.m_blockNewContentDatabaseWhenMounting = value;
			}
		}

		// Token: 0x17002014 RID: 8212
		// (get) Token: 0x06006FE7 RID: 28647 RVA: 0x0033DD11 File Offset: 0x0033BF11
		// (set) Token: 0x06006FE8 RID: 28648 RVA: 0x0033DD19 File Offset: 0x0033BF19
		public bool AllowDesigner
		{
			get
			{
				return this.m_bSharePointDesignerEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bSharePointDesignerEnabled = value;
			}
		}

		// Token: 0x17002015 RID: 8213
		// (get) Token: 0x06006FE9 RID: 28649 RVA: 0x0033DD45 File Offset: 0x0033BF45
		// (set) Token: 0x06006FEA RID: 28650 RVA: 0x0033DD4D File Offset: 0x0033BF4D
		public bool AllowRevertFromTemplate
		{
			get
			{
				return this.m_bDetachFromTemplateEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bDetachFromTemplateEnabled = value;
			}
		}

		// Token: 0x17002016 RID: 8214
		// (get) Token: 0x06006FEB RID: 28651 RVA: 0x0033DD79 File Offset: 0x0033BF79
		// (set) Token: 0x06006FEC RID: 28652 RVA: 0x0033DD81 File Offset: 0x0033BF81
		public bool AllowMasterPageEditing
		{
			get
			{
				return this.m_bMasterPageAndLayoutPageCustomizationEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bMasterPageAndLayoutPageCustomizationEnabled = value;
			}
		}

		// Token: 0x17002017 RID: 8215
		// (get) Token: 0x06006FED RID: 28653 RVA: 0x0033DDAD File Offset: 0x0033BFAD
		// (set) Token: 0x06006FEE RID: 28654 RVA: 0x0033DDB5 File Offset: 0x0033BFB5
		public bool ShowURLStructure
		{
			get
			{
				return this.m_bURLStructureVisibilityEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bURLStructureVisibilityEnabled = value;
			}
		}

		// Token: 0x17002018 RID: 8216
		// (get) Token: 0x06006FEF RID: 28655 RVA: 0x0033DDE1 File Offset: 0x0033BFE1
		// (set) Token: 0x06006FF0 RID: 28656 RVA: 0x0033DDE9 File Offset: 0x0033BFE9
		public string RequiredDesignerVersion
		{
			get
			{
				return this.m_RequiredDesignerVersion;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_RequiredDesignerVersion = value;
			}
		}

		// Token: 0x17002019 RID: 8217
		// (get) Token: 0x06006FF1 RID: 28657 RVA: 0x0033DE15 File Offset: 0x0033C015
		// (set) Token: 0x06006FF2 RID: 28658 RVA: 0x0033DE1D File Offset: 0x0033C01D
		public string DesignerDownloadUrl
		{
			get
			{
				return this.m_DesignerDownloadUrl;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_DesignerDownloadUrl = value;
			}
		}

		// Token: 0x1700201A RID: 8218
		// (get) Token: 0x06006FF3 RID: 28659 RVA: 0x0033DE49 File Offset: 0x0033C049
		// (set) Token: 0x06006FF4 RID: 28660 RVA: 0x0033DE5B File Offset: 0x0033C05B
		public bool AllowCreateDeclarativeWorkflow
		{
			get
			{
				return this.m_bCreateDeclarativeWorkflowEnabled && this.SharePoint2010WorkflowsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator() || !this.SharePoint2010WorkflowsEnabled)
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bCreateDeclarativeWorkflowEnabled = value;
			}
		}

		// Token: 0x1700201B RID: 8219
		// (get) Token: 0x06006FF5 RID: 28661 RVA: 0x0033DE8F File Offset: 0x0033C08F
		// (set) Token: 0x06006FF6 RID: 28662 RVA: 0x0033DEA1 File Offset: 0x0033C0A1
		public bool AllowSavePublishDeclarativeWorkflow
		{
			get
			{
				return this.m_bSavePublishDeclarativeWorkflowEnabled && this.SharePoint2010WorkflowsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator() || !this.SharePoint2010WorkflowsEnabled)
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bSavePublishDeclarativeWorkflowEnabled = value;
			}
		}

		// Token: 0x1700201C RID: 8220
		// (get) Token: 0x06006FF7 RID: 28663 RVA: 0x0033DED5 File Offset: 0x0033C0D5
		// (set) Token: 0x06006FF8 RID: 28664 RVA: 0x0033DEE7 File Offset: 0x0033C0E7
		public bool AllowSaveDeclarativeWorkflowAsTemplate
		{
			get
			{
				return this.m_bSaveDeclarativeWorkflowAsTemplateEnabled && this.SharePoint2010WorkflowsEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator() || !this.SharePoint2010WorkflowsEnabled)
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bSaveDeclarativeWorkflowAsTemplateEnabled = value;
			}
		}

		// Token: 0x1700201D RID: 8221
		// (get) Token: 0x06006FF9 RID: 28665 RVA: 0x0033DF1C File Offset: 0x0033C11C
		public SPJobDefinitionCollection JobDefinitions
		{
			get
			{
				SPJobDefinitionCollection spjobDefinitionCollection = this.m_JobDefinitions;
				if (spjobDefinitionCollection == null)
				{
					spjobDefinitionCollection = new SPJobDefinitionCollection(this);
					this.m_JobDefinitions = spjobDefinitionCollection;
				}
				return spjobDefinitionCollection;
			}
		}

		// Token: 0x1700201E RID: 8222
		// (get) Token: 0x06006FFA RID: 28666 RVA: 0x0033DF42 File Offset: 0x0033C142
		public SPRunningJobCollection RunningJobs
		{
			get
			{
				return new SPRunningJobCollection(this);
			}
		}

		// Token: 0x1700201F RID: 8223
		// (get) Token: 0x06006FFB RID: 28667 RVA: 0x0033DF4A File Offset: 0x0033C14A
		public IEnumerable<SPJobHistory> JobHistoryEntries
		{
			get
			{
				return new SPJobHistoryEntries(this);
			}
		}

		// Token: 0x17002020 RID: 8224
		// (get) Token: 0x06006FFC RID: 28668 RVA: 0x0033DF52 File Offset: 0x0033C152
		// (set) Token: 0x06006FFD RID: 28669 RVA: 0x0033DF5A File Offset: 0x0033C15A
		public bool ForceseekEnabled
		{
			get
			{
				return this.m_ForceseekEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_ForceseekEnabled = value;
			}
		}

		// Token: 0x17002021 RID: 8225
		// (get) Token: 0x06006FFE RID: 28670 RVA: 0x0033DF8B File Offset: 0x0033C18B
		// (set) Token: 0x06006FFF RID: 28671 RVA: 0x0033DF93 File Offset: 0x0033C193
		public bool CrossDomainPhotosEnabled
		{
			get
			{
				return this.m_CrossDomainPhotosEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_CrossDomainPhotosEnabled = value;
			}
		}

		// Token: 0x17002022 RID: 8226
		// (get) Token: 0x06007000 RID: 28672 RVA: 0x0033DFC4 File Offset: 0x0033C1C4
		// (set) Token: 0x06007001 RID: 28673 RVA: 0x0033DFCC File Offset: 0x0033C1CC
		public bool UserPhotoImportEnabled
		{
			get
			{
				return this.m_UserPhotoImportEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_UserPhotoImportEnabled = value;
			}
		}

		// Token: 0x17002023 RID: 8227
		// (get) Token: 0x06007002 RID: 28674 RVA: 0x0033DFFD File Offset: 0x0033C1FD
		// (set) Token: 0x06007003 RID: 28675 RVA: 0x0033E005 File Offset: 0x0033C205
		public bool UserPhotoOnlineImportEnabled
		{
			get
			{
				return this.m_UserPhotoOnlineImportEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_UserPhotoOnlineImportEnabled = value;
			}
		}

		// Token: 0x17002024 RID: 8228
		// (get) Token: 0x06007004 RID: 28676 RVA: 0x0033E036 File Offset: 0x0033C236
		// (set) Token: 0x06007005 RID: 28677 RVA: 0x0033E03E File Offset: 0x0033C23E
		public double UserPhotoExpiration
		{
			get
			{
				return this.m_UserPhotoExpiration;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_UserPhotoExpiration = value;
			}
		}

		// Token: 0x17002025 RID: 8229
		// (get) Token: 0x06007006 RID: 28678 RVA: 0x0033E06F File Offset: 0x0033C26F
		// (set) Token: 0x06007007 RID: 28679 RVA: 0x0033E077 File Offset: 0x0033C277
		public double UserPhotoErrorExpiration
		{
			get
			{
				return this.m_UserPhotoErrorExpiration;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied", new object[0]));
				}
				this.m_UserPhotoErrorExpiration = value;
			}
		}

		// Token: 0x17002026 RID: 8230
		// (get) Token: 0x06007008 RID: 28680 RVA: 0x0033E0A8 File Offset: 0x0033C2A8
		// (set) Token: 0x06007009 RID: 28681 RVA: 0x0033E0B0 File Offset: 0x0033C2B0
		public string FileNotFoundPage
		{
			get
			{
				return this.m_FileNotFoundPage;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_FileNotFoundPage = value;
			}
		}

		// Token: 0x17002027 RID: 8231
		// (get) Token: 0x0600700A RID: 28682 RVA: 0x0033E0DC File Offset: 0x0033C2DC
		// (set) Token: 0x0600700B RID: 28683 RVA: 0x0033E0E4 File Offset: 0x0033C2E4
		public virtual bool IsAdministrationWebApplication
		{
			get
			{
				return this.m_isAdministrationWebApplication;
			}
			set
			{
				this.m_isAdministrationWebApplication = value;
			}
		}

		// Token: 0x17002028 RID: 8232
		// (get) Token: 0x0600700C RID: 28684 RVA: 0x0033E0F0 File Offset: 0x0033C2F0
		public SPPeoplePickerSettings PeoplePickerSettings
		{
			get
			{
				SPPeoplePickerSettings sppeoplePickerSettings = this.m_PeoplePickerSettings;
				if (sppeoplePickerSettings == null)
				{
					sppeoplePickerSettings = new SPPeoplePickerSettings();
					this.m_PeoplePickerSettings = sppeoplePickerSettings;
				}
				return sppeoplePickerSettings;
			}
		}

		// Token: 0x17002029 RID: 8233
		// (get) Token: 0x0600700D RID: 28685 RVA: 0x0033E115 File Offset: 0x0033C315
		// (set) Token: 0x0600700E RID: 28686 RVA: 0x0033E11D File Offset: 0x0033C31D
		public bool MetaWeblogEnabled
		{
			get
			{
				return this.m_MetaWeblogEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MetaWeblogEnabled = value;
			}
		}

		// Token: 0x1700202A RID: 8234
		// (get) Token: 0x0600700F RID: 28687 RVA: 0x0033E149 File Offset: 0x0033C349
		// (set) Token: 0x06007010 RID: 28688 RVA: 0x0033E151 File Offset: 0x0033C351
		public bool MetaWeblogAuthenticationEnabled
		{
			get
			{
				return this.m_MetaWeblogAuthenticationEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MetaWeblogAuthenticationEnabled = value;
			}
		}

		// Token: 0x1700202B RID: 8235
		// (get) Token: 0x06007011 RID: 28689 RVA: 0x0033E17D File Offset: 0x0033C37D
		// (set) Token: 0x06007012 RID: 28690 RVA: 0x0033E185 File Offset: 0x0033C385
		public bool MasterPageReferenceEnabled
		{
			get
			{
				return this.m_MasterPageReferenceEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MasterPageReferenceEnabled = value;
			}
		}

		// Token: 0x1700202C RID: 8236
		// (get) Token: 0x06007013 RID: 28691 RVA: 0x0033E1B1 File Offset: 0x0033C3B1
		// (set) Token: 0x06007014 RID: 28692 RVA: 0x0033E1B9 File Offset: 0x0033C3B9
		public uint SyncSiteProvisioningThrottle
		{
			get
			{
				return this.m_syncSiteProvisioningThrottle;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_syncSiteProvisioningThrottle = value;
			}
		}

		// Token: 0x1700202D RID: 8237
		// (get) Token: 0x06007015 RID: 28693 RVA: 0x0033E1E5 File Offset: 0x0033C3E5
		// (set) Token: 0x06007016 RID: 28694 RVA: 0x0033E1ED File Offset: 0x0033C3ED
		public uint SyncSiteProvisioningWaitTime
		{
			get
			{
				return this.m_syncSiteProvisioningWaitTime;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_syncSiteProvisioningWaitTime = value;
			}
		}

		// Token: 0x1700202E RID: 8238
		// (get) Token: 0x06007017 RID: 28695 RVA: 0x0033E219 File Offset: 0x0033C419
		// (set) Token: 0x06007018 RID: 28696 RVA: 0x0033E221 File Offset: 0x0033C421
		public uint SyncSiteProvisioningDBThrottle
		{
			get
			{
				return this.m_syncSiteProvisioningDBThrottle;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_syncSiteProvisioningDBThrottle = value;
			}
		}

		// Token: 0x06007019 RID: 28697 RVA: 0x0033E24D File Offset: 0x0033C44D
		private void InitializeCustomDictionary()
		{
			this.m_LayoutsMappedPaths = new Dictionary<SPWebApplication.SPCustomPage, string>();
		}

		// Token: 0x0600701A RID: 28698 RVA: 0x0033E25A File Offset: 0x0033C45A
		private void InitializeVersionedCustomDictionary()
		{
			this.m_VersionedLayoutsMappedPaths = new Dictionary<SPWebApplication.SPCustomPage, SPWebApplication.SPVersionedPagePaths>();
		}

		// Token: 0x0600701B RID: 28699 RVA: 0x0033E268 File Offset: 0x0033C468
		public bool UpdateMappedPage(SPWebApplication.SPCustomPage key, string newValue)
		{
			if (!SPWebApplication.IsSpo)
			{
				return this.UpdateVersionedMappedPage(key, 15, newValue);
			}
			if (this.m_LayoutsMappedPaths == null)
			{
				this.InitializeCustomDictionary();
			}
			if (string.IsNullOrEmpty(newValue) || newValue.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					this.m_LayoutsMappedPaths[key] = newValue;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600701C RID: 28700 RVA: 0x0033E2E0 File Offset: 0x0033C4E0
		public bool UpdateVersionedMappedPage(SPWebApplication.SPCustomPage key, int compatibilityLevel, string newValue)
		{
			if (SPWebApplication.IsSpo)
			{
				ULS.SendTraceTag(8741659U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UpdateVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
				throw new NotImplementedException();
			}
			bool flag = false;
			bool flag2 = string.IsNullOrEmpty(newValue);
			if (flag2)
			{
				newValue = null;
			}
			if (!flag2 && !Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
			{
				flag = false;
			}
			else if (!flag2 && !Microsoft.SharePoint.Utilities.SPUtility.IsLayoutsUriPathValid(compatibilityLevel, newValue))
			{
				flag = false;
			}
			else
			{
				if (this.m_VersionedLayoutsMappedPaths == null)
				{
					this.InitializeVersionedCustomDictionary();
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					bool flag3 = this.m_VersionedLayoutsMappedPaths.ContainsKey(key);
					bool flag4 = flag3 && null != this.m_VersionedLayoutsMappedPaths[key];
					if (flag2)
					{
						if (flag4)
						{
							this.m_VersionedLayoutsMappedPaths[key].ClearPagePath(compatibilityLevel);
							flag = true;
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						if (!flag3)
						{
							this.m_VersionedLayoutsMappedPaths.Add(key, new SPWebApplication.SPVersionedPagePaths());
						}
						else if (!flag4)
						{
							this.m_VersionedLayoutsMappedPaths[key] = new SPWebApplication.SPVersionedPagePaths();
						}
						flag = this.m_VersionedLayoutsMappedPaths[key].SetPagePath(compatibilityLevel, newValue);
					}
				}
			}
			return flag;
		}

		// Token: 0x0600701D RID: 28701 RVA: 0x0033E400 File Offset: 0x0033C600
		public string GetMappedPage(SPWebApplication.SPCustomPage key)
		{
			string text = null;
			if (!SPWebApplication.IsSpo)
			{
				text = this.GetVersionedMappedPage(key, 15);
			}
			else if (this.m_LayoutsMappedPaths != null)
			{
				using (SPInitializeOnceLock.AcquireReaderLock())
				{
					this.m_LayoutsMappedPaths.TryGetValue(key, out text);
				}
			}
			return text;
		}

		// Token: 0x0600701E RID: 28702 RVA: 0x0033E45C File Offset: 0x0033C65C
		public string GetVersionedMappedPage(SPWebApplication.SPCustomPage key, int compatibilityLevel)
		{
			if (SPWebApplication.IsSpo)
			{
				ULS.SendTraceTag(8741660U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
				throw new NotImplementedException();
			}
			string text = null;
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
			{
				text = null;
			}
			else if (this.m_VersionedLayoutsMappedPaths != null)
			{
				SPWebApplication.SPVersionedPagePaths spversionedPagePaths = null;
				using (SPInitializeOnceLock.AcquireReaderLock())
				{
					if (this.m_VersionedLayoutsMappedPaths.TryGetValue(key, out spversionedPagePaths) && spversionedPagePaths != null)
					{
						text = spversionedPagePaths.GetPagePath(compatibilityLevel);
					}
				}
			}
			return text;
		}

		// Token: 0x0600701F RID: 28703 RVA: 0x0033E4E4 File Offset: 0x0033C6E4
		public string GetMappedPage(string page)
		{
			if (string.IsNullOrEmpty(page))
			{
				ULS.SendTraceTag(8741661U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetMappedPage called with null or empty input.  Returning 'null'.");
				return null;
			}
			if (!SPWebApplication.IsSpo)
			{
				return this.GetVersionedMappedPage(page);
			}
			if (this.m_ReverseLookupMappedPaths == null)
			{
				this.PopulateReverseLookupPaths();
			}
			using (SPInitializeOnceLock.AcquireReaderLock())
			{
				if (!this.m_ReverseLookupMappedPaths.ContainsKey(page.ToUpperInvariant()))
				{
					return null;
				}
			}
			SPWebApplication.SPCustomPage spcustomPage;
			using (SPInitializeOnceLock.AcquireReaderLock())
			{
				this.m_ReverseLookupMappedPaths.TryGetValue(page.ToUpperInvariant(), out spcustomPage);
			}
			return this.GetMappedPage(spcustomPage);
		}

		// Token: 0x06007020 RID: 28704 RVA: 0x0033E5A4 File Offset: 0x0033C7A4
		public string GetVersionedMappedPage(string page)
		{
			if (SPWebApplication.IsSpo)
			{
				ULS.SendTraceTag(8741662U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
				throw new NotImplementedException();
			}
			if (string.IsNullOrEmpty(page))
			{
				ULS.SendTraceTag(8741663U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The page argument is null or empty.");
				return null;
			}
			if (this.m_VersionedReverseLookupMappedPaths == null)
			{
				this.PopulateVersionedReverseLookupPaths();
			}
			using (SPInitializeOnceLock.AcquireReaderLock())
			{
				if (!this.m_VersionedReverseLookupMappedPaths.ContainsKey(page.ToUpperInvariant()))
				{
					return null;
				}
			}
			KeyValuePair<SPWebApplication.SPCustomPage, int> keyValuePair;
			this.m_VersionedReverseLookupMappedPaths.TryGetValue(page.ToUpperInvariant(), out keyValuePair);
			return this.GetVersionedMappedPage(keyValuePair.Key, keyValuePair.Value);
		}

		// Token: 0x1700202F RID: 8239
		// (get) Token: 0x06007021 RID: 28705 RVA: 0x0033E668 File Offset: 0x0033C868
		internal bool IsEmailServerSet
		{
			get
			{
				SPOutboundMailServiceInstance outboundMailServiceInstance = this.OutboundMailServiceInstance;
				return outboundMailServiceInstance != null && !string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address);
			}
		}

		// Token: 0x17002030 RID: 8240
		// (get) Token: 0x06007022 RID: 28706 RVA: 0x0033E69A File Offset: 0x0033C89A
		internal bool RequestAccessEnabled
		{
			get
			{
				return this.IsEmailServerSet && !base.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
			}
		}

		// Token: 0x17002031 RID: 8241
		// (get) Token: 0x06007023 RID: 28707 RVA: 0x0033E6C0 File Offset: 0x0033C8C0
		public SPClientCallableSettings ClientCallableSettings
		{
			get
			{
				SPClientCallableSettings spclientCallableSettings = this.m_ClientCallableSettings;
				if (spclientCallableSettings == null)
				{
					spclientCallableSettings = new SPClientCallableSettings();
					this.m_ClientCallableSettings = spclientCallableSettings;
				}
				return spclientCallableSettings;
			}
		}

		// Token: 0x17002032 RID: 8242
		// (get) Token: 0x06007024 RID: 28708 RVA: 0x0033E6E8 File Offset: 0x0033C8E8
		internal SPLicenseClaimsManager UserLicenseClaimsManager
		{
			get
			{
				SPLicenseClaimsManager splicenseClaimsManager = base.GetChild<SPLicenseClaimsManager>();
				if (splicenseClaimsManager == null)
				{
					ULS.SendTraceTag(1353874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating the SPWebApplication ({0}) default claim to user license manager for SharePoint licenses.", new object[] { string.IsNullOrEmpty(this.Name) ? "<No name>" : this.Name });
					splicenseClaimsManager = SPLicenseClaimsManager.EnsureDefaultSettings(this);
				}
				return splicenseClaimsManager;
			}
		}

		// Token: 0x17002033 RID: 8243
		// (get) Token: 0x06007025 RID: 28709 RVA: 0x0033E748 File Offset: 0x0033C948
		// (set) Token: 0x06007026 RID: 28710 RVA: 0x0033E74B File Offset: 0x0033C94B
		public bool LookupDropDownUseStandardControl
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17002034 RID: 8244
		// (get) Token: 0x06007027 RID: 28711 RVA: 0x0033E750 File Offset: 0x0033C950
		internal SPLargeListThrottleSettings LargeListThrottleSettings
		{
			get
			{
				SPLargeListThrottleSettings splargeListThrottleSettings = base.GetChild<SPLargeListThrottleSettings>();
				if (splargeListThrottleSettings == null)
				{
					splargeListThrottleSettings = SPLargeListThrottleSettings.EnsureDefaultSettings(this);
				}
				return splargeListThrottleSettings;
			}
		}

		// Token: 0x17002035 RID: 8245
		// (get) Token: 0x06007028 RID: 28712 RVA: 0x0033E778 File Offset: 0x0033C978
		public SPSiteUpgradeThrottleSettings SiteUpgradeThrottleSettings
		{
			get
			{
				SPSiteUpgradeThrottleSettings spsiteUpgradeThrottleSettings = base.GetChild<SPSiteUpgradeThrottleSettings>();
				if (spsiteUpgradeThrottleSettings == null)
				{
					spsiteUpgradeThrottleSettings = SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(this);
				}
				return spsiteUpgradeThrottleSettings;
			}
		}

		// Token: 0x17002036 RID: 8246
		// (get) Token: 0x06007029 RID: 28713 RVA: 0x0033E79D File Offset: 0x0033C99D
		public SPHttpThrottleSettings HttpThrottleSettings
		{
			get
			{
				return SPHttpThrottleSettings.GetHttpThrottleSettings(this);
			}
		}

		// Token: 0x17002037 RID: 8247
		// (get) Token: 0x0600702A RID: 28714 RVA: 0x0033E7A5 File Offset: 0x0033C9A5
		public SPRequestManagementSettings RequestManagementSettings
		{
			get
			{
				return SPRequestManagementSettings.GetRequestManagementSettings(this);
			}
		}

		// Token: 0x17002038 RID: 8248
		// (get) Token: 0x0600702B RID: 28715 RVA: 0x0033E7B0 File Offset: 0x0033C9B0
		// (set) Token: 0x0600702C RID: 28716 RVA: 0x0033E7DC File Offset: 0x0033C9DC
		public SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
		{
			get
			{
				SPServiceApplicationProxyGroup serviceApplicationProxyGroup = this.m_ServiceApplicationProxyGroup;
				if (null == serviceApplicationProxyGroup)
				{
					return SPServiceApplicationProxyGroup.GetDefault(base.Farm);
				}
				return serviceApplicationProxyGroup;
			}
			set
			{
				if (this.ServiceApplicationProxyGroup != value)
				{
					this.Details["ServiceApplicationProxyGroup"] = ((value != null) ? value.DisplayName : "");
				}
				if (value == SPServiceApplicationProxyGroup.GetDefault(base.Farm))
				{
					this.m_ServiceApplicationProxyGroup = null;
				}
				else
				{
					this.m_ServiceApplicationProxyGroup = value;
				}
				this.m_ServiceApplicationProxyGroupUpdated = true;
			}
		}

		// Token: 0x17002039 RID: 8249
		// (get) Token: 0x0600702D RID: 28717 RVA: 0x0033E847 File Offset: 0x0033CA47
		// (set) Token: 0x0600702E RID: 28718 RVA: 0x0033E850 File Offset: 0x0033CA50
		public bool UseClaimsAuthentication
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled;
			}
			set
			{
				if (value != this.m_ClaimsAuthenticationEnabled)
				{
					if (this is SPAdministrationWebApplication)
					{
						throw new InvalidOperationException();
					}
					this.m_ClaimsAuthenticationEnabled = value;
					foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
					{
						sppolicyCollection.DirtyPolicyCache();
					}
					foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
					{
						spiisSettings.ClaimsAuthenticationEnabled = value;
					}
				}
			}
		}

		// Token: 0x1700203A RID: 8250
		// (get) Token: 0x0600702F RID: 28719 RVA: 0x0033E910 File Offset: 0x0033CB10
		// (set) Token: 0x06007030 RID: 28720 RVA: 0x0033E918 File Offset: 0x0033CB18
		public IEnumerable<string> EnabledClaimProviders
		{
			get
			{
				return this.m_EnabledClaimProviders;
			}
			set
			{
				if (value == null)
				{
					this.m_EnabledClaimProviders = null;
					return;
				}
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				HashSet<string> hashSet = new HashSet<string>();
				foreach (string text in value)
				{
					if (!string.IsNullOrEmpty(text) && local.DoesClaimProviderExist(text))
					{
						hashSet.Add(text);
					}
				}
				this.m_EnabledClaimProviders = new List<string>(hashSet);
			}
		}

		// Token: 0x1700203B RID: 8251
		// (get) Token: 0x06007031 RID: 28721 RVA: 0x0033E998 File Offset: 0x0033CB98
		public override string DisplayName
		{
			get
			{
				if (this.IsAdministrationWebApplication)
				{
					return this.DefaultServerComment;
				}
				return base.Name;
			}
		}

		// Token: 0x1700203C RID: 8252
		// (get) Token: 0x06007032 RID: 28722 RVA: 0x0033E9AF File Offset: 0x0033CBAF
		// (set) Token: 0x06007033 RID: 28723 RVA: 0x0033E9B7 File Offset: 0x0033CBB7
		public bool AllowSilverlightPrompt
		{
			get
			{
				return this.m_AllowSilverlightPrompt;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AllowSilverlightPrompt = value;
			}
		}

		// Token: 0x1700203D RID: 8253
		// (get) Token: 0x06007034 RID: 28724 RVA: 0x0033E9E3 File Offset: 0x0033CBE3
		// (set) Token: 0x06007035 RID: 28725 RVA: 0x0033E9EB File Offset: 0x0033CBEB
		public bool BrowserCEIPEnabled
		{
			get
			{
				return this.m_BrowserCEIPEnabled;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_BrowserCEIPEnabled = value;
			}
		}

		// Token: 0x1700203E RID: 8254
		// (get) Token: 0x06007036 RID: 28726 RVA: 0x0033EA17 File Offset: 0x0033CC17
		// (set) Token: 0x06007037 RID: 28727 RVA: 0x0033EA1F File Offset: 0x0033CC1F
		public bool AllowAnalyticsCookieForAnonymousUsers
		{
			get
			{
				return this.m_AllowAnalyticsCookieForAnonymousUsers;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AllowAnalyticsCookieForAnonymousUsers = value;
			}
		}

		// Token: 0x1700203F RID: 8255
		// (get) Token: 0x06007038 RID: 28728 RVA: 0x0033EA4B File Offset: 0x0033CC4B
		// (set) Token: 0x06007039 RID: 28729 RVA: 0x0033EA53 File Offset: 0x0033CC53
		public bool CellStorageWebServiceEnabled
		{
			get
			{
				return this.m_CellStorageWebServiceEnabled;
			}
			set
			{
				this.m_CellStorageWebServiceEnabled = value;
			}
		}

		// Token: 0x17002040 RID: 8256
		// (get) Token: 0x0600703A RID: 28730 RVA: 0x0033EA5C File Offset: 0x0033CC5C
		public SPSiteSubscriptionCollection SiteSubscriptions
		{
			get
			{
				return new SPSiteSubscriptionCollection(this);
			}
		}

		// Token: 0x17002041 RID: 8257
		// (get) Token: 0x0600703B RID: 28731 RVA: 0x0033EA64 File Offset: 0x0033CC64
		public static SPWebApplication Context
		{
			get
			{
				if (HttpContext.Current == null)
				{
					throw new InvalidOperationException();
				}
				return SPWebApplication.LookupContextWebApplication();
			}
		}

		// Token: 0x17002042 RID: 8258
		// (get) Token: 0x0600703C RID: 28732 RVA: 0x0033EA78 File Offset: 0x0033CC78
		// (set) Token: 0x0600703D RID: 28733 RVA: 0x0033EA8F File Offset: 0x0033CC8F
		public bool DisableCoauthoring
		{
			get
			{
				return this.WebService.DisableCoauthoring || this.m_DisableCoauthoring;
			}
			set
			{
				this.m_DisableCoauthoring = value;
			}
		}

		// Token: 0x17002043 RID: 8259
		// (get) Token: 0x0600703E RID: 28734 RVA: 0x0033EA98 File Offset: 0x0033CC98
		// (set) Token: 0x0600703F RID: 28735 RVA: 0x0033EAA0 File Offset: 0x0033CCA0
		public bool RenderingFromMetainfoEnabled
		{
			get
			{
				return this.m_RenderingFromMetainfoEnabled;
			}
			set
			{
				this.m_RenderingFromMetainfoEnabled = value;
			}
		}

		// Token: 0x17002044 RID: 8260
		// (get) Token: 0x06007040 RID: 28736 RVA: 0x0033EAA9 File Offset: 0x0033CCA9
		// (set) Token: 0x06007041 RID: 28737 RVA: 0x0033EAB1 File Offset: 0x0033CCB1
		public bool AllowHighCharacterListFolderNames
		{
			get
			{
				return this.m_AllowHighCharacterListFolderNames;
			}
			set
			{
				this.m_AllowHighCharacterListFolderNames = value;
			}
		}

		// Token: 0x17002045 RID: 8261
		// (get) Token: 0x06007042 RID: 28738 RVA: 0x0033EABA File Offset: 0x0033CCBA
		// (set) Token: 0x06007043 RID: 28739 RVA: 0x0033EADC File Offset: 0x0033CCDC
		public SPCompatibilityRange CompatibilityRange
		{
			get
			{
				if (this.m_CompatibilityRange == null)
				{
					this.m_CompatibilityRange = new SPCompatibilityRange(this.m_CompatibilityRangeString);
				}
				return this.m_CompatibilityRange;
			}
			set
			{
				if (value == null)
				{
					throw new SPException("WebApplication CompatibilityRange cannot be null");
				}
				if (Microsoft.SharePoint.Utilities.SPUtility.Block14ModeSite() && !SPCompatibilityRange.NewVersion.Equals(value))
				{
					throw new SPException("WebApplication CompatibilityRange is out of range");
				}
				this.m_CompatibilityRange = value;
				this.m_CompatibilityRangeString = this.m_CompatibilityRange.Serialize();
			}
		}

		// Token: 0x17002046 RID: 8262
		// (get) Token: 0x06007044 RID: 28740 RVA: 0x0033EB2E File Offset: 0x0033CD2E
		// (set) Token: 0x06007045 RID: 28741 RVA: 0x0033EB36 File Offset: 0x0033CD36
		public bool AllowSelfServiceUpgradeEvaluation
		{
			get
			{
				return this.m_AllowSelfServiceUpgrade;
			}
			set
			{
				this.m_AllowSelfServiceUpgrade = value;
			}
		}

		// Token: 0x17002047 RID: 8263
		// (get) Token: 0x06007046 RID: 28742 RVA: 0x0033EB3F File Offset: 0x0033CD3F
		// (set) Token: 0x06007047 RID: 28743 RVA: 0x0033EB47 File Offset: 0x0033CD47
		public uint UpgradeReminderDelay
		{
			get
			{
				return this.m_UpgradeReminderDelay;
			}
			set
			{
				this.m_UpgradeReminderDelay = value;
			}
		}

		// Token: 0x17002048 RID: 8264
		// (get) Token: 0x06007048 RID: 28744 RVA: 0x0033EB50 File Offset: 0x0033CD50
		// (set) Token: 0x06007049 RID: 28745 RVA: 0x0033EB58 File Offset: 0x0033CD58
		public string UpgradeMaintenanceLink
		{
			get
			{
				return this.m_UpgradeMaintenanceLink;
			}
			set
			{
				this.m_UpgradeMaintenanceLink = value;
			}
		}

		// Token: 0x17002049 RID: 8265
		// (get) Token: 0x0600704A RID: 28746 RVA: 0x0033EB61 File Offset: 0x0033CD61
		// (set) Token: 0x0600704B RID: 28747 RVA: 0x0033EB69 File Offset: 0x0033CD69
		public string ReadOnlyMaintenanceLink
		{
			get
			{
				return this.m_ReadOnlyMaintenanceLink;
			}
			set
			{
				this.m_ReadOnlyMaintenanceLink = value;
			}
		}

		// Token: 0x1700204A RID: 8266
		// (get) Token: 0x0600704C RID: 28748 RVA: 0x0033EB72 File Offset: 0x0033CD72
		internal string WorkflowConfigurationSettings
		{
			get
			{
				return this.m_WorkflowConfigurationSettings;
			}
		}

		// Token: 0x1700204B RID: 8267
		// (get) Token: 0x0600704D RID: 28749 RVA: 0x0033EB7A File Offset: 0x0033CD7A
		// (set) Token: 0x0600704E RID: 28750 RVA: 0x0033EB8C File Offset: 0x0033CD8C
		public SPUserSettingsProvider UserSettingsProvider
		{
			get
			{
				return SPUserSettingsProviderManager.Local.GetUserSettingsProvider(this.m_userSettingsProviderIdentifier);
			}
			set
			{
				if (value != null)
				{
					this.m_userSettingsProviderIdentifier = value.ProviderIdentifier;
					return;
				}
				this.m_userSettingsProviderIdentifier = Guid.Empty;
			}
		}

		// Token: 0x1700204C RID: 8268
		// (get) Token: 0x06007050 RID: 28752 RVA: 0x0033EBAB File Offset: 0x0033CDAB
		// (set) Token: 0x0600704F RID: 28751 RVA: 0x0033EBA9 File Offset: 0x0033CDA9
		[Obsolete("This property is obsolete. All data is cleaned up at write-time.")]
		public string[] CellStorageDataCleanupExcludedDocTypes
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700204D RID: 8269
		// (get) Token: 0x06007052 RID: 28754 RVA: 0x0033EBB0 File Offset: 0x0033CDB0
		// (set) Token: 0x06007051 RID: 28753 RVA: 0x0033EBAE File Offset: 0x0033CDAE
		[Obsolete("This property is obsolete. All data is cleaned up at write-time.")]
		public string[] CellStorageUserDataDeleteIncludedDocTypes
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700204E RID: 8270
		// (get) Token: 0x06007054 RID: 28756 RVA: 0x0033EBB5 File Offset: 0x0033CDB5
		// (set) Token: 0x06007053 RID: 28755 RVA: 0x0033EBB3 File Offset: 0x0033CDB3
		[Obsolete("This property is obsolete. All data is cleaned up at write-time.")]
		public long CellStorageUserDataDeleteSizeThreshold
		{
			get
			{
				return -1L;
			}
			set
			{
			}
		}

		// Token: 0x1700204F RID: 8271
		// (get) Token: 0x06007055 RID: 28757 RVA: 0x0033EBB9 File Offset: 0x0033CDB9
		// (set) Token: 0x06007056 RID: 28758 RVA: 0x0033EBC4 File Offset: 0x0033CDC4
		public int UpgradeEvalSitesRetentionDays
		{
			get
			{
				return this.m_EvalSitesRetentionDays;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentException", new object[] { "UpgradeEvalSitesRetentionDays" }));
				}
				this.m_EvalSitesRetentionDays = value;
			}
		}

		// Token: 0x17002050 RID: 8272
		// (get) Token: 0x06007057 RID: 28759 RVA: 0x0033EC01 File Offset: 0x0033CE01
		// (set) Token: 0x06007058 RID: 28760 RVA: 0x0033EC0C File Offset: 0x0033CE0C
		public long MaxSizeForSelfServiceEvalSiteCreationMB
		{
			get
			{
				return this.m_evalSiteSelfCreationLimitMB;
			}
			set
			{
				if (value < 0L)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentException", new object[] { "MaxEvalSiteSelfCreationSizeMB" }));
				}
				this.m_evalSiteSelfCreationLimitMB = value;
			}
		}

		// Token: 0x17002051 RID: 8273
		// (get) Token: 0x06007059 RID: 28761 RVA: 0x0033EC4A File Offset: 0x0033CE4A
		// (set) Token: 0x0600705A RID: 28762 RVA: 0x0033EC52 File Offset: 0x0033CE52
		public bool SendSiteUpgradeEmails
		{
			get
			{
				return this.m_sendSiteUpgradeEmails;
			}
			set
			{
				this.m_sendSiteUpgradeEmails = value;
			}
		}

		// Token: 0x17002052 RID: 8274
		// (get) Token: 0x0600705B RID: 28763 RVA: 0x0033EC5B File Offset: 0x0033CE5B
		// (set) Token: 0x0600705C RID: 28764 RVA: 0x0033EC63 File Offset: 0x0033CE63
		public int CustomAppErrorLimit
		{
			get
			{
				return this.m_customAppErrorLimit;
			}
			set
			{
				this.m_customAppErrorLimit = value;
			}
		}

		// Token: 0x17002053 RID: 8275
		// (get) Token: 0x0600705D RID: 28765 RVA: 0x0033EC6C File Offset: 0x0033CE6C
		internal SPUserResourceTrackingSettings UserResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerUser == null)
				{
					SPUserResourceTrackingSettings spuserResourceTrackingSettings = new SPUserResourceTrackingSettings(base.Farm);
					this.m_rtsPerUser = spuserResourceTrackingSettings;
				}
				return this.m_rtsPerUser;
			}
		}

		// Token: 0x17002054 RID: 8276
		// (get) Token: 0x0600705E RID: 28766 RVA: 0x0033EC9A File Offset: 0x0033CE9A
		public SPResourceTrackingSettings UserResourceTrackingSettings
		{
			get
			{
				return this.UserResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002055 RID: 8277
		// (get) Token: 0x0600705F RID: 28767 RVA: 0x0033ECA4 File Offset: 0x0033CEA4
		internal SPUserResourceTrackingSettings2 UserResourceTrackingSettingsCore2
		{
			get
			{
				if (this.m_rtsPerUser2 == null)
				{
					SPUserResourceTrackingSettings2 spuserResourceTrackingSettings = new SPUserResourceTrackingSettings2(base.Farm);
					this.m_rtsPerUser2 = spuserResourceTrackingSettings;
				}
				return this.m_rtsPerUser2;
			}
		}

		// Token: 0x17002056 RID: 8278
		// (get) Token: 0x06007060 RID: 28768 RVA: 0x0033ECD2 File Offset: 0x0033CED2
		public SPResourceTrackingSettings UserResourceTrackingSettings2
		{
			get
			{
				return this.UserResourceTrackingSettingsCore2;
			}
		}

		// Token: 0x17002057 RID: 8279
		// (get) Token: 0x06007061 RID: 28769 RVA: 0x0033ECDC File Offset: 0x0033CEDC
		internal SPAppResourceTrackingSettings AppResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerApp == null)
				{
					SPAppResourceTrackingSettings spappResourceTrackingSettings = SPAppResourceTrackingSettings.CreateDefaultSettings(base.Farm);
					this.m_rtsPerApp = spappResourceTrackingSettings;
				}
				return this.m_rtsPerApp;
			}
		}

		// Token: 0x17002058 RID: 8280
		// (get) Token: 0x06007062 RID: 28770 RVA: 0x0033ED0A File Offset: 0x0033CF0A
		public SPResourceTrackingSettings AppResourceTrackingSettings
		{
			get
			{
				return this.AppResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002059 RID: 8281
		// (get) Token: 0x06007063 RID: 28771 RVA: 0x0033ED12 File Offset: 0x0033CF12
		// (set) Token: 0x06007064 RID: 28772 RVA: 0x0033ED1A File Offset: 0x0033CF1A
		internal int MaxVersionsToReturnToClient
		{
			get
			{
				return this.m_MaxVersionsToReturnToClient;
			}
			set
			{
				this.m_MaxVersionsToReturnToClient = value;
			}
		}

		// Token: 0x1700205A RID: 8282
		// (get) Token: 0x06007065 RID: 28773 RVA: 0x0033ED24 File Offset: 0x0033CF24
		internal SPWorkflowResourceTrackingSettings WorkflowResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerWF == null)
				{
					SPWorkflowResourceTrackingSettings spworkflowResourceTrackingSettings = new SPWorkflowResourceTrackingSettings(base.Farm);
					Dictionary<SPResourceKind, SPResourceTrackingRuleValue> dictionary = new Dictionary<SPResourceKind, SPResourceTrackingRuleValue>();
					SPResourceTrackingRuleValue spresourceTrackingRuleValue = new SPResourceTrackingRuleValue(15000, 15000, null);
					dictionary.Add(SPResourceKind.ClientServiceRequestDuration, spresourceTrackingRuleValue);
					spworkflowResourceTrackingSettings.Init(TimeSpan.FromMinutes(10.0), 6, dictionary);
					this.m_rtsPerWF = spworkflowResourceTrackingSettings;
				}
				return this.m_rtsPerWF;
			}
		}

		// Token: 0x1700205B RID: 8283
		// (get) Token: 0x06007066 RID: 28774 RVA: 0x0033ED88 File Offset: 0x0033CF88
		internal SPAnonymousResourceTrackingSettings AnonymousResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerAnonymous == null)
				{
					SPAnonymousResourceTrackingSettings spanonymousResourceTrackingSettings = new SPAnonymousResourceTrackingSettings(base.Farm);
					this.m_rtsPerAnonymous = spanonymousResourceTrackingSettings;
				}
				return this.m_rtsPerAnonymous;
			}
		}

		// Token: 0x1700205C RID: 8284
		// (get) Token: 0x06007067 RID: 28775 RVA: 0x0033EDB6 File Offset: 0x0033CFB6
		internal SPResourceTrackingSettings WorkflowResourceTrackingSettings
		{
			get
			{
				return this.WorkflowResourceTrackingSettingsCore;
			}
		}

		// Token: 0x1700205D RID: 8285
		// (get) Token: 0x06007068 RID: 28776 RVA: 0x0033EDBE File Offset: 0x0033CFBE
		public SPResourceTrackingSettings AnonymousResourceTrackingSettings
		{
			get
			{
				return this.AnonymousResourceTrackingSettingsCore;
			}
		}

		// Token: 0x1700205E RID: 8286
		// (get) Token: 0x06007069 RID: 28777 RVA: 0x0033EDC8 File Offset: 0x0033CFC8
		internal SPSiteSubscriptionResourceTrackingSettings SiteSubscriptionResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerSiteSubscription == null)
				{
					SPSiteSubscriptionResourceTrackingSettings spsiteSubscriptionResourceTrackingSettings = new SPSiteSubscriptionResourceTrackingSettings(base.Farm);
					this.m_rtsPerSiteSubscription = spsiteSubscriptionResourceTrackingSettings;
				}
				return this.m_rtsPerSiteSubscription;
			}
		}

		// Token: 0x1700205F RID: 8287
		// (get) Token: 0x0600706A RID: 28778 RVA: 0x0033EDF6 File Offset: 0x0033CFF6
		public SPResourceTrackingSettings SiteSubscriptionResourceTrackingSettings
		{
			get
			{
				return this.SiteSubscriptionResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002060 RID: 8288
		// (get) Token: 0x0600706B RID: 28779 RVA: 0x0033EE00 File Offset: 0x0033D000
		internal SPSiteResourceTrackingSettings SiteResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerSite == null)
				{
					SPSiteResourceTrackingSettings spsiteResourceTrackingSettings = new SPSiteResourceTrackingSettings(base.Farm);
					this.m_rtsPerSite = spsiteResourceTrackingSettings;
				}
				return this.m_rtsPerSite;
			}
		}

		// Token: 0x17002061 RID: 8289
		// (get) Token: 0x0600706C RID: 28780 RVA: 0x0033EE2E File Offset: 0x0033D02E
		public SPResourceTrackingSettings SiteResourceTrackingSettings
		{
			get
			{
				return this.SiteResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002062 RID: 8290
		// (get) Token: 0x0600706D RID: 28781 RVA: 0x0033EE38 File Offset: 0x0033D038
		internal SPDatabaseResourceTrackingSettings DatabaseResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerDatabase == null)
				{
					SPDatabaseResourceTrackingSettings spdatabaseResourceTrackingSettings = new SPDatabaseResourceTrackingSettings(base.Farm);
					this.m_rtsPerDatabase = spdatabaseResourceTrackingSettings;
				}
				return this.m_rtsPerDatabase;
			}
		}

		// Token: 0x17002063 RID: 8291
		// (get) Token: 0x0600706E RID: 28782 RVA: 0x0033EE66 File Offset: 0x0033D066
		internal SPResourceTrackingSettings DatabaseResourceTrackingSettings
		{
			get
			{
				return this.DatabaseResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002064 RID: 8292
		// (get) Token: 0x0600706F RID: 28783 RVA: 0x0033EE70 File Offset: 0x0033D070
		internal SPServerResourceTrackingSettings ServerResourceTrackingSettingsCore
		{
			get
			{
				if (this.m_rtsPerServer == null)
				{
					SPServerResourceTrackingSettings spserverResourceTrackingSettings = new SPServerResourceTrackingSettings(base.Farm);
					this.m_rtsPerServer = spserverResourceTrackingSettings;
				}
				return this.m_rtsPerServer;
			}
		}

		// Token: 0x17002065 RID: 8293
		// (get) Token: 0x06007070 RID: 28784 RVA: 0x0033EE9E File Offset: 0x0033D09E
		internal SPResourceTrackingSettings ServerResourceTrackingSettings
		{
			get
			{
				return this.ServerResourceTrackingSettingsCore;
			}
		}

		// Token: 0x17002066 RID: 8294
		// (get) Token: 0x06007071 RID: 28785 RVA: 0x0033EEA8 File Offset: 0x0033D0A8
		internal SPSyncClientThrottlingSettings SyncClientThrottlingSettings
		{
			get
			{
				SPSyncClientThrottlingSettings spsyncClientThrottlingSettings = base.GetChild<SPSyncClientThrottlingSettings>();
				if (spsyncClientThrottlingSettings == null)
				{
					spsyncClientThrottlingSettings = new SPSyncClientThrottlingSettings(this);
				}
				return spsyncClientThrottlingSettings;
			}
		}

		// Token: 0x17002067 RID: 8295
		// (get) Token: 0x06007072 RID: 28786 RVA: 0x0033EECD File Offset: 0x0033D0CD
		public long AMSIContentSizeLimit
		{
			get
			{
				return 1073741824L;
			}
		}

		// Token: 0x17002068 RID: 8296
		// (get) Token: 0x06007073 RID: 28787 RVA: 0x0033EED8 File Offset: 0x0033D0D8
		// (set) Token: 0x06007074 RID: 28788 RVA: 0x0033EF02 File Offset: 0x0033D102
		public Dictionary<string, int> AMSIExcludedEndpoints
		{
			get
			{
				Dictionary<string, int> dictionary;
				if ((dictionary = this.m_AMSIExcludedEndpoints) == null)
				{
					dictionary = (this.m_AMSIExcludedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
				}
				return dictionary;
			}
			set
			{
				if (value == null || value.Comparer != StringComparer.OrdinalIgnoreCase)
				{
					this.m_AMSIExcludedEndpoints = new Dictionary<string, int>(value ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
					return;
				}
				this.m_AMSIExcludedEndpoints = value;
			}
		}

		// Token: 0x06007075 RID: 28789 RVA: 0x0033EF38 File Offset: 0x0033D138
		public void AddAMSIExcludedEndpoints(string key, int value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (this.m_AMSIExcludedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key already exists");
			}
			this.m_AMSIExcludedEndpoints.Add(key, value);
			this.Update();
		}

		// Token: 0x06007076 RID: 28790 RVA: 0x0033EF84 File Offset: 0x0033D184
		public void RemoveAMSIExcludedEndpoints(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.m_AMSIExcludedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key not found");
			}
			this.m_AMSIExcludedEndpoints.Remove(key);
			this.Update();
		}

		// Token: 0x06007077 RID: 28791 RVA: 0x0033EFD0 File Offset: 0x0033D1D0
		public int GetAMSIExcludedEndpoint(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.m_AMSIExcludedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key not found");
			}
			return this.m_AMSIExcludedEndpoints[key];
		}

		// Token: 0x06007078 RID: 28792 RVA: 0x0033F00C File Offset: 0x0033D20C
		public bool CheckIsAMSIExcludedEndpoint(string incomingReqPath)
		{
			if (string.IsNullOrEmpty(incomingReqPath))
			{
				throw new ArgumentNullException("incomingReqPath");
			}
			return (this.m_AMSIExcludedEndpoints.ContainsKey(incomingReqPath) && this.m_AMSIExcludedEndpoints[incomingReqPath] > 0) || this.CheckContainsEndpointPartially(this.m_AMSIExcludedEndpoints, incomingReqPath);
		}

		// Token: 0x17002069 RID: 8297
		// (get) Token: 0x06007079 RID: 28793 RVA: 0x0033F060 File Offset: 0x0033D260
		// (set) Token: 0x0600707A RID: 28794 RVA: 0x0033F08A File Offset: 0x0033D28A
		public Dictionary<string, int> AMSITargetedEndpoints
		{
			get
			{
				Dictionary<string, int> dictionary;
				if ((dictionary = this.m_AMSITargetedEndpoints) == null)
				{
					dictionary = (this.m_AMSITargetedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
				}
				return dictionary;
			}
			set
			{
				if (value == null || value.Comparer != StringComparer.OrdinalIgnoreCase)
				{
					this.m_AMSITargetedEndpoints = new Dictionary<string, int>(value ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
					return;
				}
				this.m_AMSITargetedEndpoints = value;
			}
		}

		// Token: 0x0600707B RID: 28795 RVA: 0x0033F0C0 File Offset: 0x0033D2C0
		public void AddAMSITargetedEndpoints(string key, int value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (this.m_AMSITargetedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key already exists");
			}
			this.m_AMSITargetedEndpoints.Add(key, value);
			this.Update();
		}

		// Token: 0x0600707C RID: 28796 RVA: 0x0033F10C File Offset: 0x0033D30C
		public void RemoveAMSITargetedEndpoints(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.m_AMSITargetedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key not found");
			}
			this.m_AMSITargetedEndpoints.Remove(key);
			this.Update();
		}

		// Token: 0x0600707D RID: 28797 RVA: 0x0033F158 File Offset: 0x0033D358
		public int GetAMSITargetedEndpoint(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!this.m_AMSITargetedEndpoints.ContainsKey(key))
			{
				throw new ArgumentException("key not found");
			}
			return this.m_AMSITargetedEndpoints[key];
		}

		// Token: 0x0600707E RID: 28798 RVA: 0x0033F194 File Offset: 0x0033D394
		public bool CheckIsAMSITargetedEndpoint(string incomingReqPath)
		{
			if (string.IsNullOrEmpty(incomingReqPath))
			{
				throw new ArgumentNullException("incomingReqPath");
			}
			return (this.m_AMSITargetedEndpoints.ContainsKey(incomingReqPath) && this.m_AMSITargetedEndpoints[incomingReqPath] > 0) || (SPConstants.SystemPredefinedTargetedEndpoints.ContainsKey(incomingReqPath) && SPConstants.SystemPredefinedTargetedEndpoints[incomingReqPath] > 0) || (this.CheckContainsEndpointPartially(this.m_AMSITargetedEndpoints, incomingReqPath) || this.CheckContainsEndpointPartially(SPConstants.SystemPredefinedTargetedEndpoints, incomingReqPath));
		}

		// Token: 0x0600707F RID: 28799 RVA: 0x0033F210 File Offset: 0x0033D410
		public bool CheckContainsEndpointPartially(Dictionary<string, int> preconfiguredEndpoints, string incomingReqPath)
		{
			if (preconfiguredEndpoints == null || preconfiguredEndpoints.Count == 0 || string.IsNullOrEmpty(incomingReqPath))
			{
				return false;
			}
			foreach (KeyValuePair<string, int> keyValuePair in preconfiguredEndpoints)
			{
				if (this.ContainsCaseInsensitive(incomingReqPath, keyValuePair.Key))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06007080 RID: 28800 RVA: 0x0033F284 File Offset: 0x0033D484
		public bool CheckAMSIEndpointRule(string incomingReqPath)
		{
			if (string.IsNullOrEmpty(incomingReqPath))
			{
				throw new ArgumentNullException("incomingReqPath)");
			}
			string text = incomingReqPath.Normalize();
			if (this.AMSIBodyScanMode == 0)
			{
				return false;
			}
			if (this.AMSIBodyScanMode == 1)
			{
				return this.CheckIsAMSITargetedEndpoint(text);
			}
			return this.AMSIBodyScanMode != 2 || !this.CheckIsAMSIExcludedEndpoint(text);
		}

		// Token: 0x1700206A RID: 8298
		// (get) Token: 0x06007081 RID: 28801 RVA: 0x0033F2E2 File Offset: 0x0033D4E2
		// (set) Token: 0x06007082 RID: 28802 RVA: 0x0033F2EC File Offset: 0x0033D4EC
		public int AMSIBodyScanMode
		{
			get
			{
				return this.m_AMSIBodyScanMode;
			}
			set
			{
				if (value < 0 || value > 2)
				{
					throw new ArgumentOutOfRangeException("AMSIBodyScanMode", value, SPResource.GetString("InvalidArgumentText", new object[] { "AMSIBodyScanMode" }));
				}
				this.m_AMSIBodyScanMode = value;
			}
		}

		// Token: 0x06007083 RID: 28803 RVA: 0x0033F333 File Offset: 0x0033D533
		internal bool ContainsCaseInsensitive(string targetString, string substr)
		{
			return !string.IsNullOrEmpty(targetString) && !string.IsNullOrEmpty(substr) && targetString.IndexOf(substr, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x1700206B RID: 8299
		// (get) Token: 0x06007084 RID: 28804 RVA: 0x0033F355 File Offset: 0x0033D555
		// (set) Token: 0x06007085 RID: 28805 RVA: 0x0033F35D File Offset: 0x0033D55D
		public bool BlockGrooveSyncClient
		{
			get
			{
				return this.m_blockGrooveSyncClient;
			}
			set
			{
				this.m_blockGrooveSyncClient = value;
			}
		}

		// Token: 0x1700206C RID: 8300
		// (get) Token: 0x06007086 RID: 28806 RVA: 0x0033F366 File Offset: 0x0033D566
		// (set) Token: 0x06007087 RID: 28807 RVA: 0x0033F36E File Offset: 0x0033D56E
		public string SuiteBarBrandingElementHtml
		{
			get
			{
				return this.m_suiteBarBrandingElementHtml;
			}
			set
			{
				this.m_suiteBarBrandingElementHtml = value;
			}
		}

		// Token: 0x1700206D RID: 8301
		// (get) Token: 0x06007088 RID: 28808 RVA: 0x0033F377 File Offset: 0x0033D577
		// (set) Token: 0x06007089 RID: 28809 RVA: 0x0033F37F File Offset: 0x0033D57F
		public string SuiteNavBrandingLogoNavigationUrl
		{
			get
			{
				return this.m_suiteNavBrandingLogoNavigationUrl;
			}
			set
			{
				this.m_suiteNavBrandingLogoNavigationUrl = value;
			}
		}

		// Token: 0x1700206E RID: 8302
		// (get) Token: 0x0600708A RID: 28810 RVA: 0x0033F388 File Offset: 0x0033D588
		// (set) Token: 0x0600708B RID: 28811 RVA: 0x0033F390 File Offset: 0x0033D590
		public string SuiteNavBrandingLogoTitle
		{
			get
			{
				return this.m_suiteNavBrandingLogoTitle;
			}
			set
			{
				this.m_suiteNavBrandingLogoTitle = value;
			}
		}

		// Token: 0x1700206F RID: 8303
		// (get) Token: 0x0600708C RID: 28812 RVA: 0x0033F399 File Offset: 0x0033D599
		// (set) Token: 0x0600708D RID: 28813 RVA: 0x0033F3A1 File Offset: 0x0033D5A1
		public string SuiteNavBrandingLogoUrl
		{
			get
			{
				return this.m_suiteNavBrandingLogoUrl;
			}
			set
			{
				this.m_suiteNavBrandingLogoUrl = value;
			}
		}

		// Token: 0x17002070 RID: 8304
		// (get) Token: 0x0600708E RID: 28814 RVA: 0x0033F3AA File Offset: 0x0033D5AA
		// (set) Token: 0x0600708F RID: 28815 RVA: 0x0033F3B2 File Offset: 0x0033D5B2
		public string SuiteNavBrandingText
		{
			get
			{
				return this.m_suiteNavBrandingText;
			}
			set
			{
				this.m_suiteNavBrandingText = value;
			}
		}

		// Token: 0x17002071 RID: 8305
		// (get) Token: 0x06007090 RID: 28816 RVA: 0x0033F3BB File Offset: 0x0033D5BB
		// (set) Token: 0x06007091 RID: 28817 RVA: 0x0033F3CC File Offset: 0x0033D5CC
		public bool UseLatestDatabaseSchema
		{
			get
			{
				return !SPGlobal.IsSPO || this.m_UseLatestDatabaseSchema;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_UseLatestDatabaseSchema = value;
			}
		}

		// Token: 0x17002072 RID: 8306
		// (get) Token: 0x06007092 RID: 28818 RVA: 0x0033F3F8 File Offset: 0x0033D5F8
		public SyncPolicySettings SyncPolicySettings
		{
			get
			{
				SPFarm localOrThrow = SPFarm.LocalOrThrow;
				SyncPolicySettings syncPolicySettings = localOrThrow.GetObject(SyncPolicySettings.SyncPolicySettingsKeyName, base.Id, typeof(SyncPolicySettings)) as SyncPolicySettings;
				if (null == syncPolicySettings)
				{
					syncPolicySettings = new SyncPolicySettings(this);
				}
				return syncPolicySettings;
			}
		}

		// Token: 0x17002073 RID: 8307
		// (get) Token: 0x06007093 RID: 28819 RVA: 0x0033F440 File Offset: 0x0033D640
		public SPODBSettings ODBSettings
		{
			get
			{
				SPODBSettings spodbsettings = base.GetChild<SPODBSettings>();
				if (spodbsettings == null)
				{
					spodbsettings = new SPODBSettings(this);
				}
				return spodbsettings;
			}
		}

		// Token: 0x17002074 RID: 8308
		// (get) Token: 0x06007094 RID: 28820 RVA: 0x0033F465 File Offset: 0x0033D665
		public SPAcl<SPAppUserRights> AppUserAcl
		{
			get
			{
				if (this.m_appUserAcl == null)
				{
					if (!string.IsNullOrWhiteSpace(this.m_appUserAclString))
					{
						this.m_appUserAcl = new SPAcl<SPAppUserRights>(this.m_appUserAclString);
					}
					else
					{
						this.m_appUserAcl = new SPAcl<SPAppUserRights>();
					}
				}
				return this.m_appUserAcl;
			}
		}

		// Token: 0x17002075 RID: 8309
		// (get) Token: 0x06007095 RID: 28821 RVA: 0x0033F4A0 File Offset: 0x0033D6A0
		// (set) Token: 0x06007096 RID: 28822 RVA: 0x0033F4A8 File Offset: 0x0033D6A8
		public TimeSpan MaxPreAuthorizedAccessUrlTimeToLive
		{
			get
			{
				return this.m_MaxPreAuthorizedAccessUrlTimeToLive;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MaxPreAuthorizedAccessUrlTimeToLive = value;
			}
		}

		// Token: 0x17002076 RID: 8310
		// (get) Token: 0x06007097 RID: 28823 RVA: 0x0033F4D4 File Offset: 0x0033D6D4
		// (set) Token: 0x06007098 RID: 28824 RVA: 0x0033F4DC File Offset: 0x0033D6DC
		internal int MaxAutoShrinkTargetSizeMB
		{
			get
			{
				return this.m_MaxAutoShrinkTargetSizeMB;
			}
			set
			{
				this.m_MaxAutoShrinkTargetSizeMB = value;
			}
		}

		// Token: 0x17002077 RID: 8311
		// (get) Token: 0x06007099 RID: 28825 RVA: 0x0033F4E5 File Offset: 0x0033D6E5
		// (set) Token: 0x0600709A RID: 28826 RVA: 0x0033F4ED File Offset: 0x0033D6ED
		internal int MinAutoShrinkDBFreeSizeMB
		{
			get
			{
				return this.m_MinAutoShrinkDBFreeSizeMB;
			}
			set
			{
				this.m_MinAutoShrinkDBFreeSizeMB = value;
			}
		}

		// Token: 0x0600709B RID: 28827 RVA: 0x0033F504 File Offset: 0x0033D704
		public SPWebApplication()
		{
			this.m_CanSelectForBackup = true;
			this.m_CanSelectForRestore = true;
		}

		// Token: 0x0600709C RID: 28828 RVA: 0x0033F838 File Offset: 0x0033DA38
		public SPWebApplication(string name, SPWebService service, SPApplicationPool applicationPool)
			: base(name, service)
		{
			this.m_IisSettings = new Dictionary<SPUrlZone, SPIisSettings>();
			this.m_ApplicationPool = applicationPool;
			this.Details["Service"] = service.DisplayName;
			if (applicationPool != null)
			{
				this.Details["ApplicationPool"] = applicationPool.DisplayName;
			}
			if (service.Name == SPConstants.AdminObjectName)
			{
				this.m_AlternateUrlCollection = new SPAlternateUrlCollection(SPResource.GetString("CentralAdministrationDisplayName", new object[0]), service.Farm);
			}
			else
			{
				this.m_AlternateUrlCollection = new SPAlternateUrlCollection(name, service.Farm);
			}
			this.m_CanSelectForBackup = true;
			this.m_CanSelectForRestore = true;
			this.m_ContentDatabases = new SPContentDatabaseCollection(this);
			this.m_DataRetrievalProvider = new SPDataRetrievalProvider();
			foreach (string text in SPWebApplication.s_OLEDB_Providers)
			{
				this.m_DataRetrievalProvider.OleDbProviders.Add(text);
			}
			this.m_ViewStateValidationKey = base.Farm.InitializationSettings.GetValueOrDefault<string>(SPFarmInitializationSettings.MachineValidationKey, SPAspConfigurationFile.GenerateRandomMachineKey());
			this.m_ViewStateDecryptionKey = base.Farm.InitializationSettings.GetValueOrDefault<string>(SPFarmInitializationSettings.MachineDecryptionKey, SPAspConfigurationFile.GenerateRandomMachineKey());
			this.m_BlockedAspNetExtensions = this.InitializeBlockedAspNetExtensions();
			this.m_BlockedFileExtensions = this.InitializeBlockedFileExtensions();
			this.m_DefaultBlockedViewAuditFileExtensions = this.InitializeBlockedViewAuditFileExtensions();
			this.m_DefaultTimeZone = -1;
			this.m_ChangeLogExpirationEnabled = true;
			this.m_AlertsEnabled = true;
			this.m_AlertsLimited = true;
			this.m_AlertsMaximum = 500;
			this.m_AlertsMaximumQuerySet = 1000;
			this.m_DefaultQuotaTemplate = string.Empty;
			this.m_HttpStrictTransportSecuritySettings = new SPHttpStrictTransportSecuritySettings(this);
			this.m_UnusedSiteNotificationPeriod = 90;
			this.m_UnusedSiteNotificationsBeforeDeletion = 4;
			this.m_InheritDataRetrievalSettings = true;
			this.m_Prefixes = new SPPrefixCollection(this);
			this.m_bDisablePolicyLogging = true;
			this.m_AppDomainCollection = new SPAppDomainCollection(this);
			this.m_SecurityPolicyRoles = new SPPolicyRoleCollection(this);
			this.m_SecurityPolicyRoles.EnsureOutOfTheBoxRoles(true);
			this.m_SecurityPolicies = new Dictionary<int, SPPolicyCollection>();
			this.EnsureUrlZoneFlags();
			this.m_SecurityPolicies[-1] = new SPPolicyCollection(this, -1);
			foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
			{
				SPUrlZone spurlZone = (SPUrlZone)obj;
				this.m_SecurityPolicies[(int)spurlZone] = new SPPolicyCollection(this, (int)spurlZone);
				this.m_SecurityPolicies[(int)spurlZone].DirtyPolicyCache();
			}
			this.AddSuperReaderPolicy();
			this.m_WebConfigModifications = new Collection<SPWebConfigModification>();
			this.m_ClientCallableSettings = new SPClientCallableSettings();
			if (this.m_LayoutsMappedPaths == null)
			{
				this.InitializeCustomDictionary();
			}
			if (this.m_VersionedLayoutsMappedPaths == null)
			{
				this.InitializeVersionedCustomDictionary();
			}
			this.InitMaxFileSizePerExtension();
			this.m_FileSavePostProcessExtensions = this.InitializeFileSavePostProcessExtensions();
			this.m_AllowPoundPercentInPath = base.Farm.InitializationSettings.GetValueOrDefault<bool>("AllowSpecialCharactersInFileFolderNames", true);
			SPUserSettingsProviderManager spuserSettingsProviderManager = (SPUserSettingsProviderManager)base.Farm.GetObject("LocalUserSettingsProviderManager", base.Farm.Id, typeof(SPUserSettingsProviderManager));
			if (spuserSettingsProviderManager != null)
			{
				List<SPUserSettingsProvider> list = new List<SPUserSettingsProvider>();
				if (spuserSettingsProviderManager.UserSettingsProviders != null)
				{
					list.AddRange(spuserSettingsProviderManager.UserSettingsProviders);
				}
				if (list.Count == 1)
				{
					this.UserSettingsProvider = list[0];
				}
			}
			this.m_IsUpdate = false;
		}

		// Token: 0x0600709D RID: 28829 RVA: 0x0033FEA0 File Offset: 0x0033E0A0
		internal void InitMaxFileSizePerExtension()
		{
			if (this.m_MaxSizePerExtension == null)
			{
				this.m_MaxSizePerExtension = new SPWebApplication.SPMaxFileSizeDictionary();
			}
		}

		// Token: 0x0600709E RID: 28830 RVA: 0x0033FEB8 File Offset: 0x0033E0B8
		internal static SPWebApplication CreateDefaultInstance(SPWebService service, Guid id, string applicationPoolId, IdentityType identityType, string applicationPoolUsername, SecureString applicationPoolPassword, string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, DirectoryInfo iisRootDirectory, Uri defaultZoneUri, bool iisEnsureNTLM, bool createDatabase, string databaseServer, string databaseName, string databaseUsername, string databasePassword, SPSearchServiceInstance searchServiceInstance, bool autoActivateFeatures)
		{
			SecurityIdentifier securityIdentifier;
			switch (identityType)
			{
			case IdentityType.LocalSystem:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
				break;
			case IdentityType.LocalService:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
				break;
			case IdentityType.NetworkService:
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
				break;
			case IdentityType.SpecificUser:
				securityIdentifier = SPUserUtility.AccountNameToSid(applicationPoolUsername);
				break;
			case IdentityType.ApplicationPoolIdentity:
				securityIdentifier = null;
				break;
			default:
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "identityType" }));
			}
			SPProcessAccount spprocessAccount;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				spprocessAccount = new SPProcessAccount(identityType, securityIdentifier, applicationPoolPassword);
			}
			else
			{
				spprocessAccount = new SPProcessAccount(securityIdentifier, applicationPoolPassword);
			}
			return SPWebApplication.CreateDefaultInstance(service, id, applicationPoolId, spprocessAccount, iisServerComment, secureSocketsLayer, iisHostHeader, iisPort, iisAllowAnonymous, iisRootDirectory, defaultZoneUri, iisEnsureNTLM, createDatabase, databaseServer, databaseName, databaseUsername, databasePassword, searchServiceInstance, autoActivateFeatures);
		}

		// Token: 0x0600709F RID: 28831 RVA: 0x0033FF78 File Offset: 0x0033E178
		internal static SPWebApplication CreateDefaultInstance(SPWebService service, Guid id, string applicationPoolId, SPProcessAccount processAccount, string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, DirectoryInfo iisRootDirectory, Uri defaultZoneUri, bool iisEnsureNTLM, bool createDatabase, string databaseServer, string databaseName, string databaseUsername, string databasePassword, SPSearchServiceInstance searchServiceInstance, bool autoActivateFeatures)
		{
			SPWebApplication spwebApplication3;
			using (new SPMonitoredScope("Web Application Creation: " + iisServerComment, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(30000U),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(3)
			}))
			{
				ULS.SendTraceTag(959541606U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the WebApplication, {0}.", new object[] { iisServerComment });
				ULS.SendTraceTag(959541607U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the server comment, {0}.", new object[] { iisServerComment });
				Microsoft.SharePoint.Utilities.SPUtilityInternal.ValidateString(iisServerComment, SPIisWebSite.s_IllegalServerCommentCharacters);
				if (iisHostHeader == null)
				{
					iisHostHeader = string.Empty;
				}
				if (iisRootDirectory != null)
				{
					ULS.SendTraceTag(959541608U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the iis root directory, {0}.", new object[] { iisRootDirectory });
					SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(service.Farm);
					foreach (SPWebService spwebService in spwebServiceCollection)
					{
						foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
						{
							foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
							{
								if (string.Equals(spiisSettings.Path.FullName, iisRootDirectory.FullName, StringComparison.CurrentCultureIgnoreCase))
								{
									throw new ArgumentException(SPResource.GetString("IisRootDirectoryInUse", new object[] { iisRootDirectory.FullName }));
								}
							}
						}
					}
				}
				if (!iisEnsureNTLM)
				{
					ULSEvent.eventWSSAppPoolUsingKerberos.Send(defaultZoneUri.ToString());
				}
				if (defaultZoneUri == null)
				{
					throw new ArgumentNullException("defaultZoneUri");
				}
				if (applicationPoolId == null)
				{
					applicationPoolId = iisServerComment;
				}
				ULS.SendTraceTag(959541609U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the application pool, {0}.", new object[] { applicationPoolId });
				IdentityType identityType = processAccount.IdentityType;
				if (identityType == IdentityType.LocalSystem || identityType == IdentityType.LocalService)
				{
					throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount", new object[0]));
				}
				if (identityType == IdentityType.NetworkService)
				{
					throw new ArgumentException(SPResource.GetString("NetworkServiceCannotBeApplicationPoolAccount", new object[0]));
				}
				string text = processAccount.LookupName();
				if (identityType == IdentityType.SpecificUser && !string.IsNullOrEmpty(text))
				{
					processAccount.ValidateLogonAccount();
				}
				Microsoft.SharePoint.Utilities.SPUtilityInternal.ValidateString(applicationPoolId, SPIisApplicationPool.s_IllegalApplicationPoolNameCharacters);
				using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolId))
				{
					if (!string.IsNullOrEmpty(spiisApplicationPool.ManagedRuntimeVersion) && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(spiisApplicationPool.ManagedRuntimeVersion, "v1.1"))
					{
						throw new ArgumentException(SPResource.GetString("InvalidApplicatonPoolClr", new object[] { applicationPoolId }));
					}
				}
				if (createDatabase)
				{
					ULS.SendTraceTag(959541610U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating database parameters.");
					if (string.IsNullOrEmpty(databaseServer))
					{
						databaseServer = service.DefaultDatabaseInstance.NormalizedDataSource;
					}
					if (string.IsNullOrEmpty(databaseUsername))
					{
						databaseUsername = null;
					}
					if (string.IsNullOrEmpty(databasePassword))
					{
						databasePassword = null;
					}
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
					sqlConnectionStringBuilder.DataSource = databaseServer;
					if (databaseUsername != null)
					{
						sqlConnectionStringBuilder.IntegratedSecurity = false;
						sqlConnectionStringBuilder.UserID = databaseUsername;
						sqlConnectionStringBuilder.Password = databasePassword;
					}
					else
					{
						sqlConnectionStringBuilder.IntegratedSecurity = true;
					}
					if (string.IsNullOrEmpty(databaseName))
					{
						sqlConnectionStringBuilder.InitialCatalog = "WSS_Content";
						SPDatabase.GenerateRandomName(ref sqlConnectionStringBuilder);
						databaseName = sqlConnectionStringBuilder.InitialCatalog;
					}
					else
					{
						sqlConnectionStringBuilder.InitialCatalog = databaseName;
						string text2;
						string text3;
						SPSqlConnectionString.SplitServerAndInstance(sqlConnectionStringBuilder.DataSource, out text2, out text3);
						SPDatabaseService value = service.Farm.Services.GetValue<SPDatabaseService>();
						SPDatabaseServiceInstance value2 = value.Instances.GetValue<SPDatabaseServiceInstance>(text3);
						if (value2 != null && service.Farm.GetObject(databaseName, value2.Id, typeof(SPDatabase)) != null)
						{
							throw new ArgumentException(SPResource.GetString("DatabaseNameInUse", new object[] { sqlConnectionStringBuilder.InitialCatalog }));
						}
					}
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				SPWebApplication spwebApplication2 = null;
				SPApplicationPool spapplicationPool = null;
				SPAlternateUrl spalternateUrl = null;
				SPContentDatabaseFactory spcontentDatabaseFactory = null;
				try
				{
					ULS.SendTraceTag(959541611U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating an application pool, {0}", new object[] { applicationPoolId });
					using (new SPMonitoredScope("AppPoolCreation: " + applicationPoolId))
					{
						bool flag5;
						using (SPIisApplicationPool spiisApplicationPool2 = new SPIisApplicationPool(applicationPoolId))
						{
							flag5 = spiisApplicationPool2.Exists;
							if (flag5)
							{
								ULS.SendTraceTag(959541615U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application pool named {0} already exists on the local machine.  , was successfully created.", new object[] { iisServerComment });
								bool flag6 = false;
								if (spiisApplicationPool2.CurrentIdentityType != identityType)
								{
									if (!SPIisProvisioningAssistant.StaticDeploymentEnabled || (identityType != IdentityType.SpecificUser && identityType != IdentityType.ApplicationPoolIdentity))
									{
										flag6 = true;
									}
								}
								else if (identityType == IdentityType.SpecificUser && !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(spiisApplicationPool2.Username, text))
								{
									flag6 = true;
								}
								if (flag6)
								{
									string text4 = applicationPoolId;
									SPWebApplication.MakeAppPoolIdUnique(ref applicationPoolId);
									ULS.SendTraceTag(1714972275U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The existing application pool {0} is using the {1} account. Creating {2} with the {3} account.", new object[] { text4, spiisApplicationPool2.Username, applicationPoolId, text });
									flag5 = false;
								}
							}
						}
						spapplicationPool = service.ApplicationPools.GetValue<SPApplicationPool>(applicationPoolId);
						if (spapplicationPool == null)
						{
							spapplicationPool = new SPApplicationPool(applicationPoolId, service);
						}
						spapplicationPool.CurrentIdentityType = identityType;
						if (identityType == IdentityType.SpecificUser)
						{
							spapplicationPool.ProcessAccount = processAccount;
						}
						else if (SPUserUtility.VirtualAccountEnabled && identityType == IdentityType.ApplicationPoolIdentity)
						{
							spapplicationPool.CurrentIdentityType = IdentityType.ApplicationPoolIdentity;
							spapplicationPool.Username = SPUserUtility.GetIisAppPoolVirtualAccountName(applicationPoolId);
						}
						spapplicationPool.Update();
						if (!flag5)
						{
							flag = true;
						}
					}
					ULS.SendTraceTag(959541612U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWebApplication, {0}", new object[] { iisServerComment });
					using (new SPMonitoredScope("Creating Web Application: " + iisServerComment))
					{
						if (service.Name == SPConstants.AdminObjectName)
						{
							spwebApplication2 = new SPAdministrationWebApplication(string.Empty, service, spapplicationPool);
						}
						else
						{
							spwebApplication2 = new SPWebApplication(iisServerComment, service, spapplicationPool);
						}
						spwebApplication2.Status = SPObjectStatus.Offline;
						spwebApplication2.Id = id;
						SPIisSettings spiisSettings2 = spwebApplication2.CreateIisSettingsObject(iisServerComment, secureSocketsLayer, iisHostHeader, iisPort, iisAllowAnonymous, iisEnsureNTLM, iisRootDirectory, spwebApplication2.Farm);
						spwebApplication2.IisSettings.Add(SPUrlZone.Default, spiisSettings2);
						spalternateUrl = new SPAlternateUrl(defaultZoneUri, SPUrlZone.Default);
						spwebApplication2.AlternateUrls.SetResponseUrl(spalternateUrl);
						flag4 = true;
						SPWebApplication.DoStaticWebApplicationConfiguration(spwebApplication2, service);
						spwebApplication2.Update();
						SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(spwebApplication2);
						flag3 = true;
					}
					if (createDatabase)
					{
						SPThreadContext.Set("IsWebAppProvision", "1");
						spcontentDatabaseFactory = new SPContentDatabaseFactory(spwebApplication2.DatabaseRoles, databaseUsername, databasePassword);
						spcontentDatabaseFactory.app = spwebApplication2;
						spcontentDatabaseFactory.databaseServer = databaseServer;
						spcontentDatabaseFactory.databaseName = databaseName;
						spcontentDatabaseFactory.searchServiceInstance = searchServiceInstance;
						spcontentDatabaseFactory.Create(spwebApplication2.IsPrebaked);
						SPThreadContext.Set("IsWebAppProvision", null);
						flag2 = true;
						spwebApplication2 = service.Farm.GetObject(id) as SPWebApplication;
					}
					if (service.Name != SPConstants.AdminObjectName)
					{
						SPTimerService.EnsureDefaultWebApplicationJobs(spwebApplication2);
						if (autoActivateFeatures)
						{
							using (new SPMonitoredScope("Activating WebApp Features"))
							{
								ULS.SendTraceTag(959541614U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Activating WssWebApplication-scoped features.");
								SPFeatureCollection features = spwebApplication2.Features;
								List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
								List<SPFeatureDefinition> featureDefintionList = spwebApplication2.Farm.FeatureDefinitions.GetFeatureDefintionList(15);
								foreach (SPFeatureDefinition spfeatureDefinition in featureDefintionList)
								{
									try
									{
										if (spfeatureDefinition.Scope == SPFeatureScope.WebApplication && spfeatureDefinition.ActivateOnDefault && features.GetFeature(spfeatureDefinition.Id) == null)
										{
											list.Add(spfeatureDefinition);
										}
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(959996979U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Concat(new object[] { "Unable to activate WebApplication-scoped feature '", spfeatureDefinition.DisplayName, "' (id: ", spfeatureDefinition.Id, ") for this web application.  ", ex.Message }) });
									}
								}
								SPFeatureDefinition.ActivationDependencyComparer activationDependencyComparer = new SPFeatureDefinition.ActivationDependencyComparer(null, null);
								IComparer<SPFeatureDefinition> comparer = activationDependencyComparer;
								list.Sort(comparer);
								foreach (SPFeatureDefinition spfeatureDefinition2 in list)
								{
									try
									{
										spwebApplication2.Features.AddInternal(spfeatureDefinition2, null, null, SPFeatureActivateFlags.Activate, false, false);
									}
									catch (DuplicateNameException)
									{
										ULS.SendTraceTag(943220583U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0}", new object[] { string.Concat(new object[] { "Skipping the activation of WebApplication-scoped feature '", spfeatureDefinition2.DisplayName, "' (id: ", spfeatureDefinition2.Id, ") because it has already been activated." }) });
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(943220584U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Concat(new object[] { "Unable to activate WebApplication-scoped feature '", spfeatureDefinition2.DisplayName, "' (id: ", spfeatureDefinition2.Id, ") for this web application.  ", ex2.Message }) });
									}
								}
							}
						}
					}
					string[] array = new List<string> { processAccount.LookupName() }.ToArray();
					new SPUpdateWorkerProcessGroup(SPFarm.LocalOrThrow.TimerService, array, null)
					{
						GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_WPG,
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update();
					spwebApplication2.Status = SPObjectStatus.Online;
					spwebApplication2.Update();
					ULS.SendTraceTag(1667918900U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The web application, {0}, was successfully created.", new object[] { iisServerComment });
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(929456433U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning of the web application, {0}, has encountered the following error: {1}", new object[]
					{
						(spwebApplication2 == null) ? "null" : spwebApplication2.Name,
						ex3.ToString()
					});
					if (flag3)
					{
						try
						{
							ULS.SendTraceTag(929456434U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the Web Application, {0}.", new object[] { spwebApplication2.Name });
							spwebApplication2.Delete();
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(929456435U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Web Application rollback failed with the following error: {0}", new object[] { ex4.ToString() });
						}
					}
					if (flag4)
					{
						try
						{
							if (spalternateUrl != null)
							{
								ULS.SendTraceTag(963410541U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the alternate access mapping, {0}.", new object[] { spalternateUrl.Uri.ToString() });
								spalternateUrl.Collection.Delete();
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(963410542U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Alternate access mapping rollback failed with the following error: {0}", new object[] { ex5.ToString() });
						}
					}
					if (flag)
					{
						try
						{
							if (spapplicationPool != null)
							{
								ULS.SendTraceTag(929456436U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the application pool, {0}.", new object[] { spapplicationPool.Name });
								spapplicationPool.Delete();
							}
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(929456437U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application Pool rollback failed with the following error: {0}", new object[] { ex6.ToString() });
						}
					}
					if (flag2)
					{
						try
						{
							if (spcontentDatabaseFactory != null)
							{
								foreach (SPContentDatabase spcontentDatabase in spcontentDatabaseFactory.contentDatabases)
								{
									ULS.SendTraceTag(929456438U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the content database, {0}.", new object[] { spcontentDatabase.Name });
									spcontentDatabase.Delete();
								}
							}
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(929456439U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Content Database rollback failed with the following error.  This may be expected if the database was an existing, clean database. {0}", new object[] { ex7.ToString() });
						}
					}
					string text5 = Convert.ToString(SPThreadContext.Get("IsWebAppProvision"));
					if (text5 == "1")
					{
						SPThreadContext.Set("IsWebAppProvision", null);
					}
					if (ex3 is SPDuplicateObjectException)
					{
						throw new SPException(ex3.Message, ex3);
					}
					throw;
				}
				spwebApplication3 = spwebApplication2;
			}
			return spwebApplication3;
		}

		// Token: 0x060070A0 RID: 28832 RVA: 0x00340E14 File Offset: 0x0033F014
		internal static void MakeAppPoolIdUnique(ref string appPoolId)
		{
			string text = appPoolId + " (" + SPMobileDateTimeCommon.GetLocalTime() + ")";
			foreach (char c in SPIisWebSite.s_IllegalServerCommentCharacters)
			{
				text = text.Replace(c, '.');
			}
			appPoolId = text;
		}

		// Token: 0x060070A1 RID: 28833 RVA: 0x00340E60 File Offset: 0x0033F060
		internal SPIisSettings CreateIisSettingsObject(string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, bool iisEnsureNTLM, DirectoryInfo iisRootDirectory, SPFarm farm)
		{
			Microsoft.SharePoint.Utilities.SPUtilityInternal.ValidateString(iisServerComment, SPIisWebSite.s_IllegalServerCommentCharacters);
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(farm);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
					{
						foreach (SPServerBinding spserverBinding in spiisSettings.ServerBindings)
						{
							if (spserverBinding.Port == iisPort && string.Equals(spserverBinding.HostHeader, iisHostHeader, StringComparison.OrdinalIgnoreCase))
							{
								throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
							}
						}
						foreach (SPSecureBinding spsecureBinding in spiisSettings.SecureBindings)
						{
							if (spsecureBinding.Port == iisPort && string.Equals(spsecureBinding.HostHeader, iisHostHeader, StringComparison.OrdinalIgnoreCase))
							{
								throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
							}
						}
					}
				}
			}
			SPSecureBinding spsecureBinding2 = null;
			SPServerBinding spserverBinding2 = null;
			if (secureSocketsLayer)
			{
				spsecureBinding2 = new SPSecureBinding();
				spsecureBinding2.Port = iisPort;
				spsecureBinding2.HostHeader = iisHostHeader;
			}
			else
			{
				spserverBinding2 = new SPServerBinding();
				spserverBinding2.Port = iisPort;
				spserverBinding2.HostHeader = iisHostHeader;
			}
			SPIisSettings spiisSettings2 = new SPIisSettings(iisServerComment, iisAllowAnonymous, iisEnsureNTLM, spserverBinding2, spsecureBinding2, iisRootDirectory);
			spiisSettings2.ClaimsAuthenticationEnabled = this.UseClaimsAuthentication;
			int num = -1;
			try
			{
				if (SPIisWebSite.LookupByServerComment(iisServerComment, out num))
				{
					spiisSettings2.PreferredInstanceId = num;
				}
				else
				{
					spiisSettings2.PreferredInstanceId = SPIisWebSite.GetUnusedInstanceId(0);
				}
			}
			catch
			{
				spiisSettings2.PreferredInstanceId = SPIisWebSite.GetUnusedInstanceId(0);
			}
			ULS.SendTraceTag(959541616U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Preferred IIS instance ID for {0} is {1}", new object[] { iisServerComment, spiisSettings2.PreferredInstanceId });
			return spiisSettings2;
		}

		// Token: 0x060070A2 RID: 28834 RVA: 0x0034113C File Offset: 0x0033F33C
		public SPIisSettings GetIisSettingsWithFallback(SPUrlZone zone)
		{
			Dictionary<SPUrlZone, SPIisSettings> dictionary = this.m_IisSettings;
			if (dictionary == null)
			{
				dictionary = new Dictionary<SPUrlZone, SPIisSettings>();
				this.m_IisSettings = dictionary;
			}
			SPIisSettings spiisSettings = null;
			dictionary.TryGetValue(zone, out spiisSettings);
			if (spiisSettings == null)
			{
				dictionary.TryGetValue(SPUrlZone.Default, out spiisSettings);
			}
			return spiisSettings;
		}

		// Token: 0x060070A3 RID: 28835 RVA: 0x0034117C File Offset: 0x0033F37C
		public Uri GetResponseUri(SPUrlZone zone)
		{
			SPAlternateUrl responseUrl = this.AlternateUrls.GetResponseUrl(zone);
			if (responseUrl != null)
			{
				return responseUrl.Uri;
			}
			return this.AlternateUrls.GetResponseUrl(SPUrlZone.Default).Uri;
		}

		// Token: 0x060070A4 RID: 28836 RVA: 0x003411B1 File Offset: 0x0033F3B1
		public Uri GetResponseUri(SPUrlZone zone, string path)
		{
			return new Uri(this.GetResponseUri(zone), path);
		}

		// Token: 0x060070A5 RID: 28837 RVA: 0x003411C0 File Offset: 0x0033F3C0
		public Uri GetSecurityTokenServiceEndPointAddress(SPUrlZone zone)
		{
			return this.GetResponseUri(zone, "_vti_bin/sts/spsecuritytokenservice.svc");
		}

		// Token: 0x060070A6 RID: 28838 RVA: 0x003411D0 File Offset: 0x0033F3D0
		internal bool IsAnonymousEnabledOnAnyZone()
		{
			bool flag = false;
			if (this.IisSettings != null)
			{
				foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
				{
					if (spiisSettings.AllowAnonymous)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x060070A7 RID: 28839 RVA: 0x00341238 File Offset: 0x0033F438
		public override void Provision()
		{
			using (new SPMonitoredScope("Web Application Provisioning: " + this.Name, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(30000U),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(3)
			}))
			{
				SPWebServiceInstance spwebServiceInstance = SPWebServiceInstance.LocalContent;
				if (this is SPAdministrationWebApplication)
				{
					spwebServiceInstance = SPWebServiceInstance.LocalAdministration;
				}
				if (spwebServiceInstance.Status != SPObjectStatus.Provisioning && spwebServiceInstance.Status != SPObjectStatus.Online)
				{
					ULS.SendTraceTag(913584441U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning of the web application, {0}, has been bypassed because the service instance {1} has a status of {2}.", new object[]
					{
						this.ToString(),
						spwebServiceInstance.ToString(),
						spwebServiceInstance.Status.ToString()
					}) });
				}
				else
				{
					if (this.IisSettings != null && this.IisSettings.Values != null)
					{
						foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
						{
							if (spiisSettings.ClaimsAuthenticationEnabled != this.UseClaimsAuthentication)
							{
								spiisSettings.ClaimsAuthenticationEnabled = this.UseClaimsAuthentication;
							}
						}
					}
					ULS.SendTraceTag(943220585U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning {0}.", new object[] { this.Name });
					Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
					Version buildVersion = SPProvisioningAssistant.GetBuildVersion();
					foreach (SPIisWebSite spiisWebSite in this.GetLocalIisWebSites())
					{
						using (spiisWebSite)
						{
							Version buildVersionOnIisWebSite = SPProvisioningAssistant.GetBuildVersionOnIisWebSite(spiisWebSite.InstanceId);
							if (buildVersionOnIisWebSite != null && buildVersionOnIisWebSite >= buildVersion)
							{
								dictionary[spiisWebSite.ServerComment] = true;
							}
						}
					}
					this.ApplicationPool.Provision();
					base.Provision();
					this.ProvisionIisWebSites();
					foreach (KeyValuePair<SPUrlZone, SPIisSettings> keyValuePair in this.IisSettings)
					{
						if (!dictionary.ContainsKey(keyValuePair.Value.ServerComment))
						{
							this.InstallFiles(keyValuePair.Value.Path, this.m_ViewStateValidationKey, this.m_ViewStateDecryptionKey);
							SPWebApplication.SetVersionOnIisWebSite(SPProvisioningAssistant.CurrentBinaryVersion, SPProvisioningAssistant.CurrentBuildVersion, keyValuePair.Value.Path, false);
							SPSolution.DeployWebAppSolutions(base.Farm, this, keyValuePair.Value.Path.ToString(), keyValuePair.Value.ServerComment);
							dictionary[keyValuePair.Value.ServerComment] = true;
						}
						else
						{
							ULS.SendTraceTag(1667314283U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS site '{0}' already exists, so solution deployment and web.config copy will be skipped.", new object[] { keyValuePair.Value.ServerComment });
						}
						ULS.SendTraceTag(4318928U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "About to grant everyone read-only access to path '{0}'", new object[] { keyValuePair.Value.Path.ToString() });
						if (!keyValuePair.Value.IsAnonymousOnly)
						{
							if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
							{
								Uri responseUri = this.GetResponseUri(keyValuePair.Key);
								if (keyValuePair.Value.UseClaimsAuthentication)
								{
									this.InstallClaimsAuthFiles(keyValuePair.Value);
								}
								SPAspConfigurationFile.ApplyZoneSettingsToWebConfig(responseUri, keyValuePair.Value);
								SPAspConfigurationFile.EnsureOwssvrHandler(keyValuePair.Value);
								SPProvisioningAssistant.EnsureAnonymousAuthorizationSettings(keyValuePair.Value.ServerComment);
							}
							this.EnsureReadAccessForEveryone(keyValuePair.Value.Path.ToString());
						}
						else
						{
							ULS.SendTraceTag(4318929U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipped granting everyone read-only access to path '{0}'", new object[] { keyValuePair.Value.Path.ToString() });
						}
						if (null != base.Farm && !base.Farm.SkipUpdateWebConfigPermission)
						{
							string text = keyValuePair.Value.Path.ToString() + "\\web.config";
							Microsoft.SharePoint.Upgrade.SPUtility.UpdatePermissionForWebConfig(text, this.m_ApplicationPool);
						}
					}
					this.ApplyWebConfigModifications();
					SPProvisioningAssistant.RegisterAspNetClientFiles();
					foreach (SPIisSettings spiisSettings2 in this.IisSettings.Values)
					{
						if (spiisSettings2.AuthenticationMode == AuthenticationMode.Windows)
						{
							if (spiisSettings2.UseBasicAuthentication)
							{
								SQM.DpIncrementOne(SQMDP.DATAID_NUMBASICAUTHZONES);
							}
							if (spiisSettings2.DisableKerberos)
							{
								SQM.DpIncrementOne(SQMDP.DATAID_NUMNTLMAUTHZONES);
							}
							else
							{
								SQM.DpIncrementOne(SQMDP.DATAID_NUMKERBEROSAUTHZONES);
							}
						}
						else if (spiisSettings2.AuthenticationMode == AuthenticationMode.Forms)
						{
							SQM.DpIncrementOne(SQMDP.DATAID_NUMFORMSAUTHZONES);
						}
						else
						{
							SQM.DpIncrementOne(SQMDP.DATAID_NUMSSOAUTHZONES);
						}
					}
					SPHttpThrottleSettings.EnsureHttpThrottleSettings(this);
					SPRequestManagementSettings.EnsureRequestManagementSettings(this);
					ULS.SendTraceTag(943220586U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed provisioning {0}.", new object[] { this.Name });
				}
			}
		}

		// Token: 0x060070A8 RID: 28840 RVA: 0x003417DC File Offset: 0x0033F9DC
		public void UpdateWorkflowConfigurationSettings()
		{
			SPIisSettings spiisSettings = this.IisSettings[SPUrlZone.Default];
			if (spiisSettings == null)
			{
				return;
			}
			string text = spiisSettings.Path.ToString() + SPWebApplication.WEB_CONFIG_NAME;
			if (!global::System.IO.File.Exists(text))
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (StreamReader streamReader = new StreamReader(text))
			{
				try
				{
					xmlDocument.Load(streamReader);
				}
				catch (XmlException)
				{
					return;
				}
			}
			XmlDocument xmlDocument2 = new XmlDocument();
			XmlDeclaration xmlDeclaration = xmlDocument.ChildNodes[0] as XmlDeclaration;
			if (xmlDeclaration != null)
			{
				XmlDeclaration xmlDeclaration2 = xmlDocument2.CreateXmlDeclaration(xmlDeclaration.Version, xmlDeclaration.Encoding, xmlDeclaration.Standalone);
				xmlDocument2.AppendChild(xmlDeclaration2);
			}
			SPWebApplication.CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/configSections/sectionGroup[@name=\"SharePoint\"]/section[@name=\"WorkflowServices\"]");
			SPWebApplication.CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/configSections/sectionGroup[@name=\"System.Workflow.ComponentModel.WorkflowCompiler\"]");
			SPWebApplication.CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/SharePoint/WorkflowServices");
			SPWebApplication.CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/System.Workflow.ComponentModel.WorkflowCompiler");
			SPWebApplication.CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/runtime");
			this.m_WorkflowConfigurationSettings = xmlDocument2.InnerXml;
			this.Update();
		}

		// Token: 0x060070A9 RID: 28841 RVA: 0x003418F8 File Offset: 0x0033FAF8
		private static void CloneWorkflowConfigSection(XmlDocument webConfigDoc, XmlDocument webConfigDest, string path)
		{
			XmlNode xmlNode = webConfigDoc.SelectSingleNode(path);
			if (xmlNode != null)
			{
				XmlNode xmlNode2 = webConfigDest.ImportNode(xmlNode, true);
				Stack<XmlNode> stack = new Stack<XmlNode>();
				XmlNode xmlNode3 = xmlNode.ParentNode;
				while (xmlNode3.ParentNode != null)
				{
					stack.Push(xmlNode3);
					xmlNode3 = xmlNode3.ParentNode;
				}
				XmlNode xmlNode4 = webConfigDest;
				while (stack.Count > 0)
				{
					XmlNode xmlNode5 = stack.Pop();
					if (xmlNode4[xmlNode5.Name] != null)
					{
						xmlNode4 = xmlNode4[xmlNode5.Name];
					}
					else
					{
						XmlNode xmlNode6 = webConfigDest.ImportNode(xmlNode5, false);
						xmlNode4.AppendChild(xmlNode6);
						xmlNode4 = xmlNode6;
					}
				}
				xmlNode4.AppendChild(xmlNode2);
			}
		}

		// Token: 0x060070AA RID: 28842 RVA: 0x0034199C File Offset: 0x0033FB9C
		public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail)
		{
			return this.SelfServiceCreate(contextWeb, siteUrl, siteTitle, siteDescription, contactLogin, contactName, contactEmail, this.CompatibilityRange.DefaultCompatibilityLevel);
		}

		// Token: 0x060070AB RID: 28843 RVA: 0x003419C8 File Offset: 0x0033FBC8
		public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail, int compatibilityLevel)
		{
			return this.SelfServiceCreate(contextWeb, siteUrl, siteTitle, siteDescription, contactLogin, contactName, contactEmail, compatibilityLevel, false);
		}

		// Token: 0x060070AC RID: 28844 RVA: 0x003419EC File Offset: 0x0033FBEC
		public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail, int compatibilityLevel, bool createFromSiteMaster)
		{
			if (!this.SelfServiceSiteCreationEnabled)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SscIsNotEnabled", new object[0]));
			}
			if (!this.CompatibilityRange.IsValid(compatibilityLevel))
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			if (contextWeb == null)
			{
				return null;
			}
			SPWeb spweb = null;
			string text;
			if (contextWeb.CurrentUser.ID == 1073741823)
			{
				text = Microsoft.SharePoint.Utilities.SPUtilityInternal.CurrentUserIdentity.Name;
			}
			else
			{
				text = contextWeb.CurrentUser.LoginName;
			}
			string text2 = null;
			string email = contextWeb.CurrentUser.Email;
			bool flag = this.ShouldSelfServiceCreateIndividualSite(contextWeb);
			if (flag)
			{
				bool flag2 = false;
				SPWeb spweb2 = null;
				try
				{
					using (SPSite spsite = new SPSite(siteUrl))
					{
						spweb2 = new SPWeb(spsite, siteUrl);
						if (!spweb2.Exists)
						{
							flag2 = true;
						}
					}
				}
				catch
				{
					flag2 = true;
				}
				if (flag2 || spweb2 == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SscDlgErrorParentSite", new object[0]));
				}
				spweb2.AllowUnsafeUpdates = true;
				spweb = spweb2.Webs.Add(siteUrl, siteTitle, siteTitle, siteDescription, (uint)CultureInfo.CurrentUICulture.LCID, "STS#0", true, false);
			}
			else
			{
				SPSite spsite2 = this.Sites[contextWeb.Site.ServerUrl];
				SPSiteCollectionAddParameters spsiteCollectionAddParameters = new SPSiteCollectionAddParameters();
				spsiteCollectionAddParameters.SiteUrl = siteUrl;
				spsiteCollectionAddParameters.Title = siteTitle;
				spsiteCollectionAddParameters.Description = siteDescription;
				spsiteCollectionAddParameters.LCID = (uint)CultureInfo.CurrentUICulture.LCID;
				spsiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
				spsiteCollectionAddParameters.WebTemplate = "STS#0";
				spsiteCollectionAddParameters.OwnerLogin = text;
				spsiteCollectionAddParameters.OwnerName = text2;
				spsiteCollectionAddParameters.OwnerEmail = email;
				spsiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
				spsiteCollectionAddParameters.SecondaryContactName = contactName;
				spsiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
				spsiteCollectionAddParameters.QuotaTemplate = this.SelfServiceCreationQuotaTemplate;
				spsiteCollectionAddParameters.SSCRootWebUrl = ((spsite2 != null) ? spsite2.Url : null);
				spsiteCollectionAddParameters.UseHostHeaderAsSiteName = false;
				spsiteCollectionAddParameters.DenyPermMaskGroupId = "SSSCNoACP";
				spsiteCollectionAddParameters.CreateFromSiteMaster = createFromSiteMaster;
				SPSite spsite3 = this.Sites.Add(spsiteCollectionAddParameters);
				spweb = spsite3.RootWeb;
			}
			if (spweb != null)
			{
				SPGroup associatedVisitorGroup = spweb.AssociatedVisitorGroup;
				if (associatedVisitorGroup != null)
				{
					spweb.AssociatedGroups.Remove(associatedVisitorGroup);
					spweb.AssociatedVisitorGroup = null;
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					Microsoft.SharePoint.Utilities.SPUtilityInternal.CreateDefaultSharePointGroups(spweb);
				}
			}
			return spweb;
		}

		// Token: 0x060070AD RID: 28845 RVA: 0x00341C68 File Offset: 0x0033FE68
		public void ProvisionGlobally()
		{
			SPWebServiceInstance spwebServiceInstance = SPWebServiceInstance.LocalContent;
			if (this is SPAdministrationWebApplication)
			{
				spwebServiceInstance = SPWebServiceInstance.LocalAdministration;
			}
			if (spwebServiceInstance != null && (spwebServiceInstance.Status == SPObjectStatus.Provisioning || spwebServiceInstance.Status == SPObjectStatus.Online))
			{
				this.Provision();
			}
			if (base.Farm.TimerService.Instances.Count > 1)
			{
				new SPWebApplicationProvisioningJobDefinition(this)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x060070AE RID: 28846 RVA: 0x00341CDE File Offset: 0x0033FEDE
		public override void Unprovision()
		{
			this.Unprovision(true);
		}

		// Token: 0x060070AF RID: 28847 RVA: 0x00341CE8 File Offset: 0x0033FEE8
		public void Unprovision(bool deleteWebSites)
		{
			ULS.SendTraceTag(943220587U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unprovisioning {0} Iis Web Sites from {1}.", new object[]
			{
				this.IisSettings.Count,
				this.ToString()
			}) });
			string[] array = new string[this.IisSettings.Count];
			int num = 0;
			string[] array2 = new string[this.IisSettings.Count];
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				array[num] = spiisSettings.ServerComment;
				array2[num] = spiisSettings.Path.ToString();
				num++;
			}
			SPWebApplication.UnprovisionIisWebSites(deleteWebSites, array, this.ApplicationPool.Name);
			SPSolution.RetractSolutions(base.Farm, base.Id, array2, array, true);
			ULS.SendTraceTag(943220588U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPWebApplication.Unprovision()" });
		}

		// Token: 0x060070B0 RID: 28848 RVA: 0x00341E24 File Offset: 0x00340024
		public void UnprovisionGlobally()
		{
			this.UnprovisionGlobally(true);
		}

		// Token: 0x060070B1 RID: 28849 RVA: 0x00341E30 File Offset: 0x00340030
		public void UnprovisionGlobally(bool deleteIisWebSite)
		{
			SPWebServiceInstance spwebServiceInstance = SPWebServiceInstance.LocalContent;
			if (this is SPAdministrationWebApplication)
			{
				spwebServiceInstance = SPWebServiceInstance.LocalAdministration;
			}
			if (spwebServiceInstance != null && (spwebServiceInstance.Status == SPObjectStatus.Provisioning || spwebServiceInstance.Status == SPObjectStatus.Online))
			{
				this.Unprovision(deleteIisWebSite);
			}
			string[] array = new string[this.IisSettings.Count];
			int num = 0;
			string[] array2 = new string[this.IisSettings.Count];
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				array[num] = spiisSettings.ServerComment;
				array2[num] = spiisSettings.Path.ToString();
				num++;
			}
			if (base.Farm.TimerService.Instances.Count > 1)
			{
				new SPIisWebsiteUnprovisioningJobDefinition(deleteIisWebSite, array, this.ApplicationPool.Name, array2, base.Id, true)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x060070B2 RID: 28850 RVA: 0x00341F48 File Offset: 0x00340148
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (initializationSettings.IsEnabled)
			{
				this.m_SelfServiceSiteCreationEnabled = initializationSettings.GetValue<bool>("EnableSelfServiceSiteCreation");
				string value = initializationSettings.GetValue<string>("UserSettingsProviderIdentifier");
				if (!string.IsNullOrEmpty(value))
				{
					Guid guid = new Guid(value);
					this.m_userSettingsProviderIdentifier = guid;
				}
				if (initializationSettings.ContainsKey("DefaultWebApplication"))
				{
					base.Properties["defaultwebapplication"] = initializationSettings.GetValue<bool>("DefaultWebApplication");
				}
				if (initializationSettings.ContainsKey("PageThrottleThreshold"))
				{
					base.Properties["pagethrottlethreshold"] = initializationSettings.GetValue<int>("PageThrottleThreshold");
				}
				if (initializationSettings.GetValue<bool>("EnableExchangeOnlineDomain"))
				{
					base.Properties["ExchangeSiteMailboxEnableAutodiscover"] = "false";
					base.Properties["ExchangeAutodiscoverDomain"] = initializationSettings.GetValue<string>("ExternalService_ExchangeOnlineDomain");
					base.Properties["ExchangeSiteMailboxOWATemplate"] = initializationSettings.GetValue<string>("ExternalService_ExchangeSiteMailboxOWATemplate");
					base.Properties["ExchangeSiteMailboxECPTemplate"] = initializationSettings.GetValue<string>("ExternalService_ExchangeSiteMailboxECPTemplate");
				}
				if (initializationSettings.ContainsKey("RecycleBinRetentionPeriod"))
				{
					this.RecycleBinRetentionPeriod = initializationSettings.GetValue<int>("RecycleBinRetentionPeriod");
				}
				if (initializationSettings.ContainsKey("SecondStageRecycleBinQuota"))
				{
					this.SecondStageRecycleBinQuota = initializationSettings.GetValue<int>("SecondStageRecycleBinQuota");
				}
				if (initializationSettings.ContainsKey("MaximumFileSize"))
				{
					this.MaximumFileSize = initializationSettings.GetValue<int>("MaximumFileSize");
				}
				if (initializationSettings.ContainsKey("BrowserCEIPEnabled"))
				{
					this.BrowserCEIPEnabled = initializationSettings.GetValue<bool>("BrowserCEIPEnabled");
				}
				if (initializationSettings.GetValue<bool>("EnableExchangeOnlineUserPhotoImport"))
				{
					this.UserPhotoImportEnabled = true;
					this.UserPhotoOnlineImportEnabled = true;
					this.CrossDomainPhotosEnabled = true;
				}
				if (initializationSettings.ContainsKey("BlockNewContentDatabaseWhenMounting"))
				{
					this.BlockNewContentDatabaseWhenMounting = initializationSettings.GetValue<bool>("BlockNewContentDatabaseWhenMounting");
				}
				if (base.Farm.InitializationSettings.GetValueOrDefault<bool>(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, false))
				{
					this.UserDefinedWorkflowsEnabled = false;
					this.SharePoint2010WorkflowsEnabled = false;
				}
				else
				{
					this.UserDefinedWorkflowsEnabled = initializationSettings.GetValueOrDefault<bool>("DeclarativeWorkflowsEnabled", this.UserDefinedWorkflowsEnabled);
					this.EmailToNoPermissionWorkflowParticipantsEnabled = initializationSettings.GetValueOrDefault<bool>("EmailNoPermissionParticipantsEnabled", this.EmailToNoPermissionWorkflowParticipantsEnabled);
					this.ExternalWorkflowParticipantsEnabled = initializationSettings.GetValueOrDefault<bool>("SendDocumentToExternalParticipants", this.ExternalWorkflowParticipantsEnabled);
				}
				foreach (KeyValuePair<string, string> keyValuePair in initializationSettings)
				{
					if (keyValuePair.Key.StartsWith(SPWebApplication.PropertyBagPrefix, StringComparison.InvariantCultureIgnoreCase))
					{
						string text = keyValuePair.Key.Substring(SPWebApplication.PropertyBagPrefix.Length);
						base.Properties[text] = keyValuePair.Value.Trim();
					}
				}
				if (initializationSettings.ContainsKey("UpgradeReminderDelay"))
				{
					this.UpgradeReminderDelay = initializationSettings.GetValue<uint>("UpgradeReminderDelay");
				}
				string valueOrDefault = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", null);
				string valueOrDefault2 = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironmentSubtype", null);
				if (!string.IsNullOrWhiteSpace(valueOrDefault) && !string.IsNullOrWhiteSpace(valueOrDefault2) && valueOrDefault.Equals("DataCenter", StringComparison.OrdinalIgnoreCase))
				{
					bool flag = valueOrDefault2.Equals("Prod", StringComparison.OrdinalIgnoreCase) || valueOrDefault2.Equals("ProdBubble", StringComparison.OrdinalIgnoreCase) || valueOrDefault2.Equals("DProd", StringComparison.OrdinalIgnoreCase);
					if (flag)
					{
						base.Properties["Office365PortalUrl"] = "https://portal.microsoftonline.com/";
					}
					else
					{
						base.Properties["Office365PortalUrl"] = "https://portal.officeppe.com/";
					}
				}
				if (initializationSettings.ContainsKey("ChangeLogRetentionPeriod"))
				{
					this.ChangeLogRetentionPeriod = new TimeSpan(initializationSettings.GetValue<int>("ChangeLogRetentionPeriod"), 0, 0, 0);
				}
			}
			if (base.Farm.InitializationSettings.GetValueOrDefault<bool>("SetCompatibilityRangeForSPWebApplication", false) && !(this is SPAdministrationWebApplication))
			{
				ULS.SendTraceTag(5001859U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SetCompatibilityRangeForSPWebApplication");
				this.m_CompatibilityRange = SPCompatibilityRange.OldVersions;
				this.m_CompatibilityRangeString = this.m_CompatibilityRange.Serialize();
			}
		}

		// Token: 0x060070B3 RID: 28851 RVA: 0x0034234C File Offset: 0x0034054C
		protected override void OnPostCreate()
		{
			base.OnPostCreate();
			string value = base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPServer");
			string value2 = base.Farm.InitializationSettings.GetValue<string>("TenantXP_OutgoingEmailAddress");
			string value3 = base.Farm.InitializationSettings.GetValue<string>("TenantXP_ReplyToEmailAddress");
			bool flag = true;
			if (string.Compare(base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPEnableSsl"), bool.FalseString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = false;
			}
			int value4 = base.Farm.InitializationSettings.GetValue<int>("GridZoneSMTPPort");
			string text = null;
			bool flag2 = false;
			if (string.Compare(base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPOverrideEnvelopeSender"), bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag2 = true;
			}
			if (!string.IsNullOrWhiteSpace(value))
			{
				this.UpdateMailSettings(value, value2, value3, 65001, new bool?(flag), value4, null, null, text, new bool?(flag2), false);
			}
			this.InitWnsSettings();
			if (!this.IsAdministrationWebApplication)
			{
				base.Farm.ImportObjects(new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Config\\SPPersistedObjects\\WebApplication")), this);
			}
			this.Update();
		}

		// Token: 0x060070B4 RID: 28852 RVA: 0x00342464 File Offset: 0x00340664
		internal void InitWnsSettings()
		{
			SPWnsConfigurationSettings wnsConfigurationSettings = this.WnsConfigurationSettings;
			wnsConfigurationSettings.Update();
			wnsConfigurationSettings.InitializeSettings(base.Farm);
			wnsConfigurationSettings.Update();
		}

		// Token: 0x060070B5 RID: 28853 RVA: 0x00342490 File Offset: 0x00340690
		public override void Update()
		{
			ULS.SendTraceTag(943220589U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPWebApplication.Update({0})", new object[] { this.Name }) });
			if (this.SecurityWebPartDetails.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.WebPart.Update", this.DisplayName, this.SecurityWebPartDetails);
			}
			if (this.Status == SPObjectStatus.Online)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
				ULS.SendTraceTag(6345036U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPWebApplication object will cause brief perf degradation. Callstack: {0}", new object[] { text });
				ULSEvent.eventSPWebApplicationUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
			}
			this.ValidateSiteDataServers();
			this.PolicyRoles.EventLogWrite();
			foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
			{
				sppolicyCollection.EventLogWrite();
				this.m_bSecurityPolicyChanged |= sppolicyCollection.UpdatePolicyCache();
			}
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				if (spiisSettings.SecurityPolicyChanged)
				{
					this.m_bSecurityPolicyChanged = true;
				}
				if (spiisSettings.ClaimsAuthenticationEnabled != this.UseClaimsAuthentication)
				{
					spiisSettings.ClaimsAuthenticationEnabled = this.UseClaimsAuthentication;
				}
			}
			string text2 = this.CompatibilityRange.Serialize();
			if (!this.m_CompatibilityRangeString.Equals(text2))
			{
				this.m_CompatibilityRangeString = text2;
			}
			if (this.m_bSecurityPolicyChanged)
			{
				try
				{
					this.LogSecurityPolicyChange();
				}
				catch (SqlException)
				{
					base.Uncache();
					throw;
				}
				this.m_bSecurityPolicyChanged = false;
			}
			bool wasCreated = base.WasCreated;
			if (!wasCreated)
			{
				this.m_AlternateUrlCollection.Update(true);
				if (this.m_AlternateUrlCollection.GetResponseUrl(SPUrlZone.Default, false) == null)
				{
					throw new ArgumentException(SPResource.GetString("DefaultOutgoingZoneUrlNotSpecified", new object[0]));
				}
			}
			if (this.m_appUserAcl != null)
			{
				this.m_appUserAclString = this.m_appUserAcl.Serialize();
			}
			base.Update();
			if (!wasCreated || (this.m_FormerAppPoolUsername != null && !string.Equals(this.m_FormerAppPoolUsername, this.ApplicationPool.Username, StringComparison.InvariantCultureIgnoreCase)) || this.m_IsAppPoolPasswordSet)
			{
				this.UpdateCredentials(this.m_FormerAppPoolUsername);
			}
			this.m_FormerAppPoolUsername = null;
			this.m_IsAppPoolPasswordSet = false;
			SPWebApplication.s_AlternateUrlCache = null;
			try
			{
				this.LargeListThrottleSettings.Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				Tracer.TraceLogInfo("Caught an SPUpdatedConcurrencyException. One attempt will be made to retry the operation. Exception info: {0}", new object[] { ex });
				this.LargeListThrottleSettings.Update();
			}
			if (!wasCreated || this.m_ServiceApplicationProxyGroupUpdated)
			{
				this.m_ServiceApplicationProxyGroupUpdated = false;
				SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
			}
			if (!this.IsAdministrationWebApplication)
			{
				SPClaimProviderManager.Local.ForceRefreshFarmMembershipAndRoleProvidersNames();
			}
			SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
			ULS.SendTraceTag(943220590U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPWebApplication.Update" });
			if (this.m_IsUpdate)
			{
				if (this.Details.Count != 0)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.Edit", this.DisplayName, this.Details);
					return;
				}
			}
			else
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.New", this.DisplayName, this.Details);
				this.m_IsUpdate = true;
			}
		}

		// Token: 0x060070B6 RID: 28854 RVA: 0x00342814 File Offset: 0x00340A14
		private void ValidateSiteDataServers()
		{
			if (this.m_siteDataServers == null)
			{
				return;
			}
			foreach (KeyValuePair<SPUrlZone, List<Uri>> keyValuePair in this.m_siteDataServers)
			{
				if (keyValuePair.Value != null)
				{
					foreach (Uri uri in keyValuePair.Value)
					{
						if (uri != null && !uri.IsAbsoluteUri)
						{
							string @string = SPResource.GetString("InvalidUriForSiteDataServers", new object[]
							{
								uri.ToString(),
								keyValuePair.Key
							});
							throw new SPException(@string);
						}
					}
				}
			}
		}

		// Token: 0x060070B7 RID: 28855 RVA: 0x003428FC File Offset: 0x00340AFC
		public virtual void UpdateCredentials(string formerUsername)
		{
		}

		// Token: 0x060070B8 RID: 28856 RVA: 0x00342900 File Offset: 0x00340B00
		public override void Delete()
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPWebApplicationProvisioningJobDefinition spwebApplicationProvisioningJobDefinition = base.Farm.ConfigurationDatabase.GetObject(SPWebApplicationProvisioningJobDefinition.GenerateJobName(this), this.WebService.Id, typeof(SPWebApplicationProvisioningJobDefinition)) as SPWebApplicationProvisioningJobDefinition;
			if (spwebApplicationProvisioningJobDefinition != null)
			{
				try
				{
					spwebApplicationProvisioningJobDefinition.Delete();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(959657574U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to delete an existing provisioning job.  {0}", new object[] { ex }) });
				}
			}
			foreach (SPJobDefinition spjobDefinition in this.JobDefinitions)
			{
				spjobDefinition.Delete();
			}
			this.ContentDatabases.Clear();
			base.Delete();
			this.m_AlternateUrlCollection.Delete();
			bool flag = false;
			SPPersistedDependencyCollection<SPPersistedObject> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPPersistedObject>(this.m_ApplicationPool);
			foreach (SPPersistedObject sppersistedObject in sppersistedDependencyCollection)
			{
				if (!(sppersistedObject.Id == base.Id))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.m_ApplicationPool.Delete();
			}
			SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
			if (this.UseClaimsAuthentication)
			{
				SPClaimProviderManager.Local.ForceRefreshFarmMembershipAndRoleProvidersNames();
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.Remove", this.Name, null);
		}

		// Token: 0x060070B9 RID: 28857 RVA: 0x00342AC0 File Offset: 0x00340CC0
		public static SPWebApplication Lookup(Uri requestUri)
		{
			return SPWebApplication.Lookup(requestUri, false);
		}

		// Token: 0x060070BA RID: 28858 RVA: 0x00342AC9 File Offset: 0x00340CC9
		internal static SPWebApplication Lookup(Uri requestUri, bool fallbackToHttpContext)
		{
			return SPWebApplication.Lookup(requestUri, fallbackToHttpContext, false);
		}

		// Token: 0x060070BB RID: 28859 RVA: 0x00342AD4 File Offset: 0x00340CD4
		internal static SPWebApplication Lookup(Uri requestUri, bool fallbackToHttpContext, bool skipFillFileSystemCache)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			if (SPFarm.Local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
			SPAlternateUrl spalternateUrl;
			ISPSiteLookupInfo ispsiteLookupInfo;
			bool flag;
			return SPWebApplication.Lookup(SPFarm.Local, requestUri, false, fallbackToHttpContext, skipFillFileSystemCache, out spalternateUrl, out ispsiteLookupInfo, out flag);
		}

		// Token: 0x060070BC RID: 28860 RVA: 0x00342B2C File Offset: 0x00340D2C
		internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool fallbackToHttpContext, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
		{
			return SPWebApplication.Lookup(farm, requestUri, false, fallbackToHttpContext, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
		}

		// Token: 0x060070BD RID: 28861 RVA: 0x00342B3C File Offset: 0x00340D3C
		public SPDeletedSiteCollection GetDeletedSites(string sitePath)
		{
			return new SPDeletedSiteCollection(this, sitePath);
		}

		// Token: 0x060070BE RID: 28862 RVA: 0x00342B45 File Offset: 0x00340D45
		public SPDeletedSiteCollection GetDeletedSites(Guid siteId)
		{
			return new SPDeletedSiteCollection(this, siteId);
		}

		// Token: 0x060070BF RID: 28863 RVA: 0x00342B50 File Offset: 0x00340D50
		public SPDeletedSiteCollection GetDeletedSites()
		{
			SPDeletedSiteQuery spdeletedSiteQuery = new SPDeletedSiteQuery();
			return new SPDeletedSiteCollection(this, spdeletedSiteQuery);
		}

		// Token: 0x060070C0 RID: 28864 RVA: 0x00342B6A File Offset: 0x00340D6A
		public SPDeletedSiteCollection GetDeletedSites(SPDeletedSiteQuery query)
		{
			return new SPDeletedSiteCollection(this, query);
		}

		// Token: 0x060070C1 RID: 28865 RVA: 0x00342B73 File Offset: 0x00340D73
		public SPListItemLastModifiedDateCollection GetListItemLastModifiedDates(SPListItemLastModifiedDateQuery query)
		{
			return new SPListItemLastModifiedDateCollection(this, query);
		}

		// Token: 0x060070C2 RID: 28866 RVA: 0x00342B7C File Offset: 0x00340D7C
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate()
		{
		}

		// Token: 0x060070C3 RID: 28867 RVA: 0x00342B7E File Offset: 0x00340D7E
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate(bool includeChildren)
		{
		}

		// Token: 0x060070C4 RID: 28868 RVA: 0x00342B80 File Offset: 0x00340D80
		public void GrantAccessToProcessIdentity(string username)
		{
			this.GrantAccessToProcessIdentity(username, SPPolicyRoleType.FullControl);
		}

		// Token: 0x060070C5 RID: 28869 RVA: 0x00342B8C File Offset: 0x00340D8C
		public void GrantAccessToProcessIdentity(string username, SPPolicyRoleType policyRole)
		{
			ULS.SendTraceTag(959722612U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Granting {0} read and write access to the SPWebApplication, {1}.", new object[] { username, this.Name });
			NTAccount ntaccount = new NTAccount(username);
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
			SPProcessIdentity.GrantAccessToConfigurationDatabaseStoredProcedures(securityIdentifier, base.Farm);
			foreach (SPContentDatabase spcontentDatabase in this.ContentDatabases)
			{
				spcontentDatabase.GrantAccess(securityIdentifier, "SPDataAccess");
			}
			ULS.SendTraceTag(959722613U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring that a policy exists to give {0} full control over the content in the SPWebApplication, {1}.", new object[] { username, this.Name });
			SPPolicyRole specialRole = this.PolicyRoles.GetSpecialRole(policyRole);
			SPPolicy sppolicy = this.Policies[username];
			bool flag = false;
			if (sppolicy == null)
			{
				sppolicy = this.Policies.Add(username, string.Empty);
				flag = true;
			}
			if (sppolicy.PolicyRoleBindings[specialRole] == null)
			{
				sppolicy.PolicyRoleBindings.AddById(specialRole.Id);
				flag = true;
			}
			if (this.UseClaimsAuthentication)
			{
				SPClaim spclaim = SPClaimProviderManager.CreateUserClaim(username, SPOriginalIssuerType.Windows);
				string text = spclaim.ToEncodedString();
				sppolicy = this.Policies[text];
				if (sppolicy == null)
				{
					sppolicy = this.Policies.Add(text, string.Empty);
					flag = true;
				}
				if (sppolicy.PolicyRoleBindings[specialRole] == null)
				{
					sppolicy.PolicyRoleBindings.AddById(specialRole.Id);
					flag = true;
				}
			}
			if (flag)
			{
				this.Update();
			}
			string[] array = new List<string> { username }.ToArray();
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.UpdateGroupMembers(array, null, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
			}
			new SPUpdateWorkerProcessGroup(base.Farm.TimerService, array, null)
			{
				GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_WPG
			}.Update();
		}

		// Token: 0x060070C6 RID: 28870 RVA: 0x00342D88 File Offset: 0x00340F88
		public bool IsUnthrottledPrivilegedOperationsAllowed()
		{
			return this.LargeListThrottleSettings.IsInUnthrottledWindowNow();
		}

		// Token: 0x060070C7 RID: 28871 RVA: 0x00342D98 File Offset: 0x00340F98
		public void SetDailyUnthrottledPrivilegedOperationWindow(uint hour, uint minute, uint duration)
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPLargeListThrottleSettings largeListThrottleSettings = this.LargeListThrottleSettings;
			if (this.DefaultTimeZone >= 0)
			{
				largeListThrottleSettings.SetValues(hour, minute, duration, new SPTimeZone((ushort)this.DefaultTimeZone));
				return;
			}
			largeListThrottleSettings.SetValues(hour, minute, duration, global::System.TimeZone.CurrentTimeZone);
		}

		// Token: 0x060070C8 RID: 28872 RVA: 0x00342DFC File Offset: 0x00340FFC
		internal bool GetUserLicensesFromClaims(out List<string> licenses)
		{
			if (this.UserLicenseClaimsManager.IsEmpty())
			{
				return base.Farm.UserLicenseClaimsManager.GetUserLicenses(out licenses);
			}
			return this.UserLicenseClaimsManager.GetUserLicenses(out licenses);
		}

		// Token: 0x060070C9 RID: 28873 RVA: 0x00342E2C File Offset: 0x0034102C
		public bool IsUserLicensedForEntity(string licensableEntity)
		{
			if (base.Farm.UserLicensingEnabled)
			{
				List<string> list;
				bool userLicensesFromClaims = this.GetUserLicensesFromClaims(out list);
				if (userLicensesFromClaims)
				{
					return base.Farm.UserLicensableEntityMappingManager.IsUserLicensedForEntity(list, licensableEntity);
				}
			}
			return true;
		}

		// Token: 0x060070CA RID: 28874 RVA: 0x00342E68 File Offset: 0x00341068
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetXml(XmlTextWriter w, SPAlternateUrl alternateUrl, ISPSiteLookupInfo hostHeaderSiteInfo, bool fEnumerate)
		{
			SPUrlZone spurlZone = SPUrlZone.Default;
			w.WriteStartElement("VirtualServer");
			w.WriteStartElement("Metadata");
			w.WriteAttributeString("ID", base.Id.ToString("B"));
			w.WriteAttributeString("Version", base.Farm.BuildVersion.ToString());
			if (hostHeaderSiteInfo != null)
			{
				if (alternateUrl != null)
				{
					spurlZone = alternateUrl.UrlZone;
					w.WriteAttributeString("URL", alternateUrl.Uri.ToString());
					w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(spurlZone));
				}
				else
				{
					w.WriteAttributeString("URL", this.GetResponseUri(SPUrlZone.Default).ToString());
					w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(SPUrlZone.Default));
				}
				w.WriteAttributeString("URLIsHostHeader", hostHeaderSiteInfo.HostHeaderIsSiteName.ToString());
			}
			else if (alternateUrl != null)
			{
				spurlZone = alternateUrl.UrlZone;
				w.WriteAttributeString("URL", alternateUrl.Uri.ToString());
				w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(spurlZone));
				w.WriteAttributeString("URLIsHostHeader", false.ToString());
			}
			else
			{
				w.WriteAttributeString("URL", this.GetResponseUri(SPUrlZone.Default).ToString());
				w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(SPUrlZone.Default));
				w.WriteAttributeString("URLIsHostHeader", false.ToString());
			}
			w.WriteAttributeString("IRMSupportedTypes", SPInformationRightsManagementSettings.SupportedExtensions);
			w.WriteEndElement();
			if (fEnumerate)
			{
				w.WriteStartElement("ContentDatabases");
				foreach (SPContentDatabase spcontentDatabase in this.ContentDatabases)
				{
					w.WriteStartElement("ContentDatabase");
					w.WriteAttributeString("ID", spcontentDatabase.Id.ToString("B"));
					w.WriteEndElement();
				}
				w.WriteEndElement();
				this.Policies.GetXmlAcrossZones(w);
			}
			w.WriteStartElement("Servers");
			List<Uri> list = null;
			if (this.SiteDataServers.TryGetValue(spurlZone, out list))
			{
				foreach (Uri uri in list)
				{
					w.WriteStartElement("Server");
					w.WriteAttributeString("URL", uri.ToString());
					w.WriteEndElement();
				}
			}
			w.WriteEndElement();
			this.AlternateUrls.WriteXml(w, true);
			w.WriteEndElement();
		}

		// Token: 0x060070CB RID: 28875 RVA: 0x00343100 File Offset: 0x00341300
		protected override void Validate()
		{
			base.Validate();
			List<string> list = new List<string>(this.BlockedFileExtensions);
			list.Sort();
			this.m_BlockedFileExtensions = new Collection<string>(list);
			list = new List<string>(this.BlockedViewAuditFileExtensions);
			list.Sort();
			this.m_DefaultBlockedViewAuditFileExtensions = new Collection<string>(list);
			list = new List<string>(this.WebFileExtensions);
			list.Sort();
			this.m_WebFileExtensions = list;
		}

		// Token: 0x060070CC RID: 28876 RVA: 0x00343168 File Offset: 0x00341368
		protected virtual void RemoveIdentityFromLocalGroups()
		{
			SPServer.RemoveMemberFromLocalWorkerProcessGroup(this.ApplicationPool.Username);
		}

		// Token: 0x060070CD RID: 28877 RVA: 0x0034317C File Offset: 0x0034137C
		[Obsolete("Unsupported")]
		protected static string GetRequestPath(string binding, bool secure)
		{
			string text;
			int num;
			string text2;
			if (!SPServerBinding.TryParseBinding(binding, out text, out num, out text2))
			{
				ULS.SendTraceTag(24499140U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", new object[] { binding });
				throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed", new object[0]));
			}
			string text3;
			if (string.IsNullOrEmpty(text3 = text2) && string.IsNullOrEmpty(text3 = text))
			{
				text3 = Environment.MachineName;
			}
			if (secure)
			{
				return string.Format(CultureInfo.InvariantCulture, "https://{0}:{1}", new object[] { text3, num });
			}
			return string.Format(CultureInfo.InvariantCulture, "http://{0}:{1}", new object[] { text3, num });
		}

		// Token: 0x060070CE RID: 28878 RVA: 0x00343240 File Offset: 0x00341440
		protected internal virtual void InstallFiles(DirectoryInfo vrPath, string validationKey, string decryptionKey)
		{
			string web_CONFIG_NAME = SPWebApplication.WEB_CONFIG_NAME;
			string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				FileInfo fileInfo = new FileInfo(rootSetupPath);
				ULS.SendTraceTag(943220591U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Copying web.config file to {0}", new object[] { fileInfo.FullName }) });
				SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + web_CONFIG_NAME), vrPath, validationKey, decryptionKey, true, true);
				string text = vrPath.FullName + "\\global.asax";
				SPProvisioningAssistant.EnsureGlobalAsax(text);
			}
			else
			{
				ULS.SendTraceTag(4318930U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping copying of web.config and global.asax in IIS Blast mode.");
			}
			string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH);
			string rootSetupPath3 = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PREVIOUS_PATH);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				if (!global::System.IO.File.Exists(rootSetupPath2 + "\\" + SPWebApplication.WEB_CONFIG_NAME))
				{
					ULS.SendTraceTag(943220592U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "web.config file for Layouts not found.  Copying to {0}", new object[] { rootSetupPath2 }) });
					SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + SPWebApplication.WEB_CONFIG_NAME_LAYOUTS), new DirectoryInfo(rootSetupPath2), null, null, false, false);
				}
				if (!global::System.IO.File.Exists(rootSetupPath3 + "\\" + SPWebApplication.WEB_CONFIG_NAME))
				{
					ULS.SendTraceTag(2213341U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "web.config file for LayoutsPrevious not found.  Copying to {0}", new object[] { rootSetupPath3 }) });
					SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + SPWebApplication.WEB_CONFIG_NAME_LAYOUTS), new DirectoryInfo(rootSetupPath3), null, null, false, false);
				}
			}
			else
			{
				ULS.SendTraceTag(4477388U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping copying layoutsweb.config file for '{0}' and '{1}'", new object[] { rootSetupPath2, rootSetupPath3 });
			}
			string text2 = vrPath.ToString() + "\\wpresources";
			this.EnsureReadAccessForEveryone(text2);
			string text3 = vrPath.ToString() + "\\bin";
			this.EnsureReadAccessForEveryone(text3);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(943220593U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Copying wpresources web.config to {0}", new object[] { text2 }) });
				SPServer.CopyFile(new FileInfo(rootSetupPath + SPWebApplication.WEB_CONFIG_NAME_WEBRESOURCES), text2 + SPWebApplication.WEB_CONFIG_NAME, true);
			}
			else
			{
				ULS.SendTraceTag(4477389U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "IISBlast is enabled, skipping copying wpresources web.config to {0}", new object[] { text2 }) });
			}
			SPWebApplication.CopyAppDomainDirectories(vrPath, SPProvisioningAssistant.OverwriteSetting.Always);
		}

		// Token: 0x060070CF RID: 28879 RVA: 0x00343530 File Offset: 0x00341730
		private static void InstallClaimsAuthFiles(SPIisSettings settings, string validationKey, string decryptionKey, string sourcePathSuffix, string targetPathSuffix, bool copyAppDomainDirectories)
		{
			string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath("16\\TEMPLATE\\IDENTITYMODEL\\" + sourcePathSuffix);
			string text = settings.Path.ToString() + "\\" + targetPathSuffix;
			string web_CONFIG_NAME = SPWebApplication.WEB_CONFIG_NAME;
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + web_CONFIG_NAME), directoryInfo, validationKey, decryptionKey, false, true);
			SPProvisioningAssistant.CopyFile(new FileInfo(rootSetupPath + "\\Default.aspx"), text + "\\Default.aspx", true);
			if (copyAppDomainDirectories)
			{
				SPWebApplication.CopyAppDomainDirectories(directoryInfo, SPProvisioningAssistant.OverwriteSetting.Always);
			}
		}

		// Token: 0x060070D0 RID: 28880 RVA: 0x003435B5 File Offset: 0x003417B5
		protected internal virtual void InstallClaimsAuthFiles(SPIisSettings settings)
		{
			if (settings.UseFormsClaimsAuthenticationProvider)
			{
				SPWebApplication.InstallClaimsAuthFiles(settings, null, null, "forms", "_forms", false);
			}
			if (settings.UseTrustedClaimsAuthenticationProvider)
			{
				SPWebApplication.InstallClaimsAuthFiles(settings, null, null, "trust", "_trust", true);
			}
		}

		// Token: 0x060070D1 RID: 28881 RVA: 0x003435F0 File Offset: 0x003417F0
		internal void EnsureReadAccessForEveryone(string targetPath)
		{
			ULS.SendTraceTag(4318931U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: About to grant everyone read-only access to path '{0}'", new object[] { targetPath });
			if (!Directory.Exists(targetPath))
			{
				ULS.SendTraceTag(4318932U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: Path '{0}' does not exist, creating.", new object[] { targetPath });
				SPServer.CreateDirectory(targetPath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(targetPath);
			DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
			directoryInfo.SetAccessControl(directorySecurity);
			ULS.SendTraceTag(4318933U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: Successfully granted everyone read-only access to path '{0}'", new object[] { targetPath });
		}

		// Token: 0x060070D2 RID: 28882 RVA: 0x003436CE File Offset: 0x003418CE
		internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool swapSchemeForPathBasedSites, bool fallbackToHttpContext, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
		{
			return SPWebApplication.Lookup(farm, requestUri, swapSchemeForPathBasedSites, fallbackToHttpContext, false, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
		}

		// Token: 0x060070D3 RID: 28883 RVA: 0x003436E0 File Offset: 0x003418E0
		internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool swapSchemeForPathBasedSites, bool fallbackToHttpContext, bool skipFillFileSystemCache, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
		{
			hostHeaderSiteInfo = null;
			SPWebApplication spwebApplication = null;
			lookupRequiredContext = false;
			Uri uri;
			if (swapSchemeForPathBasedSites)
			{
				uri = SPHostHeaderSiteUri.SwapScheme(requestUri);
			}
			else
			{
				uri = requestUri;
			}
			alternateUrl = SPAlternateUrl.LookupCore(uri, farm);
			if (alternateUrl != null)
			{
				spwebApplication = SPWebApplication.AcquireAlternateUrlCache(farm)[alternateUrl.Collection.Id];
			}
			else
			{
				ULS.SendTraceTag(943220594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "alternateUrl is null", new object[0]) });
			}
			if (spwebApplication == null)
			{
				try
				{
					hostHeaderSiteInfo = SPSiteCache.LookupHostHeaderSite(requestUri, farm, skipFillFileSystemCache);
				}
				catch (SqlException ex)
				{
					if (Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl1(requestUri, false) || (!uri.IsLoopback && !fallbackToHttpContext))
					{
						throw;
					}
					ULS.SendTraceTag(6304790U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fallback to loopback check or http context check for uri {0} after encoutering SQL Exception {1}", new object[]
					{
						requestUri.ToString(),
						ex.ToString()
					});
					hostHeaderSiteInfo = null;
				}
				ULS.SendTraceTag(5842778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "SPSiteCache.LookupHostHeaderSite completed", new object[0]) });
				if (hostHeaderSiteInfo != null)
				{
					spwebApplication = (SPWebApplication)farm.GetObject(hostHeaderSiteInfo.ApplicationId);
					ULS.SendTraceTag(5842779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "farm.GetObject(hostHeaderSiteInfo.ApplicationId) completed", new object[0]) });
					alternateUrl = null;
				}
				else
				{
					ULS.SendTraceTag(943220595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "hostHeaderSiteInfo is null", new object[0]) });
				}
			}
			if (spwebApplication == null)
			{
				if (!Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl1(requestUri, false))
				{
					if (fallbackToHttpContext)
					{
						spwebApplication = SPWebApplication.LookupContextWebApplication();
						ULS.SendTraceTag(5842780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "LookupContextWebApplication completed", new object[0]) });
						if (spwebApplication != null)
						{
							lookupRequiredContext = true;
							alternateUrl = SPAlternateUrlCollectionManager.HandleUnmappedRequestUrl(uri, spwebApplication.AlternateUrls);
							ULS.SendTraceTag(5842781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "SPAlternateUrlCollectionManager.HandleUnmappedRequestUrl completed", new object[0]) });
						}
					}
					else if (uri.IsLoopback)
					{
						UriBuilder uriBuilder = new UriBuilder(uri);
						new EnvironmentPermission(EnvironmentPermissionAccess.Read, "COMPUTERNAME").Assert();
						try
						{
							uriBuilder.Host = Environment.MachineName;
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
						alternateUrl = SPAlternateUrl.LookupCore(uriBuilder.Uri, farm);
						ULS.SendTraceTag(5842782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "SPAlternateUrl.LookupCore completed", new object[0]) });
						if (alternateUrl != null)
						{
							spwebApplication = SPWebApplication.AcquireAlternateUrlCache(farm)[alternateUrl.Collection.Id];
							ULS.SendTraceTag(5842783U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "AcquireAlternateUrlCache completed", new object[0]) });
						}
					}
					else
					{
						ULS.SendTraceTag(943220598U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "request is not loopback", new object[0]) });
					}
				}
				else
				{
					ULS.SendTraceTag(885833U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Lookup info for request {0} could not be found and the request may be for an app.", new object[] { requestUri.ToString() });
				}
			}
			return spwebApplication;
		}

		// Token: 0x060070D4 RID: 28884 RVA: 0x00343AB4 File Offset: 0x00341CB4
		private static SPWebApplication LookupContextWebApplication()
		{
			SPFarm local = SPFarm.Local;
			if (!SPWebApplication.s_ContextWebApplicationInitialized)
			{
				ULS.SendTraceTag(1651979384U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Initializing context web application.");
				SPWebApplication spwebApplication = null;
				string text = HostingEnvironment.SiteName;
				if (text == null)
				{
					int currentInstanceId = SPIisWebSite.CurrentInstanceId;
					if (currentInstanceId != -1)
					{
						ULS.SendTraceTag(1651979385U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IIS Instance {0} found.", new object[] { currentInstanceId });
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								using (SPIisWebSite spiisWebSite = new SPIisWebSite(currentInstanceId))
								{
									if (spiisWebSite.Exists)
									{
										text = spiisWebSite.ServerComment;
									}
								}
							}
						}
						catch
						{
							throw;
						}
					}
				}
				if (text != null)
				{
					ULS.SendTraceTag(1651979386U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Context site server comment is {0}.", new object[] { text });
					foreach (SPService spservice in local.Services)
					{
						SPWebService spwebService = spservice as SPWebService;
						if (!(spwebService == null))
						{
							foreach (SPWebApplication spwebApplication2 in spwebService.WebApplications)
							{
								foreach (SPIisSettings spiisSettings in spwebApplication2.IisSettings.Values)
								{
									if (spiisSettings.ServerComment == text)
									{
										spwebApplication = spwebApplication2;
										break;
									}
								}
								if (spwebApplication != null)
								{
									break;
								}
							}
							if (spwebApplication != null)
							{
								break;
							}
							ULS.SendTraceTag(943220597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "couldn't find matching serverComment", new object[0]) });
						}
					}
				}
				if (spwebApplication != null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						SPWebApplication.s_ContextWebApplicationId = spwebApplication.Id;
					}
				}
				Thread.MemoryBarrier();
				SPWebApplication.s_ContextWebApplicationInitialized = true;
				ULS.SendTraceTag(1651979568U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Context web application initialized to {0}.", new object[] { SPWebApplication.s_ContextWebApplicationId });
			}
			if (SPWebApplication.s_ContextWebApplicationId == Guid.Empty)
			{
				return null;
			}
			return local.GetObject(SPWebApplication.s_ContextWebApplicationId) as SPWebApplication;
		}

		// Token: 0x060070D5 RID: 28885 RVA: 0x00343D80 File Offset: 0x00341F80
		internal void ApplyWebConfigModifications()
		{
			if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(946303598U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Skipping web config modifications for web app {0} in server {1} since IIBlast is enabled.", new object[]
				{
					this.GetResponseUri(SPUrlZone.Default).ToString(),
					SPServer.Local.Name
				});
				return;
			}
			Guid id = SPServer.Local.Id;
			string text = string.Empty;
			bool flag = false;
			ULS.SendTraceTag(4477390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebConfigModification: Applying web config modifications to web app {0} in server {1}", new object[]
			{
				this.GetResponseUri(SPUrlZone.Default).ToString(),
				SPServer.Local.Name
			});
			SPWebConfigFileChanges spwebConfigFileChanges = (SPWebConfigFileChanges)base.Farm.GetObject(SPWebConfigFileChanges.GenerateName(id), base.Id, typeof(SPWebConfigFileChanges));
			if (null == spwebConfigFileChanges)
			{
				spwebConfigFileChanges = new SPWebConfigFileChanges(id, this);
			}
			SPWebConfigFileChanges spwebConfigFileChanges2 = new SPWebConfigFileChanges(id, this);
			spwebConfigFileChanges2.RebuildListModifications(this.WebConfigModifications);
			SPWebService spwebService = (SPWebService)base.Parent;
			spwebConfigFileChanges2.AddListModifications(spwebService.WebConfigModifications);
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				string text2 = spiisSettings.Path.ToString();
				if (!text2.EndsWith("\\"))
				{
					text2 += "\\";
				}
				text2 += "web.config";
				if (!global::System.IO.File.Exists(text2))
				{
					ULS.SendTraceTag(959935025U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Missing web.config file {0} for applying modifications to web app {1} ", new object[] { text2, this.Name });
				}
				else
				{
					ULS.SendTraceTag(943220599U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Applying web config modifications to file {0} ", new object[] { text2 });
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(text2);
					spwebConfigFileChanges.RemoveModificationsWebConfigXmlDocument(xmlDocument);
					try
					{
						spwebConfigFileChanges2.ApplyModificationsWebConfigXmlDocument(xmlDocument, text2);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(1714842471U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Applying WebConfigModifications FAILED for web.config file {0} for web app {1}. Exception message - {2}", new object[] { text2, this.Name, ex.Message });
						text = text + SPResource.GetString("WebConfigModificationError", new object[] { text2 }) + "\r\n";
						text = text + ex.Message + "\r\n";
						continue;
					}
					try
					{
						xmlDocument.Save(text2);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1714842472U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Save of web.config file {0} for applying modifications to web app {1} failed. Error message - {2}", new object[] { text2, this.Name, ex2.Message });
						text = text + SPResource.GetString("FailedToSaveWebConfig", new object[] { text2 }) + "\r\n";
						text = text + ex2.Message + "\r\n";
						continue;
					}
					flag = true;
					ULS.SendTraceTag(943220600U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Saved web config file {0} ", new object[] { text2 });
				}
			}
			if (flag)
			{
				spwebConfigFileChanges.RebuildListModifications(this.WebConfigModifications);
				spwebConfigFileChanges.AddListModifications(spwebService.WebConfigModifications);
				try
				{
					spwebConfigFileChanges.Update();
					goto IL_0451;
				}
				catch (Exception ex3)
				{
					if (!(ex3 is SPUpdatedConcurrencyException) && !(ex3 is SPDuplicateObjectException))
					{
						ULS.SendTraceTag(1681420853U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: FileChanges that store the web config modifications applied to web app {0} in server {1} cannot be saved. There might be a problem removing them next time.", new object[]
						{
							this.GetResponseUri(SPUrlZone.Default).ToString(),
							SPServer.Local.Name
						});
						throw;
					}
					SPWebConfigFileChanges spwebConfigFileChanges3 = (SPWebConfigFileChanges)SPConfigurationDatabase.Local.GetObject(SPWebConfigFileChanges.GenerateName(id), base.Id, typeof(SPWebConfigFileChanges));
					if (!spwebConfigFileChanges.Equals(spwebConfigFileChanges3))
					{
						ULS.SendTraceTag(1681420852U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: Different web config modifications applied to web app {0} in farm. Server {1}", new object[]
						{
							this.GetResponseUri(SPUrlZone.Default).ToString(),
							SPServer.Local.Name
						});
						throw;
					}
					goto IL_0451;
				}
			}
			ULS.SendTraceTag(946483823U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Changes not applied to web application {0} with Url {1}", new object[]
			{
				this.Name,
				this.GetResponseUri(SPUrlZone.Default).ToString()
			});
			IL_0451:
			if (text.Length > 0)
			{
				throw new SPException(text);
			}
		}

		// Token: 0x060070D6 RID: 28886 RVA: 0x00344254 File Offset: 0x00342454
		public void ApplyWebConfigModificationsAsync()
		{
			if (base.Farm.TimerService.Instances.Count > 1)
			{
				SPWebApplicationWebConfigJobDefinition spwebApplicationWebConfigJobDefinition = new SPWebApplicationWebConfigJobDefinition(this);
				spwebApplicationWebConfigJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				spwebApplicationWebConfigJobDefinition.RunOnDisabledServiceInstances = true;
				try
				{
					spwebApplicationWebConfigJobDefinition.Update();
					ULS.SendTraceTag(508704017U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ApplyWebConfigModificationsAsync created and updated job {0},{1},{2}.", new object[]
					{
						spwebApplicationWebConfigJobDefinition.DisplayName,
						SPServer.Local.Id,
						spwebApplicationWebConfigJobDefinition.Id
					});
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
			ULS.SendTraceTag(509223579U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Apply web config modifications to web app {0} ", new object[] { this.GetResponseUri(SPUrlZone.Default).ToString() });
			try
			{
				this.ApplyWebConfigModifications();
			}
			catch (SPException ex2)
			{
				text = text + SPResource.GetString("WebConfigModificationErrorAtWebApp", new object[] { base.Id.ToString() }) + "\r\n";
				text = text + ex2.Message + "\r\n\r\n";
			}
			if (text.Length > 0)
			{
				throw new SPException(text);
			}
		}

		// Token: 0x060070D7 RID: 28887 RVA: 0x003443CC File Offset: 0x003425CC
		internal List<SPIisWebSite> GetLocalIisWebSites()
		{
			List<SPIisWebSite> list = new List<SPIisWebSite>();
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				int preferredInstanceId;
				if (SPIisWebSite.LookupByServerComment(spiisSettings.ServerComment, out preferredInstanceId))
				{
					list.Add(new SPIisWebSite(preferredInstanceId));
				}
				else
				{
					preferredInstanceId = spiisSettings.PreferredInstanceId;
					ULS.SendTraceTag(1735144047U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Cannot find any iis web site with Server Comment = [{0}], will try instance id = [{1}]", new object[] { spiisSettings.ServerComment, preferredInstanceId });
					SPIisWebSite spiisWebSite = new SPIisWebSite(preferredInstanceId);
					if (spiisWebSite.Exists)
					{
						ULS.SendTraceTag(1735144048U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "But we find an iis web site matching the preferred instance id = [{0}]", new object[] { preferredInstanceId });
						list.Add(spiisWebSite);
					}
					else
					{
						spiisWebSite.Dispose();
					}
				}
			}
			return list;
		}

		// Token: 0x060070D8 RID: 28888 RVA: 0x003444D0 File Offset: 0x003426D0
		internal static void FlushCaches()
		{
			SPWebApplication.s_AlternateUrlCache = null;
		}

		// Token: 0x060070D9 RID: 28889 RVA: 0x003444D8 File Offset: 0x003426D8
		internal static void CopyAppDomainDirectories(DirectoryInfo vrPath, SPProvisioningAssistant.OverwriteSetting overwrite)
		{
			string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH);
			string rootSetupPath3 = SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PREVIOUS_PATH);
			string text = vrPath.ToString() + "\\App_GlobalResources";
			string text2 = vrPath.ToString() + "\\_app_bin";
			string text3 = vrPath.ToString() + "\\bin";
			string text4 = vrPath.ToString() + "\\App_Browsers";
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoDirectoryCopy(rootSetupPath + "\\resources", text, 1, false, (int)overwrite);
				administrationOperation.DoDirectoryCopy(rootSetupPath + "\\bin", text2, 5, false, (int)overwrite);
				administrationOperation.DoSPAspSiteMapFileCopy(rootSetupPath2, rootSetupPath3, SPWebApplication.LAYOUTS_SITEMAP_NAME, text2, true, true);
				administrationOperation.DoDirectoryCreate(text3, true, 1);
				administrationOperation.DoDirectoryCopy(rootSetupPath + "\\browsers", text4, 1, false, (int)overwrite);
				return;
			}
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\resources"), text, SPAclGroupAccessLevel.WSSWPG_ReadExecute, false, overwrite);
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\bin"), text2, SPAclGroupAccessLevel.AppBinFolder, false, overwrite);
				SPAspSiteMapFile.Copy(rootSetupPath2, rootSetupPath3, SPWebApplication.LAYOUTS_SITEMAP_NAME, text2, true, true);
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text3), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\browsers"), text4, SPAclGroupAccessLevel.WSSWPG_ReadExecute, false, overwrite);
				return;
			}
			SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text2), SPAclGroupAccessLevel.AppBinFolder);
			SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text3), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text4), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		}

		// Token: 0x060070DA RID: 28890 RVA: 0x0034466F File Offset: 0x0034286F
		internal void LogSecurityPolicyChange()
		{
			this.LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags.None);
		}

		// Token: 0x060070DB RID: 28891 RVA: 0x00344678 File Offset: 0x00342878
		internal void LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags flags)
		{
			if (this.m_bDisablePolicyLogging)
			{
				return;
			}
			foreach (SPContentDatabase spcontentDatabase in this.ContentDatabases)
			{
				if (!spcontentDatabase.NeedsUpgrade || !(spcontentDatabase.SchemaVersion < new Version("16.0.0.0")))
				{
					spcontentDatabase.LogChange(Guid.Empty, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy, (flags == SPChangeSecurityPolicy.Flags.None) ? null : new int?((int)flags));
				}
			}
		}

		// Token: 0x060070DC RID: 28892 RVA: 0x00344710 File Offset: 0x00342910
		public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
		{
			bool? flag = null;
			if (this.m_OutboundMailEnableSslInitialized)
			{
				flag = new bool?(this.m_OutboundMailEnableSsl);
			}
			this.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, flag, this.m_OutboundMailPort);
		}

		// Token: 0x060070DD RID: 28893 RVA: 0x0034474C File Offset: 0x0034294C
		public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort)
		{
			this.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, this.m_OutboundMailUserName, (this.m_OutboundMailPassword == null) ? null : SPCredentialManager.DecryptWithApplicationCredentialKey(this.m_OutboundMailPassword));
		}

		// Token: 0x060070DE RID: 28894 RVA: 0x00344784 File Offset: 0x00342984
		public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword)
		{
			bool? flag = null;
			if (this.m_OutboundMailOverrideEnvelopeSenderInitialized)
			{
				flag = new bool?(this.m_OutboundMailOverrideEnvelopeSender);
			}
			this.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, sstrAuthPassword, this.m_OutboundMailCertificateThumbprint, flag);
		}

		// Token: 0x060070DF RID: 28895 RVA: 0x003447C8 File Offset: 0x003429C8
		internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword, string strCertificateThumbprint, bool? bOverrideEnvelopeSender)
		{
			this.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, sstrAuthPassword, strCertificateThumbprint, bOverrideEnvelopeSender, true);
		}

		// Token: 0x060070E0 RID: 28896 RVA: 0x003447F0 File Offset: 0x003429F0
		internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword, string strCertificateThumbprint, bool? bOverrideEnvelopeSender, bool doSelfUpdate)
		{
			ULS.SendTraceTag(4494608U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating outboud email settings SMTPServer = {0}, From = {1}, ReplyTo = {2}, CodePage = {3}, EnableSsl = {4}, Port = {5}, AuthUserName = {6}, Thumbprint = {7}, OverrideEnvelopeSender = {8}", new object[] { strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, strCertificateThumbprint, bOverrideEnvelopeSender });
			this.Details["UpdateMailSettings"] = "true";
			SPOutboundMailServiceInstance outboundMailServiceInstance = this.OutboundMailServiceInstance;
			if (!string.IsNullOrEmpty(strOutboundSMTPServer))
			{
				strOutboundSMTPServer = strOutboundSMTPServer.Trim();
			}
			bool flag;
			if (string.IsNullOrEmpty(strOutboundSMTPServer))
			{
				this.OutboundMailServiceInstance = null;
				flag = true;
			}
			else if (outboundMailServiceInstance != null && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(strOutboundSMTPServer, outboundMailServiceInstance.Server.Address))
			{
				flag = false;
			}
			else
			{
				SPServer spserver = null;
				try
				{
					spserver = new SPServer(strOutboundSMTPServer, false);
				}
				catch
				{
					throw new SPException(SPResource.GetString("OutgoingSmtpNotValid", new object[0]));
				}
				spserver = base.Farm.Servers.Ensure(spserver);
				SPOutboundMailService spoutboundMailService = new SPOutboundMailService(string.Empty, base.Farm);
				spoutboundMailService.Update(true);
				SPOutboundMailServiceInstance spoutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, spserver);
				spoutboundMailServiceInstance.Update(true);
				this.OutboundMailServiceInstance = spoutboundMailServiceInstance;
				flag = true;
			}
			if (string.IsNullOrWhiteSpace(strFromAddress))
			{
				this.OutboundMailSenderAddress = null;
			}
			else
			{
				this.OutboundMailSenderAddress = strFromAddress.Trim();
			}
			if (string.IsNullOrWhiteSpace(strReplyToAddress))
			{
				this.OutboundMailReplyToAddress = null;
			}
			else
			{
				this.OutboundMailReplyToAddress = strReplyToAddress.Trim();
			}
			this.OutboundMailCodePage = nCodePage;
			this.OutboundMailEnableSsl = bEnableSsl;
			this.OutboundMailPort = nPort;
			this.OutboundMailCertificateThumbprint = strCertificateThumbprint;
			this.OutboundMailOverrideEnvelopeSender = bOverrideEnvelopeSender;
			if (string.IsNullOrWhiteSpace(strAuthUserName))
			{
				this.OutboundMailUserName = null;
				this.OutboundMailPassword = null;
			}
			else
			{
				this.OutboundMailUserName = strAuthUserName.Trim();
				this.OutboundMailPassword = sstrAuthPassword;
			}
			if (doSelfUpdate)
			{
				this.Update();
			}
			if (flag && outboundMailServiceInstance != null)
			{
				try
				{
					outboundMailServiceInstance.Delete();
				}
				catch (InvalidOperationException)
				{
				}
			}
		}

		// Token: 0x060070E1 RID: 28897 RVA: 0x00344A04 File Offset: 0x00342C04
		public void UpdateMmsAccount(SPMobileMessagingAccount account)
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.m_OutboundMmsServiceAccount == null)
			{
				string text = string.Format("MmsAccount - {0}", Guid.NewGuid().ToString("D"));
				this.m_OutboundMmsServiceAccount = new SPOutboundMobileServiceAccount(text, this);
			}
			this.m_OutboundMmsServiceAccount.Update(account);
			this.Update();
		}

		// Token: 0x060070E2 RID: 28898 RVA: 0x00344A80 File Offset: 0x00342C80
		public void UpdateSmsAccount(SPMobileMessagingAccount account)
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.m_OutboundSmsServiceAccount == null)
			{
				string text = string.Format("SmsAccount - {0}", Guid.NewGuid().ToString("D"));
				this.m_OutboundSmsServiceAccount = new SPOutboundMobileServiceAccount(text, this);
			}
			this.m_OutboundSmsServiceAccount.Update(account);
			this.Update();
		}

		// Token: 0x060070E3 RID: 28899 RVA: 0x00344AFC File Offset: 0x00342CFC
		internal static void SetVersionOnIisWebSite(string binaryVersion, string buildVersion, DirectoryInfo di, bool force)
		{
			ULS.SendTraceTag(943220787U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Stamping version on IisWebSite({0}, {1}, {2})", new object[] { binaryVersion, buildVersion, di.FullName }) });
			try
			{
				string text = di.FullName + "\\_vti_pvt";
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPServer.CreateDirectory(text, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoDirectoryCreate(text, false, 1);
				}
				if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					if (!force)
					{
						goto IL_03E6;
					}
				}
				try
				{
					FileInfo fileInfo = new FileInfo(text + "\\buildversion.cnf");
					if (fileInfo.Exists)
					{
						using (StreamReader streamReader = fileInfo.OpenText())
						{
							streamReader.ReadLine();
							string text2 = streamReader.ReadLine();
							if (text2 != null && text2.Length > 23)
							{
								string text3 = text2.Substring(23);
								Version version = null;
								Version version2 = null;
								try
								{
									version = new Version(buildVersion);
									version2 = new Version(text3);
								}
								catch (FormatException)
								{
								}
								if (version == null)
								{
									ULS.SendTraceTag(20492302U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to parse target version from {0} failed", new object[] { buildVersion }) });
								}
								if (version2 == null)
								{
									ULS.SendTraceTag(20492303U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to parse current version from {0} in file {1} failed.", new object[] { text3, fileInfo.FullName }) });
								}
								if (version2 != null && version != null)
								{
									if (version == version2)
									{
										ULS.SendTraceTag(20492304U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} == {1} on {2} .", new object[]
										{
											version.ToString(),
											version2.ToString(),
											fileInfo.FullName
										}) });
									}
									else if (version < version2)
									{
										ULS.SendTraceTag(20492305U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} < {1} on {2} .", new object[]
										{
											version.ToString(),
											version2.ToString(),
											fileInfo.FullName
										}) });
									}
								}
							}
							else
							{
								ULS.SendTraceTag(20492306U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to read version from {0} failed, the line read out is {1}.", new object[] { fileInfo.FullName, text2 }) });
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20492307U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "VERSION LOG: Prevent any possibility of behavior change. Exception: {0}", new object[] { ex.ToString() });
				}
				FileInfo fileInfo2 = new FileInfo(text + "\\service.cnf");
				using (StreamWriter streamWriter = fileInfo2.CreateText())
				{
					streamWriter.WriteLine(SPConstants.vtiEncoding);
					streamWriter.WriteLine(SPConstants.vtiMetadictFormat, binaryVersion);
					streamWriter.WriteLine();
				}
				fileInfo2 = new FileInfo(text + "\\services.cnf");
				using (StreamWriter streamWriter2 = fileInfo2.CreateText())
				{
					streamWriter2.WriteLine("/");
				}
				fileInfo2 = new FileInfo(text + "\\buildversion.cnf");
				using (StreamWriter streamWriter3 = fileInfo2.CreateText())
				{
					streamWriter3.WriteLine(SPConstants.vtiEncoding);
					streamWriter3.WriteLine(SPConstants.vtiBuildVersionFormat, buildVersion);
					streamWriter3.WriteLine();
					goto IL_0410;
				}
				IL_03E6:
				ULS.SendTraceTag(4477391U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "VERSION LOG (SET): IISBlast is enabled, skipping stamping version on IisWebSite ({0})", new object[] { di.FullName });
				IL_0410:;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17127008U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Failed to stamp version on IIS Web Site ({0}, {1}, {2}): {3}", new object[]
				{
					binaryVersion,
					buildVersion,
					di.FullName,
					ex2.ToString()
				}));
				throw;
			}
		}

		// Token: 0x060070E4 RID: 28900 RVA: 0x00345014 File Offset: 0x00343214
		internal bool MigratePolicyUser(string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			bool flag = false;
			foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
			{
				SPPolicy sppolicy = sppolicyCollection[oldLogin];
				if (sppolicy != null && (allowedOldBinaryIds == null || allowedOldBinaryIds.Contains(sppolicy.BinaryId, ByteArrayComparer.Comparer)))
				{
					if (sppolicyCollection[newLogin] != null)
					{
						sppolicyCollection.Remove(newLogin);
					}
					sppolicy.MigrateUser(newLogin, newBinaryId);
					sppolicyCollection.UpdateDictionaries();
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060070E5 RID: 28901 RVA: 0x003450AC File Offset: 0x003432AC
		internal string GetZoneName(SPUrlZone zone)
		{
			string text;
			if ((SPUrlZone)(-1) == zone)
			{
				text = "All Zones";
			}
			else if (zone == SPUrlZone.Default)
			{
				text = "All Zones";
			}
			else if (SPUrlZone.Intranet == zone)
			{
				text = "Intranet";
			}
			else if (SPUrlZone.Internet == zone)
			{
				text = "Internet";
			}
			else if (SPUrlZone.Custom == zone)
			{
				text = "Custom";
			}
			else if (SPUrlZone.Extranet == zone)
			{
				text = "Extranet";
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "Unknown Zone '{0}'", new object[] { zone });
			}
			return text;
		}

		// Token: 0x060070E6 RID: 28902 RVA: 0x00345124 File Offset: 0x00343324
		private bool DoesUserHaveDenyPolicyInPlace(string userName)
		{
			if (userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			bool flag = false;
			SPPolicyRole specialRole = this.PolicyRoles.GetSpecialRole(SPPolicyRoleType.DenyAll);
			SPPolicyRole specialRole2 = this.PolicyRoles.GetSpecialRole(SPPolicyRoleType.DenyWrite);
			foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
			{
				SPPolicy sppolicy = sppolicyCollection[userName];
				if (sppolicy != null && (sppolicy.PolicyRoleBindings.ContainsById(specialRole.Id) || sppolicy.PolicyRoleBindings.ContainsById(specialRole2.Id)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				SPPolicyCollection policies = this.Policies;
				SPPolicy sppolicy = policies[userName];
				if (sppolicy != null && (sppolicy.PolicyRoleBindings.ContainsById(specialRole.Id) || sppolicy.PolicyRoleBindings.ContainsById(specialRole2.Id)))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060070E7 RID: 28903 RVA: 0x0034521C File Offset: 0x0034341C
		public void AddMigrateUserToClaimsPolicy(string userName)
		{
			bool flag = false;
			SPPolicy sppolicy = null;
			SPPolicyRole sppolicyRole = null;
			this.AddMigrateUserToClaimsPolicy(userName, out flag, out sppolicy, out sppolicyRole);
		}

		// Token: 0x060070E8 RID: 28904 RVA: 0x00345240 File Offset: 0x00343440
		internal string AddMigrateUserToClaimsPolicy(string userName, out bool permissionsHaveChanged, out SPPolicy policy, out SPPolicyRole policyRole)
		{
			if (userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(userName);
			permissionsHaveChanged = false;
			string text;
			userName = (text = (this.UseClaimsAuthentication ? spclaim.ToEncodedString() : userName));
			if (this.DoesUserHaveDenyPolicyInPlace(userName))
			{
				ULS.SendTraceTag(1431240U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPWebApplication: User '{0}' has a deny web application policy in place for web applicaiton '{1}'.", new object[] { userName, this.Name });
				throw new InvalidOperationException();
			}
			if (!this.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(2482785U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPWebApplication: The web applicaiton '{1}' is not in claims mode.", new object[] { this.Name });
				throw new InvalidOperationException();
			}
			policyRole = this.PolicyRoles.GetSpecialRole(SPPolicyRoleType.FullControl);
			policy = null;
			policy = this.Policies.Add(userName, "PowerShell Policy");
			if (policy.PolicyRoleBindings.ContainsById(policyRole.Id))
			{
				ULS.SendTraceTag(1431241U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: User '{0}' has already has 'Full Control' rights for web applicaiton '{1}' so we won't remove them.", new object[] { userName, this.Name });
			}
			else
			{
				policy.PolicyRoleBindings.Add(policyRole);
				permissionsHaveChanged = true;
				ULS.SendTraceTag(1431242U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPWebApplication: User '{0}' has been granted 'Full Control' rights for web applicaiton '{1}' which will {2}be removed.", new object[]
				{
					userName,
					this.Name,
					permissionsHaveChanged ? string.Empty : "not"
				});
			}
			return text;
		}

		// Token: 0x060070E9 RID: 28905 RVA: 0x003453B0 File Offset: 0x003435B0
		public void ValidateMigrateUserParameters(SPWebApplication.SPMigrateUserParameters parameters)
		{
			if (parameters != null && parameters.HasDatabaseToMigrate)
			{
				foreach (SPContentDatabase spcontentDatabase in parameters.DatabasesToMigrate)
				{
					if (null == spcontentDatabase.WebApplication)
					{
						ULS.SendTraceTag(2187715U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SPWebApplication '{0}', SPContentDatabase '{1}': Content database is not attatched to SPWebApplication so skipping it.", new object[] { this.DisplayName, spcontentDatabase.DisplayName });
						throw new ArgumentException(null, "parameters");
					}
					if (spcontentDatabase.WebApplication.Id != base.Id)
					{
						ULS.SendTraceTag(2187716U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SPWebApplication '{0}', SPContentDatabase '{1}': Content database belongs to different SPWebApplication '{2}' so skipping it.", new object[]
						{
							this.DisplayName,
							spcontentDatabase.DisplayName,
							spcontentDatabase.WebApplication.DisplayName
						});
						throw new ArgumentException(null, "parameters");
					}
				}
			}
		}

		// Token: 0x060070EA RID: 28906 RVA: 0x003454BC File Offset: 0x003436BC
		public bool MigrateUsersToClaims(NTAccount account, bool removePermissionsAfter)
		{
			return this.MigrateUsersToClaims(account, removePermissionsAfter, null);
		}

		// Token: 0x060070EB RID: 28907 RVA: 0x003454C8 File Offset: 0x003436C8
		public bool MigrateUsersToClaims(NTAccount account, bool removePermissionsAfter, SPWebApplication.SPMigrateUserParameters parameters)
		{
			if (null == account)
			{
				throw new ArgumentNullException("account");
			}
			SPMigrateEntitiesOperationParameters spmigrateEntitiesOperationParameters;
			if (parameters != null)
			{
				spmigrateEntitiesOperationParameters = new SPMigrateEntitiesOperationParameters(parameters);
			}
			else
			{
				spmigrateEntitiesOperationParameters = new SPMigrateEntitiesOperationParameters();
			}
			spmigrateEntitiesOperationParameters.Account = account;
			spmigrateEntitiesOperationParameters.RemoveAccountPermissionsAfter = removePermissionsAfter;
			bool flag = false;
			try
			{
				if (!this.UseClaimsAuthentication)
				{
					this.UseClaimsAuthentication = true;
					this.Update();
					ULS.SendTraceTag(1431245U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Updated web applicaiton '{0}' to claims.", new object[] { this.Name });
				}
				SPWebApplication.IMigrateUserCallback migrateUserCallback = new SPClaimProviderConvertUserToClaim();
				ULS.SendTraceTag(1431246U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Migrating user to claims for web applicaiton '{0}'.", new object[] { this.Name });
				flag = this.MigrateEntities(migrateUserCallback, spmigrateEntitiesOperationParameters);
				ULS.SendTraceTag(1431247U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Migrated user to claims for web applicaiton '{0}'.", new object[] { this.Name });
			}
			catch (Exception)
			{
				flag = false;
				throw;
			}
			return flag;
		}

		// Token: 0x060070EC RID: 28908 RVA: 0x003455C4 File Offset: 0x003437C4
		[Obsolete("Deprecated, please use MigrateUsersToClaims.")]
		public void MigrateUsers(bool toClaims)
		{
			if (!toClaims)
			{
				throw new InvalidOperationException();
			}
			SPWebApplication.IMigrateUserCallback migrateUserCallback;
			if (toClaims)
			{
				migrateUserCallback = new SPClaimProviderConvertUserToClaim();
			}
			else
			{
				migrateUserCallback = new SPClaimProviderConvertUserFromClaim();
			}
			this.MigrateUsers(migrateUserCallback);
		}

		// Token: 0x060070ED RID: 28909 RVA: 0x003455F2 File Offset: 0x003437F2
		public void MigrateUsers(SPWebApplication.IMigrateUserCallback callback)
		{
			this.MigrateUsers(callback, null);
		}

		// Token: 0x060070EE RID: 28910 RVA: 0x00345600 File Offset: 0x00343800
		public bool MigrateUsers(SPWebApplication.IMigrateUserCallback callback, SPWebApplication.SPMigrateUserParameters parameters)
		{
			SPMigrateEntitiesOperationParameters spmigrateEntitiesOperationParameters;
			if (parameters != null)
			{
				spmigrateEntitiesOperationParameters = new SPMigrateEntitiesOperationParameters(parameters);
			}
			else
			{
				spmigrateEntitiesOperationParameters = new SPMigrateEntitiesOperationParameters();
			}
			return this.MigrateEntities(callback, spmigrateEntitiesOperationParameters);
		}

		// Token: 0x060070EF RID: 28911 RVA: 0x00345630 File Offset: 0x00343830
		public bool MigrateEntities(SPWebApplication.IMigrateUserCallback callback, SPMigrateEntitiesOperationParameters parameters)
		{
			SPPrincipalMigrator spprincipalMigrator = new SPPrincipalMigrator(this, parameters, callback);
			return spprincipalMigrator.Run();
		}

		// Token: 0x060070F0 RID: 28912 RVA: 0x00345650 File Offset: 0x00343850
		public bool MigrateEntities(IMigrateEntityForWebApplicationCallback callback, SPMigrateEntitiesOperationParameters parameters)
		{
			bool flag;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenTenantMoveMigrateAclStores))
			{
				ISPSiteSubscriptionEnumerator ispsiteSubscriptionEnumerator = new SPSiteSubscriptionEnumerator(this, parameters);
				ICollection<IMigratableSPAclStore> aclStoresToMigrate = MigratableSPAclStores.GetAclStoresToMigrate();
				SPPrincipalMigrator spprincipalMigrator = new SPPrincipalMigrator(this, parameters, callback, ispsiteSubscriptionEnumerator, aclStoresToMigrate);
				flag = spprincipalMigrator.Run();
			}
			else
			{
				SPPrincipalMigrator spprincipalMigrator2 = new SPPrincipalMigrator(this, parameters, callback);
				flag = spprincipalMigrator2.Run();
			}
			return flag;
		}

		// Token: 0x060070F1 RID: 28913 RVA: 0x003456A0 File Offset: 0x003438A0
		internal static void UnprovisionIisWebSites(bool deleteWebSites, string[] serverComments, string applicationPoolId)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPWebApplication.UnprovisionIisWebSitesAsAdministrator(deleteWebSites, serverComments, applicationPoolId);
				return;
			}
			SPWebApplication.UnprovisionIisWebSitesThroughAdministrationService(deleteWebSites, serverComments, applicationPoolId);
		}

		// Token: 0x060070F2 RID: 28914 RVA: 0x003456BA File Offset: 0x003438BA
		internal void UpdateAuthenticationSettings(SPUrlZone zone, SPIisSettings newSettings)
		{
			this.UpdateAuthenticationSettings(zone, newSettings, true);
		}

		// Token: 0x060070F3 RID: 28915 RVA: 0x003456C8 File Offset: 0x003438C8
		internal void UpdateAuthenticationSettings(SPUrlZone zone, SPIisSettings newSettings, bool createJob)
		{
			SPIisSettings spiisSettings = this.IisSettings[zone];
			if (spiisSettings.UseClaimsAuthentication != newSettings.UseClaimsAuthentication)
			{
				throw new ArgumentException(null, "newSettings");
			}
			if (!newSettings.UseClaimsAuthentication && AuthenticationMode.Forms == newSettings.AuthenticationMode)
			{
				throw new ArgumentException(null, "newSettings");
			}
			if (newSettings.AuthenticationMode != AuthenticationMode.Windows)
			{
				if (!string.IsNullOrEmpty(newSettings.RoleManagerName) && Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(newSettings.RoleManagerName, newSettings.MembershipProviderName))
				{
					throw new SPException(SPResource.GetString("ProviderErrorNameConflict", new object[0]));
				}
				foreach (SPUrlZone spurlZone in this.IisSettings.Keys)
				{
					if (spurlZone != zone)
					{
						SPIisSettings spiisSettings2 = this.IisSettings[spurlZone];
						string membershipProviderName = spiisSettings2.MembershipProviderName;
						bool flag = spiisSettings2.UseClaimsAuthentication && newSettings.UseClaimsAuthentication;
						if (!string.IsNullOrEmpty(membershipProviderName))
						{
							if (!flag && Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(membershipProviderName, newSettings.MembershipProviderName))
							{
								throw new SPException(SPResource.GetString("MembershipProviderErrorNameConflict", new object[0]));
							}
							if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(membershipProviderName, newSettings.RoleManagerName))
							{
								throw new SPException(SPResource.GetString("RoleManagerErrorNameConflict", new object[0]));
							}
						}
						string roleManagerName = spiisSettings2.RoleManagerName;
						if (!string.IsNullOrEmpty(roleManagerName))
						{
							if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(roleManagerName, newSettings.MembershipProviderName))
							{
								throw new SPException(SPResource.GetString("MembershipProviderErrorNameConflict", new object[0]));
							}
							if (!flag && Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(roleManagerName, newSettings.RoleManagerName))
							{
								throw new SPException(SPResource.GetString("RoleManagerErrorNameConflict", new object[0]));
							}
						}
					}
				}
			}
			spiisSettings.CopyFrom(newSettings);
			if (spiisSettings.Details.Count != 0)
			{
				spiisSettings.Details["Zone"] = Convert.ToString(zone);
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.AuthenticationProviderSetting.Update", this.DisplayName, spiisSettings.Details);
			}
			this.Update();
			this.Provision();
			Guid.NewGuid();
			if (createJob && base.Farm.TimerService.Instances.Count > 1)
			{
				new SPWebApplicationProvisioningJobDefinition(this)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x060070F4 RID: 28916 RVA: 0x0034591C File Offset: 0x00343B1C
		internal Dictionary<string, string> CurrentDatabaseDiagnosticStatus()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SecurityIdentifier currentSecurityIdentifier = this.ApplicationPool.GetCurrentSecurityIdentifier();
			if (currentSecurityIdentifier != null)
			{
				using (IEnumerator<SPContentDatabase> enumerator = this.ContentDatabases.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPContentDatabase spcontentDatabase = enumerator.Current;
						if (!dictionary.ContainsKey(spcontentDatabase.Server))
						{
							try
							{
								bool flag = spcontentDatabase.HasServerPermission(currentSecurityIdentifier, "VIEW SERVER STATE");
								dictionary[spcontentDatabase.Server] = flag.ToString();
							}
							catch (SqlException ex)
							{
								dictionary[spcontentDatabase.Server] = "Fail To Check";
								ULS.SendTraceTag(892744296U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Fail to check server permission for {0} error {1}", new object[] { spcontentDatabase.Server, ex.Message }) });
							}
						}
					}
					return dictionary;
				}
			}
			ULS.SendTraceTag(892744297U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the sid of the application pool {0} account.", new object[] { this.ApplicationPool.Name });
			return dictionary;
		}

		// Token: 0x060070F5 RID: 28917 RVA: 0x00345A64 File Offset: 0x00343C64
		private void ProvisionIisWebSites()
		{
			ULS.SendTraceTag(943220788U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPWebApplication.Provision() for {0}", new object[] { this.ToString() }) });
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				this.ProvisionIisWebSitesAsAdministrator();
			}
			else
			{
				this.ProvisionIisWebSitesThroughAdministrationService();
			}
			ULS.SendTraceTag(943220789U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPWebApplication.Provision()" });
		}

		// Token: 0x060070F6 RID: 28918 RVA: 0x00345AF0 File Offset: 0x00343CF0
		private void ProvisionIisWebSitesAsAdministrator()
		{
			ULS.SendTraceTag(943220790U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning {0} Iis Web Sites as a machine admin.", new object[] { this.IisSettings.Count }) });
			SPIisSettings[] array = new SPIisSettings[this.IisSettings.Count];
			this.IisSettings.Values.CopyTo(array, 0);
			SPProvisioningAssistant.ProvisionWebApplication(this.Name, this.ApplicationPool.Name, array, this is SPAdministrationWebApplication);
			ULS.SendTraceTag(943220791U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Primary provisioning completed." });
			SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning(array, this is SPAdministrationWebApplication);
		}

		// Token: 0x060070F7 RID: 28919 RVA: 0x00345BC0 File Offset: 0x00343DC0
		private void ProvisionIisWebSitesThroughAdministrationService()
		{
			ULS.SendTraceTag(943220792U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning {0} Iis Web Sites through the timer service.", new object[] { this.IisSettings.Count }) });
			int count = this.IisSettings.Count;
			object[] array = new object[count];
			int num = 0;
			foreach (SPIisSettings spiisSettings in this.IisSettings.Values)
			{
				array[num] = spiisSettings.MarshalForAdminService();
				num++;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				administrationOperation.DoProvisionWebApplication(this.Name, this.ApplicationPool.Name, array, this is SPAdministrationWebApplication);
			}
			catch (RemotingException ex)
			{
				ULS.SendTraceTag(943220793U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to provision via timer service.  {0}", new object[] { ex }) });
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060070F8 RID: 28920 RVA: 0x00345D18 File Offset: 0x00343F18
		private static void UnprovisionIisWebSitesAsAdministrator(bool deleteWebSites, string[] serverComments, string applicationPoolId)
		{
			ULS.SendTraceTag(943220833U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Unprovisioning as a Machine Admin" });
			SPProvisioningAssistant.UnprovisionWebApplication(deleteWebSites, serverComments);
			SPProvisioningAssistant.UnprovisionApplicationPool(applicationPoolId);
		}

		// Token: 0x060070F9 RID: 28921 RVA: 0x00345D58 File Offset: 0x00343F58
		private static void UnprovisionIisWebSitesThroughAdministrationService(bool deleteWebSites, string[] serverComments, string applicationPoolId)
		{
			ULS.SendTraceTag(943220834U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Unprovisioning via the timer job" });
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				administrationOperation.DoUnprovisionWebApplication(deleteWebSites, serverComments);
				administrationOperation.DoUnprovisionApplicationPool(applicationPoolId);
			}
			catch (RemotingException ex)
			{
				ULS.SendTraceTag(943220835U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to provision via timer service.  {0}", new object[] { ex }) });
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060070FA RID: 28922 RVA: 0x00345E0C File Offset: 0x0034400C
		private Collection<string> InitializeBlockedFileExtensions()
		{
			return new Collection<string>();
		}

		// Token: 0x060070FB RID: 28923 RVA: 0x00345E20 File Offset: 0x00344020
		private Collection<string> InitializeBlockedViewAuditFileExtensions()
		{
			return new Collection<string> { "aspx", "gif", "png", "jpg", "jpeg", "css", "js", "xml", "xs", "master" };
		}

		// Token: 0x060070FC RID: 28924 RVA: 0x00345EA4 File Offset: 0x003440A4
		private Collection<string> InitializeFileSavePostProcessExtensions()
		{
			Collection<string> collection = new Collection<string>();
			if (!SPKillSwitch.IsActivated(new Guid("D17AE73D-58D3-43A3-9C12-E7523AB70820"), "05/30/2017", "OneDriveWeb-AddFilePostProcessExtension"))
			{
				SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
				if (initializationSettings.ContainsKey("FilePostProcessExtensions"))
				{
					string value = initializationSettings.GetValue<string>("FilePostProcessExtensions");
					foreach (string text in value.Split(new char[] { ';' }))
					{
						if (!string.IsNullOrEmpty(text) && !collection.Contains(text))
						{
							collection.Add(text);
						}
					}
				}
				else
				{
					collection.Add("jpg");
					collection.Add("jpeg");
				}
			}
			else
			{
				collection.Add("jpg");
				collection.Add("jpeg");
			}
			return collection;
		}

		// Token: 0x060070FD RID: 28925 RVA: 0x00345F74 File Offset: 0x00344174
		private Collection<string> InitializeBlockedAspNetExtensions()
		{
			return new Collection<string> { "ashx", "asmx", "json", "soap", "svc", "xamlx" };
		}

		// Token: 0x060070FE RID: 28926 RVA: 0x00345FCC File Offset: 0x003441CC
		private void AddSuperReaderPolicy()
		{
			SPPolicyCollection policies = this.Policies;
			SPPolicyRole specialRole = this.PolicyRoles.GetSpecialRole(SPPolicyRoleType.FullRead);
			string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
			SPPolicy sppolicy = policies.Add(value, value);
			sppolicy.PolicyRoleBindings.Add(specialRole);
		}

		// Token: 0x060070FF RID: 28927 RVA: 0x00346020 File Offset: 0x00344220
		private void EnsureDefaultPolicies()
		{
			this.AddPolicy(this.m_ApplicationPool.Username, SPPolicyRoleType.FullControl);
			this.AddPolicy(base.Farm.TimerService.ProcessIdentity.Username, SPPolicyRoleType.FullControl);
			string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
			this.AddPolicy(value, SPPolicyRoleType.FullRead);
		}

		// Token: 0x06007100 RID: 28928 RVA: 0x00346080 File Offset: 0x00344280
		private void AddPolicy(string username, SPPolicyRoleType roleType)
		{
			if (string.IsNullOrEmpty(username))
			{
				throw new ArgumentNullException("username");
			}
			SPPolicyRole specialRole = this.PolicyRoles.GetSpecialRole(roleType);
			SPPolicy sppolicy = this.Policies[username];
			if (sppolicy == null)
			{
				sppolicy = this.Policies.Add(username, username);
			}
			if (sppolicy.PolicyRoleBindings[specialRole] == null)
			{
				sppolicy.PolicyRoleBindings.AddById(specialRole.Id);
			}
			if (this.UseClaimsAuthentication)
			{
				SPClaim spclaim = SPClaimProviderManager.CreateUserClaim(username, SPOriginalIssuerType.Windows);
				string text = spclaim.ToEncodedString();
				sppolicy = this.Policies[text];
				if (sppolicy == null)
				{
					sppolicy = this.Policies.Add(text, string.Empty);
				}
				if (sppolicy.PolicyRoleBindings[specialRole] == null)
				{
					sppolicy.PolicyRoleBindings.AddById(specialRole.Id);
				}
			}
		}

		// Token: 0x06007101 RID: 28929 RVA: 0x00346144 File Offset: 0x00344344
		private string GetCustomPageLocation(SPWebApplication.SPCustomPage page)
		{
			if (!SPWebApplication.IsSpo)
			{
				return this.GetVersionedCustomPageLocation(page, 15);
			}
			switch (page)
			{
			case SPWebApplication.SPCustomPage.AccessDenied:
				return "/_LAYOUTS/ACCESSDENIED.ASPX";
			case SPWebApplication.SPCustomPage.Confirmation:
				return "/_LAYOUTS/CONFIRMATION.ASPX";
			case SPWebApplication.SPCustomPage.Error:
				return "/_LAYOUTS/ERROR.ASPX";
			case SPWebApplication.SPCustomPage.Login:
				return "/_LAYOUTS/LOGIN.ASPX";
			case SPWebApplication.SPCustomPage.RequestAccess:
				return "/_LAYOUTS/REQACC.ASPX";
			case SPWebApplication.SPCustomPage.Signout:
				return "/_LAYOUTS/SIGNOUT.ASPX";
			case SPWebApplication.SPCustomPage.WebDeleted:
				return "/_LAYOUTS/WEBDELETED.ASPX";
			default:
				return null;
			}
		}

		// Token: 0x06007102 RID: 28930 RVA: 0x003461B8 File Offset: 0x003443B8
		private string GetVersionedCustomPageLocation(SPWebApplication.SPCustomPage page, int compatibilityLevel)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
			{
				ULS.SendTraceTag(8741664U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedCustomPageLocation called with invalid compatibility level. compatibilityLevel: '{0}'", new object[] { compatibilityLevel });
				return null;
			}
			string text = Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsFolder(compatibilityLevel).ToUpperInvariant();
			switch (page)
			{
			case SPWebApplication.SPCustomPage.AccessDenied:
				return "/" + text + "/ACCESSDENIED.ASPX";
			case SPWebApplication.SPCustomPage.Confirmation:
				return "/" + text + "/CONFIRMATION.ASPX";
			case SPWebApplication.SPCustomPage.Error:
				return "/" + text + "/ERROR.ASPX";
			case SPWebApplication.SPCustomPage.Login:
				return "/" + text + "/LOGIN.ASPX";
			case SPWebApplication.SPCustomPage.RequestAccess:
				return "/" + text + "/REQACC.ASPX";
			case SPWebApplication.SPCustomPage.Signout:
				return "/" + text + "/SIGNOUT.ASPX";
			case SPWebApplication.SPCustomPage.WebDeleted:
				return "/" + text + "/WEBDELETED.ASPX";
			default:
				return null;
			}
		}

		// Token: 0x06007103 RID: 28931 RVA: 0x003462A4 File Offset: 0x003444A4
		private void PopulateReverseLookupPaths()
		{
			if (this.m_ReverseLookupMappedPaths == null)
			{
				Dictionary<string, SPWebApplication.SPCustomPage> dictionary = new Dictionary<string, SPWebApplication.SPCustomPage>();
				foreach (object obj in Enum.GetValues(typeof(SPWebApplication.SPCustomPage)))
				{
					SPWebApplication.SPCustomPage spcustomPage = (SPWebApplication.SPCustomPage)obj;
					string customPageLocation = this.GetCustomPageLocation(spcustomPage);
					if (customPageLocation != null)
					{
						dictionary.Add(customPageLocation, spcustomPage);
					}
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					this.m_ReverseLookupMappedPaths = dictionary;
				}
			}
		}

		// Token: 0x06007104 RID: 28932 RVA: 0x0034634C File Offset: 0x0034454C
		private void PopulateVersionedReverseLookupPaths()
		{
			if (SPWebApplication.IsSpo)
			{
				ULS.SendTraceTag(8741665U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "PopulateVersionedReverseLookupPaths: The VersionedCustomPages feature is not available.");
				throw new NotImplementedException();
			}
			if (this.m_VersionedReverseLookupMappedPaths == null)
			{
				Dictionary<string, KeyValuePair<SPWebApplication.SPCustomPage, int>> dictionary = new Dictionary<string, KeyValuePair<SPWebApplication.SPCustomPage, int>>();
				foreach (object obj in Enum.GetValues(typeof(SPWebApplication.SPCustomPage)))
				{
					SPWebApplication.SPCustomPage spcustomPage = (SPWebApplication.SPCustomPage)obj;
					string text = this.GetVersionedCustomPageLocation(spcustomPage, 14);
					if (text != null)
					{
						dictionary.Add(text, new KeyValuePair<SPWebApplication.SPCustomPage, int>(spcustomPage, 14));
					}
					text = this.GetVersionedCustomPageLocation(spcustomPage, 15);
					if (text != null)
					{
						dictionary.Add(text, new KeyValuePair<SPWebApplication.SPCustomPage, int>(spcustomPage, 15));
					}
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					this.m_VersionedReverseLookupMappedPaths = dictionary;
				}
			}
		}

		// Token: 0x06007105 RID: 28933 RVA: 0x00346440 File Offset: 0x00344640
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x17002078 RID: 8312
		// (get) Token: 0x06007106 RID: 28934 RVA: 0x00346443 File Offset: 0x00344643
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x06007107 RID: 28935 RVA: 0x00346448 File Offset: 0x00344648
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			string text = null;
			SPIisSettings spiisSettings = null;
			try
			{
				text = this.GetResponseUri(SPUrlZone.Default).ToString();
				spiisSettings = this.IisSettings[SPUrlZone.Default];
			}
			catch (KeyNotFoundException)
			{
				throw new SPException(SPResource.GetString("BackupWebApplicationNoDefaultUrl", new object[0]));
			}
			if (text == null || spiisSettings == null)
			{
				throw new SPException(SPResource.GetString("BackupWebApplicationNoDefaultUrl", new object[0]));
			}
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetParameter("SPServer", text);
			info.SetParameter("SPName", this.Name);
			bool flag = false;
			foreach (SPServerBinding spserverBinding in spiisSettings.ServerBindings)
			{
				if (!string.IsNullOrEmpty(spserverBinding.HostHeader))
				{
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[] { string.Empty }), spserverBinding.HostHeader);
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[] { string.Empty }), spserverBinding.Port.ToString(CultureInfo.InvariantCulture));
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (SPSecureBinding spsecureBinding in spiisSettings.SecureBindings)
				{
					if (!string.IsNullOrEmpty(spsecureBinding.HostHeader))
					{
						info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[] { string.Empty }), spsecureBinding.HostHeader);
						info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[] { string.Empty }), spsecureBinding.Port.ToString(CultureInfo.InvariantCulture));
						flag = true;
						break;
					}
				}
			}
			if (!(this is SPAdministrationWebApplication) && this.ApplicationPool != null)
			{
				info.SetParameter("IdentityType", this.ApplicationPool.CurrentIdentityType.ToString());
				info.SetParameter("ApplicationPoolId", this.ApplicationPool.Name);
				if (this.ApplicationPool.CurrentIdentityType == IdentityType.SpecificUser)
				{
					info.SetParameter("SPUserName", this.ApplicationPool.Username);
				}
			}
			foreach (SPUrlZone spurlZone in this.IisSettings.Keys)
			{
				if (spurlZone != SPUrlZone.Default)
				{
					SPIisSettings spiisSettings2 = this.IisSettings[spurlZone];
					if (spiisSettings2 != null)
					{
						info.SetParameter(string.Format(CultureInfo.InvariantCulture, "{0}Url", new object[] { spurlZone }), this.GetResponseUri(spurlZone).ToString());
						flag = false;
						foreach (SPServerBinding spserverBinding2 in spiisSettings2.ServerBindings)
						{
							if (!string.IsNullOrEmpty(spserverBinding2.HostHeader))
							{
								info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[] { spurlZone }), spserverBinding2.HostHeader);
								info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[] { spurlZone }), spserverBinding2.Port.ToString(CultureInfo.InvariantCulture));
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							foreach (SPSecureBinding spsecureBinding2 in spiisSettings2.SecureBindings)
							{
								if (!string.IsNullOrEmpty(spsecureBinding2.HostHeader))
								{
									info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[] { spurlZone }), spsecureBinding2.HostHeader);
									info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[] { spurlZone }), spsecureBinding2.Port.ToString(CultureInfo.InvariantCulture));
									flag = true;
									break;
								}
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06007108 RID: 28936 RVA: 0x0034694C File Offset: 0x00344B4C
		internal static void RestoreFeatures(SPFeatureCollection featcoll, SPRestoreInformation info, string filename)
		{
			FileStream fileStream = null;
			XmlReader xmlReader = null;
			FileInfo fileInfo = new FileInfo(filename);
			try
			{
				fileStream = fileInfo.OpenRead();
				xmlReader = XmlReader.Create(fileStream);
				while (xmlReader.Read())
				{
					if (xmlReader.IsStartElement("Feature"))
					{
						Guid guid = new Guid(xmlReader.GetAttribute("Id"));
						Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(xmlReader.GetAttribute("Version"));
						string attribute = xmlReader.GetAttribute("Properties");
						SPWebApplication.AddFeature(info, featcoll, guid, version, attribute, SPFeatureDefinitionScope.Farm);
					}
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x06007109 RID: 28937 RVA: 0x003469EC File Offset: 0x00344BEC
		private static void AddFeature(SPRestoreInformation info, SPFeatureCollection featcoll, Guid featid, Version version, string xmlProperties, SPFeatureDefinitionScope featdefScope)
		{
			SPFeaturePropertyCollection spfeaturePropertyCollection = null;
			if (!string.IsNullOrEmpty(xmlProperties))
			{
				spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
				spfeaturePropertyCollection.BuildPropertyCollectionFromXml(xmlProperties);
			}
			SPFeature spfeature = featcoll[featid];
			if (spfeature == null)
			{
				try
				{
					featcoll.AddInternal(featid, version, spfeaturePropertyCollection, false, true, featdefScope);
					return;
				}
				catch (Exception ex)
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
					info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					return;
				}
			}
			try
			{
				spfeature.Properties = spfeaturePropertyCollection;
				spfeature.CommitProperties();
			}
			catch (Exception ex2)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, ex2.Message);
				info.Log(DeploymentLogSeverity.Debug, ex2.StackTrace);
			}
		}

		// Token: 0x0600710A RID: 28938 RVA: 0x00346A98 File Offset: 0x00344C98
		internal static void BackupFeatures(SPFeatureCollection features, string filename)
		{
			FileStream fileStream = null;
			XmlTextWriter xmlTextWriter = null;
			FileInfo fileInfo = new FileInfo(filename);
			try
			{
				fileStream = fileInfo.Open(FileMode.Create, FileAccess.ReadWrite);
				xmlTextWriter = new XmlTextWriter(fileStream, Encoding.UTF8);
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.Indentation = 4;
				xmlTextWriter.WriteStartDocument();
				xmlTextWriter.WriteStartElement("Features");
				foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)features))
				{
					if (!(spfeature.Definition == null))
					{
						string text = spfeature.Definition.RootDirectory;
						int num = text.LastIndexOf("\\") + 1;
						if (num >= 0)
						{
							text = text.Substring(num);
						}
						xmlTextWriter.WriteStartElement("Feature");
						xmlTextWriter.WriteAttributeString("Id", spfeature.DefinitionId.ToString());
						xmlTextWriter.WriteAttributeString("Version", spfeature.Version.ToString(4));
						xmlTextWriter.WriteAttributeString("FeatureDefinitionName", text);
						xmlTextWriter.WriteAttributeString("Properties", SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(spfeature.Properties));
						xmlTextWriter.WriteEndElement();
					}
				}
			}
			finally
			{
				if (xmlTextWriter != null)
				{
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.WriteEndDocument();
					xmlTextWriter.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x0600710B RID: 28939 RVA: 0x00346C14 File Offset: 0x00344E14
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (this.OutboundMailServiceInstance != null)
			{
				info.SetParameter("OutboundMailServer", this.OutboundMailServiceInstance.Server.Name);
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
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x0600710C RID: 28940 RVA: 0x00346CB8 File Offset: 0x00344EB8
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x0600710D RID: 28941 RVA: 0x00346CD4 File Offset: 0x00344ED4
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			SPWebApplication.FlushCaches();
			this.AppDomains.Initialize(this);
			foreach (SPAppDomain spappDomain in this.AppDomains)
			{
				spappDomain.SetCollection(this.AppDomains);
			}
			this.m_SecurityPolicyRoles.Initialize(this);
			foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
			{
				sppolicyCollection.Initialize(this);
			}
			if (!SPWebApplication.IsSpo && this.m_LayoutsMappedPaths != null && this.m_VersionedLayoutsMappedPaths == null)
			{
				this.InitializeVersionedCustomDictionary();
				SPWebApplication.SPVersionedPagePaths spversionedPagePaths = null;
				foreach (KeyValuePair<SPWebApplication.SPCustomPage, string> keyValuePair in this.m_LayoutsMappedPaths)
				{
					spversionedPagePaths = null;
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						if (!this.m_VersionedLayoutsMappedPaths.ContainsKey(keyValuePair.Key))
						{
							spversionedPagePaths = new SPWebApplication.SPVersionedPagePaths();
							spversionedPagePaths.SetPagePath(14, keyValuePair.Value);
							this.m_VersionedLayoutsMappedPaths.Add(keyValuePair.Key, spversionedPagePaths);
						}
						else if (this.m_VersionedLayoutsMappedPaths.TryGetValue(keyValuePair.Key, out spversionedPagePaths))
						{
							if (spversionedPagePaths == null)
							{
								spversionedPagePaths = new SPWebApplication.SPVersionedPagePaths();
								spversionedPagePaths.SetPagePath(14, keyValuePair.Value);
								this.m_VersionedLayoutsMappedPaths[keyValuePair.Key] = spversionedPagePaths;
							}
							else
							{
								spversionedPagePaths.SetPagePath(14, keyValuePair.Value);
							}
						}
					}
				}
				this.m_LayoutsMappedPaths = null;
				this.Update();
			}
			if (!string.IsNullOrWhiteSpace(this.m_appUserAclString))
			{
				this.m_appUserAcl = new SPAcl<SPAppUserRights>(this.m_appUserAclString);
			}
			SPConfigurationDatabase.s_ObjectsInNativeConfigurationCache[base.Id] = true;
		}

		// Token: 0x0600710E RID: 28942 RVA: 0x00346EE4 File Offset: 0x003450E4
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.Initializing)
			{
				SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject("SPServer");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewWebApplicationServerName", new object[0]);
					spbackupRestoreParameter.ForceInputLtr = true;
				}
				spbackupRestoreParameter = info.GetParameterObject("SPName");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewWebApplicationName", new object[0]);
				}
				spbackupRestoreParameter = info.GetParameterObject("WHostHeader");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.ForceInputLtr = true;
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewWebApplicationHostHeader", new object[0]);
				}
				spbackupRestoreParameter = info.GetParameterObject("WHostHeaderPort");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewWebApplicationHostHeaderPort", new object[0]);
				}
			}
			else
			{
				SPWebApplication spwebApplication = this.RestoreGetWebApplication(info);
				if (spwebApplication != null)
				{
					spwebApplication.RestoreSetStatusOffline();
				}
			}
			return true;
		}

		// Token: 0x0600710F RID: 28943 RVA: 0x00346FC8 File Offset: 0x003451C8
		private Uri ToUri(string value, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreConnectingWebApplication", new object[] { value }));
			return new Uri(value);
		}

		// Token: 0x06007110 RID: 28944 RVA: 0x00347008 File Offset: 0x00345208
		private SPWebApplication RestoreGetWebApplication(SPRestoreInformation info)
		{
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPServer");
			string value = parameterObject.Value;
			string inputValue = parameterObject.InputValue;
			string text = value;
			if (!string.IsNullOrEmpty(inputValue))
			{
				text = inputValue;
			}
			Uri uri = this.ToUri(text, info);
			SPWebApplication spwebApplication = null;
			try
			{
				spwebApplication = SPWebApplication.Lookup(uri);
			}
			catch (SqlException)
			{
				spwebApplication = SPWebApplication.Lookup(uri);
			}
			return spwebApplication;
		}

		// Token: 0x06007111 RID: 28945 RVA: 0x00347074 File Offset: 0x00345274
		public virtual bool OnRestore(object sender, SPRestoreInformation args)
		{
			bool flag = true;
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			SPBackupRestoreParameter spbackupRestoreParameter = args.GetParameterObject("SPServer");
			string value = spbackupRestoreParameter.Value;
			string inputValue = spbackupRestoreParameter.InputValue;
			string text = value;
			if (!string.IsNullOrEmpty(inputValue))
			{
				text = inputValue;
			}
			Uri uri = this.ToUri(text, args);
			SPWebApplication spwebApplication = this.RestoreGetWebApplication(args);
			if (spwebApplication == null)
			{
				Guid guid = base.Id;
				if (args.RestoreMethod == SPRestoreMethodType.New)
				{
					Guid id = base.Id;
					args.Rename();
					base.Id = id;
				}
				SPPersistedObject @object = base.Farm.GetObject(base.Id);
				if (@object != null)
				{
					guid = Guid.NewGuid();
					args.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Creating new Id - {0} for Web Application - {1} for uri - {2} with old Id - {3}", new object[]
					{
						guid.ToString(),
						this.Name,
						uri.ToString(),
						base.Id.ToString()
					}));
				}
				SPWebService spwebService = ((this is SPAdministrationWebApplication) ? SPWebService.AdministrationService : SPWebService.ContentService);
				IdentityType identityType = IdentityType.NetworkService;
				if (args.Parameters != null && args.Parameters.Contains("IdentityType"))
				{
					identityType = (IdentityType)Enum.Parse(typeof(IdentityType), args.GetParameter("IdentityType"));
				}
				string parameter = args.GetParameter("SPNewUserName");
				string parameter2 = args.GetParameter("SPNewPassword");
				SecureString secureString = (string.IsNullOrEmpty(parameter2) ? null : SPSecureString.FromString(parameter2));
				string text2 = string.Empty;
				spbackupRestoreParameter = args.GetParameterObject("WHostHeader");
				int num = uri.Port;
				if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
				{
					SPIisSettings spiisSettings = this.IisSettings[SPUrlZone.Default];
					if (spiisSettings != null)
					{
						if (spiisSettings.ServerBindings != null && spiisSettings.ServerBindings.Count > 0)
						{
							num = spiisSettings.ServerBindings[0].Port;
						}
						else if (spiisSettings.SecureBindings != null && spiisSettings.SecureBindings.Count > 0)
						{
							num = spiisSettings.SecureBindings[0].Port;
						}
					}
				}
				bool flag2 = false;
				if (spbackupRestoreParameter != null)
				{
					string text3 = spbackupRestoreParameter.Value;
					if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue) || args.RestoreMethod != SPRestoreMethodType.New)
					{
						flag2 = true;
						if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue))
						{
							text3 = spbackupRestoreParameter.InputValue;
						}
						int num2 = text3.IndexOf(":");
						if (num2 < 0)
						{
							num = 80;
							text2 = text3;
						}
						else
						{
							text2 = text3.Substring(0, num2);
						}
					}
				}
				spbackupRestoreParameter = args.GetParameterObject("WHostHeaderPort");
				if (spbackupRestoreParameter != null && flag2)
				{
					string text4 = spbackupRestoreParameter.Value;
					if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue))
					{
						text4 = spbackupRestoreParameter.InputValue;
					}
					if (!string.IsNullOrEmpty(text4))
					{
						num = int.Parse(text4, CultureInfo.InvariantCulture);
					}
					else
					{
						num = 80;
					}
				}
				string text5 = args.GetParameter("ApplicationPoolId");
				if (string.IsNullOrEmpty(text5))
				{
					text5 = this.Name;
				}
				if (!SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
				{
					throw new SPException(SPResource.GetString("RestoreWebServiceNotStarted", new object[0]));
				}
				SPIisSettings spiisSettings2 = this.IisSettings[SPUrlZone.Default];
				bool flag3 = false;
				if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
				{
					flag3 = this.UseSslOnRestore(spiisSettings2, text2, num);
				}
				else
				{
					flag3 = uri.Scheme.Equals("https");
				}
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewWebApplication", new object[0]));
				DirectoryInfo directoryInfo = null;
				if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
				{
					directoryInfo = spiisSettings2.Path;
				}
				SPFarm.Local.ConfigurationDatabase.InvalidateCache(base.Id);
				try
				{
					spwebApplication = SPWebApplication.CreateDefaultInstance(spwebService, guid, text5, identityType, parameter, secureString, this.Name, flag3, text2, num, spiisSettings2.AllowAnonymous, directoryInfo, uri, spiisSettings2.DisableKerberos, false, null, null, null, null, null, false);
				}
				catch (SPDeletedConcurrencyException)
				{
					guid = Guid.NewGuid();
					args.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Using new Id {0}.", new object[] { guid.ToString() }));
					spwebApplication = SPWebApplication.CreateDefaultInstance(spwebService, guid, text5, identityType, parameter, secureString, this.Name, flag3, text2, num, spiisSettings2.AllowAnonymous, directoryInfo, uri, spiisSettings2.DisableKerberos, false, null, null, null, null, null, false);
				}
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ProvisioningWebApplication", new object[0]));
				spwebApplication.UseClaimsAuthentication = this.UseClaimsAuthentication;
				SPIisSettings spiisSettings3 = spwebApplication.IisSettings[SPUrlZone.Default];
				spiisSettings3.AllowAnonymous = spiisSettings2.AllowAnonymous;
				spiisSettings3.UseBasicAuthentication = spiisSettings2.UseBasicAuthentication;
				spiisSettings3.DisableKerberos = spiisSettings2.DisableKerberos;
				spiisSettings3.UseWindowsIntegratedAuthentication = spiisSettings2.UseWindowsIntegratedAuthentication;
				spwebApplication.Status = SPObjectStatus.Offline;
				spwebApplication.Update();
				spwebApplication.Provision();
				spwebApplication = SPWebApplication.Lookup(uri);
			}
			else if (args.CanBeRenamed)
			{
				args.SetParameter("SPName", this.Name);
				spwebApplication.Name = args.NewName;
				spwebApplication.Update();
			}
			spwebApplication.RestoreSetStatusOffline();
			spwebApplication = SPWebApplication.Lookup(uri);
			args.SetParameter("WebApplicationId", spwebApplication.Id);
			foreach (object obj in args.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				if (spbackupRestoreObject.IBackupRestore is SPDatabase || spbackupRestoreObject.IBackupRestore is SPJobDefinition)
				{
					spbackupRestoreObject.Information.SetParameter("Url", uri.ToString());
				}
			}
			args.MergeSPPersistedObjectState(spwebApplication);
			foreach (SPPolicyCollection sppolicyCollection in this.m_SecurityPolicies.Values)
			{
				sppolicyCollection.DirtyPolicyCache();
				sppolicyCollection.UpdateDictionaries();
				sppolicyCollection.UpdatePolicyCache();
			}
			spwebApplication.Update();
			if (!string.IsNullOrEmpty(inputValue))
			{
				ArrayList arrayList = SPFarm.Local.Properties[SPWebApplication.s_UrlFixUpPropertyName] as ArrayList;
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					SPFarm.Local.Farm.Properties[SPWebApplication.s_UrlFixUpPropertyName] = arrayList;
				}
				arrayList.Add(string.Join("\t", new string[]
				{
					value,
					inputValue,
					Guid.NewGuid().ToString()
				}));
				SPFarm.Local.Farm.Update();
			}
			args.CurrentProgress = 50;
			if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
			{
				this.RestoreAlternateAccessMapping(uri, spwebApplication.AlternateUrls, args);
				this.MergeTheNonMergedFields(spwebApplication, this, args);
				spwebApplication.Update();
			}
			return flag;
		}

		// Token: 0x06007112 RID: 28946 RVA: 0x0034775C File Offset: 0x0034595C
		private void RestoreSetStatusOffline()
		{
			if (this.Status == SPObjectStatus.Offline)
			{
				return;
			}
			try
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
			}
			catch
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
			}
			Thread.Sleep(this.g_WaitOfflineStatus);
		}

		// Token: 0x06007113 RID: 28947 RVA: 0x003477B0 File Offset: 0x003459B0
		private void RestoreAlternateAccessMapping(Uri defaultZoneUri, SPAlternateUrlCollection liveCollection, SPRestoreInformation info)
		{
			SPAlternateUrlCollection spalternateUrlCollection = null;
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				spalternateUrlCollection = spbackupRestoreObject.IBackupRestore as SPAlternateUrlCollection;
				if (spalternateUrlCollection != null)
				{
					break;
				}
			}
			if (spalternateUrlCollection == null || spalternateUrlCollection.Count <= 1)
			{
				return;
			}
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoringAlternateUrls", new object[0]));
			foreach (object obj2 in Enum.GetValues(typeof(SPUrlZone)))
			{
				int num = (int)obj2;
				SPAlternateUrl redirectUrl = spalternateUrlCollection.GetRedirectUrl((SPUrlZone)num);
				if (redirectUrl != null)
				{
					liveCollection.SetRedirectUrl(new SPAlternateUrl(redirectUrl.Uri, redirectUrl.UrlZone));
				}
				SPAlternateUrl responseUrl = spalternateUrlCollection.GetResponseUrl((SPUrlZone)num, false);
				if (responseUrl != null && (responseUrl.UrlZone != SPUrlZone.Default || (!(defaultZoneUri == null) && !(responseUrl.Uri == defaultZoneUri))))
				{
					liveCollection.SetResponseUrl(new SPAlternateUrl(responseUrl.Uri, responseUrl.UrlZone));
				}
			}
			foreach (SPAlternateUrl spalternateUrl in spalternateUrlCollection)
			{
				if (spalternateUrl.UrlZone != SPUrlZone.Default || (!(defaultZoneUri == null) && !(spalternateUrl.Uri == defaultZoneUri)))
				{
					SPAlternateUrl spalternateUrl2 = null;
					try
					{
						spalternateUrl2 = new SPAlternateUrl(spalternateUrl.Uri, spalternateUrl.UrlZone);
					}
					catch (UriFormatException)
					{
						info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
						continue;
					}
					SPAlternateUrl spalternateUrl3 = liveCollection[spalternateUrl.Uri];
					if (spalternateUrl3 != null)
					{
						if (spalternateUrl3.UrlZone != spalternateUrl2.UrlZone)
						{
							info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CannotModifyOutgoingZoneUrl", new object[]
							{
								SPAlternateUrl.GetZoneName(spalternateUrl3.UrlZone),
								spalternateUrl3.IncomingUrl
							}));
							continue;
						}
						liveCollection.Delete(spalternateUrl3.Uri.ToString(), false, false);
					}
					if (liveCollection.GetResponseUrl(spalternateUrl2.UrlZone) == null)
					{
						liveCollection.SetResponseUrl(spalternateUrl2);
					}
					else
					{
						liveCollection.Add(spalternateUrl2, false, false);
					}
				}
			}
			liveCollection.Update();
		}

		// Token: 0x06007114 RID: 28948 RVA: 0x00347A78 File Offset: 0x00345C78
		private void MergeTheNonMergedFields(SPWebApplication liveObject, SPWebApplication oldObject, SPRestoreInformation info)
		{
			liveObject.m_SendLoginCredentialsByEmail = oldObject.m_SendLoginCredentialsByEmail;
			liveObject.m_DefaultTimeZone = oldObject.m_DefaultTimeZone;
			liveObject.m_FileNotFoundPage = oldObject.m_FileNotFoundPage;
			if (oldObject.m_LayoutsMappedPaths != null)
			{
				if (liveObject.m_LayoutsMappedPaths == null)
				{
					liveObject.InitializeCustomDictionary();
				}
				foreach (KeyValuePair<SPWebApplication.SPCustomPage, string> keyValuePair in oldObject.m_LayoutsMappedPaths)
				{
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						liveObject.UpdateMappedPage(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			if (oldObject.m_VersionedLayoutsMappedPaths != null)
			{
				if (liveObject.m_VersionedLayoutsMappedPaths == null)
				{
					liveObject.InitializeVersionedCustomDictionary();
				}
				foreach (KeyValuePair<SPWebApplication.SPCustomPage, SPWebApplication.SPVersionedPagePaths> keyValuePair2 in oldObject.m_VersionedLayoutsMappedPaths)
				{
					if (keyValuePair2.Value != null)
					{
						foreach (int num in keyValuePair2.Value.CompatibilityLevels)
						{
							if (keyValuePair2.Value.GetPagePath(num) != null)
							{
								liveObject.UpdateVersionedMappedPage(keyValuePair2.Key, num, keyValuePair2.Value.GetPagePath(num));
							}
						}
					}
				}
			}
			liveObject.m_OutboundMailCodePage = oldObject.OutboundMailCodePage;
			liveObject.m_OutboundMailSenderAddress = oldObject.m_OutboundMailSenderAddress;
			liveObject.m_OutboundMailReplyToAddress = oldObject.m_OutboundMailReplyToAddress;
			liveObject.m_IncomingEmailServerAddress = oldObject.m_IncomingEmailServerAddress;
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("OutboundMailServer");
			try
			{
				if (parameterObject != null && !string.IsNullOrEmpty(parameterObject.Value))
				{
					SPServer spserver = new SPServer(parameterObject.Value, false);
					spserver = SPFarm.Local.Servers.Ensure(spserver);
					SPOutboundMailServiceInstance spoutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, spserver);
					spoutboundMailServiceInstance.Update(true);
					liveObject.SetOutboundMailServiceInstance(spoutboundMailServiceInstance, true);
				}
			}
			catch (Exception ex)
			{
				string text = SPResource.GetString("RestoreWebApplicationCreatingOutboundMailServiceFailed", new object[] { parameterObject.Value }) + "\n\t" + ex.Message;
				info.Log(SPBackupRestoreLogSeverity.Error, text);
				info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			}
			liveObject.m_OfficialFileUrl = oldObject.m_OfficialFileUrl;
			liveObject.m_OfficialFileName = oldObject.m_OfficialFileName;
			if (info == null)
			{
				return;
			}
			bool flag = false;
			foreach (SPUrlZone spurlZone in oldObject.IisSettings.Keys)
			{
				SPIisSettings spiisSettings = oldObject.IisSettings[spurlZone];
				if (spiisSettings != null)
				{
					SPIisSettings spiisSettings2 = null;
					if (liveObject.IisSettings.ContainsKey(spurlZone))
					{
						spiisSettings2 = liveObject.IisSettings[spurlZone];
					}
					else
					{
						SPBackupRestoreParameter parameterObject2 = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "{0}Url", new object[] { spurlZone }));
						if (parameterObject2 == null)
						{
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreWebApplicationUrlZoneNotDefined", new object[] { SPAlternateUrl.GetZoneName(spurlZone) }));
							continue;
						}
						Uri uri = this.ToUri(parameterObject2.Value, info);
						string text2 = null;
						int num2 = uri.Port;
						if (spiisSettings.ServerBindings != null && spiisSettings.ServerBindings.Count > 0)
						{
							num2 = spiisSettings.ServerBindings[0].Port;
						}
						else if (spiisSettings.SecureBindings != null && spiisSettings.SecureBindings.Count > 0)
						{
							num2 = spiisSettings.SecureBindings[0].Port;
						}
						bool flag2 = false;
						SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[] { spurlZone }));
						if (spbackupRestoreParameter != null)
						{
							string text3 = spbackupRestoreParameter.Value;
							if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue) || info.RestoreMethod != SPRestoreMethodType.New)
							{
								flag2 = true;
								if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue))
								{
									text3 = spbackupRestoreParameter.InputValue;
								}
								int num3 = text3.IndexOf(":");
								if (num3 >= 0)
								{
									text2 = text3.Substring(0, num3);
								}
								else
								{
									text2 = text3;
								}
							}
						}
						spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[] { spurlZone }));
						if (spbackupRestoreParameter != null && flag2)
						{
							string text4 = spbackupRestoreParameter.Value;
							if (!string.IsNullOrEmpty(spbackupRestoreParameter.InputValue))
							{
								text4 = spbackupRestoreParameter.InputValue;
							}
							if (!string.IsNullOrEmpty(text4))
							{
								num2 = int.Parse(text4, CultureInfo.InvariantCulture);
							}
							else
							{
								num2 = 80;
							}
						}
						try
						{
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewWebApplication", new object[] { SPAlternateUrl.GetZoneName(spurlZone) }));
							bool flag3 = this.UseSslOnRestore(spiisSettings, text2, num2);
							spiisSettings2 = liveObject.CreateIisSettingsObject(spiisSettings.ServerComment, flag3, text2, num2, spiisSettings.AllowAnonymous, spiisSettings.DisableKerberos, spiisSettings.Path, liveObject.Farm);
							liveObject.IisSettings.Add(spurlZone, spiisSettings2);
							liveObject.AlternateUrls.SetResponseUrl(new SPAlternateUrl(uri, spurlZone));
							liveObject.AlternateUrls.Update();
							flag = true;
						}
						catch (Exception ex2)
						{
							string text5 = SPResource.GetString("RestoreWebApplicationCreatingUrlZoneFailed", new object[0]) + "\n\t" + ex2.Message;
							info.Log(SPBackupRestoreLogSeverity.Error, text5);
							info.Log(DeploymentLogSeverity.Debug, ex2.StackTrace);
						}
					}
					if (spiisSettings2 != null)
					{
						DirectoryInfo path = spiisSettings2.Path;
						spiisSettings2.SetStateXml(spiisSettings.GetStateXml().DocumentElement.ChildNodes, true, false);
						if (path != spiisSettings2.Path)
						{
							spiisSettings2.Path = path;
						}
						liveObject.Update();
						flag = true;
					}
				}
			}
			if (flag)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreWebApplicationUrlZoneProvisioning", new object[0]));
				liveObject.Update();
				liveObject.Provision();
			}
		}

		// Token: 0x06007115 RID: 28949 RVA: 0x003480E4 File Offset: 0x003462E4
		private bool UseSslOnRestore(SPIisSettings iisSettings, string hostHeader, int iisPort)
		{
			bool flag = false;
			bool flag2 = false;
			if (hostHeader == null)
			{
				hostHeader = string.Empty;
			}
			foreach (SPServerBinding spserverBinding in iisSettings.ServerBindings)
			{
				if (spserverBinding.Port == iisPort && string.Equals(spserverBinding.HostHeader, hostHeader, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					flag2 = true;
				}
			}
			if (!flag2)
			{
				foreach (SPSecureBinding spsecureBinding in iisSettings.SecureBindings)
				{
					if (spsecureBinding.Port == iisPort && string.Equals(spsecureBinding.HostHeader, hostHeader, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						flag2 = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007116 RID: 28950 RVA: 0x003481B8 File Offset: 0x003463B8
		private string GetUserNameForRestore(SPRestoreInformation info)
		{
			string parameter = info.GetParameter("SPUserName");
			string parameter2 = info.GetParameter("SPNewUserName");
			if (string.IsNullOrEmpty(parameter2))
			{
				return parameter;
			}
			if (parameter2 == null)
			{
				return string.Empty;
			}
			return parameter2;
		}

		// Token: 0x06007117 RID: 28951 RVA: 0x003481F4 File Offset: 0x003463F4
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null || info.Parameters == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			Guid guid = new Guid(info.GetParameter("WebApplicationId"));
			ULS.SendTraceTag(1731748215U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Refresh the object cache with the latest version of web application, id : {0}", new object[] { guid });
			SPWebApplication spwebApplication = (SPWebApplication)base.Farm.ConfigurationDatabase.GetObject(guid, false, false);
			if (spwebApplication != null)
			{
				string parameter = info.GetParameter("Features.xml");
				if (!string.IsNullOrEmpty(parameter))
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFeatures", new object[0]));
					Thread.Sleep(this.g_WaitOfflineStatus);
					try
					{
						using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
						{
							SPWebApplication.RestoreFeatures(spwebApplication.Features, info, Path.Combine(info.Location, parameter));
						}
					}
					catch
					{
						throw;
					}
				}
				if (spwebApplication.Status == SPObjectStatus.Offline)
				{
					spwebApplication.Status = SPObjectStatus.Online;
					spwebApplication.Update();
				}
				else
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Web application {0} does not have the expected offline status in post restore", new object[] { guid }));
				}
				if (SPFarm.Local.TimerService.Instances.Count > 1)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Creating SPWebApplicationProvisioningJobDefinition for {0}", new object[] { guid }));
					new SPWebApplicationProvisioningJobDefinition(spwebApplication)
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update();
				}
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Can not find web application {0} in post restore", new object[] { guid }));
			}
			return flag;
		}

		// Token: 0x17002079 RID: 8313
		// (get) Token: 0x06007118 RID: 28952 RVA: 0x003483D8 File Offset: 0x003465D8
		// (set) Token: 0x06007119 RID: 28953 RVA: 0x003483EA File Offset: 0x003465EA
		public bool CanSelectForBackup
		{
			get
			{
				return !(this is SPAdministrationWebApplication) && this.m_CanSelectForBackup;
			}
			set
			{
				this.m_CanSelectForBackup = value;
			}
		}

		// Token: 0x1700207A RID: 8314
		// (get) Token: 0x0600711A RID: 28954 RVA: 0x003483F3 File Offset: 0x003465F3
		// (set) Token: 0x0600711B RID: 28955 RVA: 0x00348405 File Offset: 0x00346605
		public bool CanSelectForRestore
		{
			get
			{
				return !(this is SPAdministrationWebApplication) && this.m_CanSelectForRestore;
			}
			set
			{
				this.m_CanSelectForRestore = value;
			}
		}

		// Token: 0x1700207B RID: 8315
		// (get) Token: 0x0600711C RID: 28956 RVA: 0x0034840E File Offset: 0x0034660E
		public bool CanRenameOnRestore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600711D RID: 28957 RVA: 0x00348414 File Offset: 0x00346614
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (parent.FindObject(base.Id) != null)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("WssWebApplicationDescription", new object[0]));
			if (this.AlternateUrls != null && this.AlternateUrls.Count > 1)
			{
				this.AlternateUrls.AddBackupObjects(spbackupRestoreObject);
			}
			foreach (SPContentDatabase spcontentDatabase in this.ContentDatabases)
			{
				IBackupRestore backupRestore = spcontentDatabase;
				if (backupRestore != null)
				{
					backupRestore.AddBackupObjects(spbackupRestoreObject);
				}
			}
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x0600711E RID: 28958 RVA: 0x003484DC File Offset: 0x003466DC
		public bool CurrentUserIgnoreThrottle()
		{
			if (this.LargeListThrottleSettings.IsInUnthrottledWindowNow())
			{
				return true;
			}
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
			{
				return false;
			}
			if (SPFarm.CurrentUserIsBoxAdministrator())
			{
				return true;
			}
			SecurityIdentifier securityIdentifier = null;
			if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
			{
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					securityIdentifier = current.User;
					goto IL_0128;
				}
			}
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			if (claimsIdentity != null && claimsIdentity.IsAuthenticated)
			{
				Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider);
				if (singleClaim == null)
				{
					ULS.SendTraceTag(1735288633U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "CurrentUserIgnoreThrottle(): Observed an authenticated IClaimsIdentity for '{0}' without an IdentityProvider claim.", new object[] { claimsIdentity.Name });
					return false;
				}
				if (SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows))
				{
					try
					{
						Claim singleClaim2 = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.UserLogonName);
						NTAccount ntaccount = new NTAccount(singleClaim2.Value);
						securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1718051120U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplication.CurrentUserIgnoreThrottle() encountered claims-related error: {0}", new object[] { ex.Message });
					}
				}
			}
			IL_0128:
			if (base.Farm.AdminAppPoolSid != null && securityIdentifier == base.Farm.AdminAppPoolSid)
			{
				ULS.SendTraceTag(1700947257U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user can ignore throttle.");
				return true;
			}
			return false;
		}

		// Token: 0x0600711F RID: 28959 RVA: 0x0034866C File Offset: 0x0034686C
		internal static SPContentDatabase AddContentDatabaseFromScratch(SPWebApplication application, string strDatabaseServer, string strDatabase)
		{
			int num = 2000;
			int num2 = 5000;
			bool flag = false;
			int num3 = 128;
			return SPWebApplication.AddContentDatabase(application, strDatabaseServer, strDatabase, null, null, num, num2, flag, num3);
		}

		// Token: 0x06007120 RID: 28960 RVA: 0x0034869C File Offset: 0x0034689C
		internal static SPContentDatabase AddContentDatabase(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, int cSiteWarning, int cSiteLimit, bool bAssignDatabaseId, int iAddFlags)
		{
			return SPWebApplication.AddContentDatabase(application, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, null, cSiteWarning, cSiteLimit, bAssignDatabaseId, iAddFlags);
		}

		// Token: 0x06007121 RID: 28961 RVA: 0x003486C0 File Offset: 0x003468C0
		internal static SPContentDatabase AddContentDatabase(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, string strDatabaseFailOverServer, int cSiteWarning, int cSiteLimit, bool bAssignDatabaseId, int iAddFlags)
		{
			SPContentDatabase spcontentDatabase = null;
			Guid guid = Guid.Empty;
			bool flag = (iAddFlags & 1) != 0;
			if (application.UseLatestDatabaseSchema)
			{
				iAddFlags |= 128;
			}
			iAddFlags |= 2;
			try
			{
				guid = SPLock.AcquireObjectLock(application, flag, 120);
				application = (SPWebApplication)SPFarm.Local.GetObject(application.Id);
				Guid guid2 = (bAssignDatabaseId ? Guid.NewGuid() : Guid.Empty);
				spcontentDatabase = application.ContentDatabases.Add(guid2, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, strDatabaseFailOverServer, cSiteWarning, cSiteLimit, 0, !bAssignDatabaseId, guid, iAddFlags);
			}
			finally
			{
				SPLock.ReleaseObjectLock(guid);
			}
			return spcontentDatabase;
		}

		// Token: 0x06007122 RID: 28962 RVA: 0x00348768 File Offset: 0x00346968
		internal static SPContentDatabase RegisterContentDatabaseObject(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, string strDatabaseFailoverServer, int cSiteWarning, int cSiteLimit, Guid gDatabaseId, bool bSqlAzure, int iAddFlags)
		{
			SPContentDatabase spcontentDatabase = null;
			Guid guid = Guid.Empty;
			bool flag = (iAddFlags & 1) != 0;
			bool flag2 = (iAddFlags & 1024) != 0;
			try
			{
				guid = SPLock.AcquireObjectLock(application, flag, 120);
				application = (SPWebApplication)SPFarm.Local.GetObject(application.Id);
				spcontentDatabase = application.ContentDatabases.AddDatabaseObjectOnly(gDatabaseId, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, strDatabaseFailoverServer, cSiteWarning, cSiteLimit, bSqlAzure, 0, guid, flag2);
			}
			finally
			{
				SPLock.ReleaseObjectLock(guid);
			}
			return spcontentDatabase;
		}

		// Token: 0x06007123 RID: 28963 RVA: 0x003487F0 File Offset: 0x003469F0
		public void EnsureDefaultJobs()
		{
			if (!this.IsAdministrationWebApplication)
			{
				SPTimerService.EnsureDefaultWebApplicationJobs(this);
			}
		}

		// Token: 0x06007124 RID: 28964 RVA: 0x00348800 File Offset: 0x00346A00
		private static void DoStaticWebApplicationConfiguration(SPWebApplication app, SPWebService service)
		{
			bool value = service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth");
			if (app is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(4801365U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping static configuration for central admin.");
				return;
			}
			if (!value)
			{
				ULS.SendTraceTag(4801366U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping static configuration since it wasn't asked for.");
				return;
			}
			SPIisSettings spiisSettings = SPWebApplication.CreateInternetZoneIisSettings(app, service);
			List<SPAuthenticationProvider> internetZoneAuthProviders = SPWebApplication.GetInternetZoneAuthProviders(app, service);
			if (spiisSettings != null)
			{
				app.IisSettings.Add(SPUrlZone.Internet, spiisSettings);
			}
			List<SPAuthenticationProvider> defaultZoneAuthProviders = SPWebApplication.GetDefaultZoneAuthProviders(app, service);
			if (defaultZoneAuthProviders != null)
			{
				string value2 = service.Farm.InitializationSettings.GetValue<string>("FBASignInRedirectUrl");
				Uri uri = null;
				if (!Uri.TryCreate(value2, UriKind.RelativeOrAbsolute, out uri))
				{
					string @string = SPResource.GetString("FBARedirectUrlNotValid", new object[] { value2 });
					ULS.SendTraceTag(4801367U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, @string);
					throw new SPException(@string);
				}
				ULS.SendTraceTag(4801368U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling claims auth on web app.");
				app.UseClaimsAuthentication = true;
				SPIisSettings spiisSettings2 = app.IisSettings[SPUrlZone.Default];
				if (spiisSettings2 != null)
				{
					spiisSettings2.ClaimsAuthenticationRedirectionUrl = uri;
					spiisSettings2.ReplaceClaimsAuthenticationProviders(defaultZoneAuthProviders);
				}
			}
			if (internetZoneAuthProviders != null)
			{
				spiisSettings = app.IisSettings[SPUrlZone.Internet];
				if (spiisSettings != null)
				{
					ULS.SendTraceTag(4801369U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating internet zone auth providers.");
					spiisSettings.ReplaceClaimsAuthenticationProviders(internetZoneAuthProviders);
				}
			}
		}

		// Token: 0x06007125 RID: 28965 RVA: 0x00348958 File Offset: 0x00346B58
		private static SPIisSettings CreateInternetZoneIisSettings(SPWebApplication app, SPWebService service)
		{
			SPIisSettings spiisSettings = null;
			bool value = service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth");
			bool value2 = service.Farm.InitializationSettings.GetValue<bool>("ConfigureIisInternetSettings");
			if (!value)
			{
				ULS.SendTraceTag(4801370U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Skipping internet zone/claims configuration since static web app auth configuration is not enabled." });
			}
			else if (app is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(4801371U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping internet zone/claims configuration on admin web app.");
			}
			else if (value2)
			{
				ULS.SendTraceTag(4801372U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring static internet zone/claims configuration.");
				SPIisSettings spiisSettings2 = app.IisSettings[SPUrlZone.Default];
				spiisSettings = new SPIisSettings(spiisSettings2.ServerComment, true, true, new SPServerBinding(":80:"), null, spiisSettings2.Path);
				spiisSettings.PreferredInstanceId = spiisSettings2.PreferredInstanceId;
			}
			return spiisSettings;
		}

		// Token: 0x06007126 RID: 28966 RVA: 0x00348A34 File Offset: 0x00346C34
		private static List<SPAuthenticationProvider> GetDefaultZoneAuthProviders(SPWebApplication app, SPWebService service)
		{
			if (!service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth"))
			{
				ULS.SendTraceTag(4801373U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Skipping default zone/claims configuration since static web app auth configuration is not enabled." });
				return null;
			}
			if (app is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(4801374U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping default zone/claims configuration on admin web app.");
				return null;
			}
			List<SPAuthenticationProvider> list = new List<SPAuthenticationProvider>();
			bool value = service.Farm.InitializationSettings.GetValue<bool>("ConfigureWindowsAuthProvider");
			if (value)
			{
				ULS.SendTraceTag(4801375U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring windows auth.");
				bool value2 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthAllowAnonymous");
				bool value3 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthDisableKerberos");
				bool value4 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthUseWindowsIntegratedAuthentication");
				bool value5 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthUseBasicAuthentication");
				ULS.SendTraceTag(4801376U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Windows auth settings - allowAnonymous: {0}, disableKerberos: {1}, useWindowsIntegratedAuthentication {2}, useBasicAuthentication: {3}.", new object[] { value2, value3, value4, value5 });
				list.Add(new SPWindowsAuthenticationProvider
				{
					AllowAnonymous = value2,
					DisableKerberos = value3,
					UseBasicAuthentication = value5,
					UseWindowsIntegratedAuthentication = value4
				});
			}
			bool value6 = service.Farm.InitializationSettings.GetValue<bool>("ConfigureFBAClaimProvider");
			if (value6)
			{
				ULS.SendTraceTag(4801377U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring claims FBA.");
				string value7 = service.Farm.InitializationSettings.GetValue<string>("FBAClaimProviderName");
				string value8 = service.Farm.InitializationSettings.GetValue<string>("FBAMembershipProviderName");
				string value9 = service.Farm.InitializationSettings.GetValue<string>("FBARoleProviderName");
				ULS.SendTraceTag(4801378U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Claims FBA settings - claimProviderName: {0}, membershipProviderName: {1}, roleProviderName: {2}.", new object[] { value7, value8, value9 });
				list.Add(new SPFormsAuthenticationProvider(value8, value9)
				{
					ClaimProviderName = value7
				});
			}
			return list;
		}

		// Token: 0x06007127 RID: 28967 RVA: 0x00348C80 File Offset: 0x00346E80
		private static List<SPAuthenticationProvider> GetInternetZoneAuthProviders(SPWebApplication app, SPWebService service)
		{
			if (!service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth"))
			{
				ULS.SendTraceTag(4801379U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Skipping internet zone/claims configuration since static web app auth configuration is not enabled." });
			}
			else if (app is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(4801408U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping internet zone/claims configuration on admin web app.");
				return null;
			}
			return new List<SPAuthenticationProvider>();
		}

		// Token: 0x06007128 RID: 28968 RVA: 0x00348CF3 File Offset: 0x00346EF3
		internal bool ShouldSelfServiceCreateIndividualSite(SPWeb web)
		{
			return this.SelfServiceCreateIndividualSite || web.Site.SiteSubscription != null;
		}

		// Token: 0x06007129 RID: 28969 RVA: 0x00348D10 File Offset: 0x00346F10
		public void RefreshDMS()
		{
			SPWebDMSRefreshJobDefinition spwebDMSRefreshJobDefinition = this.JobDefinitions.GetValue(typeof(SPWebDMSRefreshJobDefinition), "job-webdms-refresh") as SPWebDMSRefreshJobDefinition;
			if (spwebDMSRefreshJobDefinition == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SPwebDMSRefresh.");
				spwebDMSRefreshJobDefinition = new SPWebDMSRefreshJobDefinition(this);
				spwebDMSRefreshJobDefinition.RunNow();
			}
		}

		// Token: 0x0600712A RID: 28970 RVA: 0x00348D68 File Offset: 0x00346F68
		public void ClearSPSiteCache()
		{
			SPSiteCacheClearJobDefinition spsiteCacheClearJobDefinition = this.JobDefinitions.GetValue(typeof(SPSiteCacheClearJobDefinition), "job-sitelookup-clear") as SPSiteCacheClearJobDefinition;
			if (spsiteCacheClearJobDefinition == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SPSiteCacheClearJob.");
				spsiteCacheClearJobDefinition = new SPSiteCacheClearJobDefinition(this);
				spsiteCacheClearJobDefinition.RunNow();
			}
		}

		// Token: 0x040040AD RID: 16557
		internal const string CreateWebApplicationTaskId = "WSSCreateWebApplication";

		// Token: 0x040040AE RID: 16558
		internal const string SharePointDesignerFWLink = "https://go.microsoft.com/fwlink/?LinkId=328584";

		// Token: 0x040040AF RID: 16559
		internal const string SetSPApplicationCredentialKeyCmdlet = "Set-SPApplicationCredentialKey";

		// Token: 0x040040B0 RID: 16560
		internal const string GridZoneSMTPCertificateThumbprintPropertyName = "GridZoneSMTPCertificateThumbprint";

		// Token: 0x040040B1 RID: 16561
		internal const string GridZoneSMTPOverrideEnvelopeSenderPropertyName = "GridZoneSMTPOverrideEnvelopeSender";

		// Token: 0x040040B2 RID: 16562
		internal const string ExchangeAutodiscoverDomainPropertyName = "ExchangeAutodiscoverDomain";

		// Token: 0x040040B3 RID: 16563
		private const string AllowPoundPercentFarmInitSettingName = "AllowSpecialCharactersInFileFolderNames";

		// Token: 0x040040B4 RID: 16564
		private const string TAG_BlockedFileType = "blockedFileType";

		// Token: 0x040040B5 RID: 16565
		internal const string VERSION_FOLDER_STRING = "16";

		// Token: 0x040040B6 RID: 16566
		internal const string PREVIOUS_VERSION_FOLDER_STRING = "14";

		// Token: 0x040040B7 RID: 16567
		internal const string LAYOUTS_PATH = "template\\layouts";

		// Token: 0x040040B8 RID: 16568
		private const string WPRESOURCES_PATH = "wpresources";

		// Token: 0x040040B9 RID: 16569
		private const string APPBROWSERS_PATH = "App_Browsers";

		// Token: 0x040040BA RID: 16570
		internal const string RESOURCES_PATH = "App_GlobalResources";

		// Token: 0x040040BB RID: 16571
		internal const string RESOURCES_CONFIG_PATH = "resources";

		// Token: 0x040040BC RID: 16572
		private const string BIN_PATH = "bin";

		// Token: 0x040040BD RID: 16573
		private const string BROWSERS_CONFIG_PATH = "browsers";

		// Token: 0x040040BE RID: 16574
		internal const string APPBIN_PATH = "_app_bin";

		// Token: 0x040040BF RID: 16575
		private const string USER_BIN_SVC_URL = "_vti_bin";

		// Token: 0x040040C0 RID: 16576
		private const string USER_WPRESOURCES_URL = "_wpresources";

		// Token: 0x040040C1 RID: 16577
		internal const string GLOBALASAX_FILENAME = "\\global.asax";

		// Token: 0x040040C2 RID: 16578
		internal const string UserToken = "[%userid%]";

		// Token: 0x040040C3 RID: 16579
		internal const string SSCPageRelativeUrl = "/_layouts/15/SelfServiceCreate.aspx";

		// Token: 0x040040C4 RID: 16580
		internal const string SCSignupPageRelativeUrl = "/_layouts/15/scsignup.aspx";

		// Token: 0x040040C5 RID: 16581
		internal const string StartProjectWebTemplate = "STS#0";

		// Token: 0x040040C6 RID: 16582
		internal const string Property_Office365PortalUrl = "Office365PortalUrl";

		// Token: 0x040040C7 RID: 16583
		private const string m_BackupHostHeader = "WHostHeader{0}";

		// Token: 0x040040C8 RID: 16584
		private const string m_BackupHostHeaderPort = "WHostHeader{0}Port";

		// Token: 0x040040C9 RID: 16585
		internal static readonly Guid SpoMarkerFeatureId = new Guid("69FEDCE4-714A-4ed7-A79D-F1437E2111F7");

		// Token: 0x040040CA RID: 16586
		internal static readonly Regex OutboundMailCertificateThumbprintValidator = new Regex("^[0-9A-F]{40}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x040040CB RID: 16587
		[Persisted]
		private int s_PingProcessDelay = 90000;

		// Token: 0x040040CC RID: 16588
		[Persisted]
		private string s_PingTimeAvailable = "";

		// Token: 0x040040CD RID: 16589
		[Persisted]
		private string s_PingWarmupPage;

		// Token: 0x040040CE RID: 16590
		[Persisted]
		private bool m_RequireContactForSelfServiceSiteCreation;

		// Token: 0x040040CF RID: 16591
		[Persisted]
		private int m_StorageMetricsProcessingDuration = 30;

		// Token: 0x040040D0 RID: 16592
		[Persisted]
		private bool m_EventHandlersEnabled;

		// Token: 0x040040D1 RID: 16593
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_SendLoginCredentialsByEmail = true;

		// Token: 0x040040D2 RID: 16594
		[Persisted]
		private SPBasePermissions m_RightsMask = SPBasePermissions.FullMask;

		// Token: 0x040040D3 RID: 16595
		[Persisted]
		private SPBasePermissions m_ApplicationPrincipalMaxRights = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs;

		// Token: 0x040040D4 RID: 16596
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPContentDatabaseCollection m_ContentDatabases;

		// Token: 0x040040D5 RID: 16597
		[Persisted]
		private bool m_SelfServiceSiteCreationEnabled;

		// Token: 0x040040D6 RID: 16598
		[Persisted]
		private bool m_SelfServiceSiteCreationOnlineEnabled;

		// Token: 0x040040D7 RID: 16599
		[Persisted]
		private SiteCreationUserExperienceVersion m_SiteCreationUserExperienceVersion;

		// Token: 0x040040D8 RID: 16600
		[Persisted]
		private bool m_ShowNewGroupMenuItem;

		// Token: 0x040040D9 RID: 16601
		[Persisted]
		private bool m_ShowStartASiteMenuItem;

		// Token: 0x040040DA RID: 16602
		[Persisted]
		private string m_SelfServiceSiteCustomFormUrl;

		// Token: 0x040040DB RID: 16603
		[Persisted]
		private bool m_SelfServiceCreateIndividualSite;

		// Token: 0x040040DC RID: 16604
		[Persisted]
		private string m_SelfServiceCreationManagedPath;

		// Token: 0x040040DD RID: 16605
		[Persisted]
		private string m_SelfServiceCreationAlternateUrl;

		// Token: 0x040040DE RID: 16606
		[Persisted]
		private string m_SelfServiceCreationParentSiteUrl;

		// Token: 0x040040DF RID: 16607
		[Persisted]
		private string m_SelfServiceCreationQuotaTemplate;

		// Token: 0x040040E0 RID: 16608
		[Persisted]
		private SPFormDigestSettings m_FormDigestSettings;

		// Token: 0x040040E1 RID: 16609
		[Persisted]
		private SPHttpStrictTransportSecuritySettings m_HttpStrictTransportSecuritySettings;

		// Token: 0x040040E2 RID: 16610
		[Persisted]
		private bool m_PresenceEnabled = true;

		// Token: 0x040040E3 RID: 16611
		[Persisted]
		private bool m_AllowContributorsToEditScriptableParts;

		// Token: 0x040040E4 RID: 16612
		[Persisted]
		private bool m_allowCustomMarkupInCalculatedField;

		// Token: 0x040040E5 RID: 16613
		[Persisted]
		private bool m_customMarkupInCalculatedFieldDisabled = true;

		// Token: 0x040040E6 RID: 16614
		[Persisted]
		private bool m_AllowPartToPartCommunication = true;

		// Token: 0x040040E7 RID: 16615
		[Persisted]
		private bool m_AllowAccessToWebPartCatalog = true;

		// Token: 0x040040E8 RID: 16616
		[Persisted]
		private SPMimeTypeSet m_AllowedInlineDownloadedMimeTypes;

		// Token: 0x040040E9 RID: 16617
		[Persisted]
		private Dictionary<SPMimeMappingKey, string> m_MimeTypeDictionary;

		// Token: 0x040040EA RID: 16618
		[Persisted]
		private SPBrowserFileHandling m_BrowserFileHandling = SPBrowserFileHandling.Strict;

		// Token: 0x040040EB RID: 16619
		[Persisted]
		private Collection<string> m_BlockedFileExtensions;

		// Token: 0x040040EC RID: 16620
		private volatile SPFileExtensionsCollection m_InternalBlockedFileExtensions;

		// Token: 0x040040ED RID: 16621
		private object m_BlockedFileExtensionsLockObject = new object();

		// Token: 0x040040EE RID: 16622
		[Persisted]
		private Collection<string> m_DefaultBlockedViewAuditFileExtensions;

		// Token: 0x040040EF RID: 16623
		private volatile SPFileExtensionsCollection m_InternalBlockedViewAuditFileExtensions;

		// Token: 0x040040F0 RID: 16624
		private object m_BlockedViewAuditFileExtensionsLockObject = new object();

		// Token: 0x040040F1 RID: 16625
		[Persisted]
		private List<string> m_WebFileExtensions;

		// Token: 0x040040F2 RID: 16626
		private volatile SPFileExtensionsCollection m_InternalWebFileExtensions;

		// Token: 0x040040F3 RID: 16627
		private object m_WebFileExtensionLockObject = new object();

		// Token: 0x040040F4 RID: 16628
		[Persisted]
		private Collection<string> m_FileSavePostProcessExtensions;

		// Token: 0x040040F5 RID: 16629
		private volatile SPFileExtensionsCollection m_InternalFileSavePostProcessExtensions;

		// Token: 0x040040F6 RID: 16630
		private object m_FileSavePostProcessExtensionsLockObject = new object();

		// Token: 0x040040F7 RID: 16631
		[Persisted]
		private Collection<string> m_BlockedAspNetExtensions;

		// Token: 0x040040F8 RID: 16632
		private volatile SPFileExtensionsCollection m_InternalBlockedAspNetExtensions;

		// Token: 0x040040F9 RID: 16633
		private object m_BlockedAspNetExtensionsLockObject = new object();

		// Token: 0x040040FA RID: 16634
		[Persisted]
		private int m_DaysToShowNewIndicator = 2;

		// Token: 0x040040FB RID: 16635
		[Persisted]
		private int m_MaximumFileSize = 10240;

		// Token: 0x040040FC RID: 16636
		[Persisted]
		private int m_MaxAuditLogTrimmingRetention = SPConstants.DefaultMaxAuditLogTrimmingRetention;

		// Token: 0x040040FD RID: 16637
		[Persisted]
		private bool m_TrimAuditLogEnforced = true;

		// Token: 0x040040FE RID: 16638
		[Persisted]
		private bool m_ListViewAuditEnabled;

		// Token: 0x040040FF RID: 16639
		[Persisted]
		private SPWebApplication.SPMaxFileSizeDictionary m_MaxSizePerExtension;

		// Token: 0x04004100 RID: 16640
		[Persisted]
		private bool m_AllowPoundPercentInPath = true;

		// Token: 0x04004101 RID: 16641
		[Persisted]
		private bool m_UseLatestDatabaseSchema;

		// Token: 0x04004102 RID: 16642
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_ViewStateValidationKey;

		// Token: 0x04004103 RID: 16643
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_ViewStateDecryptionKey;

		// Token: 0x04004104 RID: 16644
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_DefaultTimeZone;

		// Token: 0x04004105 RID: 16645
		[Persisted]
		private int m_CascadeDeleteTimeoutMultiplier = 120;

		// Token: 0x04004106 RID: 16646
		[Persisted]
		private int m_CascadeDeleteMaximumItemLimit = 1000;

		// Token: 0x04004107 RID: 16647
		[Persisted]
		private SPDataRetrievalProvider m_DataRetrievalProvider;

		// Token: 0x04004108 RID: 16648
		private WebPartConfiguration m_WebPartConfiguration;

		// Token: 0x04004109 RID: 16649
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPOutboundMailServiceInstance m_OutboundMailServiceInstance;

		// Token: 0x0400410A RID: 16650
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_OutboundMailCodePage;

		// Token: 0x0400410B RID: 16651
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_OutboundMailPort;

		// Token: 0x0400410C RID: 16652
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_OutboundMailEnableSsl;

		// Token: 0x0400410D RID: 16653
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_OutboundMailEnableSslInitialized;

		// Token: 0x0400410E RID: 16654
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OutboundMailUserName;

		// Token: 0x0400410F RID: 16655
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private byte[] m_OutboundMailPassword;

		// Token: 0x04004110 RID: 16656
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OutboundMailCertificateThumbprint;

		// Token: 0x04004111 RID: 16657
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_OutboundMailOverrideEnvelopeSender;

		// Token: 0x04004112 RID: 16658
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_OutboundMailOverrideEnvelopeSenderInitialized;

		// Token: 0x04004113 RID: 16659
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OutboundMailSenderAddress;

		// Token: 0x04004114 RID: 16660
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OutboundMailReplyToAddress;

		// Token: 0x04004115 RID: 16661
		[Persisted]
		private bool m_SharingEmailUseSharePoint2016Templates;

		// Token: 0x04004116 RID: 16662
		[Persisted]
		private bool m_SharingEmailUseSharePoint2016TemplatesInitialized;

		// Token: 0x04004117 RID: 16663
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPOutboundMobileServiceAccount m_OutboundMmsServiceAccount;

		// Token: 0x04004118 RID: 16664
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPOutboundMobileServiceAccount m_OutboundSmsServiceAccount;

		// Token: 0x04004119 RID: 16665
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_IncomingEmailServerAddress;

		// Token: 0x0400411A RID: 16666
		[Persisted]
		private SPUrlZone m_ExternalUrlZone;

		// Token: 0x0400411B RID: 16667
		[Persisted]
		private bool m_ExternalUrlZoneInitialized;

		// Token: 0x0400411C RID: 16668
		[Persisted]
		private int m_ChangeLogRetentionPeriod = 120;

		// Token: 0x0400411D RID: 16669
		[Persisted]
		private bool m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;

		// Token: 0x0400411E RID: 16670
		[Persisted]
		private int m_EventLogRetentionPeriod = 14;

		// Token: 0x0400411F RID: 16671
		[Persisted]
		private bool m_ChangeLogExpirationEnabled;

		// Token: 0x04004120 RID: 16672
		[Persisted]
		private bool m_AlertsEnabled;

		// Token: 0x04004121 RID: 16673
		[Persisted]
		private bool m_AlertsLimited;

		// Token: 0x04004122 RID: 16674
		[Persisted]
		private int m_AlertsMaximum;

		// Token: 0x04004123 RID: 16675
		[Persisted]
		private int m_AlertsMaximumQuerySet;

		// Token: 0x04004124 RID: 16676
		[Persisted]
		private bool m_useExternalUrlZoneForAlerts = true;

		// Token: 0x04004125 RID: 16677
		[Persisted]
		private string m_DefaultQuotaTemplate;

		// Token: 0x04004126 RID: 16678
		[Persisted]
		private bool m_SendUnusedSiteCollectionNotifications;

		// Token: 0x04004127 RID: 16679
		[Persisted]
		private bool m_AutomaticallyDeleteUnusedSiteCollections;

		// Token: 0x04004128 RID: 16680
		[Persisted]
		private int m_UnusedSiteNotificationPeriod;

		// Token: 0x04004129 RID: 16681
		[Persisted]
		private int m_UnusedSiteNotificationsBeforeDeletion;

		// Token: 0x0400412A RID: 16682
		[Persisted]
		private bool m_InheritDataRetrievalSettings;

		// Token: 0x0400412B RID: 16683
		[Persisted]
		private bool m_RecycleBinEnabled = true;

		// Token: 0x0400412C RID: 16684
		[Persisted]
		private bool m_RecycleBinCleanupEnabled = true;

		// Token: 0x0400412D RID: 16685
		[Persisted]
		private int m_RecycleBinRetentionPeriod = 30;

		// Token: 0x0400412E RID: 16686
		[Persisted]
		private int m_SecondStageRecycleBinQuota = 50;

		// Token: 0x0400412F RID: 16687
		[Persisted]
		private bool m_ScopeConnectionsToSiteGroup;

		// Token: 0x04004130 RID: 16688
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OfficialFileUrl;

		// Token: 0x04004131 RID: 16689
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_OfficialFileName;

		// Token: 0x04004132 RID: 16690
		[Persisted]
		private Collection<SPOfficialFileHost> m_OfficialFileHosts;

		// Token: 0x04004133 RID: 16691
		[Persisted]
		private bool m_fDocTransformsEnabled;

		// Token: 0x04004134 RID: 16692
		[Persisted]
		private string m_DocTransformsSchedule = "every 1 minutes between 0 and 59";

		// Token: 0x04004135 RID: 16693
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Guid m_DocTransformsLoadBalancerServerId = Guid.Empty;

		// Token: 0x04004136 RID: 16694
		[Persisted]
		private SPPrefixCollection m_Prefixes;

		// Token: 0x04004137 RID: 16695
		[Persisted]
		internal Dictionary<int, int> m_UrlZoneFlags;

		// Token: 0x04004138 RID: 16696
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		internal Dictionary<int, SPPolicyCollection> m_SecurityPolicies;

		// Token: 0x04004139 RID: 16697
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		internal SPPolicyRoleCollection m_SecurityPolicyRoles;

		// Token: 0x0400413A RID: 16698
		internal bool m_bDisablePolicyLogging;

		// Token: 0x0400413B RID: 16699
		private bool m_bSecurityPolicyChanged;

		// Token: 0x0400413C RID: 16700
		[Persisted]
		private bool m_SyndicationEnabled = true;

		// Token: 0x0400413D RID: 16701
		[Persisted]
		private bool m_bUserDefinedWorkflowsEnabled = true;

		// Token: 0x0400413E RID: 16702
		[Persisted]
		private bool m_bEmailToNoPermissionWorkflowUsers = true;

		// Token: 0x0400413F RID: 16703
		[Persisted]
		private bool m_bExternalWorkflowUsersEnabled;

		// Token: 0x04004140 RID: 16704
		[Persisted]
		private bool m_bSharePointDesignerEnabled = true;

		// Token: 0x04004141 RID: 16705
		[Persisted]
		private bool m_bDetachFromTemplateEnabled = true;

		// Token: 0x04004142 RID: 16706
		[Persisted]
		private bool m_bMasterPageAndLayoutPageCustomizationEnabled = true;

		// Token: 0x04004143 RID: 16707
		[Persisted]
		private bool m_bURLStructureVisibilityEnabled = true;

		// Token: 0x04004144 RID: 16708
		[Persisted]
		private bool m_bSharepoint2010WorkflowsEnabled = true;

		// Token: 0x04004145 RID: 16709
		[Persisted]
		private string m_RequiredDesignerVersion = "15.0.0.0";

		// Token: 0x04004146 RID: 16710
		[Persisted]
		private string m_DesignerDownloadUrl = "https://go.microsoft.com/fwlink/?LinkId=328584";

		// Token: 0x04004147 RID: 16711
		[Persisted]
		private bool m_bCreateDeclarativeWorkflowEnabled = true;

		// Token: 0x04004148 RID: 16712
		[Persisted]
		private bool m_bSavePublishDeclarativeWorkflowEnabled = true;

		// Token: 0x04004149 RID: 16713
		[Persisted]
		private bool m_bSaveDeclarativeWorkflowAsTemplateEnabled = true;

		// Token: 0x0400414A RID: 16714
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Dictionary<SPUrlZone, SPIisSettings> m_IisSettings;

		// Token: 0x0400414B RID: 16715
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPApplicationPool m_ApplicationPool;

		// Token: 0x0400414C RID: 16716
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPAlternateUrlCollection m_AlternateUrlCollection;

		// Token: 0x0400414D RID: 16717
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPAppDomainCollection m_AppDomainCollection;

		// Token: 0x0400414E RID: 16718
		private SPJobDefinitionCollection m_JobDefinitions;

		// Token: 0x0400414F RID: 16719
		private string m_FormerAppPoolUsername;

		// Token: 0x04004150 RID: 16720
		private bool m_IsAppPoolPasswordSet;

		// Token: 0x04004151 RID: 16721
		[Persisted]
		private bool m_safeCheckSensitiveProperty = true;

		// Token: 0x04004152 RID: 16722
		private static SPVolatileCache<Guid, SPWebApplication> s_AlternateUrlCache;

		// Token: 0x04004153 RID: 16723
		private static bool? s_IsSpo = null;

		// Token: 0x04004154 RID: 16724
		[Persisted]
		private Collection<SPWebConfigModification> m_WebConfigModifications;

		// Token: 0x04004155 RID: 16725
		[Persisted]
		private bool m_ForceseekEnabled = true;

		// Token: 0x04004156 RID: 16726
		[Persisted]
		private bool m_CrossDomainPhotosEnabled;

		// Token: 0x04004157 RID: 16727
		[Persisted]
		private bool m_UserPhotoImportEnabled;

		// Token: 0x04004158 RID: 16728
		[Persisted]
		private bool m_UserPhotoOnlineImportEnabled;

		// Token: 0x04004159 RID: 16729
		[Persisted]
		private double m_UserPhotoExpiration = 72.0;

		// Token: 0x0400415A RID: 16730
		[Persisted]
		private double m_UserPhotoErrorExpiration = 6.0;

		// Token: 0x0400415B RID: 16731
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_FileNotFoundPage;

		// Token: 0x0400415C RID: 16732
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_isAdministrationWebApplication;

		// Token: 0x0400415D RID: 16733
		[Persisted]
		private SPPeoplePickerSettings m_PeoplePickerSettings;

		// Token: 0x0400415E RID: 16734
		[Persisted]
		private bool m_MetaWeblogEnabled = true;

		// Token: 0x0400415F RID: 16735
		[Persisted]
		private bool m_MetaWeblogAuthenticationEnabled;

		// Token: 0x04004160 RID: 16736
		[Persisted]
		private bool m_MasterPageReferenceEnabled = true;

		// Token: 0x04004161 RID: 16737
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Dictionary<SPWebApplication.SPCustomPage, string> m_LayoutsMappedPaths;

		// Token: 0x04004162 RID: 16738
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Dictionary<SPWebApplication.SPCustomPage, SPWebApplication.SPVersionedPagePaths> m_VersionedLayoutsMappedPaths;

		// Token: 0x04004163 RID: 16739
		private Dictionary<string, SPWebApplication.SPCustomPage> m_ReverseLookupMappedPaths;

		// Token: 0x04004164 RID: 16740
		private Dictionary<string, KeyValuePair<SPWebApplication.SPCustomPage, int>> m_VersionedReverseLookupMappedPaths;

		// Token: 0x04004165 RID: 16741
		[Persisted]
		private SPClientCallableSettings m_ClientCallableSettings;

		// Token: 0x04004166 RID: 16742
		[Persisted]
		private SPServiceApplicationProxyGroup m_ServiceApplicationProxyGroup;

		// Token: 0x04004167 RID: 16743
		private bool m_ServiceApplicationProxyGroupUpdated;

		// Token: 0x04004168 RID: 16744
		[Persisted]
		private bool m_ClaimsAuthenticationEnabled;

		// Token: 0x04004169 RID: 16745
		[Persisted]
		private List<string> m_EnabledClaimProviders;

		// Token: 0x0400416A RID: 16746
		[Persisted]
		private bool m_AllowSilverlightPrompt = true;

		// Token: 0x0400416B RID: 16747
		[Persisted]
		protected bool m_BrowserCEIPEnabled;

		// Token: 0x0400416C RID: 16748
		[Persisted]
		private bool m_AllowAnalyticsCookieForAnonymousUsers;

		// Token: 0x0400416D RID: 16749
		[Persisted]
		private bool m_AlwaysProcessDocuments;

		// Token: 0x0400416E RID: 16750
		[Persisted]
		private bool m_DisableCoauthoring;

		// Token: 0x0400416F RID: 16751
		[Persisted]
		private int m_MaxVersionsToReturnToClient = 500;

		// Token: 0x04004170 RID: 16752
		[Persisted]
		private bool m_RenderingFromMetainfoEnabled = true;

		// Token: 0x04004171 RID: 16753
		[Persisted]
		private bool m_CellStorageWebServiceEnabled = true;

		// Token: 0x04004172 RID: 16754
		[Persisted]
		private Dictionary<SPUrlZone, List<Uri>> m_siteDataServers;

		// Token: 0x04004173 RID: 16755
		[Persisted]
		private string m_WorkflowConfigurationSettings;

		// Token: 0x04004174 RID: 16756
		[Persisted]
		private bool m_AllowHighCharacterListFolderNames;

		// Token: 0x04004175 RID: 16757
		[Persisted]
		private bool m_AllowSelfServiceUpgrade = true;

		// Token: 0x04004176 RID: 16758
		[Persisted]
		private uint m_UpgradeReminderDelay = 30U;

		// Token: 0x04004177 RID: 16759
		[Persisted]
		private string m_UpgradeMaintenanceLink;

		// Token: 0x04004178 RID: 16760
		[Persisted]
		private string m_ReadOnlyMaintenanceLink;

		// Token: 0x04004179 RID: 16761
		[Persisted]
		private string m_CompatibilityRangeString = SPCompatibilityRange.DefaultCompatibilityRange.Serialize();

		// Token: 0x0400417A RID: 16762
		private SPCompatibilityRange m_CompatibilityRange;

		// Token: 0x0400417B RID: 16763
		[Persisted]
		private Guid m_userSettingsProviderIdentifier = Guid.Empty;

		// Token: 0x0400417C RID: 16764
		[Persisted]
		private int m_EvalSitesRetentionDays = 31;

		// Token: 0x0400417D RID: 16765
		[Persisted]
		private long m_evalSiteSelfCreationLimitMB = 20480L;

		// Token: 0x0400417E RID: 16766
		[Persisted]
		private SPUserResourceTrackingSettings m_rtsPerUser;

		// Token: 0x0400417F RID: 16767
		[Persisted]
		private SPUserResourceTrackingSettings2 m_rtsPerUser2;

		// Token: 0x04004180 RID: 16768
		[Persisted]
		private SPAppResourceTrackingSettings m_rtsPerApp;

		// Token: 0x04004181 RID: 16769
		[Persisted]
		private SPWorkflowResourceTrackingSettings m_rtsPerWF;

		// Token: 0x04004182 RID: 16770
		[Persisted]
		private SPAnonymousResourceTrackingSettings m_rtsPerAnonymous;

		// Token: 0x04004183 RID: 16771
		[Persisted]
		private SPSiteSubscriptionResourceTrackingSettings m_rtsPerSiteSubscription;

		// Token: 0x04004184 RID: 16772
		[Persisted]
		private SPSiteResourceTrackingSettings m_rtsPerSite;

		// Token: 0x04004185 RID: 16773
		[Persisted]
		private SPDatabaseResourceTrackingSettings m_rtsPerDatabase;

		// Token: 0x04004186 RID: 16774
		[Persisted]
		private SPServerResourceTrackingSettings m_rtsPerServer;

		// Token: 0x04004187 RID: 16775
		[Persisted]
		private int m_AMSIBodyScanMode;

		// Token: 0x04004188 RID: 16776
		[Persisted]
		private Dictionary<string, int> m_AMSIExcludedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04004189 RID: 16777
		[Persisted]
		private Dictionary<string, int> m_AMSITargetedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400418A RID: 16778
		[Persisted]
		private bool m_sendSiteUpgradeEmails = true;

		// Token: 0x0400418B RID: 16779
		[Persisted]
		private int m_customAppErrorLimit = 5000;

		// Token: 0x0400418C RID: 16780
		[Persisted]
		private string m_suiteBarBrandingElementHtml = "<div class=\"ms-core-brandingText\">SharePoint</div>";

		// Token: 0x0400418D RID: 16781
		[Persisted]
		private string m_suiteNavBrandingLogoNavigationUrl;

		// Token: 0x0400418E RID: 16782
		[Persisted]
		private string m_suiteNavBrandingLogoTitle;

		// Token: 0x0400418F RID: 16783
		[Persisted]
		private string m_suiteNavBrandingLogoUrl;

		// Token: 0x04004190 RID: 16784
		[Persisted]
		private string m_suiteNavBrandingText;

		// Token: 0x04004191 RID: 16785
		[Persisted]
		private int m_userDefinedWorkflowMaximumComplexity = 7000;

		// Token: 0x04004192 RID: 16786
		[Persisted]
		private bool m_blockMalformedXOMLWorkflows = true;

		// Token: 0x04004193 RID: 16787
		private static string PropertyBagPrefix = "WebApplicationProperty_";

		// Token: 0x04004194 RID: 16788
		[Persisted]
		private bool m_blockNewContentDatabaseWhenMounting;

		// Token: 0x04004195 RID: 16789
		[Persisted]
		private string m_appUserAclString;

		// Token: 0x04004196 RID: 16790
		private SPAcl<SPAppUserRights> m_appUserAcl;

		// Token: 0x04004197 RID: 16791
		[Persisted]
		private uint m_syncSiteProvisioningThrottle = 2U;

		// Token: 0x04004198 RID: 16792
		[Persisted]
		private uint m_syncSiteProvisioningWaitTime = 5U;

		// Token: 0x04004199 RID: 16793
		[Persisted]
		private uint m_syncSiteProvisioningDBThrottle;

		// Token: 0x0400419A RID: 16794
		[Persisted]
		private bool m_blockGrooveSyncClient;

		// Token: 0x0400419B RID: 16795
		private bool m_IsPrebaked;

		// Token: 0x0400419C RID: 16796
		[Persisted]
		private TimeSpan m_MaxPreAuthorizedAccessUrlTimeToLive = new TimeSpan(48, 0, 0);

		// Token: 0x0400419D RID: 16797
		[Persisted]
		private int m_MaxAutoShrinkTargetSizeMB = 102400;

		// Token: 0x0400419E RID: 16798
		[Persisted]
		private int m_MinAutoShrinkDBFreeSizeMB = 25600;

		// Token: 0x0400419F RID: 16799
		private bool m_IsUpdate = true;

		// Token: 0x040041A0 RID: 16800
		private Lazy<Dictionary<string, string>> m_SecurityWebPartDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x040041A1 RID: 16801
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x040041A2 RID: 16802
		private static string s_UrlFixUpPropertyName = "Microsoft.SharePoint.Administration.UrlFixupArray";

		// Token: 0x040041A3 RID: 16803
		private static readonly string[] s_OLEDB_Providers = new string[] { "DB2OLEDB", "IBMDADB2", "MSDAORA", "OraOLEDB.Oracle", "SQLOLEDB" };

		// Token: 0x040041A4 RID: 16804
		internal static readonly string WEB_CONFIG_PATH = "16\\config";

		// Token: 0x040041A5 RID: 16805
		internal static readonly string USER_LAYOUTS_PATH = "16\\template\\layouts";

		// Token: 0x040041A6 RID: 16806
		internal static readonly string TEMPLATE_XML_PATH = "16\\template\\xml";

		// Token: 0x040041A7 RID: 16807
		internal static readonly string TEMPLATE_SITETEMPLATES_PATH = "16\\template\\sitetemplates";

		// Token: 0x040041A8 RID: 16808
		internal static readonly string COMPMGR_PATH = "16\\CompMgr";

		// Token: 0x040041A9 RID: 16809
		internal static readonly string USER_LAYOUTS_PREVIOUS_PATH = "14\\template\\layouts";

		// Token: 0x040041AA RID: 16810
		internal static readonly string WEB_CONFIG_NAME = "\\web.config";

		// Token: 0x040041AB RID: 16811
		private static readonly string WEB_CONFIG_NAME_LAYOUTS = "\\layoutsweb.config";

		// Token: 0x040041AC RID: 16812
		private static readonly string WEB_CONFIG_NAME_WEBRESOURCES = "\\appwpresweb.config";

		// Token: 0x040041AD RID: 16813
		internal static readonly string LAYOUTS_SITEMAP_NAME = "layouts.sitemap";

		// Token: 0x040041AE RID: 16814
		private static Guid s_ContextWebApplicationId = Guid.Empty;

		// Token: 0x040041AF RID: 16815
		private static bool s_ContextWebApplicationInitialized = false;

		// Token: 0x040041B0 RID: 16816
		private bool m_CanSelectForBackup;

		// Token: 0x040041B1 RID: 16817
		private bool m_CanSelectForRestore;

		// Token: 0x040041B2 RID: 16818
		private int g_WaitOfflineStatus = 10000;

		// Token: 0x02000A66 RID: 2662
		private class SPMaxFileSizeDictionary : SPDictionary<string, int>
		{
			// Token: 0x0600714F RID: 29007 RVA: 0x00349151 File Offset: 0x00347351
			public SPMaxFileSizeDictionary()
				: base(StringComparer.OrdinalIgnoreCase)
			{
			}

			// Token: 0x06007150 RID: 29008 RVA: 0x0034915E File Offset: 0x0034735E
			public override void Validate(string key, int value)
			{
				base.Validate(key, value);
				if (value < 0)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("MaxFileSizePerExtension");
				}
			}
		}

		// Token: 0x02000A67 RID: 2663
		private class SPVersionedPagePaths : SPAutoSerializingObject
		{
			// Token: 0x06007151 RID: 29009 RVA: 0x00349177 File Offset: 0x00347377
			public SPVersionedPagePaths()
			{
				this.m_VersionedPagePaths = new Dictionary<int, string>();
			}

			// Token: 0x17002087 RID: 8327
			// (get) Token: 0x06007152 RID: 29010 RVA: 0x0034918A File Offset: 0x0034738A
			internal IEnumerable<int> CompatibilityLevels
			{
				get
				{
					return this.m_VersionedPagePaths.Keys;
				}
			}

			// Token: 0x06007153 RID: 29011 RVA: 0x00349198 File Offset: 0x00347398
			public string GetPagePath(int compatibilityLevel)
			{
				string text = null;
				if (this.m_VersionedPagePaths.ContainsKey(compatibilityLevel))
				{
					text = this.m_VersionedPagePaths[compatibilityLevel];
				}
				return text;
			}

			// Token: 0x06007154 RID: 29012 RVA: 0x003491C3 File Offset: 0x003473C3
			public void ClearPagePath(int compatibilityLevel)
			{
				if (this.m_VersionedPagePaths.ContainsKey(compatibilityLevel))
				{
					this.m_VersionedPagePaths.Remove(compatibilityLevel);
				}
			}

			// Token: 0x06007155 RID: 29013 RVA: 0x003491E0 File Offset: 0x003473E0
			public bool SetPagePath(int compatibilityLevel, string pagePath)
			{
				if (string.IsNullOrEmpty(pagePath))
				{
					throw new ArgumentNullException("pagePath");
				}
				if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
				{
					throw new ArgumentOutOfRangeException("compatibilityLevel");
				}
				bool flag;
				if (!Microsoft.SharePoint.Utilities.SPUtility.IsLayoutsUriPathValid(compatibilityLevel, pagePath))
				{
					flag = false;
				}
				else
				{
					this.m_VersionedPagePaths[compatibilityLevel] = pagePath;
					flag = true;
				}
				return flag;
			}

			// Token: 0x040041B9 RID: 16825
			[Persisted]
			private Dictionary<int, string> m_VersionedPagePaths;
		}

		// Token: 0x02000A68 RID: 2664
		public enum SPCustomPage
		{
			// Token: 0x040041BB RID: 16827
			None,
			// Token: 0x040041BC RID: 16828
			AccessDenied,
			// Token: 0x040041BD RID: 16829
			Confirmation,
			// Token: 0x040041BE RID: 16830
			Error,
			// Token: 0x040041BF RID: 16831
			Login,
			// Token: 0x040041C0 RID: 16832
			RequestAccess,
			// Token: 0x040041C1 RID: 16833
			Signout,
			// Token: 0x040041C2 RID: 16834
			WebDeleted
		}

		// Token: 0x02000A69 RID: 2665
		internal enum SPUrlZoneFlag
		{
			// Token: 0x040041C4 RID: 16836
			None,
			// Token: 0x040041C5 RID: 16837
			RequireDynamicCanary
		}

		// Token: 0x02000A6A RID: 2666
		public class SPMigrateUserParameters
		{
			// Token: 0x06007156 RID: 29014 RVA: 0x00349232 File Offset: 0x00347432
			public SPMigrateUserParameters()
			{
				this.m_Databases = new HashSet<SPContentDatabase>();
				this.m_OnlyMigratePolicyUsers = false;
			}

			// Token: 0x06007157 RID: 29015 RVA: 0x0034924C File Offset: 0x0034744C
			public SPMigrateUserParameters(bool onlyMigratePolicyUsers)
				: this()
			{
				this.m_Databases = new HashSet<SPContentDatabase>();
				this.m_OnlyMigratePolicyUsers = onlyMigratePolicyUsers;
			}

			// Token: 0x06007158 RID: 29016 RVA: 0x00349266 File Offset: 0x00347466
			public void AddDatabaseToMigrate(SPContentDatabase database)
			{
				if (null == database)
				{
					throw new ArgumentNullException("database");
				}
				if (this.m_OnlyMigratePolicyUsers)
				{
					throw new NotSupportedException();
				}
				this.m_Databases.Add(database);
			}

			// Token: 0x17002088 RID: 8328
			// (get) Token: 0x06007159 RID: 29017 RVA: 0x00349297 File Offset: 0x00347497
			public IEnumerable<SPContentDatabase> DatabasesToMigrate
			{
				get
				{
					return this.m_Databases;
				}
			}

			// Token: 0x17002089 RID: 8329
			// (get) Token: 0x0600715A RID: 29018 RVA: 0x0034929F File Offset: 0x0034749F
			public bool HasDatabaseToMigrate
			{
				get
				{
					return this.m_Databases.Count != 0;
				}
			}

			// Token: 0x1700208A RID: 8330
			// (get) Token: 0x0600715B RID: 29019 RVA: 0x003492B2 File Offset: 0x003474B2
			public bool OnlyMigratePolicyUsers
			{
				get
				{
					return this.m_OnlyMigratePolicyUsers;
				}
			}

			// Token: 0x040041C6 RID: 16838
			private HashSet<SPContentDatabase> m_Databases;

			// Token: 0x040041C7 RID: 16839
			private bool m_OnlyMigratePolicyUsers;
		}

		// Token: 0x02000A6B RID: 2667
		public static class SPMigrateUserCallbackConstants
		{
			// Token: 0x040041C8 RID: 16840
			public const string SkipUserMigrationReturnValue = "skipUser";
		}

		// Token: 0x02000A6C RID: 2668
		public interface IMigrateUserCallback
		{
			// Token: 0x0600715C RID: 29020
			string ConvertFromOldUser(string oldUser, SPWebApplication.AuthenticationMethod authType, bool isGroup);
		}

		// Token: 0x02000A6D RID: 2669
		public enum AuthenticationMethod
		{
			// Token: 0x040041CA RID: 16842
			Windows,
			// Token: 0x040041CB RID: 16843
			Forms,
			// Token: 0x040041CC RID: 16844
			Claims
		}
	}
}
