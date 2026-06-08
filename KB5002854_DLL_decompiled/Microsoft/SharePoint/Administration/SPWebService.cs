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

namespace Microsoft.SharePoint.Administration;

[Guid("45AD2BF2-4E3E-46A1-B477-126944C0ACEF")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebService : SPService, IBackupRestoreConfiguration, IBackupRestore
{
	private class SPFileAlternateStreamProviderDict : SPDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider>
	{
		public SPFileAlternateStreamProviderDict()
			: base((IEqualityComparer<SPAlternateStreamProviderKey>)new SPAlternateStreamProviderKey.SPAlternateStreamProviderKeyComparer())
		{
		}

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

	internal static class SPWellKnownAppPrincipals
	{
		internal const string ExchangeAppPrincipalId = "00000002-0000-0ff1-ce00-000000000000";

		internal const string ExchangeAppPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

		internal const string CrmClientId = "00000007-0000-0000-c000-000000000000";

		internal const string CrmPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

		internal const string O365PortalClientId = "00000006-0000-0ff1-ce00-000000000000";

		internal const string O365PortalPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Manage\" /></AppPermissionRequests>";

		internal const string WacClientId = "67e3df25-268a-4324-a550-0de1c7f97287";

		internal const string WacPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"Write\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

		internal const string DynamicsAXClientId = "00000015-0000-0000-c000-000000000000";

		internal const string DynamicsAXPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

		internal const string EopClientId = "00000007-0000-0ff1-ce00-000000000000";

		internal const string EopPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

		internal const string OneNoteClientId = "2d4d3d8e-2be3-4bef-9f87-7875a61c29de";

		internal const string OneNotePermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";

		internal const string YammerClientId = "00000005-0000-0ff1-ce00-000000000000";

		internal const string YammerPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /></AppPermissionRequests>";

		internal const string ComplianceCenterClientId = "80ccca67-54bd-44ab-8625-4b79c4dc7775";

		internal const string ComplianceCenterPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/taxonomy\" Right=\"Read\" /></AppPermissionRequests>";

		internal const string GraphAggregatorClientId = "00000003-0000-0000-c000-000000000000";

		internal const string LyncClientId = "00000004-0000-0ff1-ce00-000000000000";

		internal const string LyncPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

		internal const string PowerBIClientId = "00000009-0000-0000-c000-000000000000";

		internal const string PowerBIFairfaxClientId = "fc4979e5-0aa5-429f-b13a-5d1365be5566";

		internal const string PowerBIPermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>";

		internal const string OutlookClientId = "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21";
	}

	internal const string WebServiceMembershipUserKeyTypeConfigurationKey = "WebServiceMembershipUserKeyType";

	private const string s_SideBySideTokenCoreRegExp = "\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}";

	private const string s_SideBySideTokenRegExp = "^\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}$";

	private SPWebApplicationCollection m_Applications;

	private SPApplicationPoolCollection m_ApplicationPools;

	private static SPPersistedCustomWebTemplateCollection m_GalleryCustomTemplates;

	private SPWellKnownAppPrincipalCollection m_wellKnownAppPrincipals;

	private SPFileServiceKnownAppIdCollection m_fileServiceKnownAppIdCollection;

	internal static bool s_InvalidateNativeCacheOnNextRequest;

	internal static bool s_InvalidateSiteCachesOnNextRequest;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	internal int m_GalleryCustomTemplateRefCount;

	[Persisted]
	private bool m_CreateActiveDirectoryAccounts;

	[Persisted]
	private string m_ActiveDirectoryDomain;

	[Persisted]
	private string m_ActiveDirectoryOrganizationalUnit;

	[Persisted]
	private bool m_RemoteAdministratorAccessDenied = true;

	[Persisted]
	private SPContentDatabaseExtensionTypeCollection m_RegisteredDatabaseExtensionTypes;

	[Persisted]
	private bool m_ViewStateOnServer = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPDatabaseServiceInstance m_DefaultDatabaseInstance;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_DefaultDatabaseUsername;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_DefaultDatabasePassword;

	[Persisted]
	private SPAntivirusSettings m_AntivirusSettings;

	[Persisted]
	private SPHtmlTransformSettings m_HtmlTransformSettings;

	[Persisted]
	private bool m_CollectSPRequestAllocationCallStacks;

	[Persisted]
	private SPQuotaTemplateCollection m_QuotaTemplates;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Dictionary<string, SPDocumentParser> m_DocumentParsers;

	[Persisted]
	private SPFileAlternateStreamProviderDict m_AlternateStreamProviders;

	[Persisted]
	private ISPLabelProvider m_LabelProvider;

	[Persisted]
	private Collection<SPWebConfigModification> m_WebConfigModifications;

	[Persisted]
	private SPIrmSettings m_IrmSettings;

	[Persisted]
	private SPPrefixCollection m_HostHeaderPrefixes;

	[Persisted]
	private int m_maxFileFillers = 3;

	[Persisted]
	private int m_DraintoAbsTimeoutms = 60000;

	[Persisted]
	private int m_LargeFileChunkSize = 5209920;

	[Persisted]
	private int m_FileReadChunkSize = 64320;

	[Persisted]
	private int m_FileWriteChunkSize = 64320;

	[Persisted]
	private long m_FeatureCacheHighWaterMark = 10485760L;

	[Persisted]
	private long m_FeatureCacheLowWaterMark = 5242880L;

	[Persisted]
	private int m_FeatureCacheTrimInterval = 180000;

	[Persisted]
	private int m_MaxTemplateDocumentSize = 52428800;

	private int m_MaxMaxTemplateDocumentSize = 524288000;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_SiteRedirectionEnabled;

	[Persisted]
	private int m_WebUpgradeBatchSize = 500;

	[Persisted]
	private bool m_ShowUserNameOnAccessDenied = true;

	[Persisted]
	private int m_TokenTimeoutMinutes = 1440;

	[Persisted]
	private int m_DynamicClaimCacheTimeoutMinutes = 5;

	[Persisted]
	internal bool m_ScopeEveryoneToSiteCollectionOnly;

	[Persisted]
	private string m_DiscoPage = "spdisco.aspx";

	[Persisted]
	internal bool m_DFWPAutoRefreshEnabled = true;

	[Persisted]
	private int m_WorkflowCPUThrottle = 70;

	[Persisted]
	private int m_WorkflowTimerJobCPUThrottle = 70;

	[Persisted]
	private int m_WorkflowEventDeliveryBatchSize = 100;

	[Persisted]
	private int m_WorkflowEventDeliveryThrottle = 15;

	[Persisted]
	private int m_WorkflowTimeoutMinutes = 5;

	[Persisted]
	private int m_WorkItemEventDeliveryBatchSize = 100;

	[Persisted]
	private int m_WorkItemEventDeliveryThrottle;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPMembershipUserKeyType m_MembershipUserKeyType;

	[Persisted]
	private bool m_VhresultEnabled = true;

	[Persisted]
	private bool m_LockOrderEnabled;

	[Persisted]
	private bool m_RefCountTrackingEnabled = true;

	[Persisted]
	private bool m_RefCountCallStackTrackingEnabled;

	[Persisted]
	private bool m_RefCountTrackingAutoReleaseEnabled = true;

	[Persisted]
	private int m_RefCountTrackingMaxCallStacks = 32;

	[Persisted]
	private string m_AlternateContentEditorScript = "";

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Type m_SiteCreationProviderType;

	private SPSiteCreationProvider m_SiteCreationProviderInstance;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Type m_ExternalSiteMapProviderType;

	private SPSiteLookupProvider m_ExternalSiteMapProviderInstance;

	[Persisted]
	private SPRestrictedObjectModel m_RestrictedObjectModel;

	[Persisted]
	private SPClientRequestServiceSettings m_ClientRequestServiceSettings;

	[Persisted]
	private SPRemoteEventServiceSettings m_RemoteEventServiceSettings;

	[Persisted]
	private Dictionary<string, SPWcfServiceSettings> m_WcfServiceSettings;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_OnlineHelpEnabled = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPExternalApplicationSettings m_ExternalApplicationSettings;

	[Persisted]
	private bool m_declarativeWorkflowAutostartOnEmailEnabled;

	[Persisted]
	private bool m_CacheSiteLookup = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_BrowserSqmEnabled = true;

	[Persisted]
	private bool m_DisableCoauthoring;

	[Persisted]
	private int m_CoauthoringMaxAuthors = 99;

	[Persisted]
	private int m_CoauthoringVersionPeriod = 30;

	[Persisted]
	private bool m_allowAggregationCalendar = true;

	[Persisted]
	private TimeSpan m_SMTPTimeout = TimeSpan.FromSeconds(90.0);

	[Persisted]
	private bool m_ManageAxdScripts = true;

	[Persisted]
	private uint m_ResourceTag;

	[Persisted]
	private bool m_EnableAjaxBundling = true;

	[Persisted]
	private bool m_EnableCdn;

	[Persisted]
	private string m_cdnPrefix = string.Empty;

	[Persisted]
	private bool m_EnableSideBySide;

	[Persisted]
	private string m_SideBySideToken = string.Empty;

	[Persisted]
	private string m_AppCacheToken = string.Empty;

	[Persisted]
	private int m_ImagingDownloadSizeLimit = 57671680;

	[Persisted]
	private bool m_EnableHostHeaderSiteBasedSchemeSelection;

	[Persisted]
	private SPRequestRoutingMode m_RequestRoutingMode = SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl;

	[Persisted]
	private bool m_bSupportMultipleAppDomains;

	[Persisted]
	private bool m_fPeoplePickerSearchInMultipleForests;

	[Persisted]
	private string m_PeoplePickerSearchReplicatedMasterSIDPropertyName = "msexchmasteraccountsid";

	[Persisted]
	private SPPeoplePickerSearchActiveDirectoryDomain m_IncomingEmailAccountToModifyAD;

	[Persisted]
	private int m_MaxListsAccessedByApp;

	[Persisted]
	private int m_CorporateCuratedGalleryAppQueryInterval = 1800;

	[Persisted]
	private SPBackgroundFileSyncThrottlingSettings m_backgroundFileSyncSettings;

	[Persisted]
	private SPFileNotFoundErrorThrottlingSettings m_fileNotFoundErrorThrottlingSettings;

	[Persisted]
	private bool m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;

	[Persisted]
	private int m_DenyPermissionsMaskRefreshInMinutes = 1440;

	[Persisted]
	private int m_SiteSubscriptionCacheRefreshInMinutes = 60;

	[Persisted]
	private int m_PersonalSiteQuotaRefreshInMinutes = 1440;

	[Persisted]
	private bool m_UserAccountDirectoryPathIsImmutable;

	[Persisted]
	private HashSet<string> m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);

	[Persisted]
	private SPSiteMasterMode m_SiteMasterMode = SPSiteMasterMode.On;

	[Persisted]
	private uint m_SiteMasterValidationIntervalInHours = 24u;

	[Persisted]
	private bool m_DefaultActivateOnSiteMasterValue;

	[Persisted]
	private SPSiteMapDatabase m_SiteMapDatabase;

	[Persisted]
	private string m_O365CommunityUrl = "http://community.office365.com/{0}/default.aspx";

	[Persisted]
	private string m_OfficeSupportUrl = "http://office.microsoft.com/{0}/support";

	[Persisted]
	private string m_CommunitySearchUrl = "https://communitysearch-public.sharepoint.com";

	private bool m_IsPrebaked;

	internal SqlConnectionStringBuilder m_SiteMapDatabaseConnectionString;

	[Persisted]
	private uint m_MaxTenantStoreValueLength = 100000u;

	[Persisted]
	private uint m_MaxSiteSubscriptionSettingsValueLength = 5000u;

	[Persisted]
	private string m_DefaultAuditLogTrimmingCallout;

	[Persisted]
	private SPFileStoreSettings m_SPFileStoreSettings;

	[Persisted]
	private SPTimerServiceDatabase m_TimerServiceDatabase;

	[Persisted]
	private int m_TransmitBufferSize = 1048576;

	private static Guid s_cdnSxSConfigLoggingKillSwitch = new Guid("8184E8E0-D223-481A-84E7-88703A9550DF");

	internal SqlConnectionStringBuilder m_TimerServiceDatabaseConnectionString;

	private bool m_CanSelectForBackup = true;

	private bool m_CanSelectForRestore = true;

	private string[] DatabaseRoles => new string[1] { "SiteMap" };

	internal bool IsPrebaked
	{
		get
		{
			bool flag = base.Farm.InitializationSettings.GetValueOrDefault("Deployment_TargetEnvironment", string.Empty).Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase);
			m_IsPrebaked = base.Farm.InitializationSettings.GetValueOrDefault("IsPrebakedEnabled", defaultValue: false) && flag;
			return m_IsPrebaked;
		}
	}

	internal ISet<string> TemplatesEnabledForSiteMaster
	{
		get
		{
			if (m_TemplatesEnabledForSiteMaster == null)
			{
				m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
			}
			return m_TemplatesEnabledForSiteMaster;
		}
	}

	internal SPSiteMasterMode SiteMasterMode
	{
		get
		{
			return m_SiteMasterMode;
		}
		set
		{
			m_SiteMasterMode = value;
		}
	}

	internal uint SiteMasterValidationIntervalInHours
	{
		get
		{
			return m_SiteMasterValidationIntervalInHours;
		}
		set
		{
			m_SiteMasterValidationIntervalInHours = value;
			if (m_SiteMasterValidationIntervalInHours == 0)
			{
				m_SiteMasterValidationIntervalInHours = 1u;
			}
		}
	}

	internal bool DefaultActivateOnSiteMasterValue
	{
		get
		{
			return m_DefaultActivateOnSiteMasterValue;
		}
		set
		{
			m_DefaultActivateOnSiteMasterValue = value;
		}
	}

	internal uint MaxTenantStoreValueLength
	{
		get
		{
			return m_MaxTenantStoreValueLength;
		}
		set
		{
			m_MaxTenantStoreValueLength = value;
		}
	}

	internal uint MaxSiteSubscriptionSettingsValueLength
	{
		get
		{
			return m_MaxSiteSubscriptionSettingsValueLength;
		}
		set
		{
			m_MaxSiteSubscriptionSettingsValueLength = value;
		}
	}

	internal SPSiteMapDatabase SiteMapDatabase
	{
		get
		{
			CheckForContentWebService();
			return m_SiteMapDatabase;
		}
		set
		{
			CheckForContentWebService();
			m_SiteMapDatabase = value;
		}
	}

	internal SPDatabase InternalSiteMapProviderDatabase
	{
		get
		{
			if (!(SiteMapDatabase == null))
			{
				return SiteMapDatabase;
			}
			return base.ConfigurationDatabase;
		}
	}

	internal SPTimerServiceDatabase TimerServiceDatabase
	{
		get
		{
			CheckForContentWebService();
			return m_TimerServiceDatabase;
		}
		set
		{
			CheckForContentWebService();
			m_TimerServiceDatabase = value;
		}
	}

	internal SPComplianceSettings ComplianceSettings
	{
		get
		{
			EnsureComplianceSettings();
			return GetChild<SPComplianceSettings>();
		}
	}

	internal string DefaultAuditLogTrimmingCallout
	{
		get
		{
			if (!string.IsNullOrEmpty(m_DefaultAuditLogTrimmingCallout))
			{
				return m_DefaultAuditLogTrimmingCallout;
			}
			return base.Farm.InitializationSettings.GetValue<string>("AuditLogTrimmingReportCalloutAssemblyQualifedName");
		}
		set
		{
			m_DefaultAuditLogTrimmingCallout = value;
		}
	}

	public bool BrowserCEIPEnabled
	{
		get
		{
			CheckForContentWebService();
			return m_BrowserSqmEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			CheckForContentWebService();
			m_BrowserSqmEnabled = value;
		}
	}

	public SPDeveloperDashboardSettings DeveloperDashboardSettings
	{
		get
		{
			CheckForContentWebService();
			SPDeveloperDashboardSettings sPDeveloperDashboardSettings = GetChild<SPDeveloperDashboardSettings>();
			if (sPDeveloperDashboardSettings == null)
			{
				sPDeveloperDashboardSettings = new SPDeveloperDashboardSettings(this);
			}
			return sPDeveloperDashboardSettings;
		}
	}

	public SPSiteCreationProvider SiteCreationProvider
	{
		get
		{
			CheckForContentWebService();
			if (m_SiteCreationProviderInstance == null)
			{
				InitializeSiteCreationProvider();
			}
			return m_SiteCreationProviderInstance;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SiteCreationProviderType = value?.GetType();
			InitializeSiteCreationProvider();
		}
	}

	public bool CollectSPRequestAllocationCallStacks
	{
		get
		{
			return m_CollectSPRequestAllocationCallStacks;
		}
		set
		{
			CheckForContentWebService();
			m_CollectSPRequestAllocationCallStacks = value;
		}
	}

	public SPContentDatabaseExtensionTypeCollection RegisteredDatabaseExtensionTypes
	{
		get
		{
			if (m_RegisteredDatabaseExtensionTypes == null)
			{
				m_RegisteredDatabaseExtensionTypes = new SPContentDatabaseExtensionTypeCollection();
			}
			return m_RegisteredDatabaseExtensionTypes;
		}
	}

	public bool RemoteAdministratorAccessDenied
	{
		get
		{
			return m_RemoteAdministratorAccessDenied;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_RemoteAdministratorAccessDenied = value;
		}
	}

	public bool ViewStateOnServer
	{
		get
		{
			return m_ViewStateOnServer;
		}
		set
		{
			m_ViewStateOnServer = value;
		}
	}

	public string O365CommunityUrl
	{
		get
		{
			return m_O365CommunityUrl;
		}
		set
		{
			m_O365CommunityUrl = value;
		}
	}

	public string OfficeSupportUrl
	{
		get
		{
			return m_OfficeSupportUrl;
		}
		set
		{
			m_OfficeSupportUrl = value;
		}
	}

	public string CommunitySearchUrl
	{
		get
		{
			return m_CommunitySearchUrl;
		}
		set
		{
			m_CommunitySearchUrl = value;
		}
	}

	public SPSiteLookupProvider ExternalSiteMapProvider
	{
		get
		{
			CheckForContentWebService();
			if (m_ExternalSiteMapProviderInstance == null)
			{
				InitializeExternalSiteMapProvider();
			}
			return m_ExternalSiteMapProviderInstance;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ExternalSiteMapProviderType = value?.GetType();
			InitializeExternalSiteMapProvider();
		}
	}

	public bool CacheSiteLookup
	{
		get
		{
			CheckForContentWebService();
			return m_CacheSiteLookup;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_CacheSiteLookup = value;
		}
	}

	internal SPPersistedCustomWebTemplateCollection GalleryCustomTemplates
	{
		get
		{
			if (base.Id != ContentService.Id)
			{
				throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
			}
			SPPersistedCustomWebTemplateCollection sPPersistedCustomWebTemplateCollection = m_GalleryCustomTemplates;
			if (sPPersistedCustomWebTemplateCollection == null)
			{
				sPPersistedCustomWebTemplateCollection = (m_GalleryCustomTemplates = new SPPersistedCustomWebTemplateCollection(this));
			}
			return sPPersistedCustomWebTemplateCollection;
		}
	}

	public SPWellKnownAppPrincipalCollection WellKnownAppPrincipals
	{
		get
		{
			if (m_wellKnownAppPrincipals == null)
			{
				m_wellKnownAppPrincipals = new SPWellKnownAppPrincipalCollection(this);
			}
			return m_wellKnownAppPrincipals;
		}
	}

	internal SPFileServiceKnownAppIdCollection FileServiceKnownAppIdCollection
	{
		get
		{
			if (m_fileServiceKnownAppIdCollection == null)
			{
				m_fileServiceKnownAppIdCollection = new SPFileServiceKnownAppIdCollection(this);
			}
			return m_fileServiceKnownAppIdCollection;
		}
	}

	internal List<SPFileServiceKnownAppId> FileWopiKnownAppIds
	{
		get
		{
			List<SPFileServiceKnownAppId> list = new List<SPFileServiceKnownAppId>();
			foreach (SPFileServiceKnownAppId item in FileServiceKnownAppIdCollection)
			{
				string appScope = item.AppScope;
				if (appScope.Equals("wopi", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(appScope))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	internal List<SPFileServiceKnownAppId> FileStreamsKnownAppIds
	{
		get
		{
			List<SPFileServiceKnownAppId> list = new List<SPFileServiceKnownAppId>();
			foreach (SPFileServiceKnownAppId item in FileServiceKnownAppIdCollection)
			{
				string appScope = item.AppScope;
				if (appScope.Equals("fileStreams", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public SPApplicationPoolCollection ApplicationPools
	{
		get
		{
			SPApplicationPoolCollection sPApplicationPoolCollection = m_ApplicationPools;
			if (sPApplicationPoolCollection == null)
			{
				sPApplicationPoolCollection = (m_ApplicationPools = new SPApplicationPoolCollection(this));
			}
			return sPApplicationPoolCollection;
		}
	}

	public SPWebApplicationCollection WebApplications
	{
		get
		{
			SPWebApplicationCollection sPWebApplicationCollection = m_Applications;
			if (sPWebApplicationCollection == null)
			{
				sPWebApplicationCollection = (m_Applications = new SPWebApplicationCollection(this));
			}
			return sPWebApplicationCollection;
		}
	}

	public static SPWebService ContentService
	{
		get
		{
			try
			{
				if (SPFarm.Local == null)
				{
					return null;
				}
				return SPFarm.Local.Services.GetValue<SPWebService>();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667918901u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An error occured while initializing SPWebService.ContentService. {0}", ex.ToString());
				return null;
			}
		}
	}

	public static SPWebService AdministrationService
	{
		get
		{
			try
			{
				if (SPFarm.Local == null)
				{
					return null;
				}
				return SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667918902u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An error occured while initializing SPWebService.AdministrationService. {0}", ex.ToString());
				return null;
			}
		}
	}

	public SPExternalApplicationSettings ExternalApplicationSettings => m_ExternalApplicationSettings;

	public bool SiteRedirectionEnabled
	{
		get
		{
			return m_SiteRedirectionEnabled;
		}
		set
		{
			m_SiteRedirectionEnabled = value;
		}
	}

	public int WebUpgradeBatchSize
	{
		get
		{
			return m_WebUpgradeBatchSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_WebUpgradeBatchSize = value;
		}
	}

	public bool OnlineHelpEnabled
	{
		get
		{
			return m_OnlineHelpEnabled;
		}
		set
		{
			m_OnlineHelpEnabled = value;
		}
	}

	public bool CreateActiveDirectoryAccounts
	{
		get
		{
			SPWebService value = base.Farm.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
			if (value.Id == base.Id)
			{
				return false;
			}
			return m_CreateActiveDirectoryAccounts;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_CreateActiveDirectoryAccounts = value;
		}
	}

	public string ActiveDirectoryDomain
	{
		get
		{
			return m_ActiveDirectoryDomain;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ActiveDirectoryDomain = value;
		}
	}

	public string ActiveDirectoryOrganizationalUnit
	{
		get
		{
			return m_ActiveDirectoryOrganizationalUnit;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ActiveDirectoryOrganizationalUnit = value;
		}
	}

	public SPDatabaseServiceInstance DefaultDatabaseInstance
	{
		get
		{
			return m_DefaultDatabaseInstance;
		}
		set
		{
			m_DefaultDatabaseInstance = value;
		}
	}

	public string DefaultDatabaseUsername
	{
		get
		{
			return m_DefaultDatabaseUsername;
		}
		set
		{
			m_DefaultDatabaseUsername = value;
		}
	}

	public string DefaultDatabasePassword
	{
		get
		{
			return m_DefaultDatabasePassword;
		}
		set
		{
			m_DefaultDatabasePassword = value;
		}
	}

	public SPAntivirusSettings AntivirusSettings => m_AntivirusSettings;

	public SPHtmlTransformSettings HtmlTransformSettings => m_HtmlTransformSettings;

	public SPIrmSettings IrmSettings => m_IrmSettings;

	public SPPrefixCollection HostHeaderPrefixes
	{
		get
		{
			if (m_HostHeaderPrefixes == null)
			{
				ULS.SendTraceTag(1647522168u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Host header prefix collection is null.  Creating a new prefix collection.");
				m_HostHeaderPrefixes = new SPPrefixCollection(this);
			}
			return m_HostHeaderPrefixes;
		}
	}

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

	public int MaximumFileFillersPerOperation
	{
		get
		{
			return m_maxFileFillers;
		}
		set
		{
			m_maxFileFillers = value;
		}
	}

	internal int DraintoAbsTimeoutms
	{
		get
		{
			return m_DraintoAbsTimeoutms;
		}
		set
		{
			m_DraintoAbsTimeoutms = value;
		}
	}

	public int LargeFileChunkSize
	{
		get
		{
			return m_LargeFileChunkSize;
		}
		set
		{
			m_LargeFileChunkSize = value;
		}
	}

	public int FileReadChunkSize
	{
		get
		{
			return m_FileReadChunkSize;
		}
		set
		{
			if (value <= 0)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
			}
			m_FileReadChunkSize = value;
		}
	}

	public int FileWriteChunkSize
	{
		get
		{
			return m_FileWriteChunkSize;
		}
		set
		{
			if (value <= 0)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
			}
			m_FileWriteChunkSize = value;
		}
	}

	public long FeatureCacheHighWaterMark
	{
		get
		{
			return m_FeatureCacheHighWaterMark;
		}
		set
		{
			m_FeatureCacheHighWaterMark = value;
		}
	}

	public long FeatureCacheLowWaterMark
	{
		get
		{
			return m_FeatureCacheLowWaterMark;
		}
		set
		{
			m_FeatureCacheLowWaterMark = value;
		}
	}

	public int FeatureCacheTrimInterval
	{
		get
		{
			return m_FeatureCacheTrimInterval;
		}
		set
		{
			m_FeatureCacheTrimInterval = value;
		}
	}

	public int MaxTemplateDocumentSize
	{
		get
		{
			return m_MaxTemplateDocumentSize;
		}
		set
		{
			if (value <= 0 || value > m_MaxMaxTemplateDocumentSize)
			{
				string message = SPResource.GetString("InvalidMaxTemplateDocumentSize", m_MaxMaxTemplateDocumentSize);
				throw new ArgumentException(message);
			}
			m_MaxTemplateDocumentSize = value;
		}
	}

	[Obsolete("Deprecated method. Do not use except for upgrade scenarios.", false)]
	public SPUsageSettings UsageSettings => GetChild<SPUsageSettings>();

	public bool ShowUserNameOnAccessDenied
	{
		get
		{
			return m_ShowUserNameOnAccessDenied;
		}
		set
		{
			m_ShowUserNameOnAccessDenied = value;
		}
	}

	public TimeSpan TokenTimeout
	{
		get
		{
			return new TimeSpan(0, m_TokenTimeoutMinutes, 0);
		}
		set
		{
			m_TokenTimeoutMinutes = Convert.ToInt32(value.TotalMinutes);
		}
	}

	public TimeSpan DynamicClaimCacheTimeout
	{
		get
		{
			return new TimeSpan(0, m_DynamicClaimCacheTimeoutMinutes, 0);
		}
		set
		{
			m_DynamicClaimCacheTimeoutMinutes = Convert.ToInt32(value.TotalMinutes);
		}
	}

	public bool ScopeEveryoneToSiteCollectionOnly
	{
		get
		{
			return m_ScopeEveryoneToSiteCollectionOnly;
		}
		set
		{
			m_ScopeEveryoneToSiteCollectionOnly = value;
		}
	}

	public SPFeatureCollection Features
	{
		get
		{
			if (string.Compare(Name, SPConstants.DefaultLocalObjectName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return new SPFeatureCollection(this);
			}
			return new SPFeatureCollection(ContentService);
		}
	}

	public Dictionary<string, SPDocumentParser> PluggableParsers => m_DocumentParsers;

	internal IDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider> AlternateStreamProviders
	{
		get
		{
			if (m_AlternateStreamProviders == null)
			{
				m_AlternateStreamProviders = InitializeAlternateStreamProviders();
			}
			return m_AlternateStreamProviders;
		}
	}

	internal ISPLabelProvider LabelProvider
	{
		get
		{
			return m_LabelProvider;
		}
		set
		{
			m_LabelProvider = value;
		}
	}

	public SPQuotaTemplateCollection QuotaTemplates
	{
		get
		{
			m_QuotaTemplates.SetService(this);
			return m_QuotaTemplates;
		}
	}

	public Collection<SPWebConfigModification> WebConfigModifications => m_WebConfigModifications;

	public string DiscoPage
	{
		get
		{
			return m_DiscoPage;
		}
		set
		{
			m_DiscoPage = value;
		}
	}

	public override string TypeName
	{
		get
		{
			if (Name == SPConstants.AdminObjectName)
			{
				return SPResource.GetString("CentralAdministrationDisplayName");
			}
			return SPResource.GetString("WssServiceInstanceTypeName");
		}
	}

	public override string Description
	{
		get
		{
			if (!(Name == SPConstants.AdminObjectName))
			{
				return SPResource.GetString("WebApplicationServiceDescription");
			}
			return SPResource.GetString("CentralAdministrationServiceDescription");
		}
	}

	public override bool AutoProvision
	{
		get
		{
			if (Name == SPConstants.AdminObjectName)
			{
				return false;
			}
			return base.AutoProvision;
		}
	}

	public override bool Required => true;

	public string AlternateContentEditorScript
	{
		get
		{
			return m_AlternateContentEditorScript;
		}
		set
		{
			m_AlternateContentEditorScript = value;
		}
	}

	internal static bool IsContentWebServiceRunning
	{
		get
		{
			SPWebService contentService = ContentService;
			if (contentService != null)
			{
				foreach (SPServiceInstance instance in contentService.Instances)
				{
					if (instance != null && instance.Status == SPObjectStatus.Online)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public int WorkflowCPUThrottle
	{
		get
		{
			return m_WorkflowCPUThrottle;
		}
		set
		{
			if (value < 0 || value > 99)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowCPUThrottle"));
			}
			m_WorkflowCPUThrottle = value;
		}
	}

	public int WorkflowTimerJobCPUThrottle
	{
		get
		{
			return m_WorkflowTimerJobCPUThrottle;
		}
		set
		{
			if (value < 0 || value > 99)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowCPUThrottle"));
			}
			m_WorkflowTimerJobCPUThrottle = value;
		}
	}

	public int WorkflowEventDeliveryBatchSize
	{
		get
		{
			return m_WorkflowEventDeliveryBatchSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize"));
			}
			if (m_WorkflowEventDeliveryBatchSize == value)
			{
				return;
			}
			m_WorkflowEventDeliveryBatchSize = value;
			foreach (SPServer server in base.Farm.Servers)
			{
				SPWorkflowTimerServiceInstance value2 = server.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);
				if (value2 != null && value2.BatchSize != m_WorkflowEventDeliveryBatchSize)
				{
					value2.BatchSize = m_WorkflowEventDeliveryBatchSize;
					value2.Update();
				}
			}
		}
	}

	public int WorkflowEventDeliveryThrottle
	{
		get
		{
			return m_WorkflowEventDeliveryThrottle;
		}
		set
		{
			if (value < -1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle"));
			}
			m_WorkflowEventDeliveryThrottle = value;
		}
	}

	internal bool DFWPAutoRefreshEnabled
	{
		get
		{
			return m_DFWPAutoRefreshEnabled;
		}
		set
		{
			m_DFWPAutoRefreshEnabled = value;
		}
	}

	public TimeSpan WorkflowTimeoutMinutes
	{
		get
		{
			return TimeSpan.FromMinutes(m_WorkflowTimeoutMinutes);
		}
		set
		{
			int num = (int)value.TotalMinutes;
			if (num < 1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkflowTimeoutMinutes"));
			}
			m_WorkflowTimeoutMinutes = num;
		}
	}

	public int WorkItemEventDeliveryBatchSize
	{
		get
		{
			return m_WorkItemEventDeliveryBatchSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryBatchSize"));
			}
			m_WorkItemEventDeliveryBatchSize = value;
		}
	}

	public int WorkItemEventDeliveryThrottle
	{
		get
		{
			return m_WorkItemEventDeliveryThrottle;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("WorkItemEventDeliveryThrottle"));
			}
			m_WorkItemEventDeliveryThrottle = value;
		}
	}

	public SPMembershipUserKeyType MembershipUserKeyType
	{
		get
		{
			return m_MembershipUserKeyType;
		}
		set
		{
			m_MembershipUserKeyType = value;
		}
	}

	public SPBackgroundFileSyncThrottlingSettings BackgroundFileSyncThrottlingSettings
	{
		get
		{
			if (m_backgroundFileSyncSettings == null)
			{
				m_backgroundFileSyncSettings = SPBackgroundFileSyncThrottlingSettings.GetDefault(base.Farm);
			}
			return m_backgroundFileSyncSettings;
		}
	}

	public SPFileNotFoundErrorThrottlingSettings FileNotFoundErrorThrottlingSettings
	{
		get
		{
			if (m_fileNotFoundErrorThrottlingSettings == null)
			{
				m_fileNotFoundErrorThrottlingSettings = SPFileNotFoundErrorThrottlingSettings.GetDefault(base.Farm);
			}
			return m_fileNotFoundErrorThrottlingSettings;
		}
	}

	internal bool VhresultEnabled
	{
		get
		{
			return m_VhresultEnabled;
		}
		set
		{
			m_VhresultEnabled = value;
		}
	}

	internal bool LockOrderEnabled
	{
		get
		{
			return m_LockOrderEnabled;
		}
		set
		{
			m_LockOrderEnabled = value;
		}
	}

	internal bool RefCountTrackingEnabled
	{
		get
		{
			return m_RefCountTrackingEnabled;
		}
		set
		{
			m_RefCountTrackingEnabled = value;
		}
	}

	internal bool RefCountCallStackTrackingEnabled
	{
		get
		{
			return m_RefCountCallStackTrackingEnabled;
		}
		set
		{
			m_RefCountCallStackTrackingEnabled = value;
		}
	}

	internal bool RefCountTrackingAutoReleaseEnabled
	{
		get
		{
			return m_RefCountTrackingAutoReleaseEnabled;
		}
		set
		{
			m_RefCountTrackingAutoReleaseEnabled = value;
		}
	}

	internal int RefCountTrackingMaxCallStacks
	{
		get
		{
			return m_RefCountTrackingMaxCallStacks;
		}
		set
		{
			m_RefCountTrackingMaxCallStacks = value;
		}
	}

	public SPRestrictedObjectModel RestrictedObjectModel
	{
		get
		{
			SPRestrictedObjectModel sPRestrictedObjectModel = m_RestrictedObjectModel;
			if (sPRestrictedObjectModel == null)
			{
				sPRestrictedObjectModel = (m_RestrictedObjectModel = new SPRestrictedObjectModel());
			}
			return sPRestrictedObjectModel;
		}
	}

	public bool DeclarativeWorkflowAutostartOnEmailEnabled
	{
		get
		{
			return m_declarativeWorkflowAutostartOnEmailEnabled;
		}
		set
		{
			m_declarativeWorkflowAutostartOnEmailEnabled = value;
		}
	}

	public SPClientRequestServiceSettings ClientRequestServiceSettings
	{
		get
		{
			SPClientRequestServiceSettings sPClientRequestServiceSettings = m_ClientRequestServiceSettings;
			if (sPClientRequestServiceSettings == null)
			{
				sPClientRequestServiceSettings = (m_ClientRequestServiceSettings = new SPClientRequestServiceSettings());
			}
			return sPClientRequestServiceSettings;
		}
	}

	public SPRemoteEventServiceSettings RemoteEventServiceSettings
	{
		get
		{
			if (m_RemoteEventServiceSettings == null)
			{
				m_RemoteEventServiceSettings = new SPRemoteEventServiceSettings();
			}
			return m_RemoteEventServiceSettings;
		}
	}

	public Dictionary<string, SPWcfServiceSettings> WcfServiceSettings
	{
		get
		{
			Dictionary<string, SPWcfServiceSettings> dictionary = m_WcfServiceSettings;
			if (dictionary == null)
			{
				dictionary = (m_WcfServiceSettings = new Dictionary<string, SPWcfServiceSettings>());
			}
			return dictionary;
		}
	}

	public bool DisableCoauthoring
	{
		get
		{
			return m_DisableCoauthoring;
		}
		set
		{
			m_DisableCoauthoring = value;
		}
	}

	public int CoauthoringMaxAuthors
	{
		get
		{
			return m_CoauthoringMaxAuthors;
		}
		set
		{
			if (value < 2 || value > 99)
			{
				string message = SPResource.GetString("InvalidCoauthoringMaxAuthors", 1, 100);
				throw new ArgumentException(message);
			}
			m_CoauthoringMaxAuthors = value;
		}
	}

	public int CoauthoringVersionPeriod
	{
		get
		{
			return m_CoauthoringVersionPeriod;
		}
		set
		{
			if (value < -1)
			{
				m_CoauthoringVersionPeriod = -1;
			}
			else
			{
				m_CoauthoringVersionPeriod = value;
			}
		}
	}

	public bool AllowAggregationCalendar
	{
		get
		{
			return m_allowAggregationCalendar;
		}
		set
		{
			m_allowAggregationCalendar = value;
		}
	}

	public TimeSpan SMTPTimeout
	{
		get
		{
			return m_SMTPTimeout;
		}
		set
		{
			m_SMTPTimeout = value;
		}
	}

	internal bool ManageAxdScripts
	{
		get
		{
			return m_ManageAxdScripts;
		}
		set
		{
			m_ManageAxdScripts = value;
		}
	}

	public uint ResourceTag
	{
		get
		{
			return m_ResourceTag;
		}
		set
		{
			m_ResourceTag = value;
		}
	}

	public bool EnableAjaxBundling
	{
		get
		{
			return m_EnableAjaxBundling;
		}
		set
		{
			m_EnableAjaxBundling = value;
		}
	}

	public bool EnableCdn
	{
		get
		{
			return m_EnableCdn;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(18675169u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.EnableCdn.setter: value=[{0}], stackTrace=[{1}]", value, (stackTrace == null) ? "null" : stackTrace.ToString());
			}
			m_EnableCdn = value;
		}
	}

	public string CdnPrefix
	{
		get
		{
			return m_cdnPrefix;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(18675170u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.CdnPrefix.setter: value=[{0}], stackTrace=[{1}]", value, (stackTrace == null) ? "null" : stackTrace.ToString());
			}
			m_cdnPrefix = value;
		}
	}

	public bool EnableSideBySide
	{
		get
		{
			return m_EnableSideBySide;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(18675171u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.EnableSideBySide.setter: value=[{0}], stackTrace=[{1}]", value, (stackTrace == null) ? "null" : stackTrace.ToString());
			}
			m_EnableSideBySide = value;
		}
	}

	public string SideBySideToken
	{
		get
		{
			return m_SideBySideToken;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(18675200u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWebService.SideBySideToken.setter: value=[{0}], stackTrace=[{1}]", value, (stackTrace == null) ? "null" : stackTrace.ToString());
			}
			if (!string.IsNullOrEmpty(value) && !IsSideBySideTokenPattern(value))
			{
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "SideBySideToken"));
			}
			m_SideBySideToken = value;
		}
	}

	public string AppCacheToken
	{
		get
		{
			return m_AppCacheToken;
		}
		set
		{
			m_AppCacheToken = value;
		}
	}

	public int ImagingDownloadSizeLimit
	{
		get
		{
			return m_ImagingDownloadSizeLimit;
		}
		set
		{
			m_ImagingDownloadSizeLimit = value;
		}
	}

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

	public SPRequestRoutingMode RequestRoutingMode
	{
		get
		{
			CheckForContentWebService();
			if (m_EnableHostHeaderSiteBasedSchemeSelection)
			{
				return SPRequestRoutingMode.HostHeaderSiteBasedSchemeSelection;
			}
			return m_RequestRoutingMode;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			m_EnableHostHeaderSiteBasedSchemeSelection = false;
			m_RequestRoutingMode = value;
		}
	}

	public bool SupportMultipleAppDomains
	{
		get
		{
			CheckForContentWebService();
			return m_bSupportMultipleAppDomains;
		}
		set
		{
			CheckForContentWebService();
			m_bSupportMultipleAppDomains = value;
		}
	}

	public bool PeoplePickerSearchInMultipleForests
	{
		get
		{
			return m_fPeoplePickerSearchInMultipleForests;
		}
		set
		{
			m_fPeoplePickerSearchInMultipleForests = value;
		}
	}

	public string PeoplePickerSearchReplicatedMasterSIDPropertyName
	{
		get
		{
			return m_PeoplePickerSearchReplicatedMasterSIDPropertyName;
		}
		set
		{
			m_PeoplePickerSearchReplicatedMasterSIDPropertyName = value;
		}
	}

	public SPPeoplePickerSearchActiveDirectoryDomain IncomingEmailAccountToModifyAD
	{
		get
		{
			return m_IncomingEmailAccountToModifyAD;
		}
		set
		{
			m_IncomingEmailAccountToModifyAD = value;
		}
	}

	public int MaxListsAccessedByApp
	{
		get
		{
			CheckForContentWebService();
			return m_MaxListsAccessedByApp;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			m_MaxListsAccessedByApp = value;
		}
	}

	public int CorporateCuratedGalleryAppQueryInterval
	{
		get
		{
			CheckForContentWebService();
			return m_CorporateCuratedGalleryAppQueryInterval;
		}
		set
		{
			CheckForContentWebService();
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			m_CorporateCuratedGalleryAppQueryInterval = ((value > 0) ? value : 0);
		}
	}

	public bool AllowDeclarativeWorkflowAutostartOnEmailAsAuthor
	{
		get
		{
			return m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			m_AllowDeclarativeWorkflowAutostartOnEmailAsAuthor = value;
		}
	}

	public TimeSpan DenyPermissionsMaskRefreshInterval
	{
		get
		{
			return new TimeSpan(0, m_DenyPermissionsMaskRefreshInMinutes, 0);
		}
		set
		{
			m_DenyPermissionsMaskRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
		}
	}

	public TimeSpan SiteSubscriptionCacheRefreshInterval
	{
		get
		{
			return new TimeSpan(0, m_SiteSubscriptionCacheRefreshInMinutes, 0);
		}
		set
		{
			m_SiteSubscriptionCacheRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
		}
	}

	public TimeSpan PersonalSiteQuotaRefreshInterval
	{
		get
		{
			return new TimeSpan(0, m_PersonalSiteQuotaRefreshInMinutes, 0);
		}
		set
		{
			m_PersonalSiteQuotaRefreshInMinutes = Convert.ToInt32(value.TotalMinutes);
		}
	}

	internal bool UserAccountDirectoryPathIsImmutable
	{
		get
		{
			return m_UserAccountDirectoryPathIsImmutable;
		}
		set
		{
			m_UserAccountDirectoryPathIsImmutable = value;
		}
	}

	public SPFileStoreSettings SPFileStoreSettings
	{
		get
		{
			SPFileStoreSettings sPFileStoreSettings = m_SPFileStoreSettings;
			if (sPFileStoreSettings == null)
			{
				sPFileStoreSettings = (m_SPFileStoreSettings = new SPFileStoreSettings());
			}
			return sPFileStoreSettings;
		}
	}

	public int TransmitBufferSize
	{
		get
		{
			return m_TransmitBufferSize;
		}
		set
		{
			if (value < 1024 || value > 8388608)
			{
				throw new ArgumentOutOfRangeException("TransmitBufferSize value must be between 1024 and 8 * 1024 * 1024 bytes");
			}
			m_TransmitBufferSize = value;
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration => true;

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return m_CanSelectForBackup;
		}
		set
		{
			m_CanSelectForBackup = value;
		}
	}

	public bool CanSelectForRestore
	{
		get
		{
			return m_CanSelectForRestore;
		}
		set
		{
			m_CanSelectForRestore = value;
		}
	}

	public bool CanRenameOnRestore => false;

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		EnsureExternalApplicationSettings();
		CreateSiteMapDatabase();
		LoadDefaultDatabaseExtensionTypes();
		InitializeMembershipUserKeyType();
		ConfigureGridSiteCreationProvider();
		EnableGridSiteCollectionSchemeBehavior();
		if (base.Farm.InitializationSettings.ContainsKey("BrowserCEIPEnabled"))
		{
			m_BrowserSqmEnabled = base.Farm.InitializationSettings.GetValue<bool>("BrowserCEIPEnabled");
		}
		ConfigureContentDeliveryNetwork();
		if (Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(5283840u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPWebService {0}", new object[1] { Name }));
			if (base.Farm.InitializationSettings.ContainsKey("SetScopeEveryoneToSiteCollectionOnly"))
			{
				m_ScopeEveryoneToSiteCollectionOnly = base.Farm.InitializationSettings.GetValue<bool>("SetScopeEveryoneToSiteCollectionOnly");
				ULS.SendTraceTag(5283841u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "m_ScopeEveryoneToSiteCollectionOnly {0}", new object[1] { m_ScopeEveryoneToSiteCollectionOnly }));
			}
		}
		AntivirusSettings.InitializeSettingsFromFarm(base.Farm);
		RegisteredDatabaseExtensionTypes.EnsureAdded(typeof(SPGlobalExtension));
	}

	internal void ConfigureContentDeliveryNetwork()
	{
		if (!Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			return;
		}
		string value = base.Farm.InitializationSettings.GetValue<string>("ExternalService_SharePointContentDeliveryNetworkUri");
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		string text = null;
		if (value.IndexOf("static", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			text = "bld";
		}
		else
		{
			text = base.Farm.InitializationSettings.GetValue<string>("GridFarmId");
			if (!SPKillSwitch.IsActivated(s_cdnSxSConfigLoggingKillSwitch, "4/26/2016", "KillSwitch for logging call stack for CDN and SxS config calls"))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(18675168u, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Unexpected, "ExternalService_SharePointContentDeliveryNetworkUri should use static CDN instead. Actual value=[{0}], farmId=[{1}], stackTrace=[{2}].", value, text, (stackTrace == null) ? "null" : stackTrace.ToString());
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			CdnPrefix = value + "/" + text;
			EnableCdn = true;
		}
	}

	private void InitializeMembershipUserKeyType()
	{
		SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
		if (SPGlobal.GetIsSPO(defaultValue: true))
		{
			MembershipUserKeyType = initializationSettings.GetValueOrDefault("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.ProviderUserKey);
			ULS.SendTraceTag(8726240u, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Medium, "Setting MembershipUserKeyType for SPO. Value: '{0}'.", MembershipUserKeyType);
		}
		else
		{
			MembershipUserKeyType = initializationSettings.GetValueOrDefault("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.UserName);
			ULS.SendTraceTag(8726241u, ULSCat.msoulscat_WSS_StaticConfiguration, ULSTraceLevel.Medium, "Setting MembershipUserKeyType for SharePoint. Value: '{0}'.", MembershipUserKeyType);
		}
	}

	protected override void OnPostCreate()
	{
		base.OnPostCreate();
		SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection(this);
		sPAlertTemplateCollection.EnsureDefaultAlertTemplates();
		if (base.Farm.InitializationSettings.GetValueOrDefault("AllowCreateWellKnownPrincipals", defaultValue: false))
		{
			CreateWellKnownAppPrincipals();
		}
	}

	internal void CreateSiteMapDatabase()
	{
		if (!Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(4469765u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Skipping sitemap db creation for the {0} SPWebService.", new object[1] { Name }));
			return;
		}
		SPFarm sPFarm = (SPFarm)base.Parent;
		SqlConnectionStringBuilder siteMapDatabaseConnectionString = m_SiteMapDatabaseConnectionString;
		if (siteMapDatabaseConnectionString == null)
		{
			ULS.SendTraceTag(4469766u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SiteMap db connection string not set for the {0} SPWebService.  Skipping creation.", new object[1] { Name }));
			return;
		}
		SPSiteMapDatabase sPSiteMapDatabase = null;
		try
		{
			ULS.SendTraceTag(4469767u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating dedicated sitemap db {0} for site lookup service.", new object[1] { siteMapDatabaseConnectionString.InitialCatalog }));
			SPSiteMapDatabaseFactory sPSiteMapDatabaseFactory = new SPSiteMapDatabaseFactory(DatabaseRoles, siteMapDatabaseConnectionString.UserID, siteMapDatabaseConnectionString.Password);
			sPSiteMapDatabaseFactory.databaseParameters = siteMapDatabaseConnectionString;
			sPSiteMapDatabase = (SiteMapDatabase = sPSiteMapDatabaseFactory.Create(IsPrebaked));
			sPFarm.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sPSiteMapDatabase);
			ULS.SendTraceTag(4469769u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Sitemap db {0} of Id {1} for site lookup service is provisioned.", new object[2] { sPSiteMapDatabase.Name, sPSiteMapDatabase.Id }));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4469770u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Sitemap db provisioning failed with the following exception thrown: {0}", new object[1] { ex.ToString() }));
			if (sPSiteMapDatabase != null)
			{
				sPSiteMapDatabase.Delete();
			}
			throw;
		}
	}

	internal void CreateTimerServiceDatabase()
	{
		if (!Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(25002904u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Skipping timerservice db creation for the {0} SPWebService.", new object[1] { Name }));
			return;
		}
		_ = (SPFarm)base.Parent;
		SqlConnectionStringBuilder timerServiceDatabaseConnectionString = m_TimerServiceDatabaseConnectionString;
		if (timerServiceDatabaseConnectionString == null)
		{
			ULS.SendTraceTag(25002905u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "TimerService db connection string not set for the {0} SPWebService.  Skipping creation.", new object[1] { Name }));
			return;
		}
		SPTimerServiceDatabase sPTimerServiceDatabase = null;
		try
		{
			ULS.SendTraceTag(25002906u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating dedicated timerservice db {0}", new object[1] { timerServiceDatabaseConnectionString.InitialCatalog }));
			SPTimerServiceDatabaseFactory sPTimerServiceDatabaseFactory = new SPTimerServiceDatabaseFactory(SPTimerServiceDatabase.DatabaseRoles, timerServiceDatabaseConnectionString.UserID, timerServiceDatabaseConnectionString.Password);
			sPTimerServiceDatabaseFactory.databaseParameters = timerServiceDatabaseConnectionString;
			sPTimerServiceDatabase = (TimerServiceDatabase = sPTimerServiceDatabaseFactory.Create());
			ULS.SendTraceTag(25002907u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "TimerService db {0} of Id {1} is provisioned.", new object[2] { sPTimerServiceDatabase.Name, sPTimerServiceDatabase.Id }));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25002908u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "TimerService db provisioning failed with the following exception thrown: {0}", new object[1] { ex.ToString() }));
			if (sPTimerServiceDatabase != null)
			{
				sPTimerServiceDatabase.Delete();
			}
			throw;
		}
	}

	internal void LoadDefaultDatabaseExtensionTypes()
	{
		if (Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			RegisteredDatabaseExtensionTypes.LoadDefault(base.Farm);
		}
	}

	internal void ConfigureGridSiteCreationProvider()
	{
		if (!base.Farm.InitializationSettings.IsEnabled)
		{
			return;
		}
		string value = base.Farm.InitializationSettings.GetValue<string>("GridSiteCreationProviderType");
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		try
		{
			Type type = Type.GetType(value);
			if (type != null)
			{
				m_SiteCreationProviderType = type;
				ULS.SendTraceTag(4842369u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set SiteCreationProvider with provider type: {0}", new object[1] { value }));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4842370u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Set SiteCreationProvider failed with the following exception thrown: {0}", new object[1] { ex.ToString() }));
		}
	}

	internal void EnableGridSiteCollectionSchemeBehavior()
	{
		if (!base.Farm.InitializationSettings.IsEnabled || !base.Farm.InitializationSettings.ContainsKey("EnableGridSiteCollectionSchemeBehavior"))
		{
			return;
		}
		try
		{
			if (base.Farm.InitializationSettings.GetValue<bool>("EnableGridSiteCollectionSchemeBehavior"))
			{
				m_RequestRoutingMode = SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl;
				ULS.SendTraceTag(4842371u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set ContentService.RequestRoutingMode to HostHeaderSiteBasedMultiUrl."));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4842372u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Set ContentService.RequestRoutingMode failed with the following exception thrown: {0}", new object[1] { ex.ToString() }));
		}
	}

	private static SPFeatureScope GetFeatureScope(Guid featureId)
	{
		SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId];
		if (null == sPFeatureDefinition)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", featureId.ToString()));
		}
		return sPFeatureDefinition.Scope;
	}

	public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, SPFarm.Local);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId, Version featureVersion)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, SPFarm.Local);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(Guid featureId, bool needsUpgrade)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, SPFarm.Local);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public static SPFeatureQueryResultCollection QueryFeaturesInAllWebServices(SPFeatureScope scope, bool needsUpgrade)
	{
		GetFeaturesState state = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, SPFarm.Local);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
	{
		GetFeaturesState state = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebServiceFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	private static SPFileAlternateStreamProviderDict InitializeAlternateStreamProviders()
	{
		return new SPFileAlternateStreamProviderDict();
	}

	public SPWebService()
	{
	}

	public SPWebService(string name, SPFarm farm)
		: base(name, farm)
	{
		if (farm == null || farm.ConfigurationDatabase == null)
		{
			throw new ArgumentNullException("farm");
		}
		m_DefaultDatabaseInstance = farm.ConfigurationDatabase.ServiceInstance;
		m_DefaultDatabaseUsername = farm.ConfigurationDatabase.Username;
		m_DefaultDatabasePassword = farm.ConfigurationDatabase.Password;
		m_AntivirusSettings = new SPAntivirusSettings();
		m_HtmlTransformSettings = new SPHtmlTransformSettings();
		m_QuotaTemplates = new SPQuotaTemplateCollection();
		m_DocumentParsers = SPDocumentParser.InitializePluggableParsers();
		m_AlternateStreamProviders = InitializeAlternateStreamProviders();
		m_WebConfigModifications = new Collection<SPWebConfigModification>();
		m_IrmSettings = new SPIrmSettings();
		m_HostHeaderPrefixes = new SPPrefixCollection(this);
		EnsureExternalApplicationSettings();
		SPWcfServiceSettings value = new SPWcfServiceSettings
		{
			MaxReceivedMessageSize = 10485760
		};
		WcfServiceSettings["listdata.svc"] = value;
		m_TemplatesEnabledForSiteMaster = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
	}

	public void ApplyWebConfigModifications()
	{
		if (base.Farm.TimerService.Instances.Count > 1)
		{
			SPWebConfigJobDefinition sPWebConfigJobDefinition = new SPWebConfigJobDefinition(this);
			sPWebConfigJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			try
			{
				sPWebConfigJobDefinition.Update();
				return;
			}
			catch (Exception ex)
			{
				if (ex is SPDuplicateObjectException)
				{
					throw new InvalidOperationException(SPResource.GetString("WebconfigModificationAlreadyRunning"), ex);
				}
				throw;
			}
		}
		string text = string.Empty;
		foreach (SPWebApplication webApplication in WebApplications)
		{
			ULS.SendTraceTag(943220838u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Apply web config modifications to web app {0} ", webApplication.GetResponseUri(SPUrlZone.Default).ToString());
			try
			{
				webApplication.ApplyWebConfigModifications();
			}
			catch (SPException ex2)
			{
				text = text + SPResource.GetString("WebConfigModificationErrorAtWebApp", webApplication.Id.ToString()) + "\r\n";
				text = text + ex2.Message + "\r\n\r\n";
			}
		}
		if (text.Length > 0)
		{
			throw new SPException(text);
		}
	}

	public override void Update()
	{
		base.Update();
		if (Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			InitializeExternalSiteMapProvider();
		}
		s_InvalidateNativeCacheOnNextRequest = true;
		EnsureComplianceSettings();
	}

	public void ApplyApplicationContentToLocalServer()
	{
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			ULS.SendTraceTag(4318934u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping applying application content to local server since IISBlast is enabled.");
			return;
		}
		foreach (SPWebApplication webApplication in WebApplications)
		{
			ULS.SendTraceTag(943157113u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying dlls and web.config modifications for web {0}.", webApplication.Name);
			foreach (SPIisWebSite localIisWebSite in webApplication.GetLocalIisWebSites())
			{
				using (localIisWebSite)
				{
					if (SPManager.Instance.NeedsUpgrade(localIisWebSite, bRecurse: false))
					{
						ULS.SendTraceTag(943157114u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The site with instance id {0} needs upgrade. Will continue to copy dlls and making webconfig modifications.", localIisWebSite.InstanceId);
					}
					DirectoryInfo rootVirtualDirectoryPhysicalPath = localIisWebSite.GetRootVirtualDirectoryPhysicalPath();
					if (webApplication is SPAdministrationWebApplication)
					{
						SPAdministrationWebApplication.CopyAdminAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
					}
					SPWebApplication.CopyAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
					string text = string.Concat(rootVirtualDirectoryPhysicalPath, "\\web.config");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(text);
					using (new SPMonitoredScope("Merge web.config"))
					{
						ULS.SendTraceTag(4318935u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAspConfigurationFile.Copy: Merging web.config for file '{0}'.", text);
						SPAspConfigurationFile.MergeWebConfig(xmlDocument);
						xmlDocument.Save(text);
					}
				}
			}
		}
	}

	private void CheckForContentWebService()
	{
		if (!Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			throw new InvalidOperationException(SPResource.GetString("ValueRestrictedToContentService"));
		}
	}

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

	internal void EnsureExternalApplicationSettings()
	{
		SPExternalApplicationSettings externalApplicationSettings = m_ExternalApplicationSettings;
		if (externalApplicationSettings == null)
		{
			externalApplicationSettings = new SPExternalApplicationSettings();
			byte[] array = new byte[16];
			RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
			randomNumberGenerator.GetBytes(array);
			externalApplicationSettings.Salt = array;
			m_ExternalApplicationSettings = externalApplicationSettings;
		}
	}

	internal void GetContentDatabaseInfo(Dictionary<string, string> dsns, Dictionary<string, Guid> ids, ISet<Guid> idFilter)
	{
		foreach (SPWebApplication webApplication in WebApplications)
		{
			SPWebApplication sPWebApplication = webApplication;
			if (!(null != sPWebApplication))
			{
				continue;
			}
			foreach (SPContentDatabase contentDatabase in sPWebApplication.ContentDatabases)
			{
				if (idFilter == null || idFilter.Contains(contentDatabase.Id))
				{
					string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(contentDatabase.Server, contentDatabase.ServiceInstance.Name);
					string key = normalizedDataSource + "#" + contentDatabase.Name;
					if (!dsns.ContainsKey(key))
					{
						dsns.Add(key, contentDatabase.DatabaseConnectionString);
						ids.Add(key, contentDatabase.Id);
					}
				}
			}
		}
	}

	internal void EnsureComplianceSettings()
	{
		SPComplianceSettings child = GetChild<SPComplianceSettings>();
		if (child == null)
		{
			child = new SPComplianceSettings(this);
			child.Update(ensure: true);
		}
	}

	private void UpdateSiteMapDatabase(SPSiteMapDatabase sitemapDb)
	{
		foreach (SPWebApplication webApplication in ContentService.WebApplications)
		{
			foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
			{
				if (contentDatabase != null)
				{
					contentDatabase.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, webApplication.Id, sitemapDb);
					contentDatabase.RefreshSitesInConfigurationDatabase(sitemapDb);
				}
			}
		}
	}

	private void UpdateConfigurationDatabase(SPConfigurationDatabase configDb)
	{
		foreach (SPWebApplication webApplication in ContentService.WebApplications)
		{
			foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
			{
				if (contentDatabase != null)
				{
					contentDatabase.RefreshSitesInConfigurationDatabase(configDb);
				}
			}
		}
	}

	private void InitializeSiteCreationProvider()
	{
		if (null != m_SiteCreationProviderType)
		{
			ConstructorInfo constructor = m_SiteCreationProviderType.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", m_SiteCreationProviderType.FullName));
			}
			m_SiteCreationProviderInstance = (SPSiteCreationProvider)constructor.Invoke(new object[0]);
		}
		else
		{
			m_SiteCreationProviderInstance = null;
		}
	}

	private void InitializeExternalSiteMapProvider()
	{
		if (m_ExternalSiteMapProviderType != null)
		{
			ConstructorInfo constructor = m_ExternalSiteMapProviderType.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", m_ExternalSiteMapProviderType.FullName));
			}
			m_ExternalSiteMapProviderInstance = (SPSiteLookupProvider)constructor.Invoke(new object[0]);
		}
		else
		{
			m_ExternalSiteMapProviderInstance = null;
		}
		if (m_ExternalSiteMapProviderInstance == null)
		{
			if (m_SiteMapDatabase != null)
			{
				base.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(m_SiteMapDatabase);
			}
			else
			{
				base.ConfigurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(base.ConfigurationDatabase);
			}
		}
		else
		{
			base.ConfigurationDatabase.SiteLookupProvider = m_ExternalSiteMapProviderInstance;
		}
	}

	internal void InitializeHostHeaderPrefixCollection()
	{
		if (m_HostHeaderPrefixes == null)
		{
			m_HostHeaderPrefixes = new SPPrefixCollection(this);
		}
	}

	internal void MountSiteMapDatabase(SPSiteMapDatabase sitemapDb)
	{
		try
		{
			ULS.SendTraceTag(4249031u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db {0} of Id {1} is created. Start provisioning sitemap db.", sitemapDb.Name, sitemapDb.Id.ToString());
			sitemapDb.Provision();
			ULS.SendTraceTag(4249032u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db provision is done. Start refreshing sitemap db.");
			UpdateSiteMapDatabase(sitemapDb);
			ULS.SendTraceTag(4249033u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Sitemap db has been refreshed.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4249034u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db mounting failed with the following exception thrown: {0}.", ex.ToString());
			throw;
		}
		try
		{
			ULS.SendTraceTag(4249035u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with new sitemap db and replacing the SiteLookupProvider with sitemap db.");
			SiteMapDatabase = sitemapDb;
			Update();
			base.ConfigurationDatabase.SiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapDb);
			base.ConfigurationDatabase.Update();
			ULS.SendTraceTag(4249036u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with new sitemap db and replaced the SiteLookupProvider with sitemap db.");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4249037u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap lookup provider switching failed with the following exception thrown: {0}.", ex2.ToString());
			SiteMapDatabase = null;
			Update();
			base.ConfigurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(base.ConfigurationDatabase);
			base.ConfigurationDatabase.Update();
			throw;
		}
	}

	internal void DismountSiteMapDatabase()
	{
		SPSiteMapDatabase siteMapDatabase = ContentService.SiteMapDatabase;
		SPConfigurationDatabase configurationDatabase = ContentService.ConfigurationDatabase;
		try
		{
			ULS.SendTraceTag(4249038u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start refreshing config db {0}.", configurationDatabase.Id.ToString());
			UpdateConfigurationDatabase(configurationDatabase);
			ULS.SendTraceTag(4249039u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with removing sitemap DB and replacing the SiteLookupProvider with config DB.");
			SiteMapDatabase = null;
			Update();
			configurationDatabase.SiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(configurationDatabase);
			ULS.SendTraceTag(4249040u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with removing sitemap DB and replaced the SiteLookupProvider with config DB.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4249041u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db dismounting failed with the following exception thrown: {0}.", ex.ToString());
			throw;
		}
		try
		{
			ULS.SendTraceTag(4249042u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start deleting sitemap db {0}.", siteMapDatabase.Id.ToString());
			siteMapDatabase.Delete();
			ULS.SendTraceTag(4249043u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleted sitemap db {0}.", siteMapDatabase.Id.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4249044u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Sitemap db dismounting failed with the following exception thrown: {0}.", ex2.ToString());
			throw;
		}
	}

	internal void MountTimerServiceDatabase(SPTimerServiceDatabase timerserviceDb)
	{
		try
		{
			ULS.SendTraceTag(25002910u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService db {0} of Id {1} is created. Start provisioning timerservice db.", timerserviceDb.Name, timerserviceDb.Id.ToString());
			timerserviceDb.Provision();
			ULS.SendTraceTag(25002911u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService db {0} of Id {1} provisioning is done.", timerserviceDb.Name, timerserviceDb.Id.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25002912u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db mounting failed with the following exception thrown: {0}.", ex.ToString());
			throw;
		}
		try
		{
			ULS.SendTraceTag(25002913u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with new TimerService db.");
			TimerServiceDatabase = timerserviceDb;
			Update();
			ULS.SendTraceTag(25002914u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with new TimerService db.");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25002915u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Updating SPWebService with new TimerService db failed with the following exception thrown: {0}.", ex2.ToString());
			TimerServiceDatabase = null;
			Update();
			throw;
		}
	}

	internal void DismountTimerServiceDatabase()
	{
		SPTimerServiceDatabase timerServiceDatabase = ContentService.TimerServiceDatabase;
		try
		{
			ULS.SendTraceTag(25002945u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start updating SPWebService with removing TimerService DB.");
			TimerServiceDatabase = null;
			Update();
			ULS.SendTraceTag(25002946u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated SPWebService with removing TimerService DB.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25002947u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db dismounting failed with the following exception thrown: {0}.", ex.ToString());
			throw;
		}
		try
		{
			ULS.SendTraceTag(25002948u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Start deleting TimerService db {0}.", timerServiceDatabase.Id.ToString());
			timerServiceDatabase.Delete();
			ULS.SendTraceTag(25002949u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleted TimerService db {0}.", timerServiceDatabase.Id.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25002950u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "TimerService db dismounting failed with the following exception thrown: {0}.", ex2.ToString());
			throw;
		}
	}

	internal static bool IsSideBySideTokenPattern(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			return false;
		}
		return Regex.IsMatch(token, "^\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}$", RegexOptions.Compiled);
	}

	internal static bool ContainsSideBySideTokenPattern(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			return false;
		}
		return Regex.IsMatch(token, "\\d{1,4}\\.\\d{1,4}\\.\\d{1,5}\\.\\d{1,5}", RegexOptions.Compiled);
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 20;
		if (AdministrationService != null && AdministrationService.Id == base.Id)
		{
			info.SetParameter("IsAdministrationService", "true");
			foreach (SPWebApplication webApplication in WebApplications)
			{
				if (webApplication is SPAdministrationWebApplication)
				{
					info.SetParameter("OutboundMailCodePage", webApplication.OutboundMailCodePage);
					info.SetParameter("OutboundMailSenderAddress", webApplication.OutboundMailSenderAddress);
					info.SetParameter("OutboundMailReplyToAddress", webApplication.OutboundMailReplyToAddress);
					if (webApplication.OutboundMailServiceInstance != null)
					{
						info.SetParameter("OutboundMailServer", webApplication.OutboundMailServiceInstance.Server.Name);
					}
				}
			}
		}
		try
		{
			string path = info.GenerateFileMapping("Features.xml");
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				SPWebApplication.BackupFeatures(Features, Path.Combine(info.Location, path));
			}
		}
		catch
		{
			throw;
		}
		info.CurrentProgress = 80;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.Initializing)
		{
			SPWebService liveWebService = GetLiveWebService(info);
			if (liveWebService == null)
			{
				throw new SPException("Cannot find the Service to attach to");
			}
			if (info.Children != null)
			{
				for (int i = 0; i < info.Children.Count; i++)
				{
					SPBackupRestoreObject sPBackupRestoreObject = info.Children[i];
					if (sPBackupRestoreObject != null)
					{
						SPPersistedObject sPPersistedObject = sPBackupRestoreObject.IBackupRestore as SPPersistedObject;
						if (sPPersistedObject != null)
						{
							sPPersistedObject.ParentId = base.Id;
						}
					}
				}
			}
		}
		return true;
	}

	internal static SPWebService GetLiveWebService(SPRestoreInformation info)
	{
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("IsAdministrationService");
		if (parameterObject != null && parameterObject.Value == "true")
		{
			return AdministrationService;
		}
		return ContentService;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPWebService liveWebService = GetLiveWebService(info);
		if (liveWebService == null)
		{
			throw new SPException(SPResource.GetString("RestoreWebServiceLiveServiceNotFound"));
		}
		info.MergeSPPersistedObjectState(liveWebService);
		liveWebService.Update();
		info.CurrentProgress = 50;
		SPWebApplication local = SPAdministrationWebApplication.Local;
		if (info.RestoreMethod == SPRestoreMethodType.Overwrite && local != null && liveWebService.Id == AdministrationService.Id)
		{
			bool flag = false;
			string parameter = info.GetParameter("OutboundMailCodePage");
			if (!string.IsNullOrEmpty(parameter))
			{
				try
				{
					int outboundMailCodePage = int.Parse(parameter, CultureInfo.InvariantCulture);
					local.OutboundMailCodePage = outboundMailCodePage;
					flag = true;
				}
				catch (FormatException)
				{
				}
			}
			parameter = info.GetParameter("OutboundMailSenderAddress");
			if (!string.IsNullOrEmpty(parameter))
			{
				local.OutboundMailSenderAddress = parameter;
				flag = true;
			}
			parameter = info.GetParameter("OutboundMailReplyToAddress");
			if (!string.IsNullOrEmpty(parameter))
			{
				local.OutboundMailReplyToAddress = parameter;
				flag = true;
			}
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("OutboundMailServer");
			try
			{
				if (parameterObject != null && !string.IsNullOrEmpty(parameterObject.Value))
				{
					SPServer newObj = new SPServer(parameterObject.Value);
					newObj = SPFarm.Local.Servers.Ensure(newObj);
					SPOutboundMailServiceInstance sPOutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, newObj);
					sPOutboundMailServiceInstance.Update(ensure: true);
					local.SetOutboundMailServiceInstance(sPOutboundMailServiceInstance, isRestore: true);
				}
			}
			catch (Exception ex2)
			{
				string message = SPResource.GetString("RestoreWebApplicationCreatingOutboundMailServiceFailed", parameterObject.Value) + "\n\t" + ex2.Message;
				info.Log(SPBackupRestoreLogSeverity.Error, message);
				info.Log(DeploymentLogSeverity.Debug, ex2.StackTrace);
			}
			if (flag)
			{
				local.Update();
			}
		}
		info.CurrentProgress = 80;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPWebService liveWebService = GetLiveWebService(info);
		if (liveWebService == null)
		{
			throw new SPException(SPResource.GetString("RestoreWebServiceLiveServiceNotFound"));
		}
		string parameter = info.GetParameter("Features.xml");
		if (!string.IsNullOrEmpty(parameter))
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFeatures"));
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

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("WssServiceDescription"));
		foreach (SPWebApplication webApplication in WebApplications)
		{
			IBackupRestore backupRestore = webApplication;
			if (backupRestore != null)
			{
				backupRestore.AddBackupObjects(sPBackupRestoreObject);
				if (webApplication is SPAdministrationWebApplication)
				{
					CanSelectForBackup = false;
					CanSelectForRestore = false;
				}
			}
		}
		foreach (SPServiceInstance instance in base.Instances)
		{
			if (instance is IBackupRestore backupRestore2)
			{
				backupRestore2.AddBackupObjects(sPBackupRestoreObject);
			}
		}
		sPBackupRestoreObject.AddSPPersistedChildren();
	}

	protected override void OnDeserialization()
	{
		Dictionary<string, SPDocumentParser> documentParsers = new Dictionary<string, SPDocumentParser>(m_DocumentParsers, StringComparer.InvariantCultureIgnoreCase);
		m_DocumentParsers = documentParsers;
		base.OnDeserialization();
		if (Name.Equals(SPConstants.DefaultLocalObjectName, StringComparison.Ordinal))
		{
			InitializeSiteCreationProvider();
			InitializeExternalSiteMapProvider();
			SPSiteCache.Enabled = m_CacheSiteLookup;
			SPRequest.s_CollectStackTraceOnCreate = m_CollectSPRequestAllocationCallStacks;
		}
		SPConfigurationDatabase.s_ObjectsInNativeConfigurationCache[base.Id] = true;
	}
}
