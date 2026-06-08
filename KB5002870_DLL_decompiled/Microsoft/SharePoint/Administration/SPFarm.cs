using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.EnterpriseServices.Internal;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("674DA553-EA77-44a3-B9F8-3F70D786DE6A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public class SPFarm : SPPersistedUpgradableObject, IBackupRestoreConfiguration, IBackupRestore, IMigratable
{
	internal enum AdminGroupOperation
	{
		CheckMembership,
		UpdateUsers,
		CopyMembersToWorkerProcessGroup
	}

	private static int s_SetupTypeIsCleanInstall = -1;

	internal static bool IsBeingCreated = false;

	[Persisted]
	private int m_PersistedFileChunkSize = 4194304;

	[Persisted]
	private SPFarmInitializationSettings m_InitializationSettings = new SPFarmInitializationSettings();

	[Persisted]
	private int m_XsltTransformTimeOut = 1;

	private bool m_DiagnosticsSettingsUpdated;

	private SPAlternateUrlCollectionManager m_AlternateUrlCollections;

	private SPAppDomainCollectionManager m_AppDomainCollections;

	private SPServerCollection m_Servers;

	private SPServiceCollection m_Services;

	private SPFeatureDefinitionCollection m_FeatureDefinitions;

	private static int s_FarmFeatureDefinitionsRevisionCount = 0;

	private SPSolutionCollection m_Solutions;

	private SPEncryptedStringCollection m_EncryptedStrings;

	private SPDiagnosticsProviderCollection m_DiagnosticsProviders;

	private SecureString m_SecureStringPassphrase;

	internal byte[] m_rgbMasterKey;

	internal bool m_WasJustCreated;

	private SecurityIdentifier m_AdminAppPoolSid;

	[Persisted]
	private bool m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers = true;

	internal Version m_BuildVersion;

	private static SPVolatileCache<SecurityIdentifier, bool> s_CentralAdminAdministratorsCache;

	private static SPVolatileCache<SecurityIdentifier, bool> s_FarmAdministratorsCache;

	internal bool StartTimerOnJoin = true;

	[Persisted]
	private int m_cPasswordChangeGuardTime = 45;

	[Persisted]
	private int m_cPasswordChangeMaxTries = 5;

	[Persisted]
	private string m_PasswordChangeEmailAddress;

	[Persisted]
	private int m_cDaysBeforePasswordExpirationToSendEmail = 10;

	[Persisted]
	private bool m_bUseMinWidthForHtmlPicker;

	[Persisted]
	private ushort? m_EncodedFarmId;

	private static ushort? s_RegistryEncodedFarmId;

	[Persisted]
	private HashSet<int> m_serverDebugFlags = new HashSet<int>();

	[Persisted]
	private string m_AuthenticationRealm;

	[Persisted]
	private string m_SystemTenantRealm;

	[Persisted]
	private bool m_userLicensingEnabled;

	[Persisted]
	private bool m_skipUpdateWebConfigPermission;

	private static Mutex s_FarmJoinMutex = null;

	[Persisted]
	private bool m_ServerRoleOptional;

	[Persisted]
	private bool m_EnableCSPHeaderForPage = true;

	[Persisted]
	private OneDriveUserExperienceVersion m_OneDriveUserExperienceVersion = OneDriveUserExperienceVersion.Version2;

	[Persisted]
	private SPListUserExperienceVersion m_SPListUserExperienceVersion = SPListUserExperienceVersion.Version2;

	[Persisted]
	private SiteCreationUserExperienceVersion m_SiteCreationUserExperienceVersion = SiteCreationUserExperienceVersion.Version2;

	private static bool isNewFarm = false;

	private Lazy<Dictionary<string, string>> accountPasswordSettingDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	[Persisted]
	private AllowedList allowedOdbcDrivers;

	[Persisted]
	private AllowedList allowedOleDbProviders;

	[Persisted]
	private AllowedList allowedSafeDomain;

	[Persisted]
	private List<string> allowedContentDeploymentTempFolderDirectories;

	private static readonly List<string> defaultAllowedContentDeploymentTempFolderDirectories = new List<string> { "C:\\" };

	[Persisted]
	private bool m_EnablePreParseSecurityCheckForWorkflow = true;

	[Persisted]
	private Dictionary<string, AllowedList> m_AllowedListDict = new Dictionary<string, AllowedList>();

	public static readonly string AllowIframeAppAuthorizePageDomainsListName = "AllowIframeAppAuthorizePageDomains";

	public static readonly string ExcludedMachineTranslationTagsListName = "ExcludedMachineTranslationTags";

	public static readonly string WebPartSupportedSimplePropertyNamesListName = "WebPartSupportedSimplePropertyNames";

	public static readonly string WebPartSupportedBoundPropertyNamesListName = "WebPartSupportedBoundPropertyNames";

	public static readonly string SPSerializationCustomizedAllowListListName = "SPSerializationCustomizedAllowList";

	public static readonly string SignOutRefererAllowListName = "SignOutRefererAllowList";

	public static readonly string AdditionalValidSPFarmHosts = "AdditionalValidSPFarmHosts";

	public static readonly string ExecuteRemoteLOBAllowlistHosts = "ExecuteRemoteLOBAllowlistHosts";

	public static readonly string AdditionalValidBCSEndpointUriSchemes = "AdditionalValidBCSEndpointUriSchemes";

	public static readonly string AdditionalExplicitTypesForSerialization = "AdditionalExplicitTypesForSerialization";

	public static readonly string AllowedTagPrefixesWhichAreNotWebControlsListName = "AllowedTagPrefixesWhichAreNotWebControlsList";

	public static readonly string AllowedIListTypes = "AllowedIListTypes";

	public static readonly string AllowedICollectionTypes = "AllowedICollectionTypes";

	private static ReadOnlyCollection<string> supportedGenericAllowedListNames = new ReadOnlyCollection<string>(new List<string>
	{
		AllowIframeAppAuthorizePageDomainsListName, ExcludedMachineTranslationTagsListName, "AllowIframeAppAuthorizePageDomains2", WebPartSupportedSimplePropertyNamesListName, WebPartSupportedBoundPropertyNamesListName, SPSerializationCustomizedAllowListListName, SignOutRefererAllowListName, AdditionalValidSPFarmHosts, ExecuteRemoteLOBAllowlistHosts, AdditionalValidBCSEndpointUriSchemes,
		AdditionalExplicitTypesForSerialization, AllowedTagPrefixesWhichAreNotWebControlsListName, AllowedIListTypes, AllowedICollectionTypes
	});

	private static readonly Guid EnableGeoLocationUpperKillSwitch = new Guid("92108FA4-E464-43ED-973A-F02369F32F30");

	private static Dictionary<string, string> s_SPO2AADGeoMap = new Dictionary<string, string>
	{
		{ "APAC", "APC" },
		{ "AUS", "AUS" },
		{ "CAN", "CAN" },
		{ "EMEA", "EUR" },
		{ "GBR", "GBR" },
		{ "IND", "IND" },
		{ "JPN", "JPN" },
		{ "KOR", "KOR" },
		{ "LATAM", "LAM" },
		{ "US", "NAM" }
	};

	private static readonly Guid s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch = new Guid("3D3E1AE0-CC5E-43FD-8421-478A2233059D");

	private static SecurityIdentifier s_BoxAdminSid = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);

	public ReadOnlyCollection<string> SupportedGenericAllowedListNames => supportedGenericAllowedListNames;

	public List<string> AllowedContentDeploymentTempFolderDirectories
	{
		get
		{
			if (allowedContentDeploymentTempFolderDirectories != null)
			{
				return new List<string>(allowedContentDeploymentTempFolderDirectories);
			}
			return new List<string>(defaultAllowedContentDeploymentTempFolderDirectories);
		}
		set
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			List<string> list = new List<string>();
			foreach (string item in value)
			{
				if (!string.IsNullOrWhiteSpace(Path.GetPathRoot(item)))
				{
					list.Add(Path.GetFullPath(item));
				}
			}
			allowedContentDeploymentTempFolderDirectories = list;
		}
	}

	public bool DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers
	{
		get
		{
			return m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers;
		}
		set
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers = value;
		}
	}

	private Dictionary<string, string> AccountPasswordSettingDetails => accountPasswordSettingDetails.Value;

	internal SPFarmLevelAzureCredentials AzureDBCredSettings => GetChild<SPFarmLevelAzureCredentials>();

	internal bool HasFarmLevelAzureCredentials
	{
		get
		{
			if (AzureDBCredSettings != null)
			{
				return AzureDBCredSettings.HasFarmLevelAzureCredentials;
			}
			return false;
		}
	}

	public SPFarmInitializationSettings InitializationSettings => m_InitializationSettings;

	public ISet<int> ServerDebugFlags => m_serverDebugFlags;

	internal string LogStringForServerDebugFlags
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int serverDebugFlag in ServerDebugFlags)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(serverDebugFlag.ToString(CultureInfo.InvariantCulture));
			}
			return stringBuilder.ToString();
		}
	}

	public static SPFarm Local
	{
		get
		{
			if (ReturnNullOnLocal)
			{
				return null;
			}
			IsSafeToGetLocal = false;
			FindLocal(out var farm, out var _);
			IsSafeToGetLocal = true;
			return farm;
		}
	}

	internal static SPFarm LocalOrThrow
	{
		get
		{
			SPFarm local = Local;
			if (null == local)
			{
				throw new SPException(SPResource.GetString("NoFarmObject"));
			}
			return local;
		}
	}

	internal bool WasJustCreated
	{
		get
		{
			return m_WasJustCreated;
		}
		set
		{
			m_WasJustCreated = value;
		}
	}

	internal bool? IsCNHosted => base.Properties["IsCNHosted"] as bool?;

	public SPAlternateUrlCollectionManager AlternateUrlCollections
	{
		get
		{
			if (m_AlternateUrlCollections == null)
			{
				m_AlternateUrlCollections = new SPAlternateUrlCollectionManager(this);
			}
			return m_AlternateUrlCollections;
		}
	}

	internal SPAppDomainCollectionManager AppDomainCollections
	{
		get
		{
			if (m_AppDomainCollections == null)
			{
				m_AppDomainCollections = new SPAppDomainCollectionManager();
			}
			return m_AppDomainCollections;
		}
	}

	public SPServerCollection Servers
	{
		get
		{
			SPServerCollection sPServerCollection = m_Servers;
			if (sPServerCollection == null)
			{
				sPServerCollection = (m_Servers = new SPServerCollection(this));
			}
			return sPServerCollection;
		}
	}

	public SPServiceCollection Services
	{
		get
		{
			SPServiceCollection sPServiceCollection = m_Services;
			if (sPServiceCollection == null)
			{
				sPServiceCollection = (m_Services = new SPServiceCollection(this));
			}
			return sPServiceCollection;
		}
	}

	public SPServiceProxyCollection ServiceProxies => new SPServiceProxyCollection(this);

	public SPServiceApplicationProxyGroupCollection ServiceApplicationProxyGroups => new SPServiceApplicationProxyGroupCollection(this);

	public SPSiteSubscriptionCollection SiteSubscriptions => new SPSiteSubscriptionCollection(this);

	internal SPAdministrationService AdministrationService => Services.GetValue<SPAdministrationService>(SPConstants.AdminServiceName);

	public SPTimerService TimerService => Services.GetValue<SPTimerService>(SPConstants.TimerServiceName);

	public SPSolutionCollection Solutions
	{
		get
		{
			SPSolutionCollection sPSolutionCollection = m_Solutions;
			if (sPSolutionCollection == null)
			{
				sPSolutionCollection = (m_Solutions = new SPSolutionCollection(this));
			}
			return sPSolutionCollection;
		}
	}

	public override string TypeName => SPResource.GetString("FarmTypeName");

	internal SPEncryptedStringCollection EncryptedStrings
	{
		get
		{
			SPEncryptedStringCollection sPEncryptedStringCollection = m_EncryptedStrings;
			if (sPEncryptedStringCollection == null)
			{
				sPEncryptedStringCollection = (m_EncryptedStrings = new SPEncryptedStringCollection(this));
			}
			return sPEncryptedStringCollection;
		}
	}

	public SPDiagnosticsProviderCollection DiagnosticsProviders
	{
		get
		{
			SPDiagnosticsProviderCollection sPDiagnosticsProviderCollection = m_DiagnosticsProviders;
			if (sPDiagnosticsProviderCollection == null)
			{
				sPDiagnosticsProviderCollection = (m_DiagnosticsProviders = new SPDiagnosticsProviderCollection(TimerService));
			}
			return sPDiagnosticsProviderCollection;
		}
	}

	public static bool Joined
	{
		get
		{
			FindLocal(out var _, out var isJoined);
			return isJoined;
		}
	}

	public static bool IsSPO => false;

	internal static bool IsSPOSingleTenant => false;

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public string PairConnectionString { get; set; }

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool IsPaired { get; set; }

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool CanMigrate => false;

	public int PersistedFileChunkSize
	{
		get
		{
			return m_PersistedFileChunkSize;
		}
		set
		{
			m_PersistedFileChunkSize = value;
		}
	}

	public int XsltTransformTimeOut
	{
		get
		{
			return m_XsltTransformTimeOut;
		}
		set
		{
			m_XsltTransformTimeOut = value;
		}
	}

	[Obsolete("Use SPDiagnosticsService.ErrorReportingAutomaticUpload")]
	public bool ErrorReportingAutomaticUpload
	{
		get
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			return sPDiagnosticsService.ErrorReportingAutomaticUpload;
		}
		set
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			sPDiagnosticsService.ErrorReportingAutomaticUpload = value;
			m_DiagnosticsSettingsUpdated = true;
		}
	}

	internal static SPRequest Request => SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.Administrator);

	internal static SPRequest RequestNoAuth => SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.NoAuthentication);

	internal static SPRequestAny RequestAny
	{
		get
		{
			if (HttpContext.Current != null)
			{
				SPWeb sPWeb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
				if (sPWeb != null)
				{
					return new SPRequestAny(sPWeb.Request, dispose: false);
				}
			}
			else
			{
				SPWeb sPWeb2 = (SPWeb)SPThreadContext.Items["ContextSPRequestAnyWeb"];
				if (sPWeb2 != null)
				{
					return new SPRequestAny(sPWeb2.Request, dispose: false);
				}
			}
			return new SPRequestAny(RequestNoAuth, dispose: true);
		}
	}

	internal static SPRequestAny RequestAuthAny
	{
		get
		{
			if (HttpContext.Current != null)
			{
				SPWeb sPWeb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
				if (sPWeb != null)
				{
					return new SPRequestAny(sPWeb.Request, dispose: false);
				}
			}
			return new SPRequestAny(RequestAuth, dispose: true);
		}
	}

	private static SPRequest RequestAuth
	{
		get
		{
			if (!SPUtilityInternal.CurrentUserIdentity.IsAuthenticated)
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex);
				throw ex;
			}
			return SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.CurrentUser);
		}
	}

	public SPFeatureDefinitionCollection FeatureDefinitions
	{
		get
		{
			SPFeatureDefinitionCollection sPFeatureDefinitionCollection = m_FeatureDefinitions;
			if (sPFeatureDefinitionCollection == null)
			{
				sPFeatureDefinitionCollection = new SPFeatureDefinitionCollection(this);
				Interlocked.Increment(ref s_FarmFeatureDefinitionsRevisionCount);
				m_FeatureDefinitions = sPFeatureDefinitionCollection;
			}
			return sPFeatureDefinitionCollection;
		}
	}

	internal int FeatureDefinitionsRevisionCount => s_FarmFeatureDefinitionsRevisionCount;

	public Version BuildVersion
	{
		get
		{
			if (m_BuildVersion == null)
			{
				SPFarmSequence sPFarmSequence = new SPFarmSequence();
				sPFarmSequence.Initialize(this);
				m_BuildVersion = sPFarmSequence.BuildVersion;
			}
			return m_BuildVersion;
		}
	}

	private static SPVolatileCache<SecurityIdentifier, bool> CentralAdminAdministratorsCache
	{
		get
		{
			SPVolatileCache<SecurityIdentifier, bool> sPVolatileCache = s_CentralAdminAdministratorsCache;
			if (sPVolatileCache == null)
			{
				sPVolatileCache = (s_CentralAdminAdministratorsCache = new SPVolatileCache<SecurityIdentifier, bool>());
			}
			return sPVolatileCache;
		}
	}

	private static SPVolatileCache<SecurityIdentifier, bool> FarmAdministratorsCache
	{
		get
		{
			SPVolatileCache<SecurityIdentifier, bool> sPVolatileCache = s_FarmAdministratorsCache;
			if (sPVolatileCache == null)
			{
				sPVolatileCache = (s_FarmAdministratorsCache = new SPVolatileCache<SecurityIdentifier, bool>());
			}
			return sPVolatileCache;
		}
	}

	[Obsolete("Use SPDiagnosticsService.ErrorReportingEnabled")]
	public bool ErrorReportingEnabled
	{
		get
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			return sPDiagnosticsService.ErrorReportingEnabled;
		}
		set
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			sPDiagnosticsService.ErrorReportingEnabled = value;
			m_DiagnosticsSettingsUpdated = true;
		}
	}

	[Obsolete("Use SPDiagnosticsService.DownloadErrorReportingUpdates")]
	public bool DownloadErrorReportingUpdates
	{
		get
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			return sPDiagnosticsService.DownloadErrorReportingUpdates;
		}
		set
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			sPDiagnosticsService.DownloadErrorReportingUpdates = value;
			m_DiagnosticsSettingsUpdated = true;
		}
	}

	[Obsolete("Use SPDiagnosticsService.CEIPEnabled")]
	public bool CEIPEnabled
	{
		get
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			return sPDiagnosticsService.CEIPEnabled;
		}
		set
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			if (sPDiagnosticsService == null)
			{
				throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject"));
			}
			sPDiagnosticsService.CEIPEnabled = value;
			m_DiagnosticsSettingsUpdated = true;
		}
	}

	public Guid TraceSessionGuid => new Guid(97770901, 11080, 18321, 188, 229, 201, 182, 75, 160, 68, 113);

	[Obsolete("This internal property is no longer used. We are keeping this the older version of psconfig might call it.")]
	internal bool CommandLineUpgradeRunning { get; set; }

	public int PasswordChangeGuardTime
	{
		get
		{
			return m_cPasswordChangeGuardTime;
		}
		set
		{
			if (m_cPasswordChangeGuardTime != value)
			{
				m_cPasswordChangeGuardTime = value;
				AccountPasswordSettingDetails["PasswordChangeGuardTime"] = Convert.ToString(value);
			}
		}
	}

	public int PasswordChangeMaximumTries
	{
		get
		{
			return m_cPasswordChangeMaxTries;
		}
		set
		{
			if (m_cPasswordChangeMaxTries != value)
			{
				m_cPasswordChangeMaxTries = value;
				AccountPasswordSettingDetails["PasswordChangeMaximumTries"] = Convert.ToString(value);
			}
		}
	}

	public string PasswordChangeEmailAddress
	{
		get
		{
			return m_PasswordChangeEmailAddress;
		}
		set
		{
			if (m_PasswordChangeEmailAddress != value)
			{
				m_PasswordChangeEmailAddress = value;
				AccountPasswordSettingDetails["PasswordChangeEmailAddress"] = value;
			}
		}
	}

	public bool UseMinWidthForHtmlPicker
	{
		get
		{
			return m_bUseMinWidthForHtmlPicker;
		}
		set
		{
			m_bUseMinWidthForHtmlPicker = value;
		}
	}

	public int DaysBeforePasswordExpirationToSendEmail
	{
		get
		{
			return m_cDaysBeforePasswordExpirationToSendEmail;
		}
		set
		{
			if (m_cDaysBeforePasswordExpirationToSendEmail != value)
			{
				m_cDaysBeforePasswordExpirationToSendEmail = value;
				AccountPasswordSettingDetails["DaysBeforePasswordExpirationToSendEmail"] = Convert.ToString(value);
			}
		}
	}

	public SPProcessAccount DefaultServiceAccount
	{
		get
		{
			SPTimerService timerService = TimerService;
			if (null == timerService)
			{
				return null;
			}
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			if (null == processIdentity)
			{
				return null;
			}
			return new SPProcessAccount(processIdentity);
		}
	}

	public bool SkipUpdateWebConfigPermission
	{
		get
		{
			return m_skipUpdateWebConfigPermission;
		}
		set
		{
			m_skipUpdateWebConfigPermission = value;
		}
	}

	internal byte[] StoredFarmEncryptionKey
	{
		get
		{
			return FarmEncryptionData.StoredFarmEncryptionKey;
		}
		set
		{
			FarmEncryptionData.StoredFarmEncryptionKey = value;
		}
	}

	internal SPFarmEncryptionData FarmEncryptionData => SPFarmEncryptionData.GetFromFarm(this);

	internal SPLicenseEntityMappingManager UserLicensableEntityMappingManager
	{
		get
		{
			SPLicenseEntityMappingManager sPLicenseEntityMappingManager = GetChild<SPLicenseEntityMappingManager>();
			if (sPLicenseEntityMappingManager == null)
			{
				ULS.SendTraceTag(1353860u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating default mapping for SharePoint licensable entities to licenses");
				sPLicenseEntityMappingManager = SPLicenseEntityMappingManager.EnsureDefaultSettings(this);
			}
			return sPLicenseEntityMappingManager;
		}
	}

	public IEnumerable<Guid> Products
	{
		get
		{
			SPInstallState child = GetChild<SPInstallState>();
			if (null == child)
			{
				return new List<Guid>();
			}
			return child.Products;
		}
		set
		{
			SPInstallState sPInstallState = GetChild<SPInstallState>();
			if (null == sPInstallState)
			{
				sPInstallState = new SPInstallState(string.Empty, this);
			}
			sPInstallState.Products = value;
			sPInstallState.Update();
		}
	}

	public ushort EncodedFarmId
	{
		get
		{
			if (!m_EncodedFarmId.HasValue)
			{
				int num = -1;
				if (InitializationSettings.IsEnabled)
				{
					num = InitializationSettings.GetValueOrDefault("GridVMachineId", -1);
				}
				if (num == -1)
				{
					byte[] array = base.Id.ToByteArray();
					m_EncodedFarmId = (ushort)((Convert.ToInt32(array[14]) << 8) + array[15]);
				}
				else
				{
					m_EncodedFarmId = (ushort)(num >> 20);
				}
			}
			return m_EncodedFarmId.Value;
		}
		set
		{
			m_EncodedFarmId = value;
		}
	}

	internal static ushort RegistryEncodedFarmId
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		get
		{
			try
			{
				if (!s_RegistryEncodedFarmId.HasValue)
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS");
						s_RegistryEncodedFarmId = Convert.ToUInt16(registryKey.GetValue("EncodedFarmId", 0), CultureInfo.InvariantCulture);
					}
				}
				return s_RegistryEncodedFarmId.Value;
			}
			catch
			{
				return 0;
			}
		}
		set
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "EncodedFarmId", (int)value);
			s_RegistryEncodedFarmId = value;
		}
	}

	internal static bool IsSafeToGetLocal { get; set; }

	internal static bool ReturnNullOnLocal { get; set; }

	internal string AuthenticationRealm
	{
		get
		{
			string text = m_AuthenticationRealm;
			if (string.IsNullOrEmpty(text))
			{
				text = base.Id.ToString();
			}
			return text;
		}
		set
		{
			m_AuthenticationRealm = Microsoft.SharePoint.Utilities.SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
		}
	}

	internal string SystemTenantRealm
	{
		get
		{
			ULS.SendTraceTag(7628557u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting system tenant realm. Value: '{0}'.", (m_SystemTenantRealm == null) ? "(null)" : m_SystemTenantRealm);
			return m_SystemTenantRealm;
		}
		set
		{
			ULS.SendTraceTag(7628558u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Setting system tenant realm by value: '{0}'.", (value == null) ? "(null)" : value);
			m_SystemTenantRealm = Microsoft.SharePoint.Utilities.SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
		}
	}

	public bool UserLicensingEnabled
	{
		get
		{
			return m_userLicensingEnabled;
		}
		set
		{
			m_userLicensingEnabled = value;
		}
	}

	internal SPLicenseClaimsManager UserLicenseClaimsManager
	{
		get
		{
			SPLicenseClaimsManager sPLicenseClaimsManager = GetChild<SPLicenseClaimsManager>();
			if (sPLicenseClaimsManager == null)
			{
				ULS.SendTraceTag(1353861u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating the farm's default claim to user license manager for SharePoint licenses.");
				sPLicenseClaimsManager = SPLicenseClaimsManager.EnsureDefaultSettings(this);
			}
			return sPLicenseClaimsManager;
		}
	}

	internal bool ServerRoleOptional
	{
		get
		{
			return m_ServerRoleOptional;
		}
		set
		{
			m_ServerRoleOptional = value;
		}
	}

	public bool EnablePreParseSecurityCheckForWorkflow
	{
		get
		{
			return m_EnablePreParseSecurityCheckForWorkflow;
		}
		set
		{
			if (!Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_EnablePreParseSecurityCheckForWorkflow = value;
		}
	}

	public bool EnableCSPHeaderForPage
	{
		get
		{
			return m_EnableCSPHeaderForPage;
		}
		set
		{
			if (!Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_EnableCSPHeaderForPage = value;
		}
	}

	internal static string GeoLocation => string.Empty;

	public OneDriveUserExperienceVersion OneDriveUserExperienceVersion
	{
		get
		{
			return m_OneDriveUserExperienceVersion;
		}
		set
		{
			m_OneDriveUserExperienceVersion = value;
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
			m_SiteCreationUserExperienceVersion = value;
		}
	}

	public SPListUserExperienceVersion SPListUserExperienceVersion
	{
		get
		{
			return m_SPListUserExperienceVersion;
		}
		set
		{
			m_SPListUserExperienceVersion = value;
		}
	}

	public AllowedList AllowedOdbcDrivers
	{
		get
		{
			if (null == allowedOdbcDrivers)
			{
				string name = "AllowedOdbcDrivers";
				AllowedList allowedList = GetObject(name, base.Id, typeof(AllowedList)) as AllowedList;
				if (null == allowedList)
				{
					allowedOdbcDrivers = new AllowedList(name, new List<string> { "SQL Server" }, this);
				}
				else
				{
					allowedOdbcDrivers = allowedList;
				}
				Update();
			}
			return allowedOdbcDrivers;
		}
	}

	public AllowedList AllowedOleDbProviders
	{
		get
		{
			if (null == allowedOleDbProviders)
			{
				string name = "AllowedOleDbProviders";
				AllowedList allowedList = GetObject(name, base.Id, typeof(AllowedList)) as AllowedList;
				if (null == allowedList)
				{
					allowedOleDbProviders = new AllowedList(name, new List<string> { "MSOLEDBSQL" }, this);
				}
				else
				{
					allowedOleDbProviders = allowedList;
				}
				Update();
			}
			return allowedOleDbProviders;
		}
	}

	public AllowedList AllowedSafeDomain
	{
		get
		{
			if (null == allowedSafeDomain)
			{
				AllowedList allowedList = GetObject("AllowedSafeDomain", base.Id, typeof(AllowedList)) as AllowedList;
				if (null == allowedList)
				{
					allowedSafeDomain = new AllowedList("AllowedSafeDomain", new List<string>(), this);
				}
				else
				{
					allowedSafeDomain = allowedList;
				}
				Update();
			}
			return allowedSafeDomain;
		}
	}

	internal bool ExistingPassphraseKeyIsValid
	{
		get
		{
			byte[] masterKey = SPCredentialManager.MasterKey;
			if (masterKey == null)
			{
				return false;
			}
			SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
			return fromFarm.PassphraseKeyIsValid(masterKey);
		}
	}

	internal SecurityIdentifier AdminAppPoolSid
	{
		get
		{
			if (m_AdminAppPoolSid != null)
			{
				return m_AdminAppPoolSid;
			}
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(this);
			ULS.SendTraceTag(1700947256u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "init for Farm account Sid");
			if (instanceLocalToFarm != null)
			{
				NTAccount nTAccount = new NTAccount(instanceLocalToFarm.ApplicationPool.Username);
				m_AdminAppPoolSid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			}
			return m_AdminAppPoolSid;
		}
	}

	public bool CanBackupRestoreAsConfiguration => true;

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public static event SPConfigurationChangeEventHandler ObjectChanged;

	public static event SPConfigurationChangeEventHandler ObjectDeleted;

	public static event SPConfigurationChangeEventHandler ObjectCreated;

	public static event SPRestoreCompleteEventHandler ObjectsRestored;

	internal static event EventHandler<SPFarmCreationEventArgs> FarmCreating;

	internal static event EventHandler<SPFarmCreationEventArgs> FarmCreated;

	internal event EventHandler<SPFarmJoinEventArgs> FarmJoining;

	internal event EventHandler<SPFarmJoinEventArgs> FarmJoined;

	private void validateAllowedListName(string allowedListName)
	{
		if (!supportedGenericAllowedListNames.Contains(allowedListName))
		{
			throw new ArgumentException("Unsupported allowedListName, please run SPFarm.SupportedGenericAllowedListNames to get all supported Allowed List names.", "allowedListName");
		}
	}

	public void AddGenericAllowedListValue(string allowedListName, string value)
	{
		if (!Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		validateAllowedListName(allowedListName);
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Empty value", "value");
		}
		string handledValue = string.Empty;
		string errorMessage = string.Empty;
		PreHandleAddGenericAllowedListValue(allowedListName, value, out handledValue, out errorMessage);
		if (!string.IsNullOrEmpty(errorMessage))
		{
			throw new ArgumentException(errorMessage, "value");
		}
		lock (this)
		{
			if (!m_AllowedListDict.ContainsKey(allowedListName))
			{
				m_AllowedListDict.Add(allowedListName, new AllowedList(allowedListName, new List<string>(), this));
				Update();
			}
			AllowedList value2 = null;
			m_AllowedListDict.TryGetValue(allowedListName, out value2);
			if (value2 != null && !value2.Contains(handledValue))
			{
				value2.Add(handledValue);
			}
		}
	}

	public void RemoveGenericAllowedListValue(string allowedListName, string value)
	{
		if (!Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		validateAllowedListName(allowedListName);
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Empty value", "value");
		}
		AllowedList value2 = null;
		lock (this)
		{
			m_AllowedListDict.TryGetValue(allowedListName, out value2);
			if (value2 != null && value2.Contains(value))
			{
				value2.Remove(value);
			}
		}
	}

	public bool ContainsGenericAllowedListValue(string allowedListName, string value)
	{
		validateAllowedListName(allowedListName);
		AllowedList value2 = null;
		m_AllowedListDict.TryGetValue(allowedListName, out value2);
		if (value2 != null)
		{
			return value2.Contains(value);
		}
		return false;
	}

	public ReadOnlyCollection<string> GetGenericAllowedListValues(string allowedListName)
	{
		validateAllowedListName(allowedListName);
		AllowedList value = null;
		m_AllowedListDict.TryGetValue(allowedListName, out value);
		if (value != null)
		{
			return new ReadOnlyCollection<string>(value.ToList());
		}
		return null;
	}

	private void PreHandleAddGenericAllowedListValue(string allowedListName, string value, out string handledValue, out string errorMessage)
	{
		handledValue = value;
		errorMessage = string.Empty;
	}

	public void UpdateServerDebugFlags()
	{
		SPDatabaseService local = SPDatabaseService.Local;
		local.UsePooling = !local.Farm.ServerDebugFlags.Contains(4);
		local.Update();
	}

	internal static bool CheckFlag(ServerDebugFlags flag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		SPFarm local = Local;
		if (local != null)
		{
			return local.ServerDebugFlags.Contains((int)flag);
		}
		return false;
	}

	internal static void ClearAdministratorsCache()
	{
		CentralAdminAdministratorsCache.Clear();
		FarmAdministratorsCache.Clear();
	}

	private void DiagnosticsSettingsUpdated()
	{
		if (!base.Farm.WasJustCreated)
		{
			SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
			sPDiagnosticsService.Update();
		}
		m_DiagnosticsSettingsUpdated = false;
	}

	internal SPFarm(SPConfigurationDatabase configDb)
		: base(configDb)
	{
		configDb.Farm = this;
	}

	public SPFarm()
	{
	}

	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase)
	{
		return Create(configurationDatabase, null, IdentityType.NetworkService, string.Empty, SPSecureString.FromString(string.Empty), SPSecureString.FromString(string.Empty));
	}

	public static SPFarm Create(string configurationDatabase)
	{
		return Create(new SqlConnectionStringBuilder(configurationDatabase));
	}

	[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, SecureString farmPassword)
	{
		return Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, farmPassword);
	}

	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
	{
		return Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, farmPassword, masterPassphrase);
	}

	[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, string farmUser, SecureString farmPassword)
	{
		return Create(configurationDatabase, administrationContentDatabase, IdentityType.SpecificUser, farmUser, farmPassword);
	}

	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
	{
		return Create(configurationDatabase, administrationContentDatabase, IdentityType.SpecificUser, farmUser, farmPassword, masterPassphrase);
	}

	[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
	public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, string farmPassword)
	{
		return Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, SPSecureString.FromString(farmPassword));
	}

	private static bool SetupTypeIsCleanInstall()
	{
		if (-1 == s_SetupTypeIsCleanInstall)
		{
			s_SetupTypeIsCleanInstall = 0;
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
			if (registryKey.GetValue("SetupTypeBackup") is string str && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(str, "CLEAN_INSTALL"))
			{
				s_SetupTypeIsCleanInstall = 1;
			}
		}
		return 1 == s_SetupTypeIsCleanInstall;
	}

	[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
	internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword)
	{
		return Create(configurationDatabase, administrationContentDatabase, identityType, farmUser, farmPassword, farmPassword);
	}

	internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
	{
		return Create(configurationDatabase, administrationContentDatabase, null, null, identityType, farmUser, farmPassword, masterPassphrase);
	}

	internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, SqlConnectionStringBuilder siteMapDatabase, SqlConnectionStringBuilder timerServiceDatabase, IdentityType identityType, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
	{
		using (new SPMonitoredScope("SPFarm.Create", TraceSeverity.High, new SPSqlQueryCounter()))
		{
			SPFarmFactory sPFarmFactory = new SPFarmFactory();
			sPFarmFactory.ConfigurationDatabase = configurationDatabase;
			sPFarmFactory.AdministrationContentDatabase = administrationContentDatabase;
			sPFarmFactory.SiteMapDatabase = siteMapDatabase;
			sPFarmFactory.TimerServiceDatabase = timerServiceDatabase;
			sPFarmFactory.IdentityType = identityType;
			sPFarmFactory.FarmUser = farmUser;
			sPFarmFactory.FarmPassword = farmPassword;
			sPFarmFactory.MasterPassphrase = masterPassphrase;
			SPFarmFactory sPFarmFactory2 = sPFarmFactory;
			SPFarm result = sPFarmFactory2.Create();
			isNewFarm = true;
			return result;
		}
	}

	private static void ProcessAssemblyRedirectPolicyFiles(bool add)
	{
		string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("policy");
		Publish publish = new Publish();
		string[] files = Directory.GetFiles(currentGenericSetupPath);
		foreach (string text in files)
		{
			if (!(Path.GetExtension(text).ToUpperInvariant() == ".DLL") || !Path.GetFileName(text).ToUpperInvariant().StartsWith("POLICY.", StringComparison.Ordinal))
			{
				continue;
			}
			ULS.SendTraceTag(1701997881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PolicyFilePath: {0}", text);
			if (add)
			{
				publish.GacInstall(text);
				continue;
			}
			try
			{
				publish.GacRemove(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731475066u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error encountered while uninstalling assembly {0}, Exception {1}", text, ex.ToString());
			}
		}
	}

	public void Join()
	{
		Join(skipRegisterAsDistributedCacheHost: false, SPServerRole.Custom);
	}

	public void Join(bool skipRegisterAsDistributedCacheHost, SPServerRole? serverRole)
	{
		ULS.SendTraceTag(8226460u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Joining the farm.");
		if (s_FarmJoinMutex == null)
		{
			s_FarmJoinMutex = new Mutex(initiallyOwned: false, "Global\\SPFarmJoinLock");
		}
		if (!s_FarmJoinMutex.WaitOne(0))
		{
			throw new InvalidOperationException("There is another SPFarm.Join in process. Only one SPFarm.Join can run on the system at the same time");
		}
		SPUnattendFarmJoinHandler.Initialize(this);
		OnPreFarmJoin();
		try
		{
			if (!SPKillSwitch.IsActivated(s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch, "2016/06/23", "nullChildScopeReferencesDuringJoinKillSwitch"))
			{
				SPMonitoredScope.SetNullChildrenReferencesOnDispose(flag: true);
			}
			using (new SPMonitoredScope("SPFarm.Join"))
			{
				if (Status != SPObjectStatus.Online)
				{
					throw new InvalidOperationException(SPResource.GetString("FarmNotCreatedYet"));
				}
				SPTracingServiceInstance.StaticStart();
				try
				{
					if (Joined)
					{
						Local.Unjoin();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943219045u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while unjoining an old farm before joining to a new one.  SharePoint will attempt to continue joining the new farm.  Exception message: " + ex.ToString());
				}
				SPServer.EnsureLocalSecurityGroups();
				SPServer.StaticProvision(base.ConfigurationDatabase);
				try
				{
					EnsureCurrentServerProductsMatchFarmProducts();
				}
				catch (SPException ex2)
				{
					StringBuilder stringBuilder = new StringBuilder(SPResource.GetString("MismatchedProductsOnFarmJoin"));
					stringBuilder.Append("\n\n");
					stringBuilder.Append(ex2.Message);
					throw new InvalidOperationException(stringBuilder.ToString());
				}
				try
				{
					AntimalwareScanFeatureReceiver.EnsureGlobalConfiguration();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(507094494u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while ensuring sprequestfilteringmodule is added to ApplicationHost.config. SharePoint will attempt to continue joining the new farm.  Exception message: " + ex3.ToString());
				}
				serverRole = ValidateAndEnforceServerRole(serverRole);
				try
				{
					SPConfigurationDatabase.RegistryConnectionString = base.ConfigurationDatabase.DatabaseConnectionString;
					SPConfigurationDatabase.RegistryId = base.ConfigurationDatabase.Id;
					if (base.ConfigurationDatabase != null)
					{
						ULS.SendTraceTag(8226461u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFarm.Join : ConfigurationDatabase Id is {0}", base.ConfigurationDatabase.Id);
					}
					RegistryEncodedFarmId = EncodedFarmId;
					SPServer sPServer = null;
					if (SPServer.RegistryServerId == Guid.Empty || (sPServer = Servers[SPServer.RegistryServerId]) == null)
					{
						foreach (SPServer server in Servers)
						{
							if (SPServer.IsLocalAddress(server.Address))
							{
								sPServer = server;
								break;
							}
						}
						if (sPServer == null)
						{
							Guid id = Guid.NewGuid();
							sPServer = new SPServer(Environment.MachineName, this, id);
						}
						SPServerRoleManager sPServerRoleManager = new SPServerRoleManager(sPServer);
						sPServerRoleManager.EnsureServerRole(serverRole.Value, forceUpdate: true);
						SPServer.RegistryServerId = sPServer.Id;
						SPServer.RegistryEncodedServerId = sPServer.EncodedServerId;
					}
					else
					{
						SPServerRoleManager sPServerRoleManager2 = new SPServerRoleManager(sPServer);
						sPServerRoleManager2.EnsureServerRole(serverRole.Value, forceUpdate: false);
					}
					SPProcessIdentity processIdentity = TimerService.ProcessIdentity;
					if (!ExistingPassphraseKeyIsValid)
					{
						if (m_rgbMasterKey != null)
						{
							SPCredentialManager.CleanupMasterKey();
							SPCredentialManager.SetMasterKey(m_rgbMasterKey);
						}
						else
						{
							if (m_SecureStringPassphrase != null || SPCredentialManager.MasterKey == null)
							{
								SPCredentialManager.CleanupMasterKey();
								SPCredentialManager.CreateMasterKey(generateKeyIfNeeded: true, m_SecureStringPassphrase);
							}
							OnMasterPassphraseUpdate();
						}
					}
					if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && SPConfigurationDatabase.Local != null && base.PersistedStoreProvider.ConfigurationDatabase != SPConfigurationDatabase.Local)
					{
						base.PersistedStoreProvider = SPConfigurationDatabase.Local;
					}
					using (new SPMonitoredScope("Clearing SharePoint certificate store"))
					{
						SPCertificateAuthority.ClearSharePointCertificateStore();
					}
					using (new SPMonitoredScope("Ensuring certificate authority"))
					{
						SPCertificateAuthority sPCertificateAuthority = SPCertificateAuthority.EnsureLocal(this);
						if (SPObjectStatus.Disabled == sPCertificateAuthority.Status)
						{
							sPCertificateAuthority.Provision();
						}
					}
					using (new SPMonitoredScope("Ensuring trusted root authority manager"))
					{
						SPTrustedRootAuthorityManager sPTrustedRootAuthorityManager = SPTrustedRootAuthorityManager.EnsureLocal(this);
						if (SPObjectStatus.Disabled == sPTrustedRootAuthorityManager.Status)
						{
							sPTrustedRootAuthorityManager.Provision();
						}
					}
					SPServiceApplicationProxyGroup.EnsureDefault(this);
					SPWebServiceInstance sPWebServiceInstance = new SPWebServiceInstance(string.Empty, sPServer, SPWebService.ContentService);
					sPWebServiceInstance.Status = SPObjectStatus.Provisioning;
					sPServer.ServiceInstances.Ensure(sPWebServiceInstance);
					AddAdministrationGroupMembersToWorkerProcessGroup();
					SPServer.SetMemberInLocalFarmAdministrationGroup(processIdentity.Username);
					SPWebServiceInstance sPWebServiceInstance2 = new SPWebServiceInstance(SPConstants.AdminObjectName, sPServer, SPWebService.AdministrationService);
					sPWebServiceInstance2.Status = SPObjectStatus.Disabled;
					sPServer.ServiceInstances.Ensure(sPWebServiceInstance2);
					SPAdministrationServiceInstance sPAdministrationServiceInstance = new SPAdministrationServiceInstance(string.Empty, sPServer, AdministrationService);
					sPAdministrationServiceInstance.Status = ((sPServer.Role == SPServerRole.SingleServer) ? SPObjectStatus.Disabled : SPObjectStatus.Online);
					sPServer.ServiceInstances.Ensure(sPAdministrationServiceInstance);
					if (!SPManager.PeekIsUpgradeRunning())
					{
						sPWebServiceInstance.Provision();
					}
					if (sPServer.Role != SPServerRole.SingleServer)
					{
						sPAdministrationServiceInstance.AutoStart();
						sPAdministrationServiceInstance.Start();
						try
						{
							ULS.SendTraceTag(946824760u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the IIS static file Etag seed.");
							Request.SeedEtag();
							ULS.SendTraceTag(946824761u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS static file Etag seed was set successfully.");
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(946824801u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An error occured while setting the IIS static file Etag seed.  Static files may be not be cached by the browser correctly if there is more than one web front end in the farm. The error contained the following message: {0}", ex4.Message);
						}
					}
					SPSolution.DeployApplicationServerSolutions(Local, sPServer.Role);
					SPProductVersionJobDefinition.NeedToCreateJob = false;
					SPTimerServiceInstance sPTimerServiceInstance = new SPTimerServiceInstance(string.Empty, sPServer, TimerService);
					sPTimerServiceInstance.Status = SPObjectStatus.Provisioning;
					sPServer.ServiceInstances.Ensure(sPTimerServiceInstance);
					sPTimerServiceInstance.Provision();
					SPWindowsServiceInstance.Enable(SPConstants.TimerServiceName, autoStart: true);
					if (StartTimerOnJoin)
					{
						sPTimerServiceInstance.Start();
					}
					SPWorkflowTimerServiceInstance.Ensure();
					ULS.SendTraceTag(1635282999u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring UserCodeServiceInstance.");
					SPUserCodeServiceInstance.EnsureServiceInstance(this, sPServer, sPServer.Role);
					ULS.SendTraceTag(1635283000u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensured UserCodeServiceInstance.");
					SPIncomingEmailServiceInstance sPIncomingEmailServiceInstance = new SPIncomingEmailServiceInstance(string.Empty, sPServer, Services.GetValue<SPIncomingEmailService>(string.Empty));
					sPIncomingEmailServiceInstance.Status = SPObjectStatus.Online;
					sPServer.ServiceInstances.Ensure(sPIncomingEmailServiceInstance);
					SPUsageServiceInstance sPUsageServiceInstance = new SPUsageServiceInstance(sPServer, Services.GetValue<SPUsageService>(SPConstants.DefaultLocalObjectName));
					sPServer.ServiceInstances.Ensure(sPUsageServiceInstance);
					sPUsageServiceInstance.Provision();
					SPSecurityTokenServiceInstance sPSecurityTokenServiceInstance = new SPSecurityTokenServiceInstance(sPServer, Services.GetValue<SPSecurityTokenService>("SecurityTokenService"));
					sPServer.ServiceInstances.Ensure(sPSecurityTokenServiceInstance);
					sPSecurityTokenServiceInstance.Provision();
					SPTopologyWebServiceInstance sPTopologyWebServiceInstance = new SPTopologyWebServiceInstance(SPConstants.DefaultLocalObjectName, sPServer, Services.GetValue<SPTopologyWebService>(SPConstants.DefaultLocalObjectName));
					sPServer.ServiceInstances.Ensure(sPTopologyWebServiceInstance);
					sPTopologyWebServiceInstance.Provision();
					SPTracingServiceInstance sPTracingServiceInstance = new SPTracingServiceInstance(SPConstants.DefaultLocalObjectName, sPServer, Services.GetValue<SPTracingService>(SPConstants.TraceServiceName));
					sPServer.ServiceInstances.Ensure(sPTracingServiceInstance);
					sPTracingServiceInstance.Provision();
					if (HelpCollectionManager.CreateHelpCollectionJobDuringSetup)
					{
						SPHelpMerge sPHelpMerge = new SPHelpMerge(37, 3001);
						sPHelpMerge.InstallAllHelpCollections(null, null, bIncludeNotExcludeHCNamespaces: false, (uint)SPGlobal.ServerCulture.LCID, bUpgradeRequiresNewerManifestVersion: true, bWantSPTimerUse: true, bOverruleIfLocked: true);
					}
					else
					{
						ULS.SendTraceTag(1718904115u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "Skipping Help Collection Installation timer job creation. We found a registry key that disables Help Collection Install timer job creation during setup ({0} has value '0')", SPUtilityInternal.VKEY_FPSEVer + "\\WSS\\CreateHelpCollectionJobDuringSetup");
					}
					SPDiagnosticsService sPDiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
					if (sPDiagnosticsService != null)
					{
						if (SetupTypeIsCleanInstall())
						{
							sPDiagnosticsService.Provision();
						}
						sPDiagnosticsService.CreateWatsonOptInJob(sPServer);
					}
					try
					{
						ULS.SendTraceTag(8754977u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Farm.Join: Checking ConfigDb Server id.");
						if (base.ConfigurationDatabase.Server.Id == sPServer.Id)
						{
							SPDatabaseServiceInstance serviceInstance = base.ConfigurationDatabase.ServiceInstance;
							if (serviceInstance != null)
							{
								serviceInstance.Provision();
							}
						}
					}
					catch
					{
						string text = string.Empty;
						if (base.ConfigurationDatabase == null)
						{
							text = "ConfigurationDatabase is null";
						}
						else if (base.ConfigurationDatabase.Server == null)
						{
							text = "ConfigurationDatabase.Server is null";
						}
						ULS.SendTraceTag(8246466u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFarm.Join: Exception when try to fetch information of ConfigurationDatabase. {0}", text);
						throw;
					}
					if (InitializationSettings != null && InitializationSettings.ContainsKey("DoNotGacPolicyFiles"))
					{
						if (InitializationSettings.GetValue<bool>("DoNotGacPolicyFiles"))
						{
							ULS.SendTraceTag(5282016u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping GACing policy files for spo case");
						}
					}
					else
					{
						ProcessAssemblyRedirectPolicyFiles(add: true);
						ULS.SendTraceTag(5282017u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "GACing policy files for non spo case");
					}
					SPServerProductInfo.UpdateProductInfoInDatabase(sPServer.Id);
					base.ConfigurationDatabase.AddShellAccessRoleAdminDB(processIdentity.Username);
					using (new SPMonitoredScope("Provision web service application pools"))
					{
						SPIisWebServiceSettings sPIisWebServiceSettings = SPIisWebServiceSettings.Default;
						if (null != sPIisWebServiceSettings)
						{
							try
							{
								sPIisWebServiceSettings.ProvisionLocalApplicationPools(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
							}
							catch (Exception ex5)
							{
								ULS.SendTraceTag(1731685683u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "A failure occurred while provisioning a SharePoint web service application pool: {0}", ex5.ToString());
							}
						}
					}
					SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
					if (SPDistributedCacheServiceInstance.ShouldRegisterAsDistributedCacheHost(skipRegisterAsDistributedCacheHost, serverRole))
					{
						if (SPDistributedCacheClusterConfigHelper.IsVelocityInstalled)
						{
							using (new SPMonitoredScope("Creating SPDistributedCacheServiceInstance."))
							{
								try
								{
									EnsureSPDistributedCacheService();
									string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.System);
									string fullPath = folderPath + "\\WindowsPowerShell\\v1.0\\powershell.exe.config";
									SPDistributedCacheClusterConfigHelper.FixIRIParsingSettings(fullPath);
									fullPath = folderPath + "\\wsmprovhost.exe.config";
									SPDistributedCacheClusterConfigHelper.FixIRIParsingSettings(fullPath);
									SPDistributedCacheServiceInstance sPDistributedCacheServiceInstance = sPServer.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>(string.Empty);
									if (sPDistributedCacheServiceInstance == null)
									{
										sPDistributedCacheServiceInstance = new SPDistributedCacheServiceInstance(SPServer.Local.Name.ToUpperInvariant(), string.Empty, sPServer, Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName));
									}
									sPServer.ServiceInstances.Ensure(sPDistributedCacheServiceInstance);
									sPDistributedCacheServiceInstance.SetCredentials();
									sPDistributedCacheServiceInstance.EnsureCacheHost();
									sPDistributedCacheServiceInstance.Provision();
									SPDistributedCacheClusterConfigHelper.GrantAccessToClientAccount(SPConstants.AdminWorkerProcessGroupName);
									SPDistributedCacheClusterConfigHelper.GrantAccessToClientAccount(SPConstants.WorkerProcessGroupName);
									ULS.SendTraceTag(131230u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully created and configured SPDistributedCacheServiceInstance.");
								}
								catch (Exception ex6)
								{
									ULS.SendTraceTag(131231u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while creating and configuring SPDistributedCacheServiceInstance. Exception {0}.", ex6.ToString());
								}
							}
						}
						else
						{
							ULS.SendTraceTag(909856u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "WARNING AppFabric 1.1 for Windows Server is not installed. Please install the AppFabric 1.1 for Windows Server and rerun the psconfig.");
						}
					}
					using (new SPMonitoredScope("Creating SPRequestManagementServiceInstance."))
					{
						ULS.SendTraceTag(1120152u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Creating SPRequestManagementServiceInstance.");
						SPRequestManagementServiceInstance newObj = new SPRequestManagementServiceInstance(SPConstants.DefaultLocalObjectName, sPServer, Services.GetValue<SPRequestManagementService>());
						sPServer.ServiceInstances.Ensure(newObj);
					}
					OnPostFarmJoin(sPServer);
					if (InitializationSettings.IsEnabled)
					{
						SPServiceFactory sPServiceFactory = new SPServiceFactory();
						sPServiceFactory.InstallServiceInstances(provisionServiceInstances: false);
						SPMonitoredScope sPMonitoredScope;
						using (sPMonitoredScope = new SPMonitoredScope("Installing Service Application Proxies", TraceSeverity.High, new SPSqlQueryCounter(), new SPCPUCycleCounter()))
						{
							sPServiceFactory.InstallServiceProxies(provisionProxies: false);
						}
						SPExecutionTimeCounter monitor = sPMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
						SPCPUCycleCounter monitor2 = sPMonitoredScope.GetMonitor<SPCPUCycleCounter>();
						SPSqlQueryCounter monitor3 = sPMonitoredScope.GetMonitor<SPSqlQueryCounter>();
						ULS.SendTraceTag(5002440u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating service application proxies took: {0} sec, {1} CPU ticks, {2} SQL queries, {3} SQL duration.", monitor.ElapsedTime.TotalSeconds, monitor2.Value, monitor3.TotalQueryCount, monitor3.TotalDuration);
					}
					if (isNewFarm)
					{
						isNewFarm = false;
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.ConfigurationDatabase.New", DisplayName, null);
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("FarmName", DisplayName);
					dictionary.Add("ServerRole", Convert.ToString(serverRole));
					Dictionary<string, string> details = dictionary;
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Add", Environment.MachineName, details);
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(2482782u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Joining Farm failed. The exception type is {0} The exception is {1} StackTrace is {2}", ex7.GetType().ToString(), ex7.Message, ex7.StackTrace);
					for (Exception innerException = ex7.InnerException; innerException != null; innerException = innerException.InnerException)
					{
						string output = $"Inner exception information for the above exception during farm.join: Exception type: {innerException.GetType().ToString()}, Exception message {innerException.Message}, Call stack: {innerException.StackTrace}";
						ULS.SendTraceTag(8246467u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, output);
					}
					if (!SPManager.PeekIsUpgradeRunning())
					{
						Unjoin();
					}
					throw;
				}
			}
		}
		finally
		{
			s_FarmJoinMutex.ReleaseMutex();
			if (!SPKillSwitch.IsActivated(s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch, "2016/06/23", "nullChildScopeReferencesDuringJoin"))
			{
				SPMonitoredScope.SetNullChildrenReferencesOnDispose(flag: false);
			}
		}
	}

	public void Unjoin()
	{
		using (new SPMonitoredScope("SPFarm.Unjoin"))
		{
			try
			{
				ULS.SendTraceTag(943219048u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unjoining the farm.");
				SPSolution.RetractSolutions(this);
				Guid registryServerId = SPServer.RegistryServerId;
				SPServer sPServer = null;
				if (registryServerId != Guid.Empty)
				{
					sPServer = (SPServer)base.ConfigurationDatabase.GetObject(registryServerId);
					if (sPServer != null)
					{
						sPServer.Unprovision();
						sPServer.Delete();
					}
				}
				if (this.FarmJoining != null)
				{
					Delegate[] invocationList = this.FarmJoining.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						EventHandler<SPFarmJoinEventArgs> value = (EventHandler<SPFarmJoinEventArgs>)invocationList[i];
						FarmJoining -= value;
					}
				}
				if (this.FarmJoined != null)
				{
					Delegate[] invocationList2 = this.FarmJoined.GetInvocationList();
					for (int j = 0; j < invocationList2.Length; j++)
					{
						EventHandler<SPFarmJoinEventArgs> value2 = (EventHandler<SPFarmJoinEventArgs>)invocationList2[j];
						FarmJoined -= value2;
					}
				}
				if (InitializationSettings != null && InitializationSettings.ContainsKey("DoNotGacPolicyFiles"))
				{
					if (InitializationSettings.GetValue<bool>("DoNotGacPolicyFiles"))
					{
						ULS.SendTraceTag(5282018u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping unGACing policy files for spo case");
					}
				}
				else
				{
					ProcessAssemblyRedirectPolicyFiles(add: false);
					ULS.SendTraceTag(5282019u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UnGACing policy files for non spo case");
				}
				ULS.SendTraceTag(943219049u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The farm was unjoined successfully.");
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Remove", (sPServer != null) ? sPServer.DisplayName : Environment.MachineName, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943219050u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while unjoining the farm: {0}", ex.ToString());
			}
			try
			{
				ULS.SendTraceTag(17945950u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Flushing the config cache on farm unjoin.");
				base.ConfigurationDatabase.InvalidateConfigCache(enableCaching: false);
				ULS.SendTraceTag(17945951u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Successfully flushed the config cache on farm unjoin.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17945952u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The following error was encountered while flushing the config cache while unjoining the farm: {0}", ex2.ToString());
			}
			SPServer.StaticUnprovision();
			ULS.FlushTrace();
		}
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate()
	{
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate(bool includeChildren)
	{
	}

	public void MigrateUserAccount(string oldLogin, string newLogin, bool enforceSidHistory)
	{
		MigrateUserAccount(Guid.Empty, oldLogin, newLogin, enforceSidHistory);
	}

	public void MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, bool enforceSidHistory)
	{
		using (new SPADOperationsScope(includeUnlicencedUsers: true))
		{
			MigrateUserOrGroup(subscriptionId, oldLogin, newLogin, usersOnly: true, enforceSidHistory, null);
		}
	}

	public void MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, bool enforceSidHistory, Guid contentDatabaseId)
	{
		using (new SPADOperationsScope(includeUnlicencedUsers: true))
		{
			MigrateUserOrGroup(subscriptionId, oldLogin, newLogin, usersOnly: true, enforceSidHistory, contentDatabaseId);
		}
	}

	public void MigrateGroup(string oldLogin, string newLogin)
	{
		MigrateUserOrGroup(Guid.Empty, oldLogin, newLogin, usersOnly: false, enforceSidHistory: false, null);
	}

	private void MigrateUserOrGroup(Guid subscriptionId, string oldLogin, string newLogin, bool usersOnly, bool enforceSidHistory, Guid? contentDatabaseId)
	{
		if (subscriptionId == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			subscriptionId = Guid.Empty;
		}
		bool flag = !string.IsNullOrEmpty(Microsoft.SharePoint.Utilities.SPUtility.GetProviderName(newLogin)) || !string.IsNullOrEmpty(Microsoft.SharePoint.Utilities.SPUtility.GetProviderName(oldLogin));
		bool flag2 = false;
		if (subscriptionId != Guid.Empty && flag && SPClaimProviderManager.IsEncodedClaim(newLogin))
		{
			SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(newLogin);
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
			flag2 = issuerType != SPOriginalIssuerType.Windows;
		}
		if (flag && enforceSidHistory && !flag2)
		{
			ULS.SendTraceTag(16798592u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The claims auth mode does not support sid history so throwing.");
			throw new SPException(SPResource.GetString("MigrateUserNoFormsSIDHistory"));
		}
		bool hadMigratedUsers = false;
		Dictionary<string, string> contentDsns = new Dictionary<string, string>();
		Dictionary<string, Guid> contentIds = new Dictionary<string, Guid>();
		GetDatabaseInformationForUserOrGroupMigrate(subscriptionId, contentDsns, contentIds, contentDatabaseId);
		string userKeyForUserOrGroupMigrate = GetUserKeyForUserOrGroupMigrate(subscriptionId, newLogin);
		SelectSitesAndUserInfoForUserOrGroupMigrate(subscriptionId, usersOnly, enforceSidHistory, flag, flag2, contentDsns, contentIds, oldLogin, out var oldSid, newLogin, out var normalizedNewLogin, userKeyForUserOrGroupMigrate, out var newSid, out var siteIds, out var allowedOldSids);
		MigrateUserOrGroupInSites(siteIds, oldLogin, oldSid, normalizedNewLogin, newSid, ref hadMigratedUsers);
		MigrateUserOrGroupInWebApplications(oldLogin, allowedOldSids, newLogin, newSid, ref hadMigratedUsers);
		MigrateUserOrGroupInServices(subscriptionId, usersOnly, oldLogin, allowedOldSids, newLogin, newSid, ref hadMigratedUsers);
		MigrateUserOrGroupForThirdParties(usersOnly, enforceSidHistory, oldLogin, newLogin, ref hadMigratedUsers);
		if (!hadMigratedUsers)
		{
			ULS.SendTraceTag(16798593u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "There were no users to migrate matching the oldLogin so throwing. OldLogin: '{0}'.", oldLogin);
			throw new SPException(SPResource.GetString("MigrateUserNoMatches"));
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OldLogin", oldLogin);
		dictionary.Add("NewLogin", newLogin);
		dictionary.Add("EnforceSidHistory", Convert.ToString(enforceSidHistory));
		Dictionary<string, string> details = dictionary;
		if (usersOnly)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Move", oldLogin, details);
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Move", oldLogin, details);
		}
	}

	private void GetDatabaseInformationForUserOrGroupMigrate(Guid subscriptionId, Dictionary<string, string> contentDsns, Dictionary<string, Guid> contentIds, Guid? contentDatabaseId)
	{
		ISet<Guid> set = null;
		if (subscriptionId != Guid.Empty)
		{
			set = new HashSet<Guid>();
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			if (internalSiteMapProviderDatabase is SPSiteMapDatabase)
			{
				sPSqlCommand.SetQuery("SELECT DISTINCT DatabaseId FROM dbo.SiteMapVisible WITH (NOLOCK) WHERE SubscriptionId = @SubscriptionId AND FarmId = @FarmId");
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = subscriptionId;
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = Local.Id;
			}
			else
			{
				sPSqlCommand.SetQuery("SELECT DISTINCT DatabaseId FROM dbo.SiteMapVisible WITH (NOLOCK) WHERE SubscriptionId = @SubscriptionId");
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = subscriptionId;
			}
			using SqlDataReader sqlDataReader = internalSiteMapProviderDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				set.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (set != null && contentDatabaseId.HasValue)
		{
			if (set.Contains(contentDatabaseId.Value))
			{
				ULS.SendTraceTag(16848469u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateUserAccount filtered to ContentDB [{0}] for SubscriptionId [{1}]", contentDatabaseId.ToString(), subscriptionId.ToString());
				set.Clear();
				set.Add(contentDatabaseId.Value);
			}
			else
			{
				ULS.SendTraceTag(16848470u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateUserAccount filtering to ContentDB [{0}] for SubscriptionId [{1}] resulted in empty list", contentDatabaseId.ToString(), subscriptionId.ToString());
				set.Clear();
			}
		}
		SPWebService.ContentService.GetContentDatabaseInfo(contentDsns, contentIds, set);
		SPWebService.AdministrationService.GetContentDatabaseInfo(contentDsns, contentIds, set);
	}

	private string GetUserKeyForUserOrGroupMigrate(Guid subscriptionId, string newLogin)
	{
		string result = null;
		if (Microsoft.SharePoint.Utilities.SPUtility.IsWindowsNT4StyleAccountName(newLogin))
		{
			ULS.SendTraceTag(16798594u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The newLogin is a windows legacy account. NewLogin: '{0}'.", newLogin);
			result = newLogin;
		}
		else
		{
			using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(subscriptionId), null))
			{
				try
				{
					result = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(newLogin);
				}
				catch (Exception ex)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseEnhancedUserKeyPipelineForMigration))
					{
						throw new SPException(ex.ToString());
					}
					throw;
				}
			}
		}
		return result;
	}

	private void SelectSitesAndUserInfoForUserOrGroupMigrate(Guid subscriptionId, bool usersOnly, bool enforceSidHistory, bool nonWindowsAuth, bool isSPO, Dictionary<string, string> contentDsns, Dictionary<string, Guid> contentIds, string oldLogin, out byte[] oldSid, string newLogin, out string normalizedNewLogin, string fullUserKey, out byte[] newSid, out Guid[] siteIds, out List<byte[]> allowedOldSids)
	{
		object pvarContentDsns = new string[contentDsns.Count];
		object pvarContentIds = new Guid[contentIds.Count];
		contentDsns.Values.CopyTo((string[])pvarContentDsns, 0);
		contentIds.Values.CopyTo((Guid[])pvarContentIds, 0);
		siteIds = null;
		allowedOldSids = null;
		object pvarSidHistory;
		object pvarSiteIds;
		using (SPRequest sPRequest = Request)
		{
			sPRequest.SelectSitesAndUserInfoForMigration(ref pvarContentDsns, ref pvarContentIds, oldLogin, newLogin, fullUserKey, enforceSidHistory, subscriptionId, out normalizedNewLogin, out oldSid, out newSid, out pvarSidHistory, out pvarSiteIds);
		}
		if (!nonWindowsAuth)
		{
			bool flag = !SPUserUtility.SidIsUser(newSid);
			if ((usersOnly && flag) || (!usersOnly && !flag))
			{
				ULS.SendTraceTag(16798595u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The migration does not match the migration type so throwing. UsersOnly: '{0}', MigratingToGroup: '{1}'.", usersOnly, flag);
				throw new InvalidOperationException();
			}
		}
		siteIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarSiteIds);
		string[] array = (string[])pvarSidHistory;
		if (!enforceSidHistory)
		{
			return;
		}
		allowedOldSids = new List<byte[]>();
		if (!isSPO && array != null)
		{
			string[] array2 = array;
			foreach (string hexValue in array2)
			{
				byte[] item = Microsoft.SharePoint.Utilities.SPUtility.HexStringToByteArray(hexValue);
				allowedOldSids.Add(item);
			}
		}
		else
		{
			oldSid = newSid;
			allowedOldSids.Add(oldSid);
		}
	}

	private void MigrateUserOrGroupInSites(Guid[] siteIds, string oldLogin, byte[] oldSid, string normalizedNewLogin, byte[] newSid, ref bool hadMigratedUsers)
	{
		foreach (Guid guid in siteIds)
		{
			SPSite sPSite = null;
			try
			{
				sPSite = new SPSite(guid);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(2410496u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MigrateUser failed to load site with id={0}:\n{1}", guid, ex.ToString());
				continue;
			}
			try
			{
				if (sPSite.MigrateUser(oldLogin, oldSid, normalizedNewLogin, newSid))
				{
					hadMigratedUsers = true;
				}
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(1650537271u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "MigrateUser failed on site {0}:\n{1}", sPSite.Url, ex2.ToString());
			}
			finally
			{
				sPSite.Dispose();
			}
		}
	}

	private void MigrateUserOrGroupInWebApplications(string oldLogin, List<byte[]> allowedOldSids, string newLogin, byte[] newSid, ref bool hadMigratedUsers)
	{
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			SPWebApplication sPWebApplication = webApplication;
			if (null != sPWebApplication && sPWebApplication.MigratePolicyUser(oldLogin, newLogin, allowedOldSids, newSid))
			{
				hadMigratedUsers = true;
				sPWebApplication.Update();
			}
		}
	}

	private void MigrateUserOrGroupInServices(Guid subscriptionId, bool usersOnly, string oldLogin, List<byte[]> allowedOldSids, string newLogin, byte[] newSid, ref bool hadMigratedUsers)
	{
		foreach (SPService service in Services)
		{
			if (usersOnly)
			{
				if (service.Applications.MigrateUserAccount(subscriptionId, oldLogin, newLogin, allowedOldSids, newSid))
				{
					hadMigratedUsers = true;
				}
			}
			else if (service.Applications.MigrateGroupAccount(subscriptionId, oldLogin, newLogin, allowedOldSids, newSid))
			{
				hadMigratedUsers = true;
			}
		}
	}

	private void MigrateUserOrGroupForThirdParties(bool usersOnly, bool enforceSidHistory, string oldLogin, string newLogin, ref bool hadMigratedUsers)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary[oldLogin] = newLogin;
		if (ThirdPartyMigrate(dictionary, enforceSidHistory, usersOnly))
		{
			hadMigratedUsers = true;
		}
	}

	private static bool MigrateThirdPartyUsers(SPElementProvider provider, IEnumerable<SPMigrationRecord> migrationRecords, bool enforceSidHistory)
	{
		bool result = true;
		Assembly assembly = null;
		Type type = null;
		ISPUserMigrator iSPUserMigrator = null;
		foreach (SPUserMigratorElement item in provider.QueryForUserMigrators())
		{
			try
			{
				assembly = Assembly.Load(item.Assembly);
				type = assembly.GetType(item.Class, throwOnError: true);
				iSPUserMigrator = Activator.CreateInstance(type) as ISPUserMigrator;
			}
			catch (Exception ex)
			{
				iSPUserMigrator = null;
				ULS.SendTraceTag(5325720u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not create instace of user migrator. Assembly '{0}' Class '{1}', Feature '{2}' Exception '{3}'", item.Assembly, item.Class, item.FeatureDefinition.Id, ex);
			}
			if (iSPUserMigrator == null)
			{
				ULS.SendTraceTag(5325721u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Feature is not a user migrator. Assembly '{0}' Class '{1}' Feature '{2}'", item.Assembly, item.Class, item.FeatureDefinition.Id);
				continue;
			}
			foreach (SPMigrationRecord migrationRecord in migrationRecords)
			{
				if (!migrationRecord.IsGroup && !iSPUserMigrator.MigrateUserAccount(migrationRecord.Name, migrationRecord.MigratedName, enforceSidHistory))
				{
					result = false;
				}
			}
		}
		return result;
	}

	private static bool MigrateThirdPartyGroups(SPElementProvider provider, IEnumerable<SPMigrationRecord> migrationRecords)
	{
		bool result = false;
		Assembly assembly = null;
		Type type = null;
		ISPGroupMigrator iSPGroupMigrator = null;
		foreach (SPGroupMigratorElement item in provider.QueryForGroupMigrators())
		{
			try
			{
				assembly = Assembly.Load(item.Assembly);
				type = assembly.GetType(item.Class, throwOnError: true);
				iSPGroupMigrator = Activator.CreateInstance(type) as ISPGroupMigrator;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5325722u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not create instace of user migrator. Assembly '{0}' Class '{1}', Feature '{2}' Exception '{3}'", item.Assembly, item.Class, item.FeatureDefinition.Id, ex);
			}
			if (iSPGroupMigrator == null)
			{
				ULS.SendTraceTag(5325723u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Feature is not a group migrator. Assembly '{0}' Class '{1}' Feature '{2}'", item.Assembly, item.Class, item.FeatureDefinition.Id);
				continue;
			}
			result = true;
			foreach (SPMigrationRecord migrationRecord in migrationRecords)
			{
				if (migrationRecord.IsGroup && !iSPGroupMigrator.MigrateGroup(migrationRecord.Name, migrationRecord.MigratedName))
				{
					result = false;
				}
			}
		}
		return result;
	}

	internal static bool ThirdPartyMigrate(IEnumerable<SPMigrationRecord> migrationRecords, bool enforceSidHistoryIfPossible)
	{
		bool result = true;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		if (!MigrateThirdPartyUsers(availableProvider, migrationRecords, enforceSidHistoryIfPossible))
		{
			result = false;
		}
		if (!MigrateThirdPartyGroups(availableProvider, migrationRecords))
		{
			result = false;
		}
		return result;
	}

	internal static bool ThirdPartyMigrate(Dictionary<string, string> oldLoginToNewLoginMapping, bool enforceSidHistory, bool usersOnly)
	{
		bool result = false;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		if (usersOnly)
		{
			if (MigrateThirdPartyUsers(availableProvider, oldLoginToNewLoginMapping, enforceSidHistory))
			{
				result = true;
			}
		}
		else if (MigrateThirdPartyGroups(availableProvider, oldLoginToNewLoginMapping))
		{
			result = true;
		}
		return result;
	}

	private static bool MigrateThirdPartyUsers(SPElementProvider provider, Dictionary<string, string> oldLoginToNewLoginMapping, bool enforceSidHistory)
	{
		List<SPUserMigratorElement> list = provider.QueryForUserMigrators();
		bool result = false;
		foreach (SPUserMigratorElement item in list)
		{
			Assembly assembly = null;
			Type type = null;
			ISPUserMigrator iSPUserMigrator = null;
			Exception ex = null;
			try
			{
				assembly = Assembly.Load(item.Assembly);
				type = assembly.GetType(item.Class, throwOnError: true);
				iSPUserMigrator = Activator.CreateInstance(type) as ISPUserMigrator;
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (ex != null || iSPUserMigrator == null)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureLoadMigratorAssemblyFailed", item.Assembly, item.Class, item.FeatureDefinition.Id), ex);
			}
			foreach (string key in oldLoginToNewLoginMapping.Keys)
			{
				string newLogin = oldLoginToNewLoginMapping[key];
				if (iSPUserMigrator.MigrateUserAccount(key, newLogin, enforceSidHistory))
				{
					result = true;
				}
			}
		}
		return result;
	}

	private static bool MigrateThirdPartyGroups(SPElementProvider provider, Dictionary<string, string> oldLoginToNewLoginMapping)
	{
		List<SPGroupMigratorElement> list = provider.QueryForGroupMigrators();
		bool result = false;
		foreach (SPGroupMigratorElement item in list)
		{
			Assembly assembly = null;
			Type type = null;
			ISPGroupMigrator iSPGroupMigrator = null;
			Exception ex = null;
			try
			{
				assembly = Assembly.Load(item.Assembly);
				type = assembly.GetType(item.Class, throwOnError: true);
				iSPGroupMigrator = Activator.CreateInstance(type) as ISPGroupMigrator;
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (ex != null || iSPGroupMigrator == null)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureLoadMigratorAssemblyFailed", item.Assembly, item.Class, item.FeatureDefinition.Id), ex);
			}
			foreach (string key in oldLoginToNewLoginMapping.Keys)
			{
				string newName = oldLoginToNewLoginMapping[key];
				if (iSPGroupMigrator.MigrateGroup(key, newName))
				{
					result = true;
				}
			}
		}
		return result;
	}

	public static SPFarm Open(SqlConnectionStringBuilder connectionString, SecureString passphrase)
	{
		return Open(connectionString, passphrase, autoResolveMissingTypes: false);
	}

	internal static SPFarm Open(SqlConnectionStringBuilder connectionString, SecureString passphrase, bool autoResolveMissingTypes)
	{
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		ULS.SendTraceTag(959734625u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening the SPFarm, {0}.", SqlSession.GetConnectionStringForLogging(connectionString.ToString()));
		SPConfigurationDatabase sPConfigurationDatabase = new SPConfigurationDatabase();
		sPConfigurationDatabase.AutoResolveMissingTypes = autoResolveMissingTypes;
		sPConfigurationDatabase.Initialize(connectionString, enableCaching: false, checkCompatibility: true);
		SPFarm farm = sPConfigurationDatabase.Farm;
		SPRemoteFarmCacheRefreshJobDefinition sPRemoteFarmCacheRefreshJobDefinition = SPRemoteFarmCacheRefreshJobDefinition.FindExistingJob(farm);
		if (sPRemoteFarmCacheRefreshJobDefinition != null)
		{
			ULS.SendTraceTag(959734626u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Loading the cache for the remote SPFarm, {0}.", SqlSession.GetConnectionStringForLogging(connectionString.ToString()));
			sPConfigurationDatabase.SetCacheState(enabled: true);
		}
		farm.m_SecureStringPassphrase = passphrase;
		byte[] storedFarmEncryptionKey = SPCredentialManager.StoredFarmEncryptionKey;
		if (storedFarmEncryptionKey == null)
		{
			SPCredentialManager.StoredFarmEncryptionKey = farm.StoredFarmEncryptionKey;
		}
		return farm;
	}

	[Obsolete("Use the SPFarm.Open method that takes a passphrase.", false)]
	public static SPFarm Open(SqlConnectionStringBuilder connectionString, string username, SecureString password)
	{
		throw new InvalidOperationException(SPResource.GetString("ObsoleteSPFarmOpen"));
	}

	[Obsolete("Use the SPFarm.Open method that takes a passphrase.", false)]
	public static SPFarm Open(SqlConnectionStringBuilder connectionString, string user, string password)
	{
		return Open(connectionString, user, SPSecureString.FromString(password));
	}

	public static SPFarm Open(string connectionString)
	{
		return Open(new SqlConnectionStringBuilder(connectionString), null);
	}

	public SPPersistedObject GetObject(Guid id)
	{
		SPPersistedObject sPPersistedObject = base.ConfigurationDatabase.GetObject(id);
		if (null == sPPersistedObject)
		{
			for (int num = 15; num >= 14; num--)
			{
				string name = SPFeatureDefinition.BuildFeatureDefintionName(id, num);
				sPPersistedObject = base.ConfigurationDatabase.GetObject(name, base.Id, typeof(SPFeatureDefinition));
				if (null != sPPersistedObject)
				{
					return sPPersistedObject;
				}
			}
		}
		return sPPersistedObject;
	}

	internal void ImportObjects(DirectoryInfo dir, SPPersistedObject parent)
	{
		if (!dir.Exists)
		{
			ULS.SendTraceTag(5297309u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing configuration object import. Import directory not found: {0}", dir.FullName);
			return;
		}
		using (new SPMonitoredScope("Importing configuration objects"))
		{
			FileInfo[] files = dir.GetFiles("*.xml");
			foreach (FileInfo fileInfo in files)
			{
				try
				{
					ULS.SendTraceTag(5297310u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Importing Configuration Object from {0}", fileInfo.FullName);
					SPPersistedObject sPPersistedObject = SPPersistedObject.CreateFromFile(fileInfo, parent);
					sPPersistedObject.Update(ensure: true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5297311u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Configuration Object in {0} failed to import successfully {1}", fileInfo.FullName, ex.ToString());
				}
			}
		}
	}

	public SPFeatureDefinition GetPersistedFeatureDefinition(Guid featureId, int compatibilityLevel)
	{
		return GetPersistedFeatureDefinition(featureId, compatibilityLevel, fallback: false);
	}

	public SPFeatureDefinition GetPersistedFeatureDefinition(Guid featureId, int compatibilityLevel, bool fallback)
	{
		if (compatibilityLevel > 15 || compatibilityLevel < 14)
		{
			throw new ArgumentOutOfRangeException("compatibilityLevel");
		}
		string name = SPFeatureDefinition.BuildFeatureDefintionName(featureId, compatibilityLevel);
		SPPersistedObject sPPersistedObject = base.ConfigurationDatabase.GetObject(name, base.Id, typeof(SPFeatureDefinition));
		if (null == sPPersistedObject && fallback)
		{
			for (int num = compatibilityLevel - 1; num >= 14; num--)
			{
				name = SPFeatureDefinition.BuildFeatureDefintionName(featureId, num);
				sPPersistedObject = base.ConfigurationDatabase.GetObject(name, base.Id, typeof(SPFeatureDefinition));
				if (null != sPPersistedObject)
				{
					break;
				}
			}
		}
		return sPPersistedObject as SPFeatureDefinition;
	}

	public void RemoveObsoleteClass(Guid classid)
	{
		base.ConfigurationDatabase.DeleteClass(classid);
	}

	public SPPersistedObject GetObject(string name, Guid parentId, Type type)
	{
		return base.ConfigurationDatabase.GetObject(name, parentId, type);
	}

	public override void Update()
	{
		if (Status == SPObjectStatus.Online)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
			ULS.SendTraceTag(6345035u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPFarm object will cause brief perf degradation. Callstack: {0}", text);
			ULSEvent.eventSPFarmUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
		}
		if (m_DiagnosticsSettingsUpdated)
		{
			DiagnosticsSettingsUpdated();
		}
		base.Update();
		if (GetChild<SPLicenseEntityMappingManager>() == null)
		{
			UserLicensableEntityMappingManager.Update();
		}
		if (AccountPasswordSettingDetails.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.AccountPasswordSetting.Update", "Password Management Settings", AccountPasswordSettingDetails);
		}
		SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
	}

	public List<SPFeatureDefinition> GetFeatureDefinitionsByVersion(int compatibilityLevel)
	{
		List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
		foreach (SPFeatureDefinition featureDefinition in FeatureDefinitions)
		{
			if (featureDefinition.CompatibilityLevel == compatibilityLevel)
			{
				list.Add(featureDefinition);
			}
		}
		return list;
	}

	public void EnableCaching()
	{
		if (Local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
		}
		if (this == Local)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInLocalFarm"));
		}
		SPRemoteFarmCacheRefreshJobDefinition sPRemoteFarmCacheRefreshJobDefinition = new SPRemoteFarmCacheRefreshJobDefinition(this);
		sPRemoteFarmCacheRefreshJobDefinition.Update(ensure: true);
	}

	public void DisableCaching()
	{
		if (this == Local)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInLocalFarm"));
		}
		if (Local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
		}
		SPRemoteFarmCacheRefreshJobDefinition sPRemoteFarmCacheRefreshJobDefinition = SPRemoteFarmCacheRefreshJobDefinition.FindExistingJob(this);
		if (sPRemoteFarmCacheRefreshJobDefinition != null)
		{
			sPRemoteFarmCacheRefreshJobDefinition.Delete();
		}
	}

	internal static void OnPostFarmCreated(SPFarm farm)
	{
		EventHandler<SPFarmCreationEventArgs> farmCreated = SPFarm.FarmCreated;
		if (farmCreated != null)
		{
			SPFarmCreationEventArgs e = new SPFarmCreationEventArgs(farm);
			farmCreated(farm, e);
		}
	}

	protected internal void OnPreFarmJoin()
	{
		EventHandler<SPFarmJoinEventArgs> farmJoining = this.FarmJoining;
		if (farmJoining != null)
		{
			SPFarmJoinEventArgs e = new SPFarmJoinEventArgs(this, null);
			farmJoining(this, e);
		}
	}

	protected internal void OnPostFarmJoin(SPServer server)
	{
		EventHandler<SPFarmJoinEventArgs> farmJoined = this.FarmJoined;
		if (farmJoined != null)
		{
			SPFarmJoinEventArgs e = new SPFarmJoinEventArgs(this, server);
			farmJoined(this, e);
		}
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		if (InitializationSettings.IsEnabled)
		{
			base.Properties["DisableIntranetCalls"] = true;
			base.Properties["DisableIntranetCallsFromApps"] = true;
			base.Properties["GuestSharingEnabled"] = true;
			base.Properties["MetadataSize"] = InitializationSettings.GetValue<string>("MetadataSize");
			base.Properties["BCSAllowedDataTypes"] = InitializationSettings.GetValue<string>("BCSAllowedDataTypes");
			base.Properties["OverrideProfileAdminPersonalSitesAspx"] = InitializationSettings.GetValue<string>("OverrideProfileAdminPersonalSitesAspx");
			base.Properties["DisableIntranetCallsInBCS"] = InitializationSettings.GetValue<bool>("DisableIntranetCallsInBCS");
			base.Properties["DisableOffliningInBCS"] = InitializationSettings.GetValue<bool>("DisableOffliningInBCS");
			base.Properties["UseNewsFeedEnabledSetting"] = InitializationSettings.GetValue<bool>("UseNewsFeedEnabledSetting");
			base.Properties["DontAttributeSharedServiceResourcesToCaller"] = InitializationSettings.GetValue<bool>("DontAttributeSharedServiceResourcesToCaller");
			base.Properties["RouteToSameRoleIfPossible"] = InitializationSettings.GetValue<bool>("RouteToSameRoleIfPossible");
			if (InitializationSettings.ContainsKey("DoNotStorePerfCountersInUsageDB"))
			{
				base.Properties["DoNotStorePerfCountersInUsageDB"] = InitializationSettings.GetValue<bool>("DoNotStorePerfCountersInUsageDB");
			}
			base.Properties["DisableCustomPageForCredInputInSSS"] = InitializationSettings.GetValue<bool>("DisableCustomPageForCredInputInSSS");
			base.Properties["DisableMultiTargetAppTypeInSSS"] = InitializationSettings.GetValue<bool>("DisableMultiTargetAppTypeInSSS");
			base.Properties["ShowExternalSharingWarning"] = InitializationSettings.GetValue<bool>("TenantXP_ShowExternalSharingWarning");
			base.Properties["IsCNHosted"] = InitializationSettings.GetValue<bool>("TenantXP_IsCNHosted");
			base.Properties["SPO-SignInContextCertificateThumbprint"] = InitializationSettings.GetValue<string>("Certificate_SignInContext_PrimaryCertThumbprint");
			base.Properties["SPO-SignInContextSecondaryCertificateThumbprint"] = InitializationSettings.GetValue<string>("Certificate_SignInContext_SecondaryCertThumbprint");
			base.Properties["SPO-SignInGateKeeperCertificateThumbprint"] = InitializationSettings.GetValue<string>("Certificate_SignInGateKeeper_PrimaryCertThumbprint");
			base.Properties["SPO-SignInGateKeeperSecondaryCertificateThumbprint"] = InitializationSettings.GetValue<string>("Certificate_SignInGateKeeper_SecondaryCertThumbprint");
			base.Properties["SPO-SignInGateKeeperHashSeed"] = InitializationSettings.GetValue<string>("Security_SignInGateKeeperHashSeed");
			base.Properties["SPO-GuestSharingUIEnabled"] = InitializationSettings.GetValue<bool>("GuestSharingUIEnabled");
			base.Properties["SystemAccountName"] = InitializationSettings.GetValue<string>("SystemAccountName");
			base.Properties["FarmLabel"] = InitializationSettings.GetValue<string>("GridFarmLabel");
			InitializeDefaultServerDebugFlags();
		}
		SPProcessContext.Current["WSS_PROVISIONING_FARM"] = this;
		EventHandler<SPFarmCreationEventArgs> farmCreating = SPFarm.FarmCreating;
		if (farmCreating != null)
		{
			SPFarmCreationEventArgs e = new SPFarmCreationEventArgs(this);
			farmCreating(this, e);
		}
	}

	internal void InitializeDefaultServerDebugFlags()
	{
		if (InitializationSettings.GetValue<bool>("EnableInvalidLiveSIDCheck"))
		{
			ServerDebugFlags.Add(25017);
		}
		if (InitializationSettings.GetValue<bool>("EnableFailOnInvalidLiveSID"))
		{
			ServerDebugFlags.Add(25018);
		}
		if (InitializationSettings.GetValue<bool>("EnableOfficeMain1555469SiteLookupFix"))
		{
			ServerDebugFlags.Add(25023);
		}
		if (InitializationSettings.GetValue<bool>("EnableMultipleAntivirusJobInstances"))
		{
			ServerDebugFlags.Add(25035);
		}
	}

	internal void EnsureSPDistributedCacheService()
	{
		if (!SPDistributedCacheClusterConfigHelper.IsVelocityInstalled)
		{
			ULS.SendTraceTag(909857u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "WARNING AppFabric 1.1 for Windows Server is not installed. Please install the AppFabric 1.1 for Windows Server and rerun the psconfig.");
			return;
		}
		using (new SPMonitoredScope("Creating SPDistributedCacheService"))
		{
			try
			{
				SPDistributedCacheService value = Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
				if (value == null)
				{
					ULS.SendTraceTag(131232u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Creating SPDistributedCacheService.");
					value = new SPDistributedCacheService(SPConstants.CacheServiceName, this);
					value.Update(ensure: true);
					value.EnsureSPDistributedCacheClusterInfoInConfigDB();
					ULS.SendTraceTag(1852999u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully created SPDistributedCacheService.");
				}
				else
				{
					ULS.SendTraceTag(1853000u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheService already exists.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131234u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while creating SPDistributedCacheService. Exception '{0}'.", ex.ToString());
			}
		}
	}

	internal void ReprovisionAllCredentialsLocally()
	{
		SPFarmProcessIdentityCollection sPFarmProcessIdentityCollection = new SPFarmProcessIdentityCollection(this);
		SPProcessIdentity sPProcessIdentity = null;
		Exception ex = null;
		foreach (SPProcessIdentity item in sPFarmProcessIdentityCollection)
		{
			try
			{
				SPTimerService sPTimerService = item.Parent as SPTimerService;
				if (null != sPTimerService)
				{
					sPProcessIdentity = item;
					continue;
				}
				SPWebService sPWebService = item.Parent as SPWebService;
				if (!(null != sPWebService) || !(sPWebService.Name == SPConstants.AdminObjectName))
				{
					if (!item.IsCredentialDeploymentEnabled)
					{
						ULS.SendTraceTag(1718826343u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping provision in ReprovisionAllCredentialsLocally because credential deployment disabled for {0}", item.Name);
					}
					else
					{
						item.Provision();
					}
				}
			}
			catch (Exception ex2)
			{
				ULSEvent.eventULS5767.Send(ex2.Message);
				if (ex == null)
				{
					ex = ex2;
				}
			}
		}
		SPPersistedTypeCollection<SPIisWebServiceApplicationPool> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPIisWebServiceApplicationPool>(this);
		foreach (SPIisWebServiceApplicationPool item2 in sPPersistedTypeCollection)
		{
			try
			{
				item2.ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
			}
			catch (Exception ex3)
			{
				ULSEvent.eventULS5767.Send(ex3.Message);
				if (ex == null)
				{
					ex = ex3;
				}
			}
		}
		try
		{
			SPCredentialDeployment.UpdateFarmUser(sPProcessIdentity.CurrentIdentityType, sPProcessIdentity.Username, setLocalOnly: true);
		}
		catch (Exception ex4)
		{
			ULSEvent.eventULS5767.Send(ex4.Message);
			if (ex == null)
			{
				ex = ex4;
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	internal void FireRestoreCompleteEvent(object sender, SPRestoreEventArgs restoreInfo)
	{
		if (SPFarm.ObjectsRestored != null)
		{
			SPFarm.ObjectsRestored(sender, restoreInfo);
		}
	}

	internal void FireChangeEvent(Guid objectId, SPPersistedObjectChangeEvent evt)
	{
		SPConfigurationChangeEventHandler sPConfigurationChangeEventHandler = null;
		SPPersistedObjectChangeEvent sPPersistedObjectChangeEvent;
		switch (evt)
		{
		case SPPersistedObjectChangeEvent.Create:
			sPConfigurationChangeEventHandler = SPFarm.ObjectCreated;
			sPPersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Create;
			break;
		case SPPersistedObjectChangeEvent.Change:
			sPConfigurationChangeEventHandler = SPFarm.ObjectChanged;
			sPPersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Change;
			break;
		case SPPersistedObjectChangeEvent.Delete:
			sPConfigurationChangeEventHandler = SPFarm.ObjectDeleted;
			sPPersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
			break;
		default:
			sPPersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
			ULS.ShipAssertTag(943219066u, ULSCat.msoulscat_WSS_Topology, false, "Unknown persisted object change event type.");
			break;
		}
		if (sPConfigurationChangeEventHandler != null)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "FireChangeEvent {0} - {1}", new object[2] { objectId, sPPersistedObjectChangeEvent });
			using (new SPTaskUsageMonitoredScope(null, name, TraceSeverity.Verbose))
			{
				SPConfigurationChangeEventArgs e = new SPConfigurationChangeEventArgs(this, objectId, sPPersistedObjectChangeEvent);
				sPConfigurationChangeEventHandler(this, e);
			}
		}
		if (objectId == SPXmlDocCacheRefreshSentinel.WellKnownId)
		{
			SPXmlDocCache.Flush();
		}
	}

	internal static void ValidateLogonAccount(ref string username, SecureString password)
	{
		if (username == null || username.Length == 0)
		{
			throw new ArgumentNullException("username");
		}
		if (password == null || password.Length == 0)
		{
			throw new ArgumentNullException("password");
		}
		ULS.SendTraceTag(943219250u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validating Farm Account: {0}", username);
		SPAdvApi32.LookupAccountName(username, out var strDomainName, out var sidUse);
		string[] array = username.Split('\\');
		string userName;
		if (array.Length != 2)
		{
			if (array.Length != 1 || string.IsNullOrEmpty(strDomainName))
			{
				ULS.SendTraceTag(943219251u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The Farm Account, {0}, is not a correctly formatted domain account.", username);
				throw new ArgumentException(SPResource.GetString("LoginNotInValidDomainAccountFormat", username));
			}
			userName = username;
			username = strDomainName + "\\" + username;
		}
		else
		{
			userName = array[1];
		}
		if (SPAdvApi32.SID_NAME_USE.SidTypeUser != sidUse)
		{
			ULS.SendTraceTag(943219252u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The Farm Account, {0}, is not of type SID_NAME_USE.SidTypeUser.", username);
			throw new ArgumentException(SPResource.GetString("LoginNotInValidDomainAccountFormat", username));
		}
		ULS.SendTraceTag(943219253u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to LogonUser using the Farm Account to verify the password, {0}.", username);
		if (SPAdvApi32.UnsafeNativeMethods.LogonUser(userName, strDomainName, SPSecureString.ToString(password), SPAdvApi32.LogonType.LOGON32_LOGON_NETWORK, SPAdvApi32.LogonProvider.LOGON32_PROVIDER_DEFAULT, out var phToken))
		{
			ULS.SendTraceTag(943219254u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "LogonUser succeeded for {0}.", username);
			phToken.Dispose();
			ULS.SendTraceTag(943219256u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} is a valid Farm Account.", username);
			return;
		}
		ULS.SendTraceTag(943219255u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "LogonUser failed for {0}.", username);
		throw new Win32Exception(5, SPResource.GetString("PasswordIncorrect", username));
	}

	internal static bool CurrentUserIsBoxAdministrator()
	{
		IClaimsIdentity val = null;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		if ((val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null)) != null && !SPSecurity.ImpersonatingSelf)
		{
			return CurrentClaimsUserIsBoxAdministrator(val);
		}
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(ntIdentity);
		return windowsPrincipal.IsInRole(s_BoxAdminSid);
	}

	private static bool CurrentClaimsUserIsBoxAdministrator(IClaimsIdentity identity)
	{
		if (identity == null || !((IIdentity)identity).IsAuthenticated)
		{
			return false;
		}
		SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)identity).Name);
		if (!SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, sPClaim.OriginalIssuer))
		{
			return false;
		}
		string text = s_BoxAdminSid.Translate(typeof(NTAccount)).Value;
		int num = text.IndexOf('\\');
		if (0 < num && num + 1 < text.Length)
		{
			text = text.Substring(num + 1);
		}
		string[] array = SPNetApi32.NetLocalGroupGetMembers(text);
		NTAccount nTAccountFromClaim = SPActiveDirectoryClaimProvider.GetNTAccountFromClaim(sPClaim);
		string[] array2 = array;
		foreach (string a in array2)
		{
			if (string.Equals(a, nTAccountFromClaim.Value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		try
		{
			if (SPSecurityContext.IsWindowsIdentityAvailable)
			{
				using WindowsIdentity windowsIdentity = SPSecurityContext.GetWindowsIdentity();
				if (windowsIdentity != null)
				{
					WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
					return windowsPrincipal.IsInRole(s_BoxAdminSid);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(1731342896u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No windows identity for {0}.", nTAccountFromClaim.Value);
		}
		return false;
	}

	private static SecurityIdentifier CurrentClaimsUserSid(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			return null;
		}
		foreach (Claim claim in identity.Claims)
		{
			if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
			{
				if (!SPClaim.EqualClaimValues(claim.Value, SPIdentityProviderTypes.Windows))
				{
					return null;
				}
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType))
			{
				try
				{
					return (SecurityIdentifier)new NTAccount(claim.Value).Translate(typeof(SecurityIdentifier));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698195254u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFarm.CurrentClaimsUserSid() failed for user '{0}', Exception: {1}.", claim.Value, ex);
					return null;
				}
			}
		}
		return null;
	}

	internal void OnMasterPassphraseUpdate()
	{
		SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
		fromFarm.OnMasterPassphraseUpdate();
	}

	internal bool MasterPassphraseIsValid(SecureString masterPassphrase)
	{
		SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
		return fromFarm.MasterPassphraseIsValid(masterPassphrase);
	}

	internal static void ValidateProposedPassphraseComplexity(SecureString masterPassphrase)
	{
		char[] array = SPSecureString.ToString(masterPassphrase).ToCharArray();
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if ('a' <= array[i] && array[i] <= 'z')
			{
				num++;
				break;
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if ('A' <= array[i] && array[i] <= 'Z')
			{
				num++;
				break;
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if ('0' <= array[i] && array[i] <= '9')
			{
				num++;
				break;
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (('a' > array[i] || array[i] > 'z') && ('A' > array[i] || array[i] > 'Z') && ('0' > array[i] || array[i] > '9'))
			{
				num++;
				break;
			}
		}
		if (num < 3 || array.Length < 8)
		{
			string strMessage = SPResource.GetString("PassphraseNotComplexEnough", 8);
			throw new SPException(strMessage);
		}
	}

	internal bool CurrentUserIsMemberOfCentralAdministratorsGroup()
	{
		ULS.SendTraceTag(2913816u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user a member of the sharepoint CentralAdmin administrators site group?");
		bool flag = false;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		SecurityIdentifier securityIdentifier;
		if (val != null && !SPSecurity.ImpersonatingSelf)
		{
			securityIdentifier = CurrentClaimsUserSid(val);
			if (securityIdentifier == null)
			{
				return false;
			}
		}
		else
		{
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			securityIdentifier = windowsIdentity.User;
		}
		if (CentralAdminAdministratorsCache.ContainsKey(securityIdentifier))
		{
			flag = CentralAdminAdministratorsCache[securityIdentifier];
		}
		else if (AdminAppPoolSid != null && securityIdentifier == AdminAppPoolSid)
		{
			ULS.SendTraceTag(2913817u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is the admimAppPool account.");
			flag = true;
		}
		else
		{
			flag = PerformCentralAdministratorsGroupOperation(AdminGroupOperation.CheckMembership, null, null, out var groupExists);
			if (!groupExists && !Joined)
			{
				flag = true;
				ULS.SendTraceTag(2913818u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CentralAdmin Administrator check bypassed for provisioning.");
			}
			CentralAdminAdministratorsCache[securityIdentifier] = flag;
		}
		return flag;
	}

	public bool CurrentUserIsAdministrator()
	{
		return CurrentUserIsAdministrator(allowContentApplicationAccess: false);
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	public bool CurrentUserIsAdministrator(bool allowContentApplicationAccess)
	{
		ULS.SendTraceTag(943219257u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Determining if the current user is a SharePoint Farm Administrator");
		if (SPSecurity.SuppressFarmAdminCheck)
		{
			ULS.SendTraceTag(4253570u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check is suppressed.");
			return true;
		}
		bool flag = false;
		if ((!allowContentApplicationAccess || !SPSecurity.CurrentProcessIsWebServer()) && !SPSecurity.AdministrationAllowedInCurrentProcess)
		{
			ULS.SendTraceTag(1718104682u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check disabled for this process.");
			return false;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		bool flag2 = SPSecurity.AuthenticationMode == AuthenticationMode.Windows;
		if (val != null && ((IIdentity)val).IsAuthenticated)
		{
			Guid id = new Guid("26D083AB-9CCB-4201-A454-4B0549FFC123");
			Claim singleClaim = val.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider);
			if (SPKillSwitch.IsActivated(id, "11/11/2017", "CheckNullIdentityProviderClaimKillSwitch"))
			{
				flag2 = SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows);
			}
			else if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
			{
				flag2 = SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows);
			}
			else
			{
				flag2 = false;
				ULS.SendTraceTag(25481559u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No identity provider claim or value found for the identity. Therefore setting isWindowsAuth to false");
			}
		}
		if (!flag2)
		{
			ULS.SendTraceTag(943219297u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check cannot succeed in non-Windows Authentication.");
		}
		else
		{
			if (CurrentUserIsBoxAdministrator())
			{
				return true;
			}
			SecurityIdentifier securityIdentifier;
			if (val != null && !SPSecurity.ImpersonatingSelf)
			{
				securityIdentifier = CurrentClaimsUserSid(val);
				if (securityIdentifier == null)
				{
					return false;
				}
			}
			else
			{
				using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
				securityIdentifier = windowsIdentity.User;
			}
			if (FarmAdministratorsCache.ContainsKey(securityIdentifier))
			{
				flag = FarmAdministratorsCache[securityIdentifier];
			}
			else
			{
				ULS.SendTraceTag(943219298u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user the farm account?");
				if (AdminAppPoolSid != null && securityIdentifier == AdminAppPoolSid)
				{
					ULS.SendTraceTag(943219299u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is the farm account.");
					flag = true;
				}
				else if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
				{
					ULS.SendTraceTag(943219300u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is LocalSystem.");
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(943219301u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is NOT the farm account.");
					if (SPManager.PeekIsUpgradeRunning() && SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
					{
						bool flag3 = true;
						try
						{
							new PermissionSet(PermissionState.Unrestricted).Demand();
						}
						catch (SecurityException)
						{
							flag3 = false;
						}
						if (flag3)
						{
							ULS.SendTraceTag(947284280u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The user is a BUILTIN\\Admin and running upgrade; allow farm admin access.");
							return true;
						}
						ULS.SendTraceTag(947284281u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The user is a BUILTIN\\Admin and running upgrade, but does not have full trust.");
					}
					ULS.SendTraceTag(943219302u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user a member of the sharepoint administrators central admin site group?");
					flag = PerformCentralAdministratorsGroupOperation(AdminGroupOperation.CheckMembership, null, null, out var groupExists);
					if (!groupExists && !Joined)
					{
						flag = true;
						ULS.SendTraceTag(946108783u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check bypassed for provisioning.");
					}
				}
				FarmAdministratorsCache[securityIdentifier] = flag;
			}
		}
		return flag;
	}

	internal bool PerformCentralAdministratorsGroupOperation(AdminGroupOperation operation, string[] usersToAdd, string[] usersToRemove, out bool groupExists)
	{
		bool result = false;
		groupExists = true;
		try
		{
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(this);
			if (instanceLocalToFarm == null)
			{
				ULS.SendTraceTag(943219304u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
				groupExists = false;
			}
			else
			{
				Uri responseUri = instanceLocalToFarm.GetResponseUri(SPUrlZone.Default, "/");
				IIdentity identity;
				using SPSite sPSite = new SPSite(instanceLocalToFarm.Farm, instanceLocalToFarm.GetResponseUri(SPUrlZone.Default, "/"), contextSite: false, SPSecurity.GetCurrentUserTokenNoApplicationPrincipalDelegated(instanceLocalToFarm, responseUri, out identity));
				if (sPSite == null)
				{
					ULS.SendTraceTag(943219305u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The central admin site does not exist.");
					groupExists = false;
				}
				else
				{
					SPWeb rootWeb = sPSite.RootWeb;
					if (rootWeb == null)
					{
						ULS.SendTraceTag(943219306u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The central admin web does not exist.");
						groupExists = false;
					}
					else
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							SPGroup sPGroup = rootWeb.SiteGroups[SPConstants.FarmAdministratorsGroupId];
							switch (operation)
							{
							case AdminGroupOperation.CheckMembership:
								result = sPGroup.ContainsCurrentUser;
								break;
							case AdminGroupOperation.UpdateUsers:
								sPGroup.Users.RemoveCollection(usersToRemove);
								foreach (string loginName in usersToAdd)
								{
									sPGroup.Users.Add(loginName, null, null, null);
								}
								sPGroup.Update();
								result = true;
								break;
							case AdminGroupOperation.CopyMembersToWorkerProcessGroup:
								foreach (SPUser user in sPGroup.Users)
								{
									SPProvisioningAssistant.AddGroupMember(user.LoginName, SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG);
								}
								break;
							}
						}
					}
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(943219307u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The current thread cannot access the central admin site.");
		}
		return result;
	}

	private void AddAdministrationGroupMembersToWorkerProcessGroup()
	{
		PerformCentralAdministratorsGroupOperation(AdminGroupOperation.CopyMembersToWorkerProcessGroup, null, null, out var _);
	}

	private static void FindLocal(out SPFarm farm, out bool isJoined)
	{
		isJoined = false;
		farm = null;
		try
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local != null)
			{
				farm = local.Farm;
				isJoined = true;
			}
		}
		catch (PlatformNotSupportedException ex)
		{
			ULS.SendTraceTag(1714583658u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "A PlatformNotSupportedException occured while trying to acquire the local farm: {0}", ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(943219308u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "An exception occured while trying to acquire the local farm: {0}", ex2.ToString());
		}
		if (farm == null)
		{
			farm = (SPFarm)SPProcessContext.Current["WSS_PROVISIONING_FARM"];
		}
	}

	internal static SPServerRole? ValidateAndEnforceServerRole(bool serverRoleOptional, SPServerRole? serverRole)
	{
		ULS.SendTraceTag(8233245u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate and enforce server role, its input value = {0}", serverRole);
		if (!serverRole.HasValue)
		{
			if (!serverRoleOptional)
			{
				ULS.SendTraceTag(8233246u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "An exception is thrown because server role is not specified but MinRole is opt-in");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotSpecifiedOnJoinFarm"));
			}
			serverRole = SPServerRole.Custom;
		}
		ULS.SendTraceTag(8233247u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "After server role is enforced, its value is {0}", serverRole.Value);
		return serverRole;
	}

	private SPServerRole? ValidateAndEnforceServerRole(SPServerRole? serverRole)
	{
		serverRole = ValidateAndEnforceServerRole(ServerRoleOptional, serverRole);
		IEnumerable<SPServer> source = Servers.Where((SPServer s) => s.Role != SPServerRole.Invalid);
		int num = source.Count();
		SPServer sPServer = source.FirstOrDefault((SPServer s) => s.Role == SPServerRole.SingleServerFarm);
		if (num > 0)
		{
			if (serverRole == SPServerRole.SingleServerFarm)
			{
				ULS.SendTraceTag(8233248u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Server with SingleServerFarm role is blocked from joining the farm because there are already {0} servers in the farm", num);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SingleServerFarm_NotAllowToJoinFarm", num.ToString()));
			}
			if (sPServer != null)
			{
				ULS.SendTraceTag(8233249u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Server with {0} role is blocked from joining the farm because there is a server with SingleServerFarm role in the farm", serverRole.Value);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SingleServerFarm_NotAllowOtherRolesToJoin", sPServer.DisplayName));
			}
		}
		return serverRole;
	}

	internal void InvalidateLocal(bool invalidateConfigCache)
	{
		SPConfigurationDatabase.InvalidateLocal();
	}

	internal static List<Guid> GetInstalledProductIds()
	{
		List<Guid> list = new List<Guid>();
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS\\InstalledProducts");
		string[] valueNames = registryKey.GetValueNames();
		string[] array = valueNames;
		foreach (string text in array)
		{
			string text2 = registryKey.GetValue(text, string.Empty).ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					Guid item = new Guid(text2);
					list.Add(item);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1681158760u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Id '{0}' found under registry key '{1}' value '{2}'.", text2, registryKey, text);
					throw;
				}
			}
		}
		return list;
	}

	internal void EnsureCurrentServerProductsMatchFarmProducts()
	{
		List<Guid> list = new List<Guid>(Products);
		List<Guid> installedProductIds = GetInstalledProductIds();
		bool flag = false;
		if (list.Count == installedProductIds.Count)
		{
			foreach (Guid item in installedProductIds)
			{
				if (!list.Contains(item))
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		foreach (SPServer server in Servers)
		{
			if (server.Role != SPServerRole.Invalid)
			{
				ULS.SendTraceTag(1702261298u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The license state {0} for the current server doesn't match the farm's license state {1}.", GetProductsString(installedProductIds), GetProductsString(list));
				throw new SPException(SPResource.GetString("MismatchedLicensesOnFarmJoin"));
			}
		}
		ULS.SendTraceTag(1702261299u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The current server's license {0} doesn't match the farm's license state {1}. However, there are no existing servers in the farm, so refreshing the farm's license state to match the current server", GetProductsString(installedProductIds), GetProductsString(list));
		Products = installedProductIds;
	}

	private string GetProductsString(List<Guid> products)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		foreach (Guid product in products)
		{
			stringBuilder.Append(product.ToString());
			stringBuilder.Append(";");
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.SetParameter("SPName", Name);
		info.SetParameter("Id", base.Id);
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local != null && local.ApplicationPool != null && info.BackupRestore != null && local.ApplicationPool.CurrentIdentityType != IdentityType.SpecificUser)
		{
			string path = info.GenerateFileMapping("NetworkService");
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					path = Path.Combine(info.Location, path);
					FileInfo fileInfo = new FileInfo(path);
					using FileStream fileStream = fileInfo.OpenWrite();
					byte[] masterKey = SPCredentialManager.MasterKey;
					fileStream.Write(masterKey, 0, masterKey.Length);
					info.BackupRestore.UsingNetworkServices = true;
				}
			}
			catch
			{
				throw;
			}
		}
		return true;
	}

	internal void HandleMasterKeyOnRestore(SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (string.IsNullOrEmpty(info.GetParameter("NetworkService")))
		{
			return;
		}
		string path = info.ReverseFileMapping("NetworkService");
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				string fileName = Path.Combine(info.BackupDevice.Location, path);
				FileInfo fileInfo = new FileInfo(fileName);
				if (!fileInfo.Exists)
				{
					return;
				}
				int num = (int)fileInfo.Length;
				if (num <= 0)
				{
					return;
				}
				byte[] array = new byte[num];
				using FileStream fileStream = fileInfo.OpenRead();
				fileStream.Read(array, 0, num);
				m_rgbMasterKey = array;
			}
		}
		catch
		{
			throw;
		}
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
		if (!info.Initializing)
		{
			SPRestore sPRestore = (SPRestore)info.BackupRestore;
			if (!sPRestore.RestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				ClearRestoreListOfConfigDb(sPRestore.CombinedRestoreList);
				ClearRestoreListOfConfigDb(sPRestore.BackupList);
			}
		}
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		bool result = true;
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPRestore sPRestore = (SPRestore)info.BackupRestore;
		if (!sPRestore.RestoreSettings.RestoreEntireFarm)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("NotRestoringConfigurationDatabase"));
		}
		try
		{
			Guid id = new Guid(info.GetParameter("Id"));
			info.MergeSPPersistedObjectState(id, Local);
			Local.Update();
		}
		catch (Exception ex)
		{
			info.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
			info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			result = false;
		}
		info.CurrentProgress = 50;
		return result;
	}

	private void ClearRestoreListOfConfigDb(IDictionary list)
	{
		IDictionaryEnumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			if (sPBackupRestoreObject.IBackupRestore is SPConfigurationDatabase || sPBackupRestoreObject.IBackupRestore is SPAdministrationWebApplication || sPBackupRestoreObject.Information.GetParameterAsBool("IsAdministrationContentDatabase", defaultValue: false))
			{
				sPBackupRestoreObject.CanRestore = false;
			}
		}
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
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
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("FarmDescription"));
		base.ConfigurationDatabase.AddBackupObjects(sPBackupRestoreObject);
		((IBackupRestore)Solutions).AddBackupObjects(sPBackupRestoreObject);
		AddSPPersistedChildren(sPBackupRestoreObject);
		IBackupRestore backupRestore = new SPBackupRestoreSharedServices(this);
		backupRestore.AddBackupObjects(sPBackupRestoreObject);
	}

	protected void AddSPPersistedChildren(SPBackupRestoreObject self)
	{
		SPPersistedObject sPPersistedObject = self.IBackupRestore as SPPersistedObject;
		if (sPPersistedObject == null)
		{
			return;
		}
		SPBackupRestoreObject.SPPersistedObjectCollection sPPersistedObjectCollection = new SPBackupRestoreObject.SPPersistedObjectCollection(sPPersistedObject);
		foreach (SPPersistedObject item in sPPersistedObjectCollection)
		{
			IBackupRestore backupRestore = item as IBackupRestore;
			if (!(item.Id != item.ParentId) || backupRestore == null)
			{
				continue;
			}
			try
			{
				if (!ShouldIgnoreBackupRestoreNode(backupRestore))
				{
					backupRestore.AddBackupObjects(self);
				}
			}
			catch (Exception ex)
			{
				string output = ex.Message + Environment.NewLine + ex.StackTrace;
				ULS.SendTraceTag(1701918818u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, output);
			}
		}
	}

	private static bool ShouldIgnoreBackupRestoreNode(IBackupRestore persistedObject)
	{
		if (!(persistedObject is SPIisWebService))
		{
			return persistedObject is SPIisWebServiceProxy;
		}
		return true;
	}
}
