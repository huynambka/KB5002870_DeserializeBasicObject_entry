using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using AbsBlobStore.Migration;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Site", ServerTypeId = "{E1BB82E8-0D1E-4e52-B90C-684802AB4EF6}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/site", PatchUpdateMethodClientName = "RestUpdate")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPWorkItemHost))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(IUpgradable))]
[SubsetCallableType]
[Upgradable]
public class SPSite : IDisposable, ISPWorkItemHost, IUpgradable
{
	private class SPWebCollectionProvider : SPWebCollection.ISPWebCollectionProvider
	{
		private SPSite m_Site;

		public Guid SiteId => m_Site.ID;

		public uint DefaultLanguage => m_Site.RootWeb.Language;

		public string DefaultWebTemplate => m_Site.RootWeb.WebTemplate;

		public string ParentServerRelativeUrl => m_Site.ServerRelativeUrl;

		internal SPWebCollectionProvider(SPSite site)
		{
			m_Site = site;
		}

		public void GetWebsData(out string[] strNames, out string[] strServiceRelUrls, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] guidAppInstanceIds)
		{
			m_Site.Request.GetAllWebsOfSite(m_Site.Url, out var pvarWebs, out var pvarWebIds, out var pvarParentWebs, out var pvarLangs, out var pvarTitles, out var pvarUIVersions, out var pvarFlags, out var pvarWebTemplates, out var pvarConfigurations, out var pvarMasterUrls, out var pvarCustomMasterUrls, out var pvarAppInstanceIds);
			string[] array = (string[])pvarWebs;
			string[] array2 = (string[])pvarParentWebs;
			strNames = new string[array.Length];
			strServiceRelUrls = new string[array.Length];
			guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarWebIds);
			nLanguages = (int[])pvarLangs;
			strTitles = (string[])pvarTitles;
			nUIVersions = Array.ConvertAll((short[])pvarUIVersions, Convert.ToInt32);
			nFlags = (int[])pvarFlags;
			strMasterUrls = (string[])pvarMasterUrls;
			strCustomMasterUrls = (string[])pvarCustomMasterUrls;
			strDescriptions = null;
			strCreationTimes = null;
			strModifiedTimes = null;
			strUserModifiedTimes = null;
			bUserIsWebAdmins = null;
			nWebTemplates = (int[])pvarWebTemplates;
			nProvisionConfigs = (short[])pvarConfigurations;
			nMeetingCounts = null;
			for (int i = 0; i < array.Length; i++)
			{
				strServiceRelUrls[i] = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(array[i], m_Site.ServerRelativeUrl);
				strNames[i] = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(array[i], array2[i]);
			}
			guidAppInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarAppInstanceIds);
		}

		public string GetSubWebTemplateName(int templateID, uint language)
		{
			string result = null;
			if (!string.IsNullOrWhiteSpace(m_Site.Url))
			{
				result = m_Site.Request.WebTemplateNameFromWebTemplateID(m_Site.Url, templateID, language);
			}
			return result;
		}

		public SPWeb OpenWeb(string name)
		{
			return m_Site.OpenWeb(name);
		}

		public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere)
		{
			return m_Site.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty, Guid.Empty, createSystemCatalogs: true, Guid.Empty, null);
		}

		public SPWeb CreateWeb(string strWebUrl)
		{
			return m_Site.CreateWeb(strWebUrl);
		}

		public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
		{
			return m_Site.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty, Guid.Empty, createSystemCatalogs: true, appInstanceId, null);
		}
	}

	private class SPSharingProperties
	{
		private static JsonSerializerSettings JsonSettings;

		public SharingLinkKind DefaultLinkType { get; set; }

		public Microsoft.SharePoint.Sharing.Role DefaultLinkPermission { get; set; }

		public SPSharingProperties()
		{
			DefaultLinkType = SharingLinkKind.Uninitialized;
			DefaultLinkPermission = Microsoft.SharePoint.Sharing.Role.None;
		}

		public void DeserializeFromString(string data)
		{
			if (!string.IsNullOrEmpty(data))
			{
				SPSharingProperties sPSharingProperties = null;
				try
				{
					sPSharingProperties = JsonConvert.DeserializeObject<SPSharingProperties>(data, JsonSettings);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36775814u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingProperties::DeserializeFromString(): Failed to deserialize sharing properties from JSON string, {0}. Exception: {1}", data, ex);
				}
				if (sPSharingProperties != null)
				{
					DefaultLinkType = sPSharingProperties.DefaultLinkType;
					DefaultLinkPermission = sPSharingProperties.DefaultLinkPermission;
				}
			}
		}

		public string SerializeToString()
		{
			return JsonConvert.SerializeObject((object)this);
		}

		static SPSharingProperties()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			JsonSerializerSettings val = new JsonSerializerSettings();
			val.NullValueHandling = (NullValueHandling)1;
			val.MissingMemberHandling = (MissingMemberHandling)0;
			JsonSettings = val;
		}
	}

	internal enum BackupPropertyFlags : byte
	{
		ADMode = 1,
		WriteLock = 2,
		ReadOnlyMode = 4,
		KeepABSId = 8
	}

	[ClientCallableType]
	public enum SandboxedCodeActivationCapabilities
	{
		Check = 1,
		Disabled,
		Enabled
	}

	[Flags]
	internal enum BitField : uint
	{
		writeLock = 1u,
		readLock = 2u,
		otherLock = 4u,
		diskLock = 8u,
		bandwidthLock = 0x10u,
		nonpaymentLock = 0x20u,
		violationLock = 0x40u,
		diskLockMsgSent = 0x80u,
		bandwidthLockMsgSent = 0x100u,
		userLockMsgSent = 0x200u,
		diskWarningSent = 0x400u,
		bandwidthWarningSent = 0x800u,
		recycleBinDisabled = 0x1000u,
		syndicationDisabled = 0x2000u,
		emailDisabled = 0x4000u,
		mayHaveSiteAlerts = 0x8000u,
		trimAuditLog = 0x10000u,
		readOnlyLock = 0x20000u,
		prescanned = 0x40000u,
		userAccountRestriction = 0x80000u,
		userSolutionActivated = 0x100000u,
		resourceWarnSent = 0x200000u,
		resourceMaxSent = 0x400000u,
		resourceMaxLock = 0x800000u,
		hasSiteScopedUserCustomActions = 0x1000000u,
		uiVersionConfigurationEnabled = 0x2000000u,
		shareByLinkEnabled = 0x4000000u,
		tenantAdministrationSite = 0x8000000u,
		userDefinedWorkflowsDisabled = 0x10000000u,
		httpsHostHeaderSiteUrlScheme = 0x20000000u,
		clientObjectModelBypassUseRemoteAPIsPermission = 0x40000000u,
		shareByEmailEnabled = 0x80000000u,
		Invalid = uint.MaxValue
	}

	[Flags]
	internal enum LifeCycleFlagField
	{
		InheritAllowUpgradeSetting = 1,
		AllowUpgrade = 2,
		Upgrading = 4,
		NotInheritAllowEvalSite = 8,
		AllowEvalSite = 0x10,
		MaintenanceMode = 0x20,
		Archived = 0x40,
		DatabaseReadOnly = 0x80,
		HideSystemStatusBar = 0x100,
		SiteReadOnlyLock = 0x200,
		NeedsB2BUpgrade = 0x400,
		QueuedForFeatureUpgrade = 0x800,
		UpgradeScheduled = 0x1000,
		MoveStateMask = 0x6000,
		QueyedForUpgradeBuildVersion = -65536,
		Invalid = -1
	}

	[Flags]
	internal enum SiteFlags2Field : long
	{
		MemberScopeRuleApplied = 1L,
		AllowGuestUserSignIn = 2L,
		AsyncFeatureActivationPending = 4L,
		ThicketSupportDisabled = 8L,
		RestrictedDomainEnabled = 0x20L,
		RestrictToRegionMask = 0xC0L,
		PrivateGroupSet = 0x100L,
		PrivateGroup = 0x200L,
		DisableAppViews = 0x400L,
		DisableFlows = 0x800L,
		ContentTypesAndFieldActivationPending = 0x1000L,
		ShowPeoplePickerSuggestionsForGuestUsers = 0x2000L,
		BlockDownloadOfViewableFilesOnUnmanagedDevices = 0x4000L,
		BlockDownloadOfAllFilesOnUnmanagedDevices = 0x8000L,
		CommentsOnSitePagesDisabled = 0x10000L,
		HighWriteVolume = 0x20000L,
		RequireMFA = 0x40000L,
		ViewOnlyForBlockDownloadPolicy = 0x80000L,
		BlockAccessFromUnmanagedDevices = 0x100000L,
		SocialBarOnSitePagesDisabled = 0x200000L,
		BlockClientSidePreviewersOnUnmanagedDevices = 0x400000L,
		Invalid = -1L
	}

	public struct UsageInfo
	{
		public long Storage;

		public long Bandwidth;

		public long Visits;

		public long Hits;

		public long DiscussionStorage;
	}

	public enum StorageManagementInformationType : uint
	{
		List = 1u,
		DocumentLibrary,
		Document
	}

	public enum StorageManagementSortedOn : uint
	{
		Size,
		Date
	}

	public enum StorageManagementSortOrder : uint
	{
		Increasing = 16u,
		Decreasing
	}

	private enum StorageManagementListColumns
	{
		Size,
		ListGuid,
		WebGuid,
		ModifiedDate,
		TemplateId,
		Directory,
		LeafName,
		IconUrl,
		Title,
		ItemCount,
		WebTemplate,
		Language,
		WebUrl
	}

	private enum StorageManagementDocColumns
	{
		TotalSize,
		ModifiedDate,
		DocumentGuid,
		Directory,
		LeafName,
		Size,
		SetupPath,
		SizeOfWebParts,
		SizeOfVersions,
		RowId,
		WebGuid,
		ListGuid,
		WebUrl,
		WebLocale,
		SizeOfType1WebParts
	}

	private enum ListType
	{
		List = 1,
		DocumentLibrary
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal enum StorageMetricsOrderByColumn
	{
		Min = 0,
		TotalSize = 0,
		LastModified = 1,
		Max = 2
	}

	internal class ScopeInfo
	{
		public Guid WebId;

		public Guid? ListId;
	}

	private class GroupInfo
	{
		public int ID;

		public string Name;

		public string Description;

		public int OwnerId;

		public bool OwnerIsUser;

		public bool Processed;
	}

	private class GroupProcessingState
	{
		public SPGroupInfo GroupInfo { get; set; }

		public bool Processed { get; set; }

		public GroupProcessingState(SPGroupInfo gi)
		{
			GroupInfo = gi;
		}
	}

	private class SiteRenameInfo
	{
		public Guid SiteId { get; set; }

		public Uri CurrentUri { get; set; }

		public Uri NewUri { get; set; }
	}

	private class SiteUrlInfo
	{
		public string PathAndQuery { get; set; }

		public string AppSiteDomainId { get; set; }
	}

	public class WebVisualReport
	{
		public string SitePath { get; private set; }

		public string WebPath { get; private set; }

		public int UIVersion { get; private set; }

		public bool UIVersionConfigurationEnabled { get; private set; }

		public string MasterUrl { get; private set; }

		public string CustomMasterUrl { get; private set; }

		internal WebVisualReport(string sitePath, string webPath, int uiVersion, bool uiVersionConfigurationEnabled, string masterUrl, string customMasterUrl)
		{
			SitePath = sitePath;
			WebPath = webPath;
			UIVersion = uiVersion;
			UIVersionConfigurationEnabled = uiVersionConfigurationEnabled;
			MasterUrl = masterUrl;
			CustomMasterUrl = customMasterUrl;
		}
	}

	[ClientCallableType(Name = "MigrationJobState")]
	[SubsetCallableType]
	public enum SPMigrationJobState
	{
		None = 0,
		Queued = 2,
		Processing = 4
	}

	public const int MaxWebNameLength = 256;

	public const int MaxFullUrlLength = 256;

	private const int DEFAULT_MAXACLS = 10000;

	private const int MinimumSitesForBulkRename = 50;

	private const int c_webTemplateColumnId = 15;

	internal const string DATAVIEWWEBPARTID = "a6524906-3fd2-ee4e-23ee-252d3c6e0dc9";

	internal const string LISTVIEWWEBPARTID = "05d0fd94-372a-5ee7-b480-ccb8f9cd2c23";

	internal const string LISTVIEWWEBPARTID14 = "baf5274e-a800-8dc3-96d0-0003d9405663";

	internal const int SystemUserId = 1073741823;

	internal const int SharePointAppUserId = 1073741822;

	private const string s_AuditLogTrimmingCallout = "_AuditLogTrimmingCallout";

	private const string s_AuditLogTrimmingRetention = "_AuditLogTrimmingRetention";

	private const int MoveStateBitPosition = 13;

	private const int RestrictedToRegionBitPosition = 6;

	private const string MAXPARALLELCOPYJOBS = "MaxParallelCopyJobs";

	private const string MINPARALLELCOPYJOBS = "MinParallelCopyJobs";

	private const string MAXFECOPYSIZEMB = "MaxFECopySizeMB";

	private const string MAXBOTJOBS = "MaxBOTJobs";

	private const int DEFAULT_FE_MAXCOPYJOBS = 5;

	private const int DEFAULT_FE_MINCOPYJOBS = 1;

	private const int DEFAULT_FE_COPYSIZE = 209715200;

	private const int DEFAULT_BOT_MAXCOPYJOBS = 50;

	private const string StatusBarTextKey = "SiteStatusBarText";

	private const string StatusBarLinkKey = "SiteStatusBarLink";

	private bool validateCaches = SPSiteCache.Validate();

	private static readonly Guid SharingCapabilityPropertyGetterKillSwitch = new Guid("3e1030ec-ddfb-4401-8d09-12ca40d86e64");

	private static readonly Guid FastRenameHostHeaderKillSwitch = new Guid("589976b1-cc3b-4ef2-b11d-36efccfd02f8");

	private static readonly Guid SkipHostHeaderRenameForSingleSiteKillSwitch = new Guid("d8d20d18-00a0-4fed-8df8-be257c58ec84");

	private static readonly Guid GetCRCForDepartmentIdKillSwitch = new Guid("fcc8bddf-77cf-4cd5-b914-723445e3ffc7");

	private static readonly Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

	private static readonly Guid SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch = new Guid("e96bc820-3449-4aab-9fcd-73bc499b9b98");

	private static readonly Guid SendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

	private static readonly Guid SpSiteGetUrlByIdKillSwitch = new Guid("830f0661-d7ac-4ddf-88ab-390a726d7c97");

	private static readonly Guid CheckSystemUserKillSwitch = new Guid("085c2a2a-6640-4991-b0c2-a526be8403b6");

	private static readonly Guid SpSiteRestoreUseBulkCopyEnabledKillSwitch = new Guid("1C1DBD41-4D12-457C-AF0A-269701EB9BEE");

	private static readonly Guid SettingScriptSafeDomainKillSwitch = new Guid("5E72C8C9-6D56-4D84-AFA0-E0AB8DF37844");

	private static readonly Guid RestoreHubSiteRootWebPermissionCheck = new Guid("1870182A-6C29-4EAB-BAE8-1073A1474B5C");

	internal static readonly Guid FixHubPermissionsKillSwitch = new Guid("90C375B7-0A96-4D72-AC47-7869A3AB6891");

	private static readonly Guid TryGetSPSiteAndLockStatusKillSwitch = new Guid("582A0145-4EF2-470A-8475-42AF579884C6");

	private SPResourcePath m_strServerRelativeUrl;

	private SPUrlZone m_Zone;

	private Guid m_gSiteId;

	private int m_OwnerID;

	internal long m_DiskQuota = -1L;

	internal long m_DiskUsed = -1L;

	internal long m_DiskWarning = -1L;

	internal bool m_bQuotaPropertiesInited;

	private int m_nSecondaryContactID;

	internal bool m_LookupRequiredContext;

	internal SPWebApplication m_WebApplication;

	internal SPContentDatabase m_ContentDatabase;

	internal long m_subSettingsCacheFlags;

	internal int m_rootWebTemplateId = -1;

	private bool m_bPortalSettingsInited;

	private string m_strPortalUrl;

	private string m_strPortalName;

	private DateTime m_dtLastContentChange = DateTime.MinValue;

	private DateTime m_dtLastSecurityChange = DateTime.MinValue;

	private bool m_HostHeaderIsSiteName;

	private string m_AppHostHeaderRedirectDomain;

	private bool m_ReadOnlyIntent;

	private bool m_bResourceUsageInited;

	private double m_dblCurrentResourceUsage;

	private double m_dblAverageResourceUsage;

	private double m_dblMaximumAllowedResourceUsage;

	private bool m_bIsContextSite;

	private Uri m_OriginalUri;

	private Uri m_PrimaryUri;

	private SPFeatureCollection m_Features;

	private SPUserCustomActionCollection m_UserCustomActions;

	private SPSiteFeatureDefinitionProvider m_SiteFeatureDefinitionProvider;

	private SPUserSolutionCollection m_SiteSolutions;

	private bool? m_userSolutionActivated = null;

	private SPAppRuntimeMetadataCollection m_appRuntimeMetadataCollection;

	private Version m_SchemaVersion;

	private Dictionary<Guid, Version> m_UpgradeVersionsCache;

	private LifeCycleFlagField m_lifeCycleFlags = LifeCycleFlagField.Invalid;

	private int m_iLifeCycleFlags = -1;

	private bool m_bAsAnonymous;

	private bool m_bImpersonating;

	private bool m_bUpdatedToSystemToken;

	private bool m_bInited;

	private bool m_bDWInited;

	private DateTime m_dtDWCertification;

	private short m_nDWNotificationCount;

	private bool m_bLifeCyclePropertiesInited;

	private bool m_bDenyMaskInited;

	private SPBasePermissions m_maskDenyPermissions;

	private bool m_maskDenyPermissionsGroupIdInited;

	private string m_maskDenyPermissionsGroupId;

	private Guid? m_aadPassThroughPolicyId;

	private SPRequest m_Request;

	private Guid m_ApplicationId;

	private SqlSession m_sqlSession;

	private Guid m_ContentDatabaseId;

	private SPConfigurationDatabase m_ConfigurationDatabase;

	private SPSiteSubscription m_Subscription;

	private byte[] m_UserToken;

	private string m_UserName;

	private SPAppPrincipalToken m_appPrincipalToken;

	internal bool m_bAdministratorOperationMode;

	internal static SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>> s_LookupCache = new SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>>("Site Lookup Cache");

	private Hashtable m_dictWebTemplates;

	private SPWeakObjectHandleList<SPWeb> m_openedWebs;

	private bool? m_bIsUserCodeEnabled;

	private readonly IList<string> allowedInternalPages = new List<string> { "videoembedhost.aspx" }.AsReadOnly();

	private SPScriptSafeDomainsCollection m_scriptSafeDomains;

	private SPScriptSafeDomainsCollection m_customizedScriptSafeDomains;

	private SPScriptSafePagesCollection m_scriptSafePages;

	private ScriptSafeExternalEmbedding m_scriptSafeExternalEmbedding;

	private bool m_scriptSafeExternalEmbeddingLoaded;

	private string m_appSiteDomainPrefix;

	private string m_subscriptionName;

	private string m_appSiteDomainId;

	private bool? m_CanUpgrade;

	private bool? m_NeedsUpgrade;

	private SPUpgradeContext m_UpgradeContext;

	private bool m_bCheckImpersonationState = true;

	private static string strMixedImpersonationState = "SPSite should not be used with mixed impersonation state. If you do want to cache an SPSite created within RunWithElevatedPrivileges, call SPSite.BypassImpersonationStateCheck";

	private bool m_bImpersonatingSelfAtCreation;

	private bool m_bSiteInProxyCreatedAsAnotherUser;

	private bool m_AllowRenameIgnoreLockState;

	private SPAudit m_Audit;

	internal static readonly Guid useDefaultDomainNoscriptKillSwitch = new Guid("{26D0839B-9448-41F3-A759-EFDD8C07A4FE}");

	private SPWebCollection m_AllWebs;

	internal static readonly Guid ensureValidUrlKillSwitch = new Guid("{FA8FDFFA-AE19-4A16-B9A3-F026BD23508F}");

	private static Guid s_gKillAllowNonEmptySiteSubIdFixup = new Guid("fd3cdc0d-eea3-4c5c-b26c-17ce93b6705d");

	private static DateTime s_DefaultUpgradeScheduledDate = (DateTime)SqlDateTime.MinValue;

	private static int? c_buildVersion;

	private bool m_upgradeInfoFetched;

	private SPSiteUpgradeSessionInfo m_upgradeSession;

	private bool m_IsEvalSite;

	private Guid m_sourceSiteId = Guid.Empty;

	private Guid m_evalSiteId = Guid.Empty;

	private DateTime m_expirationDate = DateTime.MaxValue;

	private DateTime m_upgradeReminderDate = DateTime.MaxValue;

	private static readonly Guid OpenInClientFeatureGuid = new Guid("8A4B8DE2-6FD8-41e9-923C-C7C3C00F8295");

	private bool m_bMemberScopeRulesManagerInited;

	private SPMemberScopeRulesManager m_MemberScopeRulesManager;

	private bool m_bMemberScopeRuleInited;

	private SPMemberScopeRule m_MemberScopeRule;

	private bool m_bSiteMasterIdInited;

	private Guid? m_siteMasterId;

	private bool? m_bSiteMaster;

	private BitField m_bitField = BitField.Invalid;

	private SiteFlags2Field m_siteFlags2 = SiteFlags2Field.Invalid;

	private SPQuota m_Quota;

	private UsageInfo ui;

	private bool m_groupIdInited;

	private Guid m_groupId;

	private bool m_siteClassificationInited;

	private string m_siteClassification;

	private string m_strComplianceAttribute;

	private Guid m_departmentId;

	private bool m_departmentIdInited;

	private bool? m_bIsSiteKeyEnabled;

	private SPSharingProperties m_sharingProperties;

	private bool m_rootWebCreated;

	internal SPWeb m_rootWeb;

	private string lockIssue = "[uninitialized]";

	private static readonly Guid s_guidAddWorkItemUnique = new Guid("2c47f5f6-7283-47e0-8c46-4c9c94737d9f");

	private static readonly Guid UseUniquePayloadIdKillSwitch = new Guid("af944278-057b-40d8-91e9-17ea74d14d7c");

	private Func<string, string> BoolPolicyDecorator = delegate(string value)
	{
		string result = string.Empty;
		if (bool.TryParse(value, out var result2))
		{
			result = ((!result2) ? "Disabled" : "Enabled");
		}
		else
		{
			ULS.SendTraceTag(20308691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. String value: {0}.", value);
		}
		return result;
	};

	private SPEventReceiverDefinitionCollection m_eventReceivers;

	private HashSet<SPFeatureDefinition> m_FeaturePackFeatureDefinitions;

	private bool m_FeaturePackFeatureDefinitionsInitialized;

	private object m_FeaturePackFeatureDefinitionsLock = new object();

	private bool m_bIsAppWebRequest;

	private static readonly string RespectOrgSettingStr = "RespectOrgSetting";

	private static readonly Guid HubSiteFeatureId = new Guid("B6B7E8B4-0207-4104-A0A9-606C826E5645");

	private static readonly Guid UseACPForStatusBarProperties = new Guid("177A101E-48AE-4B02-AC20-58C1436640CD");

	internal string CanonicalId => SPObjectFactory.GetSiteCanonicalId(this);

	internal Uri OriginalUri
	{
		get
		{
			return m_OriginalUri;
		}
		set
		{
			m_OriginalUri = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPBasePermissions ApplicationRightsMask => WebApplication.RightsMask;

	internal byte[] ImpersonatedUserToken => m_UserToken;

	internal string UserFullLoginName => m_UserName;

	internal SPAppPrincipalToken AppPrincipalToken => m_appPrincipalToken;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool HasAppPrincipalContext => m_appPrincipalToken != null;

	[ClientCallable(Name = "Id")]
	public Guid ID => m_gSiteId;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUser SystemAccount
	{
		get
		{
			InitSite();
			SPUser byIDNoThrow = RootWeb.SiteUsers.GetByIDNoThrow(1073741823);
			if (byIDNoThrow == null)
			{
				Request.EnsureSystemAccount(DefaultPageUrl, RootWeb.Language);
				byIDNoThrow = RootWeb.SiteUsers.GetByIDNoThrow(1073741823);
			}
			return byIDNoThrow;
		}
	}

	[ClientCallable]
	public SPUser Owner
	{
		get
		{
			return GetOwner(bNoAdminCheck: false);
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			SetOwner(value);
		}
	}

	public string OwnerLoginName => Owner.LoginName;

	[ClientCallable]
	public SPUser SecondaryContact
	{
		get
		{
			InitSite();
			if (RootWeb.CurrentUser == null)
			{
				if (!AdministratorOperationMode)
				{
					throw new UnauthorizedAccessException();
				}
			}
			else if (!RootWeb.CurrentUser.IsSiteAuditor && !RootWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				throw new UnauthorizedAccessException();
			}
			if (m_nSecondaryContactID == 0)
			{
				return null;
			}
			return RootWeb.SiteUsers.GetByID(m_nSecondaryContactID);
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			SetSecondaryContact(value);
		}
	}

	[Obsolete("Use SPWebApplication.RightsMask instead")]
	public SPRights GlobalPermMask => (SPRights)WebApplication.RightsMask;

	public string FileNotFoundUrl
	{
		get
		{
			return RootWeb.Properties["vti_filenotfoundpage"];
		}
		set
		{
			ULS.SendTraceTag(2123101u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Changing FileNotFoundUrl for Site:{0}, to value:{1}.", ID, value);
			if (!string.IsNullOrEmpty(value))
			{
				value = value.TrimStart();
				if (!value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					throw new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "FileNotFound_InvalidFileNotFoundUrl"));
				}
			}
			RootWeb.Properties["vti_filenotfoundpage"] = value;
			RootWeb.Properties.Update();
		}
	}

	public bool IISAllowsAnonymous => IisSettings.AllowAnonymous;

	public string Protocol => m_OriginalUri.Scheme + ":";

	public bool HostHeaderIsSiteName => m_HostHeaderIsSiteName;

	internal string AppHostHeaderRedirectDomain => m_AppHostHeaderRedirectDomain;

	public string HostName => m_OriginalUri.Host;

	public int Port => m_OriginalUri.Port;

	[ClientCallable]
	public string ServerRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl);

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public SPResourcePath ServerRelativePath => m_strServerRelativeUrl;

	internal SPResourcePath ServerRelativeUrlInternal
	{
		set
		{
			m_strServerRelativeUrl = value;
		}
	}

	[Obsolete("This method is replaced by SPAlternateUrlCollection.GetRedirectUrl")]
	public Uri UpgradeRedirectUri => m_OriginalUri;

	internal Guid SiteId
	{
		get
		{
			return m_gSiteId;
		}
		set
		{
			m_gSiteId = value;
		}
	}

	internal string DefaultPageUrl => m_OriginalUri.ToString();

	private SPResourcePath DefaultPageUrlPath
	{
		get
		{
			string leftPart = m_OriginalUri.GetLeftPart(UriPartial.Path);
			string path = SPHttpUtility.UrlPathDecode(leftPart, allowHashParameter: true);
			return SPResourcePath.FromDecodedUrl(path);
		}
	}

	public SPUrlZone Zone => m_Zone;

	[ClientCallable]
	public string Url
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(ServerUrl, 512);
			if (ServerRelativeUrl != "/")
			{
				stringBuilder.Append(ServerRelativeUrl);
			}
			return stringBuilder.ToString();
		}
	}

	[ClientCallable(Name = "ResourcePath", IsBeta = true)]
	public SPResourcePath Path => MakeFullUrl(ServerRelativePath);

	[ClientCallable]
	public Uri PrimaryUri => m_PrimaryUri;

	public bool UserCodeEnabled
	{
		get
		{
			if (!m_bIsUserCodeEnabled.HasValue)
			{
				RootWeb.CheckPermissions(SPBasePermissions.ManageLists);
				InitIsUserCodeEnabled();
			}
			return m_bIsUserCodeEnabled.Value;
		}
	}

	internal string ServerUrl
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(Protocol, 512);
			stringBuilder.Append("//");
			stringBuilder.Append(HostName);
			if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "http:") && Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "https:") && Port != 443))
			{
				stringBuilder.Append(":");
				stringBuilder.Append(Port);
			}
			return stringBuilder.ToString();
		}
	}

	internal bool AllowRenameIgnoreLockState
	{
		get
		{
			return m_AllowRenameIgnoreLockState;
		}
		set
		{
			EnsureFarmAdmin();
			m_AllowRenameIgnoreLockState = value;
		}
	}

	public bool Impersonating => m_bImpersonating;

	internal bool IgnoreTokenTimeout
	{
		get
		{
			if (m_bImpersonating)
			{
				return new SPUserToken(m_UserToken).IsSystemAccount;
			}
			return true;
		}
	}

	internal bool AsAnonymous => m_bAsAnonymous;

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAudit Audit
	{
		get
		{
			if (m_Audit == null)
			{
				m_Audit = new SPAudit(RootWeb, ServerRelativeUrl, SPAuditItemType.Site, this);
			}
			return m_Audit;
		}
	}

	internal bool ActualTrimAuditLogFlag => (Flags & BitField.trimAuditLog) != 0;

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool TrimAuditLog
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition))
			{
				return true;
			}
			return (Flags & BitField.trimAuditLog) != 0;
		}
		set
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && !value)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			SaveFlags(value ? BitField.trimAuditLog : (~BitField.Invalid), BitField.trimAuditLog, requireCentralAdmin: false);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string AuditLogTrimmingCallout
	{
		get
		{
			if (!TrimAuditLog)
			{
				return string.Empty;
			}
			return RootWeb.Properties["_AuditLogTrimmingCallout"];
		}
		set
		{
			RootWeb.Properties["_AuditLogTrimmingCallout"] = value;
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public int AuditLogTrimmingRetention
	{
		get
		{
			if (TrimAuditLog)
			{
				string text = string.Empty;
				if (RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					text = RootWeb.Properties["_AuditLogTrimmingRetention"];
				}
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition);
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					if (flag && (result > SPConstants.MaxAuditLogRetentionInDays || result <= 0))
					{
						return SPConstants.MaxAuditLogRetentionInDays;
					}
					return result;
				}
				if (flag)
				{
					return SPConstants.MaxAuditLogRetentionInDays;
				}
			}
			return 0;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && value > SPConstants.MaxAuditLogRetentionInDays)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			RootWeb.Properties["_AuditLogTrimmingRetention"] = value.ToString(CultureInfo.InvariantCulture);
			RootWeb.Properties.Update();
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public ScriptSafeExternalEmbedding AllowExternalEmbeddingWrapper
	{
		get
		{
			if (SPKillSwitch.IsActivated(SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				throw new UnauthorizedAccessException();
			}
			return AllowExternalEmbedding;
		}
		set
		{
			if (SPKillSwitch.IsActivated(SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				throw new UnauthorizedAccessException();
			}
			if (!Enum.IsDefined(typeof(ScriptSafeExternalEmbedding), value))
			{
				throw new ArgumentException("value");
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				AllowExternalEmbedding = value;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPScriptSafeDomainsCollection ScriptSafeDomains
	{
		get
		{
			if (m_scriptSafeDomains == null)
			{
				m_scriptSafeDomains = new SPScriptSafeDomainsCollection(this);
			}
			return m_scriptSafeDomains;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPScriptSafeDomainsCollection CustomScriptSafeDomains
	{
		get
		{
			if (m_customizedScriptSafeDomains == null)
			{
				m_customizedScriptSafeDomains = new SPScriptSafeDomainsCollection(this, ScriptSafeRecordTypes.CustomizedExternalDomain);
			}
			return m_customizedScriptSafeDomains;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPScriptSafePagesCollection ScriptSafePages
	{
		get
		{
			if (m_scriptSafePages == null)
			{
				m_scriptSafePages = new SPScriptSafePagesCollection(this);
			}
			return m_scriptSafePages;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public ScriptSafeExternalEmbedding AllowExternalEmbedding
	{
		get
		{
			if (!m_scriptSafeExternalEmbeddingLoaded)
			{
				m_scriptSafeExternalEmbedding = ScriptSafeLoader.GetExternalEmbedding(this);
				m_scriptSafeExternalEmbeddingLoaded = true;
			}
			return m_scriptSafeExternalEmbedding;
		}
		set
		{
			if (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				throw new UnauthorizedAccessException();
			}
			ScriptSafeLoader.SetExternalEmbedding(this, value);
			m_scriptSafeExternalEmbedding = value;
		}
	}

	public SPWebCollection AllWebs
	{
		get
		{
			if (m_AllWebs == null)
			{
				m_AllWebs = new SPWebCollection(new SPWebCollectionProvider(this), Guid.Empty);
			}
			return m_AllWebs;
		}
	}

	[ClientCallable]
	public SPFeatureCollection Features
	{
		get
		{
			if (m_Features == null)
			{
				SPFeatureCollection features = new SPFeatureCollection(this);
				m_Features = features;
			}
			return m_Features;
		}
	}

	[ClientCallable]
	public SPUserCustomActionCollection UserCustomActions
	{
		get
		{
			if (m_UserCustomActions == null)
			{
				SPUserCustomActionCollection userCustomActions = new SPUserCustomActionCollection(this);
				m_UserCustomActions = userCustomActions;
			}
			else
			{
				m_UserCustomActions.UnDirty(rebuildCollection: true);
			}
			return m_UserCustomActions;
		}
	}

	public string PortalUrl
	{
		get
		{
			InitPortalServerSettings();
			return m_strPortalUrl;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			bool flag = true;
			try
			{
				InitPortalServerSettings();
			}
			catch (Exception)
			{
				flag = false;
			}
			if (flag)
			{
				if (value == null)
				{
					UpdatePortalServerSettings(value, null);
				}
				else
				{
					UpdatePortalServerSettings(value, m_strPortalName);
				}
			}
			else
			{
				UpdatePortalServerSettings(value, null);
			}
		}
	}

	public string PortalName
	{
		get
		{
			InitPortalServerSettings();
			return m_strPortalName;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			InitPortalServerSettings();
			UpdatePortalServerSettings(m_strPortalUrl, value);
		}
	}

	public DateTime LastContentModifiedDate
	{
		get
		{
			if (m_dtLastContentChange == DateTime.MinValue)
			{
				InitSite();
			}
			return m_dtLastContentChange;
		}
	}

	public DateTime LastSecurityModifiedDate
	{
		get
		{
			if (m_dtLastSecurityChange == DateTime.MinValue)
			{
				InitSite();
			}
			return m_dtLastSecurityChange;
		}
	}

	private SPCompatibilityRange ParentCompatibilityRange
	{
		get
		{
			if (SiteSubscription == null)
			{
				return WebApplication.CompatibilityRange;
			}
			return SPTenantAdmin.GetEffectiveCompatibilityRange(WebApplication, SiteSubscription);
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool Upgrading
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.Upgrading) > (LifeCycleFlagField)0;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public DateTime UpgradeReminderDate
	{
		get
		{
			EnsureLifeCyclePropertiesInited();
			if (UpgradeScheduled)
			{
				return s_DefaultUpgradeScheduledDate;
			}
			return m_upgradeReminderDate;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool UpgradeScheduled
	{
		get
		{
			EnsureLifeCyclePropertiesInited();
			return (m_lifeCycleFlags & LifeCycleFlagField.UpgradeScheduled) > (LifeCycleFlagField)0;
		}
		set
		{
			EnsureFarmAdmin();
			if (value)
			{
				throw new InvalidOperationException();
			}
			if (UpgradeScheduled)
			{
				SaveLifeCycleProperties((LifeCycleFlagField)0, LifeCycleFlagField.UpgradeScheduled, s_DefaultUpgradeScheduledDate);
				m_bLifeCyclePropertiesInited = false;
			}
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public DateTime UpgradeScheduledDate
	{
		get
		{
			EnsureLifeCyclePropertiesInited();
			if (UpgradeScheduled)
			{
				return m_upgradeReminderDate;
			}
			return s_DefaultUpgradeScheduledDate;
		}
		set
		{
			EnsureFarmAdmin();
			DateTime date = value.ToUniversalTime().Date;
			SaveLifeCycleProperties(LifeCycleFlagField.UpgradeScheduled, LifeCycleFlagField.UpgradeScheduled, date);
			m_bLifeCyclePropertiesInited = false;
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool AllowSelfServiceUpgrade
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			if (InheritAllowSelfServiceUpgradeSetting)
			{
				return ParentCompatibilityRange.IsValid(15);
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.AllowUpgrade) > (LifeCycleFlagField)0;
		}
		set
		{
			SaveLifeCyclePropertiesWithPermissionCheck(value ? LifeCycleFlagField.AllowUpgrade : ((LifeCycleFlagField)0), LifeCycleFlagField.InheritAllowUpgradeSetting | LifeCycleFlagField.AllowUpgrade);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool InheritAllowSelfServiceUpgradeSetting
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.InheritAllowUpgradeSetting) > (LifeCycleFlagField)0;
		}
		set
		{
			SaveLifeCyclePropertiesWithPermissionCheck(value ? LifeCycleFlagField.InheritAllowUpgradeSetting : ((LifeCycleFlagField)0), LifeCycleFlagField.InheritAllowUpgradeSetting);
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool AllowSelfServiceUpgradeEvaluation
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			if (InheritAllowSelfServiceUpgradeEvaluationSetting)
			{
				return WebApplication.AllowSelfServiceUpgradeEvaluation;
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.AllowEvalSite) > (LifeCycleFlagField)0;
		}
		set
		{
			SaveLifeCyclePropertiesWithPermissionCheck((LifeCycleFlagField)((value ? 16 : 0) | 8), LifeCycleFlagField.NotInheritAllowEvalSite | LifeCycleFlagField.AllowEvalSite);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool InheritAllowSelfServiceUpgradeEvaluationSetting
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.NotInheritAllowEvalSite) == 0;
		}
		set
		{
			SaveLifeCyclePropertiesWithPermissionCheck((!value) ? LifeCycleFlagField.NotInheritAllowEvalSite : ((LifeCycleFlagField)0), LifeCycleFlagField.NotInheritAllowEvalSite);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool MaintenanceMode
	{
		get
		{
			if (!ContentDatabase.IsAttachedToFarm)
			{
				return true;
			}
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.MaintenanceMode) != 0;
		}
		internal set
		{
			SaveLifeCyclePropertiesWithPermissionCheck(value ? LifeCycleFlagField.MaintenanceMode : ((LifeCycleFlagField)0), LifeCycleFlagField.MaintenanceMode, upgradeCheck: false);
			m_bitField = BitField.Invalid;
			InvalidateSite();
		}
	}

	internal SPMoveState MoveState
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			int num = (int)(m_lifeCycleFlags & LifeCycleFlagField.MoveStateMask);
			return (SPMoveState)(num >> 13);
		}
		set
		{
			LifeCycleFlagField lifeCycleFlags = (LifeCycleFlagField)((int)value << 13);
			SaveLifeCyclePropertiesWithPermissionCheck(lifeCycleFlags, LifeCycleFlagField.MoveStateMask, upgradeCheck: false);
			m_bitField = BitField.Invalid;
			InvalidateSite();
		}
	}

	internal int? RestrictedToRegion
	{
		get
		{
			int num = (int)(Flags2 & SiteFlags2Field.RestrictToRegionMask) >> 6;
			int? result = null;
			if (num > 0)
			{
				result = num - 1;
			}
			return result;
		}
		set
		{
			if (!value.HasValue || value.Value < 0 || value.Value > 2)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (GroupId != Guid.Empty)
			{
				throw new NotSupportedException();
			}
			SiteFlags2Field bitFlags = (SiteFlags2Field)(value.Value + 1 << 6);
			SaveFlags2(bitFlags, SiteFlags2Field.RestrictToRegionMask, requireCentralAdmin: false);
		}
	}

	public bool Archived
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.Archived) != 0;
		}
		set
		{
			SiteAdminPermissionCheck();
			SaveLifeCycleProperties(value ? LifeCycleFlagField.Archived : ((LifeCycleFlagField)0), LifeCycleFlagField.Archived);
			m_bLifeCyclePropertiesInited = false;
			m_bInited = false;
			m_bitField = BitField.Invalid;
			InvalidateSite();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool UserIsSiteAdminInSystem => Request.IsCurrentUserSiteAdminBeforeReadOnlyCheck(Url);

	internal bool DatabaseReadOnly
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			if (!m_ReadOnlyIntent)
			{
				return (m_lifeCycleFlags & LifeCycleFlagField.DatabaseReadOnly) != 0;
			}
			return true;
		}
	}

	internal bool ReadOnlyMode
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			if (!m_ReadOnlyIntent)
			{
				return (m_lifeCycleFlags & LifeCycleFlagField.SiteReadOnlyLock) != 0;
			}
			return true;
		}
		set
		{
			bool flag = IsCurrentUserFarmAdministrator();
			bool requireCentralAdmin = !flag && !IsCurrentUserTenantAdmin();
			SaveFlags(value ? BitField.writeLock : (~BitField.Invalid), BitField.writeLock, requireCentralAdmin, !flag && IsCurrentUserTenantAdmin());
			SaveLifeCyclePropertiesWithPermissionCheck(value ? LifeCycleFlagField.SiteReadOnlyLock : ((LifeCycleFlagField)0), LifeCycleFlagField.SiteReadOnlyLock, upgradeCheck: false, allowTenantAdmin: true);
			m_bitField = BitField.Invalid;
			InvalidateSite();
		}
	}

	internal bool ReadOnlyIntent => m_ReadOnlyIntent;

	public bool HideSystemStatusBar
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			if (!m_ReadOnlyIntent)
			{
				return (m_lifeCycleFlags & LifeCycleFlagField.HideSystemStatusBar) != 0;
			}
			return true;
		}
		set
		{
			if (MaintenanceMode)
			{
				throw new UnauthorizedAccessException();
			}
			SaveLifeCyclePropertiesWithPermissionCheck(value ? LifeCycleFlagField.HideSystemStatusBar : ((LifeCycleFlagField)0), LifeCycleFlagField.HideSystemStatusBar, upgradeCheck: false);
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool NeedsB2BUpgrade
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.NeedsB2BUpgrade) != 0;
		}
		set
		{
			SiteAdminPermissionCheck();
			SaveLifeCycleProperties(value ? LifeCycleFlagField.NeedsB2BUpgrade : ((LifeCycleFlagField)0), LifeCycleFlagField.NeedsB2BUpgrade);
			m_bLifeCyclePropertiesInited = false;
			m_bInited = false;
		}
	}

	internal bool QueuedForUpgrade
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_lifeCycleFlags & LifeCycleFlagField.QueuedForFeatureUpgrade) != 0;
		}
		set
		{
			SiteAdminPermissionCheck();
			SaveLifeCycleProperties(value ? LifeCycleFlagField.QueuedForFeatureUpgrade : ((LifeCycleFlagField)0), LifeCycleFlagField.QueuedForFeatureUpgrade);
			if (value)
			{
				m_lifeCycleFlags |= LifeCycleFlagField.QueuedForFeatureUpgrade;
			}
			else
			{
				m_lifeCycleFlags &= ~LifeCycleFlagField.QueuedForFeatureUpgrade;
			}
		}
	}

	internal int BuildVersion
	{
		get
		{
			if (!c_buildVersion.HasValue)
			{
				try
				{
					c_buildVersion = Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.Build;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(4490326u, ULSCat.msoulscat_WSS_General, ex, "An exception was generated while Trying to get SharePiont dll Build version.");
					c_buildVersion = 0;
				}
			}
			return c_buildVersion.Value;
		}
	}

	internal int QueuedForUpgradeBuildVersion
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return (m_iLifeCycleFlags & -65536) >> 16;
		}
		set
		{
			SiteAdminPermissionCheck();
			SaveLifeCyclePropertiesCore(value << 16, LifeCycleFlagField.QueyedForUpgradeBuildVersion, null);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPSiteUpgradeSessionInfo UpgradeSessionInfo
	{
		get
		{
			if (!m_upgradeInfoFetched)
			{
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RetrieveSiteUpgradeSession(ID))
				{
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
					if (sqlDataReader.Read())
					{
						m_upgradeSession = new SPSiteUpgradeSessionInfo(sqlDataReader);
					}
				}
				m_upgradeInfoFetched = true;
			}
			return m_upgradeSession;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSiteUpgradeInfo UpgradeInfo
	{
		get
		{
			if (!RootWeb.UserIsSiteAdmin)
			{
				return null;
			}
			if (UpgradeSessionInfo == null)
			{
				return null;
			}
			return UpgradeSessionInfo.UpgradeInfo;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Version SchemaVersion
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return m_SchemaVersion;
		}
	}

	[ClientCallable]
	public int CompatibilityLevel => GetCompatibilityLevelFromVersion(SchemaVersion);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsEvalSite
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return m_IsEvalSite;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid EvalSiteId
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return m_evalSiteId;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid SourceSiteId
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return m_sourceSiteId;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public DateTime ExpirationDate
	{
		get
		{
			if (!m_bLifeCyclePropertiesInited)
			{
				InitSite();
			}
			return m_expirationDate;
		}
		set
		{
			if (!IsEvalSite)
			{
				throw new InvalidOperationException(SPResource.GetString("ExpirationDateException"));
			}
			EnsureFarmAdmin();
			DateTime value2 = value.ToUniversalTime();
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, RootWeb))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MarkAsEvalSite(ID, SourceSiteId, value2);
				ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			m_bLifeCyclePropertiesInited = false;
		}
	}

	public double CurrentResourceUsage
	{
		get
		{
			InitResourceUsage();
			return m_dblCurrentResourceUsage;
		}
	}

	public double AverageResourceUsage
	{
		get
		{
			InitResourceUsage();
			return m_dblAverageResourceUsage;
		}
	}

	internal double MaximumAllowedResourceUsage
	{
		get
		{
			InitResourceUsage();
			return m_dblMaximumAllowedResourceUsage;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSiteCollectionPropertyCache Cache
	{
		get
		{
			SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(ID, m_ConfigurationDatabase.Farm);
			if (sPSiteLookupInfo != null)
			{
				return ((ISPSiteLookupInfo)sPSiteLookupInfo).Cache;
			}
			return new SPSiteCollectionPropertyCache();
		}
	}

	public bool BrowserDocumentsEnabled
	{
		get
		{
			if (Features[OpenInClientFeatureGuid] == null)
			{
				return true;
			}
			return false;
		}
	}

	public bool CatchAccessDeniedException
	{
		get
		{
			return SPSecurity.CatchAccessDeniedException;
		}
		set
		{
			SPSecurity.CatchAccessDeniedException = value;
		}
	}

	public bool AllowUnsafeUpdates
	{
		get
		{
			return Request.GetIgnoreCanary();
		}
		set
		{
			SetAllowUnsafeUpdates(value);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPUserToken UserToken => new SPUserToken(ImpersonatedUserToken);

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool IsPaired { get; set; }

	private bool MemberScopeRuleApplied
	{
		get
		{
			return (Flags2 & SiteFlags2Field.MemberScopeRuleApplied) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			SaveFlags2((SiteFlags2Field)(value ? 1 : 0), SiteFlags2Field.MemberScopeRuleApplied, requireCentralAdmin: false);
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SandboxedCodeActivationCapabilities SandboxedCodeActivationCapability
	{
		get
		{
			if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked())
			{
				return SandboxedCodeActivationCapabilities.Disabled;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return SandboxedCodeActivationCapabilities.Check;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("SandboxedCodeActivationCapability"))
			{
				return SandboxedCodeActivationCapabilities.Check;
			}
			string text = properties["SandboxedCodeActivationCapability"];
			if (string.IsNullOrEmpty(text) || string.Compare(SandboxedCodeActivationCapabilities.Check.ToString(CultureInfo.InvariantCulture), text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return SandboxedCodeActivationCapabilities.Check;
			}
			if (string.Compare(SandboxedCodeActivationCapabilities.Enabled.ToString(CultureInfo.InvariantCulture), text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return SandboxedCodeActivationCapabilities.Enabled;
			}
			return SandboxedCodeActivationCapabilities.Disabled;
		}
		set
		{
		}
	}

	private SPMemberScopeRulesManager MemberScopeRulesManager
	{
		get
		{
			if (!m_bMemberScopeRulesManagerInited)
			{
				m_MemberScopeRulesManager = SPMemberScopeRulesManager.GetSPMemberScopeRulesManager(SiteSubscription.Id);
				m_bMemberScopeRulesManagerInited = true;
			}
			return m_MemberScopeRulesManager;
		}
	}

	internal SPMemberScopeRule MemberScopeRule
	{
		get
		{
			if (!m_bMemberScopeRuleInited)
			{
				if (!MemberScopeRuleApplied || MemberScopeRulesManager == null)
				{
					m_MemberScopeRule = null;
				}
				else
				{
					m_MemberScopeRule = MemberScopeRulesManager.GetRule(ID);
					if (m_MemberScopeRule == null)
					{
						SetMemberScopeRuleAppliedUnsafe(value: false);
					}
				}
				m_bMemberScopeRuleInited = true;
			}
			return m_MemberScopeRule;
		}
		set
		{
			if (MemberScopeRulesManager == null)
			{
				throw new NotSupportedException();
			}
			bool flag = false;
			if (value == null && MemberScopeRule != null)
			{
				flag = MemberScopeRulesManager.TryDeleteRule(ID);
			}
			else if (value != null && MemberScopeRule == null)
			{
				flag = MemberScopeRulesManager.TryAddOrUpdateRule(ID, value);
			}
			else if (value != null && MemberScopeRule != null)
			{
				flag = MemberScopeRulesManager.TryUpdateRule(ID, value);
			}
			if (!flag)
			{
				throw new InvalidOperationException();
			}
			MemberScopeRuleApplied = value != null;
			m_MemberScopeRule = value;
		}
	}

	private Guid? SiteMasterIdPrivate
	{
		get
		{
			if (!m_bSiteMasterIdInited)
			{
				if (RootWeb != null && RootWeb.AllProperties["vti_sitemasterid"] is string input)
				{
					m_siteMasterId = Guid.ParseExact(input, "D");
				}
				m_bSiteMasterIdInited = true;
			}
			return m_siteMasterId;
		}
	}

	public Guid? SiteMasterId
	{
		get
		{
			Guid? guid = SiteMasterIdPrivate;
			if (guid.HasValue)
			{
				Guid iD = ID;
				Guid? guid2 = guid;
				if (iD == guid2)
				{
					guid = null;
				}
			}
			return guid;
		}
	}

	public bool IsSiteMaster
	{
		get
		{
			if (!m_bSiteMaster.HasValue)
			{
				if (SPFeatureActivationContext.Current.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && ID == SPFeatureActivationContext.Current.SiteMasterId)
				{
					m_bSiteMaster = true;
				}
				else
				{
					m_bSiteMaster = SiteMasterIdPrivate == ID;
				}
			}
			return m_bSiteMaster.Value;
		}
	}

	internal bool IsOverQuota
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			if (StorageQuota > 0)
			{
				return StorageUsed > StorageQuota;
			}
			return false;
		}
	}

	internal bool IsOverDiskWarning
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			if (m_DiskWarning > 0)
			{
				return StorageUsed > m_DiskWarning;
			}
			return false;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPServiceInstance SearchServiceInstance => ContentDatabase.SearchServiceInstance;

	internal SqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = ContentDatabase.CreateSqlSessionForPartitionKey(PartitionKey, ContentDatabase.ConnectToUpgradeSnapshot, m_ReadOnlyIntent);
			}
			return m_sqlSession;
		}
	}

	internal SqlPartitionKey PartitionKey
	{
		get
		{
			SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(ID);
			sqlPartitionKey.PartitionType = SqlPartitionType.SiteId;
			return sqlPartitionKey;
		}
	}

	internal bool HasRequest => m_Request != null;

	internal SPRequest Request
	{
		get
		{
			CheckImpersonationState();
			if (m_Request == null)
			{
				m_Request = GetSPRequest();
			}
			return m_Request;
		}
	}

	internal bool AdministratorOperationMode
	{
		get
		{
			return m_bAdministratorOperationMode;
		}
		set
		{
			if (!m_bAsAnonymous && m_bAdministratorOperationMode != value && SPSecurity.AuthenticationMode == AuthenticationMode.Windows && WebApplication.Farm.CurrentUserIsAdministrator(allowContentApplicationAccess: true))
			{
				m_bAdministratorOperationMode = value;
				if (m_bAdministratorOperationMode)
				{
					SPRequestContext.UnregisterSite(this);
				}
				Invalidate();
			}
		}
	}

	[Obsolete]
	internal SPVirtualServer VirtualServer => new SPVirtualServer(WebApplication, m_Zone);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPWebApplication WebApplication
	{
		get
		{
			if (m_WebApplication == null)
			{
				m_WebApplication = (SPWebApplication)m_ConfigurationDatabase.GetObject(m_ApplicationId);
			}
			return m_WebApplication;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPSiteSubscription SiteSubscription => m_Subscription;

	internal Guid SafeSubScriptionId
	{
		get
		{
			if (SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return SiteSubscription.Id.Id;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPContentDatabase ContentDatabase
	{
		get
		{
			if (m_ContentDatabase == null)
			{
				SPWebApplication webApplication = WebApplication;
				ULS.ShipAssertTag(6897664u, ULSCat.msoulscat_WSS_Topology, webApplication != null, "webApplication must not be null");
				ULS.SendTraceTag(6956547u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Getting content database {0} from webApp {1} version {2}.", m_ContentDatabaseId, webApplication.Id, webApplication.Version);
				SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
				ULS.ShipAssertTag(6897665u, ULSCat.msoulscat_WSS_Topology, contentDatabases != null, "contentDatabases must not be null");
				m_ContentDatabase = contentDatabases[m_ContentDatabaseId];
			}
			return m_ContentDatabase;
		}
	}

	public Guid ContentDatabaseId
	{
		get
		{
			return m_ContentDatabaseId;
		}
		internal set
		{
			if (m_ContentDatabaseId != value)
			{
				m_ContentDatabase = null;
				m_ContentDatabaseId = value;
			}
		}
	}

	internal string ComplianceAttribute
	{
		get
		{
			if (m_strComplianceAttribute == null)
			{
				InitSite();
			}
			return m_strComplianceAttribute;
		}
		set
		{
			if ((RootWeb.CurrentUser == null || RootWeb.CurrentUser.ID != 1073741823) && !IsExpectedAppPrincipal("80ccca67-54bd-44ab-8625-4b79c4dc7775"))
			{
				throw new UnauthorizedAccessException();
			}
			if (!ContentDatabase.SupportsComplianceAttribute)
			{
				throw new NotSupportedException();
			}
			if (value != null && value.Length > 255)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!(m_strComplianceAttribute != value))
			{
				return;
			}
			string text = ((value == null) ? string.Empty : value);
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSiteComplianceAttribute(SiteId, text))
			{
				SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue != 0)
				{
					ULS.SendTraceTag(22550239u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected return value from proc_SetSiteComplianceAttribute {0}", sPSqlCommand.ReturnValue);
					throw new InvalidOperationException();
				}
			}
			m_strComplianceAttribute = text;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPQuota Quota
	{
		get
		{
			if (m_Quota == null)
			{
				m_Quota = new SPQuota(this);
			}
			return m_Quota;
		}
		set
		{
			if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator() && CurrentUserIsTenantAdmin())
			{
				ApplyQuotaForSSC(value);
				return;
			}
			m_Quota = new SPQuota(this);
			m_Quota.InitializeFromClone(value);
			m_Quota.Update();
		}
	}

	internal bool IsSiteKeyEnabled
	{
		get
		{
			if (SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site") || !ContentDatabase.SupportsNewSiteKeyNotification)
			{
				return SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(ID);
			}
			if (!m_bIsSiteKeyEnabled.HasValue)
			{
				InitSite();
			}
			return m_bIsSiteKeyEnabled.Value;
		}
		set
		{
			m_bIsSiteKeyEnabled = value;
		}
	}

	[ClientCallable]
	public SPWeb RootWeb
	{
		get
		{
			if (m_rootWeb == null)
			{
				m_rootWeb = OpenWeb(ServerRelativeUrl);
				m_rootWebCreated = true;
			}
			return m_rootWeb;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public string LockIssue
	{
		get
		{
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return null;
			}
			if (lockIssue == "[uninitialized]" && RootWeb != null)
			{
				lockIssue = RootWeb.Properties["vti_lockissue"];
			}
			if (lockIssue == "[uninitialized]")
			{
				lockIssue = "";
			}
			return lockIssue;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (RootWeb != null)
			{
				if (value == null || value.Length <= 1024)
				{
					lockIssue = value;
				}
				else
				{
					lockIssue = value.Substring(0, 1024);
				}
				m_bitField = BitField.Invalid;
				BitField flags = Flags;
				bool flag = IsReadLocked || WriteLocked;
				if (flag)
				{
					SaveFlags(~BitField.Invalid, BitField.writeLock | BitField.readLock);
				}
				else
				{
					LogChange(SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.Site);
				}
				RootWeb.Properties["vti_lockissue"] = lockIssue;
				RootWeb.Properties.Update();
				if (flag)
				{
					SaveFlags(flags, BitField.writeLock | BitField.readLock);
				}
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
	public UsageInfo Usage
	{
		get
		{
			if (ui.Storage == 0)
			{
				ui.DiscussionStorage = 0L;
				Request.GetSiteUsageSummary(DefaultPageUrl, out ui.Storage, out ui.Bandwidth, out ui.Visits, out ui.Hits);
			}
			return ui;
		}
	}

	public long StorageQuota
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			return m_DiskQuota;
		}
	}

	public long StorageUsed
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			return m_DiskUsed;
		}
	}

	[ClientCallableProperty(Name = "Usage", ExcludeFromDefaultRetrieve = true)]
	internal SPUsageInfo_Client Usage_Client => new SPUsageInfo_Client(Usage, Quota);

	internal BitField Flags
	{
		get
		{
			if (m_bitField == BitField.Invalid)
			{
				m_bitField = (BitField)Request.GetSiteFlags(DefaultPageUrl);
			}
			return m_bitField;
		}
		set
		{
			m_bitField = value;
		}
	}

	internal SiteFlags2Field Flags2
	{
		get
		{
			if (m_siteFlags2 == SiteFlags2Field.Invalid)
			{
				m_siteFlags2 = (SiteFlags2Field)Request.GetSiteFlags2(DefaultPageUrl);
			}
			return m_siteFlags2;
		}
		set
		{
			if (!ContentDatabase.SupportsAllSitesFlags2)
			{
				if (value != ~SiteFlags2Field.Invalid)
				{
					throw new NotSupportedException();
				}
			}
			else
			{
				m_siteFlags2 = value;
			}
		}
	}

	internal bool HasSiteScopedUserCustomActions => 0 != (Flags & BitField.hasSiteScopedUserCustomActions);

	internal bool IsRootWebInitialized
	{
		get
		{
			if (m_rootWeb == null)
			{
				return false;
			}
			return true;
		}
	}

	[ClientCallable]
	[Obsolete("UIVersion is configured by deferred site upgrade.")]
	[SubsetCallableIncludeObsoleteMember]
	public bool UIVersionConfigurationEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ReadLocked
	{
		get
		{
			return (Flags & BitField.readLock) != 0;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			bool flag = IsCurrentUserFarmAdministrator();
			bool requireCentralAdmin = !flag && !IsCurrentUserTenantAdmin();
			SaveFlags(value ? BitField.readLock : (~BitField.Invalid), BitField.readLock, requireCentralAdmin, !flag && IsCurrentUserTenantAdmin());
			m_bitField = BitField.Invalid;
		}
	}

	public bool IsReadLocked
	{
		get
		{
			bool result = true;
			try
			{
				result = ReadLocked;
			}
			catch (SPException)
			{
			}
			return result;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			ReadLocked = value;
		}
	}

	public bool WriteLocked
	{
		get
		{
			return (Flags & BitField.writeLock) != 0;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			bool flag = IsCurrentUserFarmAdministrator();
			bool requireCentralAdmin = !flag && !IsCurrentUserTenantAdmin();
			SaveFlags(value ? BitField.writeLock : (~BitField.Invalid), BitField.writeLock, requireCentralAdmin, !flag && IsCurrentUserTenantAdmin());
			m_bitField = BitField.Invalid;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool ReadOnly
	{
		get
		{
			if (!ContentDatabase.IsAttachedToFarm)
			{
				return true;
			}
			return (Flags & BitField.readOnlyLock) != 0;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			ReadOnlyMode = value;
		}
	}

	internal bool ShareByLinkCanBeEnabled
	{
		get
		{
			if ((Flags & BitField.shareByLinkEnabled) != 0)
			{
				if (SPCollaborationTypesHelper.GuestSharingEnabledOnFarm())
				{
					return SiteSubscription != null;
				}
				return false;
			}
			return false;
		}
	}

	internal long SubscriptionSettingsCacheFlags
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			return m_subSettingsCacheFlags;
		}
	}

	internal SPWebTemplate.WebTemplate RootWebTemplateId
	{
		get
		{
			if (!m_bQuotaPropertiesInited)
			{
				InitSite();
			}
			return (SPWebTemplate.WebTemplate)m_rootWebTemplateId;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool ShareByLinkEnabled
	{
		get
		{
			return false;
		}
		set
		{
			SaveFlags(value ? BitField.shareByLinkEnabled : (~BitField.Invalid), BitField.shareByLinkEnabled, requireCentralAdmin: false);
			m_bitField = BitField.Invalid;
		}
	}

	internal bool MsFormsCanBeEnabled => false;

	[ClientCallableProperty]
	public bool ShareByEmailEnabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SharingCapabilityPropertyGetterKillSwitch, "02/02/2016", "SPIRON_NoSCinGM"))
			{
				return SPCollaborationTypesHelper.IsShareByEmailEnabled(Flags, SiteSubscription, HostHeaderIsSiteName, ServerRelativeUrl, WebApplication);
			}
			bool flag = ((uint)Flags & 0x80000000u) != 0;
			if (flag)
			{
				flag = SPCollaborationTypesHelper.IsShareByEmailUIEnabledOnSiteSubscription(SiteSubscription, this);
			}
			return flag;
		}
		set
		{
			SaveFlags(value ? BitField.shareByEmailEnabled : (~BitField.Invalid), BitField.shareByEmailEnabled, requireCentralAdmin: false);
			m_bitField = BitField.Invalid;
			if (!value)
			{
				RemoveShareByEmailUsers();
			}
		}
	}

	internal bool InternalShareByEmailEnabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SharingCapabilityPropertyGetterKillSwitch, "02/02/2016", "SPIRON_NoSCinGM"))
			{
				return SPCollaborationTypesHelper.IsInternalShareByEmailEnabled(Flags);
			}
			return ((uint)Flags & 0x80000000u) != 0;
		}
		set
		{
			SaveFlags(value ? BitField.shareByEmailEnabled : (~BitField.Invalid), BitField.shareByEmailEnabled, requireCentralAdmin: false);
			m_bitField = BitField.Invalid;
		}
	}

	public bool AllowGuestUserSignIn
	{
		get
		{
			return SPCollaborationTypesHelper.IsAllowGuestUserSignIn(Flags2, SiteSubscription, HostHeaderIsSiteName, ServerRelativeUrl, WebApplication);
		}
		set
		{
			bool allowGuestUserSignIn = AllowGuestUserSignIn;
			SaveFlags2((SiteFlags2Field)(value ? 2 : 0), SiteFlags2Field.AllowGuestUserSignIn, requireCentralAdmin: false);
			if (!SPKillSwitch.IsActivated(SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch, "9/29/2017", "AuthZen_MoveAuditAuthZenPolicyUpdateToSharePointAuditRecord"))
			{
				SharePointAuditRecord.AuditAuthZenPolicyUpdate(allowGuestUserSignIn, value, SPAuditPolicy.AllowGuestUserSignIn.ToString(), SharePointAuditOperation.SharingPolicyChanged, this);
			}
			else
			{
				AuditAuthZenPolicyUpdate(allowGuestUserSignIn, value, SPAuditPolicy.AllowGuestUserSignIn.ToString(), SharePointAuditOperation.SharingPolicyChanged);
			}
		}
	}

	internal bool RestrictedDomainEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public bool ShowPeoplePickerSuggestionsForGuestUsers
	{
		get
		{
			return (Flags2 & SiteFlags2Field.ShowPeoplePickerSuggestionsForGuestUsers) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			bool showPeoplePickerSuggestionsForGuestUsers = ShowPeoplePickerSuggestionsForGuestUsers;
			SaveFlags2((SiteFlags2Field)(value ? 8192 : 0), SiteFlags2Field.ShowPeoplePickerSuggestionsForGuestUsers, requireCentralAdmin: false);
			if (!SPKillSwitch.IsActivated(SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch, "9/29/2017", "AuthZen_MoveAuditAuthZenPolicyUpdateToSharePointAuditRecord"))
			{
				SharePointAuditRecord.AuditAuthZenPolicyUpdate(showPeoplePickerSuggestionsForGuestUsers, value, SPAuditPolicy.ShowPeoplePickerSuggestionsForGuestUsers.ToString(), SharePointAuditOperation.SharingPolicyChanged, this);
			}
			else
			{
				AuditAuthZenPolicyUpdate(showPeoplePickerSuggestionsForGuestUsers, value, SPAuditPolicy.ShowPeoplePickerSuggestionsForGuestUsers.ToString(), SharePointAuditOperation.SharingPolicyChanged);
			}
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
	public bool ThicketSupportDisabled
	{
		get
		{
			return (Flags2 & SiteFlags2Field.ThicketSupportDisabled) > ~SiteFlags2Field.Invalid;
		}
		internal set
		{
			SaveFlags2((SiteFlags2Field)(value ? 8 : 0), SiteFlags2Field.ThicketSupportDisabled, requireCentralAdmin: false);
		}
	}

	internal bool AsyncFeatureActivationPending
	{
		get
		{
			return (Flags2 & SiteFlags2Field.AsyncFeatureActivationPending) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			SaveFlags2((SiteFlags2Field)(value ? 4 : 0), SiteFlags2Field.AsyncFeatureActivationPending, requireCentralAdmin: false);
		}
	}

	internal bool ContentTypesAndFieldActivationPending
	{
		get
		{
			return (Flags2 & SiteFlags2Field.ContentTypesAndFieldActivationPending) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			SaveFlags2((SiteFlags2Field)(value ? 4096 : 0), SiteFlags2Field.ContentTypesAndFieldActivationPending, requireCentralAdmin: false);
		}
	}

	internal bool HasHighWriteVolume
	{
		get
		{
			return (Flags2 & SiteFlags2Field.HighWriteVolume) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			if (!SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated)
			{
				if (!ContentDatabase.SupportsHighVolumeWriteSites)
				{
					throw new NotSupportedException();
				}
				SaveFlags2((SiteFlags2Field)(value ? 131072 : 0), SiteFlags2Field.HighWriteVolume, requireCentralAdmin: false);
			}
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public bool CommentsOnSitePagesDisabled
	{
		get
		{
			return (Flags2 & SiteFlags2Field.CommentsOnSitePagesDisabled) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			SaveFlags2((SiteFlags2Field)(value ? 65536 : 0), SiteFlags2Field.CommentsOnSitePagesDisabled, requireCentralAdmin: false);
		}
	}

	internal bool EffectiveCommentsOnSitePagesDisabled
	{
		get
		{
			if (!CommentsOnSitePagesDisabled)
			{
				return SPCollaborationTypesHelper.GetCommentsOnSitePagesDisabled(SiteSubscription, useCache: true);
			}
			return true;
		}
	}

	internal SPCommentsDisabledScope CommentsOnSitePagesDisabledScope
	{
		get
		{
			if (SPCollaborationTypesHelper.GetCommentsOnSitePagesDisabled(SiteSubscription, useCache: true))
			{
				return SPCommentsDisabledScope.Tenant;
			}
			if (CommentsOnSitePagesDisabled)
			{
				return SPCommentsDisabledScope.Site;
			}
			return SPCommentsDisabledScope.None;
		}
	}

	[ClientCallableProperty]
	public bool ExternalSharingTipsEnabled
	{
		get
		{
			Guid tenantId = Guid.Empty;
			if (SiteSubscription != null)
			{
				tenantId = SiteSubscription.Id.Id;
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPNotificationBar, SPContext.Current, tenantId) && ShareByEmailEnabled)
			{
				return SPCollaborationTypesHelper.GetExternalSharingTipsEnabledInTenant(SiteSubscription);
			}
			return false;
		}
	}

	internal bool CanOnlyShareToSiteMembers
	{
		get
		{
			using (new SPMonitoredScope("SPSite CanOnlyShareToSiteMembers", TraceSeverity.Medium))
			{
				bool result = true;
				foreach (SPWeb allWeb in AllWebs)
				{
					if (allWeb.MembersCanShare || allWeb.RequestAccessEnabled)
					{
						result = false;
					}
					allWeb.Dispose();
				}
				foreach (SPGroup siteGroup in RootWeb.SiteGroups)
				{
					if (siteGroup.AllowMembersEditMembership)
					{
						result = false;
					}
				}
				return result;
			}
		}
	}

	[ClientCallableProperty]
	public bool DisableCompanyWideSharingLinks
	{
		get
		{
			if (RootWeb == null)
			{
				return true;
			}
			string text = null;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				text = RootWeb.AllProperties["SiteDisableCompanyWideSharingLinks"] as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return text.ToUpperInvariant() == true.ToString(CultureInfo.InvariantCulture).ToUpperInvariant();
		}
		set
		{
			if (RootWeb != null)
			{
				RootWeb.AllProperties["SiteDisableCompanyWideSharingLinks"] = value.ToString(CultureInfo.InvariantCulture).ToUpperInvariant();
				RootWeb.Update();
			}
		}
	}

	[ClientCallableProperty]
	public bool DisableAppViews
	{
		get
		{
			if (RootWeb == null)
			{
				return true;
			}
			return (Flags2 & SiteFlags2Field.DisableAppViews) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			if (RootWeb != null)
			{
				SaveFlags2((SiteFlags2Field)(value ? 1024 : 0), SiteFlags2Field.DisableAppViews, requireCentralAdmin: false);
			}
		}
	}

	[ClientCallableProperty]
	public bool DisableFlows
	{
		get
		{
			if (RootWeb == null)
			{
				return true;
			}
			return (Flags2 & SiteFlags2Field.DisableFlows) > ~SiteFlags2Field.Invalid;
		}
		set
		{
			if (RootWeb != null)
			{
				SaveFlags2((SiteFlags2Field)(value ? 2048 : 0), SiteFlags2Field.DisableFlows, requireCentralAdmin: false);
			}
		}
	}

	public bool ResourceQuotaWarningNotificationSent => (Flags & BitField.resourceWarnSent) != 0;

	public bool ResourceQuotaExceededNotificationSent => (Flags & BitField.resourceMaxSent) != 0;

	public bool ResourceQuotaExceeded => (Flags & BitField.resourceMaxLock) != 0;

	internal bool UserSolutionActivated
	{
		get
		{
			if (m_userSolutionActivated.HasValue)
			{
				return m_userSolutionActivated.Value;
			}
			BitField bitField = m_bitField;
			if (bitField == BitField.Invalid)
			{
				bitField = (BitField)Request.GetSiteFlagsInternal(DefaultPageUrl);
			}
			return (bitField & BitField.userSolutionActivated) != 0;
		}
		set
		{
			m_userSolutionActivated = value;
		}
	}

	public bool WarningNotificationSent => (Flags & BitField.diskWarningSent) != 0;

	[Obsolete("Use the SPSiteSubscription user account directory path.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string UserAccountDirectoryPath
	{
		get
		{
			if (!WebApplication.Farm.CurrentUserIsAdministrator(allowContentApplicationAccess: true))
			{
				throw new UnauthorizedAccessException();
			}
			return Request.GetUserAccountDirectoryPath(Url, bCheckGlobalAdminPermission: false);
		}
		set
		{
			bool administratorOperationMode = AdministratorOperationMode;
			AdministratorOperationMode = true;
			try
			{
				Request.SetUserAccountDirectoryPath(Url, value);
			}
			finally
			{
				AdministratorOperationMode = administratorOperationMode;
			}
			InvalidateSite();
		}
	}

	public bool SyndicationEnabled
	{
		get
		{
			return (Flags & BitField.syndicationDisabled) == 0;
		}
		set
		{
			SaveFlags((!value) ? BitField.syndicationDisabled : (~BitField.Invalid), BitField.syndicationDisabled, requireCentralAdmin: false);
		}
	}

	public bool AllowRssFeeds
	{
		get
		{
			if (WebApplication.SyndicationEnabled)
			{
				return SyndicationEnabled;
			}
			return false;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPBasePermissions DenyPermissionsMask
	{
		get
		{
			if (!m_bDenyMaskInited)
			{
				m_maskDenyPermissions = (SPBasePermissions)Request.GetSiteDenyPermMask(Url);
				m_bDenyMaskInited = true;
			}
			return m_maskDenyPermissions;
		}
		set
		{
			Request.SetSiteDenyPermMask(Url, (ulong)value, bNoAdminCheck: false);
			m_maskDenyPermissions = value;
			m_bDenyMaskInited = true;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AadPassThroughPolicyId
	{
		get
		{
			if (!ContentDatabase.SupportsAadPassThroughPolicyId)
			{
				ULS.SendTraceTag(7135555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.Get_AadPassThroughPolicyId: Cannot get AadPassThroughPolicyId because the ContentDB is not upgraded for site '{0}'.", ID);
				return Guid.Empty;
			}
			if (!m_aadPassThroughPolicyId.HasValue)
			{
				try
				{
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAadPassThroughPolicyId(SiteId);
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sPSqlCommand);
					if (!sqlDataReader.Read())
					{
						throw new InvalidOperationException("Error in proc_GetWebPropertiesForAppWebs, no rowset returned.");
					}
					m_aadPassThroughPolicyId = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7135556u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.Get_AadPassThroughPolicyId: Error retrieving value for site '{0}'. {1}", ID, ex);
					throw;
				}
			}
			return m_aadPassThroughPolicyId.Value;
		}
		set
		{
			if (!ContentDatabase.SupportsAadPassThroughPolicyId)
			{
				ULS.SendTraceTag(7135557u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.Set_AadPassThroughPolicyId: Cannot set AadPassThroughPolicyId because the ContentDB is not upgraded for site '{0}'" + ID);
				if (value != Guid.Empty)
				{
					throw new NotSupportedException();
				}
			}
			else
			{
				Request.SetAadPassThroughPolicyId(Url, value, bNoAdminCheck: false);
				m_aadPassThroughPolicyId = value;
			}
		}
	}

	internal string AllowList
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	internal string DenyList
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string DenyPermissionsMaskGroupId
	{
		get
		{
			string result = null;
			if (Microsoft.SharePoint.Utilities.SPUtility.DenyPermMaskGroupIdEnabled())
			{
				if (!m_maskDenyPermissionsGroupIdInited)
				{
					m_maskDenyPermissionsGroupId = Request.GetSiteDenyPermMaskGroupId(Url);
					m_maskDenyPermissionsGroupIdInited = true;
				}
				result = m_maskDenyPermissionsGroupId;
			}
			else
			{
				ULS.SendTraceTag(4741265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DenyPermMaskGroupId is not enabled, nothing can be read from the database.");
			}
			return result;
		}
		set
		{
			if (Microsoft.SharePoint.Utilities.SPUtility.DenyPermMaskGroupIdEnabled())
			{
				Request.SetSiteDenyPermMaskGroupId(Url, value, bNoAdminCheck: false);
				m_maskDenyPermissionsGroupId = value;
				m_maskDenyPermissionsGroupIdInited = true;
			}
			else
			{
				ULS.SendTraceTag(4741266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DenyPermMaskGroupId is not enabled, nothing goes to the database.");
			}
		}
	}

	public DateTime CertificationDate
	{
		get
		{
			if (!m_bDWInited)
			{
				Request.GetDeadWebInfo(Url, out m_dtDWCertification, out m_nDWNotificationCount);
				m_bDWInited = true;
			}
			return m_dtDWCertification;
		}
	}

	public short DeadWebNotificationCount
	{
		get
		{
			if (!m_bDWInited)
			{
				Request.GetDeadWebInfo(Url, out m_dtDWCertification, out m_nDWNotificationCount);
				m_bDWInited = true;
			}
			return m_nDWNotificationCount;
		}
	}

	[ClientCallable]
	public SPRecycleBinItemCollection RecycleBin => new SPRecycleBinItemCollection(this, SPRecycleBinType.SiteRecycleBin);

	[ClientCallable]
	public SPChangeToken CurrentChangeToken => new SPChangeToken(this);

	[ClientCallable]
	internal string GeoLocation => SPFarm.GeoLocation;

	public SPWorkflowManager WorkflowManager => SPGlobal.WorkflowManager;

	internal SPIisSettings IisSettings => WebApplication.GetIisSettingsWithFallback(m_Zone);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPFeatureDefinitionCollection FeatureDefinitions
	{
		get
		{
			if (null == m_SiteFeatureDefinitionProvider)
			{
				m_SiteFeatureDefinitionProvider = new SPSiteFeatureDefinitionProvider(this);
			}
			return m_SiteFeatureDefinitionProvider.FeatureDefinitions;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUserSolutionCollection Solutions
	{
		get
		{
			if (m_SiteSolutions == null)
			{
				m_SiteSolutions = new SPUserSolutionCollection(this);
			}
			return m_SiteSolutions;
		}
	}

	internal SPAppRuntimeMetadataCollection AppRuntimeMetadataCollection
	{
		get
		{
			if (m_appRuntimeMetadataCollection == null)
			{
				m_appRuntimeMetadataCollection = new SPAppRuntimeMetadataCollection(this);
			}
			return m_appRuntimeMetadataCollection;
		}
	}

	[ClientCallable]
	public SPEventReceiverDefinitionCollection EventReceivers
	{
		get
		{
			if (m_eventReceivers == null)
			{
				m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
			}
			return m_eventReceivers;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAdministrationSiteType AdministrationSiteType
	{
		get
		{
			SPAdministrationSiteType result = SPAdministrationSiteType.None;
			if ((Flags & BitField.tenantAdministrationSite) != 0)
			{
				result = SPAdministrationSiteType.TenantAdministration;
			}
			return result;
		}
		set
		{
			if (!WebApplication.Farm.CurrentUserIsAdministrator(allowContentApplicationAccess: true))
			{
				throw new UnauthorizedAccessException();
			}
			ULS.SendTraceTag(1681273908u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting the administration site type to '{0}' for site url '{1}'", value.ToString(), Url);
			BitField bitFlags = ~BitField.Invalid;
			if (SPAdministrationSiteType.TenantAdministration == value)
			{
				bitFlags = BitField.tenantAdministrationSite;
				if (SiteSubscription != null)
				{
					SPTenantAdmin.SetTenantAdministrationSiteId(SiteSubscription, ID);
				}
			}
			else if ((Flags & BitField.tenantAdministrationSite) != 0 && SiteSubscription != null)
			{
				SPTenantAdmin.RemoveTenantAdministrationSiteId(SiteSubscription);
			}
			SaveFlags(bitFlags, BitField.tenantAdministrationSite);
			m_bitField = BitField.Invalid;
		}
	}

	internal string AppSiteDomainPrefix => m_appSiteDomainPrefix;

	internal string SiteSubscriptionName => m_subscriptionName;

	internal bool AppWebRequest => m_bIsAppWebRequest;

	[ClientCallableProperty(Name = "MaxItemsPerThrottledOperation", RESTfulPropertyType = typeof(int))]
	internal uint MaxItemsPerThrottledOperation_Client => WebApplication.MaxItemsPerThrottledOperation;

	[ClientCallable]
	public bool AllowDesigner
	{
		get
		{
			if (WebApplication != null && !WebApplication.AllowDesigner)
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowDesigner"))
			{
				if (!(WebApplication == null))
				{
					return WebApplication.AllowDesigner;
				}
				return true;
			}
			return properties["AllowDesigner"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)))
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowDesigner)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowDesigner"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public bool AllowRevertFromTemplate
	{
		get
		{
			if (WebApplication != null && !WebApplication.AllowRevertFromTemplate)
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowRevertFromTemplate"))
			{
				return false;
			}
			return properties["AllowRevertFromTemplate"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && !RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowRevertFromTemplate)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowRevertFromTemplate"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public bool AllowMasterPageEditing
	{
		get
		{
			if (WebApplication != null && !WebApplication.AllowMasterPageEditing)
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowMasterPageEditing"))
			{
				return false;
			}
			return properties["AllowMasterPageEditing"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)))
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowMasterPageEditing)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowMasterPageEditing"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable(Name = "ShowUrlStructure")]
	public bool ShowURLStructure
	{
		get
		{
			if (WebApplication != null && !WebApplication.ShowURLStructure)
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("ShowURLStructure"))
			{
				return false;
			}
			return properties["ShowURLStructure"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && !RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.ShowURLStructure)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["ShowURLStructure"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public string RequiredDesignerVersion
	{
		get
		{
			string result = "15.0.0.0";
			if (WebApplication != null)
			{
				result = WebApplication.RequiredDesignerVersion;
			}
			return result;
		}
	}

	[ClientCallable]
	public bool AllowCreateDeclarativeWorkflow
	{
		get
		{
			if ((WebApplication != null && !WebApplication.AllowCreateDeclarativeWorkflow) || !SPWorkflowManager.IsEnabled(this))
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowCreateDeclarativeWorkflow"))
			{
				if (WebApplication == null || WebApplication.AllowCreateDeclarativeWorkflow)
				{
					return SPWorkflowManager.IsEnabled(this);
				}
				return false;
			}
			return properties["AllowCreateDeclarativeWorkflow"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowCreateDeclarativeWorkflow || !SPWorkflowManager.IsEnabled(this))
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowCreateDeclarativeWorkflow"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public bool AllowSavePublishDeclarativeWorkflow
	{
		get
		{
			if ((WebApplication != null && !WebApplication.AllowSavePublishDeclarativeWorkflow) || !SPWorkflowManager.IsEnabled(this))
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowSavePublishDeclarativeWorkflow"))
			{
				if (WebApplication == null || WebApplication.AllowSavePublishDeclarativeWorkflow)
				{
					return SPWorkflowManager.IsEnabled(this);
				}
				return false;
			}
			return properties["AllowSavePublishDeclarativeWorkflow"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowSavePublishDeclarativeWorkflow || !SPWorkflowManager.IsEnabled(this))
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowSavePublishDeclarativeWorkflow"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[ClientCallable]
	public bool AllowSaveDeclarativeWorkflowAsTemplate
	{
		get
		{
			if ((WebApplication != null && !WebApplication.AllowSaveDeclarativeWorkflowAsTemplate) || !SPWorkflowManager.IsEnabled(this))
			{
				return false;
			}
			if (!RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return false;
			}
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("AllowSaveDeclarativeWorkflowAsTemplate"))
			{
				if (WebApplication == null || WebApplication.AllowSaveDeclarativeWorkflowAsTemplate)
				{
					return SPWorkflowManager.IsEnabled(this);
				}
				return false;
			}
			return properties["AllowSaveDeclarativeWorkflowAsTemplate"] == "1";
		}
		set
		{
			if (RootWeb.CurrentUser != null && (!RootWeb.CurrentUser.IsSiteAdmin || !RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
			{
				throw new UnauthorizedAccessException();
			}
			if (!WebApplication.AllowSaveDeclarativeWorkflowAsTemplate || !SPWorkflowManager.IsEnabled(this))
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["AllowSaveDeclarativeWorkflowAsTemplate"] = (value ? "1" : "0");
			RootWeb.Properties.Update();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string OutgoingEmailAddress
	{
		get
		{
			SPPropertyBag properties = RootWeb.Properties;
			if (!properties.ContainsKey("vti_outgoingemailid"))
			{
				if (WebApplication != null)
				{
					return WebApplication.OutboundMailSenderAddress;
				}
				return string.Empty;
			}
			return properties["vti_outgoingemailid"];
		}
		set
		{
			if (RootWeb.CurrentUser != null && !RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = RootWeb.Properties;
			properties["vti_outgoingemailid"] = value;
			RootWeb.Properties.Update();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool UserDefinedWorkflowsEnabled
	{
		get
		{
			if (WebApplication == null || !WebApplication.UserDefinedWorkflowsEnabled)
			{
				return false;
			}
			return (Flags & BitField.userDefinedWorkflowsDisabled) == 0;
		}
		set
		{
			if (!WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			SaveFlags((!value) ? BitField.userDefinedWorkflowsDisabled : (~BitField.Invalid), BitField.userDefinedWorkflowsDisabled);
		}
	}

	internal bool ClientObjectModelRequiresUseRemoteAPIsPermission => (Flags & BitField.clientObjectModelBypassUseRemoteAPIsPermission) == 0;

	internal SPManager UpgradeManager => SPManager.Instance;

	internal Dictionary<Guid, Version> UpgradeVersionsCache
	{
		get
		{
			if (m_UpgradeVersionsCache == null)
			{
				m_UpgradeVersionsCache = new Dictionary<Guid, Version>();
			}
			return m_UpgradeVersionsCache;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual bool CanUpgrade
	{
		get
		{
			if (!m_CanUpgrade.HasValue)
			{
				m_CanUpgrade = UpgradeManager.CanUpgrade(this);
			}
			else
			{
				UpgradeManager.Log.VerboseTag(2453952u, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] CanUpgrade value: {1}.", new object[2] { this, m_CanUpgrade }));
			}
			return m_CanUpgrade.Value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual bool NeedsUpgrade
	{
		get
		{
			if (!m_NeedsUpgrade.HasValue)
			{
				m_NeedsUpgrade = NeedsUpgradeByType(UpgradeManager.Session.V2VSiteUpgrade, recursive: false);
			}
			else
			{
				UpgradeManager.Log.VerboseTag(2453953u, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] NeedsUpgrade value: {1}.", new object[2] { this, m_NeedsUpgrade }));
			}
			return m_NeedsUpgrade.Value;
		}
		set
		{
			if (!value)
			{
				NeedsUpgradeFalse();
			}
			else
			{
				m_NeedsUpgrade = true;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public virtual SPUpgradeContext UpgradeContext
	{
		get
		{
			if (m_UpgradeContext == null)
			{
				m_UpgradeContext = new SPUpgradeContext();
			}
			return m_UpgradeContext;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public Guid GroupId
	{
		get
		{
			if (!m_groupIdInited)
			{
				InitSite();
			}
			return m_groupId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (!ContentDatabase.SupportsSiteGroupIdAndClassification && value != Guid.Empty)
			{
				throw new NotSupportedException();
			}
			SaveGroupId(value);
			InitGroupId(value);
		}
	}

	public bool? IsPrivateGroup
	{
		get
		{
			bool? result = null;
			if ((Flags2 & SiteFlags2Field.PrivateGroupSet) > ~SiteFlags2Field.Invalid)
			{
				result = (Flags2 & SiteFlags2Field.PrivateGroup) > ~SiteFlags2Field.Invalid;
			}
			return result;
		}
		internal set
		{
			if (value.HasValue)
			{
				SiteFlags2Field bitFlags = (SiteFlags2Field)(0x100L | (long)(value.Value ? 512 : 0));
				SaveFlags2(bitFlags, SiteFlags2Field.PrivateGroupSet | SiteFlags2Field.PrivateGroup, requireCentralAdmin: false);
			}
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public string Classification
	{
		get
		{
			if (!m_siteClassificationInited)
			{
				InitSite();
			}
			return m_siteClassification;
		}
		set
		{
			if (!ContentDatabase.SupportsSiteGroupIdAndClassification && value != null)
			{
				throw new NotSupportedException();
			}
			SaveClassification(value);
			InitClassification(value);
		}
	}

	private SPSharingProperties SharingProperties
	{
		get
		{
			if (m_sharingProperties == null)
			{
				InitSite();
			}
			return m_sharingProperties;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SharingLinkKind DefaultLinkType
	{
		get
		{
			return SharingProperties.DefaultLinkType;
		}
		set
		{
			if (!ContentDatabase.SupportsSiteSharingProperties)
			{
				throw new NotSupportedException();
			}
			if (SharingProperties.DefaultLinkType != value)
			{
				AuditDefaultLinkTypeUpdate(value);
				SharingProperties.DefaultLinkType = value;
				SaveSharingProperties();
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Microsoft.SharePoint.Sharing.Role DefaultLinkPermission
	{
		get
		{
			return SharingProperties.DefaultLinkPermission;
		}
		set
		{
			if (!ContentDatabase.SupportsSiteSharingProperties)
			{
				throw new NotSupportedException();
			}
			if (SharingProperties.DefaultLinkPermission != value)
			{
				AuditDefaultLinkPermissionUpdate(value);
				SharingProperties.DefaultLinkPermission = value;
				SaveSharingProperties();
			}
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public Guid HubSiteId
	{
		get
		{
			if (ContentDatabase.SupportsSiteDepartmentId)
			{
				if (!m_departmentIdInited)
				{
					InitSite();
				}
				return m_departmentId;
			}
			return Guid.Empty;
		}
		internal set
		{
			if (SPKillSwitch.IsActivated(FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch"))
			{
				SiteAdminPermissionCheck();
			}
			if (!ContentDatabase.SupportsSiteDepartmentId && value != Guid.Empty)
			{
				throw new NotSupportedException();
			}
			SaveDepartmentId(value);
			InitDepartmentId(value);
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool IsHubSite
	{
		get
		{
			if (DepartmentIdApiEnabled() && HubSiteId != Guid.Empty)
			{
				return Features[HubSiteFeatureId] != null;
			}
			return false;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public string StatusBarText
	{
		get
		{
			if (RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return RootWeb.AllProperties["SiteStatusBarText"] as string;
			}
			return string.Empty;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(UseACPForStatusBarProperties, "10/01/2017", "UseACPForStatusBarProperties"))
			{
				RootWeb.Update();
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					RootWeb.AllProperties["SiteStatusBarText"] = value;
					RootWeb.Update();
					return;
				}
			}
			RootWeb.AllProperties["SiteStatusBarText"] = value;
			RootWeb.Update();
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public string StatusBarLink
	{
		get
		{
			if (RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				return RootWeb.AllProperties["SiteStatusBarLink"] as string;
			}
			return string.Empty;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(UseACPForStatusBarProperties, "10/01/2017", "UseACPForStatusBarProperties"))
			{
				RootWeb.Update();
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					RootWeb.AllProperties["SiteStatusBarLink"] = value;
					RootWeb.Update();
					return;
				}
			}
			RootWeb.AllProperties["SiteStatusBarLink"] = value;
			RootWeb.Update();
		}
	}

	[SubsetCallableIncludeInternalMember]
	internal static void RegisterCallContextUserCodeToken(byte[] userCodeToken)
	{
		if (!SPProxyThreadEnabler.InProxyCall)
		{
			throw new InvalidOperationException();
		}
		SPThreadContext.Set("SPUSERCODETOKEN_KEY", userCodeToken);
		ULS.SendTraceTag(1684484965u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "RegisterCallContextUserCodeToken Key={0}, Length={1}", SPCallContextId.Current, userCodeToken.Length);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void SPSiteConstructor(SPFarm farm, Guid applicationId, Guid contentDatabaseId, Guid siteId, Guid siteSubscriptionId, SPUrlZone zone, Uri requestUri, SPResourcePath serverRelativeUrl, bool hostHeaderIsSiteName, SPUserToken userToken, bool appWebRequest, string appHostHeaderRedirectDomain, string appSiteDomainPrefix, string subscriptionName, string appSiteDomainId, Uri primaryUri)
	{
		m_ApplicationId = applicationId;
		m_ConfigurationDatabase = farm.ConfigurationDatabase;
		m_ContentDatabaseId = contentDatabaseId;
		m_gSiteId = siteId;
		if (Guid.Empty != siteSubscriptionId)
		{
			m_Subscription = new SPSiteSubscription(null, siteSubscriptionId, farm, zone);
		}
		m_Zone = zone;
		m_HostHeaderIsSiteName = hostHeaderIsSiteName;
		m_AppHostHeaderRedirectDomain = appHostHeaderRedirectDomain;
		m_OriginalUri = requestUri;
		m_PrimaryUri = primaryUri;
		m_strServerRelativeUrl = serverRelativeUrl;
		m_bIsAppWebRequest = appWebRequest;
		m_appSiteDomainPrefix = appSiteDomainPrefix;
		m_subscriptionName = subscriptionName;
		m_appSiteDomainId = appSiteDomainId;
		if (SPSecurity.ImpersonatingSelf && userToken == null)
		{
			m_bAdministratorOperationMode = SPSecurity.ProcessIdIsGlobalAdmin;
		}
		if (userToken != null && userToken.IsSystemAccount)
		{
			ULS.SendTraceTag(8722395u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "SPSite as SystemAccount: {0}", Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose));
		}
		m_bImpersonatingSelfAtCreation = SPSecurity.ImpersonatingSelf;
		SPUserToken sPUserToken = userToken;
		if (SPProxyThreadEnabler.InProxyCall)
		{
			if (m_bImpersonatingSelfAtCreation)
			{
				m_bSiteInProxyCreatedAsAnotherUser = true;
			}
			else
			{
				SPUserCodeToken userCodeToken = SPSecurity.GetUserCodeToken();
				if (userToken == null)
				{
					if (siteId != userCodeToken.SiteId)
					{
						SPSiteCache.InvalidateCacheEntry(requestUri, siteId);
						using (SPSite sPSite = new SPSite(SPFarm.Local, requestUri, contextSite: true, new SPUserToken(null)))
						{
							siteId = sPSite.SiteId;
						}
						if (siteId != userCodeToken.SiteId)
						{
							throw new ArgumentOutOfRangeException(SPResource.GetString("CannotCreateDifferentSPSite"));
						}
						m_gSiteId = siteId;
					}
					sPUserToken = userCodeToken.UserToken;
				}
				else if (userCodeToken == null || siteId != userCodeToken.SiteId || (userToken.BinaryToken != null && !userToken.CompareUser(userCodeToken.UserToken)))
				{
					m_bSiteInProxyCreatedAsAnotherUser = true;
				}
			}
		}
		if (sPUserToken != null)
		{
			byte[] token = SPUserToken.AttachAppPrincipalToken(sPUserToken.BinaryToken, SPSecurity.CurrentAppPrincipalToken, SPSecurity.CurrentAppPrincipalTokenSuppressed);
			sPUserToken = new SPUserToken(token);
			CopyUserToken(sPUserToken);
		}
		else if (!m_bIsContextSite)
		{
			InitUserToken(null);
		}
		if (m_UserToken != null)
		{
			m_appPrincipalToken = SPUserToken.GetAppPrincipalToken(m_UserToken);
		}
		if (m_appPrincipalToken == null)
		{
			m_appPrincipalToken = SPSecurity.CurrentAppPrincipalToken;
		}
		if (!m_bAdministratorOperationMode)
		{
			SPRequestContext.RegisterSite(this);
		}
		m_strServerRelativeUrl = SPResourcePath.FromDecodedUrl(m_strServerRelativeUrl.DecodedUrl.Trim());
	}

	internal static int GetRootWebTemplateIdFromUrl(Uri siteUri)
	{
		int result = -1;
		bool flag = false;
		Uri requestUri = siteUri;
		Guid applicationId = Guid.Empty;
		Guid contentDatabaseId = Guid.Empty;
		Guid siteId = Guid.Empty;
		Guid siteSubscriptionId = Guid.Empty;
		bool lookupRequiredContext = false;
		bool hostHeaderIsSiteName = false;
		bool appWebRequest = false;
		string appHostHeaderRedirectDomain = null;
		string appSiteDomainPrefix = null;
		string subscriptionName = null;
		string appSiteDomainId = null;
		Uri primaryUri = null;
		try
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				ULS.SendTraceTag(18100299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetRootWebTemplateIdFromUrl: LookupSiteInfo failed for {0} since SPFarm.Local is null", requestUri.ToString());
			}
			else
			{
				LookupSiteInfo(local, contextSite: false, swapSchemeForPathBasedSites: false, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out SPUrlZone _, out string _, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
				flag = true;
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(18100300u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetRootWebTemplateIdFromUrl: LookupSiteInfo failed for {0}", requestUri.ToString());
		}
		if (flag)
		{
			if (contentDatabaseId.Equals(Guid.Empty) || siteId.Equals(Guid.Empty))
			{
				ULS.SendTraceTag(18100301u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRootWebTemplateIdFromUrl: Site {0} found but contentdb id {1} or site id {2} is empty!", requestUri.ToString(), contentDatabaseId, siteId);
			}
			else
			{
				SPContentDatabase sPContentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(contentDatabaseId);
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteProps(siteId);
				using SqlDataReader sqlDataReader = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
				if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(15))
				{
					result = sqlDataReader.GetInt32(15);
				}
			}
		}
		return result;
	}

	internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out SPResourcePath serverRelativeUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
	{
		string serverRelativeUrl2 = null;
		try
		{
			LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out zone, out serverRelativeUrl2, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
		}
		finally
		{
			serverRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(serverRelativeUrl2, bNoTrace: true);
		}
	}

	internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out string serverRelativeUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
	{
		string siteRedirectUrl = null;
		LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out zone, out serverRelativeUrl, out siteRedirectUrl, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
	}

	internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out string serverRelativeUrl, out string siteRedirectUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
	{
		if (contextSite)
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items["HttpHandlerSPSiteSubscriptionId"] == null)
			{
				current.Items["HttpHandlerSPSiteSubscriptionId"] = Guid.Empty;
			}
		}
		if (farm == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", requestUri.OriginalString));
		}
		if (!requestUri.IsAbsoluteUri || (requestUri.Scheme != Uri.UriSchemeHttp && requestUri.Scheme != Uri.UriSchemeHttps))
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", requestUri.OriginalString));
		}
		appSiteDomainPrefix = null;
		subscriptionName = null;
		appSiteDomainId = null;
		appHostHeaderRedirectDomain = null;
		ULS.SendTraceTag(913586274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up {0} site {1} in the farm {2}", contextSite ? "context " : string.Empty, requestUri.OriginalString, farm.Name);
		SPAlternateUrl alternateUrl;
		ISPSiteLookupInfo hostHeaderSiteInfo;
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(farm, requestUri, swapSchemeForPathBasedSites, contextSite, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
		if (sPWebApplication == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", requestUri.OriginalString));
		}
		if (hostHeaderSiteInfo != null)
		{
			ULS.SendTraceTag(913586275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site lookup found the host header site {0}.", requestUri.OriginalString);
			SPHostHeaderSiteUri.GetSchemeHostHeaderZoneForSiteCreation(farm, sPWebApplication, hostHeaderSiteInfo, requestUri, out var scheme, out var hostHeader, out zone);
			Uri uri = new Uri(GetHostHeaderUrlFromLookupKey(scheme, hostHeader), requestUri.PathAndQuery);
			SPAppSiteLookupInfoRequestContainer sPAppSiteLookupInfoRequestContainer = hostHeaderSiteInfo as SPAppSiteLookupInfoRequestContainer;
			SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = SPSiteCache.GetMultiUrlLookupInfoForHostHeaderSite(requestUri, farm);
			if (contextSite)
			{
				SPAlternateUrl.SetContextUri(uri);
			}
			if (sPAppSiteLookupInfoRequestContainer != null)
			{
				SPSiteLookupInfo containedSiteInfo = sPAppSiteLookupInfoRequestContainer.ContainedSiteInfo;
				Uri uri2 = (containedSiteInfo.HostHeaderIsSiteName ? new Uri(scheme + Uri.SchemeDelimiter + multiUrlLookupInfoForHostHeaderSite.SiteUrl) : ((!(SPWebService.ContentService != null) || SPWebService.ContentService.SupportMultipleAppDomains) ? new Uri(sPWebApplication.GetResponseUri(zone, containedSiteInfo.Path), "") : new Uri(sPWebApplication.GetResponseUri(SPUrlZone.Default, containedSiteInfo.Path), "")));
				appHostHeaderRedirectDomain = uri2.Scheme + Uri.SchemeDelimiter + uri2.Authority;
			}
			applicationId = hostHeaderSiteInfo.ApplicationId;
			contentDatabaseId = hostHeaderSiteInfo.DatabaseId;
			siteId = hostHeaderSiteInfo.SiteId;
			siteSubscriptionId = hostHeaderSiteInfo.SiteSubscriptionId;
			if (SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains)
			{
				zone = multiUrlLookupInfoForHostHeaderSite?.Zone ?? SPUrlZone.Default;
			}
			requestUri = uri;
			serverRelativeUrl = GetHostHeaderRelativeUrlFromLookupKey(hostHeaderSiteInfo.Path);
			siteRedirectUrl = hostHeaderSiteInfo.RedirectUrl;
			hostHeaderIsSiteName = hostHeaderSiteInfo.HostHeaderIsSiteName;
			subscriptionName = hostHeaderSiteInfo.SubscriptionName;
			appWebRequest = null != sPAppSiteLookupInfoRequestContainer;
			appSiteDomainId = ((multiUrlLookupInfoForHostHeaderSite != null) ? multiUrlLookupInfoForHostHeaderSite.AppSiteDomainId : hostHeaderSiteInfo.AppSiteDomainId);
			appSiteDomainPrefix = Microsoft.SharePoint.Utilities.SPUtility.BuildAppSiteDomainPrefix(subscriptionName, appSiteDomainId);
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && !hostHeaderIsSiteName)
			{
				primaryUri = new Uri(sPWebApplication.GetResponseUri(SPUrlZone.Default).Scheme + Uri.SchemeDelimiter + hostHeaderSiteInfo.Path);
			}
			else
			{
				primaryUri = new Uri(SPHostHeaderSiteUri.GetSchemeString(hostHeaderSiteInfo.HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + hostHeaderSiteInfo.Path);
			}
		}
		else
		{
			ULS.SendTraceTag(913586276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up the additional information about the typical site {0}.", requestUri.OriginalString);
			if (lookupRequiredContext)
			{
				ULS.SendTraceTag(913586277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The lookup of site {0} fell back on the http context.  Alternate access mapping will be skipped.", requestUri.OriginalString);
				zone = SPUrlZone.Default;
			}
			else
			{
				ULS.SendTraceTag(913586278u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site lookup is replacing {0} with the alternate access url {1}.", requestUri.OriginalString, alternateUrl.IncomingUrl);
				requestUri = sPWebApplication.Farm.AlternateUrlCollections.RebaseUriWithAlternateUriCore(requestUri, alternateUrl, null);
				zone = alternateUrl.UrlZone;
			}
			ULS.SendTraceTag(913586279u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up typical site {0} in web application {1}.", requestUri.OriginalString, sPWebApplication.ToString());
			string redirectUrl = null;
			if (!SPSiteCache.Lookup(requestUri, sPWebApplication, zone, out var result, out serverRelativeUrl, out redirectUrl))
			{
				throw new FileNotFoundException(SPResource.GetString("CannotFindSite", (hostHeaderSiteInfo != null) ? "host header" : string.Empty, requestUri.OriginalString, sPWebApplication.ToString()), redirectUrl);
			}
			ULS.SendTraceTag(913586280u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Found typical site {0} ({1}) in web application {2}.", new object[3]
			{
				serverRelativeUrl,
				result.SiteId.ToString(),
				sPWebApplication.ToString()
			}));
			applicationId = sPWebApplication.Id;
			contentDatabaseId = result.DatabaseId;
			siteId = result.SiteId;
			siteSubscriptionId = result.SiteSubscriptionId;
			siteRedirectUrl = result.RedirectUrl;
			hostHeaderIsSiteName = false;
			appWebRequest = false;
			appSiteDomainPrefix = ((ISPSiteLookupInfo)result).AppSiteDomainPrefix;
			subscriptionName = ((ISPSiteLookupInfo)result).SubscriptionName;
			appSiteDomainId = ((ISPSiteLookupInfo)result).AppSiteDomainId;
			primaryUri = sPWebApplication.GetResponseUri(SPUrlZone.Default, result.Path);
		}
		if (contextSite)
		{
			HttpContext current2 = HttpContext.Current;
			if (current2 != null)
			{
				current2.Items["HttpHandlerSPSiteSubscriptionId"] = siteSubscriptionId;
			}
		}
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites, SPUserToken userToken, bool readOnlyIntent)
	{
		string appHostHeaderRedirectDomain = null;
		string appSiteDomainPrefix = null;
		string subscriptionName = null;
		string appSiteDomainId = null;
		m_bIsContextSite = contextSite;
		if (!SPKillSwitch.IsActivated(new Guid("3bd43c4c-1aad-4d9d-8d4c-802280c36487"), "2017/08/07", "ReadOnlyIntent"))
		{
			m_ReadOnlyIntent = readOnlyIntent;
			if (readOnlyIntent)
			{
				ULS.SendTraceTag(24155413u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site is in readOnlyIntent mode");
			}
		}
		requestUri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(requestUri);
		LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out m_LookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out SPResourcePath serverRelativeUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out Uri primaryUri);
		SPSiteConstructor(farm, applicationId, contentDatabaseId, siteId, siteSubscriptionId, zone, requestUri, serverRelativeUrl, hostHeaderIsSiteName, userToken, appWebRequest, appHostHeaderRedirectDomain, appSiteDomainPrefix, subscriptionName, appSiteDomainId, primaryUri);
	}

	private SPSite(Guid id, SPFarm farm, SPUrlZone zone, SPUserToken userToken, bool readOnlyIntent)
	{
		if (farm == null)
		{
			throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", id.ToString()));
		}
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(id, farm);
		if (sPSiteLookupInfo == null)
		{
			throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", id.ToString()));
		}
		SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrlUnsafe(sPSiteLookupInfo.Path, bNoTrace: true);
		string appHostHeaderRedirectDomain = null;
		SPWebApplication sPWebApplication = (SPWebApplication)farm.GetObject(sPSiteLookupInfo.ApplicationId);
		if (sPWebApplication == null)
		{
			SPSiteCache.ClearLookupIdCacheEntry(id);
			sPSiteLookupInfo = SPSiteCache.LookupById(id, farm);
			if (sPSiteLookupInfo == null)
			{
				throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", id.ToString()));
			}
			sPWebApplication = (SPWebApplication)farm.GetObject(sPSiteLookupInfo.ApplicationId);
			if (sPWebApplication == null)
			{
				throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", id.ToString()));
			}
		}
		Uri uri;
		Uri uri2;
		if (sPSiteLookupInfo.HostHeaderIsSiteName)
		{
			ULS.SendTraceTag(913586281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Site lookup by id found the host header site {0}.", new object[1] { sPResourcePath }));
			sPResourcePath = SPResourcePath.FromDecodedUrlUnsafe(GetHostHeaderRelativeUrlFromLookupKey(sPSiteLookupInfo.Path));
			uri = GetHostHeaderUrlFromLookupKey(SPHostHeaderSiteUri.GetSchemeStringFromSiteInfo(sPWebApplication, sPSiteLookupInfo), sPSiteLookupInfo.Path);
			uri2 = null;
			if (zone != SPUrlZone.Default)
			{
				VerifyMultiUrlMode();
				uri2 = SPAlternateUrl.GetHostNamedSiteUrl(id, zone, farm);
			}
			if (uri2 == null)
			{
				uri2 = uri;
			}
		}
		else
		{
			ULS.SendTraceTag(913586282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Site lookup by id found the typical site {0}.", new object[1] { sPResourcePath }));
			uri2 = sPWebApplication.GetResponseUri(zone, sPSiteLookupInfo.Path);
			uri = sPWebApplication.GetResponseUri(SPUrlZone.Default, sPSiteLookupInfo.Path);
		}
		if (!SPKillSwitch.IsActivated(new Guid("3bd43c4c-1aad-4d9d-8d4c-802280c36487"), "2017/08/07", "ReadOnlyIntent"))
		{
			m_ReadOnlyIntent = readOnlyIntent;
			if (readOnlyIntent)
			{
				ULS.SendTraceTag(24155414u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site is in readOnlyIntent mode");
			}
		}
		SPSiteConstructor(farm, sPSiteLookupInfo.ApplicationId, sPSiteLookupInfo.DatabaseId, id, sPSiteLookupInfo.SiteSubscriptionId, zone, uri2, sPResourcePath, sPSiteLookupInfo.HostHeaderIsSiteName, userToken, appWebRequest: false, appHostHeaderRedirectDomain, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainPrefix, ((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId, uri);
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite)
		: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites: false, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites)
		: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites, bool readOnlyIntent)
		: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites, SPSecurity.GetDefaultUserToken(), readOnlyIntent)
	{
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, SPUserToken userToken)
		: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites: false, userToken, readOnlyIntent: false)
	{
	}

	internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, SPUserToken userToken, bool readOnlyIntent)
		: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites: false, userToken, readOnlyIntent)
	{
	}

	internal SPSite(SPContentDatabase contentDatabase, Uri requestUri, bool isHostHeader)
	{
		if (contentDatabase == null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (contentDatabase.IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
		m_ContentDatabase = contentDatabase;
		m_WebApplication = contentDatabase.WebApplication;
		SPResourcePath emptyPath = SPResourcePath.EmptyPath;
		requestUri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(requestUri);
		emptyPath = (isHostHeader ? SPResourcePath.FromDecodedUrlUnsafe(requestUri.Host + HttpUtility.UrlDecode(requestUri.AbsolutePath)) : SPResourcePath.FromDecodedUrlUnsafe(HttpUtility.UrlDecode(requestUri.AbsolutePath)));
		Guid guid = SPUnattachedDatabaseUtility.LookupIdContentDatabase(contentDatabase, emptyPath.DecodedUrl);
		if (isHostHeader)
		{
			emptyPath = SPResourcePath.FromDecodedUrlUnsafe(HttpUtility.UrlDecode(requestUri.AbsolutePath));
		}
		string subscriptionName = null;
		string appSiteDomainId = null;
		string appSiteDomainPrefix = null;
		contentDatabase.GetAppSiteDomainPrefix(guid, out subscriptionName, out appSiteDomainId);
		if (!string.IsNullOrEmpty(subscriptionName) && !string.IsNullOrEmpty(appSiteDomainId))
		{
			appSiteDomainPrefix = Microsoft.SharePoint.Utilities.SPUtility.BuildAppSiteDomainPrefix(subscriptionName, appSiteDomainId);
		}
		ULS.SendTraceTag(4498048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App site domain prefix from unattached content db retrieved as: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", guid, requestUri.ToString(), string.IsNullOrEmpty(subscriptionName) ? "<none>" : subscriptionName, string.IsNullOrEmpty(appSiteDomainId) ? "<none>" : appSiteDomainId);
		SPSiteConstructor(contentDatabase.Farm, m_WebApplication.Id, contentDatabase.Id, guid, Guid.Empty, SPUrlZone.Default, requestUri, emptyPath, isHostHeader, SPSecurity.GetDefaultUserToken(), appWebRequest: false, null, appSiteDomainPrefix, subscriptionName, appSiteDomainId, requestUri);
	}

	public SPSite(string requestUrl)
		: this(SPFarm.Local, new Uri(requestUrl), contextSite: false, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite(string requestUrl, SPUserToken userToken)
		: this(SPFarm.Local, new Uri(requestUrl), contextSite: false, userToken, readOnlyIntent: false)
	{
	}

	internal SPSite(SPResourcePath requestUrl)
		: this(SPFarm.Local, SPResourcePath.ToUri(requestUrl), contextSite: false, SPSecurity.GetDefaultUserToken())
	{
	}

	internal SPSite(Guid id, SPFarm farm, SPUrlZone zone)
		: this(id, farm, zone, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	public SPSite(Guid id)
		: this(id, SPFarm.Local, SPUrlZone.Default, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite(Guid id, SPUrlZone zone)
		: this(id, SPFarm.Local, zone, SPSecurity.GetDefaultUserToken(), readOnlyIntent: false)
	{
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite(Guid id, SPUserToken userToken)
		: this(id, SPUrlZone.Default, userToken)
	{
	}

	[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite(Guid id, SPUrlZone zone, SPUserToken userToken)
		: this(id, SPFarm.Local, zone, userToken, readOnlyIntent: false)
	{
	}

	internal SPSite(Guid id, SPUrlZone zone, SPUserToken userToken, bool readOnlyIntent)
		: this(id, SPFarm.Local, zone, userToken, readOnlyIntent)
	{
	}

	private void InitSite()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bInited)
		{
			bool pfIsEvalSite = false;
			Guid pgSourceSiteId = Guid.Empty;
			Guid pgEvalSiteId = Guid.Empty;
			long pllSiteFlags = -1L;
			StorePath pbstrServerRelativeUrl = SPResourcePath.ToStorePath(m_strServerRelativeUrl);
			DateTime pdtExpirationDate = DateTime.MaxValue;
			DateTime pdtReminderDate = DateTime.MinValue;
			Guid pgGroupId = Guid.Empty;
			string pbstrSiteClassification = null;
			string pbstrComplianceAttribute = null;
			Guid pgDepartmentId = Guid.Empty;
			bool pfIsSiteKeyEnabled = false;
			string pbstrSharingProperties = null;
			SPRequest request = Request;
			ULS.ShipAssertTag(6895834u, ULSCat.msoulscat_WSS_Topology, request != null, "request must not be null");
			int plSchemaMajorVersion;
			int plSchemaMinorVersion;
			int plSchemaBuildVersion;
			int plSchemaRevisionVersion;
			int plUpgradeFlags;
			Guid pgSubscriptionIdDB;
			try
			{
				request.OpenSite(DefaultPageUrl, bGetUrlOnly: false, out pbstrServerRelativeUrl, out m_gSiteId, out m_OwnerID, out m_nSecondaryContactID, out m_dtLastContentChange, out m_dtLastSecurityChange, out plSchemaMajorVersion, out plSchemaMinorVersion, out plSchemaBuildVersion, out plSchemaRevisionVersion, out pfIsEvalSite, out pgSourceSiteId, out pdtExpirationDate, out pgEvalSiteId, out plUpgradeFlags, out pdtReminderDate, out m_DiskQuota, out m_DiskUsed, out m_DiskWarning, out m_rootWebTemplateId, out m_subSettingsCacheFlags, out pllSiteFlags, out pgGroupId, out pbstrSiteClassification, out pgSubscriptionIdDB, out pbstrComplianceAttribute, out pgDepartmentId, out pfIsSiteKeyEnabled, out pbstrSharingProperties);
			}
			finally
			{
				m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(pbstrServerRelativeUrl.strPath, bNoTrace: true);
			}
			VerifySiteSubscriptionId(pgSubscriptionIdDB);
			m_siteFlags2 = (SiteFlags2Field)pllSiteFlags;
			InitGroupId(pgGroupId);
			InitClassification(pbstrSiteClassification);
			InitDepartmentId(pgDepartmentId);
			InitComplianceAttribute(pbstrComplianceAttribute);
			InitSharingProperties(pbstrSharingProperties);
			InitSiteUpgradeProperties(plUpgradeFlags, pfIsEvalSite, pgSourceSiteId, pdtExpirationDate, pgEvalSiteId, plSchemaMajorVersion, plSchemaMinorVersion, plSchemaBuildVersion, plSchemaRevisionVersion, pdtReminderDate);
			IsSiteKeyEnabled = pfIsSiteKeyEnabled;
			m_bInited = true;
			m_bQuotaPropertiesInited = true;
		}
	}

	internal void UpdateGridViewToDataView()
	{
		SqlCommand sqlCommand = null;
		SqlSession sqlSession = SqlSession;
		try
		{
			sqlCommand = new SqlCommand("proc_UpdateGridViewToDataViewForSite");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@SiteId", ID);
			sqlCommand.Parameters.AddWithValue("@DataViewId", new Guid("a6524906-3fd2-ee4e-23ee-252d3c6e0dc9"));
			sqlCommand.Parameters.AddWithValue("@ListViewId", new Guid("05d0fd94-372a-5ee7-b480-ccb8f9cd2c23"));
			sqlCommand.Parameters.AddWithValue("@ListViewId14", new Guid("baf5274e-a800-8dc3-96d0-0003d9405663"));
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1454981u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", ex.ToString());
			throw;
		}
		finally
		{
			sqlCommand.Dispose();
		}
	}

	internal static SPSite TryGetSiteById(Guid siteId)
	{
		SPSite sPSite = null;
		if (SPKillSwitch.IsActivated(TryGetSPSiteAndLockStatusKillSwitch, "03/10/2017", "TryGetSPSiteAndLockStatusKillSwitch"))
		{
			try
			{
				sPSite = new SPSite(siteId);
				_ = sPSite.Flags;
				return sPSite;
			}
			catch (FileNotFoundException)
			{
				sPSite?.Dispose();
				return null;
			}
			catch (DirectoryNotFoundException)
			{
				sPSite?.Dispose();
				return null;
			}
		}
		bool locked = false;
		sPSite = TryGetSiteById(siteId, out locked);
		if (locked)
		{
			sPSite?.Dispose();
			throw new SPException("SiteLocked", -2130575247);
		}
		return sPSite;
	}

	internal static SPSite TryGetSiteById(Guid siteId, out bool locked)
	{
		SPSite sPSite = null;
		locked = false;
		try
		{
			sPSite = new SPSite(siteId);
			_ = sPSite.Flags;
			return sPSite;
		}
		catch (FileNotFoundException)
		{
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
			return null;
		}
		catch (SPException ex3)
		{
			if (ex3.ErrorCode == -2130575247)
			{
				ULS.SendTraceTag(36503964u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteId:[{0}] is locked.", siteId);
				locked = true;
				return sPSite;
			}
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
			throw;
		}
	}

	internal void CheckImpersonationState()
	{
		if (SPProxyThreadEnabler.InProxyCall)
		{
			if (m_bSiteInProxyCreatedAsAnotherUser && !SPSecurity.ImpersonatingSelf && !SPSecurity.RunAsUserInProgress)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected);
				ULS.SendTraceTag(6914848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Mixed impersonation state exception. Stack: '{0}'.", text);
				throw new SPException(strMixedImpersonationState);
			}
		}
		else if (m_bCheckImpersonationState && !m_bImpersonating && m_bImpersonatingSelfAtCreation && !SPSecurity.ImpersonatingSelf)
		{
			ULS.SendTraceTag(946614639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", strMixedImpersonationState);
		}
	}

	private void CopyUserToken(SPUserToken userToken)
	{
		m_bImpersonating = true;
		if (userToken.BinaryToken != null)
		{
			m_UserToken = new byte[userToken.BinaryToken.Length];
			userToken.BinaryToken.CopyTo(m_UserToken, 0);
			if (WebApplication.UseClaimsAuthentication)
			{
				m_UserName = userToken.GetClaimsUserLoginName();
			}
		}
		else
		{
			m_bAsAnonymous = true;
		}
	}

	internal void UpdateTokenForSystemAccount(SPUser user)
	{
		if (!m_bUpdatedToSystemToken && user.ID == 1073741823)
		{
			CopyUserToken(user.UserToken);
			m_bUpdatedToSystemToken = true;
		}
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	internal void InitUserToken(SPRequest request)
	{
		if (m_UserToken != null)
		{
			return;
		}
		SPAppPrincipalToken currentAppPrincipalToken = SPSecurity.CurrentAppPrincipalToken;
		bool currentAppPrincipalTokenSuppressed = SPSecurity.CurrentAppPrincipalTokenSuppressed;
		if (SPSecurity.ApplicationPrincipal != null)
		{
			m_UserToken = SPUserToken.AttachAppPrincipalToken(SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken, currentAppPrincipalToken, currentAppPrincipalTokenSuppressed);
			return;
		}
		IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
		bool isAuthenticated = currentUserIdentity.IsAuthenticated;
		SPGuestUserContext sPGuestUserContext = null;
		if (!isAuthenticated)
		{
			SPGuestUserContextProperty withoutCreating = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>();
			if (withoutCreating != null && withoutCreating.GuestUserContext != null && withoutCreating.GuestUserContext.IsAuthenticated)
			{
				sPGuestUserContext = withoutCreating.GuestUserContext;
			}
			if (sPGuestUserContext == null)
			{
				m_bAsAnonymous = true;
				return;
			}
		}
		bool flag = currentUserIdentity is WindowsIdentity;
		IClaimsIdentity val = null;
		bool flag2 = false;
		if (flag)
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent(ifImpersonating: true);
			if (current == null)
			{
				flag2 = true;
			}
			else
			{
				current.Dispose();
			}
		}
		string bstrAppPrincipal = null;
		bool bIsHostHeaderAppPrincipal = false;
		string bstrAppPerms = null;
		if (currentAppPrincipalToken != null)
		{
			bstrAppPrincipal = currentAppPrincipalToken.Name;
			bIsHostHeaderAppPrincipal = currentAppPrincipalToken.IsHostHeaderAppPrincipal;
			bstrAppPerms = currentAppPrincipalToken.AppPrincipalPerms;
		}
		if (flag && flag2)
		{
			try
			{
				using (((WindowsIdentity)currentUserIdentity).Impersonate())
				{
					if (!WebApplication.UseClaimsAuthentication)
					{
						if (request == null)
						{
							using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
							{
								m_UserToken = sPRequestAny.Request.GetTokenOfCurrentUser(flag, null, null, null, 0u, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
								return;
							}
						}
						m_UserToken = request.GetTokenOfCurrentUser(flag, null, null, null, 0u, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
					}
					else
					{
						IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(SPSecurityContext.SecurityTokenForLegacyLoginContext(m_OriginalUri));
						m_UserName = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)claimsIdentityFromSecurityToken);
						string bstrUserKey = null;
						string[] rolesForUser = SPClaimsAuthRoleProvider.GetRolesForUser(claimsIdentityFromSecurityToken);
						string rolesString = SPSecurity.GetRolesString("c", rolesForUser);
						uint ulRoleCount = (uint)rolesForUser.Length;
						if (SPSecurity.UseMembershipUserKey)
						{
							bstrUserKey = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(m_UserName);
						}
						flag = false;
						if (request == null)
						{
							using (SPRequestAny sPRequestAny2 = SPFarm.RequestAny)
							{
								m_UserToken = sPRequestAny2.Request.GetTokenOfCurrentUser(flag, m_UserName, bstrUserKey, rolesString, ulRoleCount, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
								return;
							}
						}
						m_UserToken = request.GetTokenOfCurrentUser(flag, m_UserName, bstrUserKey, rolesString, ulRoleCount, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
					}
					return;
				}
			}
			catch
			{
				throw;
			}
		}
		if ((val = (IClaimsIdentity)((currentUserIdentity is IClaimsIdentity) ? currentUserIdentity : null)) != null && !WebApplication.UseClaimsAuthentication && val.Claims.Exists((Predicate<Claim>)((Claim c) => SPClaimTypes.Equals(c.ClaimType, SPClaimTypes.PrimarySid))))
		{
			m_UserToken = new SPUserToken((IIdentity)val, m_OriginalUri).BinaryToken;
			m_UserToken = SPUserToken.AttachAppPrincipalToken(m_UserToken, currentAppPrincipalToken, currentAppPrincipalTokenSuppressed);
			return;
		}
		if (sPGuestUserContext != null)
		{
			CopyUserToken(sPGuestUserContext.UserToken);
			return;
		}
		string bstrUserKey2 = null;
		uint roleCount = 0u;
		string bstrRoles = null;
		if (!flag)
		{
			m_UserName = Microsoft.SharePoint.Utilities.SPUtility.FormatAccountName(currentUserIdentity.Name).ToLowerInvariant();
			bstrRoles = SPSecurity.GetRolesForUser(out roleCount);
			if (SPSecurity.UseMembershipUserKey)
			{
				bstrUserKey2 = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromIdentity(currentUserIdentity);
			}
		}
		if (request == null)
		{
			using (SPRequestAny sPRequestAny3 = SPFarm.RequestAny)
			{
				m_UserToken = sPRequestAny3.Request.GetTokenOfCurrentUser(flag, m_UserName, bstrUserKey2, bstrRoles, roleCount, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
				return;
			}
		}
		m_UserToken = request.GetTokenOfCurrentUser(flag, m_UserName, bstrUserKey2, bstrRoles, roleCount, bstrAppPrincipal, bIsHostHeaderAppPrincipal, bstrAppPerms);
	}

	internal void PreinitializeServer(SPRequest request)
	{
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(6895835u, ULSCat.msoulscat_WSS_Topology, request != null, "request must not be null");
		ULS.SendTraceTag(6895836u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server");
		SPContentDatabase contentDatabase = ContentDatabase;
		ULS.ShipAssertTag(6895837u, ULSCat.msoulscat_WSS_Topology, contentDatabase != null, "db must not be null");
		ULS.SendTraceTag(6895838u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; validating backwards compatibility");
		contentDatabase.ValidateBackwardsCompatibility();
		Version schemaVersion = contentDatabase.SchemaVersion;
		ULS.ShipAssertTag(6895839u, ULSCat.msoulscat_WSS_Topology, schemaVersion != null, "schemaVersion must not be null");
		int iDatabaseVersionMajor = ((!(schemaVersion == null)) ? schemaVersion.Major : 0);
		int iDatabaseVersionMinor = ((!(schemaVersion == null)) ? schemaVersion.Minor : 0);
		int iDatabaseVersionBuild = ((!(schemaVersion == null)) ? schemaVersion.Build : 0);
		int iDatabaseVersionRevision = ((!(schemaVersion == null)) ? schemaVersion.Revision : 0);
		Version storedProceduresSchemaVersion = contentDatabase.StoredProceduresSchemaVersion;
		ULS.ShipAssertTag(6895840u, ULSCat.msoulscat_WSS_Topology, storedProceduresSchemaVersion != null, "sprocsSchemaVersion must not be null");
		int iSprocsVersionMajor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Major : 0);
		int iSprocsVersionMinor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Minor : 0);
		int iSprocsVersionBuild = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Build : 0);
		int iSprocsVersionRevision = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Revision : 0);
		string bstrAppDomain = string.Empty;
		ULS.SendTraceTag(6895841u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; finding app domain info");
		AppManagementService local = AppManagementService.Local;
		if (null != local && !string.IsNullOrEmpty(local.AppDomain))
		{
			bstrAppDomain = local.AppDomain;
		}
		if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && WebApplication.AppDomains != null)
		{
			bstrAppDomain = WebApplication.AppDomains.GetAppDomain(Zone);
		}
		string appWebDomainId = null;
		Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(m_OriginalUri, ref appWebDomainId);
		ULS.SendTraceTag(6895842u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; calling request.PreInitServer");
		request.PreInitServer(DefaultPageUrl, SPResourcePath.ToStorePath(DefaultPageUrlPath), SPResourcePath.ToStorePath(m_strServerRelativeUrl), (int)m_Zone, m_ApplicationId, m_gSiteId, contentDatabase.Id, (SiteSubscription != null) ? SiteSubscription.Id.Id : Guid.Empty, contentDatabase.Server, contentDatabase.Name, contentDatabase.Username, contentDatabase.Password, HostHeaderIsSiteName, AppHostHeaderRedirectDomain, AppWebRequest, bstrAppDomain, appWebDomainId, AppSiteDomainPrefix, iDatabaseVersionMajor, iDatabaseVersionMinor, iDatabaseVersionBuild, iDatabaseVersionRevision, iSprocsVersionMajor, iSprocsVersionMinor, iSprocsVersionBuild, iSprocsVersionRevision, m_ReadOnlyIntent);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Guid Copy(string newSiteUrl, bool hostHeaderAsSiteName, SPContentDatabase targetDb, bool preserveSiteId)
	{
		SPSiteCopyParameters sPSiteCopyParameters = new SPSiteCopyParameters();
		sPSiteCopyParameters.NewSiteUrl = newSiteUrl;
		sPSiteCopyParameters.HostHeaderAsSiteName = hostHeaderAsSiteName;
		sPSiteCopyParameters.TargetDb = targetDb;
		if (preserveSiteId)
		{
			sPSiteCopyParameters.NewSiteId = ID;
			sPSiteCopyParameters.PreserveValidationKey = true;
		}
		return Copy(sPSiteCopyParameters);
	}

	internal Guid Copy(string newSiteUrl, bool hostHeaderAsSiteName, SPContentDatabase targetDb, SPDatabaseSnapshot snapShot)
	{
		SPSiteCopyParameters sPSiteCopyParameters = new SPSiteCopyParameters();
		sPSiteCopyParameters.NewSiteUrl = newSiteUrl;
		sPSiteCopyParameters.HostHeaderAsSiteName = hostHeaderAsSiteName;
		sPSiteCopyParameters.TargetDb = targetDb;
		sPSiteCopyParameters.Snapshot = snapShot;
		return Copy(sPSiteCopyParameters);
	}

	internal Guid Copy(SPSiteCopyParameters param)
	{
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("SPSite Copy", TraceSeverity.Medium, new SPExecutionTimeCounter(), new SPSqlQueryCounter());
		if (RootWeb.CurrentUser == null)
		{
			if (!AdministratorOperationMode)
			{
				throw new UnauthorizedAccessException();
			}
		}
		else if (!RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		string siteUrl = param.NewSiteUrl;
		SPSiteCollection.ValidateSiteUrlEx(WebApplication, m_Zone, ref siteUrl, param.HostHeaderAsSiteName, out var fullUri, out var strFullUrl);
		if (!param.CopyingFromSiteMaster)
		{
			bool flag = true;
			try
			{
				using (new SPSite(strFullUrl))
				{
				}
			}
			catch (FileNotFoundException)
			{
				flag = false;
			}
			if (flag)
			{
				throw new InvalidOperationException("Site already exists.");
			}
		}
		if (param.TargetDb == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1622738u, ULSCat.msoulscat_WSS_Topology, "targetDb", typeof(ArgumentNullException));
		}
		SPDatabaseSnapshot sPDatabaseSnapshot = param.Snapshot;
		bool flag2 = false;
		try
		{
			SPContentDatabase dbFrom = ContentDatabase;
			if (sPDatabaseSnapshot == null && !param.IgnoreSnapshot && ContentDatabase.Snapshots.IsSnapshotSupported)
			{
				sPDatabaseSnapshot = ContentDatabase.Snapshots.CreateSnapshot();
				flag2 = true;
			}
			if (sPDatabaseSnapshot != null)
			{
				dbFrom = SPContentDatabase.CreateUnattachedContentDatabase(sPDatabaseSnapshot.ConnectionString);
			}
			SPSiteCollectionCopier sPSiteCollectionCopier = new SPSiteCollectionCopier(dbFrom, param.TargetDb, this, param.CopyingFromSiteMaster);
			param.NewSiteId = sPSiteCollectionCopier.Copy(fullUri, param, sPDatabaseSnapshot == null);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5293899u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not copy SPSite {0}. {1}", fullUri, ex2);
			throw;
		}
		finally
		{
			if (sPDatabaseSnapshot != null && flag2)
			{
				try
				{
					sPDatabaseSnapshot.Delete();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(5293900u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not delete SQL snapshot {0} due to SPSite copy exception. {1}", sPDatabaseSnapshot.Name, ex3);
				}
			}
		}
		try
		{
			SPSiteCreationMonitor monitorRecursive = sPMonitoredScope.GetMonitorRecursive<SPSiteCreationMonitor>();
			if (monitorRecursive != null)
			{
				SPExecutionTimeCounter monitor = sPMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
				SPSqlQueryCounter monitor2 = sPMonitoredScope.GetMonitor<SPSqlQueryCounter>();
				monitorRecursive.SiteCopyTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1));
				monitorRecursive.SiteCopySqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1));
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(17184969u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception thrown while logging site copy usage: {0}", ex4.ToString());
		}
		if (!param.PreserveValidationKey)
		{
			try
			{
				using SPSite sPSite = new SPSite(param.NewSiteId.Value);
				sPSite.UpdateValidationKey();
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(24162576u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "UpdateValidationKey() failed on SPSite {0}. {1}", param.NewSiteId.Value.ToString(), ex5);
			}
		}
		return param.NewSiteId.Value;
	}

	internal void Backup(string filename, bool overwrite, bool isADMode, bool isReadOnlyMode, bool hadWriteLock, bool bypassExtensionsVersionCheck = false)
	{
		Backup(filename, overwrite, isADMode, isReadOnlyMode, hadWriteLock, keepABSId: false, bypassExtensionsVersionCheck);
	}

	internal void Backup(string filename, bool overwrite, bool isADMode, bool isReadOnlyMode, bool hadWriteLock, bool keepABSId, bool bypassExtensionsVersionCheck = false)
	{
		using (new GrantSiteAdminInScope(this))
		{
			byte b = 0;
			if (isADMode)
			{
				b |= 1;
			}
			if (isReadOnlyMode)
			{
				b |= 4;
				if (hadWriteLock)
				{
					b |= 2;
				}
			}
			if (keepABSId)
			{
				b |= 8;
			}
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(filename, (!overwrite) ? FileMode.CreateNew : FileMode.Create)))
			{
				binaryWriter.Write(ID.ToByteArray());
				binaryWriter.Write(RootWeb.ID.ToByteArray());
				binaryWriter.Write(ContentDatabase.SchemaVersion.ToString());
				binaryWriter.Write(ServerRelativeUrl);
				binaryWriter.Write(b);
				IEnumerable<SqlSchema> schemasIncludingExtensions = ContentDatabase.GetSchemasIncludingExtensions();
				SqlSchema sqlSchema = schemasIncludingExtensions.Single((SqlSchema schema) => schema is SPSqlSchema);
				SPSqlPartitionManager sPSqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
				sPSqlPartitionManager.AddFilterPredicate(sqlSchema.Tables["DocStreams"], "0=1");
				sPSqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("RbsCollectionId"), "0");
				sPSqlPartitionManager.Serialize(ContentDatabase, PartitionKey, binaryWriter, bypassExtensionsVersionCheck);
				SPSiteStreamBackup.Backup(ContentDatabase, ID, keepABSId, binaryWriter);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("FileName", filename);
			dictionary.Add("Overwrite", Convert.ToString(overwrite));
			dictionary.Add("IsADMode", Convert.ToString(isADMode));
			dictionary.Add("IsReadOnlyMode", Convert.ToString(isReadOnlyMode));
			dictionary.Add("HadWriteLock", Convert.ToString(hadWriteLock));
			dictionary.Add("KeepABSId", Convert.ToString(keepABSId));
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.BackupRestore.Backup", Url, details);
		}
	}

	internal void RestoreOLD(string filename, bool isADMode, out bool readOnlyMode, out bool hadWriteLock)
	{
		using (new SPMonitoredScope("SPSite RestoreOLD", TraceSeverity.Medium))
		{
			readOnlyMode = (hadWriteLock = false);
			TransactionalSqlSession transactionalSqlSession = null;
			VerifyAttachState();
			bool administratorOperationMode = AdministratorOperationMode;
			AdministratorOperationMode = true;
			try
			{
				using (FileStream stream = File.OpenRead(filename))
				{
					using SeekableBinaryReader seekableBinaryReader = new SeekableBinaryReader(stream, Encoding.UTF8);
					Guid guid = new Guid(seekableBinaryReader.ReadBytes(16));
					new Guid(seekableBinaryReader.ReadBytes(16));
					Version version = Version.Parse(seekableBinaryReader.ReadString());
					string text = seekableBinaryReader.ReadString();
					BackupPropertyFlags backupPropertyFlags = (BackupPropertyFlags)seekableBinaryReader.ReadByte();
					hadWriteLock = 0 != (backupPropertyFlags & BackupPropertyFlags.WriteLock);
					readOnlyMode = 0 != (backupPropertyFlags & BackupPropertyFlags.ReadOnlyMode);
					if (ContentDatabase.Farm.ServerDebugFlags.Contains(11))
					{
						if (version != ContentDatabase.SchemaVersion)
						{
							throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match current schema version {1}", new object[2] { version, ContentDatabase.SchemaVersion }), -2130242200);
						}
					}
					else if (!ContentDatabase.IsValidSchemaForRestore(version))
					{
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match the current restore schema version range for database version {1}", new object[2] { version, ContentDatabase.SchemaVersion }), -2130242200);
					}
					if (isADMode && (backupPropertyFlags & BackupPropertyFlags.ADMode) == 0)
					{
						throw new SPException("Cannot restore backup without AD mode to current server with AD mode.", -2130239107);
					}
					IEnumerable<SqlSchema> schemasIncludingExtensions = ContentDatabase.GetSchemasIncludingExtensions();
					SPSqlPartitionManager sPSqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
					sPSqlPartitionManager.SetupPartitionReplacementRule(ID, SqlPartitionType.SiteId);
					sPSqlPartitionManager.ReplaceSourceColumnValue(ContentDatabase.Schema.UniqueSchemaName, "EventReceivers", "HostId", string.Format(CultureInfo.InvariantCulture, "CASE WHEN CAST({0} AS UNIQUEIDENTIFIER) = '{1}' THEN '{2}' ELSE CAST({3} AS UNIQUEIDENTIFIER) END", "{0}", guid, ID, "{0}"), isFormatted: true);
					transactionalSqlSession = ContentDatabase.CreateTransactionalSession();
					sPSqlPartitionManager.Deserialize(transactionalSqlSession, ContentDatabase, seekableBinaryReader);
					SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(transactionalSqlSession, ID);
					transactionalSqlSession.Commit();
					SPSiteStreamBackup.Restore(ContentDatabase, ID, guid, seekableBinaryReader);
					LogChange(SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site);
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RenameSite(ID, Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(text), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(ServerRelativeUrl), Url, HostHeaderIsSiteName);
					SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot rename old site {0} on restore", new object[1] { text }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
					}
				}
				new SPEmailMap().RefreshEmailEnabledListsForSite(this);
				EnsureUrlsAfterSiteCollectionRestore(bEnsureSiteUrls: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4023750u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not deserialize site from {0}. {1}", new object[2] { filename, ex }));
				transactionalSqlSession?.Rollback();
				try
				{
					Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(3700821u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not delete site after restore failed. {0}", new object[1] { ex2 }));
				}
				throw;
			}
			finally
			{
				AdministratorOperationMode = administratorOperationMode;
				transactionalSqlSession?.Dispose();
			}
			if (m_bitField == BitField.Invalid)
			{
				m_bitField = (BitField)Request.GetSiteFlags(DefaultPageUrl);
			}
			if ((m_bitField & BitField.tenantAdministrationSite) != 0 && SiteSubscription != null)
			{
				SPTenantAdmin.SetTenantAdministrationSiteId(SiteSubscription, SiteId);
			}
		}
	}

	internal static void RestoreAsDeleted(string filename, SPContentDatabase database, Guid newSiteId, string newServerRelativeUrl, string newFullUrl, bool newHostHeaderIsSiteName, bool isADMode, out bool readOnlyMode, out bool hadWriteLock, bool bypassExtensionsVersionCheck = false, bool useBulkCopy = false)
	{
		ULS.SendTraceTag(23369571u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering [SPSite.RestoreAsDeleted]. SiteId {0}, Url: {1}", newSiteId, newFullUrl);
		if (SPKillSwitch.IsActivated(SpSiteRestoreUseBulkCopyEnabledKillSwitch, "11/10/2017", "SpSiteRestoreUseBulkCopyEnabledKillSwitch"))
		{
			useBulkCopy = false;
		}
		readOnlyMode = (hadWriteLock = false);
		try
		{
			using FileStream stream = File.OpenRead(filename);
			using SeekableBinaryReader seekableBinaryReader = new SeekableBinaryReader(stream, Encoding.UTF8);
			Guid guid = new Guid(seekableBinaryReader.ReadBytes(16));
			new Guid(seekableBinaryReader.ReadBytes(16));
			Version version = Version.Parse(seekableBinaryReader.ReadString());
			string text = seekableBinaryReader.ReadString();
			BackupPropertyFlags backupPropertyFlags = (BackupPropertyFlags)seekableBinaryReader.ReadByte();
			hadWriteLock = 0 != (backupPropertyFlags & BackupPropertyFlags.WriteLock);
			readOnlyMode = 0 != (backupPropertyFlags & BackupPropertyFlags.ReadOnlyMode);
			bool flag = 0 != (backupPropertyFlags & BackupPropertyFlags.KeepABSId);
			if (flag && newSiteId != guid)
			{
				throw new SPException("When the backup file is taken, it use the UseABSDocStreamInfo flag, that only support restore with PreserveSiteID.", -2130242200);
			}
			if (useBulkCopy && !flag)
			{
				throw new SPException("When use BulkCopy mode, only support restore with UseABSDocStreamInfo & PreserveSiteID.");
			}
			if (database.Farm.ServerDebugFlags.Contains(11))
			{
				ULS.SendTraceTag(23369600u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Server Debug Flag [StrictSiteRestoreVersionCheck] is true in farm {0}.", database.Farm.Id);
				if (version != database.SchemaVersion)
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match current schema version {1}", new object[2] { version, database.SchemaVersion }), -2130242200);
				}
			}
			else if (!database.IsValidSchemaForRestore(version))
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match the current restore schema version range for database version {1}", new object[2] { version, database.SchemaVersion }), -2130242200);
			}
			if (isADMode && (backupPropertyFlags & BackupPropertyFlags.ADMode) == 0)
			{
				throw new SPException("Cannot restore backup without AD mode to current server with AD mode.", -2130239107);
			}
			IEnumerable<SqlSchema> schemasIncludingExtensions = database.GetSchemasIncludingExtensions();
			SPSqlPartitionManager sPSqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
			if (!useBulkCopy)
			{
				sPSqlPartitionManager.SetupPartitionReplacementRule(newSiteId, SqlPartitionType.SiteId);
			}
			sPSqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "Deleted", "1", isFormatted: false);
			if (!useBulkCopy)
			{
				sPSqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "DateRowAdded", "GETUTCDATE()", isFormatted: false);
				sPSqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "EventReceivers", "HostId", string.Format(CultureInfo.InvariantCulture, "CASE WHEN CAST({0} AS UNIQUEIDENTIFIER) = '{1}' THEN '{2}' ELSE CAST({3} AS UNIQUEIDENTIFIER) END", "{0}", guid, newSiteId, "{0}"), isFormatted: true);
			}
			else
			{
				sPSqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "DateRowAdded", DateTime.UtcNow.ToString(), isFormatted: false);
			}
			sPSqlPartitionManager.Deserialize(database.SqlSession, database, seekableBinaryReader, bypassExtensionsVersionCheck, useBulkCopy);
			SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(database.SqlSession, newSiteId);
			SPSiteStreamBackup.Restore(database, newSiteId, guid, seekableBinaryReader, database.SqlSession, useBulkCopy);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RenameSite(newSiteId, Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(text), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(newServerRelativeUrl), newFullUrl, newHostHeaderIsSiteName);
			database.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot rename old site {0} to {1} on restore", new object[2] { text, newServerRelativeUrl }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5293901u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not deserialize site from {0}. {1}", new object[2] { filename, ex }));
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} Url={1}", new object[2]
		{
			GetType().Name,
			Url
		});
	}

	public void Close()
	{
		SPEventManager.WaitForPostEvents();
		if (m_openedWebs != null)
		{
			SPWeakObjectHandleList<SPWeb> sPWeakObjectHandleList = new SPWeakObjectHandleList<SPWeb>(m_openedWebs);
			foreach (SPWeb item in sPWeakObjectHandleList)
			{
				item.Close();
			}
			sPWeakObjectHandleList.Dispose();
			m_openedWebs.Dispose();
		}
		ResetRootWebOnDispose();
		SPRequestContext.UnregisterSite(this);
		InvalidateSite();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Close();
	}

	private void InvalidateSite()
	{
		if (m_Request != null)
		{
			m_Request.Dispose();
			m_Request = null;
		}
	}

	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Invalidate()
	{
		UpgradeManager.Invalidate(this);
		m_bInited = false;
		m_bLifeCyclePropertiesInited = false;
		m_bDWInited = false;
		m_strComplianceAttribute = null;
		m_SchemaVersion = null;
		m_UpgradeVersionsCache = null;
		m_CanUpgrade = null;
		m_NeedsUpgrade = null;
		m_bIsSiteKeyEnabled = null;
		ClearFeatures();
		Close();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static bool InvalidateCacheEntry(Uri uri, Guid siteId)
	{
		return SPSiteCache.InvalidateCacheEntry(uri, siteId);
	}

	internal static string GetHostHeaderLookupKey(Uri uri, SPFarm farm)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		StringBuilder stringBuilder = new StringBuilder(uri.Host);
		if (!uri.IsDefaultPort)
		{
			stringBuilder.AppendFormat(NumberFormatInfo.InvariantInfo, ":{0}", new object[1] { uri.Port });
		}
		SPWebService value = farm.Services.GetValue<SPWebService>();
		if (value == null)
		{
			throw new InvalidOperationException("Default web service is null");
		}
		string text = value.HostHeaderPrefixes.FindSiteRoot(SPHttpUtility.UrlPathDecode(uri.AbsolutePath, allowHashParameter: false));
		if (!string.IsNullOrEmpty(text) && string.Compare(text, "/", StringComparison.OrdinalIgnoreCase) != 0)
		{
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	private static Uri GetHostHeaderUrlFromLookupKey(string scheme, string hostHeaderLookupKey)
	{
		return new Uri(scheme + "://" + hostHeaderLookupKey);
	}

	private static string GetHostHeaderRelativeUrlFromLookupKey(string hostHeaderLookupKey)
	{
		Uri hostHeaderUrlFromLookupKey = GetHostHeaderUrlFromLookupKey(Uri.UriSchemeHttp, hostHeaderLookupKey);
		return SPHttpUtility.UrlPathDecode(hostHeaderUrlFromLookupKey.AbsolutePath, allowHashParameter: false);
	}

	private bool MigrateUser(string oldLogin, byte[] oldSid, string newLogin, byte[] newSid, bool throwException, out bool retry)
	{
		VerifyAttachState();
		bool flag = false;
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		retry = false;
		SPDomainGroupCacheThrottle.LogIfMigrationThrottleQuotaExceeded();
		try
		{
			flag = Request.MigrateUserAccount(RootWeb.Url, oldLogin, ref oldSid, newLogin, ref newSid);
		}
		catch (SPException ex)
		{
			if (ex.InnerException is COMException { ErrorCode: -2147023893 })
			{
				retry = true;
			}
			if (throwException)
			{
				throw;
			}
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
		if (flag)
		{
			SPDomainGroupCacheThrottle.ChargeMigrationQuota();
		}
		return flag;
	}

	internal bool MigrateUser(string oldLogin, byte[] oldSid, string newLogin, byte[] newSid)
	{
		bool flag = false;
		bool retry = false;
		flag = MigrateUser(oldLogin, oldSid, newLogin, newSid, throwException: false, out retry);
		if (!flag && retry)
		{
			ULS.SendTraceTag(2491344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrying the migration of '{0}' to '{1}'.", oldLogin, newLogin);
			flag = MigrateUser(oldLogin, oldSid, newLogin, newSid, throwException: true, out retry);
		}
		return flag;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	internal static bool Exists(string url)
	{
		Uri uri = new Uri(url);
		return Exists(uri);
	}

	public static bool Exists(Uri uri)
	{
		return Exists(uri, checkContentDb: false);
	}

	public static bool Exists(Uri uri, bool checkContentDb)
	{
		return Exists(uri, checkContentDb, exactMatch: true);
	}

	internal static bool Exists(Uri uri, bool checkContentDb, bool exactMatch)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(uri.OriginalString);
			if (checkContentDb)
			{
				_ = sPSite.Flags;
			}
		}
		catch (FileNotFoundException)
		{
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
		}
		catch (DirectoryNotFoundException)
		{
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
		}
		catch (SPException ex3)
		{
			if (sPSite != null)
			{
				sPSite.Dispose();
				sPSite = null;
			}
			if (ex3.ErrorCode == -2130575247)
			{
				return true;
			}
			throw;
		}
		if (sPSite == null)
		{
			return false;
		}
		string serverRelativeUrl = sPSite.ServerRelativeUrl;
		sPSite.Close();
		if (exactMatch)
		{
			string text = uri.LocalPath;
			if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase) && text.Length != 1)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, serverRelativeUrl);
		}
		return true;
	}

	internal void SetOwner(SPUser value, bool isAdminChangeOnly = false)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		SPUserUpdateFlags updateFlags = (isAdminChangeOnly ? SPUserUpdateFlags.IgnoreRegionalSetting : SPUserUpdateFlags.None);
		InitSite();
		SPUser sPUser = null;
		try
		{
			sPUser = Owner;
		}
		catch (SPException)
		{
		}
		if (value == null || value.ParentWeb == null || value.ParentWeb.Site == null || value.ParentWeb.Site.ID != ID)
		{
			throw new ArgumentException(SPResource.GetString("UserNotInSite", Url));
		}
		if (sPUser == null || sPUser.ID != value.ID)
		{
			value.IsSiteAdmin = true;
			value.Update(updateFlags);
			m_OwnerID = value.ID;
			SaveProps();
			if (sPUser != null && sPUser.ID != m_nSecondaryContactID)
			{
				sPUser.IsSiteAdmin = false;
				sPUser.Update(updateFlags);
			}
		}
	}

	internal SPUser GetOwner(bool bNoAdminCheck)
	{
		InitSite();
		if (RootWeb.CurrentUser == null)
		{
			if (!AdministratorOperationMode)
			{
				throw new UnauthorizedAccessException();
			}
		}
		else
		{
			if (RootWeb.WebTemplateId == 21 || RootWeb.WebTemplateId == 64)
			{
				bNoAdminCheck = true;
				ULS.SendTraceTag(24150672u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get Site.Owner for ODB/GroupWeb doesn't require additional permission.");
			}
			else
			{
				ULS.SendTraceTag(24150673u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get Site.Owner for other site templates needs siteAudit check.");
			}
			if (!bNoAdminCheck && !RootWeb.CurrentUser.IsSiteAuditor && !RootWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				throw new UnauthorizedAccessException();
			}
		}
		return RootWeb.SiteUsers.GetByID(m_OwnerID);
	}

	internal void SetSecondaryContact(SPUser value, bool isAdminChangeOnly = false)
	{
		SPUserUpdateFlags updateFlags = (isAdminChangeOnly ? SPUserUpdateFlags.IgnoreRegionalSetting : SPUserUpdateFlags.None);
		InitSite();
		SPUser sPUser = null;
		try
		{
			sPUser = SecondaryContact;
		}
		catch (SPException)
		{
		}
		if (sPUser != null && value != null && sPUser.ID == value.ID)
		{
			return;
		}
		if (value == null)
		{
			m_nSecondaryContactID = 0;
		}
		else
		{
			if (value.ParentWeb == null || value.ParentWeb.Site == null || value.ParentWeb.Site.ID != ID)
			{
				throw new ArgumentException(SPResource.GetString("UserNotInSite", Url));
			}
			value.IsSiteAdmin = true;
			value.Update(updateFlags);
			m_nSecondaryContactID = value.ID;
		}
		SaveProps();
		if (sPUser != null && sPUser.ID != m_OwnerID)
		{
			sPUser.IsSiteAdmin = false;
			sPUser.Update(updateFlags);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void BypassUseRemoteApis()
	{
		Request.BypassUseRemoteApis(bBypassUseRemoteApis: true);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal void RestUpdate()
	{
	}

	public bool IsScriptSafe(string uri)
	{
		return IsScriptSafeImpl(uri, forceUseCustomizedExternalDomain: false, getSPWebForScriptSafeCheck());
	}

	public bool IsScriptSafeUsingCustomizedDomain(string uri)
	{
		return IsScriptSafeImpl(uri, forceUseCustomizedExternalDomain: true, getSPWebForScriptSafeCheck());
	}

	private SPWeb getSPWebForScriptSafeCheck()
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return RootWeb;
		}
		return SPContext.Current.Web;
	}

	private bool IsScriptSafeImpl(string uri, bool forceUseCustomizedExternalDomain, SPWeb checkACPWeb)
	{
		if (string.IsNullOrEmpty(uri))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl"), "uri");
		}
		if (!Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out var result))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl"), "uri");
		}
		Uri uri2 = new Uri(Url);
		if (!result.IsAbsoluteUri && !Uri.TryCreate(uri2, result, out result))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl"), "uri");
		}
		string host = result.Host;
		string host2 = uri2.Host;
		bool flag = host2.Equals(host) || HostName.Equals(host);
		if (!flag && !HostHeaderIsSiteName)
		{
			SPAlternateUrlCollection alternateUrls = WebApplication.AlternateUrls;
			for (int i = 0; i < alternateUrls.Count; i++)
			{
				if (alternateUrls[i].Uri.Host.Equals(host))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return true;
		}
		if (flag)
		{
			uri = SPScriptSafePagesCollection.NormalizeAbsoluteUri(result);
			int num = 1;
			int num2 = 4;
			int num3 = 5;
			if (num > 1)
			{
				num2 = 0;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "[1-{0}][{1}-{2}]", new object[3] { num, num2, num3 });
			foreach (string scriptSafePage in ScriptSafePages)
			{
				Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, "/_layouts/({0}/)?{1}$", new object[2]
				{
					text,
					Regex.Escape(scriptSafePage)
				}), RegexOptions.IgnoreCase);
				if (regex.IsMatch(uri))
				{
					return true;
				}
			}
			ULS.SendTraceTag(7995846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Video portal embed experiment is active, checking uri {0} against allowedInternalPages", uri);
			foreach (string allowedInternalPage in allowedInternalPages)
			{
				Regex regex2 = new Regex(string.Format(CultureInfo.InvariantCulture, "/_layouts/({0}/)?{1}$", new object[2]
				{
					text,
					Regex.Escape(allowedInternalPage)
				}), RegexOptions.IgnoreCase);
				if (regex2.IsMatch(uri))
				{
					return true;
				}
			}
			return false;
		}
		SPScriptSafeDomainsCollection sPScriptSafeDomainsCollection;
		if (forceUseCustomizedExternalDomain)
		{
			switch (AllowExternalEmbedding)
			{
			case ScriptSafeExternalEmbedding.None:
				return false;
			case ScriptSafeExternalEmbedding.All:
				return true;
			case ScriptSafeExternalEmbedding.AllowedDomains:
				sPScriptSafeDomainsCollection = CustomScriptSafeDomains;
				break;
			default:
				ULS.SendTraceTag(37786320u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AllowExternalEmbedding value out of range. AllowExternalEmbedding={0}", AllowExternalEmbedding);
				sPScriptSafeDomainsCollection = CustomScriptSafeDomains;
				break;
			}
		}
		else
		{
			if (checkACPWeb == null)
			{
				ULS.SendTraceTag(37786321u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Argument error: It should pass checkACPWeb object as argument when calling IsScriptSafeImpl");
				if (SPContext.Current.Web == null)
				{
					return false;
				}
				checkACPWeb = SPContext.Current.Web;
			}
			switch (AllowExternalEmbedding)
			{
			case ScriptSafeExternalEmbedding.None:
				return false;
			case ScriptSafeExternalEmbedding.All:
				if (checkACPWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					return true;
				}
				sPScriptSafeDomainsCollection = ScriptSafeDomains;
				break;
			case ScriptSafeExternalEmbedding.AllowedDomains:
				sPScriptSafeDomainsCollection = ScriptSafeDomains;
				break;
			default:
				ULS.SendTraceTag(37786322u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AllowExternalEmbedding value out of range. AllowExternalEmbedding={0}", AllowExternalEmbedding);
				sPScriptSafeDomainsCollection = ScriptSafeDomains;
				break;
			}
		}
		foreach (string item in sPScriptSafeDomainsCollection)
		{
			if (host.Equals(item, StringComparison.OrdinalIgnoreCase) || host.EndsWith("." + item, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public SPWebTemplateCollection GetWebTemplates(uint LCID)
	{
		return GetWebTemplates(LCID, 0);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPWebTemplateCollection GetWebTemplates(uint LCID, int overrideCompatLevel)
	{
		if (RootWeb.CurrentUser == null)
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		int num = CompatibilityLevel;
		if (overrideCompatLevel != 0)
		{
			num = overrideCompatLevel;
		}
		if (m_dictWebTemplates == null)
		{
			m_dictWebTemplates = new Hashtable();
		}
		string key = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { num, LCID });
		SPWebTemplateCollection sPWebTemplateCollection = (SPWebTemplateCollection)m_dictWebTemplates[key];
		if (sPWebTemplateCollection != null && sPWebTemplateCollection.IsDirty)
		{
			m_dictWebTemplates.Remove(key);
			sPWebTemplateCollection = null;
		}
		if (sPWebTemplateCollection == null)
		{
			SPWebTemplateCollection sPWebTemplateCollection2 = new SPWebTemplateCollection(this, LCID, num);
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			try
			{
				SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATEDEFINITIONS, Convert.ToUInt32(sPWebTemplateCollection2.Count));
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			m_dictWebTemplates[key] = sPWebTemplateCollection2;
		}
		return m_dictWebTemplates[key] as SPWebTemplateCollection;
	}

	internal void DirtyWebTemplateCollections()
	{
		if (m_dictWebTemplates == null)
		{
			return;
		}
		ICollection values = m_dictWebTemplates.Values;
		foreach (SPWebTemplateCollection item in values)
		{
			item.Dirty();
		}
		m_dictWebTemplates = null;
	}

	public SPWebTemplateCollection GetCustomWebTemplates(uint LCID)
	{
		SPWebTemplateCollection sPWebTemplateCollection = null;
		SPList sPList = null;
		try
		{
			sPList = GetCatalog(SPListTemplateType.WebTemplateCatalog);
		}
		catch (COMException)
		{
		}
		catch (SPException)
		{
		}
		if (sPList != null)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					sPWebTemplateCollection = new SPWebTemplateCollection(sPList.Items, sPList.ItemCount, LCID);
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		if (sPWebTemplateCollection == null)
		{
			sPWebTemplateCollection = new SPWebTemplateCollection();
		}
		SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATECUSTOMDEFINITIONS, Convert.ToUInt32(sPWebTemplateCollection.Count));
		return sPWebTemplateCollection;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPListTemplateCollection GetCustomListTemplates(SPWeb web)
	{
		SPListTemplateCollection sPListTemplateCollection = null;
		SPList catalog = GetCatalog(SPListTemplateType.ListTemplateCatalog);
		if (catalog != null)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					string[] fields = new string[9] { "TemplateID", "Language", "MajorVersion", "TemplateTitle", "FileLeafRef", "TemplateDescription", "BaseType", "FeatureID", "TemplateType" };
					sPListTemplateCollection = new SPListTemplateCollection(catalog.GetItems(fields), web);
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		if (sPListTemplateCollection == null)
		{
			sPListTemplateCollection = new SPListTemplateCollection();
		}
		return sPListTemplateCollection;
	}

	[ClientCallableMethod(Name = "GetCatalog", CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPList GetCatalog_Client(int typeCatalog)
	{
		return GetCatalog((SPListTemplateType)typeCatalog);
	}

	public SPList GetCatalog(SPListTemplateType typeCatalog)
	{
		return GetCatalog(typeCatalog, bWithEnum: false);
	}

	internal SPList GetCatalog(SPListTemplateType typeCatalog, bool bWithEnum)
	{
		SPList sPList = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		try
		{
			if (bWithEnum)
			{
				sPList = RootWeb.GetCatalog(typeCatalog);
			}
			else
			{
				SPListCollection sPListCollection = new SPListCollection(RootWeb, typeCatalog);
				sPList = sPListCollection.GetUniqueListByTemplateType(typeCatalog);
			}
			if (sPList != null && !SPUtilityInternal.IsUserAuthenticated)
			{
				sPList.CheckPermissions(SPBasePermissions.ViewListItems);
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				SPGlobal.HandleUnauthorizedAccessException(ex);
			}
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
		return sPList;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFeatureCollection GetFeaturesIfLoaded()
	{
		return m_Features;
	}

	internal void ClearFeatures()
	{
		ClearFeatureSessionCache();
		m_Features = null;
	}

	internal void ClearFeatureSessionCache()
	{
		if (m_openedWebs == null)
		{
			return;
		}
		foreach (SPWeb openedWeb in m_openedWebs)
		{
			if (openedWeb.PropertiesInited || openedWeb.PublicPropertiesInited)
			{
				openedWeb.ClearFeatureSessionCache(SPFeatureScope.Site);
			}
		}
	}

	internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
	{
		if (m_UserCustomActions == null && !HasSiteScopedUserCustomActions)
		{
			return null;
		}
		return UserCustomActions;
	}

	private SPFeatureScope GetFeatureScope(Guid featureId)
	{
		SPFeatureDefinition sPFeatureDefinition = FeatureDefinitions[featureId];
		if (null == sPFeatureDefinition)
		{
			int compatibilityLevel = CompatibilityLevel;
			sPFeatureDefinition = WebApplication.Farm.FeatureDefinitions[featureId, compatibilityLevel];
			if (null == sPFeatureDefinition)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", featureId.ToString()));
			}
		}
		SPFeatureScope scope = sPFeatureDefinition.Scope;
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
		{
			throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
		}
		return scope;
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
		IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	internal SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel)
	{
		GetFeaturesState state = new GetFeaturesState(scope, solutionId, solutionWebId, solutionLevel);
		IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
		IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
	{
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
		{
			throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
		}
		GetFeaturesState state = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	private void InitPortalServerSettings()
	{
		if (!m_bPortalSettingsInited)
		{
			Request.GetPortalServerSettings(DefaultPageUrl, bGetParentWebInfo: false, out var pbstrPortalUrl, out var pbstrPortalName);
			InitPortalServerSettings(pbstrPortalUrl, pbstrPortalName);
		}
	}

	internal void InitPortalServerSettings(string url, string name)
	{
		if (!SPKillSwitch.IsActivated(ensureValidUrlKillSwitch, "3/23/2017", "Ensure valid Url for Porta.aspx") && !string.IsNullOrEmpty(url) && !SPCopy.EnsureValidUrl(url, bNoThrow: true))
		{
			m_strPortalUrl = string.Empty;
		}
		else
		{
			m_strPortalUrl = url;
		}
		m_strPortalName = name;
		m_bPortalSettingsInited = true;
	}

	internal void UpdatePortalServerSettings(string url, string name)
	{
		Request.SetPortalServerSettings(DefaultPageUrl, url, name);
		m_bPortalSettingsInited = false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void UpdateValidationKey()
	{
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			Request.UpdateSiteHashKey(Url);
			ULS.SendTraceTag(20817622u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "UpdateValidationKey() called on SiteId: {0}", ID.ToString());
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal void SetLastContentModifiedDate(DateTime time)
	{
		m_dtLastContentChange = time;
	}

	internal void SetLastSecurityModifiedDate(DateTime time)
	{
		m_dtLastSecurityChange = time;
	}

	internal void InitSiteUpgradeProperties(int lifeCycleFlags, bool isEvalSite, Guid sourceSiteId, DateTime expirationDate, Guid evalSiteId, int schemaMajorVersion, int schemaMinorVersion, int schemaBuildVersion, int schemaRevisionVersion, DateTime reminderDate)
	{
		m_lifeCycleFlags = (LifeCycleFlagField)lifeCycleFlags;
		m_iLifeCycleFlags = lifeCycleFlags;
		m_upgradeReminderDate = reminderDate;
		InitEvalSiteProperties(isEvalSite, sourceSiteId, expirationDate, evalSiteId);
		Version version = new Version(schemaMajorVersion, schemaMinorVersion, schemaBuildVersion, schemaRevisionVersion);
		m_SchemaVersion = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(version);
		m_bLifeCyclePropertiesInited = true;
		CacheSiteCompatibilityLevel();
	}

	internal void VerifySiteSubscriptionId(Guid subscriptionIdDB, bool skipInvalidatingCache = false)
	{
		if (subscriptionIdDB != Guid.Empty && SafeSubScriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(20201736u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fixing up SafeSubScriptionId from {0} to {1} and flushing sitemap cache.", SafeSubScriptionId, subscriptionIdDB);
			m_Subscription = new SPSiteSubscription(null, subscriptionIdDB, m_ConfigurationDatabase.Farm, m_Zone);
			if (!skipInvalidatingCache)
			{
				InvalidateCacheEntry(new Uri(Url), ID);
			}
		}
	}

	public static Guid LookupSubscriptionId(string requestUrl)
	{
		return LookupSubscriptionId(requestUrl, tryRootSite: true);
	}

	public static Guid LookupSubscriptionId(string requestUrl, bool tryRootSite)
	{
		return LookupSubscriptionAndSiteIds(requestUrl, tryRootSite).Item1;
	}

	public static Tuple<Guid, Guid> LookupSubscriptionAndSiteIds(string requestUrl, bool tryRootSite)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(538981465u), ULSCat.msoulscat_WSS_SiteSubscription, "requestUrl", requestUrl);
		Uri requestUri = new Uri(requestUrl);
		try
		{
			Guid siteSubscriptionId = Guid.Empty;
			Guid siteId = Guid.Empty;
			LookupSiteInfo(SPFarm.Local, contextSite: false, swapSchemeForPathBasedSites: false, ref requestUri, out bool _, out Guid _, out Guid _, out siteId, out siteSubscriptionId, out SPUrlZone _, out string _, out bool _, out bool _, out string _, out string _, out string _, out string _, out Uri _);
			return Tuple.Create(siteSubscriptionId, siteId);
		}
		catch (FileNotFoundException)
		{
			if (tryRootSite)
			{
				UriBuilder uriBuilder = new UriBuilder(requestUri.Scheme, requestUri.Host);
				return LookupSubscriptionAndSiteIds(uriBuilder.ToString(), tryRootSite: false);
			}
			ULS.SendTraceTag(538981466u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "LookupSubscriptionId LookupSiteInfo failed. Uri: '{0}'", requestUri);
			throw;
		}
	}

	internal void InitSchemaVersion(Version schemaVersion)
	{
		m_SchemaVersion = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(schemaVersion);
		CacheSiteCompatibilityLevel();
	}

	private void CacheSiteCompatibilityLevel()
	{
		int compatibilityLevel = CompatibilityLevel;
		object obj = Cache["compatibilityLevel"];
		if (obj == null || (int)obj != compatibilityLevel)
		{
			SPSiteCollectionPropertyCache cache = Cache;
			ULS.ShipAssertTag(6895843u, ULSCat.msoulscat_WSS_Topology, cache != null, "cache must not be null");
			cache["compatibilityLevel"] = compatibilityLevel;
		}
	}

	private void CheckPermssionForUpdatingUpgradeFlags(bool upgradeCheck = true, bool allowTenantAdmin = false)
	{
		VerifyAttachState();
		if (upgradeCheck)
		{
			if (CompatibilityLevel >= 15)
			{
				throw new InvalidOperationException();
			}
			if (SiteSubscription != null && ParentCompatibilityRange.IsValid(15) && CurrentUserIsTenantAdmin())
			{
				return;
			}
		}
		if (allowTenantAdmin)
		{
			EnsureFarmOrTenantAdmin();
		}
		else
		{
			EnsureFarmAdmin();
		}
	}

	private void SaveLifeCycleProperties(LifeCycleFlagField lifeCycleFlags, LifeCycleFlagField mask)
	{
		SaveLifeCycleProperties(lifeCycleFlags, mask, null);
	}

	private void SaveLifeCycleProperties(LifeCycleFlagField lifeCycleFlags, LifeCycleFlagField mask, DateTime? nextUpgradeReminderDate)
	{
		SaveLifeCyclePropertiesCore((int)lifeCycleFlags, mask, nextUpgradeReminderDate);
	}

	private void SaveLifeCyclePropertiesCore(int lifeCycle, LifeCycleFlagField mask, DateTime? nextUpgradeReminderDate)
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSiteLifeCycleProperties(ID, lifeCycle, (int)mask, nextUpgradeReminderDate.HasValue, nextUpgradeReminderDate))
		{
			SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new SPException("Cannot set site lifecycle flags", sPSqlCommand.ReturnValue);
			}
		}
		if ((mask & LifeCycleFlagField.MoveStateMask) != 0 && RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
		{
			try
			{
				SPList sPList = RootWeb.DefaultDocumentLibrary();
				sPList.NotifyWnsSubscribers((WnsReasonCode)29);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20517855u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception while sending notifications: {0}", ex);
			}
		}
	}

	private void SaveLifeCyclePropertiesWithPermissionCheck(LifeCycleFlagField lifeCycleFlags, LifeCycleFlagField mask)
	{
		SaveLifeCyclePropertiesWithPermissionCheck(lifeCycleFlags, mask, upgradeCheck: true);
	}

	private void SaveLifeCyclePropertiesWithPermissionCheck(LifeCycleFlagField lifeCycleFlags, LifeCycleFlagField mask, bool upgradeCheck, bool allowTenantAdmin = false)
	{
		CheckPermssionForUpdatingUpgradeFlags(upgradeCheck, allowTenantAdmin);
		if (!m_bLifeCyclePropertiesInited)
		{
			InitSite();
		}
		SaveLifeCycleProperties(lifeCycleFlags, mask);
		m_bLifeCyclePropertiesInited = false;
		m_bInited = false;
	}

	private void SiteAdminPermissionCheck()
	{
		if (MaintenanceMode || DatabaseReadOnly || !UserIsSiteAdminInSystem || (ReadOnlyMode && !AdministratorOperationMode))
		{
			throw new UnauthorizedAccessException();
		}
	}

	internal bool CurrentUserIsTenantAdmin()
	{
		if (SPContext.Current != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id == SiteSubscription.Id)
		{
			return true;
		}
		return false;
	}

	internal void ClearUpgradingFlag()
	{
		if (Upgrading)
		{
			SaveLifeCyclePropertiesWithPermissionCheck((LifeCycleFlagField)0, LifeCycleFlagField.Upgrading, upgradeCheck: false, allowTenantAdmin: true);
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void ExtendUpgradeReminderDate()
	{
		if (!RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		if (UpgradeScheduled || CompatibilityLevel >= 15)
		{
			throw new InvalidOperationException();
		}
		m_upgradeReminderDate = DateTime.Now.AddDays(WebApplication.UpgradeReminderDelay);
		SaveLifeCycleProperties((LifeCycleFlagField)0, (LifeCycleFlagField)0, m_upgradeReminderDate);
	}

	private void EnsureFarmAdmin()
	{
		if (!IsCurrentUserFarmAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private void EnsureFarmOrTenantAdmin()
	{
		if (!IsCurrentUserFarmOrTenantAdmin())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private bool IsCurrentUserFarmAdministrator()
	{
		return WebApplication.Farm.CurrentUserIsAdministrator();
	}

	private bool IsCurrentUserTenantAdmin()
	{
		if (SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && SPContext.Current.SiteSubscription.Id == SafeSubScriptionId)
		{
			return SPTenantAdmin.IsCurrentUserTenantAdministrator(SiteSubscription);
		}
		return false;
	}

	private bool IsCurrentUserFarmOrTenantAdmin()
	{
		if (!IsCurrentUserFarmAdministrator())
		{
			return IsCurrentUserTenantAdmin();
		}
		return true;
	}

	private void EnsureLifeCyclePropertiesInited()
	{
		if (!m_bLifeCyclePropertiesInited)
		{
			InitSite();
		}
	}

	internal uint GetCRC()
	{
		uint result = 0u;
		StringBuilder stringBuilder = new StringBuilder();
		if (RestrictedToRegion.HasValue)
		{
			stringBuilder.Append(RestrictedToRegion.Value.ToString());
		}
		stringBuilder.Append(ComplianceAttribute);
		if (!SPKillSwitch.IsActivated(GetCRCForDepartmentIdKillSwitch, "07/18/2017", "GetCRCForDepartmentIdKillSwitch") && HubSiteId != Guid.Empty)
		{
			stringBuilder.Append(HubSiteId.ToString("B"));
		}
		if (stringBuilder.Length > 0)
		{
			result = (uint)stringBuilder.ToString().GetHashCode();
		}
		return result;
	}

	internal static int GetCompatibilityLevelFromVersion(Version ver)
	{
		switch (ver.Major)
		{
		case 2:
		case 3:
		case 4:
		case 11:
		case 12:
		case 14:
			return 14;
		default:
			return 15;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool HasEvalSite()
	{
		if (!m_bLifeCyclePropertiesInited)
		{
			InitSite();
		}
		if (m_evalSiteId == Guid.Empty)
		{
			return false;
		}
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(m_evalSiteId, WebApplication.Farm);
		return sPSiteLookupInfo != null;
	}

	private void InitEvalSiteProperties(bool isEvalSite, Guid sourceSiteId, DateTime expirationDate, Guid evalSiteId)
	{
		m_IsEvalSite = isEvalSite;
		if (isEvalSite)
		{
			m_sourceSiteId = sourceSiteId;
			m_expirationDate = expirationDate;
			m_evalSiteId = Guid.Empty;
		}
		else
		{
			m_sourceSiteId = Guid.Empty;
			m_expirationDate = DateTime.MaxValue;
			m_evalSiteId = evalSiteId;
		}
	}

	internal void InitResourceUsage()
	{
		if (m_bResourceUsageInited)
		{
			return;
		}
		InitSite();
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
		{
			SqlSession sqlSession = SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteResourceUsage(ID);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				m_dblCurrentResourceUsage = (double)sqlDataReader[0];
				m_dblAverageResourceUsage = (double)sqlDataReader[1];
				m_dblMaximumAllowedResourceUsage = (double)sqlDataReader[2];
				m_bResourceUsageInited = true;
			}
		}
	}

	internal void InitIsUserCodeEnabled()
	{
		if (!m_bIsUserCodeEnabled.HasValue)
		{
			SPUserCodeService local = SPUserCodeService.Local;
			if (local == null || !local.IsEnabled)
			{
				m_bIsUserCodeEnabled = false;
			}
			else if (MaximumAllowedResourceUsage < 1E-05)
			{
				m_bIsUserCodeEnabled = false;
			}
			else
			{
				m_bIsUserCodeEnabled = true;
			}
		}
	}

	internal void SetSandboxedCodeActivationCapability(SandboxedCodeActivationCapabilities ability)
	{
		if (RootWeb.CurrentUser == null || !RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		SPPropertyBag properties = RootWeb.Properties;
		if (SandboxedCodeActivationCapabilities.Check == ability)
		{
			properties["SandboxedCodeActivationCapability"] = SandboxedCodeActivationCapabilities.Check.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(7455763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Check for site {0} in site subscription {1}", ID, (SiteSubscription == null) ? "<none>" : SiteSubscription.Id.ToString());
		}
		else if (SandboxedCodeActivationCapabilities.Enabled == ability)
		{
			properties["SandboxedCodeActivationCapability"] = SandboxedCodeActivationCapabilities.Enabled.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(7455764u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Enabled for site {0} in site subscription {1}", ID, (SiteSubscription == null) ? "<none>" : SiteSubscription.Id.ToString());
		}
		else
		{
			properties["SandboxedCodeActivationCapability"] = SandboxedCodeActivationCapabilities.Disabled.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(7455765u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Disabled for site {0} in site subscription {1}", ID, (SiteSubscription == null) ? "<none>" : SiteSubscription.Id.ToString());
		}
		RootWeb.Properties.Update();
	}

	private void SetMemberScopeRuleAppliedUnsafe(bool value)
	{
		bool allowUnsafeUpdates = AllowUnsafeUpdates;
		try
		{
			AllowUnsafeUpdates = true;
			MemberScopeRuleApplied = value;
		}
		finally
		{
			AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
	{
		Request.SetIgnoreCanary(allowUnsafeUpdates);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true)]
	public SPWeb OpenWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strUrl)
	{
		return OpenWeb(strUrl, requireExactUrl: true);
	}

	[ClientCallableMethod(Name = "OpenWebUsingPath")]
	public SPWeb OpenWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath path)
	{
		return OpenWeb(path, requireExactUrl: true);
	}

	public SPWeb OpenWeb(string strUrl, bool requireExactUrl)
	{
		if (strUrl == null)
		{
			throw new ArgumentNullException();
		}
		if (!IsValidWebUrl(strUrl))
		{
			throw new ArgumentException(SPResource.GetString("InvalidUrl", strUrl));
		}
		string url = MakeFullUrl(strUrl);
		return new SPWeb(this, url, requireExactUrl);
	}

	public SPWeb OpenWeb(SPResourcePath path, bool requireExactUrl)
	{
		if (null == path)
		{
			throw new ArgumentNullException();
		}
		if (!IsValidWebUrl(path.DecodedUrl))
		{
			throw new ArgumentException(SPResource.GetString("InvalidUrl", path.DecodedUrl));
		}
		SPResourcePath path2 = MakeFullUrl(path);
		return new SPWeb(this, path2, requireExactUrl);
	}

	public SPWeb OpenWeb()
	{
		return new SPWeb(this, DefaultPageUrl, bExactWebUrl: false);
	}

	internal SPWeb OpenWeb(Guid gWebId, int mondoHint)
	{
		SPWeb sPWeb = null;
		string webUrl = Request.GetWebUrl(ID, gWebId, DefaultPageUrl);
		bool flag = false;
		try
		{
			sPWeb = OpenWeb(webUrl, mondoHint);
			_ = sPWeb.Title;
		}
		catch (FileNotFoundException)
		{
			flag = true;
		}
		catch (DirectoryNotFoundException)
		{
			flag = true;
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		if (flag && sPWeb != null)
		{
			sPWeb.Close();
			sPWeb = null;
		}
		if (sPWeb == null || sPWeb.ID != gWebId)
		{
			Request.InvalidateWebIdCache(ID, gWebId);
			webUrl = Request.GetWebUrl(ID, gWebId, DefaultPageUrl);
			sPWeb = new SPWeb(this, MakeFullUrl(webUrl), bExactWebUrl: true);
			sPWeb.SetMondoProcHint(mondoHint);
			_ = sPWeb.Title;
		}
		return sPWeb;
	}

	internal SPWeb OpenWeb(string strUrl, int mondoHint)
	{
		SPWeb sPWeb = null;
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		if (!IsValidWebUrl(strUrl))
		{
			throw new ArgumentException(SPResource.GetString("InvalidUrl", strUrl));
		}
		sPWeb = new SPWeb(this, MakeFullUrl(strUrl), bExactWebUrl: true, bInit: false);
		sPWeb.SetMondoProcHint(mondoHint);
		return sPWeb;
	}

	public SPWeb OpenWeb(string strUrl, SPSiteOpenWebOptions options)
	{
		SPWeb sPWeb = OpenWeb(strUrl);
		if (options.HasFlag(SPSiteOpenWebOptions.InitNavigationCache))
		{
			sPWeb.SetMondoProcHint(1042);
		}
		return sPWeb;
	}

	[ClientCallableMethod(Name = "OpenWebById")]
	public SPWeb OpenWeb(Guid gWebId)
	{
		return OpenWeb(gWebId, 0);
	}

	internal void AddToOpenedWebs(SPWeb web)
	{
		if (m_openedWebs == null)
		{
			m_openedWebs = new SPWeakObjectHandleList<SPWeb>();
		}
		m_openedWebs.Add(web);
	}

	internal void RemoveFromOpenedWebs(SPWeb web)
	{
		if (m_openedWebs != null)
		{
			m_openedWebs.Remove(web);
		}
	}

	internal void RemoveDuplicateOpenedWebs(SPWeb webToKeep)
	{
		if (m_openedWebs == null)
		{
			return;
		}
		List<SPWeb> list = new List<SPWeb>();
		foreach (SPWeb openedWeb in m_openedWebs)
		{
			if (openedWeb.WebVersion == 0 && openedWeb != webToKeep)
			{
				list.Add(openedWeb);
			}
		}
		foreach (SPWeb item in list)
		{
			m_openedWebs.Remove(item);
		}
	}

	internal SPWeb FindAnyOpenWeb()
	{
		return FindWebInOpenedWebs(Guid.Empty);
	}

	internal SPWeb FindWebInOpenedWebs(Guid gWebId)
	{
		SPWeb sPWeb = null;
		SPWeb sPWeb2 = null;
		if (m_openedWebs != null)
		{
			foreach (SPWeb openedWeb in m_openedWebs)
			{
				if (openedWeb.PublicPropertiesInited && (gWebId == Guid.Empty || openedWeb.ID == gWebId))
				{
					if (openedWeb.PropertiesInited)
					{
						sPWeb = openedWeb;
						break;
					}
					sPWeb2 = openedWeb;
				}
			}
		}
		if (sPWeb == null && sPWeb2 != null)
		{
			sPWeb = sPWeb2;
		}
		return sPWeb;
	}

	private SPWeb CreateWeb(string strUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid webId, Guid rootFolderId, bool createSystemCatalogs, Guid appInstanceId, string appWebDomainId)
	{
		using (new SPMonitoredScope("Creating SPWeb " + ((strTitle == null) ? "(NULL)" : strTitle), TraceSeverity.Medium, new SPSqlQueryCounter(0)))
		{
			SPGlobal.ValidateWebName(strUrl, bAcceptLeadingTrailingSlash: true, bCreate: true);
			if (!IsValidWebUrl(strUrl))
			{
				throw new ArgumentException(SPResource.GetString("InvalidUrl", strUrl));
			}
			if (strUrl.StartsWith("/", StringComparison.Ordinal))
			{
				string text = strUrl.Substring(1);
				if (WebApplication.Prefixes.Contains(text) || WebApplication.WebService.HostHeaderPrefixes.Contains(text))
				{
					throw new SPException(SPResource.GetString("ContainsReservedName", text));
				}
			}
			bool allowUnsafeUpdates = AllowUnsafeUpdates;
			string text2 = MakeFullUrl(strUrl);
			SPRequest sPRequest = GetSPRequest();
			sPRequest.SetIgnoreCanary(allowUnsafeUpdates);
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				sPRequest.CreateWeb(text2, strTitle, strDescription, nLCID, bCreateUniqueSubweb, ref appInstanceId, appWebDomainId, bConvertIfThere, ref webId, ref rootFolderId, createSystemCatalogs);
			}
			SPWeb sPWeb = new SPWeb(this, text2, bExactWebUrl: true, sPRequest);
			RemoveDuplicateOpenedWebs(sPWeb);
			sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			Guid iD = sPWeb.ID;
			try
			{
				if (!string.IsNullOrEmpty(strWebTemplate))
				{
					sPWeb.ApplyWebTemplate(strWebTemplate);
				}
			}
			catch (Exception e)
			{
				SPWeb.HandleWebCreationException(text2, sPWeb, e);
				throw;
			}
			finally
			{
				sPWeb.Close();
				sPWeb = null;
				SPRequestManager.Instance.Release(sPRequest);
			}
			SPWeb sPWeb2 = OpenWeb(iD);
			try
			{
				sPWeb2.AllowUnsafeUpdates = allowUnsafeUpdates;
				SPWeb parentWeb = sPWeb2.ParentWeb;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					SPWeb.CopyPropertiesFromParentWebToWeb(parentWeb, sPWeb2, bCreateUniqueSubweb);
				}
				parentWeb.Close();
				ULS.SendTraceTag(1975265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site and root web created at {0}. Setting NeedsUpgrade=false for the rootweb", text2);
				if (sPWeb2.Site.CompatibilityLevel < 15)
				{
					SPManager.Instance.NeedsUpgradeFalsePreviousVersion(sPWeb2);
				}
				else
				{
					SPManager.Instance.NeedsUpgradeFalse(sPWeb2);
				}
			}
			catch (Exception e2)
			{
				SPWeb.HandleWebCreationException(text2, sPWeb, e2);
				throw;
			}
			return sPWeb2;
		}
	}

	private SPWeb CreateWeb(string strWebUrl)
	{
		SPWeb rootWeb = RootWeb;
		return CreateWeb(strWebUrl, null, null, rootWeb.Language, rootWeb.WebTemplate, bCreateUniqueSubweb: false, bConvertIfThere: false, Guid.Empty, Guid.Empty, createSystemCatalogs: true, Guid.Empty, null);
	}

	internal SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, bool bCreateUniqueSubweb, Guid webId, Guid rootFolderId, bool createSystemCatalogs, Guid appInstanceId, string appWebDomainId)
	{
		return CreateWeb(strWebUrl, strTitle, strDescription, nLCID, null, bCreateUniqueSubweb, bConvertIfThere: false, webId, rootFolderId, createSystemCatalogs, appInstanceId, appWebDomainId);
	}

	public void GetSelfServiceSiteCreationSettings(out bool bIsSscEnabled, out bool bRequireSecondaryContact, out string strInclusionExclusions)
	{
		bIsSscEnabled = WebApplication.SelfServiceSiteCreationEnabled;
		bRequireSecondaryContact = WebApplication.RequireContactForSelfServiceSiteCreation;
		strInclusionExclusions = WebApplication.Prefixes.ToXmlString();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate, SPSiteSubscription siteSubscription)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = ParentCompatibilityRange.DefaultCompatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = contactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		return SelfServiceCreateSite(sPSiteCollectionAddParameters);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate, SPSiteSubscription siteSubscription)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = contactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		return SelfServiceCreateSite(sPSiteCollectionAddParameters);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(SPSiteCollectionAddParameters param)
	{
		Guid id = new Guid("46C11F86-63DC-40C1-BB92-12BF28E80244");
		string lastModifiedDate = "08/04/2016";
		string label = "SPSite.PreventAllowUnsafeUpdatesExceptionKillSwitch";
		if (!WebApplication.SelfServiceSiteCreationEnabled)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SscIsNotEnabled"));
		}
		if (!string.IsNullOrEmpty(param.WebTemplate))
		{
			SPWebTemplateCollection webTemplates = GetWebTemplates(param.LCID, param.CompatibilityLevel);
			SPWebTemplate sPWebTemplate = webTemplates[param.WebTemplate];
			if (sPWebTemplate.IsHideInSelfServiceCreation)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SscIsNotEnabledForTemplate"));
			}
		}
		param.SSCRootWebUrl = Url;
		param.UseHostHeaderAsSiteName = HostHeaderIsSiteName;
		param.OverrideCompatibilityRestriction = false;
		if (param.WebTemplate != "GROUP#0" && string.IsNullOrEmpty(param.DenyPermMaskGroupId))
		{
			param.DenyPermMaskGroupId = "SSSCNoACP";
		}
		SPSite sPSite = null;
		bool flag = SPKillSwitch.IsActivated(id, lastModifiedDate, label);
		if (!flag)
		{
			ULS.SendTraceTag(19747537u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Ensuring that AllowUnsafeUpdates is set to TRUE in RootWeb and Site levels *before* this.WebApplication.Sites.Add(param). isEnabledDoNotPreventAllowUnsafeUpdatesExceptionKillSwitch is [{0}]", flag.ToString());
			bool allowUnsafeUpdates = AllowUnsafeUpdates;
			AllowUnsafeUpdates = true;
			SPWeb sPWeb = null;
			bool flag2 = false;
			try
			{
				sPWeb = RootWeb;
				if (sPWeb != null)
				{
					flag2 = RootWeb.AllowUnsafeUpdates;
					if (!flag2)
					{
						RootWeb.AllowUnsafeUpdates = true;
						ULS.SendTraceTag(19747538u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb.AllowSafeUpdates is updated to TRUE!");
					}
					else
					{
						ULS.SendTraceTag(19747539u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb.AllowSafeUpdates is ALREADY TRUE. Skip setting of AllowUnsafeUpdates.");
					}
				}
				else
				{
					ULS.SendTraceTag(19747540u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb is NULL. Skip setting of AllowUnsafeUpdates to TRUE.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19747541u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "[SpSite.SelfServiceCreateSite]:: Failed to open or set the RootWeb.AllowUnsafeUpdates to TRUE.  Swallowing this exception to revert to old behavior.  Exception Details [{0}]", ex.ToString());
			}
			sPSite = WebApplication.Sites.Add(param);
			ULS.SendTraceTag(19747542u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Successfully added site [{0}] to this.WebApplication.Sites.", param.SiteUrl);
			AllowUnsafeUpdates = allowUnsafeUpdates;
			if (sPWeb != null)
			{
				RootWeb.AllowUnsafeUpdates = flag2;
			}
			ULS.SendTraceTag(19747543u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: AllowUnsafeUpdates is set back to its original value for ALL levels (RootWeb and Site) *after* this.WebApplication.Sites.Add(param).");
		}
		else
		{
			ULS.SendTraceTag(19747544u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Reverting to old behavior. isEnabledDoNotPreventAllowUnsafeUpdatesExceptionKillSwitch is [{0}]", flag.ToString());
			sPSite = WebApplication.Sites.Add(param);
		}
		return sPSite;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = WebApplication.CompatibilityRange.DefaultCompatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = contactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		return SelfServiceCreateSite(sPSiteCollectionAddParameters);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = contactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		return SelfServiceCreateSite(sPSiteCollectionAddParameters);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = WebApplication.CompatibilityRange.DefaultCompatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = contactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = contactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = contactEmail;
		return SelfServiceCreateSite(sPSiteCollectionAddParameters);
	}

	public string MakeFullUrl(string strUrl)
	{
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		strUrl = strUrl.Trim();
		StringBuilder stringBuilder = new StringBuilder(512);
		if (strUrl.StartsWith("/"))
		{
			stringBuilder.Append(Protocol);
			stringBuilder.Append("//");
			stringBuilder.Append(HostName);
			if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "http:") && Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "https:") && Port != 443))
			{
				stringBuilder.Append(":");
				stringBuilder.Append(Port);
			}
			stringBuilder.Append(strUrl);
		}
		else
		{
			stringBuilder.Append(Url);
			if (strUrl != "")
			{
				stringBuilder.Append("/");
				stringBuilder.Append(strUrl);
			}
		}
		if (stringBuilder[stringBuilder.Length - 1] == '/')
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		return stringBuilder.ToString();
	}

	internal SPResourcePath MakeFullUrl(SPResourcePath path)
	{
		return SPResourcePath.FromDecodedUrl(MakeFullUrl(SPResourcePath.GetDecodedUrlOrDefault(path)));
	}

	internal bool IsValidWebUrl(string strWebUrl)
	{
		if (strWebUrl.StartsWith("/"))
		{
			return Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strWebUrl, ServerRelativeUrl);
		}
		return true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Delete()
	{
		Delete(bDeleteADAccounts: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Delete(bool bDeleteADAccounts)
	{
		Delete(bDeleteADAccounts, gradualDelete: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Delete(bool deleteADAccounts, bool gradualDelete)
	{
		Delete(deleteADAccounts, gradualDelete, deleteIsForMigration: false);
	}

	internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteIsForMigration)
	{
		bool checkComplianceFlags = true;
		Delete(deleteADAccounts, gradualDelete, deleteIsForMigration, checkComplianceFlags);
	}

	internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteIsForMigration, bool checkComplianceFlags)
	{
		SPSiteDeleteFlags sPSiteDeleteFlags = SPSiteDeleteFlags.None;
		if (deleteADAccounts)
		{
			sPSiteDeleteFlags |= SPSiteDeleteFlags.DeleteADAccounts;
		}
		if (!gradualDelete)
		{
			sPSiteDeleteFlags |= SPSiteDeleteFlags.ImmediateDelete;
		}
		if (deleteIsForMigration)
		{
			sPSiteDeleteFlags |= SPSiteDeleteFlags.DeleteIsForMigration;
		}
		if (checkComplianceFlags)
		{
			sPSiteDeleteFlags |= SPSiteDeleteFlags.CheckComplianceFlags;
		}
		Delete(sPSiteDeleteFlags);
	}

	internal void Delete(SPSiteDeleteFlags flags)
	{
		using (new SPMonitoredScope("SPSite Delete", TraceSeverity.Medium))
		{
			bool flag = 0 != (SPSiteDeleteFlags.DeleteADAccounts & flags);
			bool flag2 = 0 == (SPSiteDeleteFlags.ImmediateDelete & flags);
			bool flag3 = (SPSiteDeleteFlags.ExpireInRecycleBin & flags) == 0 && ContentDatabase.IsSiteRestoreCapable;
			bool flag4 = 0 != (SPSiteDeleteFlags.DeleteIsForMigration & flags);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("DeleteADAccounts", Convert.ToString(flag));
			dictionary.Add("GradualDelete", Convert.ToString(flag2));
			dictionary.Add("RecycleBinEnabled", Convert.ToString(flag3));
			dictionary.Add("DeleteIsForMigration", Convert.ToString(flag4));
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Remove", Url, details);
			bool flag5 = 0 != (SPSiteDeleteFlags.CheckComplianceFlags & flags);
			if (!flag5)
			{
				ULS.SendTraceTag(18643025u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Trying to Deleting of the app site at {0} (ID = {1}) without check compliance settings .", Url, ID.ToString());
			}
			if (flag2)
			{
				ULS.SendTraceTag(1647718452u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Scheduling the site at {0} (ID = {1}) for deletion and {2} AD accounts.", Url, ID.ToString(), flag ? "deleting" : "not deleting");
			}
			else
			{
				ULS.SendTraceTag(946155825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleting the site at {0} and {1} AD accounts.", Url, flag ? "deleting" : "not deleting");
			}
			if ((Flags & BitField.tenantAdministrationSite) != 0 && !flag4)
			{
				SPTenantAdmin.RemoveTenantAdministrationSiteId(SiteSubscription);
			}
			Request.DeleteSite(Url, flag, flag2, flag3, flag4, flag5);
			ContentDatabase.UpdateSiteCount(ContentDatabase.CurrentSiteCount - 1);
			InvalidateCacheEntry(new Uri(Url), ID);
			if (!flag2)
			{
				SPApp.SuperuserUninstallEntireSite(ID, SqlSession, ContentDatabase.Id);
			}
		}
	}

	internal PersistentSqlSession CreatePersistentSqlSession()
	{
		return ContentDatabase.CreatePersistentSessionForPartitionKey(PartitionKey, m_ReadOnlyIntent);
	}

	internal TransactionalSqlSession CreateTransactionalSession()
	{
		return ContentDatabase.CreateTransactionalSessionForPartitionKey(PartitionKey, m_ReadOnlyIntent);
	}

	internal void SetRequest(SPRequest request)
	{
		if (m_Request != null)
		{
			m_Request.Dispose();
		}
		m_Request = request;
	}

	private void SaveProps()
	{
		Request.SetSiteProps(Url, m_OwnerID, m_nSecondaryContactID);
	}

	internal void InitComplianceAttribute(string strComplianceAttribute)
	{
		if (strComplianceAttribute == null)
		{
			m_strComplianceAttribute = string.Empty;
		}
		else
		{
			m_strComplianceAttribute = strComplianceAttribute;
		}
	}

	internal void SetQuota(long storageMaxLevel, long storageWarningLevel, long diskUsed, ulong subSettingsCacheFlags, int rootWebTemplateId)
	{
		m_DiskUsed = diskUsed;
		m_DiskQuota = storageMaxLevel;
		m_DiskWarning = storageWarningLevel;
		m_subSettingsCacheFlags = (long)subSettingsCacheFlags;
		m_rootWebTemplateId = rootWebTemplateId;
		m_bQuotaPropertiesInited = true;
	}

	internal void ApplyQuotaForSSC(SPQuota quota)
	{
		Request.SetSiteQuota(DefaultPageUrl, quota.QuotaID, quota.StorageMaximumLevel, quota.StorageWarningLevel, quota.InvitedUserMaximumLevel, quota.UserCodeMaximumLevel, quota.UserCodeWarningLevel, bForSSC: true);
		m_Quota = null;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	public SPResourcePath GetWebPath(Guid siteId, Guid webId)
	{
		SPSite sPSite = ((SPContext.Current == null || SPContext.Current.Site == null) ? new SPSite(siteId) : new SPSite(siteId, SPContext.Current.Site.Zone));
		using (sPSite)
		{
			if (sPSite.SafeSubScriptionId != SafeSubScriptionId)
			{
				ULS.SendTraceTag(20231831u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Attempted cross tenant access from Tenant {0} to Tenant {1}. Request SiteId {2}", SafeSubScriptionId, sPSite.SafeSubScriptionId, siteId);
				throw new FileNotFoundException();
			}
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			if (!sPWeb.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				ULS.SendTraceTag(20231832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Current user does not have permission to SiteId {0}, WebId {1}", siteId, webId);
				throw new FileNotFoundException();
			}
			return sPWeb.Path;
		}
	}

	internal void ResetRootWebOnDispose()
	{
		m_rootWeb = null;
		m_rootWebCreated = false;
	}

	internal void ResetRootWeb()
	{
		if (m_rootWebCreated && m_rootWeb != null)
		{
			m_rootWeb.Dispose();
		}
	}

	internal long GetSecondStageRecycleBinStorageUsed()
	{
		SPContentDatabase contentDatabase = ContentDatabase;
		long result = 0L;
		using (SqlCommand sqlCommand = new SqlCommand("SELECT SecondStageDiskUsed FROM TVF_Sites_Id(@SiteId)"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ID;
			using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetInt64(0);
			}
		}
		return result;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void SetLockState(SiteLockState lockState)
	{
		switch (lockState)
		{
		case SiteLockState.Unlock:
			ReadOnly = false;
			ReadLocked = false;
			WriteLocked = false;
			ClearUpgradingFlag();
			break;
		case SiteLockState.ReadOnly:
			IsReadLocked = false;
			WriteLocked = true;
			ReadOnly = true;
			break;
		case SiteLockState.NoAdditions:
			IsReadLocked = false;
			ReadOnly = false;
			WriteLocked = true;
			break;
		case SiteLockState.NoAccess:
			ReadOnly = false;
			IsReadLocked = true;
			WriteLocked = true;
			break;
		default:
			throw new ArgumentException(SPResource.GetString("SPSite_LockState_InvalidValue"));
		}
	}

	internal void MakeSiteCanOnlyShareToSiteMembers()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", ID);
		dictionary.Add("WebTemplate", RootWeb.WebTemplateId);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MakeSiteCanOnlyShareToSiteMembers", TaggingUtilities.ReserveTag(7722883u), TaggingUtilities.ReserveTag(7722884u), TaggingUtilities.ReserveTag(7722885u), SPLogType.Diagnostic, properties);
		foreach (SPWeb allWeb in AllWebs)
		{
			allWeb.MembersCanShare = false;
			if (allWeb.RequestAccessEnabled)
			{
				allWeb.OldRequestAccessEmail = allWeb.RequestAccessEmail;
				allWeb.RequestAccessEmail = string.Empty;
				ULS.SendTraceTag(9057694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Disabled request access for Web = [{0}] of Site = [{1}]. SiteSubscription = [{2}]", allWeb.ID, ID, SiteSubscription.Id.Id);
			}
			allWeb.Update();
			allWeb.Dispose();
		}
		foreach (SPGroup siteGroup in RootWeb.SiteGroups)
		{
			siteGroup.AllowMembersEditMembership = false;
			siteGroup.Update();
		}
		sPReliabilityMonitor.Success();
	}

	public void RefreshEmailEnabledObjects()
	{
		foreach (SPWeb allWeb in AllWebs)
		{
			List<SPList> list = new List<SPList>();
			foreach (SPList list2 in allWeb.Lists)
			{
				if (list2.EmailAlias != null)
				{
					list.Add(list2);
				}
			}
			foreach (SPList item in list)
			{
				try
				{
					item.SilentlyIgnoreUnavailableEmailAliases = true;
					item.RefreshEmailAlias();
					item.Update();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1630827830u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Refreshing e-mail alias for list id {0} failed with the following error: {1}", item.InternalName, ex.ToString());
				}
			}
		}
		foreach (SPGroup siteGroup in RootWeb.SiteGroups)
		{
			if (siteGroup.DistributionGroupAlias != null)
			{
				siteGroup.UpdateDistributionGroupProperties();
				siteGroup.ResynchronizeDistributionGroup();
			}
		}
	}

	internal void SetFlags(BitField bitFlags)
	{
		SaveFlags(bitFlags, bitFlags);
	}

	internal void SaveFlags(BitField bitFlags, BitField bitMask)
	{
		SaveFlags(bitFlags, bitMask, requireCentralAdmin: true, isTenantAdmin: false);
	}

	internal void SaveFlags(BitField bitFlags, BitField bitMask, bool requireCentralAdmin)
	{
		SaveFlags(bitFlags, bitMask, requireCentralAdmin, isTenantAdmin: false);
	}

	internal void SaveFlags(BitField bitFlags, BitField bitMask, bool requireCentralAdmin, bool isTenantAdmin)
	{
		VerifyAttachState();
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			AuditSaveFlags(bitFlags, bitMask);
			AddSiteFlagsChangeUsageLog(bitMask.ToString(), (long)(m_bitField & bitMask), (long)(bitFlags & bitMask));
			Request.SetSiteFlags(Url, (uint)bitFlags, (uint)bitMask, requireCentralAdmin, isTenantAdmin);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal void SaveFlags2(SiteFlags2Field bitFlags2, SiteFlags2Field bitMask, bool requireCentralAdmin)
	{
		bool allowUnsafeUpdates = AllowUnsafeUpdates;
		VerifyAttachState();
		if (!ContentDatabase.SupportsAllSitesFlags2)
		{
			throw new NotSupportedException();
		}
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		if (allowUnsafeUpdates)
		{
			AllowUnsafeUpdates = true;
		}
		try
		{
			AddSiteFlagsChangeUsageLog(bitMask.ToString(), (long)(m_siteFlags2 & bitMask), (long)(bitFlags2 & bitMask));
			Request.SetSiteFlags2(Url, (uint)bitFlags2, (uint)bitMask, requireCentralAdmin);
			m_siteFlags2 = SiteFlags2Field.Invalid;
			SPDocumentChangeProcessingJob.OnSiteFlags2Changed(ContentDatabase, bitFlags2, bitMask);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	private void AddSiteFlagsChangeUsageLog(string propertyName, long currentValue, long targetValue)
	{
		Guid guid = Guid.Empty;
		if (SiteSubscription != null && SiteSubscription.Id != null)
		{
			guid = SiteSubscription.Id.Id;
		}
		try
		{
			int num = -1;
			if (SPContext.IsCurrentContextInitialized)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					num = web.CurrentUser.ID;
				}
			}
			SiteFlagsUsageLog usageEvent = new SiteFlagsUsageLog(num, ID, Url, propertyName, currentValue, targetValue, SPSecurity.ProcessName, SPSecurity.ProcessId);
			SPSimpleUsageEventLog.WriteLog(usageEvent);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24240651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.AddSiteFlagsChangeUsageLog: error adding usage log, site subscription id:{0}, property name:{1}, old value:{2}, new value:{3}, exception:{4}.", guid, propertyName, currentValue, targetValue, ex.ToString());
		}
	}

	private void AuditSaveFlags(BitField bitFlags, BitField bitMask)
	{
		if (SPAuditLog.Enabled && !SPAuditLog.ShouldSuppressAuditOperation(SharePointAuditOperation.SharingPolicyChanged))
		{
			AuditSingleFlag(SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ShareWithGuests, BitField.shareByEmailEnabled, bitFlags, bitMask);
			AuditSingleFlag(SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ShareUsingAnonymousLinks, BitField.shareByLinkEnabled, bitFlags, bitMask);
		}
	}

	private void AuditSingleFlag(SharePointAuditOperation operation, SPAuditPolicy policy, BitField auditFlag, BitField bitFlags, BitField bitMask)
	{
		if (bitMask.HasFlag(auditFlag) && policy != SPAuditPolicy.None)
		{
			bool flag = Flags.HasFlag(auditFlag);
			bool flag2 = bitFlags.HasFlag(auditFlag);
			if (flag == flag2)
			{
				ULS.SendTraceTag(17647776u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Skip auditing since SPSite flag being updated to same value. Flag: '{0}'. Value: '{1}'.", auditFlag, flag);
			}
			else
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(policy, flag, flag2);
				SharePointAuditRecord.WriteSiteItem(operation, this, sPAuditContext);
			}
		}
	}

	internal void CacheDenyMask(SPBasePermissions deny, uint minutesSinceDenyMaskUpdate, string denyPermMaskGroupId, bool isTenantStore)
	{
		m_maskDenyPermissionsGroupId = denyPermMaskGroupId;
		m_maskDenyPermissionsGroupIdInited = true;
		bool flag = false;
		bool flag2 = false;
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		if (globalSnapshot != null)
		{
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.NoACP, new KeyValuePair<string, string>[0]);
			if (expFeature != null && expFeature.Enabled && ContentDatabase.Farm != null && !ContentDatabase.Farm.ServerDebugFlags.Contains(111))
			{
				flag2 = true;
			}
		}
		ULS.SendTraceTag(3973458u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "For site '{0}' the NoACP flight is currently {1} enabled.", new object[2]
		{
			Url,
			flag2 ? string.Empty : "not "
		}));
		double totalMinutes = WebApplication.WebService.DenyPermissionsMaskRefreshInterval.TotalMinutes;
		bool flag3 = (double)minutesSinceDenyMaskUpdate > totalMinutes;
		ULS.SendTraceTag(3973459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "For site '" + Url + "' the last DenyPermissionsMask occurred " + minutesSinceDenyMaskUpdate + " minutes ago. The service's refresh interval is " + (totalMinutes + 1.0).ToString(CultureInfo.InvariantCulture) + " minutes.");
		bool flag4 = (m_bitField & BitField.readOnlyLock) != 0;
		ULS.SendTraceTag(3973460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Site '" + Url + "' is " + (flag4 ? string.Empty : "not") + " in a read-only state.");
		bool flag5 = SiteSubscription != null;
		if (flag5 && SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings())
		{
			flag = SiteSubscription.Id.Id == SPSiteMaster.SiteMasterSubscriptionId;
		}
		ULS.SendTraceTag(4494864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Site '" + Url + "' has " + (flag5 ? "a" : "NO") + " subscription.");
		ULS.SendTraceTag(5601093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Site '" + Url + "' is " + (isTenantStore ? string.Empty : "not") + " a tenant store.");
		if (flag)
		{
			ULS.SendTraceTag(19800920u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site '" + Url + "' is a site master.");
		}
		else
		{
			ULS.SendTraceTag(19800921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Site '" + Url + "' is not a site master.");
		}
		if (flag2 && flag3 && !flag4 && flag5 && !isTenantStore && (!flag || !SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings()))
		{
			ULS.SendTraceTag(3973461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Decided to re-cache the DenyPermissionMask for site '" + Url + "'");
			string portalUrl = null;
			string parentSiteUrl = null;
			SPSelfServiceCreateHelper.GetPortalUrlForTenant(SiteSubscription, out portalUrl);
			SPSelfServiceCreateHelper.GetParentSiteUrlFromTenant(SiteSubscription, out parentSiteUrl);
			if (!string.IsNullOrEmpty(parentSiteUrl))
			{
				parentSiteUrl = parentSiteUrl.TrimStart('/');
			}
			string text = portalUrl + parentSiteUrl;
			ULS.SendTraceTag(3973462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The SSSC URL is '" + text + "'");
			string text2 = deny.ToString();
			bool isValid = false;
			SPBasePermissions aCPAdjustedPermissionsForSite;
			if (!SPKillSwitch.IsActivated(SPSiteSubscriptionCache.SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch, "05/04/2017", "SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch"))
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SiteSubscription, useCachedValues: true);
				aCPAdjustedPermissionsForSite = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForSite(settings, SiteSubscription, this, deny, out isValid, text, DenyPermissionsMaskGroupId);
			}
			else
			{
				aCPAdjustedPermissionsForSite = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForSite(SiteSubscription, this, deny, out isValid, text, DenyPermissionsMaskGroupId);
			}
			string text3 = aCPAdjustedPermissionsForSite.ToString();
			if (text3 != text2)
			{
				ULS.SendTraceTag(3973463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "For site '" + Url + "' the DenyPermissionsMask changed from '" + text2 + "' to '" + text3 + "'");
			}
			else
			{
				ULS.SendTraceTag(3973464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "For site '" + Url + "' the DenyPermissionsMask is unchanged: '" + text2 + "'");
			}
			if (isValid)
			{
				ULS.SendTraceTag(4494865u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The interpretation of the site subscription is valid for site '" + Url);
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					bool allowUnsafeUpdates = AllowUnsafeUpdates;
					try
					{
						AllowUnsafeUpdates = true;
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							Request.SetSiteDenyPermMask(Url, (ulong)aCPAdjustedPermissionsForSite, bNoAdminCheck: true);
						}
						m_maskDenyPermissions = aCPAdjustedPermissionsForSite;
						m_bDenyMaskInited = true;
						ULS.SendTraceTag(3973465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Successfully re-cached the DenyPermissionMask for site '" + Url);
						return;
					}
					catch (Exception ex)
					{
						try
						{
							ULS.SendTraceTag(4060639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Exception encountered while updating the DenyPermissionsMask" + ex.ToString());
							return;
						}
						catch
						{
							return;
						}
					}
					finally
					{
						AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			ULS.SendTraceTag(4494866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The interpretation of the site subscription is NOT valid for site '" + Url);
		}
		else
		{
			m_maskDenyPermissions = deny;
			m_bDenyMaskInited = true;
		}
	}

	internal bool ConfirmUsage(bool fDisableDeadSiteCheck)
	{
		Request.ConfirmUsage(Url, fDisableDeadSiteCheck);
		return true;
	}

	public bool ConfirmUsage()
	{
		return ConfirmUsage(fDisableDeadSiteCheck: false);
	}

	[Obsolete("SPSite.StorageManagementInformation is expensive; avoid using it.")]
	public DataTable StorageManagementInformation(StorageManagementInformationType ltVar, StorageManagementSortOrder sordVar, StorageManagementSortedOn soVar, uint nMaxResults)
	{
		DataTable dataTable = null;
		switch (ltVar)
		{
		case StorageManagementInformationType.List:
			GetSortedListInformation(ListType.List, soVar, sordVar, nMaxResults, out dataTable);
			break;
		case StorageManagementInformationType.DocumentLibrary:
			GetSortedListInformation(ListType.DocumentLibrary, soVar, sordVar, nMaxResults, out dataTable);
			break;
		case StorageManagementInformationType.Document:
			GetSortedDocInformation(soVar, sordVar, nMaxResults, out dataTable);
			break;
		default:
			throw new Exception();
		}
		return dataTable;
	}

	private void GetSortedListInformation(ListType ltVar, StorageManagementSortedOn soVar, StorageManagementSortOrder sordVar, uint nMaxResults, out DataTable dataTable)
	{
		uint num = 0u;
		if (sordVar == StorageManagementSortOrder.Increasing)
		{
			num |= 0x10;
		}
		num = ((soVar != StorageManagementSortedOn.Size) ? (num | 3) : num);
		RootWeb.Request.GetSiteItemSizes(RootWeb.Url, (uint)ltVar, num, nMaxResults, out var pvarSizeDataSet);
		object[,] objRawData = (object[,])pvarSizeDataSet;
		StorageManagementListColumns storageManagementListColumns = StorageManagementListColumns.Size;
		if (objRawData != null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(storageManagementListColumns.GetType(), ref objRawData, out dataTable);
		}
		else
		{
			dataTable = new DataTable();
		}
	}

	private void GetSortedDocInformation(StorageManagementSortedOn soVar, StorageManagementSortOrder sordVar, uint nMaxResults, out DataTable dataTable)
	{
		uint num = 0u;
		if (sordVar == StorageManagementSortOrder.Increasing)
		{
			num |= 0x10;
		}
		num = ((soVar != StorageManagementSortedOn.Size) ? (num | 1) : num);
		RootWeb.Request.GetSiteItemSizes(RootWeb.Url, 0u, num, nMaxResults, out var pvarSizeDataSet);
		object[,] objRawData = (object[,])pvarSizeDataSet;
		StorageManagementDocColumns storageManagementDocColumns = StorageManagementDocColumns.TotalSize;
		if (objRawData != null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(storageManagementDocColumns.GetType(), ref objRawData, out dataTable);
		}
		else
		{
			dataTable = new DataTable();
		}
	}

	private void RemoveShareByEmailUsers()
	{
		List<int> list = new List<int>();
		int iD = Owner.ID;
		foreach (SPUser siteUser in RootWeb.SiteUsers)
		{
			if (!siteUser.IsShareByEmailGuestUser)
			{
				continue;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOneDriveForGuestUsers) && iD == siteUser.ID && RootWeb.SiteAdministrators.Count > 1)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("Site Url:", Url);
				dictionary.Add("Current Owner:", siteUser.LoginName);
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveShareByEmailUsers Encountered Owner Change for Site. Current Owner is an external User", TaggingUtilities.ReserveTag(8778387u), TaggingUtilities.ReserveTag(8778388u), TaggingUtilities.ReserveTag(8778389u), SPLogType.Diagnostic, dictionary);
				try
				{
					siteUser.IsSiteAdmin = false;
					siteUser.Update();
					using (SPSite sPSite = new SPSite(Url))
					{
						iD = sPSite.Owner.ID;
					}
					sPReliabilityMonitor.Success(dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8778390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveShareByEmailUsers: Error when changing owner for site [{0}]. Current Owner:[{1}]. Exception:{2}", Url, siteUser.LoginName, ex.Message);
					sPReliabilityMonitor.UnexpectedFailure(ex, dictionary);
					throw ex;
				}
			}
			list.Add(siteUser.ID);
		}
		if (list.Count > 0)
		{
			RootWeb.SiteUsers.RemoveCollection(list.ToArray());
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPStorageMetricsResult GetStorageMetrics(string rootPath, StorageMetricsOrderByColumn sortColumn, bool bOrderAscending)
	{
		if (rootPath == null)
		{
			throw new ArgumentException(SPResource.GetString("InvalidPath", rootPath));
		}
		rootPath = rootPath.Trim();
		if (rootPath.StartsWith("/", StringComparison.Ordinal))
		{
			rootPath = rootPath.Substring(1);
		}
		string text = ServerRelativeUrl.Substring(1);
		string bstrRootUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			text,
			(!string.IsNullOrEmpty(rootPath) && !string.IsNullOrEmpty(text)) ? "/" : "",
			rootPath
		});
		DataTable dataTable = null;
		uint pdwRowCount = 0u;
		uint pdwRowCountPDN = 0u;
		RootWeb.Request.GetStorageMetrics(bstrRootUrl, (uint)sortColumn, bOrderAscending, out pdwRowCount, out var pvarSizeDataSet, out pdwRowCountPDN, out var pvarSizeDataSetPDN);
		Dictionary<string, string> dictionary = null;
		if (pvarSizeDataSetPDN != null && pdwRowCountPDN != 0)
		{
			dictionary = new Dictionary<string, string>();
			DataTable dataTable2 = new DataTable();
			dataTable2.Locale = CultureInfo.InvariantCulture;
			dataTable2.Columns.Add("Url", typeof(string));
			dataTable2.Columns.Add("Title", typeof(string));
			object[,] objRawData = (object[,])pvarSizeDataSetPDN;
			Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(ref objRawData, ref dataTable2, (int)pdwRowCountPDN);
			for (int i = 0; i < (int)pdwRowCountPDN; i++)
			{
				string text2 = (string)dataTable2.Rows[i][0];
				int startIndex = ((text2.Length > text.Length && text.Length > 0) ? (text.Length + 1) : text.Length);
				dictionary.Add(text2.Substring(startIndex), (string)dataTable2.Rows[i][1]);
			}
		}
		SPStorageMetricsResult result = null;
		if (pvarSizeDataSet != null && pdwRowCount != 0)
		{
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			string[] names = Enum.GetNames(typeof(SPStorageMetricsItem.StorageMetricsColumns));
			for (int j = 0; j < names.Length; j++)
			{
				dataTable.Columns.Add(names[j], SPStorageMetricsItem.StorageMetricsColumnTypes[j]);
			}
			object[,] objRawData2 = (object[,])pvarSizeDataSet;
			Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(ref objRawData2, ref dataTable, (int)pdwRowCount);
			result = new SPStorageMetricsResult(rootPath, dataTable, dictionary);
		}
		return result;
	}

	public void GetRecycleBinStatistics(out int itemCount, out long size)
	{
		Request.GetAdminRecycleBinStatistics(DefaultPageUrl, out itemCount, out size);
	}

	private bool IsRecycleBinEmpty()
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IsRecycleBinEmpty(SiteId))
		{
			SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 1)
			{
				return true;
			}
		}
		return false;
	}

	[ClientCallableMethod(Name = "GetRecycleBinItems", OperationType = OperationType.Read)]
	internal SPRecycleBinItemCollection GetRecycleBinItems_Client(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
	{
		SPRecycleBinQuery query = SPWeb.CreateRecycleBinQuery(pagingInfo, rowLimit, isAscending, orderBy, itemState);
		return GetRecycleBinItems(query);
	}

	public SPRecycleBinItemCollection GetRecycleBinItems(SPRecycleBinQuery query)
	{
		return SPRecycleBinUtility.GetRecycleBinItems(this, null, query);
	}

	private static bool EnablePagedGroupQueries(SPContentDatabase db)
	{
		return db.SupportsPagedGroupQueries;
	}

	internal static List<ScopeInfo> GetWebAndListIdsForPrincipal(Guid siteID, int principalId, SqlSession session, ref bool hasRoleAssignmentAtRootWeb)
	{
		List<ScopeInfo> list = new List<ScopeInfo>();
		using (SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_SecGetWebAndListIdsForPrincipal(siteID, principalId, 50L))
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
			}
			if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					ScopeInfo scopeInfo = new ScopeInfo();
					scopeInfo.WebId = sqlDataReader.GetGuid(0);
					if (DBNull.Value != sqlDataReader[1])
					{
						scopeInfo.ListId = sqlDataReader.GetGuid(1);
					}
					list.Add(scopeInfo);
				}
			}
		}
		return list;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetXml(XmlTextWriter w, bool fEnumerate, SPChangeToken changeToken)
	{
		if (!SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") && IsSiteMaster)
		{
			ULS.SendTraceTag(24949849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The site with ID {0} is a site master, should not be crawled. Send empty xml.", ID.ToString("B"));
			if (!SPKillSwitch.IsActivated(SendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
			{
				w.WriteStartElement("DoNotCrawl");
				w.WriteEndElement();
				return;
			}
			throw new SPException("The site is set with NoCrawl = true, should not be crawled.", -2130575225);
		}
		w.WriteStartElement("Site");
		w.WriteStartElement("Metadata");
		w.WriteAttributeString("SiteSubscriptionId", ((SiteSubscription != null) ? ((Guid)SiteSubscription.Id) : Guid.Empty).ToString());
		DateTime dateTime = ((DateTime.Compare(LastContentModifiedDate, LastSecurityModifiedDate) > 0) ? LastContentModifiedDate : LastSecurityModifiedDate);
		w.WriteAttributeString("URL", Url);
		w.WriteAttributeString("ID", ID.ToString("B"));
		w.WriteAttributeString("LastModified", dateTime.ToString("u"));
		w.WriteAttributeString("ContentDatabaseId", ContentDatabase.Id.ToString("B"));
		w.WriteAttributeString("WebApplicationId", WebApplication.Id.ToString("B"));
		SPWeb rootWeb = RootWeb;
		w.WriteAttributeString("PortalURL", rootWeb.PortalUrl);
		w.WriteAttributeString("UserProfileGUID", RootWeb.Properties["urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID"]);
		w.WriteAttributeString("RootWebId", RootWeb.ID.ToString("B"));
		w.WriteAttributeString("ChangeId", (changeToken != null) ? changeToken.ToString() : CurrentChangeToken.ToString());
		w.WriteAttributeString("SiteTemplate", rootWeb.WebTemplate);
		w.WriteAttributeString("SiteTemplateId", rootWeb.WebTemplateId.ToString(CultureInfo.InvariantCulture));
		if (rootWeb.AllProperties != null && rootWeb.AllProperties.ContainsKey("GroupId"))
		{
			string value = (string)rootWeb.AllProperties["GroupId"];
			w.WriteAttributeString("GroupId", value);
		}
		w.WriteAttributeString("ShareByEmailEnabled", ShareByEmailEnabled.ToString());
		w.WriteAttributeString("DomainList", GetDomainList());
		if (RestrictedToRegion.HasValue)
		{
			w.WriteAttributeString("RestrictedToRegion", RestrictedToRegion.Value.ToString());
		}
		w.WriteAttributeString("ComplianceAttribute", ComplianceAttribute);
		if (HubSiteId != Guid.Empty)
		{
			w.WriteAttributeString("DepartmentId", HubSiteId.ToString("B"));
		}
		w.WriteAttributeString("IsHubSite", IsHubSite.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(GeoLocation))
		{
			w.WriteAttributeString("GeoLocation", GeoLocation);
		}
		w.WriteAttributeString("NoIndex", (IsSiteMaster || RootWebTemplateId == (SPWebTemplate.WebTemplate)10043).ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("CRC", GetCRC().ToString());
		w.WriteEndElement();
		if (EnablePagedGroupQueries(rootWeb.Site.ContentDatabase))
		{
			GetPagedSiteGroupsXml(w, rootWeb);
		}
		else
		{
			GetSiteGroupsXml(w, rootWeb);
		}
		if (fEnumerate)
		{
			rootWeb.Search_GetXml(w, fEnumerate: true);
		}
		w.WriteEndElement();
	}

	private string GetDomainList()
	{
		if (!RestrictedDomainEnabled)
		{
			return "domain_allow:ALL";
		}
		if (!string.IsNullOrEmpty(AllowList))
		{
			return "domain_allow:" + AllowList;
		}
		if (!string.IsNullOrEmpty(DenyList))
		{
			return "domain_deny:" + DenyList;
		}
		return "domain_deny:ALL";
	}

	private static void GetSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
	{
		writer.WriteStartElement("Groups");
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetAllGroupsAndMembershipInfo(spWeb.Site.ID))
		{
			using SqlDataReader sqlDataReader = spWeb.Site.SqlSession.ExecuteReader(sPSqlCommand);
			Dictionary<int, GroupInfo> dictionary = new Dictionary<int, GroupInfo>();
			while (sqlDataReader.Read())
			{
				int num = 0;
				GroupInfo groupInfo = new GroupInfo();
				groupInfo.ID = sqlDataReader.GetInt32(num++);
				groupInfo.Name = sqlDataReader.GetString(num++);
				groupInfo.Description = (sqlDataReader.IsDBNull(num) ? string.Empty : sqlDataReader.GetString(num));
				num++;
				groupInfo.OwnerId = sqlDataReader.GetInt32(num++);
				groupInfo.OwnerIsUser = sqlDataReader.GetBoolean(num++);
				dictionary[groupInfo.ID] = groupInfo;
			}
			sqlDataReader.NextResult();
			int num2 = -1;
			while (sqlDataReader.Read())
			{
				int num3 = 0;
				int @int = sqlDataReader.GetInt32(num3++);
				if (@int < 0 || !dictionary.ContainsKey(@int))
				{
					continue;
				}
				if (@int != num2)
				{
					if (num2 != -1)
					{
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					writer.WriteStartElement("Group");
					GroupInfo groupInfo2 = dictionary[@int];
					SPGroup.WriteGroupXml(writer, groupInfo2.ID, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
					writer.WriteStartElement("Users");
					groupInfo2.Processed = true;
				}
				int int2 = sqlDataReader.GetInt32(num3++);
				byte[] array = (byte[])sqlDataReader[num3++];
				string name = sqlDataReader.GetString(num3++);
				string loginName = sqlDataReader.GetString(num3++);
				string email = sqlDataReader.GetString(num3++);
				string notes = sqlDataReader.GetString(num3++);
				bool boolean = sqlDataReader.GetBoolean(num3++);
				bool boolean2 = sqlDataReader.GetBoolean(num3++);
				int int3 = sqlDataReader.GetInt32(num3++);
				string stringSidFromRawSid = SPUser.GetStringSidFromRawSid(loginName, array);
				SPUser.WriteUserXml(writer, int2, stringSidFromRawSid, array, name, loginName, email, notes, boolean, boolean2, int3);
				num2 = @int;
			}
			if (num2 != -1)
			{
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			foreach (GroupInfo value in dictionary.Values)
			{
				if (!value.Processed)
				{
					writer.WriteStartElement("Group");
					SPGroup.WriteGroupXml(writer, value.ID, value.Name, value.Description, value.OwnerId, value.OwnerIsUser);
					writer.WriteStartElement("Users");
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
			}
		}
		writer.WriteEndElement();
	}

	private static bool GetPagedSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
	{
		if (spWeb == null || !spWeb.UserIsSiteAuditor)
		{
			throw new UnauthorizedAccessException();
		}
		writer.WriteStartElement("Groups");
		Dictionary<int, GroupProcessingState> dictionary = new Dictionary<int, GroupProcessingState>();
		SPGroupQuery sPGroupQuery = new SPGroupQuery(spWeb.Site);
		SPGroupInfoCollection sPGroupInfoCollection = sPGroupQuery.Execute();
		foreach (SPGroupInfo item in sPGroupInfoCollection)
		{
			dictionary[item.Id] = new GroupProcessingState(item);
		}
		int num = -1;
		SPGroupMembershipQuery sPGroupMembershipQuery = new SPGroupMembershipQuery(spWeb.Site);
		SPGroupMembershipInfoCollection sPGroupMembershipInfoCollection = sPGroupMembershipQuery.Execute();
		foreach (SPGroupMembershipInfo item2 in sPGroupMembershipInfoCollection)
		{
			if (item2.GroupId < 0 || !dictionary.ContainsKey(item2.GroupId))
			{
				continue;
			}
			if (item2.GroupId != num)
			{
				if (num != -1)
				{
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
				writer.WriteStartElement("Group");
				GroupProcessingState groupProcessingState = dictionary[item2.GroupId];
				SPGroupInfo groupInfo = groupProcessingState.GroupInfo;
				SPGroup.WriteGroupXml(writer, groupInfo.Id, groupInfo.Name, groupInfo.Description, groupInfo.OwnerId, groupInfo.OwnerIsUser);
				writer.WriteStartElement("Users");
				groupProcessingState.Processed = true;
			}
			SPUser.WriteUserXml(writer, item2.Id, item2.StrSid, item2.Sid, item2.Name, item2.LoginName, item2.Email, item2.Notes, item2.IsSiteAdmin, item2.IsDomainGroup, item2.Flags);
			num = item2.GroupId;
		}
		if (num != -1)
		{
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
		foreach (GroupProcessingState value in dictionary.Values)
		{
			if (!value.Processed)
			{
				writer.WriteStartElement("Group");
				SPGroupInfo groupInfo2 = value.GroupInfo;
				SPGroup.WriteGroupXml(writer, groupInfo2.Id, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
				writer.WriteStartElement("Users");
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
		return true;
	}

	public SPChangeCollection GetChanges()
	{
		return GetChanges(new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true));
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
	{
		return GetChanges(changeToken, changeTokenEnd, ignoreStartNotFoundError: false, 1000L, includeInternalSecurityPolicyChanges: false);
	}

	internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit, bool includeInternalSecurityPolicyChanges)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		sPChangeQuery.ChangeTokenEnd = changeTokenEnd;
		sPChangeQuery.IgnoreStartTokenNotFoundError = ignoreStartNotFoundError;
		sPChangeQuery.FetchLimit = fetchLimit;
		sPChangeQuery.IncludeInternalSecurityPolicyChanges = includeInternalSecurityPolicyChanges;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	[ClientCallable]
	public SPChangeCollection GetChanges(SPChangeQuery query)
	{
		return new SPChangeCollection(this, query);
	}

	internal void LogChange(SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o)
	{
		LogChange(type, o, null, null, null, null, null, null);
	}

	internal void LogChange(SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o, SPWeb web, SPList list, int? int0, Guid? guid0, Guid? docId, string strFullUrl)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_LogChange(ID, web?.ID, list?.ID, null, docId, guid0, int0, strFullUrl, (int)type, (int)o, null, null, null, null, null, SPSecurity.GetCurrentThreadUserLoginFallbackToEnvironment(), false);
		if (!ContentDatabase.SupportsActivities && sPSqlCommand.Parameters.Contains("@bLogActivity"))
		{
			sPSqlCommand.Parameters.RemoveAt("@bLogActivity");
		}
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal SPWorkItemCollection GetActiveWorkItems(Guid workItemType)
	{
		return new SPWorkItemCollection(this, workItemType);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId)
	{
		return AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff: true);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
	{
		return AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, Guid.Empty, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
	{
		return AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff, noAdminCheck: false);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid? gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid? gItemGuid, Guid? gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid? gProcessingId, bool useExponentialRetryBackOff, bool noAdminCheck)
	{
		return AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff, noAdminCheck, SPAddWorkItemFlags.None);
	}

	internal Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid? gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid? gItemGuid, Guid? gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid? gProcessingId, bool useExponentialRetryBackOff, bool noAdminCheck, SPAddWorkItemFlags addWorkItemFlags)
	{
		try
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Demand();
		}
		catch (SecurityException inner)
		{
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem"), inner);
		}
		if (!noAdminCheck && !RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem"));
		}
		if (gWorkItemType == SPWorkflowGUIDs.WorkItemHostType)
		{
			throw new NotSupportedException();
		}
		if (gWorkItemId == Guid.Empty)
		{
			gWorkItemId = Guid.NewGuid();
		}
		if (addWorkItemFlags != SPAddWorkItemFlags.None && SPKillSwitch.IsActivated(s_guidAddWorkItemUnique, "12/11/2017", "SNAP_AddWorkItemUnique"))
		{
			ULS.SendTraceTag(33855501u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddWorkItem: addWorkItemFlags specified but has been disabled by killswitch.");
			addWorkItemFlags = SPAddWorkItemFlags.None;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, ProcessingId: gProcessingId, SiteId: ID, ParentId: gParentId.ToByteArray(), UserId: nUserId, WebId: gWebId.HasValue ? gWebId.Value.ToByteArray() : null, ItemGuid: gItemGuid.HasValue ? gItemGuid.Value.ToByteArray() : null, BatchId: gBatchId.HasValue ? gBatchId.Value.ToByteArray() : null, BinaryPayload: rgbBinaryPayload, TextPayload: strTextPayload, ExponentialRetryBackOff: useExponentialRetryBackOff, ItemId: nItemId, AutoDeleteOld: null, AddWorkItemFlags: (int)addWorkItemFlags);
		if (!ContentDatabase.SupportsAddWorkItemFlags && sPSqlCommand.Parameters.Contains("@AddWorkItemFlags"))
		{
			sPSqlCommand.Parameters.RemoveAt("@AddWorkItemFlags");
		}
		SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new SPException("Unable to add WorkItem");
		}
		return gWorkItemId;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
	{
		if (workItems == null)
		{
			throw new ArgumentNullException("workItems");
		}
		pdwColCount = 0u;
		pdwRowCount = 0u;
		pvarWorkItems = null;
		try
		{
			GetWorkItemsNoCatch(workItems, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959541617u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error getting work items for site {0}. {1}", Url, ex.Message);
		}
	}

	internal void GetWorkItemsNoCatch(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
	{
		pdwColCount = 0u;
		pdwRowCount = 0u;
		pvarWorkItems = null;
		SPRequest request = Request;
		Guid pWorkItemType = workItems.WorkItemType;
		Guid pBatchId = workItems.DefaultBatchId;
		if (workItems.GetAllWorkItems)
		{
			Guid pParentId = workItems.ParentId;
			request.GetWorkItemsAsSafeArray(Url, ref pParentId, ref pWorkItemType, ref pBatchId, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}
		else
		{
			request.GetRunnableWorkItemsAsSafeArray(workItems.ProcessingId, Url, ref pWorkItemType, ref pBatchId, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, SPWebService.ContentService.WorkItemEventDeliveryThrottle, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		ContentDatabase.GetWorkItemsForUser(workItems, ID, userId, out dwColCount, out dwRowCount, out varWorkItems);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		if (string.IsNullOrEmpty(textPayload))
		{
			throw new ArgumentNullException("textPayload");
		}
		ContentDatabase.GetWorkItemsWithPayload(workItems, ID, userId, subType, textPayload, out dwColCount, out dwRowCount, out varWorkItems);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		if (string.IsNullOrEmpty(textPayload))
		{
			throw new ArgumentNullException("textPayload");
		}
		ContentDatabase.GetWorkItemsWithPayload(workItems, ID, userId, subType, textPayload, getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPWorkItemCollection EnsureRunnableWorkItemExists(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid gWebId, Guid gParentId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, bool useExponentialRetryBackOff, out bool isNewWorkItem, string strUniquePayloadId = null, params Guid[] workItemTypes)
	{
		SPWorkItemCollection sPWorkItemCollection = null;
		isNewWorkItem = false;
		Guid guid = Guid.NewGuid();
		string text = ((ContentDatabase != null && ContentDatabase.Name != null) ? ContentDatabase.Name : "<unknown-DB>");
		if (gWorkItemId == Guid.Empty)
		{
			gWorkItemId = Guid.NewGuid();
		}
		if (SPKillSwitch.IsActivated(UseUniquePayloadIdKillSwitch, "3/8/2017", "UniquePayloadId"))
		{
			strUniquePayloadId = null;
		}
		else if (string.IsNullOrEmpty(strUniquePayloadId) || string.IsNullOrWhiteSpace(strUniquePayloadId))
		{
			strUniquePayloadId = null;
		}
		else if (strUniquePayloadId.Length >= 400)
		{
			throw new ArgumentException("strUniqueId is longer than " + 400);
		}
		if (workItemTypes == null)
		{
			throw new ArgumentNullException("workItemTypes");
		}
		if (workItemTypes.Length < 1 || workItemTypes.Length > 3)
		{
			throw new ArgumentOutOfRangeException("workItemTypes");
		}
		if (workItemTypes.Length != 3)
		{
			ULS.SendTraceTag(18669859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "EnsureRunnableWorkItemExists: workItemTypes length is unusual: {0} for payload {1}", workItemTypes.Length, strTextPayload);
		}
		Guid value = ((workItemTypes.Length > 0) ? workItemTypes[0] : Guid.Empty);
		Guid value2 = ((workItemTypes.Length > 1) ? workItemTypes[1] : Guid.Empty);
		Guid value3 = ((workItemTypes.Length > 2) ? workItemTypes[2] : Guid.Empty);
		ULS.SendTraceTag(18669888u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureRunnableWorkItemExists: Enter:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text);
		try
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Demand();
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(18907148u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: No FullTrust Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}': Exception '{11}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text, ex.ToString());
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem"), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(41437395u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: No FullTrust Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}': Exception '{11}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text, ex2.ToString());
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem"), ex2);
		}
		ULSTraceLevel level = ULSTraceLevel.Medium;
		if (!RootWeb.CurrentUser.IsSiteAdmin)
		{
			ULS.SendTraceTag(18907149u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: Not SiteAdmin Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}', RootWeb.Title '{11}', CurrentUser.LoginName '{12}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text, RootWeb.Title, RootWeb.CurrentUser.LoginName);
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem"));
		}
		if (gWorkItemType == SPWorkflowGUIDs.WorkItemHostType)
		{
			throw new NotSupportedException();
		}
		ULS.SendTraceTag(41437396u, ULSCat.msoulscat_WSS_Database, level, "EnsureRunnableWorkItemExists: Security Checks Passed:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text);
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddAndGetRunnableWorkItem(guid, gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, ID, gParentId.ToByteArray(), nUserId, gWebId.ToByteArray(), rgbBinaryPayload, strTextPayload, value, value2, value3, useExponentialRetryBackOff ? true : false, strUniquePayloadId);
			if (!ContentDatabase.SupportsProcessingIdParamForAddAndGetRunnableWorkItems)
			{
				SqlParameterCollection parameters = sPSqlCommand.Parameters;
				if (parameters.Contains("@ProcessingId"))
				{
					parameters.RemoveAt("@ProcessingId");
				}
			}
			if (!ContentDatabase.SupportsScheduledWorkItemsUniquePayloadId)
			{
				SqlParameterCollection parameters2 = sPSqlCommand.Parameters;
				if (parameters2.Contains("@UniquePayloadId"))
				{
					parameters2.RemoveAt("@UniquePayloadId");
				}
			}
			sPSqlCommand.CommandTimeout = 300;
			SqlSession sqlSession = SqlSession;
			CommandBehavior behavior = CommandBehavior.Default;
			int num = 0;
			int num2 = 16;
			int colCount = 0;
			object[,] array = null;
			if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > sPSqlCommand.CommandTimeout)
			{
				sqlSession = new SqlSession(sqlSession);
				sqlSession.MinimumCommandTimeout = sPSqlCommand.CommandTimeout;
				behavior = CommandBehavior.CloseConnection;
			}
			ULS.SendTraceTag(41437397u, ULSCat.msoulscat_WSS_Database, level, "EnsureRunnableWorkItemExists: Before ExecuteReader:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text);
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, behavior))
			{
				int num3 = 0;
				ArrayList arrayList = new ArrayList();
				num = 0;
				while (sqlDataReader.Read())
				{
					object[] array2 = new object[num2];
					colCount = sqlDataReader.GetValues(array2);
					arrayList.Add(array2);
					num++;
				}
				ULS.SendTraceTag(41437398u, ULSCat.msoulscat_WSS_Database, level, "EnsureRunnableWorkItemExists: Before filling up workItemData:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}', rowCount '{11}'.", gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, ID, strTextPayload, text, num);
				array = new object[num2, num];
				IEnumerator enumerator = arrayList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object[] array3 = (object[])enumerator.Current;
					for (int i = 0; i < num2; i++)
					{
						array[i, num3] = array3[i];
					}
					num3++;
				}
			}
			if (num > 0)
			{
				try
				{
					sPWorkItemCollection = new SPWorkItemCollection(this, gWorkItemType, guid, nUserId, gWorkItemSubType, strTextPayload, array, colCount, num);
					if (sPWorkItemCollection != null && sPWorkItemCollection.Count > 0 && sPWorkItemCollection[0] != null)
					{
						ULS.SendTraceTag(18669891u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Enqueued and Dequeued WorkItemId '{1}' successfully, with InternalState '{2}' for UserId '{3}' on Site '{4}' with textPayload '{5}', dbName '{6}'.", sPWorkItemCollection[0].Type.ToString(), sPWorkItemCollection[0].Id.ToString(), sPWorkItemCollection[0].InternalState.ToString(), sPWorkItemCollection[0].UserId, sPWorkItemCollection[0].SiteId, sPWorkItemCollection[0].TextPayload, text);
						isNewWorkItem = sPWorkItemCollection[0].Id == gWorkItemId;
						return sPWorkItemCollection;
					}
					ULS.SendTraceTag(18669892u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': SPWorkItemCollection failed to get created, rowCount '{5}': will failover to BOT after 20 minutes!", gWorkItemType.ToString(), nUserId, ID, strTextPayload, text, num);
					return null;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(18669893u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': Exception '{5}'.", gWorkItemType.ToString(), nUserId, ID, strTextPayload, text, ex3.ToString());
					sPWorkItemCollection = null;
					throw;
				}
			}
			ULS.SendTraceTag(18669894u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': sproc returned no rows, so assuming work is already in progress.", gWorkItemType.ToString(), nUserId, ID, strTextPayload, text);
			sPWorkItemCollection = null;
			return null;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(18669895u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': Exception '{5}'.", gWorkItemType.ToString(), nUserId, ID, strTextPayload, text, ex4.ToString());
			sPWorkItemCollection = null;
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RecalculateStorageUsed()
	{
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			Request.RecalculateSiteDiskUsed(Url);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RecalculateStorageMetrics()
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new UnauthorizedAccessException();
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RecalculateStorageMetricsForSite(ID);
		sPSqlCommand.CommandTimeout = 0;
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal void RecalculateThicketEnabledState()
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new UnauthorizedAccessException();
		}
		if (!ContentDatabase.SupportsRecalculateThickets)
		{
			throw new NotSupportedException();
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RecalculateThicketEnabledState(ID);
		sPSqlCommand.CommandTimeout = 0;
		SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 1:
			ULS.SendTraceTag(17647777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RecalculateThicketEnabledState: At least one thicket found for SiteId: {0}", ID);
			break;
		default:
			ULS.SendTraceTag(17647778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RecalculateThicketEnabledState: this should not be happening. SiteId: {0}, Return: {1}", ID, sPSqlCommand.ReturnValue);
			break;
		case 0:
			break;
		}
	}

	private SPRequest GetSPRequest()
	{
		SPRequest sPRequest = SPGlobal.CreateSPRequestAndSetIdentity(this, string.Format(CultureInfo.InvariantCulture, "SPSite: {0}", new object[1] { DefaultPageUrl }), !m_bAdministratorOperationMode, DefaultPageUrl, m_bAdministratorOperationMode, m_UserToken, m_appPrincipalToken, m_UserName, IgnoreTokenTimeout, m_bAsAnonymous);
		PreinitializeServer(sPRequest);
		return sPRequest;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public bool DoesUserHavePermissions(SPReusableAcl acl, SPBasePermissions permissionMask)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		return (acl.GetEffectiveRightsForCurrentUser(RootWeb.Request, RootWeb.DefaultUrl) & permissionMask) == permissionMask;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public bool DoesUserHavePermissions(SPReusableAcl acl, SPBasePermissions permissionMask, SPWeb web)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return (acl.GetEffectiveRightsForCurrentUser(web.Request, web.DefaultUrl) & permissionMask) == permissionMask;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPBasePermissions GetEffectiveRightsForAcl(SPReusableAcl acl)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		return acl.GetEffectiveRightsForCurrentUser(RootWeb.Request, RootWeb.DefaultUrl);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPBasePermissions GetEffectiveRightsForAcl(SPReusableAcl acl, SPWeb web)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return acl.GetEffectiveRightsForCurrentUser(web.Request, web.DefaultUrl);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPReusableAcl GetReusableAclForScope(Guid scopeId)
	{
		return new SPReusableAcl(Request, DefaultPageUrl, scopeId, requirePermissionCheck: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public IDictionary<Guid, SPReusableAcl> GetAllReusableAcls()
	{
		return SPReusableAcl.GetAllReusableAclsForSite(this, 10000);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public IDictionary<Guid, SPReusableAcl> GetAllReusableAcls(int maximumNumberToFetch)
	{
		return SPReusableAcl.GetAllReusableAclsForSite(this, maximumNumberToFetch);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void CheckForPermissions(SPReusableAcl acl, SPBasePermissions permissionMask)
	{
		if (!DoesUserHavePermissions(acl, permissionMask))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public static Uri LookupUriInRemoteFarm(SPFarm farm, Guid id, SPUrlZone zone)
	{
		using SPSite sPSite = new SPSite(id, farm, zone);
		return sPSite.m_OriginalUri;
	}

	private static void GetPropertiesForAppWebs(SPSite site1, string web1Url, string web2Url, out Guid webId1, out Guid webId2, out bool webIsAppWeb1, out bool webIsAppWeb2, out string applicationWebDomainId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebPropertiesForValidateDomainCheck(site1.ID, web1Url, web2Url);
		using (SqlDataReader sqlDataReader = site1.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException("Error in proc_GetWebPropertiesForAppWebs, no rowset returned.");
			}
			webId1 = (Guid)sqlDataReader[0];
			webId2 = (Guid)sqlDataReader[1];
			webIsAppWeb1 = sqlDataReader.GetBoolean(2);
			webIsAppWeb2 = sqlDataReader.GetBoolean(3);
			applicationWebDomainId = sqlDataReader[4].ToString();
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetWebPropertiesForAppWebs", sPSqlCommand.ReturnValue));
		}
	}

	internal void ValidateContextDomainCompatibility()
	{
		if (!ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, Url))
		{
			throw new InvalidOperationException();
		}
	}

	public static bool ValidateDomainCompatibility(string site1Url, string site2Url)
	{
		ULS.SendTraceTag(1635149422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating domain compatibility for {0} and {1}", site1Url, site2Url);
		if (string.IsNullOrEmpty(site1Url))
		{
			throw new ArgumentNullException("site1Url");
		}
		if (string.IsNullOrEmpty(site2Url))
		{
			throw new ArgumentNullException("site2Url");
		}
		try
		{
			using SPSite site = new SPSite(site1Url);
			try
			{
				using SPSite site2 = new SPSite(site2Url);
				ULS.SendTraceTag(963983152u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0} and {1} are sites within the farm.", site1Url, site2Url);
				return ValidateDomainCompatibility(site, site2);
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(963983160u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Uri {0} is invalid.  Could not validate domain compatibility.", site2Url);
				throw;
			}
			catch
			{
				ULS.SendTraceTag(1635149428u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not open {0} to check domain compatibility.", site2Url);
				return false;
			}
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(963983161u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Uri {0} is invalid.  Could not validate domain compatibility.", site1Url);
			throw;
		}
		catch
		{
			ULS.SendTraceTag(1635149429u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not open {0} to check domain compatibility.", site1Url);
			return false;
		}
	}

	public static bool ValidateDomainCompatibility(SPSite site1, SPSite site2)
	{
		if (site1 == null)
		{
			throw new ArgumentNullException("site1");
		}
		if (site2 == null)
		{
			throw new ArgumentNullException("site2");
		}
		ULS.SendTraceTag(846083192u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: Validating domain compatibility for {0} and {1}", site1.Url, site2.Url);
		if (site1.ID == site2.ID)
		{
			ULS.SendTraceTag(963983201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} is identical to {1}.  Domain compatibility verified.", site1.Url, site2.Url);
			return ValidateAppHostHeaderDomainCompatibility(site1, site2);
		}
		if (site1.SiteSubscription != null || site2.SiteSubscription != null)
		{
			if (site1.SiteSubscription == null || site2.SiteSubscription == null)
			{
				ULS.SendTraceTag(963983204u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are not both members of a site subscription.  Their domains cannot be compatible.", site1.Url, site2.Url);
				return false;
			}
			if (site1.SiteSubscription.Id != site2.SiteSubscription.Id)
			{
				ULS.SendTraceTag(963983203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are not members of the same site subscription.  Their domains cannot be compatible.", site1.Url, site2.Url);
				return false;
			}
		}
		if (site1.HostHeaderIsSiteName && site2.HostHeaderIsSiteName)
		{
			ULS.SendTraceTag(963983205u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are both host header sites.", site1.Url, site2.Url);
			Uri site1Url = new Uri(site1.ServerUrl);
			Uri site2Url = new Uri(site2.ServerUrl);
			return ValidateHostHeaderDomainCompatibility(site1Url, site2Url, "SharePointFileLoader.ValidateDomainCompatibility: ");
		}
		if (site1.WebApplication.Id == site2.WebApplication.Id)
		{
			ULS.SendTraceTag(846083193u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} is in the same web application as {1}.", site1.Url, site2.Url);
			if (!site1.HostHeaderIsSiteName && !site2.HostHeaderIsSiteName)
			{
				ULS.SendTraceTag(846083639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are typical sites in the same web application.  Domain compatibility verified.", site1.Url, site2.Url);
				return true;
			}
		}
		else
		{
			ULS.SendTraceTag(963983206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} do not match any of the top level compatibility criteria, so further validation will be skipped.  The sites are not both members of a site subscription.  The sites are not both host header sites.  The sites are not both typical sites in the same web application.  Their domains cannot be compatible.", site1.Url, site2.Url);
		}
		return false;
	}

	private static bool ValidateAppHostHeaderDomainCompatibility(SPSite site1, SPSite site2)
	{
		bool flag = false;
		string appSiteDomainPrefix = null;
		string appSiteDomainPrefix2 = null;
		string appWebDomainId = null;
		string appWebDomainId2 = null;
		bool flag2 = Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl4(site1.OriginalUri, ref appSiteDomainPrefix, ref appWebDomainId);
		bool flag3 = Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl4(site2.OriginalUri, ref appSiteDomainPrefix2, ref appWebDomainId2);
		if ((flag2 && !flag3) || (!flag2 && flag3))
		{
			return false;
		}
		GetPropertiesForAppWebs(site1, Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(site1.OriginalUri.AbsolutePath, allowHashParameter: false), withFolderUrlSupport: true), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(site2.OriginalUri.AbsolutePath, allowHashParameter: false), withFolderUrlSupport: true), out var webId, out var webId2, out var webIsAppWeb, out var webIsAppWeb2, out var applicationWebDomainId);
		if (flag2 && flag3)
		{
			if (string.Equals(appWebDomainId, appWebDomainId2, StringComparison.OrdinalIgnoreCase))
			{
				if (webIsAppWeb && webIsAppWeb2 && webId == webId2 && string.Equals(appWebDomainId, applicationWebDomainId, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return false;
			}
			return false;
		}
		if (!webIsAppWeb && !webIsAppWeb2)
		{
			return true;
		}
		if (webId == webId2)
		{
			return true;
		}
		return false;
	}

	private static bool ValidateHostHeaderDomainCompatibility(Uri site1Url, Uri site2Url, string logEntryHeader)
	{
		if (null == site1Url)
		{
			throw new ArgumentNullException("site1Url");
		}
		if (null == site2Url)
		{
			throw new ArgumentNullException("site2Url");
		}
		if (string.IsNullOrEmpty(logEntryHeader))
		{
			logEntryHeader = string.Empty;
		}
		Uri uri = SPAlternateUrl.Canonicalize(site1Url);
		Uri uri2 = SPAlternateUrl.Canonicalize(site2Url);
		if (string.Equals(uri.Host, uri2.Host, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(963983207u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have the same hostname.", logEntryHeader, site1Url.ToString(), site2Url.ToString());
			if (uri.Port == uri2.Port)
			{
				ULS.SendTraceTag(963983208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have the same port.  Domain compatibility verified.", logEntryHeader, site1Url.ToString(), site2Url.ToString());
				return true;
			}
			if ((80 == uri.Port || 443 == uri.Port) && (80 == uri2.Port || 443 == uri2.Port))
			{
				ULS.SendTraceTag(963983209u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have compatible ports.  Domain compatibility verified.", logEntryHeader, site1Url.ToString(), site2Url.ToString());
				return true;
			}
		}
		else
		{
			ULS.SendTraceTag(963983210u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} do not have the same hostname.  Their domains cannot be compatible.", logEntryHeader, site1Url.ToString(), site2Url.ToString());
		}
		return false;
	}

	private void AuditRestrictedDomainEnabledUpdate(bool oldRestrictedDomainEnabled, bool newRestrictedDomainEnabled)
	{
		if (SPAuditLog.Enabled)
		{
			if (oldRestrictedDomainEnabled == newRestrictedDomainEnabled)
			{
				ULS.SendTraceTag(20308690u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditRestrictedDomainEnabledUpdate: Skip auditing due to no change on allow/deny restricted mode at site. OldValue: '{0}'. NewValue: '{1}'.", oldRestrictedDomainEnabled, newRestrictedDomainEnabled);
			}
			else
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.SharingDomainRestrictionMode, oldRestrictedDomainEnabled, newRestrictedDomainEnabled, BoolPolicyDecorator);
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, sPAuditContext);
			}
		}
	}

	private void AuditAuthZenPolicyUpdate(bool oldValue, bool newValue, string auditPolicy, SharePointAuditOperation operation)
	{
		if (SPAuditLog.Enabled)
		{
			if (oldValue == newValue)
			{
				ULS.SendTraceTag(23474710u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Skip auditing due to no change on {0} at site. OldValue: '{1}'. NewValue: '{2}'.", auditPolicy, oldValue, newValue);
			}
			else
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(auditPolicy, oldValue, newValue, BoolPolicyDecorator);
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(operation, this, sPAuditContext);
			}
		}
	}

	private void AuditAllowDenyDomainListUpdate(string oldAllowList, string newAllowList, string oldDenyList, string newDenyList)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		bool flag = string.Equals(oldAllowList, newAllowList, StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(oldDenyList, newDenyList, StringComparison.OrdinalIgnoreCase);
		if (flag && flag2)
		{
			ULS.SendTraceTag(20308692u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAllowDenyDomainListUpdate: Skip auditing allow/deny list due to no change. OldValue for allow list: '{0}'. NewValue for allow list: '{1}'. OldValue for deny list: '{2}'. NewValue for deny list: '{3}'.", oldAllowList, newAllowList, oldDenyList, newDenyList);
			return;
		}
		SPAuditContext sPAuditContext = new SPAuditContext();
		if (!flag)
		{
			sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.AllowDomainList, oldAllowList, newAllowList);
		}
		if (!flag2)
		{
			sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.DenyDomainList, oldDenyList, newDenyList);
		}
		sPAuditContext.SetCurrentUserAsOriginatingUser();
		SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, sPAuditContext);
	}

	internal void SetHostHeaderSiteScheme(SPHostHeaderSiteUriScheme uriScheme, bool requireFarmAdmin)
	{
		if (!HostHeaderIsSiteName)
		{
			throw new NotSupportedException();
		}
		if (requireFarmAdmin && !WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new UnauthorizedAccessException();
		}
		SPHostHeaderSiteUri.ValidateUriScheme(uriScheme);
		ULS.SendTraceTag(294990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting the scheme for host header site '{0}' to '{1}'.", Url, SPHostHeaderSiteUri.GetSchemeString(uriScheme));
		BitField bitFlags = ~BitField.Invalid;
		if (SPHostHeaderSiteUriScheme.Https == uriScheme)
		{
			bitFlags = BitField.httpsHostHeaderSiteUrlScheme;
		}
		SaveFlags(bitFlags, BitField.httpsHostHeaderSiteUrlScheme, requireFarmAdmin);
		m_bitField = BitField.Invalid;
	}

	public void Rename(Uri newUri)
	{
		Rename(newUri, skipSiteMapUpdate: false);
	}

	public void Rename(Uri newUri, bool skipSiteMapUpdate)
	{
		Rename(newUri, skipSiteMapUpdate, skipFailures: false);
	}

	internal void Rename(Uri newUri, bool skipSiteMapUpdate, bool skipFailures)
	{
		using (new SPMonitoredScope("SPSite Rename", TraceSeverity.Medium))
		{
			ULS.SendTraceTag(25264977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start SPSite.Rename, Current URL: {0} Target URL: {1}", Url, newUri.AbsoluteUri);
			IList<SiteRenameInfo> list = new List<SiteRenameInfo>();
			List<SPSiteUrl> list2 = null;
			List<SPSiteUrl> list3 = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				if (ContentDatabase.IsAttachedToFarm)
				{
					flag3 = SPAlternateUrl.LookupCore(newUri, WebApplication.Farm) == null;
					flag = !HostHeaderIsSiteName && flag3;
					flag2 = HostHeaderIsSiteName && !flag3;
				}
			}
			catch
			{
			}
			if ((flag || flag2) && !ContentDatabase.SupportsHostHeaderConversion)
			{
				throw new NotSupportedException(SPResource.GetString("UnsupportedHostHeaderRename", "16.0.16.0"));
			}
			try
			{
				SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(ID, WebApplication.Farm);
				if (sPSiteLookupInfo == null)
				{
					throw new ArgumentException(SPResource.GetString("SiteRenameSiteNotFound", ID.ToString()));
				}
				newUri = new Uri(newUri.ToString().TrimEnd('/'), UriKind.Absolute);
				bool flag4 = !SPKillSwitch.IsActivated(FastRenameHostHeaderKillSwitch, "10/21/2016", "FastRenameHostHeader") && ContentDatabase.SupportsUpdateSiteHostHeader && PrimaryUri.Scheme == newUri.Scheme && HostHeaderIsSiteName && flag3 && ServerRelativeUrl == "/" && newUri.AbsolutePath == "/" && SafeSubScriptionId != Guid.Empty;
				bool flag5 = false;
				if (flag4)
				{
					ULS.SendTraceTag(20755092u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site rename is only changing a site's host header, attempting to use bulk API; Current URL: {0} Target URL: {1}", Url, newUri.AbsoluteUri);
					flag5 = TryRenameHostHeader(newUri, skipSiteMapUpdate, skipFailures);
				}
				if (flag4 && flag5)
				{
					return;
				}
				IList<SiteRenameInfo> sitesToRename = GetSitesToRename(newUri, sPSiteLookupInfo);
				if (flag2 && sitesToRename.Count > 1)
				{
					throw new NotSupportedException(SPResource.GetString("HostHeaderRenameSupportsOnlyOne"));
				}
				foreach (SiteRenameInfo item in sitesToRename)
				{
					using SPSite sPSite = new SPSite(item.SiteId);
					sPSite.ValidateRename(item.NewUri, item.CurrentUri, flag3, AllowRenameIgnoreLockState);
				}
				if ((flag3 || HostHeaderIsSiteName) && (!(ServerRelativeUrl == "/") || !(newUri.AbsolutePath == "/")))
				{
					Uri uri = SPAlternateUrl.Canonicalize(new Uri(Url));
					Uri uri2 = SPAlternateUrl.Canonicalize(newUri);
					if (!uri.Equals(uri2))
					{
						if (flag3)
						{
							ULS.SendTraceTag(25264978u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Converting site {0} to host header {1}", Url, uri2.AbsoluteUri);
							ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri2, WebApplication.Farm);
							if (iSPSiteLookupInfo == null && newUri.AbsolutePath != "/")
							{
								throw new ArgumentException(SPResource.GetString("HostHeaderSiteCreationRequiresExistingHostHeaderRootSite", newUri.ToString(), uri2.ToString()));
							}
							if (iSPSiteLookupInfo != null)
							{
								List<SPSiteUrl> urlsForHostHeaderSite = WebApplication.ConfigurationDatabase.GetUrlsForHostHeaderSite(iSPSiteLookupInfo.SiteId);
								list3 = new List<SPSiteUrl>();
								foreach (SPSiteUrl item2 in urlsForHostHeaderSite)
								{
									SPSiteUrl sPSiteUrl = new SPSiteUrl();
									sPSiteUrl.Url = new Uri(item2.Url, newUri.AbsolutePath);
									sPSiteUrl.Zone = item2.Zone;
									list3.Add(sPSiteUrl);
								}
							}
						}
						if (HostHeaderIsSiteName)
						{
							ULS.SendTraceTag(25264979u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Converting from host header {0} to {1}", uri.AbsoluteUri, newUri.AbsoluteUri);
							list2 = GetUrls();
						}
					}
				}
				int num = 0;
				int num2 = 100;
				foreach (SiteRenameInfo item3 in sitesToRename)
				{
					using (SPSite sPSite2 = new SPSite(item3.SiteId))
					{
						RemoveManagedPathUrls(sPSite2, item3.CurrentUri, list2);
						try
						{
							sPSite2.RenameInternal(item3.NewUri, flag, flag2, skipSiteMapUpdate);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(24970137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception caught while renaming site with SiteId {0} from {1} to {2}. Exception: {3}", item3.SiteId, item3.CurrentUri.ToString(), item3.NewUri.ToString(), ex);
							AddManagedPathUrls(sPSite2, item3.CurrentUri, list2);
							if (!skipFailures)
							{
								ULS.SendTraceTag(36262477u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Triggering a rename roll back due to failure during renaming of site with SiteId {0} from {1} to {2}.", item3.SiteId, item3.CurrentUri.ToString(), item3.NewUri.ToString());
								throw;
							}
							ULS.SendTraceTag(36262476u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IGNORING failure during renaming of site with SiteId {0} from {1} to {2}. CONTINUING with rename of other sites.", item3.SiteId, item3.CurrentUri.ToString(), item3.NewUri.ToString());
						}
						list.Add(item3);
						AddManagedPathUrls(sPSite2, item3.NewUri, list3);
					}
					num++;
					if (num % num2 == 0 || num == sitesToRename.Count)
					{
						ULS.SendTraceTag(25264980u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Renaming sites, total count: {0}, finished count: {1}, batch size {2}", sitesToRename.Count, num, num2);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1975266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception caught while renaming site: {0}", ex2);
				foreach (SiteRenameInfo item4 in list)
				{
					ULS.SendTraceTag(1975267u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rolling back renamed site from {0} to {1}.", item4.NewUri.ToString(), item4.CurrentUri.ToString());
					using SPSite sPSite3 = new SPSite(item4.SiteId);
					try
					{
						RemoveManagedPathUrls(sPSite3, item4.NewUri, list3);
						sPSite3.RenameInternal(item4.CurrentUri, flag2, flag, skipSiteMapUpdate);
						AddManagedPathUrls(sPSite3, item4.CurrentUri, list2);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(2175698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Rollback failed for renaming site from {0} to {1}. Exception: {2}", item4.NewUri.ToString(), item4.CurrentUri.ToString(), ex3);
					}
				}
				throw;
			}
		}
	}

	private bool TryRenameHostHeader(Uri newUri, bool skipSiteMapUpdate, bool skipFailures = false)
	{
		Uri uri = new Uri(Url);
		ValidateRename(newUri, uri, isNewNameHostHeader: true, AllowRenameIgnoreLockState);
		List<Guid> siteInfoDatabases = SPConfigurationDatabase.Local.GetSiteInfoDatabases(WebApplication, uri.Host, SafeSubScriptionId, null, null, Guid.Empty, Guid.Empty, bIncludeDeletedSites: true, null, null, null);
		ULS.SendTraceTag(25264981u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: {0} DBs have sites with host header {1}", siteInfoDatabases.Count, uri.Host);
		List<Guid> siteInfoDatabases2 = SPConfigurationDatabase.Local.GetSiteInfoDatabases(WebApplication, newUri.Host, SafeSubScriptionId, null, null, Guid.Empty, Guid.Empty, bIncludeDeletedSites: true, null, null, null);
		List<Guid> list = siteInfoDatabases.Intersect(siteInfoDatabases2).ToList();
		if (list.Count > 0)
		{
			if (!skipFailures)
			{
				ULS.SendTraceTag(20755093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Cannot rename site host header because the following DB already contains sites with the target host header: {0}", list[0]);
				return false;
			}
			ULS.SendTraceTag(36262478u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: The following DB already contains sites with the target host header: {0}. Continuing trying to rename site host header as skipFailures flag is set.", list[0]);
		}
		if (!SPKillSwitch.IsActivated(SkipHostHeaderRenameForSingleSiteKillSwitch, "05/09/2017", "SkipHostHeaderRenameForSingleSite") && siteInfoDatabases.Count == 1 && SPFarm.Local.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			long siteCountBySiteSubscriptionAndPathPrefix = iSPSiteLookupProviderSiteSubscription.GetSiteCountBySiteSubscriptionAndPathPrefix(SafeSubScriptionId, uri.Host);
			ULS.SendTraceTag(25264982u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: DB {0} have {1} sites with host header {2}", siteInfoDatabases[0], siteCountBySiteSubscriptionAndPathPrefix, uri.Host);
			if (siteCountBySiteSubscriptionAndPathPrefix <= 50)
			{
				ULS.SendTraceTag(23343298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Using normal site rename process since host header site has very few sites under it: {0}", uri.Host);
				return false;
			}
		}
		List<Guid> list2 = new List<Guid>();
		try
		{
			int num = 0;
			foreach (Guid item in siteInfoDatabases)
			{
				list2.Add(item);
				SPContentDatabase sPContentDatabase = WebApplication.ContentDatabases[item];
				sPContentDatabase.RenameHostHeaderSites(uri, newUri, SafeSubScriptionId, skipSiteMapUpdate, skipFailures);
				num++;
				ULS.SendTraceTag(25264983u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: finished renaming host header sites in {0} out of {1} DBs", num, siteInfoDatabases.Count);
			}
		}
		catch (Exception ex)
		{
			if (!skipFailures)
			{
				ULS.SendTraceTag(20755094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught while renaming site host header, rolling back change: {0}", ex);
				foreach (Guid item2 in list2)
				{
					try
					{
						SPContentDatabase sPContentDatabase2 = WebApplication.ContentDatabases[item2];
						sPContentDatabase2.RenameHostHeaderSites(newUri, uri, SafeSubScriptionId, skipSiteMapUpdate, skipFailures);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20755095u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught rolling back changes in DB {0} : {1}", item2, ex2);
					}
				}
				throw;
			}
			ULS.SendTraceTag(36262481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught while renaming site host header, SKIPPING rolling back changes: {0}", ex);
			foreach (Guid item3 in list2)
			{
				try
				{
					SPContentDatabase sPContentDatabase3 = WebApplication.ContentDatabases[item3];
					ULS.SendTraceTag(36262482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Skipping roll back of site renamed in DB [Id: {0}, Name: {1}]", item3, sPContentDatabase3.Name);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(36262483u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Skipping roll back of site renamed in DB [Id: {0}]. Execption retreiving db object: {2}", item3, ex3);
				}
			}
		}
		ULS.SendTraceTag(20755096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: suceessfully updated host header URL: Old URL: {0} Current URL: {1}", uri.AbsoluteUri, newUri.AbsoluteUri);
		return true;
	}

	private static void RemoveManagedPathUrls(SPSite site, Uri currentUri, List<SPSiteUrl> urlsToRemove)
	{
		if (urlsToRemove == null)
		{
			return;
		}
		int num = 0;
		int num2 = 100;
		foreach (SPSiteUrl item in urlsToRemove)
		{
			if (item.Url != currentUri)
			{
				site.RemoveUrlInternal(site.ID, item.Url, item.Zone, item.AppSiteDomainId);
			}
			num++;
			if (num % num2 == 0 || num == urlsToRemove.Count)
			{
				ULS.SendTraceTag(25264984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing managed path urls, total count: {0}, finished count: {1}, batch size {2}", urlsToRemove.Count, num, num2);
			}
		}
	}

	private static void AddManagedPathUrls(SPSite site, Uri newUri, List<SPSiteUrl> urlsToAdd)
	{
		if (urlsToAdd == null)
		{
			return;
		}
		int num = 0;
		int num2 = 100;
		foreach (SPSiteUrl item in urlsToAdd)
		{
			if (item.Url != newUri)
			{
				site.SetUrlInternal(item.Url, item.Zone, isRootSite: false);
			}
			num++;
			if (num % num2 == 0 || num == urlsToAdd.Count)
			{
				ULS.SendTraceTag(25264985u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding managed path urls, total count: {0}, finished count: {1}, batch size {2}", urlsToAdd.Count, num, num2);
			}
		}
	}

	private IList<SiteRenameInfo> GetSitesToRename(Uri newUri, ISPSiteLookupInfo siteInfo)
	{
		ULS.SendTraceTag(25264986u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Getting all sites for rename under URL: {0}", Url);
		IList<SiteRenameInfo> list = new List<SiteRenameInfo>();
		Uri uri = new Uri(Url);
		list.Add(new SiteRenameInfo
		{
			SiteId = ID,
			CurrentUri = uri,
			NewUri = newUri
		});
		if (HostHeaderIsSiteName && ServerRelativeUrl == "/")
		{
			Dictionary<Guid, SiteUrlInfo> siteIdAndManagedPaths = GetSiteIdAndManagedPaths(siteInfo.Path, siteInfo.HostHeaderSiteUriScheme);
			if (newUri.AbsolutePath == "/")
			{
				foreach (KeyValuePair<Guid, SiteUrlInfo> item in siteIdAndManagedPaths)
				{
					list.Add(new SiteRenameInfo
					{
						SiteId = item.Key,
						CurrentUri = new Uri(uri, item.Value.PathAndQuery),
						NewUri = new Uri(newUri, item.Value.PathAndQuery)
					});
				}
			}
			else if (siteIdAndManagedPaths.Count > 0)
			{
				throw new NotSupportedException(SPResource.GetString("HostHeaderRenameSupportsOnlyOne"));
			}
		}
		return list;
	}

	private void RenameInternal(Uri newUri, bool convertToHostHeader, bool convertFromHostHeader, bool skipSiteMapUpdate)
	{
		if (newUri == null)
		{
			throw new ArgumentNullException("newUri");
		}
		if ((convertToHostHeader || convertFromHostHeader) && !ContentDatabase.SupportsHostHeaderConversion)
		{
			throw new NotSupportedException(SPResource.GetString("UnsupportedHostHeaderRename", "16.0.16.0"));
		}
		ULS.SendTraceTag(1953194614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Renaming the site {0} to {1}.", Url, newUri.OriginalString);
		Uri uri = new Uri(Url);
		if (uri.Equals(newUri))
		{
			ULS.SendTraceTag(1975296u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Current and new url are the same, returning.");
			return;
		}
		ULS.SendTraceTag(1953194615u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing standard site collection url validation.");
		string siteUrl = newUri.ToString();
		SPSiteCollection.ValidateSiteUrlEx(WebApplication, Zone, ref siteUrl, (HostHeaderIsSiteName || convertToHostHeader) && !convertFromHostHeader, out var fullUri, out var _);
		ULS.SendTraceTag(1953194617u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing the configuration database portion of site rename.");
		if (ContentDatabase.SupportsUpdateAllSitesDateRowAdded)
		{
			ULS.SendTraceTag(25264987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating all sites DateRowAdded column to prevent orphan detector.");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateAllSitesDateRowAdded(ID);
			SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		if (!convertToHostHeader && !convertFromHostHeader)
		{
			if (HostHeaderIsSiteName)
			{
				WebApplication.ConfigurationDatabase.RenameHostHeaderSite(ID, newUri);
			}
			else
			{
				WebApplication.ConfigurationDatabase.RenamePathBasedSite(ID, newUri);
			}
		}
		try
		{
			ULS.SendTraceTag(1953194618u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing the content database portion of site rename.");
			fullUri = new Uri(fullUri, siteUrl);
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_RenameSiteTransactional(ID, uri.ToString(), fullUri.ToString(), convertToHostHeader, convertFromHostHeader);
			if (!ContentDatabase.SupportsHostHeaderConversion)
			{
				sPSqlCommand2.Parameters.RemoveAt("@ConvertToHostHeader");
				sPSqlCommand2.Parameters.RemoveAt("@ConvertFromHostHeader");
			}
			SqlSession.ExecuteNonQuery(sPSqlCommand2);
			if (sPSqlCommand2.ReturnValue != 0)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Error while renaming site in Content DB. Return Value: {0}", new object[1] { (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand2.ReturnValue) }));
			}
		}
		catch
		{
			ULS.SendTraceTag(1953194849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rolling back the configuration database portion of a site rename.");
			try
			{
				if (!skipSiteMapUpdate && !convertToHostHeader && !convertFromHostHeader && ContentDatabase != null)
				{
					ContentDatabase.RestoreSiteMap(WebApplication, resyncMode: true, ID);
				}
			}
			catch
			{
				ULS.SendTraceTag(1953194850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The configuration database portion of a site rename could not be rolled back. An orphan has been created.");
			}
			throw;
		}
		finally
		{
			InvalidateCacheEntry(uri, ID);
			Invalidate();
		}
		if (!skipSiteMapUpdate && (convertToHostHeader || convertFromHostHeader))
		{
			ContentDatabase.RestoreSiteMap(WebApplication, resyncMode: true, ID);
		}
		ULS.SendTraceTag(1975297u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rename completed.");
	}

	private void ValidateRename(Uri newUri, Uri currentUri, bool isNewNameHostHeader, bool allowRenameIgnoreLockState)
	{
		ULS.SendTraceTag(1975298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Validating renaming the site {0} to {1}. allowRenameIgnoreLockState = {2}", currentUri.ToString(), newUri.ToString(), allowRenameIgnoreLockState.ToString());
		VerifyAttachState();
		EnsureFarmAdmin();
		if (!HostHeaderIsSiteName && !isNewNameHostHeader && (newUri.Scheme != currentUri.Scheme || newUri.Host != currentUri.Host || newUri.Port != currentUri.Port))
		{
			throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", newUri.OriginalString, currentUri.OriginalString));
		}
		if (HostHeaderIsSiteName && WebApplication.WebService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
		{
			ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(currentUri, WebApplication.Farm);
			if (iSPSiteLookupInfo.HostHeaderSiteUriScheme != SPHostHeaderSiteUri.SchemeFromUri(currentUri) || !(iSPSiteLookupInfo.Path == GetHostHeaderLookupKey(currentUri, WebApplication.Farm)))
			{
				throw new ArgumentException(SPResource.GetString("SiteRenamePrimaryUrlOnly", currentUri.OriginalString));
			}
			if (string.Equals(newUri.AbsolutePath, currentUri.AbsolutePath, StringComparison.OrdinalIgnoreCase))
			{
				foreach (SPSiteUrl url2 in GetUrls())
				{
					Uri url = url2.Url;
					if (newUri.Scheme == url.Scheme && string.Equals(newUri.Authority, url.Authority, StringComparison.OrdinalIgnoreCase))
					{
						throw new ArgumentException(SPResource.GetString("CannotChangePrimaryUrlToSecondaryUrl"));
					}
				}
			}
		}
		if (string.Equals(newUri.AbsolutePath, currentUri.AbsolutePath, StringComparison.Ordinal))
		{
			return;
		}
		SPPrefixCollection sPPrefixCollection = (HostHeaderIsSiteName ? WebApplication.WebService.HostHeaderPrefixes : WebApplication.Prefixes);
		if (HostHeaderIsSiteName && currentUri.AbsolutePath == "/")
		{
			string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(newUri.ToString());
			string text = sPPrefixCollection.FindSiteRoot(serverRelUrlFromFullUrl);
			if (text == null || !text.Equals(serverRelUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("ManagedPathNotExist"));
			}
		}
		else
		{
			if (sPPrefixCollection.Contains(currentUri.AbsolutePath.Substring(1)))
			{
				throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", newUri.OriginalString, currentUri.OriginalString));
			}
			if (!isNewNameHostHeader || !(newUri.AbsolutePath == "/"))
			{
				string[] segments = newUri.Segments;
				string[] segments2 = currentUri.Segments;
				if (segments.Length != segments2.Length)
				{
					throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", newUri.OriginalString, currentUri.OriginalString));
				}
				for (int i = 0; i < segments.Length - 1; i++)
				{
					if (!string.Equals(segments[i], segments2[i], StringComparison.Ordinal))
					{
						throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", newUri.OriginalString, currentUri.OriginalString));
					}
				}
			}
		}
		if (IsReadLocked || WriteLocked)
		{
			if (!allowRenameIgnoreLockState)
			{
				throw new ArgumentException(SPResource.GetString("SiteLockedOrOverquota"));
			}
			ULS.SendTraceTag(21501405u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.ValidateRename: Overriding lock conditions as allowRenameIgnoreLockState is True - this.IsReadLocked: {0}, this.WriteLocked: {1}", IsReadLocked.ToString(), WriteLocked.ToString());
		}
	}

	internal void SetWebDavUrl(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentException("uri");
		}
		VerifyMultiUrlMode();
		if (!HostHeaderIsSiteName)
		{
			throw new ArgumentException(SPResource.GetString("SetUrlsNotApplicableOnNonHostHeaderSite", Url));
		}
		Uri rootWebDavUri = SPAlternateUrl.Canonicalize(uri);
		ULS.SendTraceTag(8413975u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Check if root site has the webdav url set yet. rootWebDavUri: {0}", rootWebDavUri.ToString());
		if (!rootWebDavUri.Equals(uri))
		{
			ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(rootWebDavUri, WebApplication.Farm);
			if (iSPSiteLookupInfo == null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					Uri uri2 = SPAlternateUrl.Canonicalize(new Uri(Url));
					ULS.SendTraceTag(8413976u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Root site does not have the webdav url set. rootUrl: {0}", uri2.ToString());
					using SPSite sPSite = new SPSite(uri2.ToString());
					sPSite.SetUrlInternal(rootWebDavUri, SPUrlZone.Custom, isRootSite: false);
				});
			}
		}
		ULS.SendTraceTag(8413977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Set webdav url {0}", uri.ToString());
		SetUrlInternal(uri, SPUrlZone.Custom, isRootSite: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void SetUrl(Uri uri, SPUrlZone zone)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		VerifyMultiUrlMode();
		Uri uri2 = new Uri(Url);
		if (!HostHeaderIsSiteName)
		{
			throw new ArgumentException(SPResource.GetString("SetUrlsNotApplicableOnNonHostHeaderSite", uri2.OriginalString));
		}
		bool flag = string.Equals(uri2.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			if (!flag2)
			{
				throw new ArgumentException(SPResource.GetString("NoManagedPathUrlToRootSite", uri.OriginalString, uri.PathAndQuery, uri2.OriginalString));
			}
			SetUrlInternal(uri, zone, isRootSite: true);
			return;
		}
		throw new ArgumentException(SPResource.GetString("SetUrlNotApplicableOnManagedPathSite", uri2.OriginalString, SPAlternateUrl.Canonicalize(uri2).OriginalString));
	}

	internal void SetManagedPathUrl(Uri uri, SPUrlZone zone)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		VerifyMultiUrlMode();
		Uri uri2 = new Uri(Url);
		if (!HostHeaderIsSiteName || !string.Equals(uri2.PathAndQuery, uri.PathAndQuery, StringComparison.OrdinalIgnoreCase) || string.Equals(uri2.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase) || string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("CannotSetUrlForManagedPathSite", uri.OriginalString, SPAlternateUrl.Canonicalize(uri2).OriginalString, uri2.OriginalString));
		}
		SetUrlInternal(uri, zone, isRootSite: false);
	}

	private Dictionary<Guid, SiteUrlInfo> GetSiteIdAndManagedPaths(string siteUrl, SPHostHeaderSiteUriScheme uriScheme)
	{
		ULS.SendTraceTag(25264988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Querying configuration database for managed path site collections with root path {0}", siteUrl);
		List<SPSiteLookupInfo> list = WebApplication.ConfigurationDatabase.LookupManagedPathSitesByRootHostHeader(siteUrl, uriScheme);
		int length = siteUrl.Length;
		Dictionary<Guid, SiteUrlInfo> dictionary = new Dictionary<Guid, SiteUrlInfo>();
		foreach (SPSiteLookupInfo item in list)
		{
			if (item.Path.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase))
			{
				string text = item.Path.Substring(length);
				if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					dictionary[item.SiteId] = new SiteUrlInfo
					{
						PathAndQuery = text,
						AppSiteDomainId = ((ISPSiteLookupInfo)item).AppSiteDomainId
					};
				}
			}
		}
		ULS.SendTraceTag(25264989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully get {0} managed path site collections with root path {1}", dictionary.Count, siteUrl);
		return dictionary;
	}

	private void SetUrlInternal(Uri uri, SPUrlZone zone, bool isRootSite)
	{
		ULS.SendTraceTag(1716514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Setting site url {0} to zone {1}.", uri.OriginalString, zone);
		Uri uri2 = new Uri(Url);
		ULS.SendTraceTag(1716515u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Performing standard site collection url validation.");
		string siteUrl = uri.ToString();
		SPSiteCollection.ValidateSiteUrlEx(WebApplication, zone, ref siteUrl, HostHeaderIsSiteName, out var _, out var _);
		Uri hostNamedSiteUrl = SPAlternateUrl.GetHostNamedSiteUrl(ID, zone, WebApplication.Farm);
		if (hostNamedSiteUrl != null && hostNamedSiteUrl != uri)
		{
			throw new ArgumentException(SPResource.GetString("CannotHaveMoreThanOneUrlPerZone", uri.AbsoluteUri, zone.ToString(), hostNamedSiteUrl.AbsoluteUri));
		}
		ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, WebApplication.Farm);
		if (iSPSiteLookupInfo != null && iSPSiteLookupInfo.SiteId != ID)
		{
			throw new ArgumentException("Url {0} already in use!", uri.OriginalString);
		}
		if (iSPSiteLookupInfo == null)
		{
			AddUrl(ID, uri, zone);
		}
		else
		{
			if (IsPrimaryUri(uri))
			{
				throw new ArgumentException(SPResource.GetString("CannotChangePrimaryUrlZone"));
			}
			SPUrlZone origZone = SPSiteCache.LookupZoneForHostHeaderSite(uri, WebApplication.Farm);
			UpdateZone(ID, uri, zone, origZone);
			InvalidateCacheEntry(uri, ID);
		}
		if (isRootSite)
		{
			string hostHeaderLookupKey = GetHostHeaderLookupKey(uri2, WebApplication.Farm);
			Dictionary<Guid, SiteUrlInfo> siteIdAndManagedPaths = GetSiteIdAndManagedPaths(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(uri2));
			foreach (Guid key in siteIdAndManagedPaths.Keys)
			{
				SiteUrlInfo siteUrlInfo = siteIdAndManagedPaths[key];
				Uri uri3 = new Uri(uri, siteUrlInfo.PathAndQuery);
				ISPSiteLookupInfo iSPSiteLookupInfo2 = SPSiteCache.LookupHostHeaderSite(uri3, WebApplication.Farm);
				if (iSPSiteLookupInfo2 != null && iSPSiteLookupInfo2.SiteId != key)
				{
					throw new ArgumentException("Url {0} already in use!", uri3.OriginalString);
				}
				if (iSPSiteLookupInfo2 == null)
				{
					AddUrl(key, uri3, zone);
					continue;
				}
				SPUrlZone origZone2 = SPSiteCache.LookupZoneForHostHeaderSite(uri3, WebApplication.Farm);
				UpdateZone(key, uri3, zone, origZone2);
				InvalidateCacheEntry(uri3, key);
			}
		}
		ULS.SendTraceTag(25264990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully set site url {0} to zone {1}.", uri.OriginalString, zone);
	}

	private bool IsPrimaryUri(Uri uri)
	{
		if (uri.Scheme == PrimaryUri.Scheme && string.Equals(uri.Host, PrimaryUri.Host, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private void InvalidateCacheEntries(Guid rootSiteID, Uri rootUri, Dictionary<Guid, SiteUrlInfo> uriForManagedPathSites)
	{
		InvalidateCacheEntry(rootUri, rootSiteID);
		foreach (Guid key in uriForManagedPathSites.Keys)
		{
			SiteUrlInfo siteUrlInfo = uriForManagedPathSites[key];
			Uri uri = new Uri(rootUri, siteUrlInfo.PathAndQuery);
			InvalidateCacheEntry(uri, key);
		}
	}

	private void AddUrl(Guid siteId, Uri uri, SPUrlZone zone)
	{
		string newAppSiteDomainId = null;
		ULS.SendTraceTag(2375905u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding url " + uri.ToString() + " in configuration database.");
		WebApplication.ConfigurationDatabase.AddUrlToHostHeaderSite(siteId, uri, zone, null, out newAppSiteDomainId);
		try
		{
			ULS.SendTraceTag(2375906u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding url " + uri.ToString() + " in the content database.");
			SPContentDatabase sPContentDatabase = null;
			if (WebApplication != null && WebApplication.Farm != null && !SPFarm.CheckFlag((ServerDebugFlags)14000))
			{
				SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, WebApplication.Farm);
				if (sPSiteLookupInfo != null && ContentDatabaseId != sPSiteLookupInfo.DatabaseId)
				{
					sPContentDatabase = WebApplication.ContentDatabases[sPSiteLookupInfo.DatabaseId];
				}
			}
			if (sPContentDatabase == null)
			{
				sPContentDatabase = ContentDatabase;
			}
			sPContentDatabase.AddUrlToHostHeaderSite(siteId, uri, zone, newAppSiteDomainId, overwrite: false);
		}
		catch
		{
			ULS.SendTraceTag(2375907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of adding a URL.");
			try
			{
				WebApplication.ConfigurationDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
			}
			catch
			{
				ULS.SendTraceTag(2375936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of adding a URL could not be rolled back.  A orphan has been created.");
			}
			throw;
		}
	}

	private void UpdateZone(Guid siteId, Uri uri, SPUrlZone zone, SPUrlZone origZone)
	{
		ULS.SendTraceTag(2375937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting zone for url " + uri.ToString() + " in configuration database.");
		WebApplication.ConfigurationDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, zone);
		try
		{
			ULS.SendTraceTag(2375938u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting zone for url " + uri.ToString() + " in the content database.");
			ContentDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, zone);
		}
		catch
		{
			ULS.SendTraceTag(2375939u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of updating URL zone.");
			try
			{
				WebApplication.ConfigurationDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, origZone);
			}
			catch
			{
				ULS.SendTraceTag(2375940u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of updating URL zone could not be rolled back.  A orphan has been created.");
			}
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RemoveUrl(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (!HostHeaderIsSiteName)
		{
			throw new ArgumentException(SPResource.GetString("RemoveUrlsNotApplicableOnNonHostHeaderSite", Url));
		}
		VerifyMultiUrlMode();
		ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, WebApplication.Farm);
		if (iSPSiteLookupInfo == null || iSPSiteLookupInfo.SiteId != ID)
		{
			throw new ArgumentException("Uri {0} does not exist for this site collection.", uri.OriginalString);
		}
		if (!(iSPSiteLookupInfo is SPSiteLookupInfo))
		{
			throw new ArgumentException("Uri {0} is for an application.", uri.OriginalString);
		}
		if (iSPSiteLookupInfo.HostHeaderSiteUriScheme == SPHostHeaderSiteUri.SchemeFromUri(uri) && iSPSiteLookupInfo.Path == GetHostHeaderLookupKey(uri, WebApplication.Farm))
		{
			throw new ArgumentException("Cannot remove the primary url for this site collection. Perform a site rename instead.");
		}
		if (!HostHeaderIsSiteName || !string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("InvalidSiteRenameUrl", uri.OriginalString));
		}
		ULS.SendTraceTag(1716550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Removing site url {0}.", uri.OriginalString);
		SPUrlZone origZone = SPSiteCache.LookupZoneForHostHeaderSite(uri, WebApplication.Farm);
		string appSiteDomainId = iSPSiteLookupInfo.AppSiteDomainId;
		Dictionary<Guid, SiteUrlInfo> siteIdAndManagedPaths = GetSiteIdAndManagedPaths(iSPSiteLookupInfo.Path, iSPSiteLookupInfo.HostHeaderSiteUriScheme);
		RemoveUrlInternal(ID, uri, origZone, appSiteDomainId);
		foreach (Guid key in siteIdAndManagedPaths.Keys)
		{
			SiteUrlInfo siteUrlInfo = siteIdAndManagedPaths[key];
			Uri uri2 = new Uri(uri, siteUrlInfo.PathAndQuery);
			RemoveUrlInternal(key, uri2, origZone, siteUrlInfo.AppSiteDomainId);
		}
		InvalidateCacheEntries(ID, uri, siteIdAndManagedPaths);
	}

	private void RemoveUrlInternal(Guid siteId, Uri uri, SPUrlZone origZone, string origAppSiteDomainId)
	{
		ULS.SendTraceTag(1716552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing url {0} from configuration database.", uri.OriginalString);
		WebApplication.ConfigurationDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
		try
		{
			ULS.SendTraceTag(1716554u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing url {0} from the content database.", uri.OriginalString);
			ContentDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
		}
		catch
		{
			ULS.SendTraceTag(1716555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of URL removing.");
			try
			{
				string newAppSiteDomainId = null;
				WebApplication.ConfigurationDatabase.AddUrlToHostHeaderSite(siteId, uri, origZone, origAppSiteDomainId, out newAppSiteDomainId);
			}
			catch
			{
				ULS.SendTraceTag(1716556u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of URL removing could not be rolled back.  A orphan has been created.");
			}
			throw;
		}
	}

	public List<SPSiteUrl> GetUrls()
	{
		VerifyMultiUrlMode();
		if (!HostHeaderIsSiteName)
		{
			throw new ArgumentException(SPResource.GetString("GetUrlsNotApplicableOnNonHostHeaderSite", Url));
		}
		return WebApplication.ConfigurationDatabase.GetUrlsForHostHeaderSite(ID);
	}

	internal static void VerifyMultiUrlMode()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2462018u, ULSCat.msoulscat_WSS_General, "DefaultContentServiceNotConfigured");
		}
		if (contentService.RequestRoutingMode != SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
		{
			throw new InvalidOperationException("Only available when routing mode is HostHeaderSiteBasedMultiUrl");
		}
	}

	internal void SetSiteSubscription(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", siteSubscriptionId), "siteSubscriptionId");
		}
		if (SiteSubscription != null)
		{
			throw new InvalidOperationException(SPResource.GetString("SubscriptionChangeNotAllowed"));
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSubscription(ID, siteSubscriptionId.ToByteArray());
		SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 0:
			m_Subscription = new SPSiteSubscription(null, siteSubscriptionId, m_ConfigurationDatabase.Farm, m_Zone);
			break;
		case 5:
			throw new InvalidOperationException(SPResource.GetString("SubscriptionChangeNotAllowed"));
		default:
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetSubscription", sPSqlCommand.ReturnValue));
		}
	}

	internal bool SetSitePlatformVersion(Version schemaVersion)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSitePlatformVersion(ID, schemaVersion.ToString());
		SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue == 0)
		{
			InitSchemaVersion(schemaVersion);
			return true;
		}
		return false;
	}

	internal bool AllowFeaturePackBasedFeatureActivation(SPFeatureDefinition featureDefinition)
	{
		if (SiteSubscription == null)
		{
			return true;
		}
		if (null == featureDefinition)
		{
			throw new ArgumentNullException("featureDefinition");
		}
		if (!m_FeaturePackFeatureDefinitionsInitialized)
		{
			lock (m_FeaturePackFeatureDefinitionsLock)
			{
				if (!m_FeaturePackFeatureDefinitionsInitialized)
				{
					SPServiceContext context = SPServiceContext.GetContext(this);
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
					m_FeaturePackFeatureDefinitions = settings.GetFeaturePackFeatureDefinitions();
					m_FeaturePackFeatureDefinitionsInitialized = true;
				}
			}
		}
		bool result = false;
		if (m_FeaturePackFeatureDefinitions == null)
		{
			result = true;
		}
		else if (SPFeatureScope.Site != featureDefinition.Scope && SPFeatureScope.Web != featureDefinition.Scope)
		{
			result = true;
		}
		else if (m_FeaturePackFeatureDefinitions.Contains(featureDefinition))
		{
			result = true;
		}
		return result;
	}

	internal string MakeNonAppHostHeaderUrl(string serverRelativeUrl)
	{
		if (!AppWebRequest)
		{
			return MakeFullUrl(serverRelativeUrl);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AppHostHeaderRedirectDomain);
		if (!string.IsNullOrEmpty(serverRelativeUrl) && serverRelativeUrl != "/")
		{
			if (!serverRelativeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(serverRelativeUrl);
		}
		return stringBuilder.ToString();
	}

	internal SPResourcePath MakeNonAppHostHeaderUrl(SPResourcePath serverRelativePath)
	{
		return SPResourcePath.FromDecodedUrl(MakeNonAppHostHeaderUrl(SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)));
	}

	private static string BuildAppWebDomainPrefix(string appWebDomainId, string appSiteDomainPrefix)
	{
		if (appWebDomainId == null || appSiteDomainPrefix == null)
		{
			return null;
		}
		if (appSiteDomainPrefix.StartsWith("xn--", StringComparison.OrdinalIgnoreCase))
		{
			string text = UrlConverter.ConvertHostToUnicode(appSiteDomainPrefix, returnHostOnFailure: false);
			if (text == null)
			{
				ULS.SendTraceTag(5620481u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "appSiteDomainPrefix {0} failed to convert to unicode", appSiteDomainPrefix);
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed"));
			}
			string text2 = text + appWebDomainId;
			string text3 = UrlConverter.ConvertHostToAscii(text2, returnHostOnFailure: false);
			if (text3 == null)
			{
				ULS.SendTraceTag(5620482u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app web domain prefix {0} failed to convert to ascii", text2);
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed"));
			}
			return text3;
		}
		return appSiteDomainPrefix + appWebDomainId;
	}

	internal string BuildFullAppWebUrl(string appWebDomainId, string serverRelativeUrl)
	{
		StringBuilder stringBuilder = null;
		string text = null;
		string text2 = null;
		if (string.IsNullOrEmpty(appWebDomainId))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1713170u, ULSCat.msoulscat_WSS_General, "appWebDomainId", typeof(ArgumentNullException));
		}
		text = AppSiteDomainPrefix;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2410497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The SPSite does not have an app site domain prefix: Id {0} Url {1}. SPWeb app web domain Id is {2}. Will attempt to reload the cache for this site to fetch the app site domain prefix", ID, Url, appWebDomainId);
			ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			text = AppSiteDomainPrefix;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1713171u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPSite does not have an app site domain prefix: Id {0} Url {1}. SPWeb app web domain Id is {2}.", ID, Url, appWebDomainId);
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1713172u, ULSCat.msoulscat_WSS_General, "AppSiteDomainPrefix", typeof(ArgumentNullException));
			}
		}
		if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && !HostHeaderIsSiteName)
		{
			string text3 = null;
			string text4 = null;
			Uri uri = WebApplication.AlternateUrls.GetResponseUrl(Zone).Uri;
			text3 = uri.Scheme + ':';
			if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, "http:") && uri.Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, "https:") && uri.Port != 443))
			{
				text2 = Port.ToString(CultureInfo.CurrentCulture);
			}
			text4 = WebApplication.AppDomains.GetAppDomain(Zone, withFallback: true);
			stringBuilder = new StringBuilder();
			stringBuilder.Append(text3);
			stringBuilder.Append("//");
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
			{
				stringBuilder.Append(BuildAppWebDomainPrefix(appWebDomainId, text));
			}
			else
			{
				stringBuilder.Append(text);
				stringBuilder.Append(appWebDomainId);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				stringBuilder.Append(".");
				stringBuilder.Append(text4);
			}
		}
		else
		{
			if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "http:") && Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Protocol, "https:") && Port != 443))
			{
				text2 = Port.ToString(CultureInfo.CurrentCulture);
			}
			stringBuilder = new StringBuilder();
			stringBuilder.Append(Protocol);
			stringBuilder.Append("//");
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
			{
				stringBuilder.Append(BuildAppWebDomainPrefix(appWebDomainId, text));
			}
			else
			{
				stringBuilder.Append(text);
				stringBuilder.Append(appWebDomainId);
			}
			AppManagementService local = AppManagementService.Local;
			if (null != local)
			{
				string appDomain = local.AppDomain;
				if (!string.IsNullOrEmpty(appDomain))
				{
					stringBuilder.Append(".");
					stringBuilder.Append(appDomain);
				}
			}
		}
		if (text2 != null)
		{
			stringBuilder.Append(":");
			stringBuilder.Append(text2);
		}
		if (!string.IsNullOrEmpty(serverRelativeUrl) && serverRelativeUrl != "/")
		{
			if (!serverRelativeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(serverRelativeUrl);
		}
		return stringBuilder.ToString();
	}

	internal SPResourcePath BuildFullAppWebUrl(string appWebDomainId, SPResourcePath serverRelativePath)
	{
		return SPResourcePath.FromDecodedUrlUnsafe(BuildFullAppWebUrl(appWebDomainId, SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)));
	}

	internal void ReloadAppSiteDomainPrefixFromLookupSiteInfo()
	{
		Uri requestUri = new Uri(Url);
		ULS.SendTraceTag(2462019u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to invalidate SPSite cache entry for site: Site Id is {0} Url is {1}.", ID, Url);
		InvalidateCacheEntry(requestUri, ID);
		LookupSiteInfo(SPFarm.Local, contextSite: true, swapSchemeForPathBasedSites: false, ref requestUri, out bool _, out Guid _, out Guid _, out Guid _, out Guid _, out SPUrlZone _, out string _, out bool _, out bool _, out string _, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri _);
		m_subscriptionName = subscriptionName;
		m_appSiteDomainId = appSiteDomainId;
		m_appSiteDomainPrefix = appSiteDomainPrefix;
		ULS.SendTraceTag(2462020u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Refeshed SPSite cache entry for site: Site Id is {0} Url is {1} AppSiteDomainId is {2} Subscription name is {3} AppSiteDomainPrefix is {4}.", ID, Url, m_appSiteDomainId, m_subscriptionName, m_appSiteDomainPrefix);
	}

	internal void EnsureAppSiteDomainPrefix(bool overwrite)
	{
		string text = null;
		string newAppSiteDomainId = null;
		List<SPSiteUrl> siteUrls = null;
		List<SPSiteUrl> list = null;
		ULS.SendTraceTag(2462021u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix for site is being set: Site Id is {0} Url is {1}.", ID, Url);
		if (!overwrite)
		{
			text = ((!string.IsNullOrEmpty(m_subscriptionName)) ? m_subscriptionName : GetSubscriptionName());
		}
		else
		{
			text = GetSubscriptionName();
			if (string.IsNullOrEmpty(text))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2462022u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteSubscriptionMetadataForSiteNotFound", Url);
			}
		}
		ULS.SendTraceTag(2462023u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to write app site domain prefix to config db: Site Id is {0} Url is {1} Subscription name is {2}.", ID, Url, text);
		ContentDatabase.ConfigurationDatabase.EnsureAppSiteDomainPrefix(ID, text, overwrite, null, out newAppSiteDomainId, out siteUrls);
		ULS.SendTraceTag(2462024u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix written to config db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", ID, Url, text, newAppSiteDomainId);
		if (siteUrls != null && siteUrls.Count != 0)
		{
			foreach (SPSiteUrl item in siteUrls)
			{
				Uri url = item.Url;
				if (!url.Equals(PrimaryUri))
				{
					if (list == null)
					{
						list = new List<SPSiteUrl>();
					}
					list.Add(item);
				}
			}
		}
		SetAppSiteDomainPrefix(overwrite, text, newAppSiteDomainId, list);
	}

	internal void EnsureUrlsAfterSiteCollectionRestore(bool bEnsureSiteUrls)
	{
		string subscriptionName = null;
		string appSiteDomainId = null;
		string newAppSiteDomainId = null;
		ULS.SendTraceTag(2462025u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve the app site domain from the content db. Site Id is {0} Url is {1}.", ID, Url);
		ContentDatabase.GetAppSiteDomainPrefix(ID, out subscriptionName, out appSiteDomainId);
		ULS.SendTraceTag(2462026u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Retrieved app site domain prefix from content db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", ID, Url, string.IsNullOrEmpty(subscriptionName) ? "<none>" : subscriptionName, string.IsNullOrEmpty(appSiteDomainId) ? "<none>" : appSiteDomainId);
		if (!string.IsNullOrEmpty(subscriptionName) && !string.IsNullOrEmpty(appSiteDomainId))
		{
			ULS.SendTraceTag(2462027u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to set the app site domain prefix in the config db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", ID, Url, subscriptionName, appSiteDomainId);
			List<SPSiteUrl> siteUrls = null;
			ContentDatabase.ConfigurationDatabase.EnsureAppSiteDomainPrefix(ID, subscriptionName, overwrite: false, appSiteDomainId, out newAppSiteDomainId, out siteUrls);
			if (!string.IsNullOrEmpty(newAppSiteDomainId))
			{
				ContentDatabase.SetAppSiteDomainPrefix(ID, subscriptionName, newAppSiteDomainId, null);
			}
			ReloadAppSiteDomainPrefixFromLookupSiteInfo();
		}
		if (bEnsureSiteUrls)
		{
			EnsureSiteUrlsAfterSiteCollectionRestore();
		}
	}

	private void EnsureSiteUrlsAfterSiteCollectionRestore()
	{
		List<SPSiteUrl> siteUrls = null;
		List<SPSiteUrl> list = null;
		if (!HostHeaderIsSiteName)
		{
			return;
		}
		ULS.SendTraceTag(2462028u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve the app site domain from the content db. Site Id is {0} Url is {1}.", ID, Url);
		ContentDatabase.GetSiteUrls(ID, out siteUrls);
		if (siteUrls == null || siteUrls.Count == 0)
		{
			return;
		}
		foreach (SPSiteUrl item in siteUrls)
		{
			string newAppSiteDomainId = null;
			ContentDatabase.ConfigurationDatabase.AddUrlToHostHeaderSite(ID, item.Url, item.Zone, item.AppSiteDomainId, out newAppSiteDomainId);
			if (!string.IsNullOrEmpty(newAppSiteDomainId))
			{
				SPSiteUrl sPSiteUrl = new SPSiteUrl();
				if (list == null)
				{
					list = new List<SPSiteUrl>();
				}
				sPSiteUrl.AppSiteDomainId = newAppSiteDomainId;
				sPSiteUrl.Url = item.Url;
				sPSiteUrl.Zone = item.Zone;
				list.Add(sPSiteUrl);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (SPSiteUrl item2 in list)
		{
			ContentDatabase.AddUrlToHostHeaderSite(ID, item2.Url, item2.Zone, item2.AppSiteDomainId, overwrite: true);
		}
	}

	private void VerifyAttachState()
	{
		if (WebApplication == null || ContentDatabase == null || !ContentDatabase.IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
	}

	[ClientCallable]
	public void UpdateClientObjectModelUseRemoteAPIsPermissionSetting(bool requireUseRemoteAPIs)
	{
		SaveFlags((!requireUseRemoteAPIs) ? BitField.clientObjectModelBypassUseRemoteAPIsPermission : (~BitField.Invalid), BitField.clientObjectModelBypassUseRemoteAPIsPermission, requireCentralAdmin: false);
	}

	internal Hashtable GetRootWebProperties()
	{
		try
		{
			return GetRootWebPropertiesInternal();
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(7627081u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileNotFoundException while GetRootWebProperties for {0} (ID = {1}), invalidate the SPSiteCache and retry.", Url, ID);
			InvalidateCacheEntry(new Uri(Url), ID);
			return GetRootWebPropertiesInternal();
		}
	}

	private Hashtable GetRootWebPropertiesInternal()
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ReturnRootWebMetainfo(ID))
		{
			using (SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sPSqlCommand))
			{
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0))
					{
						return new MetaInfoHandler((byte[])sqlDataReader.GetSqlBinary(0)).ToDictionary();
					}
					string text = string.Format(CultureInfo.InvariantCulture, "Null MetaInfo in rootweb of site {0}.", new object[1] { ID });
					ULS.SendTraceTag(7377427u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					throw new InvalidOperationException(text);
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				if (sPSqlCommand.ReturnValue == 3)
				{
					throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", ID.ToString()));
				}
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_ReturnRootWebMetainfo", sPSqlCommand.ReturnValue));
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Empty result set while querying MetaInfo of the rootweb of site {0}.", new object[1] { ID }));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	public IEnumerable<WebVisualReport> GetVisualReport()
	{
		List<WebVisualReport> list = new List<WebVisualReport>(AllWebs.WebsInfo.Count);
		string serverRelativeUrl = RootWeb.ServerRelativeUrl;
		foreach (SPWebInfo item in AllWebs.WebsInfo)
		{
			list.Add(new WebVisualReport(serverRelativeUrl, item.ServerRelativeUrl, item.UIVersion, item.UIVersionConfigurationEnabled, item.MasterUrl, item.CustomMasterUrl));
		}
		return list;
	}

	[Obsolete("Deferred site upgrade handles upgrading sites.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void VisualUpgradeWebs()
	{
	}

	internal void NeedsUpgradeFalse()
	{
		m_NeedsUpgrade = false;
		if (CompatibilityLevel >= 15)
		{
			UpgradeManager.NeedsUpgradeFalse(this);
		}
		else
		{
			UpgradeManager.NeedsUpgradeFalsePreviousVersion(this);
		}
	}

	internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType)
	{
		if (UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
		{
			UpgradeManager.Log.VerboseTag(2453954u, string.Format(CultureInfo.InvariantCulture, "Checking NeedsFeatureUpgradeByType for site [{0}, {1}].", new object[2]
			{
				ToString(),
				upgradeType.ToString()
			}));
		}
		if (Features.NeedsFeatureUpgradeByType(upgradeType, UpgradeManager, CompatibilityLevel))
		{
			if (UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				UpgradeManager.Log.VerboseTag(2453955u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}, {1}] returning true because of site features", new object[2]
				{
					ToString(),
					upgradeType.ToString()
				}));
			}
			return true;
		}
		if (UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
		{
			UpgradeManager.Log.VerboseTag(2453956u, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}, {1}] returning false.", new object[2]
			{
				ToString(),
				upgradeType.ToString()
			}));
		}
		return false;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool NeedsUpgradeByType(bool versionUpgrade, bool recursive)
	{
		bool flag = false;
		flag = (versionUpgrade && CompatibilityLevel < 15) || (UpgradeManager.NeedsUpgrade(this, recursive) && (versionUpgrade || CompatibilityLevel >= 15 || UpgradeManager.NeedsSiteUpgradePreviousVersion(this)));
		if (!m_NeedsUpgrade.HasValue)
		{
			m_NeedsUpgrade = flag;
		}
		return flag;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Upgrade()
	{
		Upgrade(recursively: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Upgrade(bool recursively)
	{
		SPUpgradeSiteSession sPUpgradeSiteSession = UpgradeManager.Session as SPUpgradeSiteSession;
		if (sPUpgradeSiteSession != null)
		{
			int num = 15;
			bool flag = sPUpgradeSiteSession.V2VSiteUpgrade && CompatibilityLevel < num;
			string text = null;
			bool flag2 = false;
			if (flag)
			{
				flag2 = PreUpgradeHealthCheck();
			}
			if (!flag2 && flag)
			{
				return;
			}
			UpgradeManager.Log.InfoTag(2453957u, string.Format(CultureInfo.InvariantCulture, "Start upgrading [{0}] with version {1}.", new object[2]
			{
				ToString(),
				SchemaVersion.ToString()
			}));
			if (UpgradeSessionInfo.UserId > 0)
			{
				SPUser byIDNoThrow = RootWeb.SiteUsers.GetByIDNoThrow(UpgradeSessionInfo.UserId);
				if (byIDNoThrow != null)
				{
					text = byIDNoThrow.LoginName;
					UpgradeManager.Log.InfoTag(4568988u, string.Format(CultureInfo.InvariantCulture, "Upgrade Requested by [{0}].", new object[1] { text }));
				}
			}
			if (flag)
			{
				if (SetSitePlatformVersion(new Version(num, 0, 0, 0)))
				{
					InvalidateCacheEntry(new Uri(Url), ID);
					Invalidate();
				}
				else
				{
					UpgradeManager.Log.ErrorTag(2453958u, string.Format(CultureInfo.InvariantCulture, "Cannot change the PlatformVersion of SPSite Id={0} to the current version {1}.", new object[2] { ID, num }));
				}
			}
			bool administratorOperationMode = AdministratorOperationMode;
			AdministratorOperationMode = true;
			try
			{
				UpgradeManager.Upgrade(this, recursively);
			}
			finally
			{
				AdministratorOperationMode = administratorOperationMode;
			}
			if (sPUpgradeSiteSession.ErrorCount > 0)
			{
				UpgradeManager.Log.ErrorTag(4568989u, string.Format(CultureInfo.InvariantCulture, "Upgrade retry count [{0}].", new object[1] { UpgradeSessionInfo.RetryCount }));
				if (!string.IsNullOrEmpty(text))
				{
					UpgradeManager.Log.ErrorTag(4568990u, string.Format(CultureInfo.InvariantCulture, "Upgrade Requested by [{0}].", new object[1] { text }));
				}
			}
			if (flag && SiteSubscription != null)
			{
				if (sPUpgradeSiteSession.ErrorCount > 0)
				{
					ULSEvent.eventSiteVersionUpgradedWithErrors.Send(Url, RootWeb.WebTemplateId, SiteSubscription.Id.ToString());
					ULS.SendTraceTag(4761303u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Version upgrade for site {0} finished with errors. Template:{1}. Subscription:{2}.", Url, RootWeb.WebTemplateId, SiteSubscription.Id.ToString());
				}
				else
				{
					ULSEvent.eventSiteVersionUpgradedWithSuccess.Send(Url, RootWeb.WebTemplateId, SiteSubscription.Id.ToString());
					ULS.SendTraceTag(4761304u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Version upgrade for site {0} finished with success. Template:{1}. Subscription:{2}.", Url, RootWeb.WebTemplateId, SiteSubscription.Id.ToString());
				}
			}
			UpgradeManager.Log.InfoTag(2453959u, string.Format(CultureInfo.InvariantCulture, "Finished upgrading [{0}].", new object[1] { ToString() }));
		}
		else
		{
			UpgradeManager.Log.InfoTag(2453960u, string.Format(CultureInfo.InvariantCulture, "Triggering an SPSite Upgrade in its own site scoped upgrade session [{0}].", new object[1] { ToString() }));
			SPSiteUpgradeParameters sPSiteUpgradeParameters = new SPSiteUpgradeParameters();
			sPSiteUpgradeParameters.UpgradeType = SPSiteUpgradeType.BuildUpgrade;
			sPSiteUpgradeParameters.QueueOnly = false;
			sPSiteUpgradeParameters.ConsoleOutput = false;
			sPSiteUpgradeParameters.ThrowIfUpgradeNotNeeded = false;
			sPSiteUpgradeParameters.SendEmail = false;
			sPSiteUpgradeParameters.CheckConcurrentSiteUpgradeSession = true;
			sPSiteUpgradeParameters.Priority = 127;
			StartUpgradeBypassAllowUpgradeCheck(sPSiteUpgradeParameters);
			UpgradeManager.Log.InfoTag(2453961u, string.Format(CultureInfo.InvariantCulture, "Finished upgrading [{0}].", new object[1] { ToString() }));
		}
	}

	internal void StartUpgradeBypassAllowUpgradeCheck(SPSiteUpgradeParameters param)
	{
		if (NeedsB2BUpgrade)
		{
			NeedsB2BUpgrade = false;
		}
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			if (!param.SkipPreChecks)
			{
				if (!UpgradeManager.CanUpgrade(this))
				{
					throw new SPException(SPResource.GetString("SiteCollectionCannotBeUpgraded", Url));
				}
				if (!NeedsUpgradeByType(param.UpgradeType == SPSiteUpgradeType.VersionUpgrade, recursive: true))
				{
					if (param.ThrowIfUpgradeNotNeeded)
					{
						throw new SPException(SPResource.GetString("SiteCollectionDoesNotNeedUpgrade", Url));
					}
					return;
				}
			}
			SPUpgradeOperationFlags sPUpgradeOperationFlags = SPUpgradeOperationFlags.Recursive;
			if (param.ConsoleOutput)
			{
				sPUpgradeOperationFlags |= SPUpgradeOperationFlags.ConsoleOutput;
			}
			if (param.UpgradeType == SPSiteUpgradeType.VersionUpgrade)
			{
				sPUpgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
			}
			SPSiteUpgradeManager.QueueSiteCollectionForUpgrade(this, param.UpgradeType, param.SendEmail, param.Priority);
			if (!param.QueueOnly)
			{
				Invalidate();
				UpgradeManager.RunUpgradeSiteSession(this, sPUpgradeOperationFlags, param.SendEmail, param.CheckConcurrentSiteUpgradeSession);
			}
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal int FixDocumentsSortBehavior(string progId, int sortBehavior, int rowsLimit)
	{
		ULS.SendTraceTag(17835976u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Update site {0} progId {1} sortBehavior to {2}", ID, progId, sortBehavior);
		if (!ContentDatabase.SupportsFixSortBehavior)
		{
			throw new NotSupportedException();
		}
		int result = 0;
		SqlParameter RowCountFound;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSortBehavior(ID, progId, sortBehavior, rowsLimit, out RowCountFound))
		{
			sPSqlCommand.CommandTimeout = 0;
			SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				result = (int)RowCountFound.Value;
			}
			else
			{
				ULS.SendTraceTag(17835977u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Error when fix OneNote SortBehavior for [SPSite Url= {0}]. Return: {1}.", Url, sPSqlCommand.ReturnValue);
			}
		}
		return result;
	}

	internal void SendUpgradeSucceededMail()
	{
		try
		{
			if (IsEvalSite)
			{
				using (SPSite sourceSite = new SPSite(SourceSiteId))
				{
					System.Net.Mail.MailMessage evalSiteUpgradedMailMessage = MailMessages.GetEvalSiteUpgradedMailMessage(sourceSite, this);
					using SPSmtpClient sPSmtpClient = new SPSmtpClient(WebApplication);
					sPSmtpClient.TrySend(evalSiteUpgradedMailMessage);
					return;
				}
			}
			System.Net.Mail.MailMessage siteUpgradedMailMessage = MailMessages.GetSiteUpgradedMailMessage(this);
			using SPSmtpClient sPSmtpClient2 = new SPSmtpClient(WebApplication);
			sPSmtpClient2.TrySend(siteUpgradedMailMessage);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1856777u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: Source site not found for upgrade eval site {0}. Not sending upgrade email notification.", Url);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1856778u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception while sending upgrade succeeded mail for site {0}, Exception: {1}", Url, ex2);
		}
	}

	internal void SendUpgradeFailedMail()
	{
		try
		{
			System.Net.Mail.MailMessage siteUpgradeFailedMailMessage = MailMessages.GetSiteUpgradeFailedMailMessage(this);
			using SPSmtpClient sPSmtpClient = new SPSmtpClient(WebApplication);
			sPSmtpClient.TrySend(siteUpgradeFailedMailMessage);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1856779u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception while sending upgrade failed email {0}", ex);
		}
	}

	internal bool PreUpgradeHealthCheck()
	{
		SPUpgradeSiteSession sPUpgradeSiteSession = UpgradeManager.Session as SPUpgradeSiteSession;
		if (sPUpgradeSiteSession == null)
		{
			throw new SPException(SPResource.GetString("SiteCollectionMethodOutsideOfUpgrade"));
		}
		SPSiteHealthSummary sPSiteHealthSummary = RunHealthCheck(bRepair: true);
		bool flag = true;
		flag = sPSiteHealthSummary.FailedErrorCount == 0;
		UpgradeManager.Log.InfoTag(2453962u, string.Format(CultureInfo.InvariantCulture, "Running Site Health Checks for SPSite Id={0} Url={1}", new object[2] { ID, Url }));
		foreach (SPSiteHealthResult result in sPSiteHealthSummary.Results)
		{
			string[] array = result.MessageAsText.Split('\n');
			switch (result.Status)
			{
			case SPSiteHealthStatusType.Passed:
			{
				string[] array3 = array;
				foreach (string text2 in array3)
				{
					UpgradeManager.Log.InfoTag(2467078u, string.Format(CultureInfo.InvariantCulture, "Passed Health Rule {0}: {1}", new object[2]
					{
						result.Rule.Name,
						text2
					}));
				}
				break;
			}
			case SPSiteHealthStatusType.FailedWarning:
			{
				string[] array4 = array;
				foreach (string text3 in array4)
				{
					UpgradeManager.Log.WarningTag(2467079u, string.Format(CultureInfo.InvariantCulture, "Warning on Health Rule {0}: {1}", new object[2]
					{
						result.Rule.Name,
						text3
					}));
				}
				break;
			}
			case SPSiteHealthStatusType.FailedError:
			{
				flag = false;
				string[] array2 = array;
				foreach (string text in array2)
				{
					UpgradeManager.Log.ErrorTag(2467080u, string.Format(CultureInfo.InvariantCulture, "Failed Health Rule {0}: {1}", new object[2]
					{
						result.Rule.Name,
						text
					}));
				}
				break;
			}
			}
		}
		if (flag)
		{
			UpgradeManager.Log.InfoTag(2453966u, string.Format(CultureInfo.InvariantCulture, "Health Rules Passed with {0} successes, {1} warnings and {2} errors. Proceeding with upgrade of site ID={3}.", sPSiteHealthSummary.PassedCount, sPSiteHealthSummary.FailedWarningCount, sPSiteHealthSummary.FailedErrorCount, ID));
		}
		else
		{
			UpgradeManager.Log.ErrorTag(2453967u, string.Format(CultureInfo.InvariantCulture, "Health Rules Failed with {0} successes, {1} warnings and {2} errors. Cannot upgrade site ID={3}. Resolve the errors manually and try again.", sPSiteHealthSummary.PassedCount, sPSiteHealthSummary.FailedWarningCount, sPSiteHealthSummary.FailedErrorCount, ID));
		}
		return flag;
	}

	internal SPSiteHealthSummary RunHealthCheck()
	{
		return RunHealthCheck(Guid.Empty);
	}

	internal SPSiteHealthSummary RunHealthCheck(Guid ruleId)
	{
		return RunHealthCheck(ruleId, bRepair: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPSiteHealthSummary RunHealthCheck(Guid ruleId, bool bRepair)
	{
		return RunHealthCheck(ruleId, bRepair, bRunAlways: false);
	}

	[ClientCallableMethod]
	internal SPSiteHealthSummary RunHealthCheck(Guid ruleId, bool bRepair, bool bRunAlways)
	{
		SPSiteHealthChecker sPSiteHealthChecker = new SPSiteHealthChecker(this);
		return sPSiteHealthChecker.Test(ruleId, bRepair, bRunAlways);
	}

	internal SPSiteHealthSummary RunHealthCheck(bool bRepair)
	{
		return RunHealthCheck(Guid.Empty, bRepair);
	}

	internal SPSiteHealthSummary RunHealthCheck(bool bRepair, bool bRunAlways)
	{
		return RunHealthCheck(Guid.Empty, bRepair, bRunAlways);
	}

	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void CreatePreviewSPSite(bool upgrade, bool sendemail)
	{
		if (upgrade && (!AllowSelfServiceUpgrade || !AllowSelfServiceUpgradeEvaluation))
		{
			throw new InvalidOperationException();
		}
		CreatePreviewSPSiteBypassAllowUpgradeCheck(upgrade, sendemail);
	}

	internal void CreatePreviewSPSiteBypassAllowUpgradeCheck(bool upgrade, bool sendemail)
	{
		using SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(this);
		sPSiteAdministration.CreatePreviewSPSite(upgrade, sendemail);
	}

	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RunUpgradeSiteSession(bool versionUpgrade, bool queueOnly, bool sendEmail)
	{
		if (CompatibilityLevel >= 15)
		{
			versionUpgrade = false;
		}
		CheckSiteUpgradePermission(versionUpgrade);
		SPSiteUpgradeParameters sPSiteUpgradeParameters = new SPSiteUpgradeParameters();
		sPSiteUpgradeParameters.UpgradeType = (versionUpgrade ? SPSiteUpgradeType.VersionUpgrade : SPSiteUpgradeType.BuildUpgrade);
		sPSiteUpgradeParameters.QueueOnly = queueOnly;
		sPSiteUpgradeParameters.ConsoleOutput = false;
		sPSiteUpgradeParameters.ThrowIfUpgradeNotNeeded = true;
		sPSiteUpgradeParameters.SendEmail = sendEmail;
		sPSiteUpgradeParameters.CheckConcurrentSiteUpgradeSession = true;
		sPSiteUpgradeParameters.Priority = (byte)(versionUpgrade ? 10 : 127);
		StartUpgradeBypassAllowUpgradeCheck(sPSiteUpgradeParameters);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void QueueForNightlyVersionUpgrade(bool sendEmail)
	{
		CheckSiteUpgradePermission(versionUpgrade: true);
		QueueForNightlyVersionUpgradeInternal(sendEmail);
	}

	internal void QueueForNightlyVersionUpgradeInternal(bool sendEmail)
	{
		SPSiteUpgradeParameters sPSiteUpgradeParameters = new SPSiteUpgradeParameters();
		sPSiteUpgradeParameters.UpgradeType = SPSiteUpgradeType.VersionUpgrade;
		sPSiteUpgradeParameters.QueueOnly = true;
		sPSiteUpgradeParameters.ConsoleOutput = false;
		sPSiteUpgradeParameters.ThrowIfUpgradeNotNeeded = true;
		sPSiteUpgradeParameters.SendEmail = sendEmail;
		sPSiteUpgradeParameters.CheckConcurrentSiteUpgradeSession = false;
		sPSiteUpgradeParameters.Priority = byte.MaxValue;
		StartUpgradeBypassAllowUpgradeCheck(sPSiteUpgradeParameters);
	}

	private void CheckSiteUpgradePermission(bool versionUpgrade)
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator() && !OpenWeb().UserIsSiteAdmin)
		{
			throw new InvalidOperationException();
		}
		if (versionUpgrade && !AllowSelfServiceUpgrade)
		{
			throw new SPException(SPResource.GetString("SiteUpgradeNotAllowed", Url));
		}
	}

	internal virtual void ValidateAsMigrationTarget(ServiceExtensionType serviceType)
	{
		ULS.SendTraceTag(5309530u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Validating site collection with ID {0} as migration target for service type '{1}'", ID, serviceType);
		if (ReadOnly)
		{
			throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", ID, "ReadOnly"));
		}
		if (MaintenanceMode)
		{
			throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", ID, "MaintenanceMode"));
		}
		if (Upgrading)
		{
			throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", ID, "Upgrading"));
		}
		if (WebApplication.IsAdministrationWebApplication)
		{
			throw new InvalidOperationException(SPResource.GetString("CentralAdminSiteCollectionCannotBeUsedForMigration", ID));
		}
	}

	private string GetSubscriptionName()
	{
		SPSiteSubscriptionSettingsManager sPSiteSubscriptionSettingsManager = null;
		string text = null;
		sPSiteSubscriptionSettingsManager = SPSiteSubscriptionSettingsManager.Local;
		if (sPSiteSubscriptionSettingsManager == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(885836u, ULSCat.msoulscat_WSS_AppDeployment, "SubscriptionSettingsNotConfigured");
		}
		SPSiteSubscriptionIdentifier sPSiteSubscriptionIdentifier = null;
		sPSiteSubscriptionIdentifier = ((m_Subscription != null) ? m_Subscription.Id : SPSiteSubscriptionIdentifier.Default);
		ULS.SendTraceTag(2462029u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve subscription name. Site Id is {0} Url is {1} Subscription Id is {2}.", ID, Url, sPSiteSubscriptionIdentifier.ToString());
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(sPSiteSubscriptionIdentifier);
		if (string.IsNullOrEmpty(settings.Name))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(885837u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteSubscriptionMetadataForSiteNotFound", Url);
		}
		text = settings.Name;
		ULS.SendTraceTag(2462030u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Subscription name retrieved. Site Id is {0} Url is {1} Subscription Id is {2} Subscription Name is {3}.", ID, Url, sPSiteSubscriptionIdentifier.ToString(), text);
		return text;
	}

	private void SetAppSiteDomainPrefix(bool overwrite, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls)
	{
		if (string.IsNullOrEmpty(subscriptionName))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462031u, ULSCat.msoulscat_WSS_AppDeployment, "subscriptionName", typeof(ArgumentNullException));
		}
		if (string.IsNullOrEmpty(appSiteDomainId))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462032u, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
		}
		ULS.SendTraceTag(2462033u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to write app site domain prefix to content db. Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", ID, Url, subscriptionName, appSiteDomainId);
		ContentDatabase.SetAppSiteDomainPrefix(ID, subscriptionName, appSiteDomainId, siteUrls);
		ULS.SendTraceTag(2462034u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix was written to content db. Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", ID, Url, subscriptionName, appSiteDomainId);
		if (string.Compare(appSiteDomainId, m_appSiteDomainId, StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(subscriptionName, m_subscriptionName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			if (string.IsNullOrEmpty(m_appSiteDomainPrefix) || string.IsNullOrEmpty(m_subscriptionName) || string.IsNullOrEmpty(m_appSiteDomainId))
			{
				ULS.SendTraceTag(2462035u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App site domain prefix for site {0} (Id is {1}) could not be refreshed.", ID, Url);
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462036u, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainPrefix", typeof(ArgumentException));
			}
		}
	}

	[ClientCallableMethod]
	public bool DeleteMigrationJob(Guid id)
	{
		throw new InvalidOperationException();
	}

	internal SPMigrationJobStatusCollection GetMigrationStatus(Guid jobGuid, out Guid migrationType)
	{
		throw new InvalidOperationException();
	}

	private SPMigrationJobStatusCollection GetMigrationStatusCore(Guid jobGuid, Guid migrationType)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPMigrationJobStatusCollection GetMigrationStatus()
	{
		Guid migrationType;
		return GetMigrationStatus(Guid.Empty, out migrationType);
	}

	[ClientCallableMethod]
	public SPMigrationJobState GetMigrationJobStatus(Guid id)
	{
		Guid migrationType;
		SPMigrationJobStatusCollection migrationStatus = GetMigrationStatus(id, out migrationType);
		if (migrationStatus.Count <= 0)
		{
			return SPMigrationJobState.None;
		}
		return migrationStatus[id].JobState;
	}

	[ClientCallableMethod]
	public Guid CreateMigrationJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri)
	{
		ULS.SendTraceTag(7681806u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating standard migration job.");
		SPLocationParametersAzure spLocationParameters = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
		SPImportMigrationParameters sPImportMigrationParameters = new SPImportMigrationParameters();
		sPImportMigrationParameters.WebId = gWebId;
		SPImportMigrationParameters spMigrationParameters = sPImportMigrationParameters;
		return CreateMigrationJobEx(spLocationParameters, spMigrationParameters, 0L);
	}

	[ClientCallableMethod]
	public Guid CreateMigrationJobEncrypted(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, EncryptionOption options)
	{
		ULS.SendTraceTag(16835936u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating encrypted migration job.");
		SPLocationParametersAzure spLocationParameters = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
		SPImportMigrationParameters sPImportMigrationParameters = new SPImportMigrationParameters();
		sPImportMigrationParameters.WebId = gWebId;
		sPImportMigrationParameters.Key = options.AES256CBCKey;
		sPImportMigrationParameters.EncryptionMethod = SPMigrationJobEncryptionMethod.AES256CBC;
		SPImportMigrationParameters spMigrationParameters = sPImportMigrationParameters;
		return CreateMigrationJobEx(spLocationParameters, spMigrationParameters, 0L);
	}

	[ClientCallableMethod]
	public Guid CreateMigrationIngestionJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, IngestionTaskKey ingestionTaskKey)
	{
		ULS.SendTraceTag(16835937u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating IngestionTask migration job.");
		SPImportIngestionMigrationParameters sPImportIngestionMigrationParameters = new SPImportIngestionMigrationParameters();
		sPImportIngestionMigrationParameters.IngestionTaskKey = ingestionTaskKey;
		sPImportIngestionMigrationParameters.WebId = gWebId;
		SPImportIngestionMigrationParameters spMigrationParameters = sPImportIngestionMigrationParameters;
		SPLocationParametersAzure spLocationParameters = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
		return CreateMigrationJobEx(spLocationParameters, spMigrationParameters, 0L);
	}

	private Guid CreateMigrationJobEx(SPLocationParameters spLocationParameters, SPMigrationParameters spMigrationParameters, long totalBytes = 0L)
	{
		Guid.NewGuid();
		_ = Guid.Empty;
		using (new SPReliabilityMonitor("SPSite_CreateMigrationJob", TaggingUtilities.ReserveTag(7164504u), TaggingUtilities.ReserveTag(7164505u), TaggingUtilities.ReserveTag(7164506u), string.Empty, (SiteSubscription != null) ? ((Guid)SiteSubscription.Id) : Guid.Empty, null, null, SPLogType.Diagnostic))
		{
			throw new InvalidOperationException();
		}
	}

	internal static bool IsCurrentRequestFromSpoFarm()
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void MultiGeoCopyJob(Guid jobId, int userId, byte[] binaryPayload)
	{
		throw new InvalidOperationException();
	}

	private SPCopyMigrationInfo CreateCopyJobInternal(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options, Guid correlationId, bool? runOnFE, long totalBytes = 0L)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	[Obsolete("Use CreateCopyJobs instead")]
	public SPCopyMigrationInfo CreateCopyJob(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	public List<SPCopyMigrationInfo> CreateCopyJobs(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options)
	{
		throw new InvalidOperationException();
	}

	private void GetCopyJobSplitThreasholds(out int maxBatchSize, out int minBatchSize, out long maxFECopySize, out int maxBOTJobs)
	{
		maxBatchSize = 5;
		minBatchSize = 1;
		maxFECopySize = 209715200L;
		maxBOTJobs = 50;
		if (SPFarm.Local.Properties.ContainsKey("MaxParallelCopyJobs") && int.TryParse(SPFarm.Local.Properties["MaxParallelCopyJobs"].ToString(), out var result) && result >= 1 && result <= 5)
		{
			maxBatchSize = result;
		}
		if (SPFarm.Local.Properties.ContainsKey("MinParallelCopyJobs") && int.TryParse(SPFarm.Local.Properties["MinParallelCopyJobs"].ToString(), out result) && result >= 1 && result <= maxBatchSize)
		{
			minBatchSize = result;
		}
		if (SPFarm.Local.Properties.ContainsKey("MaxFECopySizeMB") && int.TryParse(SPFarm.Local.Properties["MaxFECopySizeMB"].ToString(), out result) && result >= 1)
		{
			maxFECopySize = result * 1024 * 1024;
		}
		if (SPFarm.Local.Properties.ContainsKey("MaxBOTJobs") && int.TryParse(SPFarm.Local.Properties["MaxBOTJobs"].ToString(), out result) && result >= 1)
		{
			maxBOTJobs = result;
		}
	}

	private void VerifyCopyReadiness(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options, SPWeb sourceWeb, out Dictionary<SPListItem, int> invalidSourceItems, out Dictionary<Uri, SPListItem> validExportObjects)
	{
		invalidSourceItems = new Dictionary<SPListItem, int>();
		validExportObjects = new Dictionary<Uri, SPListItem>();
		if (SPFarm.Local.IsCNHosted == true)
		{
			string output = $"CreateCopyJobs is not enabled in this environment: [id={ID}] [url={Url}]";
			ULS.SendTraceTag(23393234u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, output);
			throw new SPExperimentalFeatureException();
		}
		SPList sPList = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sourceWeb.GetList(Uri.UnescapeDataString(exportObjectUris[0].AbsoluteUri)) : sourceWeb.GetList(SPResourcePath.FromUri(exportObjectUris[0])));
		if (sPList.IrmEnabled)
		{
			string text = SPResource.GetString("CopyMoveNotSupportedOnIRMLibrary");
			ULS.SendTraceTag(25483290u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text);
			throw new SPException(text, -2147213295);
		}
		if (options.IsMoveMode)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MoveMigration) || !ContentDatabase.SupportsExportListItemETagVersion)
			{
				string output2 = $"CreateCopyJobs in move mode is not enabled on for target site: [id={ID}] [url={Url}]";
				ULS.SendTraceTag(24699468u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, output2);
				throw new SPExperimentalFeatureException();
			}
			options.IgnoreVersionHistory = false;
		}
		bool flag = false;
		if (!Exists(destinationUri.GetLeftPart(UriPartial.Authority)))
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MultiGeoCopyJob))
			{
				throw new SPException($"Multi-Geo scenario not enabled. [Source Url={exportObjectUris[0].ToString()}] [Destination Url={destinationUri.ToString()}]", -2147213281);
			}
			try
			{
				MultiGeoCopyRestApiClient multiGeoCopyRestApiClient = new MultiGeoCopyRestApiClient(destinationUri, exportObjectUris[0]);
				multiGeoCopyRestApiClient.SendRESTResquestGetSite();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25515614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, ex.Message);
				throw new SPException(SPResource.GetString("TargetSiteUrlError"), -2147213280);
			}
			flag = true;
		}
		try
		{
			new SPRemoteWeb(exportObjectUris[0].ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25211228u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex2.ToString());
			throw new SPException(ex2.Message, -2147213284);
		}
		if (!flag)
		{
			try
			{
				new SPRemoteWeb(destinationUri.ToString());
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(25211229u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex3.ToString());
				throw new SPException(ex3.Message, -2147213283);
			}
		}
		SPWeb sPWeb = null;
		MultiGeoCopyRestApiClient multiGeoCopyRestApiClient2 = new MultiGeoCopyRestApiClient(destinationUri, exportObjectUris[0], UserToken);
		bool flag2 = false;
		Guid guid = Guid.NewGuid();
		Uri uri = new Uri($"{destinationUri.AbsoluteUri}/VerifyPerm({guid})");
		string text2 = string.Empty;
		try
		{
			if (options.IsMoveMode || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
			{
				if (!flag)
				{
					using SPSite sPSite = new SPSite(destinationUri.ToString(), UserToken);
					sPWeb = sPSite.OpenWeb();
				}
				else
				{
					try
					{
						ULS.SendTraceTag(26019844u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get web relative URL for later use to get list schema.");
						XmlDocument xmlDocument = new XmlDocument();
						using HttpWebResponse httpWebResponse = multiGeoCopyRestApiClient2.SendRESTResquestGetWebRelativeURL(destinationUri);
						using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
						string xml = streamReader.ReadToEnd();
						xmlDocument.LoadXml(xml);
						XmlNode xmlNode = xmlDocument.GetElementsByTagName("d:Url")[0];
						text2 = (multiGeoCopyRestApiClient2.targetWebUrl = xmlNode.InnerText);
						ULS.SendTraceTag(26071189u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get web relative URL {0} from REST request.", text2);
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(26019845u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo Move: Failed to get target web due to error {0}", ex4);
						throw;
					}
				}
			}
			string text3 = string.Empty;
			foreach (Uri uri2 in exportObjectUris)
			{
				string text4 = uri2.AbsoluteUri.TrimEnd('/');
				if (string.IsNullOrEmpty(text3))
				{
					text3 = text4.Substring(0, text4.LastIndexOf('/'));
				}
				else if (!text3.Equals(text4.Substring(0, text4.LastIndexOf('/')), StringComparison.InvariantCultureIgnoreCase))
				{
					string text5 = SPResource.GetString("CopyMoveObjectsNotFromSameLevel");
					ULS.SendTraceTag(23373966u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text5);
					throw new SPException(text5, -2147213288);
				}
				bool flag3 = false;
				SPListItem sPListItem = null;
				try
				{
					sPListItem = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sourceWeb.GetListItem(text4) : sourceWeb.GetListItem(SPResourcePath.FromUri(uri2)));
					if (sPList == null)
					{
						sPList = sPListItem.ParentList;
					}
					if (sPListItem.Folder != null && sPListItem.Folder.CheckExists() && destinationUri.AbsoluteUri.StartsWith(uri2.AbsoluteUri, StringComparison.InvariantCultureIgnoreCase))
					{
						string text6 = SPResource.GetString("DestinationCannotBeSubfolderOfSource", destinationUri.AbsoluteUri, uri2.AbsoluteUri);
						ULS.SendTraceTag(24928281u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text6);
						throw new SPException(text6, -2147213287);
					}
					if (options.IsMoveMode && sPListItem.File != null && sPListItem.File.LockId != null)
					{
						invalidSourceItems.Add(sPListItem, -2147024684);
						flag3 = true;
					}
					else
					{
						if ((!SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") && options.NameConflictBehavior != SPMigrationNameConflictBehavior.Fail) || (!options.IsMoveMode && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct)))
						{
							continue;
						}
						string text7 = $"{destinationUri.ToString().TrimEnd('/')}/{System.IO.Path.GetFileName(uri2.AbsolutePath.TrimEnd('/'))}";
						if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
						{
							text7 = $"{destinationUri.AbsoluteUri.TrimEnd('/')}/{System.IO.Path.GetFileName(uri2.AbsolutePath.TrimEnd('/'))}";
						}
						Uri uri3 = new Uri(text7);
						if (!flag)
						{
							SPListItem sPListItem2 = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb.GetListItem(text7) : sPWeb.GetListItem(SPResourcePath.FromUri(uri3)));
							if ((sPListItem2.Folder != null && sPListItem2.Folder.CheckExists()) || (sPListItem2.File != null && sPListItem2.File.CheckExists()))
							{
								invalidSourceItems.Add(sPListItem, -2147024713);
								flag3 = true;
							}
							continue;
						}
						ULS.SendTraceTag(25515615u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move: Sent information to target site to verify if root objects {0} exist", uri3);
						bool flag4 = false;
						bool flag5 = false;
						try
						{
							flag4 = multiGeoCopyRestApiClient2.SendRESTResquestGetFileExists(uri3);
						}
						catch (WebException ex5)
						{
							if (((HttpWebResponse)ex5.Response).StatusCode != HttpStatusCode.NotFound)
							{
								ULS.SendTraceTag(25515616u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, ex5.Message);
								throw;
							}
						}
						try
						{
							flag5 = multiGeoCopyRestApiClient2.SendRESTResquestGetFolderExists(uri3);
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(25515617u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, ex6.Message);
							throw;
						}
						if (flag4 || flag5)
						{
							invalidSourceItems.Add(sPListItem, -2147024713);
							flag3 = true;
						}
						continue;
					}
				}
				catch (FileNotFoundException)
				{
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(25446619u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to check target item existence due to error {0}", ex8);
					throw;
				}
				finally
				{
					if (!flag3 && sPListItem != null)
					{
						validExportObjects.Add(uri2, sPListItem);
					}
				}
			}
			SPList sPList2 = null;
			if (options.IsMoveMode && !options.AllowSmallerVersionLimitOnDestination && !SPKillSwitch.IsActivated(new Guid("1504b09d-d2cb-4408-93d4-74a87b0ad2e4"), "02/13/2018", "MoreLoggingForMove") && !flag)
			{
				try
				{
					sPList2 = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb.GetList(Uri.UnescapeDataString(destinationUri.AbsoluteUri)) : sPWeb.GetList(SPResourcePath.FromUri(destinationUri)));
					bool flag6 = false;
					string text8 = SPResource.GetString("DestinationHasSmallerVersionLimit");
					if (sPList2.MajorVersionLimit < sPList.MajorVersionLimit)
					{
						flag6 = true;
						ULS.SendTraceTag(36231235u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, text8);
					}
					if (sPList2.MajorWithMinorVersionsLimit < sPList.MajorWithMinorVersionsLimit)
					{
						flag6 = true;
						ULS.SendTraceTag(36231236u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, text8);
					}
					if (sPList2.ForceCheckout)
					{
						ULS.SendTraceTag(36231234u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy/move destination requires checkout");
					}
					if (sPList2.EnableModeration)
					{
						ULS.SendTraceTag(36315780u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy/move destination requires content approval");
					}
					if (flag6)
					{
						throw new SPException(text8, -2147213278);
					}
				}
				catch (Exception ex9)
				{
					ULS.SendTraceTag(36275600u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get target list to evaluate version limit mismatch due to error {0}", ex9);
					throw;
				}
			}
			if (options.IsMoveMode && !options.AllowSchemaMismatch && sPList != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (!flag)
				{
					if (sPList2 == null)
					{
						try
						{
							sPList2 = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb.GetList(Uri.UnescapeDataString(destinationUri.AbsoluteUri)) : sPWeb.GetList(SPResourcePath.FromUri(destinationUri)));
						}
						catch (Exception ex10)
						{
							ULS.SendTraceTag(25446620u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get target list to evaluate schema mismatch due to error {0}", ex10);
							throw;
						}
					}
				}
				else
				{
					try
					{
						ULS.SendTraceTag(25715715u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get target list [{0}] schema.", destinationUri);
						XmlDocument xmlDocument2 = new XmlDocument();
						using HttpWebResponse httpWebResponse2 = multiGeoCopyRestApiClient2.SendRESTResquestGetListFields(new Uri(text2), destinationUri);
						using StreamReader streamReader2 = new StreamReader(httpWebResponse2.GetResponseStream());
						string xml2 = streamReader2.ReadToEnd();
						xmlDocument2.LoadXml(xml2);
						XmlNodeList elementsByTagName = xmlDocument2.GetElementsByTagName("m:properties");
						foreach (XmlNode item in elementsByTagName)
						{
							string key = ((item["d:InternalName"] == null) ? "" : item["d:InternalName"].InnerText);
							string value = ((item["d:TypeAsString"] == null) ? "" : item["d:TypeAsString"].InnerText);
							dictionary.Add(key, value);
						}
					}
					catch (WebException ex11)
					{
						ULS.SendTraceTag(25715716u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo: Failed to get target list schema using REST API due to error {0}", ex11);
						throw;
					}
					catch (Exception ex12)
					{
						ULS.SendTraceTag(25715717u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo: Failed to get target list's schema to evaluate if mismatch due to error {0}", ex12);
						throw;
					}
				}
				foreach (SPField field in sPList.Fields)
				{
					string internalName = field.InternalName;
					if (field.FromBaseType || field.Hidden || field.Group.Equals("_Hidden") || field.Type == SPFieldType.Computed || field.Type == SPFieldType.Calculated || string.IsNullOrEmpty(internalName) || (internalName.Equals("IsMyDocuments") && field.Type == SPFieldType.Boolean) || internalName.Equals("_STS_x0020_Hashtags"))
					{
						continue;
					}
					if (!flag)
					{
						SPField fieldByInternalName = sPList2.Fields.GetFieldByInternalName(internalName, bThrowException: false);
						if (fieldByInternalName == null || field.Type != fieldByInternalName.Type)
						{
							string text9 = SPResource.GetString("MoveMismatchSchema", internalName, field.Type.ToString(), sourceWeb.Site.RootWebTemplateId.ToString(), sPWeb.Site.RootWebTemplateId.ToString(), exportObjectUris.Length);
							ULS.SendTraceTag(25282269u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text9);
							throw new SPException(text9, -2147213282);
						}
					}
					else if (!dictionary.ContainsKey(internalName) || !string.Equals(dictionary[internalName], field.Type.ToString(), StringComparison.InvariantCultureIgnoreCase))
					{
						string text10 = SPResource.GetString("MoveMismatchSchema", internalName, field.Type.ToString(), sourceWeb.Site.RootWebTemplateId.ToString(), string.Empty, exportObjectUris.Length);
						ULS.SendTraceTag(25715718u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text10);
						throw new SPException(text10, -2147213282);
					}
				}
			}
			if (!options.IsMoveMode && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
			{
				return;
			}
			if (!flag)
			{
				SPFile sPFile = null;
				try
				{
					sPFile = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb.Files.Add(uri.AbsolutePath, new MemoryStream(0), new SPFileCollectionAddParameters
					{
						Overwrite = true
					}) : sPWeb.Files.Add(SPResourcePath.FromUri(uri), new MemoryStream(0), new SPFileCollectionAddParameters
					{
						Overwrite = true
					}));
					return;
				}
				catch (UnauthorizedAccessException ex13)
				{
					string text11 = SPResource.GetString("DestinationPermissionCheckFailure", ex13.Message);
					ULS.SendTraceTag(25211230u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text11);
					throw new SPException(text11, -2147213285);
				}
				catch (Exception ex14)
				{
					ULS.SendTraceTag(25211231u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to create dummy file at destination due to error {0}", ex14);
					return;
				}
				finally
				{
					if (sPFile != null)
					{
						try
						{
							if (!SPKillSwitch.IsActivated(new Guid("3ae454d3-c7c2-4286-9423-5252822f2a2d"), "01/18/2017", "CheckInDummyFile") && sPFile.CheckedOutByUser != null)
							{
								sPFile.CheckIn("System check in");
							}
							using SPSite sPSite2 = new SPSite(destinationUri.ToString(), SPUserToken.SystemAccount);
							using SPWeb sPWeb2 = sPSite2.OpenWeb();
							SPFile sPFile2 = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb2.GetFile(sPFile.Url) : sPWeb2.GetFile(sPFile.Path));
							if (!SPKillSwitch.IsActivated(new Guid("5641f632-c6f9-4527-a66e-85264b915977"), "01/18/2017", "DeleteByRetentionDummyFile"))
							{
								sPFile2.DeleteByRetention();
							}
							else
							{
								sPFile2.Delete();
							}
						}
						catch (Exception ex15)
						{
							ULS.SendTraceTag(25446621u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to cleanup dummy file '{0}' at destination. Error: {1}", uri, ex15);
						}
					}
				}
			}
			ULS.SendTraceTag(25515618u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move: Sent information to target site to verify if user has permission to add file");
			try
			{
				multiGeoCopyRestApiClient2.SendRESTResquestAddFile(destinationUri, $"VerifyPerm({guid})");
				flag2 = true;
			}
			catch (WebException ex16)
			{
				ULS.SendTraceTag(25515619u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Cross-Geo Failed to create dummy file at destination: {0}. Error: {1}", destinationUri, ex16);
				string strMessage = SPResource.GetString("DestinationPermissionCheckFailure", ex16.Message);
				HttpStatusCode statusCode = ((HttpWebResponse)ex16.Response).StatusCode;
				if (statusCode == HttpStatusCode.Unauthorized || statusCode == HttpStatusCode.Forbidden)
				{
					throw new SPException(strMessage, -2147213285);
				}
			}
		}
		finally
		{
			if (flag2 && flag)
			{
				try
				{
					multiGeoCopyRestApiClient2.SendRESTResquestDeleteFile(uri);
				}
				catch (Exception ex17)
				{
					ULS.SendTraceTag(26019846u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to cleanup dummy file '{0}' at destination. Error: {1}", uri, ex17);
				}
			}
			sPWeb?.Dispose();
		}
	}

	private SPCopyMigrationInfo CreateFakedCopyJobForReportingOnly(Dictionary<SPListItem, int> invalidSourceItems)
	{
		if (invalidSourceItems == null || invalidSourceItems.Count == 0)
		{
			throw new ArgumentNullException("invalidSourceItems");
		}
		Guid jobId = Guid.NewGuid();
		SPProvisionedMigrationQueueInfo sPProvisionedMigrationQueueInfo = ProvisionMigrationQueue();
		SPOContainerEncryptionInfo sPOContainerEncryptionInfo = new SPOContainerEncryptionInfo();
		DeploymentRealtimeLogger deploymentRealtimeLogger = new DeploymentRealtimeLogger(jobId, 0, sPProvisionedMigrationQueueInfo.JobQueueUri.AbsoluteUri, AzureHelperObj.GetAbsMigrationResourceSas(AbsMigrationResourceType.DebugQueue).AbsoluteUri, sPOContainerEncryptionInfo.GetKey(), SPMigrationJobEncryptionMethod.AES256CBC, SPMigrationType.Copy, SPDeploymentDirection.MoveCleanup);
		deploymentRealtimeLogger.LogJobStart(ID.ToString(), Url, RootWeb.ID.ToString(), ContentDatabaseId.ToString(), SiteSubscription.Id.ToString(), null);
		foreach (SPListItem key in invalidSourceItems.Keys)
		{
			SPFileSystemObjectType fileSystemObjectType = key.FileSystemObjectType;
			int num = invalidSourceItems[key];
			string empty = string.Empty;
			empty = num switch
			{
				-2147024713 => SPResource.GetString("UrlAlreadyExists", key.LeafName), 
				-2147024684 => SPResource.GetString("FileIsLockedError", key.Url), 
				_ => throw new SPException("Unknown error code for blocking objects from copy/move", num), 
			};
			deploymentRealtimeLogger.LogJobError(DeploymentLogSeverity.Error.ToString(), new Dictionary<RealTimerLoggerErrorField, string>
			{
				{
					RealTimerLoggerErrorField.ObjectType,
					fileSystemObjectType.ToString()
				},
				{
					RealTimerLoggerErrorField.Url,
					key.Url
				},
				{
					RealTimerLoggerErrorField.Id,
					key.UniqueId.ToString()
				},
				{
					RealTimerLoggerErrorField.SourceListItemIntId,
					key.ID.ToString()
				},
				{
					RealTimerLoggerErrorField.ErrorCode,
					num.ToString()
				},
				{
					RealTimerLoggerErrorField.Message,
					empty
				}
			});
			ULS.SendTraceTag(25252299u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "[0] Error: {1} [{2}] is invalid due to {3}. Skip copying it.", num, fileSystemObjectType.ToString(), key.Url, empty);
		}
		deploymentRealtimeLogger.LogJobEnd(null);
		SPCopyMigrationInfo sPCopyMigrationInfo = new SPCopyMigrationInfo();
		sPCopyMigrationInfo.JobId = jobId;
		sPCopyMigrationInfo.JobQueueUri = sPProvisionedMigrationQueueInfo.JobQueueUri;
		sPCopyMigrationInfo.EncryptionKey = sPOContainerEncryptionInfo.GetKey();
		return sPCopyMigrationInfo;
	}

	private List<Task> SplitCopyJob(Uri destinationUri, SPCopyMigrationOptions options, int avgObjectsPerJob, Dictionary<Uri, long> objectsToSplit, List<Uri> objectsToFilterOut, bool runOnFE)
	{
		List<Task> list = new List<Task>();
		List<Uri> list2 = new List<Uri>();
		Guid currentCorrelationId = ULS.CorrelationGetVisibleID();
		long num = 0L;
		foreach (Uri key in objectsToSplit.Keys)
		{
			if (objectsToFilterOut != null && objectsToFilterOut.Contains(key))
			{
				continue;
			}
			list2.Add(key);
			num += objectsToSplit[key];
			if (list2.Count >= avgObjectsPerJob)
			{
				Uri[] objects = list2.ToArray();
				long jobSizeInBytes = num;
				list.Add(Task.Factory.StartNew(() => CreateCopyJobInternal(objects, destinationUri, options, currentCorrelationId, runOnFE, jobSizeInBytes)));
				list2.Clear();
				num = 0L;
			}
		}
		if (list2.Count > 0)
		{
			Uri[] objects2 = list2.ToArray();
			long jobSizeInBytes2 = num;
			list.Add(Task.Factory.StartNew(() => CreateCopyJobInternal(objects2, destinationUri, options, currentCorrelationId, runOnFE, jobSizeInBytes2)));
			list2.Clear();
		}
		return list;
	}

	[ClientCallableMethod]
	public SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo)
	{
		return GetCopyJobProgress(copyJobInfo, keepMostRecentStatusPerJob: false);
	}

	internal SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo, bool keepMostRecentStatusPerJob)
	{
		throw new InvalidOperationException();
	}

	private bool CanStartCopyJobLocally(Uri[] exportObjectUris)
	{
		int result = 10;
		if (SPFarm.Local.Properties.ContainsKey("LocalCopyMaxFileSizeInMB") && !int.TryParse(SPFarm.Local.Properties["LocalCopyMaxFileSizeInMB"].ToString(), out result))
		{
			result = 10;
		}
		using SPSite sPSite = new SPSite(exportObjectUris[0].ToString());
		long num = 0L;
		foreach (Uri uri in exportObjectUris)
		{
			try
			{
				SPListItem listItem = sPSite.RootWeb.GetListItem(uri.AbsoluteUri);
				if (listItem.Folder != null && listItem.Folder.ItemCount > 0)
				{
					ULS.SendTraceTag(21086368u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally as it contains a folder {0}", uri.AbsoluteUri);
					return false;
				}
				long result2 = 0L;
				if (long.TryParse(listItem["File_x0020_Size"].ToString(), out result2))
				{
					num += result2;
					if (num >= result * 1024 * 1024)
					{
						ULS.SendTraceTag(21304338u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally as the total job size greater than defined threshold. Job size: {0}; Threshold is {1}", num, result * 1024 * 1024);
						return false;
					}
					continue;
				}
				ULS.SendTraceTag(21304339u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally due to failure to get file size for source url {0}", uri.AbsoluteUri);
				return false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21086369u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy Job: failed to get list item for export object uri {0}. Do not start copy job locally. Error is: {1}", uri.AbsoluteUri, ex);
				return false;
			}
		}
		ULS.SendTraceTag(21086370u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: ready to start copy job on local machine. Max file size threshold: {0}, current job size: {1}", result * 1024 * 1024, num);
		return true;
	}

	private bool IsSPOResource(Uri azureContainerSourceUri, Uri azureContainerManifestUri, byte[] key, Uri azureJobQueueUri)
	{
		switch (AbsHostServices.CheckSPOResourceMetadata(SiteSubscription.Id, azureContainerSourceUri, azureContainerManifestUri, key, azureJobQueueUri, DateTime.UtcNow))
		{
		case SPOResourceMetadataResult.InvalidSPOResource:
			throw new SPException(SPResource.GetString("InvalidSPOContainer"));
		case SPOResourceMetadataResult.ValidSPOResource:
			return true;
		case SPOResourceMetadataResult.None:
			ULS.SendTraceTag(17962057u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Error in checking SPOResource metadata. Assuming customer resource");
			return false;
		case SPOResourceMetadataResult.ValidCustomerResource:
			return false;
		default:
			return false;
		}
	}

	private void VerifyAzureResources(SPLocationParametersAzure azureParameters, SPMigrationParameters spMigrationParameters, SPReliabilityMonitor monitor, Guid jobId)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	public SPProvisionedMigrationContainersInfo ProvisionMigrationContainers()
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	public SPProvisionedMigrationQueueInfo ProvisionMigrationQueue()
	{
		throw new InvalidOperationException();
	}

	internal void InitGroupId(Guid groupId)
	{
		m_groupId = groupId;
		m_groupIdInited = true;
	}

	private void SaveGroupId(Guid groupId)
	{
		VerifyAttachState();
		if (!ContentDatabase.SupportsSiteGroupIdAndClassification)
		{
			throw new NotSupportedException();
		}
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			Request.SetSiteGroupId(Url, groupId, bRequireCentralAdmin: false);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal void InitClassification(string classification)
	{
		m_siteClassification = classification;
		m_siteClassificationInited = true;
	}

	private void SaveClassification(string classification)
	{
		VerifyAttachState();
		if (!ContentDatabase.SupportsSiteGroupIdAndClassification)
		{
			throw new NotSupportedException();
		}
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			Request.SetSiteClassification(Url, classification, bRequireCentralAdmin: false);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal void InitSharingProperties(string strSharingProperties)
	{
		if (m_sharingProperties == null)
		{
			m_sharingProperties = new SPSharingProperties();
		}
		m_sharingProperties.DeserializeFromString(strSharingProperties);
	}

	private void SaveSharingProperties()
	{
		VerifyAttachState();
		if (!ContentDatabase.SupportsSiteSharingProperties)
		{
			throw new NotSupportedException();
		}
		bool administratorOperationMode = AdministratorOperationMode;
		AdministratorOperationMode = true;
		try
		{
			Request.SetSiteSharingProperties(Url, SharingProperties.SerializeToString(), bRequireCentralAdmin: false);
		}
		finally
		{
			AdministratorOperationMode = administratorOperationMode;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void UpdateSharingDefaults(SharingLinkKind linkType, Microsoft.SharePoint.Sharing.Role linkPermission)
	{
		if (!ContentDatabase.SupportsSiteSharingProperties)
		{
			throw new NotSupportedException();
		}
		bool flag = false;
		if (SharingProperties.DefaultLinkType != linkType)
		{
			flag = true;
			AuditDefaultLinkTypeUpdate(linkType);
			SharingProperties.DefaultLinkType = linkType;
		}
		if (SharingProperties.DefaultLinkPermission != linkPermission)
		{
			flag = true;
			AuditDefaultLinkPermissionUpdate(linkPermission);
			SharingProperties.DefaultLinkPermission = linkPermission;
		}
		if (flag)
		{
			SaveSharingProperties();
		}
	}

	private void AuditDefaultLinkTypeUpdate(SharingLinkKind newLinkType)
	{
		if (SPAuditLog.Enabled)
		{
			SharingLinkKind defaultLinkType = DefaultLinkType;
			if (defaultLinkType != newLinkType)
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.DefaultShareLinkType, (defaultLinkType == SharingLinkKind.Uninitialized) ? RespectOrgSettingStr : defaultLinkType.ToString(), (newLinkType == SharingLinkKind.Uninitialized) ? RespectOrgSettingStr : newLinkType.ToString());
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, sPAuditContext);
			}
		}
	}

	private void AuditDefaultLinkPermissionUpdate(Microsoft.SharePoint.Sharing.Role newLinkPerm)
	{
		if (SPAuditLog.Enabled)
		{
			Microsoft.SharePoint.Sharing.Role defaultLinkPermission = DefaultLinkPermission;
			if (defaultLinkPermission != newLinkPerm)
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.DefaultLinkPermission, (defaultLinkPermission == Microsoft.SharePoint.Sharing.Role.None) ? RespectOrgSettingStr : defaultLinkPermission.ToString(), (newLinkPerm == Microsoft.SharePoint.Sharing.Role.None) ? RespectOrgSettingStr : newLinkPerm.ToString());
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, sPAuditContext);
			}
		}
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void JoinHubSite(Guid hubSiteId)
	{
		if (!DepartmentIdApiEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("JoinHubSite", TaggingUtilities.ReserveTag(24405059u), TaggingUtilities.ReserveTag(24405060u), TaggingUtilities.ReserveTag(24405061u));
		try
		{
			if (SPKillSwitch.IsActivated(FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") || !CurrentUserIsTenantAdmin())
			{
				SiteAdminPermissionCheck();
			}
		}
		catch (UnauthorizedAccessException)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405062u), "Access denied.");
			throw;
		}
		if (IsHubSite)
		{
			throw new InvalidOperationException(SPResource.GetString("AlreadyAHubsite"));
		}
		SPHubSite hubSite = null;
		Guid guid = Guid.Empty;
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin);
		if (hubSiteId != Guid.Empty)
		{
			SPHubSiteCollection sPHubSiteCollection = new SPHubSiteCollection(this);
			if (sPHubSiteCollection == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405063u), "Could not find hub sites.");
				throw new ResourceNotFoundException();
			}
			try
			{
				hubSite = sPHubSiteCollection.GetById(hubSiteId);
			}
			catch (UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36489425u), "Hub site access denied.");
				throw;
			}
			catch (ResourceNotFoundException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405064u), "Could not find hub site.");
				throw;
			}
			if (flag && hubSite != null)
			{
				guid = hubSite.SiteDesignId;
			}
			if (SPKillSwitch.IsActivated(RestoreHubSiteRootWebPermissionCheck, "03/16/2018", "RestoreHubSiteRootWebPermissionCheck") && (SPKillSwitch.IsActivated(FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") || !CurrentUserIsTenantAdmin()))
			{
				using SPSite sPSite = new SPSite(hubSite.SiteId);
				SPWeb rootWeb = sPSite.RootWeb;
				if (!rootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405065u), "Access denied.");
					throw new UnauthorizedAccessException();
				}
			}
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite2 = new SPSite(ID);
			sPSite2.HubSiteId = hubSiteId;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HubSitesMultiGeo))
			{
				SPHubSiteData.RetrieveHubSiteData(sPSite2.RootWeb, hubSite);
			}
			else
			{
				SPHubSiteData.RetrieveHubSiteData(sPSite2.RootWeb);
			}
		});
		if (flag && guid != Guid.Empty && !SPSiteScriptUtility.ScheduleSiteDesign(RootWeb, guid))
		{
			SPSiteScriptUtility.ApplySiteDesign(RootWeb.Url, guid, "JoinHubSite");
		}
		sPReliabilityMonitor.Success();
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[Obsolete("Use RegisterHubSite instead.")]
	internal SPHubSite MakeHubSite()
	{
		return RegisterHubSite();
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[Obsolete("Use UnregisterHubSite instead.")]
	internal void RemoveHubSite()
	{
		UnregisterHubSite();
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPHubSite RegisterHubSite()
	{
		if (!DepartmentIdApiEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		if (IsHubSite)
		{
			throw new InvalidOperationException(SPResource.GetString("AlreadyAHubsite"));
		}
		if (HubSiteId != Guid.Empty)
		{
			throw new InvalidOperationException(SPResource.GetString("AssociatedWithAHubSite"));
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MakeHubSite", TaggingUtilities.ReserveTag(24405066u), TaggingUtilities.ReserveTag(24405067u), TaggingUtilities.ReserveTag(24405068u));
		if (!SPHubSite.IsCurrentUserAdministrator())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405069u), "Access denied.");
			throw new UnauthorizedAccessException();
		}
		Guid spSiteSubscriptionId = ((SiteSubscription != null) ? SiteSubscription.Id.Id : Guid.Empty);
		SPHubSiteCollection sPHubSiteCollection = new SPHubSiteCollection(spSiteSubscriptionId);
		SPHubSite hubSite = null;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			string logoUrl = (SPKillSwitch.IsActivated(SPHubSite.DefaultNoHubLogoKillSwitch, "2/5/2018", "Hubs default to no logo") ? RootWeb.SiteLogoUrl : null);
			hubSite = sPHubSiteCollection.Create(new SPHubSiteCreationInformation
			{
				Title = RootWeb.Title,
				SiteId = ID,
				SiteUrl = Url,
				LogoUrl = logoUrl
			});
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(ID);
					sPSite.Features.Add(HubSiteFeatureId, force: true);
					sPSite.HubSiteId = hubSite.ID;
				});
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405071u), ex);
				hubSite.Delete();
				hubSite = null;
				throw;
			}
		}
		sPReliabilityMonitor.Success();
		return hubSite;
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void UnregisterHubSite()
	{
		if (!DepartmentIdApiEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		if (!IsHubSite)
		{
			throw new InvalidOperationException(SPResource.GetString("NotAHubSite"));
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveHubSite", TaggingUtilities.ReserveTag(24405072u), TaggingUtilities.ReserveTag(24405073u), TaggingUtilities.ReserveTag(24405074u));
		if (!SPHubSite.IsCurrentUserAdministrator())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405075u), "Access denied.");
			throw new UnauthorizedAccessException();
		}
		if (SPKillSwitch.IsActivated(FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch"))
		{
			try
			{
				SiteAdminPermissionCheck();
			}
			catch (UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405076u), "Access denied.");
				throw;
			}
		}
		Guid spSiteSubscriptionId = ((SiteSubscription != null) ? SiteSubscription.Id.Id : Guid.Empty);
		SPHubSiteCollection sPHubSiteCollection = new SPHubSiteCollection(spSiteSubscriptionId);
		SPHubSite sPHubSite = sPHubSiteCollection[HubSiteId];
		if (sPHubSite != null)
		{
			sPHubSiteCollection.Delete(sPHubSite);
			sPHubSite = null;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(ID);
			sPSite.HubSiteId = Guid.Empty;
			if (sPSite.Features[HubSiteFeatureId] != null)
			{
				sPSite.Features.Remove(HubSiteFeatureId, force: true);
			}
		});
		sPReliabilityMonitor.Success();
	}

	internal void InitDepartmentId(Guid departmentId)
	{
		m_departmentId = departmentId;
		m_departmentIdInited = true;
	}

	private void SaveDepartmentId(Guid departmentId)
	{
		VerifyAttachState();
		if (!ContentDatabase.SupportsSiteDepartmentId)
		{
			throw new NotSupportedException();
		}
		Request.SetSiteDepartmentId(Url, departmentId, bRequireCentralAdmin: false);
	}

	internal bool DepartmentIdApiEnabled()
	{
		if (!SPKillSwitch.IsActivated(new Guid("CFFCFBEA-4825-48A8-AC30-D68C2F041341"), "08/09/2017", "SupportsHubSiteId"))
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DepartmentNav))
			{
				if (SPGlobal.IsSPO)
				{
					return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.HubSites, SiteSubscription);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[ClientCallableMethod(IsBeta = true)]
	public SPCustomerKeyStatusInfo OnboardTenantForBringYourOwnKey(SPCustomerKeyInfo keyInfo)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public SPCustomerKeyStatusInfo RollTenantBringYourOwnKey(SPCustomerKeyVaultKeyType keyType, SPCustomerKeyVaultInfo keyVaultInfo)
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus()
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus()
	{
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(IsBeta = true)]
	public SPCustomerKeyStatusInfo RecoverTenantForBringYourOwnKey(SPCustomerKeyInfo keyInfo)
	{
		throw new InvalidOperationException();
	}

	private void CheckBringYourOwnKeyRequirements()
	{
		if (!AbsHostServices.IsSiteSubscriptionReadyForBringYourOwnKey(SafeSubScriptionId))
		{
			ULS.SendTraceTag(25003020u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Tenant [SiteSubscriptionId={0}] is not marked ready for BYOK", SafeSubScriptionId);
			throw new SPException("Customer is not marked ready for Customer Controlled Key feature");
		}
		if (!SPTenantAdmin.IsCurrentUserTenantAdministrator(SiteSubscription))
		{
			ULS.SendTraceTag(21283789u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Current user is not a tenant admin. [Tenant={0}]", SafeSubScriptionId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied"));
		}
	}

	internal static string GetRedirectUrl(Uri requestUri)
	{
		return null;
	}

	private bool IsExpectedAppPrincipal(string expectedAppPrincipalId)
	{
		bool result = false;
		try
		{
			SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
			if (appPrincipal == null)
			{
				ULS.SendTraceTag(22675782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Null principal in app context.");
			}
			else
			{
				string appPrincipalFromAppId = SPWOPIHostUtility.GetAppPrincipalFromAppId(appPrincipal.NameIdentifier);
				if (string.IsNullOrEmpty(appPrincipalFromAppId) || (SPGlobal.IsSPO && string.Compare(appPrincipalFromAppId.ToUpperInvariant(), expectedAppPrincipalId, StringComparison.OrdinalIgnoreCase) != 0))
				{
					ULS.SendTraceTag(22675783u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IsExpectedAppPrincipal: The app does not have permissions to call this API: {0}", appPrincipalFromAppId);
				}
				else
				{
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22675784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IsExpectedAppPrincipal: Exception: {0}", ex.Message);
		}
		return result;
	}

	internal bool IsSiteCpuBusy(int maxHealthScore)
	{
		SPWebApplication webApplication = WebApplication;
		int num = ((webApplication == null) ? null : SPPerformanceInspector.GetInspector(webApplication))?.HealthScore ?? 0;
		return num > maxHealthScore;
	}

	internal bool IsSiteContentDatabaseBusy(double maxDbPercent)
	{
		return ContentDatabase.Utilization > maxDbPercent;
	}
}
