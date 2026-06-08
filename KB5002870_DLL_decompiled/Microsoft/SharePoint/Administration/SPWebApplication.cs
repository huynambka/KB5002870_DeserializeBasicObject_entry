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

namespace Microsoft.SharePoint.Administration;

[Guid("113FB569-7520-4651-8FC4-E9F4F5887618")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebApplication : SPPersistedUpgradableObject, IBackupRestore, IMigratable
{
	private class SPMaxFileSizeDictionary : SPDictionary<string, int>
	{
		public SPMaxFileSizeDictionary()
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public override void Validate(string key, int value)
		{
			base.Validate(key, value);
			if (value < 0)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("MaxFileSizePerExtension");
			}
		}
	}

	private class SPVersionedPagePaths : SPAutoSerializingObject
	{
		[Persisted]
		private Dictionary<int, string> m_VersionedPagePaths;

		internal IEnumerable<int> CompatibilityLevels => m_VersionedPagePaths.Keys;

		public SPVersionedPagePaths()
		{
			m_VersionedPagePaths = new Dictionary<int, string>();
		}

		public string GetPagePath(int compatibilityLevel)
		{
			string result = null;
			if (m_VersionedPagePaths.ContainsKey(compatibilityLevel))
			{
				result = m_VersionedPagePaths[compatibilityLevel];
			}
			return result;
		}

		public void ClearPagePath(int compatibilityLevel)
		{
			if (m_VersionedPagePaths.ContainsKey(compatibilityLevel))
			{
				m_VersionedPagePaths.Remove(compatibilityLevel);
			}
		}

		public bool SetPagePath(int compatibilityLevel, string pagePath)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(pagePath))
			{
				throw new ArgumentNullException("pagePath");
			}
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsLayoutsUriPathValid(compatibilityLevel, pagePath))
			{
				return false;
			}
			m_VersionedPagePaths[compatibilityLevel] = pagePath;
			return true;
		}
	}

	public enum SPCustomPage
	{
		None,
		AccessDenied,
		Confirmation,
		Error,
		Login,
		RequestAccess,
		Signout,
		WebDeleted
	}

	internal enum SPUrlZoneFlag
	{
		None,
		RequireDynamicCanary
	}

	public class SPMigrateUserParameters
	{
		private HashSet<SPContentDatabase> m_Databases;

		private bool m_OnlyMigratePolicyUsers;

		public IEnumerable<SPContentDatabase> DatabasesToMigrate => m_Databases;

		public bool HasDatabaseToMigrate => m_Databases.Count != 0;

		public bool OnlyMigratePolicyUsers => m_OnlyMigratePolicyUsers;

		public SPMigrateUserParameters()
		{
			m_Databases = new HashSet<SPContentDatabase>();
			m_OnlyMigratePolicyUsers = false;
		}

		public SPMigrateUserParameters(bool onlyMigratePolicyUsers)
			: this()
		{
			m_Databases = new HashSet<SPContentDatabase>();
			m_OnlyMigratePolicyUsers = onlyMigratePolicyUsers;
		}

		public void AddDatabaseToMigrate(SPContentDatabase database)
		{
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			if (m_OnlyMigratePolicyUsers)
			{
				throw new NotSupportedException();
			}
			m_Databases.Add(database);
		}
	}

	public static class SPMigrateUserCallbackConstants
	{
		public const string SkipUserMigrationReturnValue = "skipUser";
	}

	public interface IMigrateUserCallback
	{
		string ConvertFromOldUser(string oldUser, AuthenticationMethod authType, bool isGroup);
	}

	public enum AuthenticationMethod
	{
		Windows,
		Forms,
		Claims
	}

	internal const string CreateWebApplicationTaskId = "WSSCreateWebApplication";

	internal const string SharePointDesignerFWLink = "https://go.microsoft.com/fwlink/?LinkId=328584";

	internal const string SetSPApplicationCredentialKeyCmdlet = "Set-SPApplicationCredentialKey";

	internal const string GridZoneSMTPCertificateThumbprintPropertyName = "GridZoneSMTPCertificateThumbprint";

	internal const string GridZoneSMTPOverrideEnvelopeSenderPropertyName = "GridZoneSMTPOverrideEnvelopeSender";

	internal const string ExchangeAutodiscoverDomainPropertyName = "ExchangeAutodiscoverDomain";

	private const string AllowPoundPercentFarmInitSettingName = "AllowSpecialCharactersInFileFolderNames";

	private const string TAG_BlockedFileType = "blockedFileType";

	internal const string VERSION_FOLDER_STRING = "16";

	internal const string PREVIOUS_VERSION_FOLDER_STRING = "14";

	internal const string LAYOUTS_PATH = "template\\layouts";

	private const string WPRESOURCES_PATH = "wpresources";

	private const string APPBROWSERS_PATH = "App_Browsers";

	internal const string RESOURCES_PATH = "App_GlobalResources";

	internal const string RESOURCES_CONFIG_PATH = "resources";

	private const string BIN_PATH = "bin";

	private const string BROWSERS_CONFIG_PATH = "browsers";

	internal const string APPBIN_PATH = "_app_bin";

	private const string USER_BIN_SVC_URL = "_vti_bin";

	private const string USER_WPRESOURCES_URL = "_wpresources";

	internal const string GLOBALASAX_FILENAME = "\\global.asax";

	internal const string UserToken = "[%userid%]";

	internal const string SSCPageRelativeUrl = "/_layouts/15/SelfServiceCreate.aspx";

	internal const string SCSignupPageRelativeUrl = "/_layouts/15/scsignup.aspx";

	internal const string StartProjectWebTemplate = "STS#0";

	internal const string Property_Office365PortalUrl = "Office365PortalUrl";

	private const string m_BackupHostHeader = "WHostHeader{0}";

	private const string m_BackupHostHeaderPort = "WHostHeader{0}Port";

	internal static readonly Guid SpoMarkerFeatureId = new Guid("69FEDCE4-714A-4ed7-A79D-F1437E2111F7");

	internal static readonly Regex OutboundMailCertificateThumbprintValidator = new Regex("^[0-9A-F]{40}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[Persisted]
	private int s_PingProcessDelay = 90000;

	[Persisted]
	private string s_PingTimeAvailable = "";

	[Persisted]
	private string s_PingWarmupPage;

	[Persisted]
	private bool m_RequireContactForSelfServiceSiteCreation;

	[Persisted]
	private int m_StorageMetricsProcessingDuration = 30;

	[Persisted]
	private bool m_EventHandlersEnabled;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_SendLoginCredentialsByEmail = true;

	[Persisted]
	private SPBasePermissions m_RightsMask = SPBasePermissions.FullMask;

	[Persisted]
	private SPBasePermissions m_ApplicationPrincipalMaxRights = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPContentDatabaseCollection m_ContentDatabases;

	[Persisted]
	private bool m_SelfServiceSiteCreationEnabled;

	[Persisted]
	private bool m_SelfServiceSiteCreationOnlineEnabled;

	[Persisted]
	private SiteCreationUserExperienceVersion m_SiteCreationUserExperienceVersion;

	[Persisted]
	private bool m_ShowNewGroupMenuItem;

	[Persisted]
	private bool m_ShowStartASiteMenuItem;

	[Persisted]
	private string m_SelfServiceSiteCustomFormUrl;

	[Persisted]
	private bool m_SelfServiceCreateIndividualSite;

	[Persisted]
	private string m_SelfServiceCreationManagedPath;

	[Persisted]
	private string m_SelfServiceCreationAlternateUrl;

	[Persisted]
	private string m_SelfServiceCreationParentSiteUrl;

	[Persisted]
	private string m_SelfServiceCreationQuotaTemplate;

	[Persisted]
	private SPFormDigestSettings m_FormDigestSettings;

	[Persisted]
	private SPHttpStrictTransportSecuritySettings m_HttpStrictTransportSecuritySettings;

	[Persisted]
	private bool m_PresenceEnabled = true;

	[Persisted]
	private bool m_AllowContributorsToEditScriptableParts;

	[Persisted]
	private bool m_allowCustomMarkupInCalculatedField;

	[Persisted]
	private bool m_customMarkupInCalculatedFieldDisabled = true;

	[Persisted]
	private bool m_AllowPartToPartCommunication = true;

	[Persisted]
	private bool m_AllowAccessToWebPartCatalog = true;

	[Persisted]
	private SPMimeTypeSet m_AllowedInlineDownloadedMimeTypes;

	[Persisted]
	private Dictionary<SPMimeMappingKey, string> m_MimeTypeDictionary;

	[Persisted]
	private SPBrowserFileHandling m_BrowserFileHandling = SPBrowserFileHandling.Strict;

	[Persisted]
	private Collection<string> m_BlockedFileExtensions;

	private volatile SPFileExtensionsCollection m_InternalBlockedFileExtensions;

	private object m_BlockedFileExtensionsLockObject = new object();

	[Persisted]
	private Collection<string> m_DefaultBlockedViewAuditFileExtensions;

	private volatile SPFileExtensionsCollection m_InternalBlockedViewAuditFileExtensions;

	private object m_BlockedViewAuditFileExtensionsLockObject = new object();

	[Persisted]
	private List<string> m_WebFileExtensions;

	private volatile SPFileExtensionsCollection m_InternalWebFileExtensions;

	private object m_WebFileExtensionLockObject = new object();

	[Persisted]
	private Collection<string> m_FileSavePostProcessExtensions;

	private volatile SPFileExtensionsCollection m_InternalFileSavePostProcessExtensions;

	private object m_FileSavePostProcessExtensionsLockObject = new object();

	[Persisted]
	private Collection<string> m_BlockedAspNetExtensions;

	private volatile SPFileExtensionsCollection m_InternalBlockedAspNetExtensions;

	private object m_BlockedAspNetExtensionsLockObject = new object();

	[Persisted]
	private int m_DaysToShowNewIndicator = 2;

	[Persisted]
	private int m_MaximumFileSize = 10240;

	[Persisted]
	private int m_MaxAuditLogTrimmingRetention = SPConstants.DefaultMaxAuditLogTrimmingRetention;

	[Persisted]
	private bool m_TrimAuditLogEnforced = true;

	[Persisted]
	private bool m_ListViewAuditEnabled;

	[Persisted]
	private SPMaxFileSizeDictionary m_MaxSizePerExtension;

	[Persisted]
	private bool m_AllowPoundPercentInPath = true;

	[Persisted]
	private bool m_UseLatestDatabaseSchema;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_ViewStateValidationKey;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_ViewStateDecryptionKey;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_DefaultTimeZone;

	[Persisted]
	private int m_CascadeDeleteTimeoutMultiplier = 120;

	[Persisted]
	private int m_CascadeDeleteMaximumItemLimit = 1000;

	[Persisted]
	private SPDataRetrievalProvider m_DataRetrievalProvider;

	private WebPartConfiguration m_WebPartConfiguration;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPOutboundMailServiceInstance m_OutboundMailServiceInstance;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_OutboundMailCodePage;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_OutboundMailPort;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_OutboundMailEnableSsl;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_OutboundMailEnableSslInitialized;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OutboundMailUserName;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private byte[] m_OutboundMailPassword;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OutboundMailCertificateThumbprint;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_OutboundMailOverrideEnvelopeSender;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_OutboundMailOverrideEnvelopeSenderInitialized;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OutboundMailSenderAddress;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OutboundMailReplyToAddress;

	[Persisted]
	private bool m_SharingEmailUseSharePoint2016Templates;

	[Persisted]
	private bool m_SharingEmailUseSharePoint2016TemplatesInitialized;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPOutboundMobileServiceAccount m_OutboundMmsServiceAccount;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPOutboundMobileServiceAccount m_OutboundSmsServiceAccount;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_IncomingEmailServerAddress;

	[Persisted]
	private SPUrlZone m_ExternalUrlZone;

	[Persisted]
	private bool m_ExternalUrlZoneInitialized;

	[Persisted]
	private int m_ChangeLogRetentionPeriod = 120;

	[Persisted]
	private bool m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;

	[Persisted]
	private int m_EventLogRetentionPeriod = 14;

	[Persisted]
	private bool m_ChangeLogExpirationEnabled;

	[Persisted]
	private bool m_AlertsEnabled;

	[Persisted]
	private bool m_AlertsLimited;

	[Persisted]
	private int m_AlertsMaximum;

	[Persisted]
	private int m_AlertsMaximumQuerySet;

	[Persisted]
	private bool m_useExternalUrlZoneForAlerts = true;

	[Persisted]
	private string m_DefaultQuotaTemplate;

	[Persisted]
	private bool m_SendUnusedSiteCollectionNotifications;

	[Persisted]
	private bool m_AutomaticallyDeleteUnusedSiteCollections;

	[Persisted]
	private int m_UnusedSiteNotificationPeriod;

	[Persisted]
	private int m_UnusedSiteNotificationsBeforeDeletion;

	[Persisted]
	private bool m_InheritDataRetrievalSettings;

	[Persisted]
	private bool m_RecycleBinEnabled = true;

	[Persisted]
	private bool m_RecycleBinCleanupEnabled = true;

	[Persisted]
	private int m_RecycleBinRetentionPeriod = 30;

	[Persisted]
	private int m_SecondStageRecycleBinQuota = 50;

	[Persisted]
	private bool m_ScopeConnectionsToSiteGroup;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OfficialFileUrl;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_OfficialFileName;

	[Persisted]
	private Collection<SPOfficialFileHost> m_OfficialFileHosts;

	[Persisted]
	private bool m_fDocTransformsEnabled;

	[Persisted]
	private string m_DocTransformsSchedule = "every 1 minutes between 0 and 59";

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Guid m_DocTransformsLoadBalancerServerId = Guid.Empty;

	[Persisted]
	private SPPrefixCollection m_Prefixes;

	[Persisted]
	internal Dictionary<int, int> m_UrlZoneFlags;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	internal Dictionary<int, SPPolicyCollection> m_SecurityPolicies;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	internal SPPolicyRoleCollection m_SecurityPolicyRoles;

	internal bool m_bDisablePolicyLogging;

	private bool m_bSecurityPolicyChanged;

	[Persisted]
	private bool m_SyndicationEnabled = true;

	[Persisted]
	private bool m_bUserDefinedWorkflowsEnabled = true;

	[Persisted]
	private bool m_bEmailToNoPermissionWorkflowUsers = true;

	[Persisted]
	private bool m_bExternalWorkflowUsersEnabled;

	[Persisted]
	private bool m_bSharePointDesignerEnabled = true;

	[Persisted]
	private bool m_bDetachFromTemplateEnabled = true;

	[Persisted]
	private bool m_bMasterPageAndLayoutPageCustomizationEnabled = true;

	[Persisted]
	private bool m_bURLStructureVisibilityEnabled = true;

	[Persisted]
	private bool m_bSharepoint2010WorkflowsEnabled = true;

	[Persisted]
	private string m_RequiredDesignerVersion = "15.0.0.0";

	[Persisted]
	private string m_DesignerDownloadUrl = "https://go.microsoft.com/fwlink/?LinkId=328584";

	[Persisted]
	private bool m_bCreateDeclarativeWorkflowEnabled = true;

	[Persisted]
	private bool m_bSavePublishDeclarativeWorkflowEnabled = true;

	[Persisted]
	private bool m_bSaveDeclarativeWorkflowAsTemplateEnabled = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Dictionary<SPUrlZone, SPIisSettings> m_IisSettings;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPApplicationPool m_ApplicationPool;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPAlternateUrlCollection m_AlternateUrlCollection;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private SPAppDomainCollection m_AppDomainCollection;

	private SPJobDefinitionCollection m_JobDefinitions;

	private string m_FormerAppPoolUsername;

	private bool m_IsAppPoolPasswordSet;

	[Persisted]
	private bool m_safeCheckSensitiveProperty = true;

	private static SPVolatileCache<Guid, SPWebApplication> s_AlternateUrlCache;

	private static bool? s_IsSpo = null;

	[Persisted]
	private Collection<SPWebConfigModification> m_WebConfigModifications;

	[Persisted]
	private bool m_ForceseekEnabled = true;

	[Persisted]
	private bool m_CrossDomainPhotosEnabled;

	[Persisted]
	private bool m_UserPhotoImportEnabled;

	[Persisted]
	private bool m_UserPhotoOnlineImportEnabled;

	[Persisted]
	private double m_UserPhotoExpiration = 72.0;

	[Persisted]
	private double m_UserPhotoErrorExpiration = 6.0;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_FileNotFoundPage;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_isAdministrationWebApplication;

	[Persisted]
	private SPPeoplePickerSettings m_PeoplePickerSettings;

	[Persisted]
	private bool m_MetaWeblogEnabled = true;

	[Persisted]
	private bool m_MetaWeblogAuthenticationEnabled;

	[Persisted]
	private bool m_MasterPageReferenceEnabled = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Dictionary<SPCustomPage, string> m_LayoutsMappedPaths;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Dictionary<SPCustomPage, SPVersionedPagePaths> m_VersionedLayoutsMappedPaths;

	private Dictionary<string, SPCustomPage> m_ReverseLookupMappedPaths;

	private Dictionary<string, KeyValuePair<SPCustomPage, int>> m_VersionedReverseLookupMappedPaths;

	[Persisted]
	private SPClientCallableSettings m_ClientCallableSettings;

	[Persisted]
	private SPServiceApplicationProxyGroup m_ServiceApplicationProxyGroup;

	private bool m_ServiceApplicationProxyGroupUpdated;

	[Persisted]
	private bool m_ClaimsAuthenticationEnabled;

	[Persisted]
	private List<string> m_EnabledClaimProviders;

	[Persisted]
	private bool m_AllowSilverlightPrompt = true;

	[Persisted]
	protected bool m_BrowserCEIPEnabled;

	[Persisted]
	private bool m_AllowAnalyticsCookieForAnonymousUsers;

	[Persisted]
	private bool m_AlwaysProcessDocuments;

	[Persisted]
	private bool m_DisableCoauthoring;

	[Persisted]
	private int m_MaxVersionsToReturnToClient = 500;

	[Persisted]
	private bool m_RenderingFromMetainfoEnabled = true;

	[Persisted]
	private bool m_CellStorageWebServiceEnabled = true;

	[Persisted]
	private Dictionary<SPUrlZone, List<Uri>> m_siteDataServers;

	[Persisted]
	private string m_WorkflowConfigurationSettings;

	[Persisted]
	private bool m_AllowHighCharacterListFolderNames;

	[Persisted]
	private bool m_AllowSelfServiceUpgrade = true;

	[Persisted]
	private uint m_UpgradeReminderDelay = 30u;

	[Persisted]
	private string m_UpgradeMaintenanceLink;

	[Persisted]
	private string m_ReadOnlyMaintenanceLink;

	[Persisted]
	private string m_CompatibilityRangeString = SPCompatibilityRange.DefaultCompatibilityRange.Serialize();

	private SPCompatibilityRange m_CompatibilityRange;

	[Persisted]
	private Guid m_userSettingsProviderIdentifier = Guid.Empty;

	[Persisted]
	private int m_EvalSitesRetentionDays = 31;

	[Persisted]
	private long m_evalSiteSelfCreationLimitMB = 20480L;

	[Persisted]
	private SPUserResourceTrackingSettings m_rtsPerUser;

	[Persisted]
	private SPUserResourceTrackingSettings2 m_rtsPerUser2;

	[Persisted]
	private SPAppResourceTrackingSettings m_rtsPerApp;

	[Persisted]
	private SPWorkflowResourceTrackingSettings m_rtsPerWF;

	[Persisted]
	private SPAnonymousResourceTrackingSettings m_rtsPerAnonymous;

	[Persisted]
	private SPSiteSubscriptionResourceTrackingSettings m_rtsPerSiteSubscription;

	[Persisted]
	private SPSiteResourceTrackingSettings m_rtsPerSite;

	[Persisted]
	private SPDatabaseResourceTrackingSettings m_rtsPerDatabase;

	[Persisted]
	private SPServerResourceTrackingSettings m_rtsPerServer;

	[Persisted]
	private int m_AMSIBodyScanMode;

	[Persisted]
	private Dictionary<string, int> m_AMSIExcludedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	[Persisted]
	private Dictionary<string, int> m_AMSITargetedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	[Persisted]
	private bool m_sendSiteUpgradeEmails = true;

	[Persisted]
	private int m_customAppErrorLimit = 5000;

	[Persisted]
	private string m_suiteBarBrandingElementHtml = "<div class=\"ms-core-brandingText\">SharePoint</div>";

	[Persisted]
	private string m_suiteNavBrandingLogoNavigationUrl;

	[Persisted]
	private string m_suiteNavBrandingLogoTitle;

	[Persisted]
	private string m_suiteNavBrandingLogoUrl;

	[Persisted]
	private string m_suiteNavBrandingText;

	[Persisted]
	private int m_userDefinedWorkflowMaximumComplexity = 7000;

	[Persisted]
	private bool m_blockMalformedXOMLWorkflows = true;

	private static string PropertyBagPrefix = "WebApplicationProperty_";

	[Persisted]
	private bool m_blockNewContentDatabaseWhenMounting;

	[Persisted]
	private string m_appUserAclString;

	private SPAcl<SPAppUserRights> m_appUserAcl;

	[Persisted]
	private uint m_syncSiteProvisioningThrottle = 2u;

	[Persisted]
	private uint m_syncSiteProvisioningWaitTime = 5u;

	[Persisted]
	private uint m_syncSiteProvisioningDBThrottle;

	[Persisted]
	private bool m_blockGrooveSyncClient;

	private bool m_IsPrebaked;

	[Persisted]
	private TimeSpan m_MaxPreAuthorizedAccessUrlTimeToLive = new TimeSpan(48, 0, 0);

	[Persisted]
	private int m_MaxAutoShrinkTargetSizeMB = 102400;

	[Persisted]
	private int m_MinAutoShrinkDBFreeSizeMB = 25600;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_SecurityWebPartDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private static string s_UrlFixUpPropertyName = "Microsoft.SharePoint.Administration.UrlFixupArray";

	private static readonly string[] s_OLEDB_Providers = new string[5] { "DB2OLEDB", "IBMDADB2", "MSDAORA", "OraOLEDB.Oracle", "SQLOLEDB" };

	internal static readonly string WEB_CONFIG_PATH = "16\\config";

	internal static readonly string USER_LAYOUTS_PATH = "16\\template\\layouts";

	internal static readonly string TEMPLATE_XML_PATH = "16\\template\\xml";

	internal static readonly string TEMPLATE_SITETEMPLATES_PATH = "16\\template\\sitetemplates";

	internal static readonly string COMPMGR_PATH = "16\\CompMgr";

	internal static readonly string USER_LAYOUTS_PREVIOUS_PATH = "14\\template\\layouts";

	internal static readonly string WEB_CONFIG_NAME = "\\web.config";

	private static readonly string WEB_CONFIG_NAME_LAYOUTS = "\\layoutsweb.config";

	private static readonly string WEB_CONFIG_NAME_WEBRESOURCES = "\\appwpresweb.config";

	internal static readonly string LAYOUTS_SITEMAP_NAME = "layouts.sitemap";

	private static Guid s_ContextWebApplicationId = Guid.Empty;

	private static bool s_ContextWebApplicationInitialized = false;

	private bool m_CanSelectForBackup;

	private bool m_CanSelectForRestore;

	private int g_WaitOfflineStatus = 10000;

	protected internal virtual string[] DatabaseRoles => new string[2] { "RootContent", "Content" };

	internal bool IsPrebaked
	{
		get
		{
			bool flag = base.Farm.InitializationSettings.GetValueOrDefault("Deployment_TargetEnvironment", string.Empty).Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase);
			m_IsPrebaked = base.Farm.InitializationSettings.GetValueOrDefault("IsPrebakedEnabled", defaultValue: false) && flag;
			return m_IsPrebaked;
		}
	}

	private Dictionary<string, string> Details => m_Details.Value;

	private Dictionary<string, string> SecurityWebPartDetails => m_SecurityWebPartDetails.Value;

	public Dictionary<SPUrlZone, List<Uri>> SiteDataServers
	{
		get
		{
			if (m_siteDataServers == null)
			{
				m_siteDataServers = new Dictionary<SPUrlZone, List<Uri>>();
			}
			return m_siteDataServers;
		}
	}

	public Dictionary<SPUrlZone, SPIisSettings> IisSettings => m_IisSettings;

	public SPApplicationPool ApplicationPool
	{
		get
		{
			return m_ApplicationPool;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (base.WasCreated)
			{
				if (m_FormerAppPoolUsername == null && m_ApplicationPool != null)
				{
					m_FormerAppPoolUsername = m_ApplicationPool.Username;
				}
				m_IsAppPoolPasswordSet = true;
			}
			m_ApplicationPool = value;
		}
	}

	public SPWebService WebService => base.Parent as SPWebService;

	public SPAlternateUrlCollection AlternateUrls => m_AlternateUrlCollection;

	internal SPAppDomainCollection AppDomains
	{
		get
		{
			if (m_AppDomainCollection == null)
			{
				m_AppDomainCollection = new SPAppDomainCollection(this);
			}
			return m_AppDomainCollection;
		}
	}

	public bool SafeCheckSensitiveProperty
	{
		get
		{
			return m_safeCheckSensitiveProperty;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_safeCheckSensitiveProperty = value;
		}
	}

	public bool AlwaysProcessDocuments
	{
		get
		{
			return m_AlwaysProcessDocuments;
		}
		set
		{
			m_AlwaysProcessDocuments = value;
		}
	}

	protected virtual DirectoryInfo[] LocalPaths
	{
		get
		{
			List<DirectoryInfo> list = new List<DirectoryInfo>();
			foreach (SPIisWebSite localIisWebSite in GetLocalIisWebSites())
			{
				using (localIisWebSite)
				{
					list.Add(localIisWebSite.GetRootVirtualDirectoryPhysicalPath());
				}
			}
			return list.ToArray();
		}
	}

	public virtual string DefaultServerComment => SPConstants.AllUnassignedWebSiteHostName;

	public Collection<SPWebConfigModification> WebConfigModifications => m_WebConfigModifications;

	public override string TypeName => SPResource.GetString("WebApplicationTypeName");

	public SPContentDatabaseCollection ContentDatabases => m_ContentDatabases;

	public bool PolicyLoggingEnabled
	{
		get
		{
			return !m_bDisablePolicyLogging;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bDisablePolicyLogging = !value;
		}
	}

	public bool SelfServiceSiteCreationEnabled
	{
		get
		{
			return m_SelfServiceSiteCreationEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SelfServiceSiteCreationEnabled = value;
		}
	}

	public bool SelfServiceSiteCreationOnlineEnabled
	{
		get
		{
			return m_SelfServiceSiteCreationOnlineEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SelfServiceSiteCreationOnlineEnabled = value;
		}
	}

	public SiteCreationUserExperienceVersion SiteCreationUserExperienceVersion
	{
		get
		{
			return m_SiteCreationUserExperienceVersion;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SiteCreationUserExperienceVersion = value;
		}
	}

	public bool ShowNewGroupMenuItem
	{
		get
		{
			return m_ShowNewGroupMenuItem;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ShowNewGroupMenuItem = value;
		}
	}

	public bool ShowStartASiteMenuItem
	{
		get
		{
			return m_ShowStartASiteMenuItem;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ShowStartASiteMenuItem = value;
		}
	}

	public string SelfServiceSiteCustomFormUrl
	{
		get
		{
			return m_SelfServiceSiteCustomFormUrl;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			Uri result = null;
			if (!string.IsNullOrEmpty(value))
			{
				if (Uri.TryCreate(value, UriKind.Absolute, out result))
				{
					if (!string.Equals(result.Scheme, "http", StringComparison.OrdinalIgnoreCase) && !string.Equals(result.Scheme, "https", StringComparison.OrdinalIgnoreCase))
					{
						throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat"));
					}
				}
				else if (!Uri.TryCreate(value, UriKind.Relative, out result) || !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat"));
				}
			}
			m_SelfServiceSiteCustomFormUrl = value;
		}
	}

	public bool SelfServiceCreateIndividualSite
	{
		get
		{
			return m_SelfServiceCreateIndividualSite;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			m_SelfServiceCreateIndividualSite = value;
		}
	}

	public string SelfServiceCreationManagedPath
	{
		get
		{
			return m_SelfServiceCreationManagedPath;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			m_SelfServiceCreationManagedPath = value;
		}
	}

	public string SelfServiceCreationAlternateUrl
	{
		get
		{
			return m_SelfServiceCreationAlternateUrl;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			m_SelfServiceCreationAlternateUrl = value;
		}
	}

	public string SelfServiceCreationParentSiteUrl
	{
		get
		{
			return m_SelfServiceCreationParentSiteUrl;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			if (value != null)
			{
				Uri result = null;
				if (!Uri.TryCreate(value, UriKind.Relative, out result) || !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					throw new UriFormatException(SPResource.GetString("AlternateUrlInvalidFormat"));
				}
			}
			m_SelfServiceCreationParentSiteUrl = value;
		}
	}

	public string SelfServiceCreationQuotaTemplate
	{
		get
		{
			return m_SelfServiceCreationQuotaTemplate;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
			}
			m_SelfServiceCreationQuotaTemplate = value;
		}
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool IsPaired { get; set; }

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool CanMigrate => false;

	public SPFeatureCollection Features => new SPFeatureCollection(this);

	public int PingProcessDelay
	{
		get
		{
			return s_PingProcessDelay;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			s_PingProcessDelay = value;
		}
	}

	public string PingTimeAvailable
	{
		get
		{
			return s_PingTimeAvailable;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			s_PingTimeAvailable = value;
		}
	}

	public string PingWarmupPage
	{
		get
		{
			return s_PingWarmupPage;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			s_PingWarmupPage = value;
		}
	}

	internal static bool IsSpo
	{
		get
		{
			if (!s_IsSpo.HasValue)
			{
				s_IsSpo = SPGlobal.IsSPO;
			}
			return s_IsSpo.Value;
		}
	}

	public TimeSpan EventLogRetentionPeriod
	{
		get
		{
			return new TimeSpan(m_EventLogRetentionPeriod, 0, 0, 0);
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_EventLogRetentionPeriod = value.Days;
		}
	}

	public TimeSpan ChangeLogRetentionPeriod
	{
		get
		{
			return new TimeSpan(m_ChangeLogRetentionPeriod, 0, 0, 0);
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ChangeLogRetentionPeriod = value.Days;
		}
	}

	public bool DocumentLibraryCalloutOfficeWebAppPreviewersDisabled
	{
		get
		{
			return m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;
		}
		set
		{
			m_DocumentLibraryCalloutOfficeWebAppPreviewersDisabled = value;
		}
	}

	public bool ChangeLogExpirationEnabled
	{
		get
		{
			return m_ChangeLogExpirationEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ChangeLogExpirationEnabled = value;
		}
	}

	public bool AlertsEnabled
	{
		get
		{
			return m_AlertsEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AlertsEnabled = value;
		}
	}

	public bool AlertsLimited
	{
		get
		{
			return m_AlertsLimited;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AlertsLimited = value;
		}
	}

	public int AlertsMaximum
	{
		get
		{
			return m_AlertsMaximum;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AlertsMaximum = value;
		}
	}

	public bool UseExternalUrlZoneForAlerts
	{
		get
		{
			return m_useExternalUrlZoneForAlerts;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_useExternalUrlZoneForAlerts = value;
		}
	}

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

	public uint MaxItemsPerThrottledOperation
	{
		get
		{
			return LargeListThrottleSettings.MaximumResultSet;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.MaximumResultSet = value;
		}
	}

	internal uint MaxItemsPerFieldIndexOperation
	{
		get
		{
			uint maxItemsPerThrottledOperation = MaxItemsPerThrottledOperation;
			uint val = 5000u;
			return Math.Max(4 * Math.Min(maxItemsPerThrottledOperation, val), maxItemsPerThrottledOperation);
		}
	}

	public uint MaxItemsPerThrottledOperationWarningLevel
	{
		get
		{
			return LargeListThrottleSettings.WarningLevelItems;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.WarningLevelItems = value;
		}
	}

	public uint MaxItemsPerThrottledOperationOverride
	{
		get
		{
			return LargeListThrottleSettings.MaximumResultSetOverride;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.MaximumResultSetOverride = value;
		}
	}

	public bool AllowOMCodeOverrideThrottleSettings
	{
		get
		{
			return LargeListThrottleSettings.AllowOMOverride;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.AllowOMOverride = value;
		}
	}

	public bool UnthrottledPrivilegedOperationWindowEnabled
	{
		get
		{
			return LargeListThrottleSettings.UnthrottledWindowEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.UnthrottledWindowEnabled = value;
		}
	}

	public uint MaxQueryLookupFields
	{
		get
		{
			return LargeListThrottleSettings.MaximumQueryLookupFields;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.MaximumQueryLookupFields = value;
		}
	}

	[Obsolete("MaxListItemRowStorage is obsolete.")]
	public uint MaxListItemRowStorage
	{
		get
		{
			return 1u;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
		}
	}

	public uint MaxUniquePermScopesPerList
	{
		get
		{
			return LargeListThrottleSettings.MaxUniquePermScopesPerList;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.MaxUniquePermScopesPerList = value;
		}
	}

	public uint DailyStartUnthrottledPrivilegedOperationsHour
	{
		get
		{
			uint num = 0u;
			if (DefaultTimeZone > 0)
			{
				SPTimeZone zone = new SPTimeZone((ushort)DefaultTimeZone);
				return LargeListThrottleSettings.StartHourInTimeZone(zone);
			}
			return LargeListThrottleSettings.StartHourInTimeZone(TimeZone.CurrentTimeZone);
		}
		set
		{
			if (value > 23)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowHourOutOfRange"));
			}
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (DefaultTimeZone > 0)
			{
				SPTimeZone zone = new SPTimeZone((ushort)DefaultTimeZone);
				uint minute = LargeListThrottleSettings.StartMinuteInTimeZone(zone);
				LargeListThrottleSettings.SetValues(value, minute, LargeListThrottleSettings.DurationHour, zone);
			}
			else
			{
				TimeZone currentTimeZone = TimeZone.CurrentTimeZone;
				uint minute2 = LargeListThrottleSettings.StartMinuteInTimeZone(currentTimeZone);
				LargeListThrottleSettings.SetValues(value, minute2, LargeListThrottleSettings.DurationHour, currentTimeZone);
			}
		}
	}

	public uint DailyStartUnthrottledPrivilegedOperationsMinute
	{
		get
		{
			uint num = 0u;
			if (DefaultTimeZone >= 0)
			{
				SPTimeZone zone = new SPTimeZone((ushort)DefaultTimeZone);
				return LargeListThrottleSettings.StartMinuteInTimeZone(zone);
			}
			return LargeListThrottleSettings.StartMinuteInTimeZone(TimeZone.CurrentTimeZone);
		}
		set
		{
			if (value > 59)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowMinuteOutOfRange"));
			}
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (DefaultTimeZone > 0)
			{
				SPTimeZone zone = new SPTimeZone((ushort)DefaultTimeZone);
				uint hour = LargeListThrottleSettings.StartHourInTimeZone(zone);
				LargeListThrottleSettings.SetValues(hour, value, LargeListThrottleSettings.DurationHour, zone);
			}
			else
			{
				TimeZone currentTimeZone = TimeZone.CurrentTimeZone;
				uint hour2 = LargeListThrottleSettings.StartHourInTimeZone(currentTimeZone);
				LargeListThrottleSettings.SetValues(hour2, value, LargeListThrottleSettings.DurationHour, currentTimeZone);
			}
		}
	}

	public uint DailyUnthrottledPrivilegedOperationsDuration
	{
		get
		{
			return LargeListThrottleSettings.DurationHour;
		}
		set
		{
			if (value > 24)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowDurationOutOfRange"));
			}
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			LargeListThrottleSettings.DurationHour = value;
		}
	}

	public int CascadeDeleteTimeoutMultiplier
	{
		get
		{
			return m_CascadeDeleteTimeoutMultiplier;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_CascadeDeleteTimeoutMultiplier = value;
		}
	}

	public int CascadeDeleteMaximumItemLimit
	{
		get
		{
			return m_CascadeDeleteMaximumItemLimit;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_CascadeDeleteMaximumItemLimit = value;
		}
	}

	public int AlertsMaximumQuerySet
	{
		get
		{
			return m_AlertsMaximumQuerySet;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AlertsMaximumQuerySet = value;
		}
	}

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

	[Obsolete("This property has no effect.  Remove all callers.")]
	public uint AlertFlags
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public string DefaultQuotaTemplate
	{
		get
		{
			return m_DefaultQuotaTemplate;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_DefaultQuotaTemplate != value)
			{
				m_DefaultQuotaTemplate = value;
				Details["DefaultQuotaTemplate"] = value;
			}
		}
	}

	public bool SendUnusedSiteCollectionNotifications
	{
		get
		{
			return m_SendUnusedSiteCollectionNotifications;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SendUnusedSiteCollectionNotifications = value;
		}
	}

	public bool AutomaticallyDeleteUnusedSiteCollections
	{
		get
		{
			return m_AutomaticallyDeleteUnusedSiteCollections;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AutomaticallyDeleteUnusedSiteCollections = value;
		}
	}

	public TimeSpan UnusedSiteNotificationPeriod
	{
		get
		{
			return new TimeSpan(m_UnusedSiteNotificationPeriod, 0, 0, 0);
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value.TotalDays < 30.0 || value.TotalDays > 365.0)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("NotifyAfterOutOfRange"));
			}
			m_UnusedSiteNotificationPeriod = value.Days;
		}
	}

	public int UnusedSiteNotificationsBeforeDeletion
	{
		get
		{
			return m_UnusedSiteNotificationsBeforeDeletion;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			SPJobDefinition value2 = JobDefinitions.GetValue<SPDeadSiteDeleteJobDefinition>("job-dead-site-delete");
			if (value2 == null)
			{
				if (value < 2 || value > 168)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				m_UnusedSiteNotificationsBeforeDeletion = value;
			}
			else if (SPUtilityInternal.StsStartsWith(value2.Recurrence, "daily"))
			{
				if (value < 28 || value > 168)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("DailyNotificationsOutOfRange"));
				}
				m_UnusedSiteNotificationsBeforeDeletion = value;
			}
			else if (SPUtilityInternal.StsStartsWith(value2.Recurrence, "weekly"))
			{
				if (value < 4 || value > 24)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("WeeklyNotificationsOutOfRange"));
				}
				m_UnusedSiteNotificationsBeforeDeletion = value;
			}
			else if (SPUtilityInternal.StsStartsWith(value2.Recurrence, "monthly"))
			{
				if (value < 2 || value > 6)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("MonthlyNotificationsOutOfRange"));
				}
				m_UnusedSiteNotificationsBeforeDeletion = value;
			}
			else
			{
				if (value < 2 || value > 168)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				m_UnusedSiteNotificationsBeforeDeletion = value;
			}
		}
	}

	public SPFormDigestSettings FormDigestSettings
	{
		get
		{
			SPFormDigestSettings sPFormDigestSettings = m_FormDigestSettings;
			if (sPFormDigestSettings == null)
			{
				sPFormDigestSettings = (m_FormDigestSettings = new SPFormDigestSettings());
				m_FormDigestSettings.m_ContainingObject = this;
			}
			return sPFormDigestSettings;
		}
	}

	public SPHttpStrictTransportSecuritySettings HttpStrictTransportSecuritySettings
	{
		get
		{
			SPHttpStrictTransportSecuritySettings sPHttpStrictTransportSecuritySettings = m_HttpStrictTransportSecuritySettings;
			if (sPHttpStrictTransportSecuritySettings == null)
			{
				sPHttpStrictTransportSecuritySettings = (m_HttpStrictTransportSecuritySettings = new SPHttpStrictTransportSecuritySettings(this));
			}
			return sPHttpStrictTransportSecuritySettings;
		}
	}

	public SPWnsConfigurationSettings WnsConfigurationSettings
	{
		get
		{
			SPWnsConfigurationSettings sPWnsConfigurationSettings = GetChild<SPWnsConfigurationSettings>("Wns Configuration Settings");
			if (sPWnsConfigurationSettings == null)
			{
				sPWnsConfigurationSettings = new SPWnsConfigurationSettings("Wns Configuration Settings", this);
			}
			return sPWnsConfigurationSettings;
		}
	}

	public bool RequireContactForSelfServiceSiteCreation
	{
		get
		{
			return m_RequireContactForSelfServiceSiteCreation;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_RequireContactForSelfServiceSiteCreation = value;
		}
	}

	public int StorageMetricsProcessingDuration
	{
		get
		{
			return m_StorageMetricsProcessingDuration;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_StorageMetricsProcessingDuration = value;
		}
	}

	[Obsolete("Use V3 style events")]
	public bool EventHandlersEnabled
	{
		get
		{
			return m_EventHandlersEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_EventHandlersEnabled = value;
		}
	}

	public bool SendLoginCredentialsByEmail
	{
		get
		{
			return m_SendLoginCredentialsByEmail;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SendLoginCredentialsByEmail = value;
		}
	}

	public SPBasePermissions RightsMask
	{
		get
		{
			return m_RightsMask;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_RightsMask != value)
			{
				Details["SecurityPolicyChanged"] = "true";
				m_bSecurityPolicyChanged = true;
			}
			m_RightsMask = value;
		}
	}

	public SPBasePermissions ApplicationPrincipalMaxRights
	{
		get
		{
			return m_ApplicationPrincipalMaxRights;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ApplicationPrincipalMaxRights = value;
		}
	}

	public SPSiteCollection Sites => new SPSiteCollection(this, SPUrlZone.Default);

	public SPDataRetrievalProvider DataRetrievalProvider => m_DataRetrievalProvider;

	public bool PresenceEnabled
	{
		get
		{
			return m_PresenceEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_PresenceEnabled = value;
		}
	}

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

	public bool AllowContributorsToEditScriptableParts
	{
		get
		{
			return m_AllowContributorsToEditScriptableParts;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_AllowContributorsToEditScriptableParts != value)
			{
				m_AllowContributorsToEditScriptableParts = value;
				SecurityWebPartDetails["AllowContributorsToEditScriptableParts"] = Convert.ToString(value);
			}
		}
	}

	public bool CustomMarkupInCalculatedFieldDisabled
	{
		get
		{
			return m_customMarkupInCalculatedFieldDisabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_customMarkupInCalculatedFieldDisabled != value)
			{
				m_customMarkupInCalculatedFieldDisabled = value;
			}
		}
	}

	public bool AllowCustomMarkupInCalculatedField
	{
		get
		{
			return m_allowCustomMarkupInCalculatedField;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_allowCustomMarkupInCalculatedField != value)
			{
				m_allowCustomMarkupInCalculatedField = value;
			}
		}
	}

	public bool AllowPartToPartCommunication
	{
		get
		{
			return m_AllowPartToPartCommunication;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_AllowPartToPartCommunication != value)
			{
				m_AllowPartToPartCommunication = value;
				SecurityWebPartDetails["AllowPartToPartCommunication"] = Convert.ToString(value);
			}
		}
	}

	public bool AllowAccessToWebPartCatalog
	{
		get
		{
			return m_AllowAccessToWebPartCatalog;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_AllowAccessToWebPartCatalog != value)
			{
				m_AllowAccessToWebPartCatalog = value;
				SecurityWebPartDetails["AllowAccessToWebPartCatalog"] = Convert.ToString(value);
			}
		}
	}

	public ICollection<string> AllowedInlineDownloadedMimeTypes
	{
		get
		{
			if (m_AllowedInlineDownloadedMimeTypes == null)
			{
				m_AllowedInlineDownloadedMimeTypes = SPMimeTypeSet.GetDefaultAllowedInlineDownloadedMimeTypes();
			}
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				return m_AllowedInlineDownloadedMimeTypes.AsReadOnly();
			}
			return m_AllowedInlineDownloadedMimeTypes;
		}
	}

	public SPMimeMappingCollection MimeMappings
	{
		get
		{
			if (m_MimeTypeDictionary == null)
			{
				m_MimeTypeDictionary = SPMimeMappingCollection.GetDefaultMimeMappings();
			}
			return new SPMimeMappingCollection(m_MimeTypeDictionary, !base.Farm.CurrentUserIsAdministrator());
		}
	}

	public Collection<string> BlockedFileExtensions => InternalBlockedFileExtensions;

	public bool? SharingEmailUseSharePoint2016Templates
	{
		get
		{
			if (m_SharingEmailUseSharePoint2016TemplatesInitialized)
			{
				return m_SharingEmailUseSharePoint2016Templates;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.SharingEmailUseSharePoint2016Templates;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!value.HasValue)
			{
				m_SharingEmailUseSharePoint2016TemplatesInitialized = false;
				return;
			}
			m_SharingEmailUseSharePoint2016TemplatesInitialized = true;
			m_SharingEmailUseSharePoint2016Templates = value.Value;
		}
	}

	internal SPFileExtensionsCollection InternalBlockedFileExtensions
	{
		get
		{
			if (m_InternalBlockedFileExtensions == null)
			{
				lock (m_BlockedFileExtensionsLockObject)
				{
					if (m_InternalBlockedFileExtensions == null)
					{
						m_InternalBlockedFileExtensions = new SPFileExtensionsCollection(m_BlockedFileExtensions, writeRequireFarmAdmin: true);
					}
				}
			}
			return m_InternalBlockedFileExtensions;
		}
		set
		{
			lock (m_BlockedFileExtensionsLockObject)
			{
				m_InternalBlockedFileExtensions = value;
			}
		}
	}

	public Collection<string> BlockedViewAuditFileExtensions => InternalBlockedViewAuditFileExtensions;

	internal SPFileExtensionsCollection InternalBlockedViewAuditFileExtensions
	{
		get
		{
			if (m_InternalBlockedViewAuditFileExtensions == null)
			{
				lock (m_BlockedViewAuditFileExtensionsLockObject)
				{
					if (m_InternalBlockedViewAuditFileExtensions == null)
					{
						if (m_DefaultBlockedViewAuditFileExtensions == null)
						{
							m_DefaultBlockedViewAuditFileExtensions = InitializeBlockedViewAuditFileExtensions();
						}
						m_InternalBlockedViewAuditFileExtensions = new SPFileExtensionsCollection(m_DefaultBlockedViewAuditFileExtensions, writeRequireFarmAdmin: true);
					}
				}
			}
			return m_InternalBlockedViewAuditFileExtensions;
		}
		set
		{
			lock (m_BlockedViewAuditFileExtensionsLockObject)
			{
				m_InternalBlockedViewAuditFileExtensions = value;
			}
		}
	}

	public Collection<string> WebFileExtensions => InternalWebFileExtensions;

	internal SPFileExtensionsCollection InternalWebFileExtensions
	{
		get
		{
			if (m_InternalWebFileExtensions == null)
			{
				lock (m_WebFileExtensionLockObject)
				{
					if (m_InternalWebFileExtensions == null)
					{
						if (m_WebFileExtensions == null)
						{
							m_WebFileExtensions = SPFileExtensionUtil.GetDefaultWebFileExtensionList();
						}
						m_InternalWebFileExtensions = new SPFileExtensionsCollection(m_WebFileExtensions, writeRequireFarmAdmin: true);
					}
				}
			}
			return m_InternalWebFileExtensions;
		}
	}

	public Collection<string> FileSavePostProcessExtensions => InternalFileSavePostProcessExtensions;

	internal SPFileExtensionsCollection InternalFileSavePostProcessExtensions
	{
		get
		{
			if (m_InternalFileSavePostProcessExtensions == null)
			{
				lock (m_FileSavePostProcessExtensionsLockObject)
				{
					if (m_InternalFileSavePostProcessExtensions == null)
					{
						if (m_FileSavePostProcessExtensions == null)
						{
							m_FileSavePostProcessExtensions = new Collection<string>();
						}
						m_InternalFileSavePostProcessExtensions = new SPFileExtensionsCollection(m_FileSavePostProcessExtensions, writeRequireFarmAdmin: true);
					}
				}
			}
			return m_InternalFileSavePostProcessExtensions;
		}
	}

	public ICollection<string> BlockedAspNetExtensions => InternalBlockedAspNetExtensions;

	internal SPFileExtensionsCollection InternalBlockedAspNetExtensions
	{
		get
		{
			if (m_InternalBlockedAspNetExtensions == null)
			{
				lock (m_BlockedAspNetExtensionsLockObject)
				{
					if (m_InternalBlockedAspNetExtensions == null)
					{
						if (m_BlockedAspNetExtensions == null)
						{
							m_BlockedAspNetExtensions = InitializeBlockedAspNetExtensions();
						}
						m_InternalBlockedAspNetExtensions = new SPFileExtensionsCollection(m_BlockedAspNetExtensions, writeRequireFarmAdmin: true);
					}
				}
			}
			return m_InternalBlockedAspNetExtensions;
		}
	}

	public bool AllowSpecialCharactersInFileFolderNames
	{
		get
		{
			return m_AllowPoundPercentInPath;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AllowPoundPercentInPath = value;
		}
	}

	public SPBrowserFileHandling BrowserFileHandling
	{
		get
		{
			return m_BrowserFileHandling;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_BrowserFileHandling = value;
		}
	}

	public int DaysToShowNewIndicator
	{
		get
		{
			return m_DaysToShowNewIndicator;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_DaysToShowNewIndicator = value;
		}
	}

	public int MaximumFileSize
	{
		get
		{
			return m_MaximumFileSize;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value < 0)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
			}
			m_MaximumFileSize = value;
		}
	}

	public int MaxAuditLogTrimmingRetention
	{
		get
		{
			return m_MaxAuditLogTrimmingRetention;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value < 0)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
			}
			m_MaxAuditLogTrimmingRetention = value;
		}
	}

	public bool TrimAuditLogEnforced
	{
		get
		{
			return m_TrimAuditLogEnforced;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_TrimAuditLogEnforced = value;
		}
	}

	public bool ListViewAuditEnabled
	{
		get
		{
			return m_ListViewAuditEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_ListViewAuditEnabled = value;
		}
	}

	[Obsolete("MaximumFileSizePerExtension is not supported in the current version of SharePoint. Call MaximumFileSize instead.")]
	public IDictionary<string, int> MaximumFileSizePerExtension => m_MaxSizePerExtension;

	public SPOutboundMailServiceInstance OutboundMailServiceInstance
	{
		get
		{
			if (m_OutboundMailServiceInstance != null)
			{
				return m_OutboundMailServiceInstance;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailServiceInstance;
			}
			return null;
		}
		set
		{
			SetOutboundMailServiceInstance(value, isRestore: false);
		}
	}

	public string OutboundMailSenderAddress
	{
		get
		{
			if (m_OutboundMailSenderAddress != null)
			{
				return m_OutboundMailSenderAddress;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailSenderAddress;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OutboundMailSenderAddress = value;
		}
	}

	public string OutboundMailReplyToAddress
	{
		get
		{
			if (m_OutboundMailReplyToAddress != null)
			{
				return m_OutboundMailReplyToAddress;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailReplyToAddress;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OutboundMailReplyToAddress = value;
		}
	}

	public int OutboundMailCodePage
	{
		get
		{
			if (m_OutboundMailCodePage != 0)
			{
				return m_OutboundMailCodePage;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailCodePage;
			}
			return 0;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OutboundMailCodePage = value;
		}
	}

	public int OutboundMailPort
	{
		get
		{
			if (m_OutboundMailPort != 0)
			{
				return m_OutboundMailPort;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailPort;
			}
			return 0;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OutboundMailPort = value;
		}
	}

	public bool? OutboundMailEnableSsl
	{
		get
		{
			if (m_OutboundMailEnableSslInitialized)
			{
				return m_OutboundMailEnableSsl;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailEnableSsl;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!value.HasValue)
			{
				m_OutboundMailEnableSslInitialized = false;
				return;
			}
			m_OutboundMailEnableSslInitialized = true;
			m_OutboundMailEnableSsl = value.Value;
		}
	}

	public string OutboundMailUserName
	{
		get
		{
			if (m_OutboundMailServiceInstance != null || m_OutboundMailSenderAddress != null || m_OutboundMailReplyToAddress != null)
			{
				return m_OutboundMailUserName;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailUserName;
			}
			return null;
		}
		private set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OutboundMailSmtpAuthentication))
			{
				m_OutboundMailUserName = value;
			}
		}
	}

	public SecureString OutboundMailPassword
	{
		get
		{
			if ((m_OutboundMailServiceInstance != null || m_OutboundMailSenderAddress != null || m_OutboundMailReplyToAddress != null) && m_OutboundMailPassword != null)
			{
				try
				{
					return SPCredentialManager.DecryptWithApplicationCredentialKey(m_OutboundMailPassword);
				}
				catch
				{
					ULS.SendTraceTag(35399823u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Can't retrieve the SMTP password for the \"{0}\" web application. The application credential key wasn't found on the local server or it doesn't match the application credential key originally used to encrypt the SMTP password.", DisplayName);
					throw new InvalidOperationException(SPResource.GetString("OutboundMailPasswordDecryptionFailure") + Environment.NewLine + Environment.NewLine + SPResource.GetString("OutboundMailPasswordApplicationCredentialKeyInstructions", "Set-SPApplicationCredentialKey"));
				}
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailPassword;
			}
			return null;
		}
		private set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OutboundMailSmtpAuthentication))
			{
				return;
			}
			if (value != null)
			{
				try
				{
					m_OutboundMailPassword = SPCredentialManager.EncryptWithApplicationCredentialKey(value);
					return;
				}
				catch
				{
					ULS.SendTraceTag(35399824u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Unexpected, "Can't store the SMTP password for the \"{0}\" web application. The application credential key wasn't found on the local server or there was an encryption error.", DisplayName);
					throw new InvalidOperationException(SPResource.GetString("OutboundMailPasswordEncryptionFailure") + Environment.NewLine + Environment.NewLine + SPResource.GetString("OutboundMailPasswordApplicationCredentialKeyInstructions", "Set-SPApplicationCredentialKey"));
				}
			}
			m_OutboundMailPassword = null;
		}
	}

	public string OutboundMailCertificateThumbprint
	{
		get
		{
			if (m_OutboundMailCertificateThumbprint != null)
			{
				return m_OutboundMailCertificateThumbprint;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailCertificateThumbprint;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value != null && !OutboundMailCertificateThumbprintValidator.IsMatch(value))
			{
				throw new ArgumentException(SPResource.GetString("WebApplicationOutboundMailInvalidCertificateThumbprint"), "value");
			}
			m_OutboundMailCertificateThumbprint = value;
		}
	}

	public bool? OutboundMailOverrideEnvelopeSender
	{
		get
		{
			if (m_OutboundMailOverrideEnvelopeSenderInitialized)
			{
				return m_OutboundMailOverrideEnvelopeSender;
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMailOverrideEnvelopeSender;
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!value.HasValue)
			{
				m_OutboundMailOverrideEnvelopeSenderInitialized = false;
				return;
			}
			m_OutboundMailOverrideEnvelopeSenderInitialized = true;
			m_OutboundMailOverrideEnvelopeSender = value.Value;
		}
	}

	public SPMobileMessagingAccount OutboundMmsServiceAccount
	{
		get
		{
			if (m_OutboundMmsServiceAccount != null)
			{
				return new SPMobileMessagingAccount(m_OutboundMmsServiceAccount);
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundMmsServiceAccount;
			}
			return null;
		}
	}

	public SPMobileMessagingAccount OutboundSmsServiceAccount
	{
		get
		{
			if (m_OutboundSmsServiceAccount != null)
			{
				return new SPMobileMessagingAccount(m_OutboundSmsServiceAccount);
			}
			if (GetType() != typeof(SPAdministrationWebApplication))
			{
				return SPAdministrationWebApplication.Local.OutboundSmsServiceAccount;
			}
			return null;
		}
	}

	public string IncomingEmailServerAddress
	{
		get
		{
			return m_IncomingEmailServerAddress;
		}
		set
		{
			m_IncomingEmailServerAddress = value;
		}
	}

	public SPUrlZone? ExternalUrlZone
	{
		get
		{
			if (!m_ExternalUrlZoneInitialized)
			{
				return null;
			}
			return m_ExternalUrlZone;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!value.HasValue)
			{
				m_ExternalUrlZoneInitialized = false;
				return;
			}
			m_ExternalUrlZoneInitialized = true;
			m_ExternalUrlZone = value.Value;
		}
	}

	public SPPolicyCollection Policies => m_SecurityPolicies[-1];

	public SPPolicyRoleCollection PolicyRoles => m_SecurityPolicyRoles;

	internal WebPartConfiguration WebPartConfiguration
	{
		get
		{
			return m_WebPartConfiguration;
		}
		set
		{
			m_WebPartConfiguration = value;
		}
	}

	public int DefaultTimeZone
	{
		get
		{
			return m_DefaultTimeZone;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_DefaultTimeZone != value)
			{
				m_DefaultTimeZone = value;
				Details["DefaultTimeZone"] = Convert.ToString(value);
			}
		}
	}

	public bool InheritDataRetrievalSettings
	{
		get
		{
			return m_InheritDataRetrievalSettings;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value && GetType() == typeof(SPAdministrationWebApplication))
			{
				throw new InvalidOperationException(SPResource.GetString("AdminApplicationNoSelfInherit"));
			}
			m_InheritDataRetrievalSettings = value;
		}
	}

	internal string ViewStateValidationKey
	{
		get
		{
			return m_ViewStateValidationKey;
		}
		set
		{
			m_ViewStateValidationKey = value;
		}
	}

	internal string ViewStateDecryptionKey
	{
		get
		{
			return m_ViewStateDecryptionKey;
		}
		set
		{
			m_ViewStateDecryptionKey = value;
		}
	}

	public bool RecycleBinEnabled
	{
		get
		{
			return m_RecycleBinEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_RecycleBinEnabled == value)
			{
				return;
			}
			if (!value)
			{
				for (int i = 0; i < Sites.Count; i++)
				{
					using SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(Sites[i]);
					sPSiteAdministration.RecycleBinDeleteAll();
				}
			}
			m_RecycleBinEnabled = value;
		}
	}

	public bool RecycleBinCleanupEnabled
	{
		get
		{
			return m_RecycleBinCleanupEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_RecycleBinCleanupEnabled = value;
		}
	}

	public int RecycleBinRetentionPeriod
	{
		get
		{
			return m_RecycleBinRetentionPeriod;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value <= 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RecycleBinRetentionPeriod = value;
		}
	}

	public int SecondStageRecycleBinQuota
	{
		get
		{
			return m_SecondStageRecycleBinQuota;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value < 0 || value > 500)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (m_SecondStageRecycleBinQuota > 0 && value == 0)
			{
				foreach (SPSite site in Sites)
				{
					site.RecycleBin.DeleteAllSecondStageItems();
				}
			}
			m_SecondStageRecycleBinQuota = value;
		}
	}

	public Uri OfficialFileUrl
	{
		get
		{
			string officialFileUrl = m_OfficialFileUrl;
			if (string.IsNullOrEmpty(officialFileUrl))
			{
				officialFileUrl = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm).m_OfficialFileUrl;
			}
			if (!string.IsNullOrEmpty(officialFileUrl))
			{
				return new Uri(officialFileUrl);
			}
			return null;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OfficialFileUrl = ((value == null) ? null : value.AbsoluteUri);
		}
	}

	public string OfficialFileName
	{
		get
		{
			string officialFileName = m_OfficialFileName;
			if (string.IsNullOrEmpty(officialFileName))
			{
				officialFileName = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm).m_OfficialFileName;
			}
			return officialFileName;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_OfficialFileName = value;
		}
	}

	public Collection<SPOfficialFileHost> OfficialFileHosts
	{
		get
		{
			if (m_OfficialFileHosts == null)
			{
				m_OfficialFileHosts = new Collection<SPOfficialFileHost>();
			}
			return m_OfficialFileHosts;
		}
	}

	public bool ScopeExternalConnectionsToSiteSubscriptions
	{
		get
		{
			if (!m_ScopeConnectionsToSiteGroup)
			{
				return base.Farm.FeatureDefinitions[SpoMarkerFeatureId] != null;
			}
			return true;
		}
		set
		{
			m_ScopeConnectionsToSiteGroup = value;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public bool DocumentConversionsEnabled
	{
		get
		{
			return m_fDocTransformsEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			try
			{
				SPWssDocConversionsWIJD sPWssDocConversionsWIJD = JobDefinitions.GetValue<SPWssDocConversionsWIJD>(SPWssDocConversionsWIJD.DefaultName);
				if (value)
				{
					if (sPWssDocConversionsWIJD == null)
					{
						sPWssDocConversionsWIJD = new SPWssDocConversionsWIJD(this);
					}
					sPWssDocConversionsWIJD.Schedule = SPSchedule.FromString(m_DocTransformsSchedule);
					sPWssDocConversionsWIJD.Update();
				}
				else if (sPWssDocConversionsWIJD != null)
				{
					sPWssDocConversionsWIJD.Delete();
				}
			}
			catch (ArgumentException)
			{
			}
			m_fDocTransformsEnabled = value;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public string DocumentConversionsLoadBalancerUrl
	{
		get
		{
			if (DocumentConversionsLoadBalancerServerId == Guid.Empty)
			{
				return string.Empty;
			}
			SPServer value = base.Farm.Servers.GetValue<SPServer>(DocumentConversionsLoadBalancerServerId);
			if (value != null)
			{
				foreach (SPServiceInstance serviceInstance in value.ServiceInstances)
				{
					SPLoadBalancerServiceInstance sPLoadBalancerServiceInstance = serviceInstance as SPLoadBalancerServiceInstance;
					if (sPLoadBalancerServiceInstance != null && sPLoadBalancerServiceInstance.Server.Id == DocumentConversionsLoadBalancerServerId)
					{
						return sPLoadBalancerServiceInstance.Url;
					}
				}
			}
			return string.Empty;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public string DocumentConversionsSchedule
	{
		get
		{
			return m_DocTransformsSchedule;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_DocTransformsSchedule = value;
			try
			{
				SPWssDocConversionsWIJD value2 = JobDefinitions.GetValue<SPWssDocConversionsWIJD>(SPWssDocConversionsWIJD.DefaultName);
				if (value2 != null)
				{
					value2.Schedule = SPSchedule.FromString(m_DocTransformsSchedule);
					value2.Update();
				}
			}
			catch (ArgumentException)
			{
			}
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public Guid DocumentConversionsLoadBalancerServerId
	{
		get
		{
			return m_DocTransformsLoadBalancerServerId;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_DocTransformsLoadBalancerServerId = value;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public SPDocumentConverterCollection DocumentConverters => new SPDocumentConverterCollection(this);

	public SPPrefixCollection Prefixes => m_Prefixes;

	public bool SyndicationEnabled
	{
		get
		{
			return m_SyndicationEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SyndicationEnabled = value;
		}
	}

	public bool UserDefinedWorkflowsEnabled
	{
		get
		{
			if (SharePoint2010WorkflowsEnabled)
			{
				return m_bUserDefinedWorkflowsEnabled;
			}
			return false;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bUserDefinedWorkflowsEnabled = value;
		}
	}

	public bool SharePoint2010WorkflowsEnabled
	{
		get
		{
			return m_bSharepoint2010WorkflowsEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bSharepoint2010WorkflowsEnabled = value;
		}
	}

	public bool EmailToNoPermissionWorkflowParticipantsEnabled
	{
		get
		{
			return m_bEmailToNoPermissionWorkflowUsers;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bEmailToNoPermissionWorkflowUsers = value;
		}
	}

	public bool ExternalWorkflowParticipantsEnabled
	{
		get
		{
			return m_bExternalWorkflowUsersEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bExternalWorkflowUsersEnabled = value;
		}
	}

	public uint? UserDefinedWorkflowMaximumComplexity
	{
		get
		{
			if (m_userDefinedWorkflowMaximumComplexity < 0)
			{
				return null;
			}
			return Convert.ToUInt32(m_userDefinedWorkflowMaximumComplexity);
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (!value.HasValue)
			{
				m_userDefinedWorkflowMaximumComplexity = -1;
			}
			else
			{
				m_userDefinedWorkflowMaximumComplexity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
		}
	}

	internal bool BlockMalformedXOMLWorkflows
	{
		get
		{
			return m_blockMalformedXOMLWorkflows;
		}
		set
		{
			m_blockMalformedXOMLWorkflows = value;
		}
	}

	public bool BlockNewContentDatabaseWhenMounting
	{
		get
		{
			return m_blockNewContentDatabaseWhenMounting;
		}
		set
		{
			m_blockNewContentDatabaseWhenMounting = value;
		}
	}

	public bool AllowDesigner
	{
		get
		{
			return m_bSharePointDesignerEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bSharePointDesignerEnabled = value;
		}
	}

	public bool AllowRevertFromTemplate
	{
		get
		{
			return m_bDetachFromTemplateEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bDetachFromTemplateEnabled = value;
		}
	}

	public bool AllowMasterPageEditing
	{
		get
		{
			return m_bMasterPageAndLayoutPageCustomizationEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bMasterPageAndLayoutPageCustomizationEnabled = value;
		}
	}

	public bool ShowURLStructure
	{
		get
		{
			return m_bURLStructureVisibilityEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bURLStructureVisibilityEnabled = value;
		}
	}

	public string RequiredDesignerVersion
	{
		get
		{
			return m_RequiredDesignerVersion;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_RequiredDesignerVersion = value;
		}
	}

	public string DesignerDownloadUrl
	{
		get
		{
			return m_DesignerDownloadUrl;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_DesignerDownloadUrl = value;
		}
	}

	public bool AllowCreateDeclarativeWorkflow
	{
		get
		{
			if (m_bCreateDeclarativeWorkflowEnabled)
			{
				return SharePoint2010WorkflowsEnabled;
			}
			return false;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator() || !SharePoint2010WorkflowsEnabled)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bCreateDeclarativeWorkflowEnabled = value;
		}
	}

	public bool AllowSavePublishDeclarativeWorkflow
	{
		get
		{
			if (m_bSavePublishDeclarativeWorkflowEnabled)
			{
				return SharePoint2010WorkflowsEnabled;
			}
			return false;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator() || !SharePoint2010WorkflowsEnabled)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bSavePublishDeclarativeWorkflowEnabled = value;
		}
	}

	public bool AllowSaveDeclarativeWorkflowAsTemplate
	{
		get
		{
			if (m_bSaveDeclarativeWorkflowAsTemplateEnabled)
			{
				return SharePoint2010WorkflowsEnabled;
			}
			return false;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator() || !SharePoint2010WorkflowsEnabled)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bSaveDeclarativeWorkflowAsTemplateEnabled = value;
		}
	}

	public SPJobDefinitionCollection JobDefinitions
	{
		get
		{
			SPJobDefinitionCollection sPJobDefinitionCollection = m_JobDefinitions;
			if (sPJobDefinitionCollection == null)
			{
				sPJobDefinitionCollection = (m_JobDefinitions = new SPJobDefinitionCollection(this));
			}
			return sPJobDefinitionCollection;
		}
	}

	public SPRunningJobCollection RunningJobs => new SPRunningJobCollection(this);

	public IEnumerable<SPJobHistory> JobHistoryEntries => new SPJobHistoryEntries(this);

	public bool ForceseekEnabled
	{
		get
		{
			return m_ForceseekEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_ForceseekEnabled = value;
		}
	}

	public bool CrossDomainPhotosEnabled
	{
		get
		{
			return m_CrossDomainPhotosEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_CrossDomainPhotosEnabled = value;
		}
	}

	public bool UserPhotoImportEnabled
	{
		get
		{
			return m_UserPhotoImportEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_UserPhotoImportEnabled = value;
		}
	}

	public bool UserPhotoOnlineImportEnabled
	{
		get
		{
			return m_UserPhotoOnlineImportEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_UserPhotoOnlineImportEnabled = value;
		}
	}

	public double UserPhotoExpiration
	{
		get
		{
			return m_UserPhotoExpiration;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_UserPhotoExpiration = value;
		}
	}

	public double UserPhotoErrorExpiration
	{
		get
		{
			return m_UserPhotoErrorExpiration;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString(CultureInfo.InvariantCulture, "AccessDenied"));
			}
			m_UserPhotoErrorExpiration = value;
		}
	}

	public string FileNotFoundPage
	{
		get
		{
			return m_FileNotFoundPage;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_FileNotFoundPage = value;
		}
	}

	public virtual bool IsAdministrationWebApplication
	{
		get
		{
			return m_isAdministrationWebApplication;
		}
		set
		{
			m_isAdministrationWebApplication = value;
		}
	}

	public SPPeoplePickerSettings PeoplePickerSettings
	{
		get
		{
			SPPeoplePickerSettings sPPeoplePickerSettings = m_PeoplePickerSettings;
			if (sPPeoplePickerSettings == null)
			{
				sPPeoplePickerSettings = (m_PeoplePickerSettings = new SPPeoplePickerSettings());
			}
			return sPPeoplePickerSettings;
		}
	}

	public bool MetaWeblogEnabled
	{
		get
		{
			return m_MetaWeblogEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MetaWeblogEnabled = value;
		}
	}

	public bool MetaWeblogAuthenticationEnabled
	{
		get
		{
			return m_MetaWeblogAuthenticationEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MetaWeblogAuthenticationEnabled = value;
		}
	}

	public bool MasterPageReferenceEnabled
	{
		get
		{
			return m_MasterPageReferenceEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MasterPageReferenceEnabled = value;
		}
	}

	public uint SyncSiteProvisioningThrottle
	{
		get
		{
			return m_syncSiteProvisioningThrottle;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_syncSiteProvisioningThrottle = value;
		}
	}

	public uint SyncSiteProvisioningWaitTime
	{
		get
		{
			return m_syncSiteProvisioningWaitTime;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_syncSiteProvisioningWaitTime = value;
		}
	}

	public uint SyncSiteProvisioningDBThrottle
	{
		get
		{
			return m_syncSiteProvisioningDBThrottle;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_syncSiteProvisioningDBThrottle = value;
		}
	}

	internal bool IsEmailServerSet
	{
		get
		{
			SPOutboundMailServiceInstance outboundMailServiceInstance = OutboundMailServiceInstance;
			if (outboundMailServiceInstance != null)
			{
				return !string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address);
			}
			return false;
		}
	}

	internal bool RequestAccessEnabled
	{
		get
		{
			if (IsEmailServerSet)
			{
				return !base.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
			}
			return false;
		}
	}

	public SPClientCallableSettings ClientCallableSettings
	{
		get
		{
			SPClientCallableSettings sPClientCallableSettings = m_ClientCallableSettings;
			if (sPClientCallableSettings == null)
			{
				sPClientCallableSettings = (m_ClientCallableSettings = new SPClientCallableSettings());
			}
			return sPClientCallableSettings;
		}
	}

	internal SPLicenseClaimsManager UserLicenseClaimsManager
	{
		get
		{
			SPLicenseClaimsManager sPLicenseClaimsManager = GetChild<SPLicenseClaimsManager>();
			if (sPLicenseClaimsManager == null)
			{
				ULS.SendTraceTag(1353874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating the SPWebApplication ({0}) default claim to user license manager for SharePoint licenses.", string.IsNullOrEmpty(Name) ? "<No name>" : Name);
				sPLicenseClaimsManager = SPLicenseClaimsManager.EnsureDefaultSettings(this);
			}
			return sPLicenseClaimsManager;
		}
	}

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

	internal SPLargeListThrottleSettings LargeListThrottleSettings
	{
		get
		{
			SPLargeListThrottleSettings sPLargeListThrottleSettings = GetChild<SPLargeListThrottleSettings>();
			if (sPLargeListThrottleSettings == null)
			{
				sPLargeListThrottleSettings = SPLargeListThrottleSettings.EnsureDefaultSettings(this);
			}
			return sPLargeListThrottleSettings;
		}
	}

	public SPSiteUpgradeThrottleSettings SiteUpgradeThrottleSettings
	{
		get
		{
			SPSiteUpgradeThrottleSettings sPSiteUpgradeThrottleSettings = GetChild<SPSiteUpgradeThrottleSettings>();
			if (sPSiteUpgradeThrottleSettings == null)
			{
				sPSiteUpgradeThrottleSettings = SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(this);
			}
			return sPSiteUpgradeThrottleSettings;
		}
	}

	public SPHttpThrottleSettings HttpThrottleSettings => SPHttpThrottleSettings.GetHttpThrottleSettings(this);

	public SPRequestManagementSettings RequestManagementSettings => SPRequestManagementSettings.GetRequestManagementSettings(this);

	public SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
	{
		get
		{
			SPServiceApplicationProxyGroup serviceApplicationProxyGroup = m_ServiceApplicationProxyGroup;
			if (null == serviceApplicationProxyGroup)
			{
				return SPServiceApplicationProxyGroup.GetDefault(base.Farm);
			}
			return serviceApplicationProxyGroup;
		}
		set
		{
			if (ServiceApplicationProxyGroup != value)
			{
				Details["ServiceApplicationProxyGroup"] = ((value != null) ? value.DisplayName : "");
			}
			if (value == SPServiceApplicationProxyGroup.GetDefault(base.Farm))
			{
				m_ServiceApplicationProxyGroup = null;
			}
			else
			{
				m_ServiceApplicationProxyGroup = value;
			}
			m_ServiceApplicationProxyGroupUpdated = true;
		}
	}

	public bool UseClaimsAuthentication
	{
		get
		{
			return m_ClaimsAuthenticationEnabled;
		}
		set
		{
			if (value == m_ClaimsAuthenticationEnabled)
			{
				return;
			}
			if (this is SPAdministrationWebApplication)
			{
				throw new InvalidOperationException();
			}
			m_ClaimsAuthenticationEnabled = value;
			foreach (SPPolicyCollection value2 in m_SecurityPolicies.Values)
			{
				value2.DirtyPolicyCache();
			}
			foreach (SPIisSettings value3 in IisSettings.Values)
			{
				value3.ClaimsAuthenticationEnabled = value;
			}
		}
	}

	public IEnumerable<string> EnabledClaimProviders
	{
		get
		{
			return m_EnabledClaimProviders;
		}
		set
		{
			if (value == null)
			{
				m_EnabledClaimProviders = null;
				return;
			}
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string item in value)
			{
				if (!string.IsNullOrEmpty(item) && local.DoesClaimProviderExist(item))
				{
					hashSet.Add(item);
				}
			}
			m_EnabledClaimProviders = new List<string>(hashSet);
		}
	}

	public override string DisplayName
	{
		get
		{
			if (IsAdministrationWebApplication)
			{
				return DefaultServerComment;
			}
			return base.Name;
		}
	}

	public bool AllowSilverlightPrompt
	{
		get
		{
			return m_AllowSilverlightPrompt;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AllowSilverlightPrompt = value;
		}
	}

	public bool BrowserCEIPEnabled
	{
		get
		{
			return m_BrowserCEIPEnabled;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_BrowserCEIPEnabled = value;
		}
	}

	public bool AllowAnalyticsCookieForAnonymousUsers
	{
		get
		{
			return m_AllowAnalyticsCookieForAnonymousUsers;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AllowAnalyticsCookieForAnonymousUsers = value;
		}
	}

	public bool CellStorageWebServiceEnabled
	{
		get
		{
			return m_CellStorageWebServiceEnabled;
		}
		set
		{
			m_CellStorageWebServiceEnabled = value;
		}
	}

	public SPSiteSubscriptionCollection SiteSubscriptions => new SPSiteSubscriptionCollection(this);

	public static SPWebApplication Context
	{
		get
		{
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException();
			}
			return LookupContextWebApplication();
		}
	}

	public bool DisableCoauthoring
	{
		get
		{
			if (WebService.DisableCoauthoring)
			{
				return true;
			}
			return m_DisableCoauthoring;
		}
		set
		{
			m_DisableCoauthoring = value;
		}
	}

	public bool RenderingFromMetainfoEnabled
	{
		get
		{
			return m_RenderingFromMetainfoEnabled;
		}
		set
		{
			m_RenderingFromMetainfoEnabled = value;
		}
	}

	public bool AllowHighCharacterListFolderNames
	{
		get
		{
			return m_AllowHighCharacterListFolderNames;
		}
		set
		{
			m_AllowHighCharacterListFolderNames = value;
		}
	}

	public SPCompatibilityRange CompatibilityRange
	{
		get
		{
			if (m_CompatibilityRange == null)
			{
				m_CompatibilityRange = new SPCompatibilityRange(m_CompatibilityRangeString);
			}
			return m_CompatibilityRange;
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
			m_CompatibilityRange = value;
			m_CompatibilityRangeString = m_CompatibilityRange.Serialize();
		}
	}

	public bool AllowSelfServiceUpgradeEvaluation
	{
		get
		{
			return m_AllowSelfServiceUpgrade;
		}
		set
		{
			m_AllowSelfServiceUpgrade = value;
		}
	}

	public uint UpgradeReminderDelay
	{
		get
		{
			return m_UpgradeReminderDelay;
		}
		set
		{
			m_UpgradeReminderDelay = value;
		}
	}

	public string UpgradeMaintenanceLink
	{
		get
		{
			return m_UpgradeMaintenanceLink;
		}
		set
		{
			m_UpgradeMaintenanceLink = value;
		}
	}

	public string ReadOnlyMaintenanceLink
	{
		get
		{
			return m_ReadOnlyMaintenanceLink;
		}
		set
		{
			m_ReadOnlyMaintenanceLink = value;
		}
	}

	internal string WorkflowConfigurationSettings => m_WorkflowConfigurationSettings;

	public SPUserSettingsProvider UserSettingsProvider
	{
		get
		{
			return SPUserSettingsProviderManager.Local.GetUserSettingsProvider(m_userSettingsProviderIdentifier);
		}
		set
		{
			if (value != null)
			{
				m_userSettingsProviderIdentifier = value.ProviderIdentifier;
			}
			else
			{
				m_userSettingsProviderIdentifier = Guid.Empty;
			}
		}
	}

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

	public int UpgradeEvalSitesRetentionDays
	{
		get
		{
			return m_EvalSitesRetentionDays;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentException", "UpgradeEvalSitesRetentionDays"));
			}
			m_EvalSitesRetentionDays = value;
		}
	}

	public long MaxSizeForSelfServiceEvalSiteCreationMB
	{
		get
		{
			return m_evalSiteSelfCreationLimitMB;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentException", "MaxEvalSiteSelfCreationSizeMB"));
			}
			m_evalSiteSelfCreationLimitMB = value;
		}
	}

	public bool SendSiteUpgradeEmails
	{
		get
		{
			return m_sendSiteUpgradeEmails;
		}
		set
		{
			m_sendSiteUpgradeEmails = value;
		}
	}

	public int CustomAppErrorLimit
	{
		get
		{
			return m_customAppErrorLimit;
		}
		set
		{
			m_customAppErrorLimit = value;
		}
	}

	internal SPUserResourceTrackingSettings UserResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerUser == null)
			{
				SPUserResourceTrackingSettings rtsPerUser = new SPUserResourceTrackingSettings(base.Farm);
				m_rtsPerUser = rtsPerUser;
			}
			return m_rtsPerUser;
		}
	}

	public SPResourceTrackingSettings UserResourceTrackingSettings => UserResourceTrackingSettingsCore;

	internal SPUserResourceTrackingSettings2 UserResourceTrackingSettingsCore2
	{
		get
		{
			if (m_rtsPerUser2 == null)
			{
				SPUserResourceTrackingSettings2 rtsPerUser = new SPUserResourceTrackingSettings2(base.Farm);
				m_rtsPerUser2 = rtsPerUser;
			}
			return m_rtsPerUser2;
		}
	}

	public SPResourceTrackingSettings UserResourceTrackingSettings2 => UserResourceTrackingSettingsCore2;

	internal SPAppResourceTrackingSettings AppResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerApp == null)
			{
				SPAppResourceTrackingSettings rtsPerApp = SPAppResourceTrackingSettings.CreateDefaultSettings(base.Farm);
				m_rtsPerApp = rtsPerApp;
			}
			return m_rtsPerApp;
		}
	}

	public SPResourceTrackingSettings AppResourceTrackingSettings => AppResourceTrackingSettingsCore;

	internal int MaxVersionsToReturnToClient
	{
		get
		{
			return m_MaxVersionsToReturnToClient;
		}
		set
		{
			m_MaxVersionsToReturnToClient = value;
		}
	}

	internal SPWorkflowResourceTrackingSettings WorkflowResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerWF == null)
			{
				SPWorkflowResourceTrackingSettings sPWorkflowResourceTrackingSettings = new SPWorkflowResourceTrackingSettings(base.Farm);
				Dictionary<SPResourceKind, SPResourceTrackingRuleValue> dictionary = new Dictionary<SPResourceKind, SPResourceTrackingRuleValue>();
				SPResourceTrackingRuleValue value = new SPResourceTrackingRuleValue(15000, 15000);
				dictionary.Add(SPResourceKind.ClientServiceRequestDuration, value);
				sPWorkflowResourceTrackingSettings.Init(TimeSpan.FromMinutes(10.0), 6, dictionary);
				m_rtsPerWF = sPWorkflowResourceTrackingSettings;
			}
			return m_rtsPerWF;
		}
	}

	internal SPAnonymousResourceTrackingSettings AnonymousResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerAnonymous == null)
			{
				SPAnonymousResourceTrackingSettings rtsPerAnonymous = new SPAnonymousResourceTrackingSettings(base.Farm);
				m_rtsPerAnonymous = rtsPerAnonymous;
			}
			return m_rtsPerAnonymous;
		}
	}

	internal SPResourceTrackingSettings WorkflowResourceTrackingSettings => WorkflowResourceTrackingSettingsCore;

	public SPResourceTrackingSettings AnonymousResourceTrackingSettings => AnonymousResourceTrackingSettingsCore;

	internal SPSiteSubscriptionResourceTrackingSettings SiteSubscriptionResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerSiteSubscription == null)
			{
				SPSiteSubscriptionResourceTrackingSettings rtsPerSiteSubscription = new SPSiteSubscriptionResourceTrackingSettings(base.Farm);
				m_rtsPerSiteSubscription = rtsPerSiteSubscription;
			}
			return m_rtsPerSiteSubscription;
		}
	}

	public SPResourceTrackingSettings SiteSubscriptionResourceTrackingSettings => SiteSubscriptionResourceTrackingSettingsCore;

	internal SPSiteResourceTrackingSettings SiteResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerSite == null)
			{
				SPSiteResourceTrackingSettings rtsPerSite = new SPSiteResourceTrackingSettings(base.Farm);
				m_rtsPerSite = rtsPerSite;
			}
			return m_rtsPerSite;
		}
	}

	public SPResourceTrackingSettings SiteResourceTrackingSettings => SiteResourceTrackingSettingsCore;

	internal SPDatabaseResourceTrackingSettings DatabaseResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerDatabase == null)
			{
				SPDatabaseResourceTrackingSettings rtsPerDatabase = new SPDatabaseResourceTrackingSettings(base.Farm);
				m_rtsPerDatabase = rtsPerDatabase;
			}
			return m_rtsPerDatabase;
		}
	}

	internal SPResourceTrackingSettings DatabaseResourceTrackingSettings => DatabaseResourceTrackingSettingsCore;

	internal SPServerResourceTrackingSettings ServerResourceTrackingSettingsCore
	{
		get
		{
			if (m_rtsPerServer == null)
			{
				SPServerResourceTrackingSettings rtsPerServer = new SPServerResourceTrackingSettings(base.Farm);
				m_rtsPerServer = rtsPerServer;
			}
			return m_rtsPerServer;
		}
	}

	internal SPResourceTrackingSettings ServerResourceTrackingSettings => ServerResourceTrackingSettingsCore;

	internal SPSyncClientThrottlingSettings SyncClientThrottlingSettings
	{
		get
		{
			SPSyncClientThrottlingSettings sPSyncClientThrottlingSettings = GetChild<SPSyncClientThrottlingSettings>();
			if (sPSyncClientThrottlingSettings == null)
			{
				sPSyncClientThrottlingSettings = new SPSyncClientThrottlingSettings(this);
			}
			return sPSyncClientThrottlingSettings;
		}
	}

	public long AMSIContentSizeLimit => 1073741824L;

	public Dictionary<string, int> AMSIExcludedEndpoints
	{
		get
		{
			return m_AMSIExcludedEndpoints ?? (m_AMSIExcludedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
		}
		set
		{
			if (value == null || value.Comparer != StringComparer.OrdinalIgnoreCase)
			{
				m_AMSIExcludedEndpoints = new Dictionary<string, int>(value ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				m_AMSIExcludedEndpoints = value;
			}
		}
	}

	public Dictionary<string, int> AMSITargetedEndpoints
	{
		get
		{
			return m_AMSITargetedEndpoints ?? (m_AMSITargetedEndpoints = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
		}
		set
		{
			if (value == null || value.Comparer != StringComparer.OrdinalIgnoreCase)
			{
				m_AMSITargetedEndpoints = new Dictionary<string, int>(value ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				m_AMSITargetedEndpoints = value;
			}
		}
	}

	public int AMSIBodyScanMode
	{
		get
		{
			return m_AMSIBodyScanMode;
		}
		set
		{
			if (value < 0 || value > 2)
			{
				throw new ArgumentOutOfRangeException("AMSIBodyScanMode", value, SPResource.GetString("InvalidArgumentText", "AMSIBodyScanMode"));
			}
			m_AMSIBodyScanMode = value;
		}
	}

	public bool BlockGrooveSyncClient
	{
		get
		{
			return m_blockGrooveSyncClient;
		}
		set
		{
			m_blockGrooveSyncClient = value;
		}
	}

	public string SuiteBarBrandingElementHtml
	{
		get
		{
			return m_suiteBarBrandingElementHtml;
		}
		set
		{
			m_suiteBarBrandingElementHtml = value;
		}
	}

	public string SuiteNavBrandingLogoNavigationUrl
	{
		get
		{
			return m_suiteNavBrandingLogoNavigationUrl;
		}
		set
		{
			m_suiteNavBrandingLogoNavigationUrl = value;
		}
	}

	public string SuiteNavBrandingLogoTitle
	{
		get
		{
			return m_suiteNavBrandingLogoTitle;
		}
		set
		{
			m_suiteNavBrandingLogoTitle = value;
		}
	}

	public string SuiteNavBrandingLogoUrl
	{
		get
		{
			return m_suiteNavBrandingLogoUrl;
		}
		set
		{
			m_suiteNavBrandingLogoUrl = value;
		}
	}

	public string SuiteNavBrandingText
	{
		get
		{
			return m_suiteNavBrandingText;
		}
		set
		{
			m_suiteNavBrandingText = value;
		}
	}

	public bool UseLatestDatabaseSchema
	{
		get
		{
			if (!SPGlobal.IsSPO)
			{
				return true;
			}
			return m_UseLatestDatabaseSchema;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_UseLatestDatabaseSchema = value;
		}
	}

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

	public SPODBSettings ODBSettings
	{
		get
		{
			SPODBSettings sPODBSettings = GetChild<SPODBSettings>();
			if (sPODBSettings == null)
			{
				sPODBSettings = new SPODBSettings(this);
			}
			return sPODBSettings;
		}
	}

	public SPAcl<SPAppUserRights> AppUserAcl
	{
		get
		{
			if (m_appUserAcl == null)
			{
				if (!string.IsNullOrWhiteSpace(m_appUserAclString))
				{
					m_appUserAcl = new SPAcl<SPAppUserRights>(m_appUserAclString);
				}
				else
				{
					m_appUserAcl = new SPAcl<SPAppUserRights>();
				}
			}
			return m_appUserAcl;
		}
	}

	public TimeSpan MaxPreAuthorizedAccessUrlTimeToLive
	{
		get
		{
			return m_MaxPreAuthorizedAccessUrlTimeToLive;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MaxPreAuthorizedAccessUrlTimeToLive = value;
		}
	}

	internal int MaxAutoShrinkTargetSizeMB
	{
		get
		{
			return m_MaxAutoShrinkTargetSizeMB;
		}
		set
		{
			m_MaxAutoShrinkTargetSizeMB = value;
		}
	}

	internal int MinAutoShrinkDBFreeSizeMB
	{
		get
		{
			return m_MinAutoShrinkDBFreeSizeMB;
		}
		set
		{
			m_MinAutoShrinkDBFreeSizeMB = value;
		}
	}

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			if (this is SPAdministrationWebApplication)
			{
				return false;
			}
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
			if (this is SPAdministrationWebApplication)
			{
				return false;
			}
			return m_CanSelectForRestore;
		}
		set
		{
			m_CanSelectForRestore = value;
		}
	}

	public bool CanRenameOnRestore => true;

	public void RenameApplicationPool(string newName)
	{
		SPApplicationPool applicationPool = ApplicationPool;
		ApplicationPool = new SPApplicationPool(newName, WebService);
		ApplicationPool.CurrentIdentityType = applicationPool.CurrentIdentityType;
		if (applicationPool.CurrentIdentityType == IdentityType.SpecificUser)
		{
			ApplicationPool.ManagedAccount = applicationPool.ManagedAccount;
		}
		ApplicationPool.IsCredentialUpdateEnabled = applicationPool.IsCredentialUpdateEnabled;
		ApplicationPool.IsCredentialDeploymentEnabled = applicationPool.IsCredentialDeploymentEnabled;
		ApplicationPool.Update();
		Update();
		ProvisionGlobally();
		SPPersistedDependencyCollection<SPPersistedObject> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPPersistedObject>(applicationPool);
		if (sPPersistedDependencyCollection.Count == 0)
		{
			applicationPool.UnprovisionGlobally();
		}
	}

	private static SPVolatileCache<Guid, SPWebApplication> AcquireAlternateUrlCache(SPFarm farm)
	{
		SPVolatileCache<Guid, SPWebApplication> sPVolatileCache = s_AlternateUrlCache;
		if (sPVolatileCache == null)
		{
			sPVolatileCache = new SPVolatileCache<Guid, SPWebApplication>("Web Application Lookup Cache");
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(farm);
			foreach (SPWebService item in sPWebServiceCollection)
			{
				foreach (SPWebApplication webApplication in item.WebApplications)
				{
					Guid id = webApplication.AlternateUrls.Id;
					sPVolatileCache[id] = webApplication;
				}
			}
			s_AlternateUrlCache = sPVolatileCache;
		}
		return sPVolatileCache;
	}

	public string GetSelfServiceCreationPageUrl(SPWeb contextWeb)
	{
		string empty = string.Empty;
		string selfServiceSiteCustomFormUrl = SelfServiceSiteCustomFormUrl;
		if (string.IsNullOrEmpty(selfServiceSiteCustomFormUrl))
		{
			return SPUrlUtility.CombineUrl(contextWeb.ServerRelativeUrl, "/_layouts/15/SelfServiceCreate.aspx");
		}
		return selfServiceSiteCustomFormUrl;
	}

	private SPFeatureScope GetFeatureScope(Guid featureId, int compatibilityLevel)
	{
		SPFeatureDefinition sPFeatureDefinition = base.Farm.FeatureDefinitions[featureId, compatibilityLevel];
		if (null == sPFeatureDefinition)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", featureId.ToString()));
		}
		SPFeatureScope scope = sPFeatureDefinition.Scope;
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope && SPFeatureScope.WebApplication != scope)
		{
			throw new SPException(SPResource.GetString("FarmScopedFeaturesNotSupported"));
		}
		return scope;
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId, 15);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
		IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId, 15);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
		IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId, 15);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
	{
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope && SPFeatureScope.WebApplication != scope)
		{
			throw new SPException(SPResource.GetString("FarmScopedFeaturesNotSupported"));
		}
		GetFeaturesState state = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebApplicationFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	internal ulong GetMaxFileSizeForExtensionInBytes(string extension)
	{
		int num;
		if (extension != null)
		{
			num = ((!m_MaxSizePerExtension.ContainsKey(extension)) ? m_MaximumFileSize : m_MaxSizePerExtension[extension]);
		}
		else
		{
			num = m_MaximumFileSize;
			foreach (int value in m_MaxSizePerExtension.Values)
			{
				num = Math.Max(value, num);
			}
		}
		return (ulong)((long)num * 1024L * 1024);
	}

	internal void SetOutboundMailServiceInstance(SPOutboundMailServiceInstance instance, bool isRestore)
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			if (isRestore && WindowsIdentity.GetCurrent().User != base.Farm.TimerService.ProcessIdentity.GetCurrentSecurityIdentifier())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		m_OutboundMailServiceInstance = instance;
	}

	public SPPolicyCollection ZonePolicies(SPUrlZone zone)
	{
		return m_SecurityPolicies[(int)zone];
	}

	private void EnsureUrlZoneFlags()
	{
		if (m_UrlZoneFlags == null)
		{
			m_UrlZoneFlags = new Dictionary<int, int>();
		}
	}

	public bool RequireDynamicCanary(SPUrlZone zone)
	{
		EnsureUrlZoneFlags();
		if (m_UrlZoneFlags.ContainsKey((int)zone))
		{
			return (m_UrlZoneFlags[(int)zone] & 1) == 1;
		}
		return false;
	}

	public void SetRequireDynamicCanary(SPUrlZone zone, bool value)
	{
		EnsureUrlZoneFlags();
		if (m_UrlZoneFlags.ContainsKey((int)zone))
		{
			if (value)
			{
				m_UrlZoneFlags[(int)zone] |= 1;
			}
			else
			{
				m_UrlZoneFlags[(int)zone] &= -2;
			}
		}
		else if (value)
		{
			m_UrlZoneFlags[(int)zone] = 1;
		}
	}

	private void InitializeCustomDictionary()
	{
		m_LayoutsMappedPaths = new Dictionary<SPCustomPage, string>();
	}

	private void InitializeVersionedCustomDictionary()
	{
		m_VersionedLayoutsMappedPaths = new Dictionary<SPCustomPage, SPVersionedPagePaths>();
	}

	public bool UpdateMappedPage(SPCustomPage key, string newValue)
	{
		if (!IsSpo)
		{
			return UpdateVersionedMappedPage(key, 15, newValue);
		}
		if (m_LayoutsMappedPaths == null)
		{
			InitializeCustomDictionary();
		}
		if (string.IsNullOrEmpty(newValue) || newValue.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				m_LayoutsMappedPaths[key] = newValue;
			}
			return true;
		}
		return false;
	}

	public bool UpdateVersionedMappedPage(SPCustomPage key, int compatibilityLevel, string newValue)
	{
		if (IsSpo)
		{
			ULS.SendTraceTag(8741659u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UpdateVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
			throw new NotImplementedException();
		}
		bool result = false;
		bool flag = string.IsNullOrEmpty(newValue);
		if (flag)
		{
			newValue = null;
		}
		if (!flag && !Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
		{
			result = false;
		}
		else if (!flag && !Microsoft.SharePoint.Utilities.SPUtility.IsLayoutsUriPathValid(compatibilityLevel, newValue))
		{
			result = false;
		}
		else
		{
			if (m_VersionedLayoutsMappedPaths == null)
			{
				InitializeVersionedCustomDictionary();
			}
			bool flag2 = false;
			bool flag3 = false;
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				flag2 = m_VersionedLayoutsMappedPaths.ContainsKey(key);
				flag3 = flag2 && null != m_VersionedLayoutsMappedPaths[key];
				if (flag)
				{
					if (flag3)
					{
						m_VersionedLayoutsMappedPaths[key].ClearPagePath(compatibilityLevel);
						result = true;
					}
					else
					{
						result = true;
					}
				}
				else
				{
					if (!flag2)
					{
						m_VersionedLayoutsMappedPaths.Add(key, new SPVersionedPagePaths());
					}
					else if (!flag3)
					{
						m_VersionedLayoutsMappedPaths[key] = new SPVersionedPagePaths();
					}
					result = m_VersionedLayoutsMappedPaths[key].SetPagePath(compatibilityLevel, newValue);
				}
			}
		}
		return result;
	}

	public string GetMappedPage(SPCustomPage key)
	{
		string value = null;
		if (!IsSpo)
		{
			value = GetVersionedMappedPage(key, 15);
		}
		else if (m_LayoutsMappedPaths != null)
		{
			using (SPInitializeOnceLock.AcquireReaderLock())
			{
				m_LayoutsMappedPaths.TryGetValue(key, out value);
			}
		}
		return value;
	}

	public string GetVersionedMappedPage(SPCustomPage key, int compatibilityLevel)
	{
		if (IsSpo)
		{
			ULS.SendTraceTag(8741660u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
			throw new NotImplementedException();
		}
		string result = null;
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
		{
			result = null;
		}
		else if (m_VersionedLayoutsMappedPaths != null)
		{
			SPVersionedPagePaths value = null;
			using (SPInitializeOnceLock.AcquireReaderLock())
			{
				if (m_VersionedLayoutsMappedPaths.TryGetValue(key, out value) && value != null)
				{
					result = value.GetPagePath(compatibilityLevel);
				}
			}
		}
		return result;
	}

	public string GetMappedPage(string page)
	{
		if (string.IsNullOrEmpty(page))
		{
			ULS.SendTraceTag(8741661u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetMappedPage called with null or empty input.  Returning 'null'.");
			return null;
		}
		if (!IsSpo)
		{
			return GetVersionedMappedPage(page);
		}
		if (m_ReverseLookupMappedPaths == null)
		{
			PopulateReverseLookupPaths();
		}
		using (SPInitializeOnceLock.AcquireReaderLock())
		{
			if (!m_ReverseLookupMappedPaths.ContainsKey(page.ToUpperInvariant()))
			{
				return null;
			}
		}
		SPCustomPage value;
		using (SPInitializeOnceLock.AcquireReaderLock())
		{
			m_ReverseLookupMappedPaths.TryGetValue(page.ToUpperInvariant(), out value);
		}
		return GetMappedPage(value);
	}

	public string GetVersionedMappedPage(string page)
	{
		if (IsSpo)
		{
			ULS.SendTraceTag(8741662u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The VersionedCustomPages feature is not enabled.");
			throw new NotImplementedException();
		}
		if (string.IsNullOrEmpty(page))
		{
			ULS.SendTraceTag(8741663u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedMappedPage: The page argument is null or empty.");
			return null;
		}
		if (m_VersionedReverseLookupMappedPaths == null)
		{
			PopulateVersionedReverseLookupPaths();
		}
		using (SPInitializeOnceLock.AcquireReaderLock())
		{
			if (!m_VersionedReverseLookupMappedPaths.ContainsKey(page.ToUpperInvariant()))
			{
				return null;
			}
		}
		m_VersionedReverseLookupMappedPaths.TryGetValue(page.ToUpperInvariant(), out var value);
		return GetVersionedMappedPage(value.Key, value.Value);
	}

	public void AddAMSIExcludedEndpoints(string key, int value)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (m_AMSIExcludedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key already exists");
		}
		m_AMSIExcludedEndpoints.Add(key, value);
		Update();
	}

	public void RemoveAMSIExcludedEndpoints(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!m_AMSIExcludedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key not found");
		}
		m_AMSIExcludedEndpoints.Remove(key);
		Update();
	}

	public int GetAMSIExcludedEndpoint(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!m_AMSIExcludedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key not found");
		}
		return m_AMSIExcludedEndpoints[key];
	}

	public bool CheckIsAMSIExcludedEndpoint(string incomingReqPath)
	{
		if (string.IsNullOrEmpty(incomingReqPath))
		{
			throw new ArgumentNullException("incomingReqPath");
		}
		if (m_AMSIExcludedEndpoints.ContainsKey(incomingReqPath) && m_AMSIExcludedEndpoints[incomingReqPath] > 0)
		{
			return true;
		}
		if (CheckContainsEndpointPartially(m_AMSIExcludedEndpoints, incomingReqPath))
		{
			return true;
		}
		return false;
	}

	public void AddAMSITargetedEndpoints(string key, int value)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (m_AMSITargetedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key already exists");
		}
		m_AMSITargetedEndpoints.Add(key, value);
		Update();
	}

	public void RemoveAMSITargetedEndpoints(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!m_AMSITargetedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key not found");
		}
		m_AMSITargetedEndpoints.Remove(key);
		Update();
	}

	public int GetAMSITargetedEndpoint(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!m_AMSITargetedEndpoints.ContainsKey(key))
		{
			throw new ArgumentException("key not found");
		}
		return m_AMSITargetedEndpoints[key];
	}

	public bool CheckIsAMSITargetedEndpoint(string incomingReqPath)
	{
		if (string.IsNullOrEmpty(incomingReqPath))
		{
			throw new ArgumentNullException("incomingReqPath");
		}
		if (m_AMSITargetedEndpoints.ContainsKey(incomingReqPath) && m_AMSITargetedEndpoints[incomingReqPath] > 0)
		{
			return true;
		}
		if (SPConstants.SystemPredefinedTargetedEndpoints.ContainsKey(incomingReqPath) && SPConstants.SystemPredefinedTargetedEndpoints[incomingReqPath] > 0)
		{
			return true;
		}
		if (CheckContainsEndpointPartially(m_AMSITargetedEndpoints, incomingReqPath) || CheckContainsEndpointPartially(SPConstants.SystemPredefinedTargetedEndpoints, incomingReqPath))
		{
			return true;
		}
		return false;
	}

	public bool CheckContainsEndpointPartially(Dictionary<string, int> preconfiguredEndpoints, string incomingReqPath)
	{
		if (preconfiguredEndpoints == null || preconfiguredEndpoints.Count == 0 || string.IsNullOrEmpty(incomingReqPath))
		{
			return false;
		}
		foreach (KeyValuePair<string, int> preconfiguredEndpoint in preconfiguredEndpoints)
		{
			if (ContainsCaseInsensitive(incomingReqPath, preconfiguredEndpoint.Key))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAMSIEndpointRule(string incomingReqPath)
	{
		if (string.IsNullOrEmpty(incomingReqPath))
		{
			throw new ArgumentNullException("incomingReqPath)");
		}
		string incomingReqPath2 = incomingReqPath.Normalize();
		if (AMSIBodyScanMode == 0)
		{
			return false;
		}
		if (AMSIBodyScanMode == 1)
		{
			if (CheckIsAMSITargetedEndpoint(incomingReqPath2))
			{
				return true;
			}
			return false;
		}
		if (AMSIBodyScanMode == 2)
		{
			if (CheckIsAMSIExcludedEndpoint(incomingReqPath2))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	internal bool ContainsCaseInsensitive(string targetString, string substr)
	{
		if (string.IsNullOrEmpty(targetString) || string.IsNullOrEmpty(substr))
		{
			return false;
		}
		return targetString.IndexOf(substr, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public SPWebApplication()
	{
		m_CanSelectForBackup = true;
		m_CanSelectForRestore = true;
	}

	public SPWebApplication(string name, SPWebService service, SPApplicationPool applicationPool)
		: base(name, service)
	{
		m_IisSettings = new Dictionary<SPUrlZone, SPIisSettings>();
		m_ApplicationPool = applicationPool;
		Details["Service"] = service.DisplayName;
		if (applicationPool != null)
		{
			Details["ApplicationPool"] = applicationPool.DisplayName;
		}
		if (service.Name == SPConstants.AdminObjectName)
		{
			m_AlternateUrlCollection = new SPAlternateUrlCollection(SPResource.GetString("CentralAdministrationDisplayName"), service.Farm);
		}
		else
		{
			m_AlternateUrlCollection = new SPAlternateUrlCollection(name, service.Farm);
		}
		m_CanSelectForBackup = true;
		m_CanSelectForRestore = true;
		m_ContentDatabases = new SPContentDatabaseCollection(this);
		m_DataRetrievalProvider = new SPDataRetrievalProvider();
		string[] array = s_OLEDB_Providers;
		foreach (string item in array)
		{
			m_DataRetrievalProvider.OleDbProviders.Add(item);
		}
		m_ViewStateValidationKey = base.Farm.InitializationSettings.GetValueOrDefault(SPFarmInitializationSettings.MachineValidationKey, SPAspConfigurationFile.GenerateRandomMachineKey());
		m_ViewStateDecryptionKey = base.Farm.InitializationSettings.GetValueOrDefault(SPFarmInitializationSettings.MachineDecryptionKey, SPAspConfigurationFile.GenerateRandomMachineKey());
		m_BlockedAspNetExtensions = InitializeBlockedAspNetExtensions();
		m_BlockedFileExtensions = InitializeBlockedFileExtensions();
		m_DefaultBlockedViewAuditFileExtensions = InitializeBlockedViewAuditFileExtensions();
		m_DefaultTimeZone = -1;
		m_ChangeLogExpirationEnabled = true;
		m_AlertsEnabled = true;
		m_AlertsLimited = true;
		m_AlertsMaximum = 500;
		m_AlertsMaximumQuerySet = 1000;
		m_DefaultQuotaTemplate = string.Empty;
		m_HttpStrictTransportSecuritySettings = new SPHttpStrictTransportSecuritySettings(this);
		m_UnusedSiteNotificationPeriod = 90;
		m_UnusedSiteNotificationsBeforeDeletion = 4;
		m_InheritDataRetrievalSettings = true;
		m_Prefixes = new SPPrefixCollection(this);
		m_bDisablePolicyLogging = true;
		m_AppDomainCollection = new SPAppDomainCollection(this);
		m_SecurityPolicyRoles = new SPPolicyRoleCollection(this);
		m_SecurityPolicyRoles.EnsureOutOfTheBoxRoles(createOnly: true);
		m_SecurityPolicies = new Dictionary<int, SPPolicyCollection>();
		EnsureUrlZoneFlags();
		m_SecurityPolicies[-1] = new SPPolicyCollection(this, -1);
		foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
		{
			m_SecurityPolicies[(int)value] = new SPPolicyCollection(this, (int)value);
			m_SecurityPolicies[(int)value].DirtyPolicyCache();
		}
		AddSuperReaderPolicy();
		m_WebConfigModifications = new Collection<SPWebConfigModification>();
		m_ClientCallableSettings = new SPClientCallableSettings();
		if (m_LayoutsMappedPaths == null)
		{
			InitializeCustomDictionary();
		}
		if (m_VersionedLayoutsMappedPaths == null)
		{
			InitializeVersionedCustomDictionary();
		}
		InitMaxFileSizePerExtension();
		m_FileSavePostProcessExtensions = InitializeFileSavePostProcessExtensions();
		m_AllowPoundPercentInPath = base.Farm.InitializationSettings.GetValueOrDefault("AllowSpecialCharactersInFileFolderNames", defaultValue: true);
		SPUserSettingsProviderManager sPUserSettingsProviderManager = (SPUserSettingsProviderManager)base.Farm.GetObject("LocalUserSettingsProviderManager", base.Farm.Id, typeof(SPUserSettingsProviderManager));
		if (sPUserSettingsProviderManager != null)
		{
			List<SPUserSettingsProvider> list = new List<SPUserSettingsProvider>();
			if (sPUserSettingsProviderManager.UserSettingsProviders != null)
			{
				list.AddRange(sPUserSettingsProviderManager.UserSettingsProviders);
			}
			if (list.Count == 1)
			{
				UserSettingsProvider = list[0];
			}
		}
		m_IsUpdate = false;
	}

	internal void InitMaxFileSizePerExtension()
	{
		if (m_MaxSizePerExtension == null)
		{
			m_MaxSizePerExtension = new SPMaxFileSizeDictionary();
		}
	}

	internal static SPWebApplication CreateDefaultInstance(SPWebService service, Guid id, string applicationPoolId, IdentityType identityType, string applicationPoolUsername, SecureString applicationPoolPassword, string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, DirectoryInfo iisRootDirectory, Uri defaultZoneUri, bool iisEnsureNTLM, bool createDatabase, string databaseServer, string databaseName, string databaseUsername, string databasePassword, SPSearchServiceInstance searchServiceInstance, bool autoActivateFeatures)
	{
		SecurityIdentifier sid = identityType switch
		{
			IdentityType.LocalService => new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), 
			IdentityType.LocalSystem => new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), 
			IdentityType.NetworkService => new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), 
			IdentityType.SpecificUser => SPUserUtility.AccountNameToSid(applicationPoolUsername), 
			IdentityType.ApplicationPoolIdentity => null, 
			_ => throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "identityType")), 
		};
		SPProcessAccount sPProcessAccount = null;
		sPProcessAccount = ((!SPUserUtility.VirtualAccountEnabled) ? new SPProcessAccount(sid, applicationPoolPassword) : new SPProcessAccount(identityType, sid, applicationPoolPassword));
		return CreateDefaultInstance(service, id, applicationPoolId, sPProcessAccount, iisServerComment, secureSocketsLayer, iisHostHeader, iisPort, iisAllowAnonymous, iisRootDirectory, defaultZoneUri, iisEnsureNTLM, createDatabase, databaseServer, databaseName, databaseUsername, databasePassword, searchServiceInstance, autoActivateFeatures);
	}

	internal static SPWebApplication CreateDefaultInstance(SPWebService service, Guid id, string applicationPoolId, SPProcessAccount processAccount, string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, DirectoryInfo iisRootDirectory, Uri defaultZoneUri, bool iisEnsureNTLM, bool createDatabase, string databaseServer, string databaseName, string databaseUsername, string databasePassword, SPSearchServiceInstance searchServiceInstance, bool autoActivateFeatures)
	{
		using (new SPMonitoredScope("Web Application Creation: " + iisServerComment, TraceSeverity.High, new SPExecutionTimeCounter(30000u), new SPSqlQueryCounter(), new SPRequestUsageCounter(3)))
		{
			ULS.SendTraceTag(959541606u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the WebApplication, {0}.", iisServerComment);
			ULS.SendTraceTag(959541607u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the server comment, {0}.", iisServerComment);
			SPUtilityInternal.ValidateString(iisServerComment, SPIisWebSite.s_IllegalServerCommentCharacters);
			if (iisHostHeader == null)
			{
				iisHostHeader = string.Empty;
			}
			if (iisRootDirectory != null)
			{
				ULS.SendTraceTag(959541608u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the iis root directory, {0}.", iisRootDirectory);
				SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(service.Farm);
				foreach (SPWebService item in sPWebServiceCollection)
				{
					foreach (SPWebApplication webApplication in item.WebApplications)
					{
						foreach (SPIisSettings value4 in webApplication.IisSettings.Values)
						{
							if (string.Equals(value4.Path.FullName, iisRootDirectory.FullName, StringComparison.CurrentCultureIgnoreCase))
							{
								throw new ArgumentException(SPResource.GetString("IisRootDirectoryInUse", iisRootDirectory.FullName));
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
			ULS.SendTraceTag(959541609u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating the application pool, {0}.", applicationPoolId);
			IdentityType identityType = processAccount.IdentityType;
			switch (identityType)
			{
			case IdentityType.LocalSystem:
			case IdentityType.LocalService:
				throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount"));
			case IdentityType.NetworkService:
				throw new ArgumentException(SPResource.GetString("NetworkServiceCannotBeApplicationPoolAccount"));
			default:
			{
				string text = processAccount.LookupName();
				if (identityType == IdentityType.SpecificUser && !string.IsNullOrEmpty(text))
				{
					processAccount.ValidateLogonAccount();
				}
				SPUtilityInternal.ValidateString(applicationPoolId, SPIisApplicationPool.s_IllegalApplicationPoolNameCharacters);
				using (SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolId))
				{
					if (!string.IsNullOrEmpty(sPIisApplicationPool.ManagedRuntimeVersion) && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(sPIisApplicationPool.ManagedRuntimeVersion, "v1.1"))
					{
						throw new ArgumentException(SPResource.GetString("InvalidApplicatonPoolClr", applicationPoolId));
					}
				}
				if (createDatabase)
				{
					ULS.SendTraceTag(959541610u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Validating database parameters.");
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
					SqlConnectionStringBuilder suggestedConnectionString = new SqlConnectionStringBuilder();
					suggestedConnectionString.DataSource = databaseServer;
					if (databaseUsername != null)
					{
						suggestedConnectionString.IntegratedSecurity = false;
						suggestedConnectionString.UserID = databaseUsername;
						suggestedConnectionString.Password = databasePassword;
					}
					else
					{
						suggestedConnectionString.IntegratedSecurity = true;
					}
					if (string.IsNullOrEmpty(databaseName))
					{
						suggestedConnectionString.InitialCatalog = "WSS_Content";
						SPDatabase.GenerateRandomName(ref suggestedConnectionString);
						databaseName = suggestedConnectionString.InitialCatalog;
					}
					else
					{
						suggestedConnectionString.InitialCatalog = databaseName;
						SPSqlConnectionString.SplitServerAndInstance(suggestedConnectionString.DataSource, out var _, out var instance);
						SPDatabaseService value = service.Farm.Services.GetValue<SPDatabaseService>();
						SPDatabaseServiceInstance value2 = value.Instances.GetValue<SPDatabaseServiceInstance>(instance);
						if (value2 != null && service.Farm.GetObject(databaseName, value2.Id, typeof(SPDatabase)) != null)
						{
							throw new ArgumentException(SPResource.GetString("DatabaseNameInUse", suggestedConnectionString.InitialCatalog));
						}
					}
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				SPWebApplication sPWebApplication = null;
				SPApplicationPool sPApplicationPool = null;
				SPAlternateUrl sPAlternateUrl = null;
				SPContentDatabaseFactory sPContentDatabaseFactory = null;
				try
				{
					ULS.SendTraceTag(959541611u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating an application pool, {0}", applicationPoolId);
					using (new SPMonitoredScope("AppPoolCreation: " + applicationPoolId))
					{
						bool flag5;
						using (SPIisApplicationPool sPIisApplicationPool2 = new SPIisApplicationPool(applicationPoolId))
						{
							flag5 = sPIisApplicationPool2.Exists;
							if (flag5)
							{
								ULS.SendTraceTag(959541615u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application pool named {0} already exists on the local machine.  , was successfully created.", iisServerComment);
								bool flag6 = false;
								if (sPIisApplicationPool2.CurrentIdentityType != identityType)
								{
									if (!SPIisProvisioningAssistant.StaticDeploymentEnabled || (identityType != IdentityType.SpecificUser && identityType != IdentityType.ApplicationPoolIdentity))
									{
										flag6 = true;
									}
								}
								else if (identityType == IdentityType.SpecificUser && !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(sPIisApplicationPool2.Username, text))
								{
									flag6 = true;
								}
								if (flag6)
								{
									string text2 = applicationPoolId;
									MakeAppPoolIdUnique(ref applicationPoolId);
									ULS.SendTraceTag(1714972275u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The existing application pool {0} is using the {1} account. Creating {2} with the {3} account.", text2, sPIisApplicationPool2.Username, applicationPoolId, text);
									flag5 = false;
								}
							}
						}
						sPApplicationPool = service.ApplicationPools.GetValue<SPApplicationPool>(applicationPoolId);
						if (sPApplicationPool == null)
						{
							sPApplicationPool = new SPApplicationPool(applicationPoolId, service);
						}
						sPApplicationPool.CurrentIdentityType = identityType;
						if (identityType == IdentityType.SpecificUser)
						{
							sPApplicationPool.ProcessAccount = processAccount;
						}
						else if (SPUserUtility.VirtualAccountEnabled && identityType == IdentityType.ApplicationPoolIdentity)
						{
							sPApplicationPool.CurrentIdentityType = IdentityType.ApplicationPoolIdentity;
							sPApplicationPool.Username = SPUserUtility.GetIisAppPoolVirtualAccountName(applicationPoolId);
						}
						sPApplicationPool.Update();
						if (!flag5)
						{
							flag = true;
						}
					}
					ULS.SendTraceTag(959541612u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWebApplication, {0}", iisServerComment);
					using (new SPMonitoredScope("Creating Web Application: " + iisServerComment))
					{
						sPWebApplication = ((!(service.Name == SPConstants.AdminObjectName)) ? new SPWebApplication(iisServerComment, service, sPApplicationPool) : new SPAdministrationWebApplication(string.Empty, service, sPApplicationPool));
						sPWebApplication.Status = SPObjectStatus.Offline;
						sPWebApplication.Id = id;
						SPIisSettings value3 = sPWebApplication.CreateIisSettingsObject(iisServerComment, secureSocketsLayer, iisHostHeader, iisPort, iisAllowAnonymous, iisEnsureNTLM, iisRootDirectory, sPWebApplication.Farm);
						sPWebApplication.IisSettings.Add(SPUrlZone.Default, value3);
						sPAlternateUrl = new SPAlternateUrl(defaultZoneUri, SPUrlZone.Default);
						sPWebApplication.AlternateUrls.SetResponseUrl(sPAlternateUrl);
						flag4 = true;
						DoStaticWebApplicationConfiguration(sPWebApplication, service);
						sPWebApplication.Update();
						SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(sPWebApplication);
						flag3 = true;
					}
					if (createDatabase)
					{
						SPThreadContext.Set("IsWebAppProvision", "1");
						sPContentDatabaseFactory = new SPContentDatabaseFactory(sPWebApplication.DatabaseRoles, databaseUsername, databasePassword);
						sPContentDatabaseFactory.app = sPWebApplication;
						sPContentDatabaseFactory.databaseServer = databaseServer;
						sPContentDatabaseFactory.databaseName = databaseName;
						sPContentDatabaseFactory.searchServiceInstance = searchServiceInstance;
						sPContentDatabaseFactory.Create(sPWebApplication.IsPrebaked);
						SPThreadContext.Set("IsWebAppProvision", null);
						flag2 = true;
						sPWebApplication = service.Farm.GetObject(id) as SPWebApplication;
					}
					if (service.Name != SPConstants.AdminObjectName)
					{
						SPTimerService.EnsureDefaultWebApplicationJobs(sPWebApplication);
						if (autoActivateFeatures)
						{
							using (new SPMonitoredScope("Activating WebApp Features"))
							{
								ULS.SendTraceTag(959541614u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Activating WssWebApplication-scoped features.");
								SPFeatureCollection features = sPWebApplication.Features;
								List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
								List<SPFeatureDefinition> featureDefintionList = sPWebApplication.Farm.FeatureDefinitions.GetFeatureDefintionList(15);
								foreach (SPFeatureDefinition item2 in featureDefintionList)
								{
									try
									{
										if (item2.Scope == SPFeatureScope.WebApplication && item2.ActivateOnDefault && features.GetFeature(item2.Id) == null)
										{
											list.Add(item2);
										}
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(959996979u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Concat("Unable to activate WebApplication-scoped feature '", item2.DisplayName, "' (id: ", item2.Id, ") for this web application.  ", ex.Message));
									}
								}
								SPFeatureDefinition.ActivationDependencyComparer activationDependencyComparer = new SPFeatureDefinition.ActivationDependencyComparer(null, null);
								IComparer<SPFeatureDefinition> comparer = activationDependencyComparer;
								list.Sort(comparer);
								foreach (SPFeatureDefinition item3 in list)
								{
									try
									{
										sPWebApplication.Features.AddInternal(item3, null, null, SPFeatureActivateFlags.Activate, force: false, fMarkOnly: false);
									}
									catch (DuplicateNameException)
									{
										ULS.SendTraceTag(943220583u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0}", string.Concat("Skipping the activation of WebApplication-scoped feature '", item3.DisplayName, "' (id: ", item3.Id, ") because it has already been activated."));
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(943220584u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Concat("Unable to activate WebApplication-scoped feature '", item3.DisplayName, "' (id: ", item3.Id, ") for this web application.  ", ex3.Message));
									}
								}
							}
						}
					}
					List<string> list2 = new List<string>();
					list2.Add(processAccount.LookupName());
					string[] loginsToAdd = list2.ToArray();
					SPUpdateWorkerProcessGroup sPUpdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(SPFarm.LocalOrThrow.TimerService, loginsToAdd, null);
					sPUpdateWorkerProcessGroup.GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_WPG;
					sPUpdateWorkerProcessGroup.Schedule = new SPOneTimeSchedule(DateTime.Now);
					sPUpdateWorkerProcessGroup.Update();
					sPWebApplication.Status = SPObjectStatus.Online;
					sPWebApplication.Update();
					ULS.SendTraceTag(1667918900u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The web application, {0}, was successfully created.", iisServerComment);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(929456433u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning of the web application, {0}, has encountered the following error: {1}", (sPWebApplication == null) ? "null" : sPWebApplication.Name, ex4.ToString());
					if (flag3)
					{
						try
						{
							ULS.SendTraceTag(929456434u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the Web Application, {0}.", sPWebApplication.Name);
							sPWebApplication.Delete();
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(929456435u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Web Application rollback failed with the following error: {0}", ex5.ToString());
						}
					}
					if (flag4)
					{
						try
						{
							if (sPAlternateUrl != null)
							{
								ULS.SendTraceTag(963410541u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the alternate access mapping, {0}.", sPAlternateUrl.Uri.ToString());
								sPAlternateUrl.Collection.Delete();
							}
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(963410542u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Alternate access mapping rollback failed with the following error: {0}", ex6.ToString());
						}
					}
					if (flag)
					{
						try
						{
							if (sPApplicationPool != null)
							{
								ULS.SendTraceTag(929456436u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the application pool, {0}.", sPApplicationPool.Name);
								sPApplicationPool.Delete();
							}
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(929456437u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application Pool rollback failed with the following error: {0}", ex7.ToString());
						}
					}
					if (flag2)
					{
						try
						{
							if (sPContentDatabaseFactory != null)
							{
								foreach (SPContentDatabase contentDatabase in sPContentDatabaseFactory.contentDatabases)
								{
									ULS.SendTraceTag(929456438u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Rolling back the creation of the content database, {0}.", contentDatabase.Name);
									contentDatabase.Delete();
								}
							}
						}
						catch (Exception ex8)
						{
							ULS.SendTraceTag(929456439u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Content Database rollback failed with the following error.  This may be expected if the database was an existing, clean database. {0}", ex8.ToString());
						}
					}
					string text3 = Convert.ToString(SPThreadContext.Get("IsWebAppProvision"));
					if (text3 == "1")
					{
						SPThreadContext.Set("IsWebAppProvision", null);
					}
					if (ex4 is SPDuplicateObjectException)
					{
						throw new SPException(ex4.Message, ex4);
					}
					throw;
				}
				return sPWebApplication;
			}
			}
		}
	}

	internal static void MakeAppPoolIdUnique(ref string appPoolId)
	{
		string text = appPoolId + " (" + SPMobileDateTimeCommon.GetLocalTime() + ")";
		char[] s_IllegalServerCommentCharacters = SPIisWebSite.s_IllegalServerCommentCharacters;
		foreach (char oldChar in s_IllegalServerCommentCharacters)
		{
			text = text.Replace(oldChar, '.');
		}
		appPoolId = text;
	}

	internal SPIisSettings CreateIisSettingsObject(string iisServerComment, bool secureSocketsLayer, string iisHostHeader, int iisPort, bool iisAllowAnonymous, bool iisEnsureNTLM, DirectoryInfo iisRootDirectory, SPFarm farm)
	{
		SPUtilityInternal.ValidateString(iisServerComment, SPIisWebSite.s_IllegalServerCommentCharacters);
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(farm);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				foreach (SPIisSettings value in webApplication.IisSettings.Values)
				{
					foreach (SPServerBinding serverBinding in value.ServerBindings)
					{
						if (serverBinding.Port == iisPort && string.Equals(serverBinding.HostHeader, iisHostHeader, StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
						}
					}
					foreach (SPSecureBinding secureBinding in value.SecureBindings)
					{
						if (secureBinding.Port == iisPort && string.Equals(secureBinding.HostHeader, iisHostHeader, StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
						}
					}
				}
			}
		}
		SPSecureBinding sPSecureBinding = null;
		SPServerBinding sPServerBinding = null;
		if (secureSocketsLayer)
		{
			sPSecureBinding = new SPSecureBinding();
			sPSecureBinding.Port = iisPort;
			sPSecureBinding.HostHeader = iisHostHeader;
		}
		else
		{
			sPServerBinding = new SPServerBinding();
			sPServerBinding.Port = iisPort;
			sPServerBinding.HostHeader = iisHostHeader;
		}
		SPIisSettings sPIisSettings = new SPIisSettings(iisServerComment, iisAllowAnonymous, iisEnsureNTLM, sPServerBinding, sPSecureBinding, iisRootDirectory);
		sPIisSettings.ClaimsAuthenticationEnabled = UseClaimsAuthentication;
		int instanceId = -1;
		try
		{
			if (SPIisWebSite.LookupByServerComment(iisServerComment, out instanceId))
			{
				sPIisSettings.PreferredInstanceId = instanceId;
			}
			else
			{
				sPIisSettings.PreferredInstanceId = SPIisWebSite.GetUnusedInstanceId(0);
			}
		}
		catch
		{
			sPIisSettings.PreferredInstanceId = SPIisWebSite.GetUnusedInstanceId(0);
		}
		ULS.SendTraceTag(959541616u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Preferred IIS instance ID for {0} is {1}", iisServerComment, sPIisSettings.PreferredInstanceId);
		return sPIisSettings;
	}

	public SPIisSettings GetIisSettingsWithFallback(SPUrlZone zone)
	{
		Dictionary<SPUrlZone, SPIisSettings> dictionary = m_IisSettings;
		if (dictionary == null)
		{
			dictionary = (m_IisSettings = new Dictionary<SPUrlZone, SPIisSettings>());
		}
		SPIisSettings value = null;
		dictionary.TryGetValue(zone, out value);
		if (value == null)
		{
			dictionary.TryGetValue(SPUrlZone.Default, out value);
		}
		return value;
	}

	public Uri GetResponseUri(SPUrlZone zone)
	{
		SPAlternateUrl responseUrl = AlternateUrls.GetResponseUrl(zone);
		if (responseUrl != null)
		{
			return responseUrl.Uri;
		}
		return AlternateUrls.GetResponseUrl(SPUrlZone.Default).Uri;
	}

	public Uri GetResponseUri(SPUrlZone zone, string path)
	{
		return new Uri(GetResponseUri(zone), path);
	}

	public Uri GetSecurityTokenServiceEndPointAddress(SPUrlZone zone)
	{
		return GetResponseUri(zone, "_vti_bin/sts/spsecuritytokenservice.svc");
	}

	internal bool IsAnonymousEnabledOnAnyZone()
	{
		bool result = false;
		if (IisSettings != null)
		{
			foreach (SPIisSettings value in IisSettings.Values)
			{
				if (value.AllowAnonymous)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public override void Provision()
	{
		using (new SPMonitoredScope("Web Application Provisioning: " + Name, TraceSeverity.High, new SPExecutionTimeCounter(30000u), new SPSqlQueryCounter(), new SPRequestUsageCounter(3)))
		{
			SPWebServiceInstance sPWebServiceInstance = SPWebServiceInstance.LocalContent;
			if (this is SPAdministrationWebApplication)
			{
				sPWebServiceInstance = SPWebServiceInstance.LocalAdministration;
			}
			if (sPWebServiceInstance.Status != SPObjectStatus.Provisioning && sPWebServiceInstance.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(913584441u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning of the web application, {0}, has been bypassed because the service instance {1} has a status of {2}.", new object[3]
				{
					ToString(),
					sPWebServiceInstance.ToString(),
					sPWebServiceInstance.Status.ToString()
				}));
				return;
			}
			if (IisSettings != null && IisSettings.Values != null)
			{
				foreach (SPIisSettings value in IisSettings.Values)
				{
					if (value.ClaimsAuthenticationEnabled != UseClaimsAuthentication)
					{
						value.ClaimsAuthenticationEnabled = UseClaimsAuthentication;
					}
				}
			}
			ULS.SendTraceTag(943220585u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning {0}.", Name);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			Version buildVersion = SPProvisioningAssistant.GetBuildVersion();
			foreach (SPIisWebSite localIisWebSite in GetLocalIisWebSites())
			{
				using (localIisWebSite)
				{
					Version buildVersionOnIisWebSite = SPProvisioningAssistant.GetBuildVersionOnIisWebSite(localIisWebSite.InstanceId);
					if (buildVersionOnIisWebSite != null && buildVersionOnIisWebSite >= buildVersion)
					{
						dictionary[localIisWebSite.ServerComment] = true;
					}
				}
			}
			ApplicationPool.Provision();
			base.Provision();
			ProvisionIisWebSites();
			foreach (KeyValuePair<SPUrlZone, SPIisSettings> iisSetting in IisSettings)
			{
				if (!dictionary.ContainsKey(iisSetting.Value.ServerComment))
				{
					InstallFiles(iisSetting.Value.Path, m_ViewStateValidationKey, m_ViewStateDecryptionKey);
					SetVersionOnIisWebSite(SPProvisioningAssistant.CurrentBinaryVersion, SPProvisioningAssistant.CurrentBuildVersion, iisSetting.Value.Path, force: false);
					SPSolution.DeployWebAppSolutions(base.Farm, this, iisSetting.Value.Path.ToString(), iisSetting.Value.ServerComment);
					dictionary[iisSetting.Value.ServerComment] = true;
				}
				else
				{
					ULS.SendTraceTag(1667314283u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS site '{0}' already exists, so solution deployment and web.config copy will be skipped.", iisSetting.Value.ServerComment);
				}
				ULS.SendTraceTag(4318928u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "About to grant everyone read-only access to path '{0}'", iisSetting.Value.Path.ToString());
				if (!iisSetting.Value.IsAnonymousOnly)
				{
					if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						Uri responseUri = GetResponseUri(iisSetting.Key);
						if (iisSetting.Value.UseClaimsAuthentication)
						{
							InstallClaimsAuthFiles(iisSetting.Value);
						}
						SPAspConfigurationFile.ApplyZoneSettingsToWebConfig(responseUri, iisSetting.Value);
						SPAspConfigurationFile.EnsureOwssvrHandler(iisSetting.Value);
						SPProvisioningAssistant.EnsureAnonymousAuthorizationSettings(iisSetting.Value.ServerComment);
					}
					EnsureReadAccessForEveryone(iisSetting.Value.Path.ToString());
				}
				else
				{
					ULS.SendTraceTag(4318929u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipped granting everyone read-only access to path '{0}'", iisSetting.Value.Path.ToString());
				}
				if (null != base.Farm && !base.Farm.SkipUpdateWebConfigPermission)
				{
					string webconfigFilePath = iisSetting.Value.Path.ToString() + "\\web.config";
					Microsoft.SharePoint.Upgrade.SPUtility.UpdatePermissionForWebConfig(webconfigFilePath, m_ApplicationPool);
				}
			}
			ApplyWebConfigModifications();
			SPProvisioningAssistant.RegisterAspNetClientFiles();
			foreach (SPIisSettings value2 in IisSettings.Values)
			{
				if (value2.AuthenticationMode == AuthenticationMode.Windows)
				{
					if (value2.UseBasicAuthentication)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_NUMBASICAUTHZONES);
					}
					if (value2.DisableKerberos)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_NUMNTLMAUTHZONES);
					}
					else
					{
						SQM.DpIncrementOne(SQMDP.DATAID_NUMKERBEROSAUTHZONES);
					}
				}
				else if (value2.AuthenticationMode == AuthenticationMode.Forms)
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
			ULS.SendTraceTag(943220586u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed provisioning {0}.", Name);
		}
	}

	public void UpdateWorkflowConfigurationSettings()
	{
		SPIisSettings sPIisSettings = IisSettings[SPUrlZone.Default];
		if (sPIisSettings == null)
		{
			return;
		}
		string path = sPIisSettings.Path.ToString() + WEB_CONFIG_NAME;
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (StreamReader txtReader = new StreamReader(path))
		{
			try
			{
				xmlDocument.Load(txtReader);
			}
			catch (XmlException)
			{
				return;
			}
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		if (xmlDocument.ChildNodes[0] is XmlDeclaration xmlDeclaration)
		{
			XmlDeclaration newChild = xmlDocument2.CreateXmlDeclaration(xmlDeclaration.Version, xmlDeclaration.Encoding, xmlDeclaration.Standalone);
			xmlDocument2.AppendChild(newChild);
		}
		CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/configSections/sectionGroup[@name=\"SharePoint\"]/section[@name=\"WorkflowServices\"]");
		CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/configSections/sectionGroup[@name=\"System.Workflow.ComponentModel.WorkflowCompiler\"]");
		CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/SharePoint/WorkflowServices");
		CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/System.Workflow.ComponentModel.WorkflowCompiler");
		CloneWorkflowConfigSection(xmlDocument, xmlDocument2, "configuration/runtime");
		m_WorkflowConfigurationSettings = xmlDocument2.InnerXml;
		Update();
	}

	private static void CloneWorkflowConfigSection(XmlDocument webConfigDoc, XmlDocument webConfigDest, string path)
	{
		XmlNode xmlNode = webConfigDoc.SelectSingleNode(path);
		if (xmlNode == null)
		{
			return;
		}
		XmlNode newChild = webConfigDest.ImportNode(xmlNode, deep: true);
		Stack<XmlNode> stack = new Stack<XmlNode>();
		XmlNode parentNode = xmlNode.ParentNode;
		while (parentNode.ParentNode != null)
		{
			stack.Push(parentNode);
			parentNode = parentNode.ParentNode;
		}
		XmlNode xmlNode2 = webConfigDest;
		while (stack.Count > 0)
		{
			XmlNode xmlNode3 = stack.Pop();
			if (xmlNode2[xmlNode3.Name] != null)
			{
				xmlNode2 = xmlNode2[xmlNode3.Name];
				continue;
			}
			XmlNode xmlNode4 = webConfigDest.ImportNode(xmlNode3, deep: false);
			xmlNode2.AppendChild(xmlNode4);
			xmlNode2 = xmlNode4;
		}
		xmlNode2.AppendChild(newChild);
	}

	public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail)
	{
		return SelfServiceCreate(contextWeb, siteUrl, siteTitle, siteDescription, contactLogin, contactName, contactEmail, CompatibilityRange.DefaultCompatibilityLevel);
	}

	public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail, int compatibilityLevel)
	{
		return SelfServiceCreate(contextWeb, siteUrl, siteTitle, siteDescription, contactLogin, contactName, contactEmail, compatibilityLevel, createFromSiteMaster: false);
	}

	public SPWeb SelfServiceCreate(SPWeb contextWeb, string siteUrl, string siteTitle, string siteDescription, string contactLogin, string contactName, string contactEmail, int compatibilityLevel, bool createFromSiteMaster)
	{
		if (!SelfServiceSiteCreationEnabled)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SscIsNotEnabled"));
		}
		if (!CompatibilityRange.IsValid(compatibilityLevel))
		{
			throw new ArgumentOutOfRangeException("compatibilityLevel");
		}
		if (contextWeb == null)
		{
			return null;
		}
		SPWeb sPWeb = null;
		string ownerLogin = ((contextWeb.CurrentUser.ID != 1073741823) ? contextWeb.CurrentUser.LoginName : SPUtilityInternal.CurrentUserIdentity.Name);
		string ownerName = null;
		string email = contextWeb.CurrentUser.Email;
		if (ShouldSelfServiceCreateIndividualSite(contextWeb))
		{
			bool flag = false;
			SPWeb sPWeb2 = null;
			try
			{
				using SPSite site = new SPSite(siteUrl);
				sPWeb2 = new SPWeb(site, siteUrl);
				if (!sPWeb2.Exists)
				{
					flag = true;
				}
			}
			catch
			{
				flag = true;
			}
			if (flag || sPWeb2 == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SscDlgErrorParentSite"));
			}
			sPWeb2.AllowUnsafeUpdates = true;
			sPWeb = sPWeb2.Webs.Add(siteUrl, siteTitle, siteTitle, siteDescription, (uint)CultureInfo.CurrentUICulture.LCID, "STS#0", useUniquePermissions: true, bConvertIfThere: false);
		}
		else
		{
			SPSite sPSite = Sites[contextWeb.Site.ServerUrl];
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
			sPSiteCollectionAddParameters.SiteUrl = siteUrl;
			sPSiteCollectionAddParameters.Title = siteTitle;
			sPSiteCollectionAddParameters.Description = siteDescription;
			sPSiteCollectionAddParameters.LCID = (uint)CultureInfo.CurrentUICulture.LCID;
			sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
			sPSiteCollectionAddParameters.WebTemplate = "STS#0";
			sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
			sPSiteCollectionAddParameters.OwnerName = ownerName;
			sPSiteCollectionAddParameters.OwnerEmail = email;
			sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
			sPSiteCollectionAddParameters.SecondaryContactName = contactName;
			sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
			sPSiteCollectionAddParameters.QuotaTemplate = SelfServiceCreationQuotaTemplate;
			sPSiteCollectionAddParameters.SSCRootWebUrl = sPSite?.Url;
			sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = false;
			sPSiteCollectionAddParameters.DenyPermMaskGroupId = "SSSCNoACP";
			sPSiteCollectionAddParameters.CreateFromSiteMaster = createFromSiteMaster;
			SPSite sPSite2 = Sites.Add(sPSiteCollectionAddParameters);
			sPWeb = sPSite2.RootWeb;
		}
		if (sPWeb != null)
		{
			SPGroup associatedVisitorGroup = sPWeb.AssociatedVisitorGroup;
			if (associatedVisitorGroup != null)
			{
				sPWeb.AssociatedGroups.Remove(associatedVisitorGroup);
				sPWeb.AssociatedVisitorGroup = null;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				SPUtilityInternal.CreateDefaultSharePointGroups(sPWeb);
			}
		}
		return sPWeb;
	}

	public void ProvisionGlobally()
	{
		SPWebServiceInstance sPWebServiceInstance = SPWebServiceInstance.LocalContent;
		if (this is SPAdministrationWebApplication)
		{
			sPWebServiceInstance = SPWebServiceInstance.LocalAdministration;
		}
		if (sPWebServiceInstance != null && (sPWebServiceInstance.Status == SPObjectStatus.Provisioning || sPWebServiceInstance.Status == SPObjectStatus.Online))
		{
			Provision();
		}
		if (base.Farm.TimerService.Instances.Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(this);
			sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationProvisioningJobDefinition.Update();
		}
	}

	public override void Unprovision()
	{
		Unprovision(deleteWebSites: true);
	}

	public void Unprovision(bool deleteWebSites)
	{
		ULS.SendTraceTag(943220587u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Unprovisioning {0} Iis Web Sites from {1}.", new object[2]
		{
			IisSettings.Count,
			ToString()
		}));
		string[] array = new string[IisSettings.Count];
		int num = 0;
		string[] array2 = new string[IisSettings.Count];
		foreach (SPIisSettings value in IisSettings.Values)
		{
			array[num] = value.ServerComment;
			array2[num] = value.Path.ToString();
			num++;
		}
		UnprovisionIisWebSites(deleteWebSites, array, ApplicationPool.Name);
		SPSolution.RetractSolutions(base.Farm, base.Id, array2, array, lastVdir: true);
		ULS.SendTraceTag(943220588u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPWebApplication.Unprovision()");
	}

	public void UnprovisionGlobally()
	{
		UnprovisionGlobally(deleteIisWebSite: true);
	}

	public void UnprovisionGlobally(bool deleteIisWebSite)
	{
		SPWebServiceInstance sPWebServiceInstance = SPWebServiceInstance.LocalContent;
		if (this is SPAdministrationWebApplication)
		{
			sPWebServiceInstance = SPWebServiceInstance.LocalAdministration;
		}
		if (sPWebServiceInstance != null && (sPWebServiceInstance.Status == SPObjectStatus.Provisioning || sPWebServiceInstance.Status == SPObjectStatus.Online))
		{
			Unprovision(deleteIisWebSite);
		}
		string[] array = new string[IisSettings.Count];
		int num = 0;
		string[] array2 = new string[IisSettings.Count];
		foreach (SPIisSettings value in IisSettings.Values)
		{
			array[num] = value.ServerComment;
			array2[num] = value.Path.ToString();
			num++;
		}
		if (base.Farm.TimerService.Instances.Count > 1)
		{
			SPIisWebsiteUnprovisioningJobDefinition sPIisWebsiteUnprovisioningJobDefinition = new SPIisWebsiteUnprovisioningJobDefinition(deleteIisWebSite, array, ApplicationPool.Name, array2, base.Id, webAppUnprovisioning: true);
			sPIisWebsiteUnprovisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPIisWebsiteUnprovisioningJobDefinition.Update();
		}
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
		if (initializationSettings.IsEnabled)
		{
			m_SelfServiceSiteCreationEnabled = initializationSettings.GetValue<bool>("EnableSelfServiceSiteCreation");
			string value = initializationSettings.GetValue<string>("UserSettingsProviderIdentifier");
			if (!string.IsNullOrEmpty(value))
			{
				Guid userSettingsProviderIdentifier = new Guid(value);
				m_userSettingsProviderIdentifier = userSettingsProviderIdentifier;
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
				RecycleBinRetentionPeriod = initializationSettings.GetValue<int>("RecycleBinRetentionPeriod");
			}
			if (initializationSettings.ContainsKey("SecondStageRecycleBinQuota"))
			{
				SecondStageRecycleBinQuota = initializationSettings.GetValue<int>("SecondStageRecycleBinQuota");
			}
			if (initializationSettings.ContainsKey("MaximumFileSize"))
			{
				MaximumFileSize = initializationSettings.GetValue<int>("MaximumFileSize");
			}
			if (initializationSettings.ContainsKey("BrowserCEIPEnabled"))
			{
				BrowserCEIPEnabled = initializationSettings.GetValue<bool>("BrowserCEIPEnabled");
			}
			if (initializationSettings.GetValue<bool>("EnableExchangeOnlineUserPhotoImport"))
			{
				UserPhotoImportEnabled = true;
				UserPhotoOnlineImportEnabled = true;
				CrossDomainPhotosEnabled = true;
			}
			if (initializationSettings.ContainsKey("BlockNewContentDatabaseWhenMounting"))
			{
				BlockNewContentDatabaseWhenMounting = initializationSettings.GetValue<bool>("BlockNewContentDatabaseWhenMounting");
			}
			if (base.Farm.InitializationSettings.GetValueOrDefault(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, defaultValue: false))
			{
				UserDefinedWorkflowsEnabled = false;
				SharePoint2010WorkflowsEnabled = false;
			}
			else
			{
				UserDefinedWorkflowsEnabled = initializationSettings.GetValueOrDefault("DeclarativeWorkflowsEnabled", UserDefinedWorkflowsEnabled);
				EmailToNoPermissionWorkflowParticipantsEnabled = initializationSettings.GetValueOrDefault("EmailNoPermissionParticipantsEnabled", EmailToNoPermissionWorkflowParticipantsEnabled);
				ExternalWorkflowParticipantsEnabled = initializationSettings.GetValueOrDefault("SendDocumentToExternalParticipants", ExternalWorkflowParticipantsEnabled);
			}
			foreach (KeyValuePair<string, string> item in initializationSettings)
			{
				if (item.Key.StartsWith(PropertyBagPrefix, StringComparison.InvariantCultureIgnoreCase))
				{
					string key = item.Key.Substring(PropertyBagPrefix.Length);
					base.Properties[key] = item.Value.Trim();
				}
			}
			if (initializationSettings.ContainsKey("UpgradeReminderDelay"))
			{
				UpgradeReminderDelay = initializationSettings.GetValue<uint>("UpgradeReminderDelay");
			}
			string valueOrDefault = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", null);
			string valueOrDefault2 = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironmentSubtype", null);
			if (!string.IsNullOrWhiteSpace(valueOrDefault) && !string.IsNullOrWhiteSpace(valueOrDefault2) && valueOrDefault.Equals("DataCenter", StringComparison.OrdinalIgnoreCase))
			{
				if (valueOrDefault2.Equals("Prod", StringComparison.OrdinalIgnoreCase) || valueOrDefault2.Equals("ProdBubble", StringComparison.OrdinalIgnoreCase) || valueOrDefault2.Equals("DProd", StringComparison.OrdinalIgnoreCase))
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
				ChangeLogRetentionPeriod = new TimeSpan(initializationSettings.GetValue<int>("ChangeLogRetentionPeriod"), 0, 0, 0);
			}
		}
		if (base.Farm.InitializationSettings.GetValueOrDefault("SetCompatibilityRangeForSPWebApplication", defaultValue: false) && !(this is SPAdministrationWebApplication))
		{
			ULS.SendTraceTag(5001859u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SetCompatibilityRangeForSPWebApplication");
			m_CompatibilityRange = SPCompatibilityRange.OldVersions;
			m_CompatibilityRangeString = m_CompatibilityRange.Serialize();
		}
	}

	protected override void OnPostCreate()
	{
		base.OnPostCreate();
		string value = base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPServer");
		string value2 = base.Farm.InitializationSettings.GetValue<string>("TenantXP_OutgoingEmailAddress");
		string value3 = base.Farm.InitializationSettings.GetValue<string>("TenantXP_ReplyToEmailAddress");
		bool value4 = true;
		if (string.Compare(base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPEnableSsl"), bool.FalseString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			value4 = false;
		}
		int value5 = base.Farm.InitializationSettings.GetValue<int>("GridZoneSMTPPort");
		string strCertificateThumbprint = null;
		bool value6 = false;
		if (string.Compare(base.Farm.InitializationSettings.GetValue<string>("GridZoneSMTPOverrideEnvelopeSender"), bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			value6 = true;
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			UpdateMailSettings(value, value2, value3, 65001, value4, value5, null, null, strCertificateThumbprint, value6, doSelfUpdate: false);
		}
		InitWnsSettings();
		if (!IsAdministrationWebApplication)
		{
			base.Farm.ImportObjects(new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Config\\SPPersistedObjects\\WebApplication")), this);
		}
		Update();
	}

	internal void InitWnsSettings()
	{
		SPWnsConfigurationSettings wnsConfigurationSettings = WnsConfigurationSettings;
		wnsConfigurationSettings.Update();
		wnsConfigurationSettings.InitializeSettings(base.Farm);
		wnsConfigurationSettings.Update();
	}

	public override void Update()
	{
		ULS.SendTraceTag(943220589u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPWebApplication.Update({0})", new object[1] { Name }));
		if (SecurityWebPartDetails.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.WebPart.Update", DisplayName, SecurityWebPartDetails);
		}
		if (Status == SPObjectStatus.Online)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
			ULS.SendTraceTag(6345036u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPWebApplication object will cause brief perf degradation. Callstack: {0}", text);
			ULSEvent.eventSPWebApplicationUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
		}
		ValidateSiteDataServers();
		PolicyRoles.EventLogWrite();
		foreach (SPPolicyCollection value in m_SecurityPolicies.Values)
		{
			value.EventLogWrite();
			m_bSecurityPolicyChanged |= value.UpdatePolicyCache();
		}
		foreach (SPIisSettings value2 in IisSettings.Values)
		{
			if (value2.SecurityPolicyChanged)
			{
				m_bSecurityPolicyChanged = true;
			}
			if (value2.ClaimsAuthenticationEnabled != UseClaimsAuthentication)
			{
				value2.ClaimsAuthenticationEnabled = UseClaimsAuthentication;
			}
		}
		string text2 = CompatibilityRange.Serialize();
		if (!m_CompatibilityRangeString.Equals(text2))
		{
			m_CompatibilityRangeString = text2;
		}
		if (m_bSecurityPolicyChanged)
		{
			try
			{
				LogSecurityPolicyChange();
			}
			catch (SqlException)
			{
				Uncache();
				throw;
			}
			m_bSecurityPolicyChanged = false;
		}
		bool wasCreated = base.WasCreated;
		if (!wasCreated)
		{
			m_AlternateUrlCollection.Update(ensure: true);
			if (m_AlternateUrlCollection.GetResponseUrl(SPUrlZone.Default, withFallback: false) == null)
			{
				throw new ArgumentException(SPResource.GetString("DefaultOutgoingZoneUrlNotSpecified"));
			}
		}
		if (m_appUserAcl != null)
		{
			m_appUserAclString = m_appUserAcl.Serialize();
		}
		base.Update();
		if (!wasCreated || (m_FormerAppPoolUsername != null && !string.Equals(m_FormerAppPoolUsername, ApplicationPool.Username, StringComparison.InvariantCultureIgnoreCase)) || m_IsAppPoolPasswordSet)
		{
			UpdateCredentials(m_FormerAppPoolUsername);
		}
		m_FormerAppPoolUsername = null;
		m_IsAppPoolPasswordSet = false;
		s_AlternateUrlCache = null;
		try
		{
			LargeListThrottleSettings.Update();
		}
		catch (SPUpdatedConcurrencyException ex2)
		{
			Tracer.TraceLogInfo("Caught an SPUpdatedConcurrencyException. One attempt will be made to retry the operation. Exception info: {0}", ex2);
			LargeListThrottleSettings.Update();
		}
		if (!wasCreated || m_ServiceApplicationProxyGroupUpdated)
		{
			m_ServiceApplicationProxyGroupUpdated = false;
			SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
		}
		if (!IsAdministrationWebApplication)
		{
			SPClaimProviderManager.Local.ForceRefreshFarmMembershipAndRoleProvidersNames();
		}
		SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
		ULS.SendTraceTag(943220590u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPWebApplication.Update");
		if (m_IsUpdate)
		{
			if (Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.Edit", DisplayName, Details);
			}
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.New", DisplayName, Details);
			m_IsUpdate = true;
		}
	}

	private void ValidateSiteDataServers()
	{
		if (m_siteDataServers == null)
		{
			return;
		}
		foreach (KeyValuePair<SPUrlZone, List<Uri>> siteDataServer in m_siteDataServers)
		{
			if (siteDataServer.Value == null)
			{
				continue;
			}
			foreach (Uri item in siteDataServer.Value)
			{
				if (item != null && !item.IsAbsoluteUri)
				{
					string strMessage = SPResource.GetString("InvalidUriForSiteDataServers", item.ToString(), siteDataServer.Key);
					throw new SPException(strMessage);
				}
			}
		}
	}

	public virtual void UpdateCredentials(string formerUsername)
	{
	}

	public override void Delete()
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = base.Farm.ConfigurationDatabase.GetObject(SPWebApplicationProvisioningJobDefinition.GenerateJobName(this), WebService.Id, typeof(SPWebApplicationProvisioningJobDefinition)) as SPWebApplicationProvisioningJobDefinition;
		if (sPWebApplicationProvisioningJobDefinition != null)
		{
			try
			{
				sPWebApplicationProvisioningJobDefinition.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959657574u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to delete an existing provisioning job.  {0}", new object[1] { ex }));
			}
		}
		foreach (SPJobDefinition jobDefinition in JobDefinitions)
		{
			jobDefinition.Delete();
		}
		ContentDatabases.Clear();
		base.Delete();
		m_AlternateUrlCollection.Delete();
		bool flag = false;
		SPPersistedDependencyCollection<SPPersistedObject> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPPersistedObject>(m_ApplicationPool);
		foreach (SPPersistedObject item in sPPersistedDependencyCollection)
		{
			if (!(item.Id == base.Id))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_ApplicationPool.Delete();
		}
		SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
		if (UseClaimsAuthentication)
		{
			SPClaimProviderManager.Local.ForceRefreshFarmMembershipAndRoleProvidersNames();
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.Remove", Name, null);
	}

	public static SPWebApplication Lookup(Uri requestUri)
	{
		return Lookup(requestUri, fallbackToHttpContext: false);
	}

	internal static SPWebApplication Lookup(Uri requestUri, bool fallbackToHttpContext)
	{
		return Lookup(requestUri, fallbackToHttpContext, skipFillFileSystemCache: false);
	}

	internal static SPWebApplication Lookup(Uri requestUri, bool fallbackToHttpContext, bool skipFillFileSystemCache)
	{
		if (requestUri == null)
		{
			throw new ArgumentNullException("requestUri");
		}
		if (SPFarm.Local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
		}
		SPAlternateUrl alternateUrl;
		ISPSiteLookupInfo hostHeaderSiteInfo;
		bool lookupRequiredContext;
		return Lookup(SPFarm.Local, requestUri, swapSchemeForPathBasedSites: false, fallbackToHttpContext, skipFillFileSystemCache, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
	}

	internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool fallbackToHttpContext, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
	{
		return Lookup(farm, requestUri, swapSchemeForPathBasedSites: false, fallbackToHttpContext, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
	}

	public SPDeletedSiteCollection GetDeletedSites(string sitePath)
	{
		return new SPDeletedSiteCollection(this, sitePath);
	}

	public SPDeletedSiteCollection GetDeletedSites(Guid siteId)
	{
		return new SPDeletedSiteCollection(this, siteId);
	}

	public SPDeletedSiteCollection GetDeletedSites()
	{
		SPDeletedSiteQuery query = new SPDeletedSiteQuery();
		return new SPDeletedSiteCollection(this, query);
	}

	public SPDeletedSiteCollection GetDeletedSites(SPDeletedSiteQuery query)
	{
		return new SPDeletedSiteCollection(this, query);
	}

	public SPListItemLastModifiedDateCollection GetListItemLastModifiedDates(SPListItemLastModifiedDateQuery query)
	{
		return new SPListItemLastModifiedDateCollection(this, query);
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate()
	{
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate(bool includeChildren)
	{
	}

	public void GrantAccessToProcessIdentity(string username)
	{
		GrantAccessToProcessIdentity(username, SPPolicyRoleType.FullControl);
	}

	public void GrantAccessToProcessIdentity(string username, SPPolicyRoleType policyRole)
	{
		ULS.SendTraceTag(959722612u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Granting {0} read and write access to the SPWebApplication, {1}.", username, Name);
		NTAccount nTAccount = new NTAccount(username);
		SecurityIdentifier sid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		SPProcessIdentity.GrantAccessToConfigurationDatabaseStoredProcedures(sid, base.Farm);
		foreach (SPContentDatabase contentDatabase in ContentDatabases)
		{
			contentDatabase.GrantAccess(sid, "SPDataAccess");
		}
		ULS.SendTraceTag(959722613u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring that a policy exists to give {0} full control over the content in the SPWebApplication, {1}.", username, Name);
		SPPolicyRole specialRole = PolicyRoles.GetSpecialRole(policyRole);
		SPPolicy sPPolicy = Policies[username];
		bool flag = false;
		if (sPPolicy == null)
		{
			sPPolicy = Policies.Add(username, string.Empty);
			flag = true;
		}
		if (sPPolicy.PolicyRoleBindings[specialRole] == null)
		{
			sPPolicy.PolicyRoleBindings.AddById(specialRole.Id);
			flag = true;
		}
		if (UseClaimsAuthentication)
		{
			SPClaim sPClaim = SPClaimProviderManager.CreateUserClaim(username, SPOriginalIssuerType.Windows);
			string text = sPClaim.ToEncodedString();
			sPPolicy = Policies[text];
			if (sPPolicy == null)
			{
				sPPolicy = Policies.Add(text, string.Empty);
				flag = true;
			}
			if (sPPolicy.PolicyRoleBindings[specialRole] == null)
			{
				sPPolicy.PolicyRoleBindings.AddById(specialRole.Id);
				flag = true;
			}
		}
		if (flag)
		{
			Update();
		}
		List<string> list = new List<string>();
		list.Add(username);
		string[] loginsToAdd = list.ToArray();
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.UpdateGroupMembers(loginsToAdd, null, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
		}
		SPUpdateWorkerProcessGroup sPUpdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(base.Farm.TimerService, loginsToAdd, null);
		sPUpdateWorkerProcessGroup.GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_WPG;
		sPUpdateWorkerProcessGroup.Update();
	}

	public bool IsUnthrottledPrivilegedOperationsAllowed()
	{
		return LargeListThrottleSettings.IsInUnthrottledWindowNow();
	}

	public void SetDailyUnthrottledPrivilegedOperationWindow(uint hour, uint minute, uint duration)
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPLargeListThrottleSettings largeListThrottleSettings = LargeListThrottleSettings;
		if (DefaultTimeZone >= 0)
		{
			largeListThrottleSettings.SetValues(hour, minute, duration, new SPTimeZone((ushort)DefaultTimeZone));
		}
		else
		{
			largeListThrottleSettings.SetValues(hour, minute, duration, TimeZone.CurrentTimeZone);
		}
	}

	internal bool GetUserLicensesFromClaims(out List<string> licenses)
	{
		if (UserLicenseClaimsManager.IsEmpty())
		{
			return base.Farm.UserLicenseClaimsManager.GetUserLicenses(out licenses);
		}
		return UserLicenseClaimsManager.GetUserLicenses(out licenses);
	}

	public bool IsUserLicensedForEntity(string licensableEntity)
	{
		if (base.Farm.UserLicensingEnabled)
		{
			bool flag = false;
			if (GetUserLicensesFromClaims(out var licenses))
			{
				return base.Farm.UserLicensableEntityMappingManager.IsUserLicensedForEntity(licenses, licensableEntity);
			}
		}
		return true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetXml(XmlTextWriter w, SPAlternateUrl alternateUrl, ISPSiteLookupInfo hostHeaderSiteInfo, bool fEnumerate)
	{
		SPUrlZone sPUrlZone = SPUrlZone.Default;
		w.WriteStartElement("VirtualServer");
		w.WriteStartElement("Metadata");
		w.WriteAttributeString("ID", base.Id.ToString("B"));
		w.WriteAttributeString("Version", base.Farm.BuildVersion.ToString());
		if (hostHeaderSiteInfo != null)
		{
			if (alternateUrl != null)
			{
				sPUrlZone = alternateUrl.UrlZone;
				w.WriteAttributeString("URL", alternateUrl.Uri.ToString());
				w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(sPUrlZone));
			}
			else
			{
				w.WriteAttributeString("URL", GetResponseUri(SPUrlZone.Default).ToString());
				w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(SPUrlZone.Default));
			}
			w.WriteAttributeString("URLIsHostHeader", hostHeaderSiteInfo.HostHeaderIsSiteName.ToString());
		}
		else if (alternateUrl != null)
		{
			sPUrlZone = alternateUrl.UrlZone;
			w.WriteAttributeString("URL", alternateUrl.Uri.ToString());
			w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(sPUrlZone));
			w.WriteAttributeString("URLIsHostHeader", false.ToString());
		}
		else
		{
			w.WriteAttributeString("URL", GetResponseUri(SPUrlZone.Default).ToString());
			w.WriteAttributeString("URLZone", SPAlternateUrl.GetZoneName(SPUrlZone.Default));
			w.WriteAttributeString("URLIsHostHeader", false.ToString());
		}
		w.WriteAttributeString("IRMSupportedTypes", SPInformationRightsManagementSettings.SupportedExtensions);
		w.WriteEndElement();
		if (fEnumerate)
		{
			w.WriteStartElement("ContentDatabases");
			foreach (SPContentDatabase contentDatabase in ContentDatabases)
			{
				w.WriteStartElement("ContentDatabase");
				w.WriteAttributeString("ID", contentDatabase.Id.ToString("B"));
				w.WriteEndElement();
			}
			w.WriteEndElement();
			Policies.GetXmlAcrossZones(w);
		}
		w.WriteStartElement("Servers");
		List<Uri> value = null;
		if (SiteDataServers.TryGetValue(sPUrlZone, out value))
		{
			foreach (Uri item in value)
			{
				w.WriteStartElement("Server");
				w.WriteAttributeString("URL", item.ToString());
				w.WriteEndElement();
			}
		}
		w.WriteEndElement();
		AlternateUrls.WriteXml(w, includeRootElement: true);
		w.WriteEndElement();
	}

	protected override void Validate()
	{
		base.Validate();
		List<string> list = new List<string>(BlockedFileExtensions);
		list.Sort();
		m_BlockedFileExtensions = new Collection<string>(list);
		list = new List<string>(BlockedViewAuditFileExtensions);
		list.Sort();
		m_DefaultBlockedViewAuditFileExtensions = new Collection<string>(list);
		list = new List<string>(WebFileExtensions);
		list.Sort();
		m_WebFileExtensions = list;
	}

	protected virtual void RemoveIdentityFromLocalGroups()
	{
		SPServer.RemoveMemberFromLocalWorkerProcessGroup(ApplicationPool.Username);
	}

	[Obsolete("Unsupported")]
	protected static string GetRequestPath(string binding, bool secure)
	{
		if (!SPServerBinding.TryParseBinding(binding, out var ipAddress, out var port, out var hostHeader))
		{
			ULS.SendTraceTag(24499140u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", binding);
			throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed"));
		}
		string text;
		if (string.IsNullOrEmpty(text = hostHeader) && string.IsNullOrEmpty(text = ipAddress))
		{
			text = Environment.MachineName;
		}
		if (secure)
		{
			return string.Format(CultureInfo.InvariantCulture, "https://{0}:{1}", new object[2] { text, port });
		}
		return string.Format(CultureInfo.InvariantCulture, "http://{0}:{1}", new object[2] { text, port });
	}

	protected internal virtual void InstallFiles(DirectoryInfo vrPath, string validationKey, string decryptionKey)
	{
		string wEB_CONFIG_NAME = WEB_CONFIG_NAME;
		string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(WEB_CONFIG_PATH);
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			FileInfo fileInfo = new FileInfo(rootSetupPath);
			ULS.SendTraceTag(943220591u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Copying web.config file to {0}", new object[1] { fileInfo.FullName }));
			SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + wEB_CONFIG_NAME), vrPath, validationKey, decryptionKey, bMergeWebConfig: true, bBackupExistingFile: true);
			string globalAsaxPath = vrPath.FullName + "\\global.asax";
			SPProvisioningAssistant.EnsureGlobalAsax(globalAsaxPath);
		}
		else
		{
			ULS.SendTraceTag(4318930u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping copying of web.config and global.asax in IIS Blast mode.");
		}
		string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(USER_LAYOUTS_PATH);
		string rootSetupPath3 = SPAdministrationServiceUtilities.GetRootSetupPath(USER_LAYOUTS_PREVIOUS_PATH);
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			if (!File.Exists(rootSetupPath2 + "\\" + WEB_CONFIG_NAME))
			{
				ULS.SendTraceTag(943220592u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "web.config file for Layouts not found.  Copying to {0}", new object[1] { rootSetupPath2 }));
				SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + WEB_CONFIG_NAME_LAYOUTS), new DirectoryInfo(rootSetupPath2), null, null, bMergeWebConfig: false, bBackupExistingFile: false);
			}
			if (!File.Exists(rootSetupPath3 + "\\" + WEB_CONFIG_NAME))
			{
				ULS.SendTraceTag(2213341u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "web.config file for LayoutsPrevious not found.  Copying to {0}", new object[1] { rootSetupPath3 }));
				SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + WEB_CONFIG_NAME_LAYOUTS), new DirectoryInfo(rootSetupPath3), null, null, bMergeWebConfig: false, bBackupExistingFile: false);
			}
		}
		else
		{
			ULS.SendTraceTag(4477388u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping copying layoutsweb.config file for '{0}' and '{1}'", rootSetupPath2, rootSetupPath3);
		}
		string text = vrPath.ToString() + "\\wpresources";
		EnsureReadAccessForEveryone(text);
		string targetPath = vrPath.ToString() + "\\bin";
		EnsureReadAccessForEveryone(targetPath);
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			ULS.SendTraceTag(943220593u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Copying wpresources web.config to {0}", new object[1] { text }));
			SPServer.CopyFile(new FileInfo(rootSetupPath + WEB_CONFIG_NAME_WEBRESOURCES), text + WEB_CONFIG_NAME, overwrite: true);
		}
		else
		{
			ULS.SendTraceTag(4477389u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "IISBlast is enabled, skipping copying wpresources web.config to {0}", new object[1] { text }));
		}
		CopyAppDomainDirectories(vrPath, SPProvisioningAssistant.OverwriteSetting.Always);
	}

	private static void InstallClaimsAuthFiles(SPIisSettings settings, string validationKey, string decryptionKey, string sourcePathSuffix, string targetPathSuffix, bool copyAppDomainDirectories)
	{
		string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath("16\\TEMPLATE\\IDENTITYMODEL\\" + sourcePathSuffix);
		string text = settings.Path.ToString() + "\\" + targetPathSuffix;
		string wEB_CONFIG_NAME = WEB_CONFIG_NAME;
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		SPAspConfigurationFile.Copy(new FileInfo(rootSetupPath + wEB_CONFIG_NAME), directoryInfo, validationKey, decryptionKey, bMergeWebConfig: false, bBackupExistingFile: true);
		SPProvisioningAssistant.CopyFile(new FileInfo(rootSetupPath + "\\Default.aspx"), text + "\\Default.aspx", overwrite: true);
		if (copyAppDomainDirectories)
		{
			CopyAppDomainDirectories(directoryInfo, SPProvisioningAssistant.OverwriteSetting.Always);
		}
	}

	protected internal virtual void InstallClaimsAuthFiles(SPIisSettings settings)
	{
		if (settings.UseFormsClaimsAuthenticationProvider)
		{
			InstallClaimsAuthFiles(settings, null, null, "forms", "_forms", copyAppDomainDirectories: false);
		}
		if (settings.UseTrustedClaimsAuthenticationProvider)
		{
			InstallClaimsAuthFiles(settings, null, null, "trust", "_trust", copyAppDomainDirectories: true);
		}
	}

	internal void EnsureReadAccessForEveryone(string targetPath)
	{
		ULS.SendTraceTag(4318931u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: About to grant everyone read-only access to path '{0}'", targetPath);
		if (!Directory.Exists(targetPath))
		{
			ULS.SendTraceTag(4318932u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: Path '{0}' does not exist, creating.", targetPath);
			SPServer.CreateDirectory(targetPath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(targetPath);
		DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
		}
		directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
		directoryInfo.SetAccessControl(directorySecurity);
		ULS.SendTraceTag(4318933u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "EnsureReadAccessForEveryone: Successfully granted everyone read-only access to path '{0}'", targetPath);
	}

	internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool swapSchemeForPathBasedSites, bool fallbackToHttpContext, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
	{
		return Lookup(farm, requestUri, swapSchemeForPathBasedSites, fallbackToHttpContext, skipFillFileSystemCache: false, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
	}

	internal static SPWebApplication Lookup(SPFarm farm, Uri requestUri, bool swapSchemeForPathBasedSites, bool fallbackToHttpContext, bool skipFillFileSystemCache, out SPAlternateUrl alternateUrl, out ISPSiteLookupInfo hostHeaderSiteInfo, out bool lookupRequiredContext)
	{
		hostHeaderSiteInfo = null;
		SPWebApplication sPWebApplication = null;
		lookupRequiredContext = false;
		Uri uri = ((!swapSchemeForPathBasedSites) ? requestUri : SPHostHeaderSiteUri.SwapScheme(requestUri));
		alternateUrl = SPAlternateUrl.LookupCore(uri, farm);
		if (alternateUrl != null)
		{
			sPWebApplication = AcquireAlternateUrlCache(farm)[alternateUrl.Collection.Id];
		}
		else
		{
			ULS.SendTraceTag(943220594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "alternateUrl is null"));
		}
		if (sPWebApplication == null)
		{
			try
			{
				hostHeaderSiteInfo = SPSiteCache.LookupHostHeaderSite(requestUri, farm, skipFillFileSystemCache);
			}
			catch (SqlException ex)
			{
				if (Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl1(requestUri, verifyAppDomain: false) || (!uri.IsLoopback && !fallbackToHttpContext))
				{
					throw;
				}
				ULS.SendTraceTag(6304790u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fallback to loopback check or http context check for uri {0} after encoutering SQL Exception {1}", requestUri.ToString(), ex.ToString());
				hostHeaderSiteInfo = null;
			}
			ULS.SendTraceTag(5842778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "SPSiteCache.LookupHostHeaderSite completed"));
			if (hostHeaderSiteInfo != null)
			{
				sPWebApplication = (SPWebApplication)farm.GetObject(hostHeaderSiteInfo.ApplicationId);
				ULS.SendTraceTag(5842779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "farm.GetObject(hostHeaderSiteInfo.ApplicationId) completed"));
				alternateUrl = null;
			}
			else
			{
				ULS.SendTraceTag(943220595u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "hostHeaderSiteInfo is null"));
			}
		}
		if (sPWebApplication == null)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl1(requestUri, verifyAppDomain: false))
			{
				if (fallbackToHttpContext)
				{
					sPWebApplication = LookupContextWebApplication();
					ULS.SendTraceTag(5842780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "LookupContextWebApplication completed"));
					if (sPWebApplication != null)
					{
						lookupRequiredContext = true;
						alternateUrl = SPAlternateUrlCollectionManager.HandleUnmappedRequestUrl(uri, sPWebApplication.AlternateUrls);
						ULS.SendTraceTag(5842781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "SPAlternateUrlCollectionManager.HandleUnmappedRequestUrl completed"));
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
					ULS.SendTraceTag(5842782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "SPAlternateUrl.LookupCore completed"));
					if (alternateUrl != null)
					{
						sPWebApplication = AcquireAlternateUrlCache(farm)[alternateUrl.Collection.Id];
						ULS.SendTraceTag(5842783u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "AcquireAlternateUrlCache completed"));
					}
				}
				else
				{
					ULS.SendTraceTag(943220598u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "request is not loopback"));
				}
			}
			else
			{
				ULS.SendTraceTag(885833u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Lookup info for request {0} could not be found and the request may be for an app.", requestUri.ToString());
			}
		}
		return sPWebApplication;
	}

	private static SPWebApplication LookupContextWebApplication()
	{
		SPFarm local = SPFarm.Local;
		if (!s_ContextWebApplicationInitialized)
		{
			ULS.SendTraceTag(1651979384u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Initializing context web application.");
			SPWebApplication sPWebApplication = null;
			string text = HostingEnvironment.SiteName;
			if (text == null)
			{
				int currentInstanceId = SPIisWebSite.CurrentInstanceId;
				if (currentInstanceId != -1)
				{
					ULS.SendTraceTag(1651979385u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IIS Instance {0} found.", currentInstanceId);
					try
					{
						using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
						{
							using SPIisWebSite sPIisWebSite = new SPIisWebSite(currentInstanceId);
							if (sPIisWebSite.Exists)
							{
								text = sPIisWebSite.ServerComment;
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
				ULS.SendTraceTag(1651979386u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Context site server comment is {0}.", text);
				foreach (SPService service in local.Services)
				{
					SPWebService sPWebService = service as SPWebService;
					if (sPWebService == null)
					{
						continue;
					}
					foreach (SPWebApplication webApplication in sPWebService.WebApplications)
					{
						foreach (SPIisSettings value in webApplication.IisSettings.Values)
						{
							if (value.ServerComment == text)
							{
								sPWebApplication = webApplication;
								break;
							}
						}
						if (sPWebApplication != null)
						{
							break;
						}
					}
					if (!(sPWebApplication != null))
					{
						ULS.SendTraceTag(943220597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "couldn't find matching serverComment"));
						continue;
					}
					break;
				}
			}
			if (sPWebApplication != null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					s_ContextWebApplicationId = sPWebApplication.Id;
				}
			}
			Thread.MemoryBarrier();
			s_ContextWebApplicationInitialized = true;
			ULS.SendTraceTag(1651979568u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Context web application initialized to {0}.", s_ContextWebApplicationId);
		}
		if (s_ContextWebApplicationId == Guid.Empty)
		{
			return null;
		}
		return local.GetObject(s_ContextWebApplicationId) as SPWebApplication;
	}

	internal void ApplyWebConfigModifications()
	{
		if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			ULS.SendTraceTag(946303598u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Skipping web config modifications for web app {0} in server {1} since IIBlast is enabled.", GetResponseUri(SPUrlZone.Default).ToString(), SPServer.Local.Name);
			return;
		}
		Guid id = SPServer.Local.Id;
		string text = string.Empty;
		bool flag = false;
		ULS.SendTraceTag(4477390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebConfigModification: Applying web config modifications to web app {0} in server {1}", GetResponseUri(SPUrlZone.Default).ToString(), SPServer.Local.Name);
		SPWebConfigFileChanges sPWebConfigFileChanges = (SPWebConfigFileChanges)base.Farm.GetObject(SPWebConfigFileChanges.GenerateName(id), base.Id, typeof(SPWebConfigFileChanges));
		if (null == sPWebConfigFileChanges)
		{
			sPWebConfigFileChanges = new SPWebConfigFileChanges(id, this);
		}
		SPWebConfigFileChanges sPWebConfigFileChanges2 = new SPWebConfigFileChanges(id, this);
		sPWebConfigFileChanges2.RebuildListModifications(WebConfigModifications);
		SPWebService sPWebService = (SPWebService)base.Parent;
		sPWebConfigFileChanges2.AddListModifications(sPWebService.WebConfigModifications);
		foreach (SPIisSettings value in IisSettings.Values)
		{
			string text2 = value.Path.ToString();
			if (!text2.EndsWith("\\"))
			{
				text2 += "\\";
			}
			text2 += "web.config";
			if (!File.Exists(text2))
			{
				ULS.SendTraceTag(959935025u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Missing web.config file {0} for applying modifications to web app {1} ", text2, Name);
				continue;
			}
			ULS.SendTraceTag(943220599u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Applying web config modifications to file {0} ", text2);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text2);
			sPWebConfigFileChanges.RemoveModificationsWebConfigXmlDocument(xmlDocument);
			try
			{
				sPWebConfigFileChanges2.ApplyModificationsWebConfigXmlDocument(xmlDocument, text2);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1714842471u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Applying WebConfigModifications FAILED for web.config file {0} for web app {1}. Exception message - {2}", text2, Name, ex.Message);
				text = text + SPResource.GetString("WebConfigModificationError", text2) + "\r\n";
				text = text + ex.Message + "\r\n";
				continue;
			}
			try
			{
				xmlDocument.Save(text2);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1714842472u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Save of web.config file {0} for applying modifications to web app {1} failed. Error message - {2}", text2, Name, ex2.Message);
				text = text + SPResource.GetString("FailedToSaveWebConfig", text2) + "\r\n";
				text = text + ex2.Message + "\r\n";
				continue;
			}
			flag = true;
			ULS.SendTraceTag(943220600u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Saved web config file {0} ", text2);
		}
		if (flag)
		{
			sPWebConfigFileChanges.RebuildListModifications(WebConfigModifications);
			sPWebConfigFileChanges.AddListModifications(sPWebService.WebConfigModifications);
			try
			{
				sPWebConfigFileChanges.Update();
			}
			catch (Exception ex3)
			{
				if (!(ex3 is SPUpdatedConcurrencyException) && !(ex3 is SPDuplicateObjectException))
				{
					ULS.SendTraceTag(1681420853u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: FileChanges that store the web config modifications applied to web app {0} in server {1} cannot be saved. There might be a problem removing them next time.", GetResponseUri(SPUrlZone.Default).ToString(), SPServer.Local.Name);
					throw;
				}
				SPWebConfigFileChanges webcfg = (SPWebConfigFileChanges)SPConfigurationDatabase.Local.GetObject(SPWebConfigFileChanges.GenerateName(id), base.Id, typeof(SPWebConfigFileChanges));
				if (!sPWebConfigFileChanges.Equals(webcfg))
				{
					ULS.SendTraceTag(1681420852u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: Different web config modifications applied to web app {0} in farm. Server {1}", GetResponseUri(SPUrlZone.Default).ToString(), SPServer.Local.Name);
					throw;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(946483823u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Changes not applied to web application {0} with Url {1}", Name, GetResponseUri(SPUrlZone.Default).ToString());
		}
		if (text.Length <= 0)
		{
			return;
		}
		throw new SPException(text);
	}

	public void ApplyWebConfigModificationsAsync()
	{
		if (base.Farm.TimerService.Instances.Count > 1)
		{
			SPWebApplicationWebConfigJobDefinition sPWebApplicationWebConfigJobDefinition = new SPWebApplicationWebConfigJobDefinition(this);
			sPWebApplicationWebConfigJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationWebConfigJobDefinition.RunOnDisabledServiceInstances = true;
			try
			{
				sPWebApplicationWebConfigJobDefinition.Update();
				ULS.SendTraceTag(508704017u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ApplyWebConfigModificationsAsync created and updated job {0},{1},{2}.", sPWebApplicationWebConfigJobDefinition.DisplayName, SPServer.Local.Id, sPWebApplicationWebConfigJobDefinition.Id);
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
		ULS.SendTraceTag(509223579u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Apply web config modifications to web app {0} ", GetResponseUri(SPUrlZone.Default).ToString());
		try
		{
			ApplyWebConfigModifications();
		}
		catch (SPException ex2)
		{
			text = text + SPResource.GetString("WebConfigModificationErrorAtWebApp", base.Id.ToString()) + "\r\n";
			text = text + ex2.Message + "\r\n\r\n";
		}
		if (text.Length > 0)
		{
			throw new SPException(text);
		}
	}

	internal List<SPIisWebSite> GetLocalIisWebSites()
	{
		List<SPIisWebSite> list = new List<SPIisWebSite>();
		foreach (SPIisSettings value in IisSettings.Values)
		{
			if (SPIisWebSite.LookupByServerComment(value.ServerComment, out var instanceId))
			{
				list.Add(new SPIisWebSite(instanceId));
				continue;
			}
			instanceId = value.PreferredInstanceId;
			ULS.SendTraceTag(1735144047u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Cannot find any iis web site with Server Comment = [{0}], will try instance id = [{1}]", value.ServerComment, instanceId);
			SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
			if (sPIisWebSite.Exists)
			{
				ULS.SendTraceTag(1735144048u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "But we find an iis web site matching the preferred instance id = [{0}]", instanceId);
				list.Add(sPIisWebSite);
			}
			else
			{
				sPIisWebSite.Dispose();
			}
		}
		return list;
	}

	internal static void FlushCaches()
	{
		s_AlternateUrlCache = null;
	}

	internal static void CopyAppDomainDirectories(DirectoryInfo vrPath, SPProvisioningAssistant.OverwriteSetting overwrite)
	{
		string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(WEB_CONFIG_PATH);
		string rootSetupPath2 = SPAdministrationServiceUtilities.GetRootSetupPath(USER_LAYOUTS_PATH);
		string rootSetupPath3 = SPAdministrationServiceUtilities.GetRootSetupPath(USER_LAYOUTS_PREVIOUS_PATH);
		string text = vrPath.ToString() + "\\App_GlobalResources";
		string text2 = vrPath.ToString() + "\\_app_bin";
		string text3 = vrPath.ToString() + "\\bin";
		string text4 = vrPath.ToString() + "\\App_Browsers";
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\resources"), text, SPAclGroupAccessLevel.WSSWPG_ReadExecute, recursive: false, overwrite);
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\bin"), text2, SPAclGroupAccessLevel.AppBinFolder, recursive: false, overwrite);
				SPAspSiteMapFile.Copy(rootSetupPath2, rootSetupPath3, LAYOUTS_SITEMAP_NAME, text2, bMergeMaps: true, bBackupExistingFile: true);
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text3), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(rootSetupPath + "\\browsers"), text4, SPAclGroupAccessLevel.WSSWPG_ReadExecute, recursive: false, overwrite);
			}
			else
			{
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text2), SPAclGroupAccessLevel.AppBinFolder);
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text3), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(text4), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoDirectoryCopy(rootSetupPath + "\\resources", text, 1, false, (int)overwrite);
			administrationOperation.DoDirectoryCopy(rootSetupPath + "\\bin", text2, 5, false, (int)overwrite);
			administrationOperation.DoSPAspSiteMapFileCopy(rootSetupPath2, rootSetupPath3, LAYOUTS_SITEMAP_NAME, text2, true, true);
			administrationOperation.DoDirectoryCreate(text3, true, 1);
			administrationOperation.DoDirectoryCopy(rootSetupPath + "\\browsers", text4, 1, false, (int)overwrite);
		}
	}

	internal void LogSecurityPolicyChange()
	{
		LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags.None);
	}

	internal void LogSecurityPolicyChange(SPChangeSecurityPolicy.Flags flags)
	{
		if (m_bDisablePolicyLogging)
		{
			return;
		}
		foreach (SPContentDatabase contentDatabase in ContentDatabases)
		{
			if (!contentDatabase.NeedsUpgrade || !(contentDatabase.SchemaVersion < new Version("16.0.0.0")))
			{
				contentDatabase.LogChange(Guid.Empty, SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.SecurityPolicy, (flags == SPChangeSecurityPolicy.Flags.None) ? ((int?)null) : new int?((int)flags));
			}
		}
	}

	public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
	{
		bool? bEnableSsl = null;
		if (m_OutboundMailEnableSslInitialized)
		{
			bEnableSsl = m_OutboundMailEnableSsl;
		}
		UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, m_OutboundMailPort);
	}

	public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort)
	{
		UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, m_OutboundMailUserName, (m_OutboundMailPassword == null) ? null : SPCredentialManager.DecryptWithApplicationCredentialKey(m_OutboundMailPassword));
	}

	public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword)
	{
		bool? bOverrideEnvelopeSender = null;
		if (m_OutboundMailOverrideEnvelopeSenderInitialized)
		{
			bOverrideEnvelopeSender = m_OutboundMailOverrideEnvelopeSender;
		}
		UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, sstrAuthPassword, m_OutboundMailCertificateThumbprint, bOverrideEnvelopeSender);
	}

	internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword, string strCertificateThumbprint, bool? bOverrideEnvelopeSender)
	{
		UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, sstrAuthPassword, strCertificateThumbprint, bOverrideEnvelopeSender, doSelfUpdate: true);
	}

	internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bEnableSsl, int nPort, string strAuthUserName, SecureString sstrAuthPassword, string strCertificateThumbprint, bool? bOverrideEnvelopeSender, bool doSelfUpdate)
	{
		ULS.SendTraceTag(4494608u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating outboud email settings SMTPServer = {0}, From = {1}, ReplyTo = {2}, CodePage = {3}, EnableSsl = {4}, Port = {5}, AuthUserName = {6}, Thumbprint = {7}, OverrideEnvelopeSender = {8}", strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bEnableSsl, nPort, strAuthUserName, strCertificateThumbprint, bOverrideEnvelopeSender);
		Details["UpdateMailSettings"] = "true";
		SPOutboundMailServiceInstance outboundMailServiceInstance = OutboundMailServiceInstance;
		bool flag = false;
		if (!string.IsNullOrEmpty(strOutboundSMTPServer))
		{
			strOutboundSMTPServer = strOutboundSMTPServer.Trim();
		}
		if (string.IsNullOrEmpty(strOutboundSMTPServer))
		{
			OutboundMailServiceInstance = null;
			flag = true;
		}
		else if (outboundMailServiceInstance != null && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(strOutboundSMTPServer, outboundMailServiceInstance.Server.Address))
		{
			flag = false;
		}
		else
		{
			SPServer sPServer = null;
			try
			{
				sPServer = new SPServer(strOutboundSMTPServer, bIsSQlAzure: false);
			}
			catch
			{
				throw new SPException(SPResource.GetString("OutgoingSmtpNotValid"));
			}
			sPServer = base.Farm.Servers.Ensure(sPServer);
			SPOutboundMailService sPOutboundMailService = new SPOutboundMailService(string.Empty, base.Farm);
			sPOutboundMailService.Update(ensure: true);
			SPOutboundMailServiceInstance sPOutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, sPServer);
			sPOutboundMailServiceInstance.Update(ensure: true);
			OutboundMailServiceInstance = sPOutboundMailServiceInstance;
			flag = true;
		}
		if (string.IsNullOrWhiteSpace(strFromAddress))
		{
			OutboundMailSenderAddress = null;
		}
		else
		{
			OutboundMailSenderAddress = strFromAddress.Trim();
		}
		if (string.IsNullOrWhiteSpace(strReplyToAddress))
		{
			OutboundMailReplyToAddress = null;
		}
		else
		{
			OutboundMailReplyToAddress = strReplyToAddress.Trim();
		}
		OutboundMailCodePage = nCodePage;
		OutboundMailEnableSsl = bEnableSsl;
		OutboundMailPort = nPort;
		OutboundMailCertificateThumbprint = strCertificateThumbprint;
		OutboundMailOverrideEnvelopeSender = bOverrideEnvelopeSender;
		if (string.IsNullOrWhiteSpace(strAuthUserName))
		{
			OutboundMailUserName = null;
			OutboundMailPassword = null;
		}
		else
		{
			OutboundMailUserName = strAuthUserName.Trim();
			OutboundMailPassword = sstrAuthPassword;
		}
		if (doSelfUpdate)
		{
			Update();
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

	public void UpdateMmsAccount(SPMobileMessagingAccount account)
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (m_OutboundMmsServiceAccount == null)
		{
			string name = string.Format("MmsAccount - {0}", Guid.NewGuid().ToString("D"));
			m_OutboundMmsServiceAccount = new SPOutboundMobileServiceAccount(name, this);
		}
		m_OutboundMmsServiceAccount.Update(account);
		Update();
	}

	public void UpdateSmsAccount(SPMobileMessagingAccount account)
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (m_OutboundSmsServiceAccount == null)
		{
			string name = string.Format("SmsAccount - {0}", Guid.NewGuid().ToString("D"));
			m_OutboundSmsServiceAccount = new SPOutboundMobileServiceAccount(name, this);
		}
		m_OutboundSmsServiceAccount.Update(account);
		Update();
	}

	internal static void SetVersionOnIisWebSite(string binaryVersion, string buildVersion, DirectoryInfo di, bool force)
	{
		ULS.SendTraceTag(943220787u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Stamping version on IisWebSite({0}, {1}, {2})", new object[3] { binaryVersion, buildVersion, di.FullName }));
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
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled || force)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(text + "\\buildversion.cnf");
					if (fileInfo.Exists)
					{
						using StreamReader streamReader = fileInfo.OpenText();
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
								ULS.SendTraceTag(20492302u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to parse target version from {0} failed", new object[1] { buildVersion }));
							}
							if (version2 == null)
							{
								ULS.SendTraceTag(20492303u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to parse current version from {0} in file {1} failed.", new object[2] { text3, fileInfo.FullName }));
							}
							if (version2 != null && version != null)
							{
								if (version == version2)
								{
									ULS.SendTraceTag(20492304u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} == {1} on {2} .", new object[3]
									{
										version.ToString(),
										version2.ToString(),
										fileInfo.FullName
									}));
								}
								else if (version < version2)
								{
									ULS.SendTraceTag(20492305u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} < {1} on {2} .", new object[3]
									{
										version.ToString(),
										version2.ToString(),
										fileInfo.FullName
									}));
								}
							}
						}
						else
						{
							ULS.SendTraceTag(20492306u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to read version from {0} failed, the line read out is {1}.", new object[2] { fileInfo.FullName, text2 }));
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20492307u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "VERSION LOG: Prevent any possibility of behavior change. Exception: {0}", ex2.ToString());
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
				using StreamWriter streamWriter3 = fileInfo2.CreateText();
				streamWriter3.WriteLine(SPConstants.vtiEncoding);
				streamWriter3.WriteLine(SPConstants.vtiBuildVersionFormat, buildVersion);
				streamWriter3.WriteLine();
				return;
			}
			ULS.SendTraceTag(4477391u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "VERSION LOG (SET): IISBlast is enabled, skipping stamping version on IisWebSite ({0})", di.FullName);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17127008u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Failed to stamp version on IIS Web Site ({0}, {1}, {2}): {3}", binaryVersion, buildVersion, di.FullName, ex3.ToString()));
			throw;
		}
	}

	internal bool MigratePolicyUser(string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		bool result = false;
		foreach (SPPolicyCollection value in m_SecurityPolicies.Values)
		{
			SPPolicy sPPolicy = value[oldLogin];
			if (sPPolicy != null && (allowedOldBinaryIds == null || allowedOldBinaryIds.Contains(sPPolicy.BinaryId, ByteArrayComparer.Comparer)))
			{
				if (value[newLogin] != null)
				{
					value.Remove(newLogin);
				}
				sPPolicy.MigrateUser(newLogin, newBinaryId);
				value.UpdateDictionaries();
				result = true;
			}
		}
		return result;
	}

	internal string GetZoneName(SPUrlZone zone)
	{
		string text = null;
		if ((SPUrlZone)(-1) == zone)
		{
			return "All Zones";
		}
		if (zone == SPUrlZone.Default)
		{
			return "All Zones";
		}
		if (SPUrlZone.Intranet == zone)
		{
			return "Intranet";
		}
		if (SPUrlZone.Internet == zone)
		{
			return "Internet";
		}
		if (SPUrlZone.Custom == zone)
		{
			return "Custom";
		}
		if (SPUrlZone.Extranet == zone)
		{
			return "Extranet";
		}
		return string.Format(CultureInfo.InvariantCulture, "Unknown Zone '{0}'", new object[1] { zone });
	}

	private bool DoesUserHaveDenyPolicyInPlace(string userName)
	{
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		bool flag = false;
		SPPolicyRole specialRole = PolicyRoles.GetSpecialRole(SPPolicyRoleType.DenyAll);
		SPPolicyRole specialRole2 = PolicyRoles.GetSpecialRole(SPPolicyRoleType.DenyWrite);
		SPPolicy sPPolicy = null;
		foreach (SPPolicyCollection value in m_SecurityPolicies.Values)
		{
			sPPolicy = value[userName];
			if (sPPolicy != null && (sPPolicy.PolicyRoleBindings.ContainsById(specialRole.Id) || sPPolicy.PolicyRoleBindings.ContainsById(specialRole2.Id)))
			{
				flag = true;
				break;
			}
			sPPolicy = null;
		}
		if (!flag)
		{
			SPPolicyCollection policies = Policies;
			sPPolicy = policies[userName];
			if (sPPolicy != null && (sPPolicy.PolicyRoleBindings.ContainsById(specialRole.Id) || sPPolicy.PolicyRoleBindings.ContainsById(specialRole2.Id)))
			{
				flag = true;
			}
		}
		return flag;
	}

	public void AddMigrateUserToClaimsPolicy(string userName)
	{
		bool permissionsHaveChanged = false;
		SPPolicy policy = null;
		SPPolicyRole policyRole = null;
		AddMigrateUserToClaimsPolicy(userName, out permissionsHaveChanged, out policy, out policyRole);
	}

	internal string AddMigrateUserToClaimsPolicy(string userName, out bool permissionsHaveChanged, out SPPolicy policy, out SPPolicyRole policyRole)
	{
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(userName);
		string text = null;
		permissionsHaveChanged = false;
		text = (userName = (UseClaimsAuthentication ? sPClaim.ToEncodedString() : userName));
		if (DoesUserHaveDenyPolicyInPlace(userName))
		{
			ULS.SendTraceTag(1431240u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPWebApplication: User '{0}' has a deny web application policy in place for web applicaiton '{1}'.", userName, Name);
			throw new InvalidOperationException();
		}
		if (!UseClaimsAuthentication)
		{
			ULS.SendTraceTag(2482785u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPWebApplication: The web applicaiton '{1}' is not in claims mode.", Name);
			throw new InvalidOperationException();
		}
		policyRole = PolicyRoles.GetSpecialRole(SPPolicyRoleType.FullControl);
		policy = null;
		policy = Policies.Add(userName, "PowerShell Policy");
		if (policy.PolicyRoleBindings.ContainsById(policyRole.Id))
		{
			ULS.SendTraceTag(1431241u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: User '{0}' has already has 'Full Control' rights for web applicaiton '{1}' so we won't remove them.", userName, Name);
		}
		else
		{
			policy.PolicyRoleBindings.Add(policyRole);
			permissionsHaveChanged = true;
			ULS.SendTraceTag(1431242u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPWebApplication: User '{0}' has been granted 'Full Control' rights for web applicaiton '{1}' which will {2}be removed.", userName, Name, permissionsHaveChanged ? string.Empty : "not");
		}
		return text;
	}

	public void ValidateMigrateUserParameters(SPMigrateUserParameters parameters)
	{
		if (parameters == null || !parameters.HasDatabaseToMigrate)
		{
			return;
		}
		foreach (SPContentDatabase item in parameters.DatabasesToMigrate)
		{
			if (null == item.WebApplication)
			{
				ULS.SendTraceTag(2187715u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SPWebApplication '{0}', SPContentDatabase '{1}': Content database is not attatched to SPWebApplication so skipping it.", DisplayName, item.DisplayName);
				throw new ArgumentException(null, "parameters");
			}
			if (item.WebApplication.Id != base.Id)
			{
				ULS.SendTraceTag(2187716u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SPWebApplication '{0}', SPContentDatabase '{1}': Content database belongs to different SPWebApplication '{2}' so skipping it.", DisplayName, item.DisplayName, item.WebApplication.DisplayName);
				throw new ArgumentException(null, "parameters");
			}
		}
	}

	public bool MigrateUsersToClaims(NTAccount account, bool removePermissionsAfter)
	{
		return MigrateUsersToClaims(account, removePermissionsAfter, null);
	}

	public bool MigrateUsersToClaims(NTAccount account, bool removePermissionsAfter, SPMigrateUserParameters parameters)
	{
		if (null == account)
		{
			throw new ArgumentNullException("account");
		}
		SPMigrateEntitiesOperationParameters sPMigrateEntitiesOperationParameters = null;
		sPMigrateEntitiesOperationParameters = ((parameters == null) ? new SPMigrateEntitiesOperationParameters() : new SPMigrateEntitiesOperationParameters(parameters));
		sPMigrateEntitiesOperationParameters.Account = account;
		sPMigrateEntitiesOperationParameters.RemoveAccountPermissionsAfter = removePermissionsAfter;
		bool flag = false;
		try
		{
			if (!UseClaimsAuthentication)
			{
				UseClaimsAuthentication = true;
				Update();
				ULS.SendTraceTag(1431245u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Updated web applicaiton '{0}' to claims.", Name);
			}
			IMigrateUserCallback callback = new SPClaimProviderConvertUserToClaim();
			ULS.SendTraceTag(1431246u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Migrating user to claims for web applicaiton '{0}'.", Name);
			flag = MigrateEntities(callback, sPMigrateEntitiesOperationParameters);
			ULS.SendTraceTag(1431247u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "SPWebApplication: Migrated user to claims for web applicaiton '{0}'.", Name);
			return flag;
		}
		catch (Exception)
		{
			flag = false;
			throw;
		}
	}

	[Obsolete("Deprecated, please use MigrateUsersToClaims.")]
	public void MigrateUsers(bool toClaims)
	{
		if (!toClaims)
		{
			throw new InvalidOperationException();
		}
		IMigrateUserCallback callback = ((!toClaims) ? ((IMigrateUserCallback)new SPClaimProviderConvertUserFromClaim()) : ((IMigrateUserCallback)new SPClaimProviderConvertUserToClaim()));
		MigrateUsers(callback);
	}

	public void MigrateUsers(IMigrateUserCallback callback)
	{
		MigrateUsers(callback, null);
	}

	public bool MigrateUsers(IMigrateUserCallback callback, SPMigrateUserParameters parameters)
	{
		bool flag = false;
		SPMigrateEntitiesOperationParameters sPMigrateEntitiesOperationParameters = null;
		sPMigrateEntitiesOperationParameters = ((parameters == null) ? new SPMigrateEntitiesOperationParameters() : new SPMigrateEntitiesOperationParameters(parameters));
		return MigrateEntities(callback, sPMigrateEntitiesOperationParameters);
	}

	public bool MigrateEntities(IMigrateUserCallback callback, SPMigrateEntitiesOperationParameters parameters)
	{
		bool flag = false;
		SPPrincipalMigrator sPPrincipalMigrator = new SPPrincipalMigrator(this, parameters, callback);
		return sPPrincipalMigrator.Run();
	}

	public bool MigrateEntities(IMigrateEntityForWebApplicationCallback callback, SPMigrateEntitiesOperationParameters parameters)
	{
		bool flag = false;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenTenantMoveMigrateAclStores))
		{
			ISPSiteSubscriptionEnumerator siteSubscriptionEnumerator = new SPSiteSubscriptionEnumerator(this, parameters);
			ICollection<IMigratableSPAclStore> aclStoresToMigrate = MigratableSPAclStores.GetAclStoresToMigrate();
			SPPrincipalMigrator sPPrincipalMigrator = new SPPrincipalMigrator(this, parameters, callback, siteSubscriptionEnumerator, aclStoresToMigrate);
			return sPPrincipalMigrator.Run();
		}
		SPPrincipalMigrator sPPrincipalMigrator2 = new SPPrincipalMigrator(this, parameters, callback);
		return sPPrincipalMigrator2.Run();
	}

	internal static void UnprovisionIisWebSites(bool deleteWebSites, string[] serverComments, string applicationPoolId)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			UnprovisionIisWebSitesAsAdministrator(deleteWebSites, serverComments, applicationPoolId);
		}
		else
		{
			UnprovisionIisWebSitesThroughAdministrationService(deleteWebSites, serverComments, applicationPoolId);
		}
	}

	internal void UpdateAuthenticationSettings(SPUrlZone zone, SPIisSettings newSettings)
	{
		UpdateAuthenticationSettings(zone, newSettings, createJob: true);
	}

	internal void UpdateAuthenticationSettings(SPUrlZone zone, SPIisSettings newSettings, bool createJob)
	{
		SPIisSettings sPIisSettings = IisSettings[zone];
		if (sPIisSettings.UseClaimsAuthentication != newSettings.UseClaimsAuthentication)
		{
			throw new ArgumentException(null, "newSettings");
		}
		if (!newSettings.UseClaimsAuthentication && AuthenticationMode.Forms == newSettings.AuthenticationMode)
		{
			throw new ArgumentException(null, "newSettings");
		}
		if (newSettings.AuthenticationMode != AuthenticationMode.Windows)
		{
			if (!string.IsNullOrEmpty(newSettings.RoleManagerName) && SPUtilityInternal.StsCompareStrings(newSettings.RoleManagerName, newSettings.MembershipProviderName))
			{
				throw new SPException(SPResource.GetString("ProviderErrorNameConflict"));
			}
			foreach (SPUrlZone key in IisSettings.Keys)
			{
				if (key == zone)
				{
					continue;
				}
				SPIisSettings sPIisSettings2 = IisSettings[key];
				string membershipProviderName = sPIisSettings2.MembershipProviderName;
				bool flag = sPIisSettings2.UseClaimsAuthentication && newSettings.UseClaimsAuthentication;
				if (!string.IsNullOrEmpty(membershipProviderName))
				{
					if (!flag && SPUtilityInternal.StsCompareStrings(membershipProviderName, newSettings.MembershipProviderName))
					{
						throw new SPException(SPResource.GetString("MembershipProviderErrorNameConflict"));
					}
					if (SPUtilityInternal.StsCompareStrings(membershipProviderName, newSettings.RoleManagerName))
					{
						throw new SPException(SPResource.GetString("RoleManagerErrorNameConflict"));
					}
				}
				string roleManagerName = sPIisSettings2.RoleManagerName;
				if (!string.IsNullOrEmpty(roleManagerName))
				{
					if (SPUtilityInternal.StsCompareStrings(roleManagerName, newSettings.MembershipProviderName))
					{
						throw new SPException(SPResource.GetString("MembershipProviderErrorNameConflict"));
					}
					if (!flag && SPUtilityInternal.StsCompareStrings(roleManagerName, newSettings.RoleManagerName))
					{
						throw new SPException(SPResource.GetString("RoleManagerErrorNameConflict"));
					}
				}
			}
		}
		sPIisSettings.CopyFrom(newSettings);
		if (sPIisSettings.Details.Count != 0)
		{
			sPIisSettings.Details["Zone"] = Convert.ToString(zone);
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.AuthenticationProviderSetting.Update", DisplayName, sPIisSettings.Details);
		}
		Update();
		Provision();
		Guid.NewGuid();
		if (createJob && base.Farm.TimerService.Instances.Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(this);
			sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationProvisioningJobDefinition.Update();
		}
	}

	internal Dictionary<string, string> CurrentDatabaseDiagnosticStatus()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SecurityIdentifier currentSecurityIdentifier = ApplicationPool.GetCurrentSecurityIdentifier();
		if (currentSecurityIdentifier != null)
		{
			foreach (SPContentDatabase contentDatabase in ContentDatabases)
			{
				if (!dictionary.ContainsKey(contentDatabase.Server))
				{
					try
					{
						bool flag = contentDatabase.HasServerPermission(currentSecurityIdentifier, "VIEW SERVER STATE");
						dictionary[contentDatabase.Server] = flag.ToString();
					}
					catch (SqlException ex)
					{
						dictionary[contentDatabase.Server] = "Fail To Check";
						ULS.SendTraceTag(892744296u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Fail to check server permission for {0} error {1}", new object[2] { contentDatabase.Server, ex.Message }));
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(892744297u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the sid of the application pool {0} account.", ApplicationPool.Name);
		}
		return dictionary;
	}

	private void ProvisionIisWebSites()
	{
		ULS.SendTraceTag(943220788u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPWebApplication.Provision() for {0}", new object[1] { ToString() }));
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			ProvisionIisWebSitesAsAdministrator();
		}
		else
		{
			ProvisionIisWebSitesThroughAdministrationService();
		}
		ULS.SendTraceTag(943220789u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPWebApplication.Provision()");
	}

	private void ProvisionIisWebSitesAsAdministrator()
	{
		ULS.SendTraceTag(943220790u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning {0} Iis Web Sites as a machine admin.", new object[1] { IisSettings.Count }));
		SPIisSettings[] array = new SPIisSettings[IisSettings.Count];
		IisSettings.Values.CopyTo(array, 0);
		SPProvisioningAssistant.ProvisionWebApplication(Name, ApplicationPool.Name, array, this is SPAdministrationWebApplication);
		ULS.SendTraceTag(943220791u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Primary provisioning completed.");
		SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning(array, this is SPAdministrationWebApplication);
	}

	private void ProvisionIisWebSitesThroughAdministrationService()
	{
		ULS.SendTraceTag(943220792u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning {0} Iis Web Sites through the timer service.", new object[1] { IisSettings.Count }));
		int count = IisSettings.Count;
		object[] array = new object[count];
		int num = 0;
		foreach (SPIisSettings value in IisSettings.Values)
		{
			array[num] = value.MarshalForAdminService();
			num++;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		try
		{
			administrationOperation.DoProvisionWebApplication(Name, ApplicationPool.Name, array, this is SPAdministrationWebApplication);
		}
		catch (RemotingException ex)
		{
			ULS.SendTraceTag(943220793u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to provision via timer service.  {0}", new object[1] { ex }));
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	private static void UnprovisionIisWebSitesAsAdministrator(bool deleteWebSites, string[] serverComments, string applicationPoolId)
	{
		ULS.SendTraceTag(943220833u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Unprovisioning as a Machine Admin");
		SPProvisioningAssistant.UnprovisionWebApplication(deleteWebSites, serverComments);
		SPProvisioningAssistant.UnprovisionApplicationPool(applicationPoolId);
	}

	private static void UnprovisionIisWebSitesThroughAdministrationService(bool deleteWebSites, string[] serverComments, string applicationPoolId)
	{
		ULS.SendTraceTag(943220834u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Unprovisioning via the timer job");
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		try
		{
			administrationOperation.DoUnprovisionWebApplication(deleteWebSites, serverComments);
			administrationOperation.DoUnprovisionApplicationPool(applicationPoolId);
		}
		catch (RemotingException ex)
		{
			ULS.SendTraceTag(943220835u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to provision via timer service.  {0}", new object[1] { ex }));
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	private Collection<string> InitializeBlockedFileExtensions()
	{
		return new Collection<string>();
	}

	private Collection<string> InitializeBlockedViewAuditFileExtensions()
	{
		Collection<string> collection = new Collection<string>();
		collection.Add("aspx");
		collection.Add("gif");
		collection.Add("png");
		collection.Add("jpg");
		collection.Add("jpeg");
		collection.Add("css");
		collection.Add("js");
		collection.Add("xml");
		collection.Add("xs");
		collection.Add("master");
		return collection;
	}

	private Collection<string> InitializeFileSavePostProcessExtensions()
	{
		Collection<string> collection = new Collection<string>();
		if (!SPKillSwitch.IsActivated(new Guid("D17AE73D-58D3-43A3-9C12-E7523AB70820"), "05/30/2017", "OneDriveWeb-AddFilePostProcessExtension"))
		{
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (initializationSettings.ContainsKey("FilePostProcessExtensions"))
			{
				string value = initializationSettings.GetValue<string>("FilePostProcessExtensions");
				string[] array = value.Split(';');
				foreach (string text in array)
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

	private Collection<string> InitializeBlockedAspNetExtensions()
	{
		Collection<string> collection = new Collection<string>();
		collection.Add("ashx");
		collection.Add("asmx");
		collection.Add("json");
		collection.Add("soap");
		collection.Add("svc");
		collection.Add("xamlx");
		return collection;
	}

	private void AddSuperReaderPolicy()
	{
		SPPolicyCollection policies = Policies;
		SPPolicyRole specialRole = PolicyRoles.GetSpecialRole(SPPolicyRoleType.FullRead);
		string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
		SPPolicy sPPolicy = policies.Add(value, value);
		sPPolicy.PolicyRoleBindings.Add(specialRole);
	}

	private void EnsureDefaultPolicies()
	{
		AddPolicy(m_ApplicationPool.Username, SPPolicyRoleType.FullControl);
		AddPolicy(base.Farm.TimerService.ProcessIdentity.Username, SPPolicyRoleType.FullControl);
		string value = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
		AddPolicy(value, SPPolicyRoleType.FullRead);
	}

	private void AddPolicy(string username, SPPolicyRoleType roleType)
	{
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		SPPolicyRole specialRole = PolicyRoles.GetSpecialRole(roleType);
		SPPolicy sPPolicy = Policies[username];
		if (sPPolicy == null)
		{
			sPPolicy = Policies.Add(username, username);
		}
		if (sPPolicy.PolicyRoleBindings[specialRole] == null)
		{
			sPPolicy.PolicyRoleBindings.AddById(specialRole.Id);
		}
		if (UseClaimsAuthentication)
		{
			SPClaim sPClaim = SPClaimProviderManager.CreateUserClaim(username, SPOriginalIssuerType.Windows);
			string text = sPClaim.ToEncodedString();
			sPPolicy = Policies[text];
			if (sPPolicy == null)
			{
				sPPolicy = Policies.Add(text, string.Empty);
			}
			if (sPPolicy.PolicyRoleBindings[specialRole] == null)
			{
				sPPolicy.PolicyRoleBindings.AddById(specialRole.Id);
			}
		}
	}

	private string GetCustomPageLocation(SPCustomPage page)
	{
		if (!IsSpo)
		{
			return GetVersionedCustomPageLocation(page, 15);
		}
		return page switch
		{
			SPCustomPage.AccessDenied => "/_LAYOUTS/ACCESSDENIED.ASPX", 
			SPCustomPage.Confirmation => "/_LAYOUTS/CONFIRMATION.ASPX", 
			SPCustomPage.Error => "/_LAYOUTS/ERROR.ASPX", 
			SPCustomPage.Login => "/_LAYOUTS/LOGIN.ASPX", 
			SPCustomPage.RequestAccess => "/_LAYOUTS/REQACC.ASPX", 
			SPCustomPage.Signout => "/_LAYOUTS/SIGNOUT.ASPX", 
			SPCustomPage.WebDeleted => "/_LAYOUTS/WEBDELETED.ASPX", 
			_ => null, 
		};
	}

	private string GetVersionedCustomPageLocation(SPCustomPage page, int compatibilityLevel)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidLayoutsUriCompatibilityLevel(compatibilityLevel))
		{
			ULS.SendTraceTag(8741664u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetVersionedCustomPageLocation called with invalid compatibility level. compatibilityLevel: '{0}'", compatibilityLevel);
			return null;
		}
		string text = Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsFolder(compatibilityLevel).ToUpperInvariant();
		return page switch
		{
			SPCustomPage.AccessDenied => "/" + text + "/ACCESSDENIED.ASPX", 
			SPCustomPage.Confirmation => "/" + text + "/CONFIRMATION.ASPX", 
			SPCustomPage.Error => "/" + text + "/ERROR.ASPX", 
			SPCustomPage.Login => "/" + text + "/LOGIN.ASPX", 
			SPCustomPage.RequestAccess => "/" + text + "/REQACC.ASPX", 
			SPCustomPage.Signout => "/" + text + "/SIGNOUT.ASPX", 
			SPCustomPage.WebDeleted => "/" + text + "/WEBDELETED.ASPX", 
			_ => null, 
		};
	}

	private void PopulateReverseLookupPaths()
	{
		if (m_ReverseLookupMappedPaths != null)
		{
			return;
		}
		Dictionary<string, SPCustomPage> dictionary = new Dictionary<string, SPCustomPage>();
		foreach (SPCustomPage value in Enum.GetValues(typeof(SPCustomPage)))
		{
			string customPageLocation = GetCustomPageLocation(value);
			if (customPageLocation != null)
			{
				dictionary.Add(customPageLocation, value);
			}
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			m_ReverseLookupMappedPaths = dictionary;
		}
	}

	private void PopulateVersionedReverseLookupPaths()
	{
		if (IsSpo)
		{
			ULS.SendTraceTag(8741665u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "PopulateVersionedReverseLookupPaths: The VersionedCustomPages feature is not available.");
			throw new NotImplementedException();
		}
		if (m_VersionedReverseLookupMappedPaths != null)
		{
			return;
		}
		Dictionary<string, KeyValuePair<SPCustomPage, int>> dictionary = new Dictionary<string, KeyValuePair<SPCustomPage, int>>();
		string text = null;
		foreach (SPCustomPage value in Enum.GetValues(typeof(SPCustomPage)))
		{
			text = GetVersionedCustomPageLocation(value, 14);
			if (text != null)
			{
				dictionary.Add(text, new KeyValuePair<SPCustomPage, int>(value, 14));
			}
			text = GetVersionedCustomPageLocation(value, 15);
			if (text != null)
			{
				dictionary.Add(text, new KeyValuePair<SPCustomPage, int>(value, 15));
			}
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			m_VersionedReverseLookupMappedPaths = dictionary;
		}
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		string text = null;
		SPIisSettings sPIisSettings = null;
		try
		{
			text = GetResponseUri(SPUrlZone.Default).ToString();
			sPIisSettings = IisSettings[SPUrlZone.Default];
		}
		catch (KeyNotFoundException)
		{
			throw new SPException(SPResource.GetString("BackupWebApplicationNoDefaultUrl"));
		}
		if (text == null || sPIisSettings == null)
		{
			throw new SPException(SPResource.GetString("BackupWebApplicationNoDefaultUrl"));
		}
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.SetParameter("SPServer", text);
		info.SetParameter("SPName", Name);
		bool flag = false;
		foreach (SPServerBinding serverBinding in sPIisSettings.ServerBindings)
		{
			if (!string.IsNullOrEmpty(serverBinding.HostHeader))
			{
				info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[1] { string.Empty }), serverBinding.HostHeader);
				info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[1] { string.Empty }), serverBinding.Port.ToString(CultureInfo.InvariantCulture));
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			foreach (SPSecureBinding secureBinding in sPIisSettings.SecureBindings)
			{
				if (!string.IsNullOrEmpty(secureBinding.HostHeader))
				{
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[1] { string.Empty }), secureBinding.HostHeader);
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[1] { string.Empty }), secureBinding.Port.ToString(CultureInfo.InvariantCulture));
					flag = true;
					break;
				}
			}
		}
		if (!(this is SPAdministrationWebApplication) && ApplicationPool != null)
		{
			info.SetParameter("IdentityType", ApplicationPool.CurrentIdentityType.ToString());
			info.SetParameter("ApplicationPoolId", ApplicationPool.Name);
			if (ApplicationPool.CurrentIdentityType == IdentityType.SpecificUser)
			{
				info.SetParameter("SPUserName", ApplicationPool.Username);
			}
		}
		foreach (SPUrlZone key in IisSettings.Keys)
		{
			if (key == SPUrlZone.Default)
			{
				continue;
			}
			SPIisSettings sPIisSettings2 = IisSettings[key];
			if (sPIisSettings2 == null)
			{
				continue;
			}
			info.SetParameter(string.Format(CultureInfo.InvariantCulture, "{0}Url", new object[1] { key }), GetResponseUri(key).ToString());
			flag = false;
			foreach (SPServerBinding serverBinding2 in sPIisSettings2.ServerBindings)
			{
				if (!string.IsNullOrEmpty(serverBinding2.HostHeader))
				{
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[1] { key }), serverBinding2.HostHeader);
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[1] { key }), serverBinding2.Port.ToString(CultureInfo.InvariantCulture));
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			foreach (SPSecureBinding secureBinding2 in sPIisSettings2.SecureBindings)
			{
				if (!string.IsNullOrEmpty(secureBinding2.HostHeader))
				{
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[1] { key }), secureBinding2.HostHeader);
					info.SetParameter(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[1] { key }), secureBinding2.Port.ToString(CultureInfo.InvariantCulture));
					flag = true;
					break;
				}
			}
		}
		return true;
	}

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
					Guid featid = new Guid(xmlReader.GetAttribute("Id"));
					Version version = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(xmlReader.GetAttribute("Version"));
					string attribute = xmlReader.GetAttribute("Properties");
					AddFeature(info, featcoll, featid, version, attribute, SPFeatureDefinitionScope.Farm);
				}
			}
		}
		finally
		{
			xmlReader?.Close();
			fileStream?.Close();
		}
	}

	private static void AddFeature(SPRestoreInformation info, SPFeatureCollection featcoll, Guid featid, Version version, string xmlProperties, SPFeatureDefinitionScope featdefScope)
	{
		SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
		if (!string.IsNullOrEmpty(xmlProperties))
		{
			sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
			sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(xmlProperties);
		}
		SPFeature sPFeature = featcoll[featid];
		if (sPFeature == null)
		{
			try
			{
				featcoll.AddInternal(featid, version, sPFeaturePropertyCollection, force: false, fMarkOnly: true, featdefScope);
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
			sPFeature.Properties = sPFeaturePropertyCollection;
			sPFeature.CommitProperties();
		}
		catch (Exception ex2)
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, ex2.Message);
			info.Log(DeploymentLogSeverity.Debug, ex2.StackTrace);
		}
	}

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
			foreach (SPFeature item in (IEnumerable<SPFeature>)features)
			{
				if (!(item.Definition == null))
				{
					string text = item.Definition.RootDirectory;
					int num = text.LastIndexOf("\\") + 1;
					if (num >= 0)
					{
						text = text.Substring(num);
					}
					xmlTextWriter.WriteStartElement("Feature");
					xmlTextWriter.WriteAttributeString("Id", item.DefinitionId.ToString());
					xmlTextWriter.WriteAttributeString("Version", item.Version.ToString(4));
					xmlTextWriter.WriteAttributeString("FeatureDefinitionName", text);
					xmlTextWriter.WriteAttributeString("Properties", SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(item.Properties));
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
			fileStream?.Close();
		}
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (OutboundMailServiceInstance != null)
		{
			info.SetParameter("OutboundMailServer", OutboundMailServiceInstance.Server.Name);
		}
		try
		{
			string path = info.GenerateFileMapping("Features.xml");
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				BackupFeatures(Features, Path.Combine(info.Location, path));
			}
		}
		catch
		{
			throw;
		}
		info.CurrentProgress = 50;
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

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		FlushCaches();
		AppDomains.Initialize(this);
		foreach (SPAppDomain appDomain in AppDomains)
		{
			appDomain.SetCollection(AppDomains);
		}
		m_SecurityPolicyRoles.Initialize(this);
		foreach (SPPolicyCollection value in m_SecurityPolicies.Values)
		{
			value.Initialize(this);
		}
		if (!IsSpo && m_LayoutsMappedPaths != null && m_VersionedLayoutsMappedPaths == null)
		{
			InitializeVersionedCustomDictionary();
			SPVersionedPagePaths sPVersionedPagePaths = null;
			foreach (KeyValuePair<SPCustomPage, string> layoutsMappedPath in m_LayoutsMappedPaths)
			{
				sPVersionedPagePaths = null;
				if (string.IsNullOrEmpty(layoutsMappedPath.Value))
				{
					continue;
				}
				if (!m_VersionedLayoutsMappedPaths.ContainsKey(layoutsMappedPath.Key))
				{
					sPVersionedPagePaths = new SPVersionedPagePaths();
					sPVersionedPagePaths.SetPagePath(14, layoutsMappedPath.Value);
					m_VersionedLayoutsMappedPaths.Add(layoutsMappedPath.Key, sPVersionedPagePaths);
				}
				else if (m_VersionedLayoutsMappedPaths.TryGetValue(layoutsMappedPath.Key, out sPVersionedPagePaths))
				{
					if (sPVersionedPagePaths == null)
					{
						sPVersionedPagePaths = new SPVersionedPagePaths();
						sPVersionedPagePaths.SetPagePath(14, layoutsMappedPath.Value);
						m_VersionedLayoutsMappedPaths[layoutsMappedPath.Key] = sPVersionedPagePaths;
					}
					else
					{
						sPVersionedPagePaths.SetPagePath(14, layoutsMappedPath.Value);
					}
				}
			}
			m_LayoutsMappedPaths = null;
			Update();
		}
		if (!string.IsNullOrWhiteSpace(m_appUserAclString))
		{
			m_appUserAcl = new SPAcl<SPAppUserRights>(m_appUserAclString);
		}
		SPConfigurationDatabase.s_ObjectsInNativeConfigurationCache[base.Id] = true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.Initializing)
		{
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPServer");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewWebApplicationServerName");
				parameterObject.ForceInputLtr = true;
			}
			parameterObject = info.GetParameterObject("SPName");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewWebApplicationName");
			}
			parameterObject = info.GetParameterObject("WHostHeader");
			if (parameterObject != null)
			{
				parameterObject.ForceInputLtr = true;
				parameterObject.InputDescription = SPResource.GetString("RestoreNewWebApplicationHostHeader");
			}
			parameterObject = info.GetParameterObject("WHostHeaderPort");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewWebApplicationHostHeaderPort");
			}
		}
		else
		{
			SPWebApplication sPWebApplication = RestoreGetWebApplication(info);
			if (sPWebApplication != null)
			{
				sPWebApplication.RestoreSetStatusOffline();
			}
		}
		return true;
	}

	private Uri ToUri(string value, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreConnectingWebApplication", value));
		return new Uri(value);
	}

	private SPWebApplication RestoreGetWebApplication(SPRestoreInformation info)
	{
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPServer");
		string value = parameterObject.Value;
		string inputValue = parameterObject.InputValue;
		string value2 = value;
		if (!string.IsNullOrEmpty(inputValue))
		{
			value2 = inputValue;
		}
		Uri requestUri = ToUri(value2, info);
		SPWebApplication sPWebApplication = null;
		try
		{
			return Lookup(requestUri);
		}
		catch (SqlException)
		{
			return Lookup(requestUri);
		}
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation args)
	{
		bool result = true;
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPBackupRestoreParameter parameterObject = args.GetParameterObject("SPServer");
		string value = parameterObject.Value;
		string inputValue = parameterObject.InputValue;
		string value2 = value;
		if (!string.IsNullOrEmpty(inputValue))
		{
			value2 = inputValue;
		}
		Uri uri = ToUri(value2, args);
		SPWebApplication sPWebApplication = RestoreGetWebApplication(args);
		if (sPWebApplication == null)
		{
			Guid id = base.Id;
			if (args.RestoreMethod == SPRestoreMethodType.New)
			{
				Guid id2 = base.Id;
				args.Rename();
				base.Id = id2;
			}
			SPPersistedObject sPPersistedObject = base.Farm.GetObject(base.Id);
			if (sPPersistedObject != null)
			{
				id = Guid.NewGuid();
				args.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Creating new Id - {0} for Web Application - {1} for uri - {2} with old Id - {3}", id.ToString(), Name, uri.ToString(), base.Id.ToString()));
			}
			SPWebService service = ((this is SPAdministrationWebApplication) ? SPWebService.AdministrationService : SPWebService.ContentService);
			IdentityType identityType = IdentityType.NetworkService;
			if (args.Parameters != null && args.Parameters.Contains("IdentityType"))
			{
				identityType = (IdentityType)Enum.Parse(typeof(IdentityType), args.GetParameter("IdentityType"));
			}
			string parameter = args.GetParameter("SPNewUserName");
			string parameter2 = args.GetParameter("SPNewPassword");
			SecureString applicationPoolPassword = (string.IsNullOrEmpty(parameter2) ? null : SPSecureString.FromString(parameter2));
			string text = string.Empty;
			parameterObject = args.GetParameterObject("WHostHeader");
			int iisPort = uri.Port;
			if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
			{
				SPIisSettings sPIisSettings = IisSettings[SPUrlZone.Default];
				if (sPIisSettings != null)
				{
					if (sPIisSettings.ServerBindings != null && sPIisSettings.ServerBindings.Count > 0)
					{
						iisPort = sPIisSettings.ServerBindings[0].Port;
					}
					else if (sPIisSettings.SecureBindings != null && sPIisSettings.SecureBindings.Count > 0)
					{
						iisPort = sPIisSettings.SecureBindings[0].Port;
					}
				}
			}
			bool flag = false;
			if (parameterObject != null)
			{
				string text2 = parameterObject.Value;
				if (string.IsNullOrEmpty(parameterObject.InputValue) && args.RestoreMethod == SPRestoreMethodType.New)
				{
					text2 = null;
				}
				else
				{
					flag = true;
					if (!string.IsNullOrEmpty(parameterObject.InputValue))
					{
						text2 = parameterObject.InputValue;
					}
					int num = text2.IndexOf(":");
					if (num < 0)
					{
						iisPort = 80;
						text = text2;
					}
					else
					{
						text = text2.Substring(0, num);
					}
				}
			}
			parameterObject = args.GetParameterObject("WHostHeaderPort");
			if (parameterObject != null && flag)
			{
				string text3 = parameterObject.Value;
				if (!string.IsNullOrEmpty(parameterObject.InputValue))
				{
					text3 = parameterObject.InputValue;
				}
				iisPort = (string.IsNullOrEmpty(text3) ? 80 : int.Parse(text3, CultureInfo.InvariantCulture));
			}
			string text4 = args.GetParameter("ApplicationPoolId");
			if (string.IsNullOrEmpty(text4))
			{
				text4 = Name;
			}
			if (!SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
			{
				throw new SPException(SPResource.GetString("RestoreWebServiceNotStarted"));
			}
			SPIisSettings sPIisSettings2 = IisSettings[SPUrlZone.Default];
			bool flag2 = false;
			flag2 = ((args.RestoreMethod != SPRestoreMethodType.Overwrite) ? uri.Scheme.Equals("https") : UseSslOnRestore(sPIisSettings2, text, iisPort));
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewWebApplication"));
			DirectoryInfo iisRootDirectory = null;
			if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
			{
				iisRootDirectory = sPIisSettings2.Path;
			}
			SPFarm.Local.ConfigurationDatabase.InvalidateCache(base.Id);
			try
			{
				sPWebApplication = CreateDefaultInstance(service, id, text4, identityType, parameter, applicationPoolPassword, Name, flag2, text, iisPort, sPIisSettings2.AllowAnonymous, iisRootDirectory, uri, sPIisSettings2.DisableKerberos, createDatabase: false, null, null, null, null, null, autoActivateFeatures: false);
			}
			catch (SPDeletedConcurrencyException)
			{
				id = Guid.NewGuid();
				args.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Using new Id {0}.", new object[1] { id.ToString() }));
				sPWebApplication = CreateDefaultInstance(service, id, text4, identityType, parameter, applicationPoolPassword, Name, flag2, text, iisPort, sPIisSettings2.AllowAnonymous, iisRootDirectory, uri, sPIisSettings2.DisableKerberos, createDatabase: false, null, null, null, null, null, autoActivateFeatures: false);
			}
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ProvisioningWebApplication"));
			sPWebApplication.UseClaimsAuthentication = UseClaimsAuthentication;
			SPIisSettings sPIisSettings3 = sPWebApplication.IisSettings[SPUrlZone.Default];
			sPIisSettings3.AllowAnonymous = sPIisSettings2.AllowAnonymous;
			sPIisSettings3.UseBasicAuthentication = sPIisSettings2.UseBasicAuthentication;
			sPIisSettings3.DisableKerberos = sPIisSettings2.DisableKerberos;
			sPIisSettings3.UseWindowsIntegratedAuthentication = sPIisSettings2.UseWindowsIntegratedAuthentication;
			sPWebApplication.Status = SPObjectStatus.Offline;
			sPWebApplication.Update();
			sPWebApplication.Provision();
			sPWebApplication = Lookup(uri);
		}
		else if (args.CanBeRenamed)
		{
			args.SetParameter("SPName", Name);
			sPWebApplication.Name = args.NewName;
			sPWebApplication.Update();
		}
		sPWebApplication.RestoreSetStatusOffline();
		sPWebApplication = Lookup(uri);
		args.SetParameter("WebApplicationId", sPWebApplication.Id);
		foreach (SPBackupRestoreObject child in args.Children)
		{
			if (child.IBackupRestore is SPDatabase || child.IBackupRestore is SPJobDefinition)
			{
				child.Information.SetParameter("Url", uri.ToString());
			}
		}
		args.MergeSPPersistedObjectState(sPWebApplication);
		foreach (SPPolicyCollection value3 in m_SecurityPolicies.Values)
		{
			value3.DirtyPolicyCache();
			value3.UpdateDictionaries();
			value3.UpdatePolicyCache();
		}
		sPWebApplication.Update();
		if (!string.IsNullOrEmpty(inputValue))
		{
			ArrayList arrayList = SPFarm.Local.Properties[s_UrlFixUpPropertyName] as ArrayList;
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				SPFarm.Local.Farm.Properties[s_UrlFixUpPropertyName] = arrayList;
			}
			arrayList.Add(string.Join("\t", value, inputValue, Guid.NewGuid().ToString()));
			SPFarm.Local.Farm.Update();
		}
		args.CurrentProgress = 50;
		if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
		{
			RestoreAlternateAccessMapping(uri, sPWebApplication.AlternateUrls, args);
			MergeTheNonMergedFields(sPWebApplication, this, args);
			sPWebApplication.Update();
		}
		return result;
	}

	private void RestoreSetStatusOffline()
	{
		if (Status != SPObjectStatus.Offline)
		{
			try
			{
				Status = SPObjectStatus.Offline;
				Update();
			}
			catch
			{
				Status = SPObjectStatus.Offline;
				Update();
			}
			Thread.Sleep(g_WaitOfflineStatus);
		}
	}

	private void RestoreAlternateAccessMapping(Uri defaultZoneUri, SPAlternateUrlCollection liveCollection, SPRestoreInformation info)
	{
		SPAlternateUrlCollection sPAlternateUrlCollection = null;
		foreach (SPBackupRestoreObject child in info.Children)
		{
			sPAlternateUrlCollection = child.IBackupRestore as SPAlternateUrlCollection;
			if (sPAlternateUrlCollection != null)
			{
				break;
			}
		}
		if (sPAlternateUrlCollection == null || sPAlternateUrlCollection.Count <= 1)
		{
			return;
		}
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoringAlternateUrls"));
		foreach (int value in Enum.GetValues(typeof(SPUrlZone)))
		{
			SPAlternateUrl redirectUrl = sPAlternateUrlCollection.GetRedirectUrl((SPUrlZone)value);
			if (redirectUrl != null)
			{
				liveCollection.SetRedirectUrl(new SPAlternateUrl(redirectUrl.Uri, redirectUrl.UrlZone));
			}
			SPAlternateUrl responseUrl = sPAlternateUrlCollection.GetResponseUrl((SPUrlZone)value, withFallback: false);
			if (responseUrl != null && (responseUrl.UrlZone != SPUrlZone.Default || (!(defaultZoneUri == null) && !(responseUrl.Uri == defaultZoneUri))))
			{
				liveCollection.SetResponseUrl(new SPAlternateUrl(responseUrl.Uri, responseUrl.UrlZone));
			}
		}
		foreach (SPAlternateUrl item in sPAlternateUrlCollection)
		{
			if (item.UrlZone == SPUrlZone.Default && (defaultZoneUri == null || item.Uri == defaultZoneUri))
			{
				continue;
			}
			SPAlternateUrl sPAlternateUrl = null;
			try
			{
				sPAlternateUrl = new SPAlternateUrl(item.Uri, item.UrlZone);
			}
			catch (UriFormatException)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("AlternateUrlInvalidFormat"));
				continue;
			}
			SPAlternateUrl sPAlternateUrl2 = liveCollection[item.Uri];
			if (sPAlternateUrl2 != null)
			{
				if (sPAlternateUrl2.UrlZone != sPAlternateUrl.UrlZone)
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CannotModifyOutgoingZoneUrl", SPAlternateUrl.GetZoneName(sPAlternateUrl2.UrlZone), sPAlternateUrl2.IncomingUrl));
					continue;
				}
				liveCollection.Delete(sPAlternateUrl2.Uri.ToString(), update: false, throwIfNotFound: false);
			}
			SPAlternateUrl responseUrl2 = liveCollection.GetResponseUrl(sPAlternateUrl.UrlZone);
			if (responseUrl2 == null)
			{
				liveCollection.SetResponseUrl(sPAlternateUrl);
			}
			else
			{
				liveCollection.Add(sPAlternateUrl, fUpdate: false, throwIfExists: false);
			}
		}
		liveCollection.Update();
	}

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
			foreach (KeyValuePair<SPCustomPage, string> layoutsMappedPath in oldObject.m_LayoutsMappedPaths)
			{
				if (!string.IsNullOrEmpty(layoutsMappedPath.Value))
				{
					liveObject.UpdateMappedPage(layoutsMappedPath.Key, layoutsMappedPath.Value);
				}
			}
		}
		if (oldObject.m_VersionedLayoutsMappedPaths != null)
		{
			if (liveObject.m_VersionedLayoutsMappedPaths == null)
			{
				liveObject.InitializeVersionedCustomDictionary();
			}
			foreach (KeyValuePair<SPCustomPage, SPVersionedPagePaths> versionedLayoutsMappedPath in oldObject.m_VersionedLayoutsMappedPaths)
			{
				if (versionedLayoutsMappedPath.Value == null)
				{
					continue;
				}
				foreach (int compatibilityLevel in versionedLayoutsMappedPath.Value.CompatibilityLevels)
				{
					if (versionedLayoutsMappedPath.Value.GetPagePath(compatibilityLevel) != null)
					{
						liveObject.UpdateVersionedMappedPage(versionedLayoutsMappedPath.Key, compatibilityLevel, versionedLayoutsMappedPath.Value.GetPagePath(compatibilityLevel));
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
				SPServer newObj = new SPServer(parameterObject.Value, bIsSQlAzure: false);
				newObj = SPFarm.Local.Servers.Ensure(newObj);
				SPOutboundMailServiceInstance sPOutboundMailServiceInstance = new SPOutboundMailServiceInstance(string.Empty, newObj);
				sPOutboundMailServiceInstance.Update(ensure: true);
				liveObject.SetOutboundMailServiceInstance(sPOutboundMailServiceInstance, isRestore: true);
			}
		}
		catch (Exception ex)
		{
			string message = SPResource.GetString("RestoreWebApplicationCreatingOutboundMailServiceFailed", parameterObject.Value) + "\n\t" + ex.Message;
			info.Log(SPBackupRestoreLogSeverity.Error, message);
			info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
		}
		liveObject.m_OfficialFileUrl = oldObject.m_OfficialFileUrl;
		liveObject.m_OfficialFileName = oldObject.m_OfficialFileName;
		if (info == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPUrlZone key in oldObject.IisSettings.Keys)
		{
			SPIisSettings sPIisSettings = oldObject.IisSettings[key];
			if (sPIisSettings == null)
			{
				continue;
			}
			SPIisSettings sPIisSettings2 = null;
			if (liveObject.IisSettings.ContainsKey(key))
			{
				sPIisSettings2 = liveObject.IisSettings[key];
			}
			else
			{
				SPBackupRestoreParameter parameterObject2 = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "{0}Url", new object[1] { key }));
				if (parameterObject2 == null)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreWebApplicationUrlZoneNotDefined", SPAlternateUrl.GetZoneName(key)));
					continue;
				}
				Uri uri = ToUri(parameterObject2.Value, info);
				string text = null;
				int iisPort = uri.Port;
				if (sPIisSettings.ServerBindings != null && sPIisSettings.ServerBindings.Count > 0)
				{
					iisPort = sPIisSettings.ServerBindings[0].Port;
				}
				else if (sPIisSettings.SecureBindings != null && sPIisSettings.SecureBindings.Count > 0)
				{
					iisPort = sPIisSettings.SecureBindings[0].Port;
				}
				bool flag2 = false;
				SPBackupRestoreParameter parameterObject3 = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}", new object[1] { key }));
				if (parameterObject3 != null)
				{
					string text2 = parameterObject3.Value;
					if (string.IsNullOrEmpty(parameterObject3.InputValue) && info.RestoreMethod == SPRestoreMethodType.New)
					{
						text2 = null;
					}
					else
					{
						flag2 = true;
						if (!string.IsNullOrEmpty(parameterObject3.InputValue))
						{
							text2 = parameterObject3.InputValue;
						}
						int num = text2.IndexOf(":");
						text = ((num < 0) ? text2 : text2.Substring(0, num));
					}
				}
				parameterObject3 = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "WHostHeader{0}Port", new object[1] { key }));
				if (parameterObject3 != null && flag2)
				{
					string text3 = parameterObject3.Value;
					if (!string.IsNullOrEmpty(parameterObject3.InputValue))
					{
						text3 = parameterObject3.InputValue;
					}
					iisPort = (string.IsNullOrEmpty(text3) ? 80 : int.Parse(text3, CultureInfo.InvariantCulture));
				}
				try
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewWebApplication", SPAlternateUrl.GetZoneName(key)));
					bool secureSocketsLayer = UseSslOnRestore(sPIisSettings, text, iisPort);
					sPIisSettings2 = liveObject.CreateIisSettingsObject(sPIisSettings.ServerComment, secureSocketsLayer, text, iisPort, sPIisSettings.AllowAnonymous, sPIisSettings.DisableKerberos, sPIisSettings.Path, liveObject.Farm);
					liveObject.IisSettings.Add(key, sPIisSettings2);
					liveObject.AlternateUrls.SetResponseUrl(new SPAlternateUrl(uri, key));
					liveObject.AlternateUrls.Update();
					flag = true;
				}
				catch (Exception ex2)
				{
					string message2 = SPResource.GetString("RestoreWebApplicationCreatingUrlZoneFailed") + "\n\t" + ex2.Message;
					info.Log(SPBackupRestoreLogSeverity.Error, message2);
					info.Log(DeploymentLogSeverity.Debug, ex2.StackTrace);
				}
			}
			if (sPIisSettings2 != null)
			{
				DirectoryInfo path = sPIisSettings2.Path;
				sPIisSettings2.SetStateXml(sPIisSettings.GetStateXml().DocumentElement.ChildNodes, isMerge: true, bResolveMissingTypes: false);
				if (path != sPIisSettings2.Path)
				{
					sPIisSettings2.Path = path;
				}
				liveObject.Update();
				flag = true;
			}
		}
		if (flag)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreWebApplicationUrlZoneProvisioning"));
			liveObject.Update();
			liveObject.Provision();
		}
	}

	private bool UseSslOnRestore(SPIisSettings iisSettings, string hostHeader, int iisPort)
	{
		bool result = false;
		bool flag = false;
		if (hostHeader == null)
		{
			hostHeader = string.Empty;
		}
		foreach (SPServerBinding serverBinding in iisSettings.ServerBindings)
		{
			if (serverBinding.Port == iisPort && string.Equals(serverBinding.HostHeader, hostHeader, StringComparison.OrdinalIgnoreCase))
			{
				result = false;
				flag = true;
			}
		}
		if (!flag)
		{
			foreach (SPSecureBinding secureBinding in iisSettings.SecureBindings)
			{
				if (secureBinding.Port == iisPort && string.Equals(secureBinding.HostHeader, hostHeader, StringComparison.OrdinalIgnoreCase))
				{
					result = true;
					flag = true;
					break;
				}
			}
		}
		return result;
	}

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

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		bool result = true;
		if (info == null || info.Parameters == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		Guid guid = new Guid(info.GetParameter("WebApplicationId"));
		ULS.SendTraceTag(1731748215u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Refresh the object cache with the latest version of web application, id : {0}", guid);
		SPWebApplication sPWebApplication = (SPWebApplication)base.Farm.ConfigurationDatabase.GetObject(guid, checkInMemoryCache: false, checkFileSystemCache: false);
		if (sPWebApplication != null)
		{
			string parameter = info.GetParameter("Features.xml");
			if (!string.IsNullOrEmpty(parameter))
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFeatures"));
				Thread.Sleep(g_WaitOfflineStatus);
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						RestoreFeatures(sPWebApplication.Features, info, Path.Combine(info.Location, parameter));
					}
				}
				catch
				{
					throw;
				}
			}
			if (sPWebApplication.Status == SPObjectStatus.Offline)
			{
				sPWebApplication.Status = SPObjectStatus.Online;
				sPWebApplication.Update();
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Web application {0} does not have the expected offline status in post restore", new object[1] { guid }));
			}
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Creating SPWebApplicationProvisioningJobDefinition for {0}", new object[1] { guid }));
				SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(sPWebApplication);
				sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				sPWebApplicationProvisioningJobDefinition.Update();
			}
		}
		else
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Can not find web application {0} in post restore", new object[1] { guid }));
		}
		return result;
	}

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
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("WssWebApplicationDescription"));
		if (AlternateUrls != null && AlternateUrls.Count > 1)
		{
			AlternateUrls.AddBackupObjects(sPBackupRestoreObject);
		}
		foreach (SPContentDatabase contentDatabase in ContentDatabases)
		{
			((IBackupRestore)contentDatabase)?.AddBackupObjects(sPBackupRestoreObject);
		}
		sPBackupRestoreObject.AddSPPersistedChildren();
	}

	public bool CurrentUserIgnoreThrottle()
	{
		if (LargeListThrottleSettings.IsInUnthrottledWindowNow())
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
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			securityIdentifier = windowsIdentity.User;
		}
		else
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val != null && ((IIdentity)val).IsAuthenticated)
			{
				Claim singleClaim = val.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider);
				if (singleClaim == null)
				{
					ULS.SendTraceTag(1735288633u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "CurrentUserIgnoreThrottle(): Observed an authenticated IClaimsIdentity for '{0}' without an IdentityProvider claim.", ((IIdentity)val).Name);
					return false;
				}
				if (SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows))
				{
					try
					{
						Claim singleClaim2 = val.Claims.GetSingleClaim(SPClaimTypes.UserLogonName);
						NTAccount nTAccount = new NTAccount(singleClaim2.Value);
						securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1718051120u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplication.CurrentUserIgnoreThrottle() encountered claims-related error: {0}", ex.Message);
					}
				}
			}
		}
		if (base.Farm.AdminAppPoolSid != null && securityIdentifier == base.Farm.AdminAppPoolSid)
		{
			ULS.SendTraceTag(1700947257u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user can ignore throttle.");
			return true;
		}
		return false;
	}

	internal static SPContentDatabase AddContentDatabaseFromScratch(SPWebApplication application, string strDatabaseServer, string strDatabase)
	{
		int cSiteWarning = 2000;
		int cSiteLimit = 5000;
		bool bAssignDatabaseId = false;
		int iAddFlags = 128;
		return AddContentDatabase(application, strDatabaseServer, strDatabase, null, null, cSiteWarning, cSiteLimit, bAssignDatabaseId, iAddFlags);
	}

	internal static SPContentDatabase AddContentDatabase(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, int cSiteWarning, int cSiteLimit, bool bAssignDatabaseId, int iAddFlags)
	{
		return AddContentDatabase(application, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, null, cSiteWarning, cSiteLimit, bAssignDatabaseId, iAddFlags);
	}

	internal static SPContentDatabase AddContentDatabase(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, string strDatabaseFailOverServer, int cSiteWarning, int cSiteLimit, bool bAssignDatabaseId, int iAddFlags)
	{
		SPContentDatabase sPContentDatabase = null;
		Guid lockId = Guid.Empty;
		bool bForce = (iAddFlags & 1) != 0;
		if (application.UseLatestDatabaseSchema)
		{
			iAddFlags |= 0x80;
		}
		iAddFlags |= 2;
		try
		{
			lockId = SPLock.AcquireObjectLock(application, bForce, 120);
			application = (SPWebApplication)SPFarm.Local.GetObject(application.Id);
			Guid newDatabaseId = (bAssignDatabaseId ? Guid.NewGuid() : Guid.Empty);
			return application.ContentDatabases.Add(newDatabaseId, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, strDatabaseFailOverServer, cSiteWarning, cSiteLimit, 0, !bAssignDatabaseId, lockId, iAddFlags);
		}
		finally
		{
			SPLock.ReleaseObjectLock(lockId);
		}
	}

	internal static SPContentDatabase RegisterContentDatabaseObject(SPWebApplication application, string strDatabaseServer, string strDatabase, string strDatabaseUser, string strDatabasePassword, string strDatabaseFailoverServer, int cSiteWarning, int cSiteLimit, Guid gDatabaseId, bool bSqlAzure, int iAddFlags)
	{
		SPContentDatabase sPContentDatabase = null;
		Guid lockId = Guid.Empty;
		bool bForce = (iAddFlags & 1) != 0;
		bool skipWebApplicationUpdate = (iAddFlags & 0x400) != 0;
		try
		{
			lockId = SPLock.AcquireObjectLock(application, bForce, 120);
			application = (SPWebApplication)SPFarm.Local.GetObject(application.Id);
			return application.ContentDatabases.AddDatabaseObjectOnly(gDatabaseId, strDatabaseServer, strDatabase, strDatabaseUser, strDatabasePassword, strDatabaseFailoverServer, cSiteWarning, cSiteLimit, bSqlAzure, 0, lockId, skipWebApplicationUpdate);
		}
		finally
		{
			SPLock.ReleaseObjectLock(lockId);
		}
	}

	public void EnsureDefaultJobs()
	{
		if (!IsAdministrationWebApplication)
		{
			SPTimerService.EnsureDefaultWebApplicationJobs(this);
		}
	}

	private static void DoStaticWebApplicationConfiguration(SPWebApplication app, SPWebService service)
	{
		bool value = service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth");
		if (app is SPAdministrationWebApplication)
		{
			ULS.SendTraceTag(4801365u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping static configuration for central admin.");
			return;
		}
		if (!value)
		{
			ULS.SendTraceTag(4801366u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping static configuration since it wasn't asked for.");
			return;
		}
		SPIisSettings sPIisSettings = CreateInternetZoneIisSettings(app, service);
		List<SPAuthenticationProvider> internetZoneAuthProviders = GetInternetZoneAuthProviders(app, service);
		if (sPIisSettings != null)
		{
			app.IisSettings.Add(SPUrlZone.Internet, sPIisSettings);
		}
		List<SPAuthenticationProvider> defaultZoneAuthProviders = GetDefaultZoneAuthProviders(app, service);
		if (defaultZoneAuthProviders != null)
		{
			string value2 = service.Farm.InitializationSettings.GetValue<string>("FBASignInRedirectUrl");
			Uri result = null;
			if (!Uri.TryCreate(value2, UriKind.RelativeOrAbsolute, out result))
			{
				string text = SPResource.GetString("FBARedirectUrlNotValid", value2);
				ULS.SendTraceTag(4801367u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			ULS.SendTraceTag(4801368u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling claims auth on web app.");
			app.UseClaimsAuthentication = true;
			SPIisSettings sPIisSettings2 = app.IisSettings[SPUrlZone.Default];
			if (sPIisSettings2 != null)
			{
				sPIisSettings2.ClaimsAuthenticationRedirectionUrl = result;
				sPIisSettings2.ReplaceClaimsAuthenticationProviders(defaultZoneAuthProviders);
			}
		}
		if (internetZoneAuthProviders != null)
		{
			sPIisSettings = app.IisSettings[SPUrlZone.Internet];
			if (sPIisSettings != null)
			{
				ULS.SendTraceTag(4801369u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating internet zone auth providers.");
				sPIisSettings.ReplaceClaimsAuthenticationProviders(internetZoneAuthProviders);
			}
		}
	}

	private static SPIisSettings CreateInternetZoneIisSettings(SPWebApplication app, SPWebService service)
	{
		SPIisSettings sPIisSettings = null;
		bool value = service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth");
		bool value2 = service.Farm.InitializationSettings.GetValue<bool>("ConfigureIisInternetSettings");
		if (!value)
		{
			ULS.SendTraceTag(4801370u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Skipping internet zone/claims configuration since static web app auth configuration is not enabled.");
		}
		else if (app is SPAdministrationWebApplication)
		{
			ULS.SendTraceTag(4801371u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping internet zone/claims configuration on admin web app.");
		}
		else if (value2)
		{
			ULS.SendTraceTag(4801372u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring static internet zone/claims configuration.");
			SPIisSettings sPIisSettings2 = app.IisSettings[SPUrlZone.Default];
			sPIisSettings = new SPIisSettings(sPIisSettings2.ServerComment, allowAnonymous: true, disableKerberos: true, new SPServerBinding(":80:"), null, sPIisSettings2.Path);
			sPIisSettings.PreferredInstanceId = sPIisSettings2.PreferredInstanceId;
		}
		return sPIisSettings;
	}

	private static List<SPAuthenticationProvider> GetDefaultZoneAuthProviders(SPWebApplication app, SPWebService service)
	{
		if (!service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth"))
		{
			ULS.SendTraceTag(4801373u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Skipping default zone/claims configuration since static web app auth configuration is not enabled.");
			return null;
		}
		if (app is SPAdministrationWebApplication)
		{
			ULS.SendTraceTag(4801374u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping default zone/claims configuration on admin web app.");
			return null;
		}
		List<SPAuthenticationProvider> list = new List<SPAuthenticationProvider>();
		if (service.Farm.InitializationSettings.GetValue<bool>("ConfigureWindowsAuthProvider"))
		{
			ULS.SendTraceTag(4801375u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring windows auth.");
			bool value = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthAllowAnonymous");
			bool value2 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthDisableKerberos");
			bool value3 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthUseWindowsIntegratedAuthentication");
			bool value4 = service.Farm.InitializationSettings.GetValue<bool>("WindowsAuthUseBasicAuthentication");
			ULS.SendTraceTag(4801376u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Windows auth settings - allowAnonymous: {0}, disableKerberos: {1}, useWindowsIntegratedAuthentication {2}, useBasicAuthentication: {3}.", value, value2, value3, value4);
			SPWindowsAuthenticationProvider sPWindowsAuthenticationProvider = new SPWindowsAuthenticationProvider();
			sPWindowsAuthenticationProvider.AllowAnonymous = value;
			sPWindowsAuthenticationProvider.DisableKerberos = value2;
			sPWindowsAuthenticationProvider.UseBasicAuthentication = value4;
			sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication = value3;
			list.Add(sPWindowsAuthenticationProvider);
		}
		if (service.Farm.InitializationSettings.GetValue<bool>("ConfigureFBAClaimProvider"))
		{
			ULS.SendTraceTag(4801377u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Configuring claims FBA.");
			string value5 = service.Farm.InitializationSettings.GetValue<string>("FBAClaimProviderName");
			string value6 = service.Farm.InitializationSettings.GetValue<string>("FBAMembershipProviderName");
			string value7 = service.Farm.InitializationSettings.GetValue<string>("FBARoleProviderName");
			ULS.SendTraceTag(4801378u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Claims FBA settings - claimProviderName: {0}, membershipProviderName: {1}, roleProviderName: {2}.", value5, value6, value7);
			SPFormsAuthenticationProvider sPFormsAuthenticationProvider = new SPFormsAuthenticationProvider(value6, value7);
			sPFormsAuthenticationProvider.ClaimProviderName = value5;
			list.Add(sPFormsAuthenticationProvider);
		}
		return list;
	}

	private static List<SPAuthenticationProvider> GetInternetZoneAuthProviders(SPWebApplication app, SPWebService service)
	{
		if (!service.Farm.InitializationSettings.GetValue<bool>("StaticConfigureWebAppAuth"))
		{
			ULS.SendTraceTag(4801379u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Skipping internet zone/claims configuration since static web app auth configuration is not enabled.");
		}
		else if (app is SPAdministrationWebApplication)
		{
			ULS.SendTraceTag(4801408u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping internet zone/claims configuration on admin web app.");
			return null;
		}
		return new List<SPAuthenticationProvider>();
	}

	internal bool ShouldSelfServiceCreateIndividualSite(SPWeb web)
	{
		if (!SelfServiceCreateIndividualSite)
		{
			return web.Site.SiteSubscription != null;
		}
		return true;
	}

	public void RefreshDMS()
	{
		SPWebDMSRefreshJobDefinition sPWebDMSRefreshJobDefinition = JobDefinitions.GetValue(typeof(SPWebDMSRefreshJobDefinition), "job-webdms-refresh") as SPWebDMSRefreshJobDefinition;
		if (sPWebDMSRefreshJobDefinition == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SPwebDMSRefresh.");
			sPWebDMSRefreshJobDefinition = new SPWebDMSRefreshJobDefinition(this);
			sPWebDMSRefreshJobDefinition.RunNow();
		}
	}

	public void ClearSPSiteCache()
	{
		SPSiteCacheClearJobDefinition sPSiteCacheClearJobDefinition = JobDefinitions.GetValue(typeof(SPSiteCacheClearJobDefinition), "job-sitelookup-clear") as SPSiteCacheClearJobDefinition;
		if (sPSiteCacheClearJobDefinition == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SPSiteCacheClearJob.");
			sPSiteCacheClearJobDefinition = new SPSiteCacheClearJobDefinition(this);
			sPSiteCacheClearJobDefinition.RunNow();
		}
	}
}
