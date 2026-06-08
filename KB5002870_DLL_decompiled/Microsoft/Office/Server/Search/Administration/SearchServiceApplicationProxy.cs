using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.AppModel;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Ims.Echoing;
using Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.SubstrateSearch;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Sharepoint.SPSearch.Admin;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("E3F1B4E7-2333-4d18-A342-C9DDA8D59B9E")]
[IisWebServiceApplicationProxyBackupBehavior]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchServiceApplicationProxy : SPIisWebServiceApplicationProxy, ISearchServiceApplication, ISearchQueryServiceApplication, ISearchSiteAdministrationServiceApplication, IQuerypipelineManager, IDiscoveryServiceApplication, IAnalyticsServiceApplication, IQueryRuleOperations, ISearchHealthMonitoringServiceApplication, IRankingTunerServiceApplication, ISchemaOperations, ISearchAdminServiceApplication, ISearchQueryConfigurationPortabilityHandler, IQueryClientTypeOperations, IPromotedResultsOperations, ISearchSubscriptionSettingsOperations, ISearchTaxonomyOperations
{
	internal enum FederatedDirectoryErrorType
	{
		Unknown,
		Throttling
	}

	private delegate T WebServiceBackedOperation<T>(ISearchServiceApplication searchServiceAppChannel);

	private delegate T ImsServiceBackedOperation<T>(IImsService searchServiceAppChannel);

	private enum SsaOperationFlags
	{
		None,
		QueryExecute,
		ImsOperation
	}

	internal const int WcfTimeoutDefault = 120000;

	private const int TimeoutRankTuner = 1800000;

	private const int ChannelFactoryRetriesBeforeLogging = 10;

	internal const string ForceLocalEvaluationKillswitchLabel = "ForceLocalEvaluationKillswitch";

	private const int GroupObjectMigrationMaxDelayForRefeed = -1;

	internal const string TreatmentRankingModelId = "bbbbbbbb-dddd-0000-0000-000000000000";

	internal const string TreatmentSimpleTlcRankingModelId = "600041A0-1BD4-4366-ACBE-AA8910B2B61E";

	internal const string TreatmentPersonalTlcRankingModelId = "A9C29BE4-53CC-437A-B2BD-073B465F8D96";

	internal const string EnableDynamicGroupsPropertyName = "EnableDynamicGroups";

	internal const string PortalUrlPropertyName = "PortalUrl";

	internal const string Filter2RefinerPropertyName = "Filter2Refiner";

	internal const string UnifiedGroupIdsPropertyName = "UnifiedGroupIds";

	internal const string FederatedDirectoryErrorPropertyName = "FederatedDirectoryError";

	internal const string RealmPropertyName = "Realm";

	internal const string PartitionKeyPropertyName = "PartitionKey";

	internal const string RequestSortBlobPropertyName = "RequestSortBlob";

	internal const string RequestCollapseValuesPropertyName = "RequestCollapseValues";

	internal const string UrlMapCachingPropertyName = "UrlMapCaching";

	private const string ServerRedirectedUrlPropertyName = "ServerRedirectedURL";

	private const string ServerRedirectedEmbedUrlPropertyName = "ServerRedirectedEmbedURL";

	private const string ServerRedirectedPreviewUrlPropertyName = "ServerRedirectedPreviewURL";

	internal const string SpWebUrlPropertyName = "SPWebUrl";

	internal const string WebIdPropertyName = "WebId";

	internal const string SpSiteUrlPropertyName = "SPSiteUrl";

	internal const string SiteIdPropertyName = "SiteId";

	internal const string ListIdPropertyName = "ListId";

	internal const string UniqueIdPropertyName = "UniqueId";

	private const string PathPropertyName = "Path";

	internal const string FileTypePropertyName = "FileType";

	private const string IsExternalContentPropertyName = "IsExternalContent";

	private const string PdfFileTypeName = "pdf";

	private const string RequestMetaOriginHostNamePropertyName = "RequestMetaOriginHostName";

	internal const string UrlMapSiteCollectionPropertyName = "UrlMapSiteCollection";

	private const string RequestMetaUserAgentPropertyName = "RequestMetaUserAgent";

	private const string RequestMetaAppPrincipalIdPropertyName = "RequestMetaAppPrincipalId";

	private const string RequestMetaWorkflowInstancesPropertyName = "RequestMetaWorkflowInstances";

	internal const string CrossGeoQueryPropertyName = "CrossGeoQuery";

	internal const string ClientFunctionPropertyName = "ClientFunction";

	internal const string ClientFunctionDetailsPropertyName = "ClientFunctionDetails";

	private const string CacheWarmupPropertyName = "CacheWarmup";

	private const string EnableLegacySPOGraphPropertyName = "EnableLegacySPOGraph";

	internal const string SharePointClaimSetPropertyName = "SharePointClaimSet";

	internal const string SearchAllTenantContentKillSwitch = "D750A63D-A514-4BC6-A6E9-F1B2A828C839";

	private const string GraphEnabledSetting = "GraphEnabled";

	private const string TenantLicensesKey = "TenantLicenses";

	private const string _SearchServiceApplicationCacheKeyPrefix = "SrchSvcAppInfo_";

	private const int InitialRetryDelay = 100;

	private const int MaxRetryDelay = 60000;

	private ChameleonFacade httpSSAProxy;

	internal static readonly Guid ForceLocalEvaluationKillswitch;

	internal static readonly Guid AnalyticsM2nSsaProxyKillSwitch;

	internal static readonly Guid AnalyticsM2nSsaProxyGGAIDBKillSwitch;

	private ChannelFactory<ISearchServiceApplication> _ChannelFactory;

	private object _ChannelFactoryLock = new object();

	private string _EndpointConfigurationName;

	private int _ChannelFactoryRetries;

	private IDictionary<string, DateTime> _LastSuccessfulInvocation = new Dictionary<string, DateTime>();

	private object _LastSuccessfulInvocationLock = new object();

	private static readonly string SPHomeName;

	private static readonly string SPHomeODSPDocLibsWebName;

	private static readonly string SPHomeOfficeDiscoveryName;

	private static readonly string SPHomeSPHomeWebName;

	private static readonly string SPHomeSharePointIOSName;

	private static readonly string SPHomeSiteSearchName;

	private static readonly string SPHomeWebName;

	private static readonly string MonitoringName;

	private static readonly string SPHomeSharePointAndroidName;

	private static readonly string SharePointAndroidName;

	private static readonly string SharePointUWPName;

	private static readonly string SharePointiOSName;

	private static readonly string OneDriveiOSAppName;

	private static readonly string OneDriveAndroidAppName;

	private static readonly HashSet<string> _ClientTypeWhiteList;

	private ISearchObjectAccessChecker accessChecker = new SearchObjectAccessChecker();

	private static readonly ClaimsEncoder encoder;

	internal static readonly Guid HttpSSAEndpointKillSwitch;

	internal static readonly Guid SSAProxyCallLoggingKillSwitch;

	internal static readonly Guid SearchForExternalUsersKillSwitch;

	internal static readonly Guid DisableSearchFarmProbeKillSwitch;

	internal static readonly Guid EnterpriseSearchCenterWithPrivateGroupsKillSwitch;

	internal static readonly Guid UseSPSearchGetCrawledUrlsKillSwitch;

	internal static readonly Guid HttpImsClientSsaProxyKillSwitch;

	internal static readonly Guid SearchClaimSetCompareModeKillSwitch;

	internal static readonly Guid UpdateRankingModelIdFor3SQueryKillSwitch;

	internal static readonly Guid UseSPSearchCrawlLogPermissionsKillSwitch;

	internal static readonly Guid TWSDenyAnalyticsItemDataToGuestKillSwitch;

	internal static readonly Guid TWSDenyUserPreferencesToGuestKillSwitch;

	internal static readonly Guid SearchServiceProxyMonitorKillSwitch;

	internal static readonly Guid SearchServiceProxySearchAuditingKillSwitch;

	[Persisted]
	private SPServiceLoadBalancer _LoadBalancer;

	[Persisted]
	private bool _VerboseQueryMonitoring;

	[Persisted]
	private bool mergeWithDefaultPartition;

	[Persisted]
	private int probeTimeout;

	[Persisted]
	private int probeInterval;

	[Persisted]
	private string probeQuery;

	[Persisted]
	private int dynamicGroupsLimit;

	[Persisted]
	private string httpSearchAdminEndpointUri;

	[Persisted]
	private SPEncryptedString aesEncryptionKey;

	[Persisted]
	private bool useQsss;

	[Persisted]
	private int timeoutMaximum;

	[Persisted]
	private int timeoutDefault;

	[Persisted]
	private int timeoutMinimum;

	[Persisted]
	private int documentThresholdForGoidMigration;

	[Persisted]
	private string httpSearchQueryEndpointUri;

	[Persisted]
	private string httpAfdEndpointUri;

	[Persisted]
	private bool disableAlternateAccessCache;

	private QueryParameterCache _QueryParameterCache;

	private SearchServiceApplication._ImsQueryInternalType imsServiceDirect;

	private IImsService httpImsClient;

	private QueryPerformanceCounterManager m_queryPerformanceCounterManager;

	private static readonly TimeSpan TenantPrivacySettingEntryDuration;

	private static readonly TimeSpan TenantPrivacySettingCacheDuration;

	private static readonly string[] BlockedServicePlan;

	private static readonly string[] ApprovedServicePlan;

	private static readonly TenantPrivacySettingCache TenantPrivacySettingCache;

	private SPAsyncCache<string, SearchAsynchronousCacheRecord> _AsyncCache;

	private string _SearchServiceApplicationInfoCacheKey;

	private object _CacheCreatorLock;

	private static readonly ConcurrentDictionary<Tuple<Guid, bool>, ConstellationLoadBalancer> loadBalancers;

	private static QueryEchoingManager scsEchoingManagerInstance;

	private static readonly object scsEchoingManagerInitializeMutex;

	private static readonly Guid KillSwitchHybridOnboarding;

	private static readonly Guid KillSwitchHybridPurge;

	private static readonly Guid KillSwitchHybridRefeed;

	private static readonly Guid KillSwitchRefeedAllHybridContentForTenant;

	private static readonly Guid KillSwitchRefeedAllHybridContentForContentDb;

	public string HttpSearchQueryEndpointUri
	{
		get
		{
			return httpSearchQueryEndpointUri;
		}
		set
		{
			httpSearchQueryEndpointUri = value;
		}
	}

	public string HttpAfdEndpointUri
	{
		get
		{
			return httpAfdEndpointUri;
		}
		set
		{
			httpAfdEndpointUri = value;
		}
	}

	public bool DisableAlternateAccessCache
	{
		get
		{
			return disableAlternateAccessCache;
		}
		set
		{
			disableAlternateAccessCache = value;
		}
	}

	internal Uri DirectEndpointUri { get; set; }

	internal Uri DirectImsEndpointUri { get; set; }

	internal bool VerboseQueryMonitoring
	{
		get
		{
			return _VerboseQueryMonitoring;
		}
		set
		{
			_VerboseQueryMonitoring = value;
		}
	}

	internal QueryParameterCache QueryParameterCache
	{
		get
		{
			if (_QueryParameterCache == null)
			{
				_QueryParameterCache = new QueryParameterCache(this);
			}
			return _QueryParameterCache;
		}
	}

	public bool MergeWithDefaultPartition
	{
		get
		{
			return mergeWithDefaultPartition;
		}
		set
		{
			mergeWithDefaultPartition = value;
		}
	}

	public int ProbeTimeout
	{
		get
		{
			if (probeTimeout == 0)
			{
				probeTimeout = 500;
			}
			return probeTimeout;
		}
		set
		{
			probeTimeout = value;
		}
	}

	public string HttpSearchAdminEndpointUri
	{
		get
		{
			return httpSearchAdminEndpointUri;
		}
		set
		{
			httpSearchAdminEndpointUri = value;
		}
	}

	public int ProbeInterval
	{
		get
		{
			if (probeInterval == 0)
			{
				probeInterval = 15000;
			}
			return probeInterval;
		}
		set
		{
			probeInterval = value;
		}
	}

	public string ProbeQuery
	{
		get
		{
			return probeQuery;
		}
		set
		{
			probeQuery = value;
		}
	}

	public int DynamicGroupsLimit
	{
		get
		{
			if (dynamicGroupsLimit == 0)
			{
				dynamicGroupsLimit = 1000;
			}
			return dynamicGroupsLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("DynamicGroupsLimit cannot be a negative value");
			}
			dynamicGroupsLimit = value;
		}
	}

	public int TimeoutMaximum
	{
		get
		{
			if (timeoutMaximum == 0)
			{
				timeoutMaximum = 7200000;
			}
			return timeoutMaximum;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("TimeoutMaximum cannot be a negative value");
			}
			timeoutMaximum = value;
		}
	}

	public int TimeoutDefault
	{
		get
		{
			if (timeoutDefault == 0)
			{
				timeoutDefault = 120000;
			}
			return timeoutDefault;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("TimeoutDefault cannot be a negative value");
			}
			timeoutDefault = value;
		}
	}

	public int TimeoutMinimum
	{
		get
		{
			if (timeoutMinimum == 0)
			{
				timeoutMinimum = 1000;
			}
			return timeoutMinimum;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("TimeoutMinimum cannot be a negative value");
			}
			timeoutMinimum = value;
		}
	}

	public LocationConfigurationCollection LocationConfigurations => LocationCacheManager.GetLocationCache(this, forceRefresh: false).LocationConfigurations;

	public bool UseQsss
	{
		get
		{
			return useQsss;
		}
		set
		{
			useQsss = value;
		}
	}

	public int DocumentThresholdForGoidMigration
	{
		get
		{
			if (documentThresholdForGoidMigration == 0)
			{
				documentThresholdForGoidMigration = 1000;
			}
			return documentThresholdForGoidMigration;
		}
		set
		{
			documentThresholdForGoidMigration = value;
		}
	}

	private static bool DoWeHaveSpContextWeb
	{
		get
		{
			if (SPContext.Current != null)
			{
				return SPContext.Current.Web != null;
			}
			return false;
		}
	}

	internal QueryPerformanceCounterManager QueryPerformanceCounterManager
	{
		get
		{
			if (m_queryPerformanceCounterManager == null)
			{
				m_queryPerformanceCounterManager = new QueryPerformanceCounterManager(((SPPersistedObject)this).Name);
			}
			return m_queryPerformanceCounterManager;
		}
	}

	private object CacheCreatorLock
	{
		get
		{
			if (_CacheCreatorLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _CacheCreatorLock, value, null);
			}
			return _CacheCreatorLock;
		}
	}

	private ChameleonFacade HttpSSAProxy
	{
		get
		{
			if (string.IsNullOrWhiteSpace(HttpSearchAdminEndpointUri))
			{
				return null;
			}
			if (httpSSAProxy == null)
			{
				httpSSAProxy = new ChameleonFacade(new Uri(HttpSearchAdminEndpointUri));
			}
			return httpSSAProxy;
		}
	}

	internal byte[] AESEncryptionKey
	{
		get
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				SecureString secureStringValue = aesEncryptionKey.SecureStringValue;
				string text = SearchAdminUtils.SecureStringToString(secureStringValue);
				return SearchAdminUtils.StringToBytes(text);
			}
		}
	}

	public override string TypeName => StringResourceManager.GetString(LocStringId.BackupRestore_SearchServiceApplicationProxy_Type_Text);

	public FASTAdminProxy FASTAdminProxy
	{
		get
		{
			if (!IsFASTAdminEnabled)
			{
				return null;
			}
			return FASTAdminProxy.GetInstance(this);
		}
	}

	internal bool IsFASTAdminEnabled => !string.IsNullOrEmpty((string)FASTUserContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceLocation));

	internal UserContextManagement FASTUserContextManagement => UserContextManagement.GetInstance(this);

	private DirectoryAccess GetDirectoryAccess()
	{
		DirectoryAccessLocal directoryAccessLocal = new DirectoryAccessLocal(DynamicGroupsLimit);
		directoryAccessLocal.Open(null);
		return directoryAccessLocal;
	}

	private static bool GetCachedGraphSetting(SPSiteSubscription sPSiteSubscription, out bool dbSettingExists, out bool tenantIsLicensed, VariantConfigurationSnapshot snapshot)
	{
		if (TenantPrivacySettingCache.TryGetSetting(SPSiteSubscriptionIdentifier.op_Implicit(sPSiteSubscription.Id), out var cachedValue, out dbSettingExists, out tenantIsLicensed))
		{
			return cachedValue;
		}
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(sPSiteSubscription);
		if (LicenseGuardIsFlighted(snapshot))
		{
			string licenses = default(string);
			if (settings.TryGetAdminProperty("TenantLicenses", ref licenses))
			{
				tenantIsLicensed = CheckLicenses(licenses, sPSiteSubscription);
			}
			else
			{
				tenantIsLicensed = true;
			}
		}
		else
		{
			tenantIsLicensed = true;
		}
		if (settings.TryGetProperty("GraphEnabled", ref cachedValue))
		{
			TenantPrivacySettingCache.SetSetting(SPSiteSubscriptionIdentifier.op_Implicit(sPSiteSubscription.Id), cachedValue, dbState: true, tenantIsLicensed);
			dbSettingExists = true;
			return cachedValue;
		}
		TenantPrivacySettingCache.SetSetting(SPSiteSubscriptionIdentifier.op_Implicit(sPSiteSubscription.Id), value: true, dbState: false, tenantIsLicensed);
		dbSettingExists = false;
		return true;
	}

	private static bool CheckLicenses(string licenses, SPSiteSubscription sPSiteSubscription)
	{
		List<string> source = (from l in licenses.Split(',')
			select l.Trim()).ToList();
		bool flag = source.Any((string license) => BlockedServicePlan.Contains(license));
		if (flag)
		{
			flag = !source.Any((string license) => ApprovedServicePlan.Contains(license));
		}
		if (flag)
		{
			ULS.SendTraceTag(7435997u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, string.Format("SearchServiceApplicationProxy::CheckLicenses - Tenant is NOT licensed for Graph queries. TenantId: {1} Licenses listed: {0}", licenses, sPSiteSubscription.Id));
			return false;
		}
		ULS.SendTraceTag(7435998u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, string.Format("SearchServiceApplicationProxy::CheckLicenses - Tenant is licensed for Graph queries. TenantId: {1} Licenses listed: {0}", licenses, sPSiteSubscription.Id));
		return true;
	}

	private void EnsureCacheInitialized()
	{
		if (_AsyncCache != null)
		{
			return;
		}
		lock (CacheCreatorLock)
		{
			if (_AsyncCache == null)
			{
				_AsyncCache = new SPAsyncCache<string, SearchAsynchronousCacheRecord>("Search Proxy Cache", RefreshAsyncCache);
				_AsyncCache.CacheDuration = new TimeSpan(0, 10, 0);
				_SearchServiceApplicationInfoCacheKey = "SrchSvcAppInfo_" + ((SPPersistedObject)this).Id.ToString();
				_AsyncCache.GetValue(_SearchServiceApplicationInfoCacheKey, asynchronous: false);
			}
		}
	}

	private SearchAsynchronousCacheRecord RefreshAsyncCache(string key)
	{
		if (_SearchServiceApplicationInfoCacheKey.Equals(key, StringComparison.Ordinal))
		{
			SearchServiceApplicationInfo searchServiceApplicationInfo = GetSearchServiceApplicationInfo();
			SearchAsynchronousCacheRecord searchAsynchronousCacheRecord = new SearchAsynchronousCacheRecord();
			searchAsynchronousCacheRecord.Value = searchServiceApplicationInfo;
			return searchAsynchronousCacheRecord;
		}
		return null;
	}

	internal SearchServiceApplicationInfo GetCachedSearchServiceApplicationInfo()
	{
		EnsureCacheInitialized();
		SearchAsynchronousCacheRecord searchAsynchronousCacheRecord = _AsyncCache[_SearchServiceApplicationInfoCacheKey];
		if (searchAsynchronousCacheRecord == null)
		{
			return null;
		}
		return searchAsynchronousCacheRecord.Value as SearchServiceApplicationInfo;
	}

	static SearchServiceApplicationProxy()
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		ForceLocalEvaluationKillswitch = new Guid("28E3AC85-2D24-4818-BC37-351E60E9E9BC");
		AnalyticsM2nSsaProxyKillSwitch = new Guid("807C2E44-9EFE-4D6E-A061-98264BFCB116");
		AnalyticsM2nSsaProxyGGAIDBKillSwitch = new Guid("25469140-885A-4B1D-9161-1ABC547A30A3");
		SPHomeName = "SPHome";
		SPHomeODSPDocLibsWebName = "SPHomeODSPDocLibsWeb";
		SPHomeOfficeDiscoveryName = "SPHomeOfficeDiscovery";
		SPHomeSPHomeWebName = "SPHomeSPHomeWeb";
		SPHomeSharePointIOSName = "SPHomeSharePointIOS";
		SPHomeSiteSearchName = "SPHomeSiteSearch";
		SPHomeWebName = "SPHomeWeb";
		MonitoringName = "Monitoring";
		SPHomeSharePointAndroidName = "SPHomeSharePointAndroid";
		SharePointAndroidName = "SharePointAndroid";
		SharePointUWPName = "SharePointUWP";
		SharePointiOSName = "SharePointiOS";
		OneDriveiOSAppName = "OneDriveiOSApp";
		OneDriveAndroidAppName = "OneDriveAndroidApp";
		_ClientTypeWhiteList = new HashSet<string>
		{
			SPHomeName, SPHomeODSPDocLibsWebName, SPHomeOfficeDiscoveryName, SPHomeSPHomeWebName, SPHomeSharePointIOSName, SPHomeSiteSearchName, SPHomeWebName, MonitoringName, SPHomeSharePointAndroidName, SharePointAndroidName,
			SharePointUWPName, SharePointiOSName, OneDriveiOSAppName, OneDriveAndroidAppName
		};
		encoder = new ClaimsEncoder();
		HttpSSAEndpointKillSwitch = new Guid("4dc08e9c-ddb3-4605-af2d-a93d4af68192");
		SSAProxyCallLoggingKillSwitch = new Guid("dd80befb-b52d-4f6f-bdaf-1846545c4689");
		SearchForExternalUsersKillSwitch = new Guid("A4DCE0C6-4C23-4356-8E0D-9B02481F1790");
		DisableSearchFarmProbeKillSwitch = new Guid("98F8C6E6-E4CF-4228-90DE-2487799718EA");
		EnterpriseSearchCenterWithPrivateGroupsKillSwitch = new Guid("ec8a6865-4c80-441c-9a13-78f9b1d716c9");
		UseSPSearchGetCrawledUrlsKillSwitch = new Guid("23931831-ca0a-435e-8470-4baa9ecbc7cc");
		HttpImsClientSsaProxyKillSwitch = new Guid("e11c9b51-26e5-4559-90b6-431e749adbed");
		SearchClaimSetCompareModeKillSwitch = new Guid("A5070E72-DF84-466B-8ACC-351FE95DBD14");
		UpdateRankingModelIdFor3SQueryKillSwitch = new Guid("E4FD7A8B-CA34-4074-A623-A3CBB993749D");
		UseSPSearchCrawlLogPermissionsKillSwitch = new Guid("8d3daa95-77e7-47c2-9180-b89a9c2a71d9");
		TWSDenyAnalyticsItemDataToGuestKillSwitch = new Guid("3B21FB55-94CD-4222-8F23-31FE6BC51CC9");
		TWSDenyUserPreferencesToGuestKillSwitch = new Guid("80696657-99C3-4079-9CCC-FBF592753A2A");
		SearchServiceProxyMonitorKillSwitch = new Guid("F55804A0-E963-489E-BA62-7A30E7879836");
		SearchServiceProxySearchAuditingKillSwitch = new Guid("7fd4aff6-90e4-4f94-875f-8660884f2368");
		TenantPrivacySettingEntryDuration = new TimeSpan(0, 0, 30, 0);
		TenantPrivacySettingCacheDuration = new TimeSpan(7, 0, 0, 0);
		BlockedServicePlan = new string[1] { "SPO_Professional" };
		ApprovedServicePlan = new string[2] { "SPO_Enterprise", "SPO_Standard" };
		TenantPrivacySettingCache = new TenantPrivacySettingCache(TenantPrivacySettingEntryDuration, TenantPrivacySettingCacheDuration);
		loadBalancers = new ConcurrentDictionary<Tuple<Guid, bool>, ConstellationLoadBalancer>();
		scsEchoingManagerInitializeMutex = new object();
		KillSwitchHybridOnboarding = new Guid("4FFD5B91-48DA-4AE9-91D4-5A017EE7B52B");
		KillSwitchHybridPurge = new Guid("BAF145CB-BEAC-404B-A116-E33F4CF77DDD");
		KillSwitchHybridRefeed = new Guid("5aec6d0e-b08c-4391-a8d3-d1416cb33661");
		KillSwitchRefeedAllHybridContentForTenant = new Guid("57d49a73-f57e-49c6-a6e3-fb0130e94388");
		KillSwitchRefeedAllHybridContentForContentDb = new Guid("57d49a73-f57e-49c6-a6e3-fb0130e94388");
		ULS.SendTraceTag(33568096u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Initializing Sharepoint Flighting in SearchServiceApplicationProxy static constructor");
		Flighting.InitializeSharePointFlighting();
	}

	public SearchServiceApplicationProxy()
	{
	}

	public SearchServiceApplicationProxy(string name, SearchQueryAndSiteSettingsServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: this(name, serviceProxy, serviceApplicationAddress, SPPartitionOptions.UnPartitioned)
	{
	}

	internal SearchServiceApplicationProxy(string name, SearchQueryAndSiteSettingsServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		_LoadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, partitionOptions);
	}

	private SearchServiceApplication._ImsQueryInternalType CreateImsQueryInternal()
	{
		if (UseQsss)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CreateImsInternal returning null to force usage of Qsss.");
			}
			return null;
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = imsServiceDirect;
		if (imsQueryInternalType == null)
		{
			imsQueryInternalType = (imsServiceDirect = InitializeImsQueryInternalInstance());
		}
		return imsQueryInternalType;
	}

	private IImsService CreateHttpImsClient(bool ignoreFlighting)
	{
		if (SPKillSwitch.IsActivated(HttpImsClientSsaProxyKillSwitch, "22/06/2017", "HttpImsClientSsaProxyKillSwitch"))
		{
			return null;
		}
		bool flag = ignoreFlighting || CheckHttpQueryClientEnabled();
		if (string.IsNullOrWhiteSpace(HttpSearchQueryEndpointUri) || !flag)
		{
			return null;
		}
		if (httpImsClient == null)
		{
			httpImsClient = new HttpImsClient(HttpSearchQueryEndpointUri);
		}
		return httpImsClient;
	}

	private SearchServiceApplication._ImsQueryInternalType InitializeImsQueryInternalInstance()
	{
		SearchServiceApplicationInfo searchServiceApplicationInfo = GetSearchServiceApplicationInfo();
		return new SearchServiceApplication._ImsQueryInternalType(this, new ImsClientSettings
		{
			Id = searchServiceApplicationInfo.SearchServiceApplicationId,
			ApplicationName = ((SPPersistedObject)this).Name,
			DefaultQueryTimeout = TimeoutDefault,
			ProbeInterval = ProbeInterval,
			ProbeTimeout = ProbeTimeout,
			UseStaticLoadBalancer = false,
			QueryPerformanceCounterManager = QueryPerformanceCounterManager,
			CreateChannelFactory = CreateChannelFactory<IImsService>,
			QueryMode = ImsClientSettings.Mode.Regular
		});
	}

	public override void Provision()
	{
		_LoadBalancer.Provision();
		ULS.SendTraceTag(1684748409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning TraceDiagnosticsProvider.");
		TraceDiagnosticsProvider.ProvisionJob(SearchService.Service);
		GenerateAESEncryptionKey();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		AnalyticsAdministration.InstallUsageDefinitions();
		QueryClassificationDictionaryPushJobDefinition.EnsureJob(this);
	}

	public override void Unprovision(bool deleteData)
	{
		QueryClassificationDictionaryPushJobDefinition job = QueryClassificationDictionaryPushJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			((SPPersistedObject)job).Delete();
		}
		_LoadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
	}

	private ISearchServiceApplication GetChannel(Uri address, bool asService)
	{
		EndpointAddress endpointAddress = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
		{
			lock (_ChannelFactoryLock)
			{
				_ChannelFactoryRetries++;
				if (_ChannelFactoryRetries > 10)
				{
					ULS.SendTraceTag(3220357u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::GetChannel-- {0} consecutive unsuccessful attempts to (re)create channel factory", _ChannelFactoryRetries);
					_ChannelFactoryRetries = 0;
				}
				if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
				{
					_ChannelFactory = CreateChannelFactory<ISearchServiceApplication>(endpointConfigurationName);
					_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		DateTime utcNow = DateTime.UtcNow;
		ISearchServiceApplication result;
		try
		{
			result = ((!asService) ? SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<ISearchServiceApplication>(_ChannelFactory, endpointAddress) : SPChannelFactoryOperations.CreateChannelAsProcess<ISearchServiceApplication>(_ChannelFactory, endpointAddress));
			_ChannelFactoryRetries = 0;
		}
		catch (Exception)
		{
			lock (_ChannelFactoryLock)
			{
				_ChannelFactory = null;
			}
			throw;
		}
		DateTime utcNow2 = DateTime.UtcNow;
		double totalMilliseconds = (utcNow2 - utcNow).TotalMilliseconds;
		ULS.SendTraceTag(1684748410u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::GetChannel--Channel Creation time: {0}", totalMilliseconds.ToString());
		return result;
	}

	private bool IsProbeExpired(string endpoint)
	{
		DateTime value;
		lock (_LastSuccessfulInvocationLock)
		{
			if (!_LastSuccessfulInvocation.TryGetValue(endpoint, out value))
			{
				return true;
			}
		}
		return (DateTime.UtcNow - value).TotalMilliseconds > (double)ProbeInterval;
	}

	private void RecordSuccessfulInvocation(string endpoint)
	{
		DateTime utcNow = DateTime.UtcNow;
		lock (_LastSuccessfulInvocationLock)
		{
			_LastSuccessfulInvocation[endpoint] = utcNow;
		}
	}

	private void ProbeBeforeNextInvocation(string endpoint)
	{
		lock (_LastSuccessfulInvocationLock)
		{
			_LastSuccessfulInvocation.Remove(endpoint);
		}
	}

	private bool IsTimeoutAcceptable(TimeSpan timeout)
	{
		if (timeout.TotalMilliseconds >= Convert.ToDouble(TimeoutMinimum))
		{
			return true;
		}
		return false;
	}

	private TimeSpan GetDefaultTimeout()
	{
		return new TimeSpan(0, 0, 0, 0, TimeoutDefault);
	}

	private TimeSpan GetAcceptableTimeout(TimeSpan timeout)
	{
		if (IsTimeoutAcceptable(timeout))
		{
			return timeout;
		}
		if (timeout.TotalMilliseconds == Convert.ToDouble(0))
		{
			return new TimeSpan(0, 0, 0, 0, TimeoutMaximum);
		}
		return GetDefaultTimeout();
	}

	private string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeNetTcp)
		{
			return string.Empty;
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		return "http";
	}

	internal System.Configuration.Configuration OpenClientConfigurationInternal(string path)
	{
		return ((SPServiceApplicationProxy)this).OpenClientConfiguration(path);
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		DateTime utcNow = DateTime.UtcNow;
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SearchService");
		System.Configuration.Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
		DateTime utcNow2 = DateTime.UtcNow;
		double totalMilliseconds = (utcNow2 - utcNow).TotalMilliseconds;
		ULS.SendTraceTag(1684748592u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::CreateChannelFactory--Factory creation Time: {0}", totalMilliseconds.ToString());
		return configurationChannelFactory;
	}

	private List<Guid> GetUnifiedGroups(IIdentity identity, string clientDetails)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		List<Guid> list;
		using (DirectoryAccess directoryAccess = GetDirectoryAccess())
		{
			list = new List<Guid>(directoryAccess.LookupMembership(identity.Name));
			ULS.SendTraceTag(5595728u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy: Get groups for user <name>{0}</name> : {1} groups in {2} ms, {3}", identity.Name ?? "(null)", list.Count, stopwatch.ElapsedMilliseconds, clientDetails);
		}
		stopwatch.Stop();
		return list;
	}

	private void UpdateRankingModelIdIfOnTreatmentFlight(QueryProperties properties, SPContext context)
	{
		if (string.IsNullOrEmpty(properties.RankingModelId) || string.Equals(properties.RankingModelId, "8F6FD0BC-06F9-43cf-BBAB-08C377E083F4", StringComparison.OrdinalIgnoreCase))
		{
			if (CheckFlightEnabled(ExpFeatureId.UseTreatmentRankingModel, context))
			{
				properties.RankingModelId = "bbbbbbbb-dddd-0000-0000-000000000000";
			}
			else if (CheckFlightEnabled(ExpFeatureId.TWSUseTlcRankingModelSimple, context))
			{
				properties.RankingModelId = "600041A0-1BD4-4366-ACBE-AA8910B2B61E";
			}
			else if (CheckFlightEnabled(ExpFeatureId.TWSUseTlcRankingModelPersonal, context))
			{
				properties.RankingModelId = "A9C29BE4-53CC-437A-B2BD-073B465F8D96";
			}
		}
	}

	private void UpdateQueryProperties(QueryProperties properties, VariantConfigurationSnapshot snapshot, out ConstellationLoadBalancer constellationLoadBalancer)
	{
		UpdateQueryProperties(SsaOperationFlags.None, properties, snapshot, null, out constellationLoadBalancer);
	}

	private void UpdateQueryProperties(SsaOperationFlags operationFlags, QueryProperties properties, VariantConfigurationSnapshot snapshot, out ConstellationLoadBalancer constellationLoadBalancer)
	{
		UpdateQueryProperties(operationFlags, properties, snapshot, null, out constellationLoadBalancer);
	}

	private void UpdateQueryProperties(SsaOperationFlags operationFlags, QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context, out ConstellationLoadBalancer constellationLoadBalancer)
	{
		//IL_060b: Expected O, but got Unknown
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = SearchAdminUtils.IsSpo();
		bool flag3 = false;
		bool flag4 = false;
		if (flag2)
		{
			if (!SPKillSwitch.IsActivated(EnterpriseSearchCenterWithPrivateGroupsKillSwitch, "18/05/2017", "EnterpriseSearchCenterWithPrivateGroupsKillSwitch") && context != null && context.Web != null && ("SRCHCEN".Equals(context.Web.WebTemplate, StringComparison.OrdinalIgnoreCase) || "STS".Equals(context.Web.WebTemplate, StringComparison.OrdinalIgnoreCase)))
			{
				properties["EnableDynamicGroups"] = true;
			}
			if (properties.TryGetValue("EnableDynamicGroups", out var value))
			{
				if (value is bool)
				{
					flag = (bool)value;
				}
				else if (value is string)
				{
					flag = "true".Equals((string)value, StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		bool flag5 = false;
		if (properties.TryGetValue("RequestSortBlob", out var value2))
		{
			if (value2 is bool)
			{
				flag5 = (bool)value2;
			}
			else if (value2 is string)
			{
				flag5 = "true".Equals((string)value2, StringComparison.OrdinalIgnoreCase);
			}
		}
		bool flag6 = false;
		if (properties.TryGetValue("RequestCollapseValues", out var value3))
		{
			if (value3 is bool)
			{
				flag6 = (bool)value3;
			}
			else if (value3 is string)
			{
				flag6 = "true".Equals((string)value3, StringComparison.OrdinalIgnoreCase);
			}
		}
		bool flag7 = flag2 && flag;
		bool flag8 = flag2;
		bool flag9;
		if (context != null)
		{
			flag9 = VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.Filter2Refiner);
			flag3 = VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.ScsQueryRouting);
			flag4 = VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.SiteCollectionIdFiltering);
			if (SPKillSwitch.IsActivated(UpdateRankingModelIdFor3SQueryKillSwitch, "07/13/2017", "UpdateRankingModelIdFor3SQueryKillSwitch"))
			{
				UpdateRankingModelIdIfOnTreatmentFlight(properties, context);
			}
		}
		else
		{
			flag9 = snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.Filter2Refiner, new KeyValuePair<string, string>[0]).Enabled;
			flag3 = snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ScsQueryRouting, new KeyValuePair<string, string>[0]).Enabled;
			flag4 = snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.SiteCollectionIdFiltering, new KeyValuePair<string, string>[0]).Enabled;
		}
		properties["EnableDynamicGroups"] = flag7;
		properties["Filter2Refiner"] = flag9;
		properties["RequestSortBlob"] = flag5;
		properties["RequestCollapseValues"] = flag6;
		properties.CorrelationId = ULS.CorrelationGet();
		properties["UnifiedGroupIds"] = null;
		properties["PortalUrl"] = null;
		properties["Realm"] = null;
		bool flag10 = false;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSUlsLogsForEnableDynamicGroups))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SearchServiceApplicationProxy:UpdateQueryProperties for EnableDynamicGroups:");
			if (context != null && context.Web != null && context.Web.WebTemplate != null)
			{
				stringBuilder.Append(" WebTemplate: " + context.Web.WebTemplate);
			}
			else
			{
				stringBuilder.Append(" Context:null");
			}
			if (properties != null && properties.ClientType != null)
			{
				stringBuilder.Append(" ClientType: " + properties.ClientType);
			}
			else
			{
				stringBuilder.Append(" Properties:null");
			}
			stringBuilder.Append(" forceEnableDynamicGroups:" + flag);
			stringBuilder.Append(" EnableDynamicGroups:" + properties["EnableDynamicGroups"]);
			ULS.SendTraceTag(23651340u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, stringBuilder.ToString());
		}
		try
		{
			if ((operationFlags & SsaOperationFlags.QueryExecute) != SsaOperationFlags.None && SearchAdminUtils.IsSpo() && !SPKillSwitch.IsActivated(new Guid("D750A63D-A514-4BC6-A6E9-F1B2A828C839"), "6/22/2016", "SearchAllTenantContentKillSwitch"))
			{
				flag10 = CheckAppContentReadAccess((SPContext.Current == null) ? null : SPContext.Current.Web, throwIfUnauthorized: true);
				if (flag10)
				{
					properties["SearchAllTenantContent"] = true;
				}
			}
		}
		finally
		{
			if (!flag10 && properties.ContainsKey("SearchAllTenantContent"))
			{
				ULS.SendTraceTag(6341402u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy: SearchAllTenantContent was requested but not authorized, forcing property to false");
				properties["SearchAllTenantContent"] = false;
			}
		}
		if (flag2 && !flag10 && SPKillSwitch.IsActivated(SearchForExternalUsersKillSwitch, "4/11/2017", "SearchForExternalUsersKillSwitch"))
		{
			bool flag11 = false;
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
			if (val != null)
			{
				string everyoneExceptExternalUsersRole = string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { properties.PartitionId });
				if (((IEnumerable<IClaimsIdentity>)val.Identities).Any((IClaimsIdentity claimsIdentity) => claimsIdentity != null && ((IEnumerable<Claim>)claimsIdentity.Claims).Any((Claim claim) => claim.Value.Equals(everyoneExceptExternalUsersRole, StringComparison.OrdinalIgnoreCase) && claim.ClaimType.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", StringComparison.OrdinalIgnoreCase))))
				{
					flag11 = true;
				}
				if (!flag11)
				{
					throw new UnauthorizedAccessException("Search is disabled for external users");
				}
			}
		}
		if ((operationFlags & SsaOperationFlags.QueryExecute) != SsaOperationFlags.None)
		{
			if (flag7)
			{
				object value4 = null;
				if (!properties.TryGetValue("ClientFunction", out value4))
				{
					value4 = string.Empty;
				}
				string text = string.Format("clientType={0}, clientFunction={1}, tenant={2}", properties.ClientType ?? "(unknown)", value4 ?? "(null)", properties.PartitionId);
				try
				{
					properties["UnifiedGroupIds"] = GetUnifiedGroups(Thread.CurrentPrincipal.Identity, text);
				}
				catch (FederatedDirectoryThrottledException ex)
				{
					FederatedDirectoryThrottledException ex2 = ex;
					ULS.SendTraceTag(17654098u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: GetUnifiedGroups caused a FederatedDirectoryThrottledException: [<name>{0}</name>]  {1}", ((Exception)(object)ex2).Message, text);
					properties["UnifiedGroupIds"] = new List<Guid> { Guid.Empty };
					properties["FederatedDirectoryError"] = 1;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(17654099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: GetUnifiedGroups caused an Exception: [<name>{0}</name>] {1}", ex3.Message, text);
					properties["UnifiedGroupIds"] = new List<Guid> { Guid.Empty };
					properties["FederatedDirectoryError"] = 0;
				}
			}
			else if (flag8)
			{
				properties["UnifiedGroupIds"] = new List<Guid> { Guid.Empty };
			}
			if ((int)properties.UrlZone != 0)
			{
				if (DisableAlternateAccessCache)
				{
					UrlMapper.Instance().GetUrlMapping(properties, useCache: false);
				}
				else
				{
					string siteCollection = "http://host";
					if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Url != null)
					{
						siteCollection = SPContext.Current.Web.Url;
					}
					string sha256CacheKey = UrlMapper.GetSha256CacheKey(siteCollection);
					properties["UrlMapSiteCollection"] = siteCollection;
					properties["UrlMapCaching"] = true;
					int num = IsUrlMappingCachedWithHash(properties.PartitionId, properties.UrlZone, sha256CacheKey);
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SearchServiceApplicationProxy: UrlMap db cache lookup cacheState:{0}, zone:{1}, uriScheme:{2}, partition:{3}", num, properties.UrlZone, siteCollection, properties.PartitionId));
					}
					switch (num)
					{
					case 0:
						ULS.SendTraceTag(9028511u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: UrlMap not cached, looking up mapping data");
						UrlMapper.Instance().GetUrlMapping(properties, useCache: false);
						break;
					case 1:
						ULS.SendTraceTag(9028512u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: UrlMap stale, triggering refresh");
						ThreadPool.QueueUserWorkItem(delegate
						{
							//IL_007d: Unknown result type (might be due to invalid IL or missing references)
							ULS.CorrelationStart();
							try
							{
								QueryProperties queryProperties = new KeywordQueryProperties(setDefaults: true)
								{
									CorrelationId = ULS.CorrelationGet(),
									QueryText = "FastPbFast",
									MaxKeywordQueryTextLength = 2048,
									StartRow = 0,
									RowLimit = 1,
									RowsPerPage = 1,
									SelectProperties = new StringCollection { "Title" },
									PartitionId = properties.PartitionId,
									UrlZone = properties.UrlZone
								};
								queryProperties["UrlMapCaching"] = true;
								queryProperties["UrlMapSiteCollection"] = siteCollection;
								UrlMapper.Instance().GetUrlMapping(queryProperties, useCache: false);
								ULS.SendTraceTag(9028513u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: UrlMap refresh query");
								ExecuteImsServiceBackedExecute(queryProperties, context, snapshot, new List<string>(), graphQuery: false, graphSource: false, cacheWarmup: false);
							}
							catch (Exception ex5)
							{
								ULS.SendExceptionTag(9028514u, ULSCat.msoulscat_SEARCH_Query, ex5, "SearchServiceApplicationProxy: UrlMap error while refreshing mapping table: " + ex5);
							}
							finally
							{
								ULS.CorrelationEnd();
							}
						});
						break;
					default:
						ULS.SendTraceTag(9028515u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: UrlMap cached");
						break;
					}
				}
			}
		}
		else
		{
			UrlMapper.Instance().GetUrlMapping(properties, useCache: false);
		}
		if (SearchAdminUtils.IsSpo())
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				RealmLookup instance = RealmLookup.Instance;
				Guid realm2;
				if (context != null)
				{
					if (instance.TryGetRealm(context, out var realm))
					{
						properties["Realm"] = realm;
					}
				}
				else if (instance.TryGetRealm(properties.PartitionId, out realm2))
				{
					properties["Realm"] = realm2;
				}
				stopwatch.Stop();
				ULS.SendTraceTag(19177482u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Retrieving realm took {0} ms", stopwatch.ElapsedMilliseconds);
			}
			catch (RealmLookupException)
			{
				stopwatch.Stop();
				ULS.SendTraceTag(19177483u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Failed to retrieve realm. Request took {0} ms", stopwatch.ElapsedMilliseconds);
			}
		}
		constellationLoadBalancer = null;
		if (flag3)
		{
			ULS.SendTraceTag(17073241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: ScsQueryRouting enabled");
			GetLoadBalancer(out constellationLoadBalancer, echoLoadBalancer: false);
		}
		if (flag4)
		{
			ULS.SendTraceTag(19247567u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: SiteCollectionIdFiltering enabled");
			TryUpdatingPartitionKeyFromHiddenConstraints(properties);
		}
	}

	private void GetLoadBalancer(out ConstellationLoadBalancer constellationLoadBalancer, bool echoLoadBalancer)
	{
		Tuple<Guid, bool> key = Tuple.Create(((SPPersistedObject)this).Id, echoLoadBalancer);
		if (!loadBalancers.TryGetValue(key, out constellationLoadBalancer))
		{
			constellationLoadBalancer = new ConstellationLoadBalancer(this, echoLoadBalancer);
			if (!loadBalancers.TryAdd(key, constellationLoadBalancer))
			{
				constellationLoadBalancer.Dispose();
				constellationLoadBalancer = loadBalancers[key];
			}
			else
			{
				constellationLoadBalancer.Init();
			}
		}
	}

	private void TryUpdatingPartitionKeyFromHiddenConstraints(QueryProperties properties)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		if ((properties.ContainsKey("PartitionKey") && !string.IsNullOrWhiteSpace(properties["PartitionKey"] as string)) || !(properties is KeywordQueryProperties { HiddenConstraints: var hiddenConstraints }) || string.IsNullOrWhiteSpace(hiddenConstraints))
		{
			return;
		}
		string[] array = (from part in hiddenConstraints.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
			where part.StartsWith("site:\"") && part.EndsWith("\"")
			select part).ToArray();
		if (array.Length != 1)
		{
			return;
		}
		string text = array[0];
		text = text.Remove(0, 6);
		text = text.Remove(text.Length - 1);
		ULS.SendTraceTag(19247568u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: SiteCollectionIdFiltering found a hidden constraint for site {0}", text);
		try
		{
			SPSite val = new SPSite(text);
			string text2 = val.ID.ToString();
			ULS.SendTraceTag(19247569u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy: SiteCollectionIdFiltering found site id for site {0} with value {1}", text, text2);
			properties["PartitionKey"] = text2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19247570u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchServiceApplicationProxy: SiteCollectionIdFiltering encountered and error when looking up site {0}: {1}", text, ex);
		}
	}

	private void ExtractExtendedRequestMetadata(QueryProperties properties, SPContext context, SearchServiceLogEvent logEvent)
	{
		try
		{
			string machineName = Environment.MachineName;
			properties["RequestMetaOriginHostName"] = machineName;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				properties["RequestMetaUserAgent"] = current.Request.UserAgent;
				logEvent.UserAgent = current.Request.UserAgent ?? string.Empty;
			}
			if (context != null && context.Web != null)
			{
				string applicationId = (string)(properties["RequestMetaAppPrincipalId"] = context.Web.AppInstanceId.ToString());
				logEvent.ApplicationId = applicationId;
				if (context.Web.Workflows != null && context.Web.Workflows.GetInstanceIds() != null)
				{
					IList<Guid> list = context.Web.Workflows.GetInstanceIds().ToList();
					if (list != null && list.Count > 0)
					{
						string workflowPrincipalName = (string)(properties["RequestMetaWorkflowInstances"] = string.Join(",", list));
						logEvent.WorkflowPrincipalName = workflowPrincipalName;
					}
				}
			}
			if (properties.ClientType != null)
			{
				logEvent.ClientType = properties.ClientType;
			}
			if (properties.ContainsKey("ClientFunction"))
			{
				logEvent.ClientFunction = ((string)properties["ClientFunction"]) ?? string.Empty;
			}
			if (properties.ContainsKey("ClientFunctionDetails"))
			{
				logEvent.ClientFunctionDetails = ((string)properties["ClientFunctionDetails"]) ?? string.Empty;
			}
			if (properties.ContainsKey("3SRouted"))
			{
				logEvent.IsSubstrateRouted = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17151517u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Failed to extract request metadata. Failed with exception - {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void GenerateAESEncryptionKey()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if ((SPPersistedObject)(object)aesEncryptionKey != (SPPersistedObject)null)
		{
			return;
		}
		try
		{
			using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			aesCryptoServiceProvider.KeySize = 128;
			aesCryptoServiceProvider.GenerateKey();
			aesEncryptionKey = new SPEncryptedString((string)null, (SPPersistedObject)(object)this);
			aesEncryptionKey.UpdateSecureStringValue(SPSecureString.FromString(SearchAdminUtils.BytesToString(aesCryptoServiceProvider.Key)));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1339914u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to generate random encryption key. Exception: {0}", ex);
			throw;
		}
	}

	private void ThrowGenericQueryException(string operationName)
	{
		if (!string.Equals(operationName, "Execute"))
		{
			return;
		}
		throw new InternalQueryErrorException();
	}

	private static void ValidateUserInProcessGroup()
	{
		NTAccount nTAccount = new NTAccount("WSS_ADMIN_WPG");
		if (nTAccount == null)
		{
			ULS.SendTraceTag(2392464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Tried to create NTAccount for the administrative process group {0} but got a null NTAccount.", "WSS_ADMIN_WPG");
			throw new InvalidOperationException();
		}
		IdentityReference identityReference = nTAccount.Translate(typeof(SecurityIdentifier));
		if (identityReference == null)
		{
			ULS.SendTraceTag(2392466u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Tried to translate NTAccount for the administrative process group {0} to a SecurityIdentifier but got a null SecurityIdentifier.", "WSS_ADMIN_WPG");
			throw new InvalidOperationException();
		}
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (!current.Groups.Contains(identityReference))
		{
			ULS.SendTraceTag(2392468u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetCrawledUrls: Current user {0} does not have permission to access crawl log data for all tenants.", current.Name);
			throw new UnauthorizedAccessException();
		}
	}

	private static bool IsGraphQueryFlightedForTenant(VariantConfigurationSnapshot snapshot)
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.GraphQueryEnabled);
		}
		return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.GraphQueryEnabled, new KeyValuePair<string, string>[0])?.Enabled ?? false;
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		//IL_007f: Expected O, but got Unknown
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(SsaOperationFlags.ImsOperation, properties, newSnapshot, out var constellationLoadBalancer);
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			return imsService.GetSearchTerms(properties);
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
		if (imsQueryInternalType != null)
		{
			if (properties.RemainingDeserializationSkips == 2)
			{
				properties.RemainingDeserializationSkips = 1;
			}
			try
			{
				return imsQueryInternalType.GetSearchTerms(properties, constellationLoadBalancer);
			}
			catch (SPException ex)
			{
				SPException innerEx = ex;
				throw new InternalQueryErrorException((Exception)(object)innerEx);
			}
		}
		return DoImsServiceBackedOperation("GetSearchTerms", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchTerms(properties));
	}

	public List<Uri> GetImsEndpointAddresses()
	{
		return DoWebServiceBackedOperation("GetImsEndpointAddresses", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetImsEndpointAddresses());
	}

	public int IsUrlMappingCached(Guid subscriptionId, SPUrlZone zone)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return DoWebServiceBackedOperation("IsUrlMappingCached", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.IsUrlMappingCached(subscriptionId, zone));
	}

	public int IsUrlMappingCachedWithHash(Guid subscriptionId, SPUrlZone zone, string siteCollectionHash)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return DoWebServiceBackedOperation("IsUrlMappingCachedWithHash", (ISearchServiceApplication serviceApplication) => serviceApplication.IsUrlMappingCachedWithHash(subscriptionId, zone, siteCollectionHash));
	}

	public IAzureApiConfiguration GetAzureApiConfiguration()
	{
		return DoWebServiceBackedOperation("GetAzureApiConfiguration", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetAzureApiConfiguration());
	}

	public PromotedResultsOperationsResult GetPromotedResultQueryRules(SearchObjectOwner searchObjectOwner, int offset, int numberOfRules)
	{
		return DoWebServiceBackedOperation("GetPromotedResultQueryRules", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetPromotedResultQueryRules(searchObjectOwner, offset, numberOfRules));
	}

	private void LogQueryExecuteSuccess(bool graphQuery, bool graphSource, bool cacheWarmup, string id, ResultTableCollection results, QueryProperties properties)
	{
		if (graphQuery || graphSource)
		{
			ULS.SendTraceTag(3678360u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Id:{0} Elapsed Time: {1} IMSProxyTime {2} QP Time: {3} Client Type {4} TenantId {5}", id, results.ElapsedTime, results.IMSProxyTime, results.QueryProcessingTime, properties.ClientType, properties.PartitionId);
		}
		else if (cacheWarmup)
		{
			ULS.SendTraceTag(4862920u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute Cache Warmup--Id:{0} Elapsed Time: {1} IMSProxyTime {2} QP Time: {3} Client Type {4} TenantId {5}", id, results.ElapsedTime, results.IMSProxyTime, results.QueryProcessingTime, properties.ClientType, properties.PartitionId);
		}
		else
		{
			ULS.SendTraceTag(1684748593u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Id:{0} Elapsed Time: {1} IMSProxyTime {2} QP Time: {3} Client Type {4} TenantId {5}", id, results.ElapsedTime, results.IMSProxyTime, results.QueryProcessingTime, properties.ClientType, properties.PartitionId);
		}
		if (!SPKillSwitch.IsActivated(SearchServiceProxySearchAuditingKillSwitch, "04-04-2018", "SearchServiceProxySearchAuditingKillSwitch"))
		{
			AddSearchAuditingForSearchResultReturnedEvent(properties as KeywordQueryProperties, results);
		}
	}

	private void LogQueryExecuteFailure(bool graphQuery, bool graphSource, bool cacheWarmup, string id, Exception e, long elapsedMilliseconds, QueryProperties properties)
	{
		if (graphQuery || graphSource)
		{
			ULS.SendTraceTag(3678361u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute exception--Id:{0} Elapsed Time: {1} Client Type {2} TenantId {3} Exception {4}", id, elapsedMilliseconds, properties.ClientType, properties.PartitionId, Logs.ExceptionInfo(e));
		}
		else if (cacheWarmup)
		{
			ULS.SendTraceTag(4862921u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute Cache Warmup exception--Id:{0} Elapsed Time: {1} Client Type {2} TenantId {3} Exception {4}", id, elapsedMilliseconds, properties.ClientType, properties.PartitionId, Logs.ExceptionInfo(e));
		}
		else
		{
			ULS.SendTraceTag(3024583u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute exception--Id:{0} Elapsed Time: {1} Client Type {2} TenantId {3} Exception {4}", id, elapsedMilliseconds, properties.ClientType, properties.PartitionId, Logs.ExceptionInfo(e));
		}
	}

	internal static string SerializeClaimSet(ClaimCollection claims)
	{
		HashSet<string> hashSet = new HashSet<string>();
		encoder.Encode((IEnumerable<Claim>)claims, (ICollection<string>)hashSet);
		return string.Join(" ", hashSet);
	}

	public ResultTableCollection Execute(QueryProperties properties)
	{
		if (!SPKillSwitch.IsActivated(SearchServiceProxyMonitorKillSwitch, "23-01-2018", "SearchServiceProxyMonitorKillSwitch"))
		{
			ResultTableCollection resultTableCollection = null;
			SearchServiceLogEvent searchServiceLogEvent = new SearchServiceLogEvent();
			Stopwatch stopwatch = new Stopwatch();
			Exception ex = null;
			searchServiceLogEvent.SiteSubscriptionId = properties.PartitionId;
			searchServiceLogEvent.CorrelationId = ULS.CorrelationGetVisibleID();
			stopwatch.Start();
			try
			{
				resultTableCollection = ExecuteInternal(properties, searchServiceLogEvent);
				if (resultTableCollection == null)
				{
					throw new SearchServiceException(HttpStatusCode.InternalServerError);
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				stopwatch.Stop();
				searchServiceLogEvent.SSAProxyLatency = stopwatch.ElapsedMilliseconds;
				SearchServiceApplicationProxyMonitor searchServiceApplicationProxyMonitor = new SearchServiceApplicationProxyMonitor(searchServiceLogEvent);
				if (ex != null)
				{
					searchServiceLogEvent.IsSuccessful = false;
					searchServiceApplicationProxyMonitor.Failure(searchServiceLogEvent, ex);
				}
				else
				{
					searchServiceLogEvent.IsSuccessful = true;
					if (resultTableCollection.Properties != null && resultTableCollection.Properties.ContainsKey("IsPartial") && (bool)resultTableCollection.Properties["IsPartial"])
					{
						searchServiceLogEvent.IsPartial = true;
					}
					searchServiceApplicationProxyMonitor.Success(searchServiceLogEvent);
				}
				searchServiceApplicationProxyMonitor.LogEvent();
				searchServiceLogEvent.WriteLog();
				if (ex != null)
				{
					throw Extensions.PreserveStackTrace(ex);
				}
			}
			return resultTableCollection;
		}
		return ExecuteInternal(properties, null);
	}

	public ResultTableCollection ExecuteInternal(QueryProperties properties, SearchServiceLogEvent logEvent)
	{
		if (logEvent == null)
		{
			logEvent = new SearchServiceLogEvent();
		}
		VariantConfigurationSnapshot snapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		ExtractExtendedRequestMetadata(properties, SPContext.Current, logEvent);
		if (!SPKillSwitch.IsActivated(UpdateRankingModelIdFor3SQueryKillSwitch, "07/13/2017", "UpdateRankingModelIdFor3SQueryKillSwitch"))
		{
			UpdateRankingModelIdIfOnTreatmentFlight(properties, SPContext.Current);
		}
		bool flag = false;
		bool flag2 = false;
		if (ShouldEvaluateSubstrateRouters())
		{
			if (CheckSearchClaimSetCompareMode(snapshot, SPContext.Current))
			{
				IIdentity identity = Thread.CurrentPrincipal.Identity;
				ClaimsIdentity val = (ClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
				if (val != null)
				{
					properties["SharePointClaimSet"] = SerializeClaimSet(val.Claims);
				}
			}
			SubstrateResponse substrateResponse = SubstrateClient.EvaluateRoutingAndExecuteRemoteQuery(properties, snapshot, SPContext.Current);
			if (substrateResponse.ResultType != SearchOperationType.Local)
			{
				logEvent.OperationType = substrateResponse.GetProxyOperation();
				if (substrateResponse.Response != null)
				{
					return substrateResponse.Response;
				}
				if (substrateResponse.ResultType == SearchOperationType.MultiGeoSearch)
				{
					flag2 = true;
				}
				if (!substrateResponse.EnableFallback)
				{
					throw new SubstrateSearchException("Remote executors failed, local failback not allowed.");
				}
				flag = substrateResponse.EnableFallback;
				logEvent.IsFallbackQuery = substrateResponse.EnableFallback;
			}
			properties["SharePointClaimSet"] = null;
		}
		bool cacheWarmup = properties.ContainsKey("CacheWarmup");
		if (cacheWarmup)
		{
			if (!(properties["CacheWarmup"] is string s))
			{
				throw new InvalidPropertyException("CacheWarmup", "Value is null");
			}
			if (!int.TryParse(s, out var result))
			{
				throw new InvalidPropertyException("CacheWarmup", "Value is of incorrect type. Must be of type Int32.");
			}
			ULS.SendTraceTag(4862922u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--Cache Warmup: {0}", result);
		}
		bool graphQuery = properties.ContainsKey("GraphQuery");
		bool graphSource = properties.SourceId == Source.GraphSourceId;
		CheckIsRankDetailQuery(properties);
		if (SearchAdminUtils.IsSpo() && CheckLegacySPOGraph(snapshot, SPContext.Current))
		{
			UpdateClientType(properties);
		}
		if (SearchAdminUtils.IsSpo() && (graphQuery || graphSource))
		{
			if (CheckFlightEnabled(ExpFeatureId.DisableLegacySPOGraphApi))
			{
				ULS.SendTraceTag(24481952u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Graph queries disabled. Requested by TenantId {0} and ClientType {1}.", properties.PartitionId, properties.ClientType);
				ThrowGraphQueryDeprecatedException();
			}
			if (CheckLegacySPOGraph(snapshot, SPContext.Current))
			{
				if (IsEnableLegacySPOGraph(properties) || IsWhiteListedClientType(properties))
				{
					ULS.SendTraceTag(23134874u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--EnableLegacySPOGraph is either set to true or the query is issued by ClientType {0} that is on our white list, graph queries will continue.", properties.ClientType);
				}
				else
				{
					ULS.SendTraceTag(23605451u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Graph queries deprecated for TenantId {0} and ClientType {1}.", properties.PartitionId, properties.ClientType);
					ThrowGraphQueryDeprecatedException();
				}
			}
			if (GraphQueryDisabledForEveryone(snapshot))
			{
				ULS.SendTraceTag(6579154u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Graph queries disabled for everyone.");
				ThrowGraphQueryException();
			}
			SPSiteSubscription val2 = null;
			string text = string.Empty;
			if (SPContext.Current != null)
			{
				val2 = SPContext.Current.SiteSubscription;
				if (SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
				{
					text = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
				}
			}
			else if (!Guid.Empty.Equals(properties.PartitionId))
			{
				val2 = SPSiteSubscription.Create(properties.PartitionId);
			}
			if (val2 != null)
			{
				ULS.SendTraceTag(7082959u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--Evaluating Graph query status for TenantId : {0}, User : <name>{1}</name>.", val2.Id, text);
				bool dbSettingExists;
				bool tenantIsLicensed;
				bool cachedGraphSetting = GetCachedGraphSetting(val2, out dbSettingExists, out tenantIsLicensed, snapshot);
				bool flag3 = true;
				if (!cachedGraphSetting && dbSettingExists)
				{
					ULS.SendTraceTag(4540234u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::Execute--Graph queries disabled for tenant. TenantId {0}", val2.Id);
					flag3 = false;
				}
				else if (!IsGraphQueryFlightedForTenant(snapshot) && !dbSettingExists)
				{
					ULS.SendTraceTag(4588250u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--Unable to execute graph query due to flight disabled.");
					flag3 = false;
				}
				else if (!tenantIsLicensed)
				{
					ULS.SendTraceTag(7435999u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--Unable to execute graph query due to license restrictions.");
					flag3 = false;
				}
				if (!flag3)
				{
					if (XamHeartbeatUserHelper.IsXamHeartbeatUser(text))
					{
						ULS.SendTraceTag(7082960u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Execute--User is identified as XamHb. Allow graph query.");
					}
					else
					{
						ThrowGraphQueryException();
					}
				}
			}
			if (!graphSource)
			{
				SetSourceIdForGraphQuery(properties);
			}
		}
		SPContext context = SPContext.Current;
		UpdateQueryProperties((SsaOperationFlags)3, properties, snapshot, context, out var constellationLoadBalancer);
		bool queryTimeThumbnailUrlsEnabled;
		List<string> propertiesToRemove = PropertiesToRemove(properties, context, snapshot, out queryTimeThumbnailUrlsEnabled);
		bool flag4 = EvaluateScsQueryEcho(properties, snapshot, context);
		if (!SPKillSwitch.IsActivated(SearchServiceProxySearchAuditingKillSwitch, "04-04-2018", "SearchServiceProxySearchAuditingKillSwitch"))
		{
			AddSearchAuditingForSearchQueryPerformedEvent(properties as KeywordQueryProperties);
		}
		Stopwatch sw = new Stopwatch();
		sw.Start();
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			if (logEvent.OperationType == SearchServiceProxyOperation.Local)
			{
				logEvent.OperationType = SearchServiceProxyOperation.M2N;
			}
			if (properties.RemainingDeserializationSkips == 2)
			{
				properties.RemainingDeserializationSkips = 1;
			}
			ResultTableCollection resultTableCollection = imsService.Execute(properties, Guid.Empty);
			resultTableCollection.EnsureDeserialized();
			sw.Stop();
			resultTableCollection.ElapsedTime = (int)sw.ElapsedMilliseconds;
			if (flag4)
			{
				EchoResultTableDocIds(resultTableCollection);
			}
			GenerateServerRedirectedProperties(context, snapshot, null, resultTableCollection);
			GenerateThumbnailUrlProperties(context, snapshot, resultTableCollection);
			RemovePropertiesFromResultTable(propertiesToRemove, resultTableCollection);
			LogQueryExecuteSuccess(graphQuery, graphSource, cacheWarmup, "HTTPClient", resultTableCollection, properties);
			if (flag && resultTableCollection.Properties != null)
			{
				resultTableCollection.Properties["IsPartial"] = true;
				if (flag2)
				{
					resultTableCollection.Properties["MultiGeoSearchStatus"] = "Partial";
				}
			}
			return resultTableCollection;
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
		if (imsQueryInternalType != null)
		{
			Action<ResultTableCollection> postProcessResultTable = delegate(ResultTableCollection x)
			{
				GenerateServerRedirectedProperties(context, snapshot, propertiesToRemove, x);
			};
			if (queryTimeThumbnailUrlsEnabled)
			{
				postProcessResultTable = delegate(ResultTableCollection resultTableCollection4)
				{
					GenerateServerRedirectedProperties(context, snapshot, null, resultTableCollection4);
					GenerateThumbnailUrlProperties(context, snapshot, resultTableCollection4);
					RemovePropertiesFromResultTable(propertiesToRemove, resultTableCollection4);
				};
			}
			ResultTableCollection resultTableCollection2 = IssueImsDirectQuery(properties, imsQueryInternalType, constellationLoadBalancer, sw, postProcessResultTable, delegate(ResultTableCollection x)
			{
				LogQueryExecuteSuccess(graphQuery, graphSource, cacheWarmup, "IMSDirect", x, properties);
			}, delegate(Exception x)
			{
				LogQueryExecuteFailure(graphQuery, graphSource, cacheWarmup, "IMSDirect", x, sw.ElapsedMilliseconds, properties);
			}, flag4);
			if (flag && resultTableCollection2 != null && resultTableCollection2.Properties != null)
			{
				resultTableCollection2.Properties["IsPartial"] = true;
				if (flag2)
				{
					resultTableCollection2.Properties["MultiGeoSearchStatus"] = "Partial";
				}
			}
			return resultTableCollection2;
		}
		sw.Stop();
		ResultTableCollection resultTableCollection3 = ExecuteImsServiceBackedExecute(properties, context, snapshot, propertiesToRemove, graphQuery, graphSource, cacheWarmup);
		if (flag && resultTableCollection3 != null && resultTableCollection3.Properties != null)
		{
			resultTableCollection3.Properties["IsPartial"] = true;
			if (flag2)
			{
				resultTableCollection3.Properties["MultiGeoSearchStatus"] = "Partial";
			}
		}
		return resultTableCollection3;
	}

	internal static List<string> PropertiesToRemove(QueryProperties properties, SPContext context, VariantConfigurationSnapshot snapshot, out bool queryTimeThumbnailUrlsEnabled)
	{
		List<string> list = new List<string>();
		if (IsQueryTimeServerRedirectedUrlsEnabled(context, snapshot))
		{
			list = EnsurePreviewProperties(properties);
		}
		queryTimeThumbnailUrlsEnabled = ThumbnailUrlPropertiesGenerator.IsQueryTimeThumbnailUrlsEnabled(context, snapshot);
		if (queryTimeThumbnailUrlsEnabled)
		{
			list.AddRange(ThumbnailUrlPropertiesGenerator.EnsureThumbnailUrlProperties(properties as KeywordQueryProperties));
		}
		return list;
	}

	internal static void EchoResultTableDocIds(ResultTableCollection resultTables)
	{
		IList<string> list = new List<string>();
		if (resultTables.Exists(KnownTableTypes.RelevantResults))
		{
			IEnumerable<ResultTable> enumerable = resultTables.Filter("TableType", KnownTableTypes.RelevantResults);
			if (enumerable != null)
			{
				foreach (ResultTable item in enumerable)
				{
					if (!item.ContainsColumn("DocId"))
					{
						continue;
					}
					foreach (DataRow resultRow in item.ResultRows)
					{
						list.Add(((resultRow["DocId"] is long) ? ((long)resultRow["DocId"]) : 0).ToString(CultureInfo.InvariantCulture));
					}
				}
			}
		}
		ULS.SendTraceTag(17876554u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Result Table DocumentIds : {0}", string.Join(",", list.ToArray()));
	}

	internal static ResultTableCollection IssueImsDirectQuery(QueryProperties properties, SearchServiceApplication._ImsQueryInternalType imsService, ConstellationLoadBalancer loadBalancer, Stopwatch sw, Action<ResultTableCollection> postProcessResultTable, Action<ResultTableCollection> logSuccess, Action<Exception> logFailure, bool echoEnabled)
	{
		//IL_0056: Expected O, but got Unknown
		if (properties.RemainingDeserializationSkips == 2)
		{
			properties.RemainingDeserializationSkips = 1;
		}
		try
		{
			ResultTableCollection resultTableCollection = imsService.Execute(properties, Guid.Empty, loadBalancer);
			resultTableCollection.EnsureDeserialized();
			sw.Stop();
			if (echoEnabled)
			{
				EchoResultTableDocIds(resultTableCollection);
			}
			resultTableCollection.ElapsedTime = (int)sw.ElapsedMilliseconds;
			postProcessResultTable(resultTableCollection);
			logSuccess(resultTableCollection);
			return resultTableCollection;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			sw.Stop();
			logFailure((Exception)(object)ex2);
			throw new InternalQueryErrorException((Exception)(object)ex2);
		}
		catch (Exception obj)
		{
			sw.Stop();
			logFailure(obj);
			throw;
		}
	}

	internal static void GenerateServerRedirectedProperties(SPContext context, VariantConfigurationSnapshot snapshot, List<string> propertiesToRemove, ResultTableCollection resultTables)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (IsQueryTimeServerRedirectedUrlsEnabled(context, snapshot))
		{
			string text = $"GenerateServerRedirectedProperties SPContextWeb: '{DoWeHaveSpContextWeb}'";
			SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				GenerateServerRedirectedProperties(resultTables, propertiesToRemove);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static void GenerateThumbnailUrlProperties(SPContext context, VariantConfigurationSnapshot snapshot, ResultTableCollection resultTables)
	{
		ThumbnailUrlPropertiesGenerator.GenerateThumbnailUrlProperties(context, snapshot, resultTables);
	}

	private static bool ShouldEvaluateSubstrateRouters()
	{
		if (!CheckFlightEnabled(ExpFeatureId.SubstrateSearchNewExecutors) && !CheckFlightEnabled(ExpFeatureId.SubstrateSearchMultiGeoGA) && !CheckFlightEnabled(ExpFeatureId.SubstrateSearchPersonalRelevanceContext))
		{
			return CheckFlightEnabled(ExpFeatureId.SubstrateSearchPersonalRelevanceEcho);
		}
		return true;
	}

	private static bool CheckScsQueryEchoing(VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (context == null)
		{
			return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ScsQueryEchoing, new KeyValuePair<string, string>[0]).Enabled;
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.ScsQueryEchoing);
	}

	private bool EvaluateScsQueryEcho(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		bool flag = CheckScsQueryEchoing(snapshot, context);
		if (flag)
		{
			if (scsEchoingManagerInstance == null)
			{
				lock (scsEchoingManagerInitializeMutex)
				{
					if (scsEchoingManagerInstance == null)
					{
						GetLoadBalancer(out var echoLoadBalancer, echoLoadBalancer: true);
						SearchServiceApplication._ImsQueryInternalType ims = InitializeImsQueryInternalInstance();
						ims.ClientSettings.Id = Guid.Empty;
						ims.ClientSettings.QueryMode = ImsClientSettings.Mode.Echoing;
						if (echoLoadBalancer != null && ims != null)
						{
							string echoClientType = "SCS";
							int queueCapacity = 5;
							int queueConsumers = 2;
							scsEchoingManagerInstance = new QueryEchoingManager(delegate(QueryProperties queryProperties, VariantConfigurationSnapshot configSnapshot, Stopwatch stopwatch, Action<ResultTableCollection> postProcess, Action<ResultTableCollection> processSuccess, Action<Exception> processFailure)
							{
								IssueImsDirectQuery(queryProperties, ims, echoLoadBalancer, stopwatch, postProcess, processSuccess, processFailure, echoEnabled: true);
							}, echoClientType, queueCapacity, queueConsumers);
						}
					}
				}
			}
			if (scsEchoingManagerInstance != null)
			{
				QueryProperties properties2 = (QueryProperties)properties.Clone();
				scsEchoingManagerInstance.DispatchQuery(properties2);
			}
		}
		return flag;
	}

	private static bool CheckQueryParameterSpecificationFromQueryComponent(VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (context == null)
		{
			return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.QueryParameterSpecificationFromQueryComponent, new KeyValuePair<string, string>[0]).Enabled;
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.QueryParameterSpecificationFromQueryComponent);
	}

	private static bool IsEnableLegacySPOGraph(QueryProperties properties)
	{
		if (properties.ContainsKey("EnableLegacySPOGraph"))
		{
			object obj = properties["EnableLegacySPOGraph"];
			if (obj is bool)
			{
				return (bool)obj;
			}
			if (obj is string)
			{
				bool.TryParse((string)obj, out var result);
				return result;
			}
		}
		return false;
	}

	private static bool IsWhiteListedClientType(QueryProperties properties)
	{
		if (_ClientTypeWhiteList.Contains(properties.ClientType, StringComparer.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static bool CheckLegacySPOGraph(VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (context == null)
		{
			return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.TWSEnableLegacySPOGraph, new KeyValuePair<string, string>[0]).Enabled;
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.TWSEnableLegacySPOGraph);
	}

	private static void UpdateClientType(QueryProperties properties)
	{
		if (!string.IsNullOrEmpty(properties.ClientType) && !"CSOM".Equals(properties.ClientType, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request.UserAgent == null)
		{
			return;
		}
		string text = current.Request.UserAgent.ToString();
		if (text != null)
		{
			if (text.IndexOf("SharePoint for Android", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				properties.ClientType = SharePointAndroidName;
			}
			else if (text.IndexOf("SharePoint for UWP", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				properties.ClientType = SharePointUWPName;
			}
			else if (text.IndexOf("SharePoint for iOS", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				properties.ClientType = SharePointiOSName;
			}
			else if (text.IndexOf("OneDriveiOSApp", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				properties.ClientType = OneDriveiOSAppName;
			}
			else if (text.IndexOf("OneDrive for Android", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				properties.ClientType = OneDriveAndroidAppName;
			}
		}
	}

	private static bool CheckSearchClaimSetCompareMode(VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (SPKillSwitch.IsActivated(SearchClaimSetCompareModeKillSwitch, "2017-07-19", "SearchClaimSetCompareModeKillSwitch"))
		{
			return false;
		}
		if (context == null)
		{
			return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.SearchClaimSetCompareMode, new KeyValuePair<string, string>[0]).Enabled;
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.SearchClaimSetCompareMode);
	}

	private static bool CheckFlightEnabled(ExpFeatureId featureId, SPContext context = null, VariantConfigurationSnapshot snapshot = null)
	{
		if (context != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, featureId);
		}
		context = SPContext.Current;
		if (context != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, featureId);
		}
		if (snapshot == null)
		{
			snapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		}
		return snapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]).Enabled;
	}

	private static bool CheckHttpQueryClientEnabled()
	{
		SPContext current = SPContext.Current;
		bool flag = false;
		flag = ((current == null) ? VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSsaProxyUseQueryHttpClient) : VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.TWSSsaProxyUseQueryHttpClient));
		ULS.SendTraceTag(36979420u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::CheckHttpQueryClientEnabled flight state: {0}", flag);
		return flag;
	}

	private static void AddSearchAuditingForSearchQueryPerformedEvent(KeywordQueryProperties keywordQueryProperties)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GetCommonSearchAuditingFieldValues(keywordQueryProperties, out var clientType, out var objectId, out var itemType);
			if (SPAuditLog.Enabled)
			{
				SPAuditContext val = new SPAuditContext();
				val.EventData.Add("ClientType", clientType);
				val.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteItem((SharePointAuditOperation)135, itemType, objectId, val, default(Guid), default(Guid), default(Guid), default(Guid), default(Guid), (Dictionary<string, KeyValuePair<bool, string>>)null, false);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20235584u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::AddSearchAuditingForSearchQueryPerformedEvent - Failed with the exception " + ex.Message);
		}
	}

	private static void AddSearchAuditingForSearchResultReturnedEvent(KeywordQueryProperties keywordQueryProperties, ResultTableCollection results)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (results != null && results.Exists(KnownTableTypes.RelevantResults))
			{
				ResultTable resultTable = results.Filter("TableType", KnownTableTypes.RelevantResults).First();
				int totalRows = resultTable.TotalRows;
				GetCommonSearchAuditingFieldValues(keywordQueryProperties, out var clientType, out var objectId, out var itemType);
				if (SPAuditLog.Enabled)
				{
					SPAuditContext val = new SPAuditContext();
					val.EventData.Add("ClientType", clientType);
					val.EventData.Add("ResultCount", totalRows.ToString());
					val.SetCurrentUserAsOriginatingUser();
					SharePointAuditRecord.WriteItem((SharePointAuditOperation)136, itemType, objectId, val, default(Guid), default(Guid), default(Guid), default(Guid), default(Guid), (Dictionary<string, KeyValuePair<bool, string>>)null, false);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20235585u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::AddSearchAuditingForSearchResultReturnedEvent - Failed with the exception " + ex.Message);
		}
	}

	private static void GetCommonSearchAuditingFieldValues(KeywordQueryProperties keywordQueryProperties, out string clientType, out string objectId, out ItemType itemType)
	{
		clientType = keywordQueryProperties.ClientType;
		objectId = keywordQueryProperties.CorrelationId.ToString();
		itemType = (ItemType)0;
		if (SPContext.Current != null)
		{
			if (SPContext.Current.Web != null)
			{
				itemType = (ItemType)6;
			}
			else if (SPContext.Current.Site != null)
			{
				itemType = (ItemType)7;
			}
			else if (SPContext.Current.SiteSubscription != null)
			{
				itemType = (ItemType)8;
			}
		}
		else if (!Guid.Empty.Equals(keywordQueryProperties.WebId))
		{
			itemType = (ItemType)6;
		}
		else if (!Guid.Empty.Equals(keywordQueryProperties.SiteId))
		{
			itemType = (ItemType)7;
		}
		else if (!Guid.Empty.Equals(keywordQueryProperties.PartitionId))
		{
			itemType = (ItemType)8;
		}
	}

	private ResultTableCollection ExecuteImsServiceBackedExecute(QueryProperties properties, SPContext context, VariantConfigurationSnapshot snapshot, List<string> propertiesToRemove, bool graphQuery, bool graphSource, bool cacheWarmup)
	{
		return DoImsServiceBackedOperation("Execute", properties.Timeout, properties.WcfTimeout, delegate(ISearchServiceApplication serviceApplication)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				ResultTableCollection resultTableCollection = serviceApplication.Execute(properties);
				stopwatch.Stop();
				resultTableCollection.ElapsedTime = (int)stopwatch.ElapsedMilliseconds;
				if (IsQueryTimeServerRedirectedUrlsEnabled(context, snapshot))
				{
					string text = $"GenerateServerRedirectedProperties SPContextWeb: '{DoWeHaveSpContextWeb}'";
					SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						GenerateServerRedirectedProperties(resultTableCollection, propertiesToRemove);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				LogQueryExecuteSuccess(graphQuery, graphSource, cacheWarmup, string.Empty, resultTableCollection, properties);
				return resultTableCollection;
			}
			catch (Exception ex)
			{
				stopwatch.Stop();
				LogQueryExecuteFailure(graphQuery, graphSource, cacheWarmup, string.Empty, ex, stopwatch.ElapsedMilliseconds, properties);
				throw ex;
			}
		});
	}

	private static bool LicenseGuardIsFlighted(VariantConfigurationSnapshot snapshot)
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.GraphQueryLicenseGuard);
		}
		return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.GraphQueryLicenseGuard, new KeyValuePair<string, string>[0])?.Enabled ?? false;
	}

	private static void SetSourceIdForGraphQuery(QueryProperties properties)
	{
		Guid sourceId = properties.SourceId;
		properties.SourceId = Source.GraphSourceId;
		ULS.SendTraceTag(4588249u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, string.Concat("SearchServiceApplicationProxy::Execute--Rewriting source id from ", sourceId, " to ", properties.SourceId));
	}

	private bool GraphQueryDisabledForEveryone(VariantConfigurationSnapshot snapshot)
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.GraphQuery_Disabled);
		}
		return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.GraphQuery_Disabled, new KeyValuePair<string, string>[0])?.Enabled ?? false;
	}

	private static void ThrowGraphQueryException()
	{
		throw new QueryMalformedException("Graph queries currently disabled.");
	}

	private static void ThrowGraphQueryDeprecatedException()
	{
		throw new QueryMalformedException("SPO graph API is deprecated.");
	}

	internal static bool IsQueryTimeServerRedirectedUrlsEnabled(SPContext context, VariantConfigurationSnapshot snapshot)
	{
		if (context != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.QueryTimeServerRedirectedUrls);
		}
		return snapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.QueryTimeServerRedirectedUrls, new KeyValuePair<string, string>[0])?.Enabled ?? false;
	}

	internal static void GenerateServerRedirectedProperties(ResultTableCollection results, List<string> propertiesToRemove)
	{
		if (!results.Exists(KnownTableTypes.RelevantResults))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6111965u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::ResultTable contains no RelevantResults tables, nothing to do.");
			}
			return;
		}
		IEnumerable<ResultTable> enumerable = results.Filter("TableType", KnownTableTypes.RelevantResults);
		foreach (ResultTable item in enumerable)
		{
			GenerateServerRedirectedProperties(item);
			RemovePropertiesFromResultTable(propertiesToRemove, item);
		}
	}

	internal static void RemovePropertiesFromResultTable(List<string> propertiesToRemove, ResultTableCollection resultTableCollection)
	{
		IEnumerable<ResultTable> enumerable = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults);
		foreach (ResultTable item in enumerable)
		{
			RemovePropertiesFromResultTable(propertiesToRemove, item);
		}
	}

	internal static void RemovePropertiesFromResultTable(List<string> propertiesToRemove, ResultTable resultTable)
	{
		if (resultTable == null || propertiesToRemove == null)
		{
			return;
		}
		foreach (string item in propertiesToRemove.Where(resultTable.ContainsColumn))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6111966u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::Removing column {0} from result table.", item);
			}
			resultTable.RemoveColumn(item);
		}
	}

	internal static void GenerateServerRedirectedProperties(ResultTable resultTable)
	{
		if (!DoWeHaveSpContextWeb)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(6111967u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::SPContext.Current or SPContect.Current.Web is null, can't create serverredirectedurls without it");
			}
		}
		else
		{
			if (resultTable == null || resultTable.ResultRows.Count == 0 || !AreServerRedirectedPropertiesInTheResultTable(resultTable) || !CanBuildServerRedirectedProperties(resultTable))
			{
				return;
			}
			bool flag = resultTable.ContainsColumn("ServerRedirectedURL");
			bool flag2 = resultTable.ContainsColumn("ServerRedirectedPreviewURL");
			bool flag3 = resultTable.ContainsColumn("ServerRedirectedEmbedURL");
			foreach (DataRow resultRow in resultTable.ResultRows)
			{
				if (!DoesContentSupportQueryTimeServerRedirectUrls(resultRow))
				{
					continue;
				}
				string text = resultRow["SPWebUrl"] as string;
				string text2 = resultRow["UniqueId"] as string;
				string text3 = resultRow["Path"] as string;
				string text4 = null;
				if (flag)
				{
					text4 = resultRow["ServerRedirectedURL"] as string;
				}
				string text5 = null;
				if (flag2)
				{
					text5 = resultRow["ServerRedirectedPreviewURL"] as string;
				}
				string text6 = null;
				if (flag3)
				{
					text6 = resultRow["ServerRedirectedEmbedURL"] as string;
				}
				if (string.IsNullOrEmpty(text3))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(6111968u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::Path is null or empty, can't generate serverredirectedurls without it.");
					}
					continue;
				}
				Guid result = Guid.Empty;
				if (!string.IsNullOrEmpty(text2) && !Guid.TryParse(text2, out result) && ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(6111969u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::Unable to parse UniqueId as a GUID. UniqueId: '{0}'", text2);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = GetSpWebUrlFromServerRedirectedUrls(text4, text5, text6);
					if (string.IsNullOrEmpty(text) && ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(6111970u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::Couldn't extract SPWebUrl from any serverredirected* property for Path '{0}' and since SPWebUrl is also empty we cannot construct serverredirectedurls. RedirectedUrl: {1}, PreviewUrl: {2}, EmbedUrl: {3}", text3, text4, text5, text6);
						continue;
					}
				}
				string text7;
				try
				{
					text7 = MapToServerFileRedirect(text, result, text3);
				}
				catch (InvalidOperationException)
				{
					break;
				}
				if (flag)
				{
					UpdatePropertyValueInRow("ServerRedirectedURL", text7, resultRow);
				}
				if (flag2)
				{
					UpdatePropertyValueInRow("ServerRedirectedPreviewURL", ConvertServerRedirectedUrl(text7, (SPWOPIAction)9), resultRow);
				}
				if (flag3)
				{
					UpdatePropertyValueInRow("ServerRedirectedEmbedURL", ConvertServerRedirectedUrl(text7, (SPWOPIAction)5), resultRow);
				}
			}
		}
	}

	internal static void UpdatePropertyValueInRow(string propertyName, string propertyValue, DataRow row)
	{
		if (string.IsNullOrEmpty(propertyValue))
		{
			propertyValue = null;
		}
		try
		{
			row[propertyName] = propertyValue;
		}
		catch (ReadOnlyException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(6111971u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::Can't update  property '{0}' with value {1} because it's ReadOnly.", propertyName, propertyValue);
			}
		}
	}

	internal static bool AreServerRedirectedPropertiesInTheResultTable(ResultTable resultTable)
	{
		if (resultTable == null || resultTable.ResultRows.Count == 0)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6112000u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::ResultTable null or empty, not generating serverredirected properties.");
			}
			return false;
		}
		if (resultTable.ContainsColumn("ServerRedirectedURL") || resultTable.ContainsColumn("ServerRedirectedPreviewURL") || resultTable.ContainsColumn("ServerRedirectedEmbedURL"))
		{
			return true;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6112001u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::There are no serverredirectedurls in the search result, nothing to do.");
		}
		return false;
	}

	internal static bool CanBuildServerRedirectedProperties(ResultTable resultTable)
	{
		if (resultTable == null || resultTable.ResultRows.Count == 0)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6112002u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::ResultTable null or empty, nothing to build serverredirectedurls from.");
			}
			return false;
		}
		if (resultTable.ContainsColumn("SPWebUrl") && resultTable.ContainsColumn("UniqueId") && resultTable.ContainsColumn("Path") && resultTable.ContainsColumn("FileType"))
		{
			return true;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(6112003u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTimeServerRedirectedProperties::We're missing one or more properties to construct preview properties. {0}:{1} | {2}:{3} | {4}:{5} | {6}:{7}", "SPWebUrl", resultTable.ContainsColumn("SPWebUrl"), "UniqueId", resultTable.ContainsColumn("UniqueId"), "Path", resultTable.ContainsColumn("Path"), "FileType", resultTable.ContainsColumn("FileType"));
		}
		return false;
	}

	internal static string GetSpWebUrlFromServerRedirectedUrls(string serverRedirectedUrl, string serverRedirectedPreviewUrl, string serverRedirectedEmbedUrl)
	{
		if (!string.IsNullOrEmpty(serverRedirectedUrl) && serverRedirectedUrl.Contains("/_layouts"))
		{
			return serverRedirectedUrl.Substring(0, serverRedirectedUrl.IndexOf("/_layouts", StringComparison.Ordinal));
		}
		if (!string.IsNullOrEmpty(serverRedirectedPreviewUrl) && serverRedirectedPreviewUrl.Contains("/_layouts"))
		{
			return serverRedirectedPreviewUrl.Substring(0, serverRedirectedPreviewUrl.IndexOf("/_layouts", StringComparison.Ordinal));
		}
		if (!string.IsNullOrEmpty(serverRedirectedEmbedUrl) && serverRedirectedEmbedUrl.Contains("/_layouts"))
		{
			return serverRedirectedEmbedUrl.Substring(0, serverRedirectedEmbedUrl.IndexOf("/_layouts", StringComparison.Ordinal));
		}
		return string.Empty;
	}

	internal static string ConvertServerRedirectedUrl(string redirectUrl, SPWOPIAction spwopiAction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(redirectUrl) || !redirectUrl.Contains("action=default"))
		{
			return redirectUrl;
		}
		if ((int)spwopiAction != 5)
		{
			if ((int)spwopiAction == 9)
			{
				return redirectUrl.Replace("action=default", "action=imagepreview");
			}
			return redirectUrl;
		}
		return redirectUrl.Replace("action=default", "action=interactivepreview");
	}

	internal static string MapToServerFileRedirect(string spWebUrl, Guid uniqueId, string documentPath)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		string text = string.Empty;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("QueryTimeServerRedirectedProperties::MapToServerFileRedirectCall", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				text = SPUtility.MapToServerFileRedirect(spWebUrl, 15, documentPath, "", (Guid?)uniqueId, true, -1);
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6112004u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryTimeServerRedirectedProperties::Got ServerRedirectedUrl '{0}' for SPWebUrl '{1}' UniqueId '{2}' DocumentPath '{3}'", text, spWebUrl, uniqueId, documentPath);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (text.StartsWith("0") || text.StartsWith("1"))
			{
				return text.Substring(1);
			}
			return text;
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(6112005u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTimeServerRedirectedProperties::InvalidOperationException in MapToServerFileRedirect, likely due to missing SPWeb[.Request] object. SPWebUrl '{0}' UniqueId '{1}' DocumentPath '{2}'", spWebUrl, uniqueId, documentPath);
			throw;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(6112006u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTimeServerRedirectedProperties::Exception in MapToServerFileRedirect: {0}", ex4);
		}
		return text;
	}

	internal static bool DoesContentSupportQueryTimeServerRedirectUrls(DataRow row)
	{
		if (row == null || row.Table == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		if (row.Table.Columns.Contains("IsExternalContent") && row["IsExternalContent"] is bool)
		{
			flag = (bool)row["IsExternalContent"];
		}
		if (row.Table.Columns.Contains("FileType") && row["FileType"] is string)
		{
			string text = row["FileType"] as string;
			if (text.Equals("pdf", StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
		}
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}

	internal static List<string> EnsurePreviewProperties(QueryProperties properties)
	{
		return EnsurePreviewProperties(properties as KeywordQueryProperties);
	}

	internal static List<string> EnsurePreviewProperties(KeywordQueryProperties keywordQueryProperties)
	{
		if (keywordQueryProperties == null)
		{
			return new List<string>();
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		StringEnumerator enumerator = keywordQueryProperties.SelectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				flag = flag || current.Equals("ServerRedirectedURL", StringComparison.OrdinalIgnoreCase) || current.Equals("ServerRedirectedEmbedURL", StringComparison.OrdinalIgnoreCase) || current.Equals("ServerRedirectedPreviewURL", StringComparison.OrdinalIgnoreCase);
				flag2 = flag2 || current.Equals("SPWebUrl", StringComparison.OrdinalIgnoreCase);
				flag3 = flag3 || current.Equals("UniqueId", StringComparison.OrdinalIgnoreCase);
				flag4 = flag4 || current.Equals("Path", StringComparison.OrdinalIgnoreCase);
				flag5 = flag5 || current.Equals("FileType", StringComparison.OrdinalIgnoreCase);
				flag6 = flag6 || current.Equals("IsExternalContent", StringComparison.OrdinalIgnoreCase);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (!flag)
		{
			return new List<string>();
		}
		List<string> list = new List<string>();
		if (!flag2)
		{
			keywordQueryProperties.SelectProperties.Add("SPWebUrl");
			list.Add("SPWebUrl");
		}
		if (!flag3)
		{
			keywordQueryProperties.SelectProperties.Add("UniqueId");
			list.Add("UniqueId");
		}
		if (!flag4)
		{
			keywordQueryProperties.SelectProperties.Add("Path");
			list.Add("Path");
		}
		if (!flag5)
		{
			keywordQueryProperties.SelectProperties.Add("FileType");
			list.Add("FileType");
		}
		if (!flag6)
		{
			keywordQueryProperties.SelectProperties.Add("IsExternalContent");
			list.Add("IsExternalContent");
		}
		return list;
	}

	private static void CheckIsRankDetailQuery(QueryProperties properties)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		if (!(properties is KeywordQueryProperties keywordQueryProperties))
		{
			return;
		}
		if (keywordQueryProperties._Properties != null && keywordQueryProperties._Properties.InternalStorage != null)
		{
			keywordQueryProperties._Properties.InternalStorage.Remove("rankdetail");
			keywordQueryProperties._Properties.InternalStorage.Remove("bypasscheckadminaccess");
		}
		keywordQueryProperties._Properties["bypasscheckadminaccess"] = false;
		StringEnumerator enumerator = keywordQueryProperties.SelectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!current.Equals("rankdetail", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				keywordQueryProperties._Properties["rankdetail"] = false;
				keywordQueryProperties.RemainingDeserializationSkips = -1;
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2478242u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RankDetail query detected, checking access rights.");
				}
				if (!(properties.PartitionId != Guid.Empty))
				{
					break;
				}
				SPSite sourceSite = new SPSite(properties.SiteId);
				try
				{
					string currentUser = ((SPPrincipal)sourceSite.RootWeb.CurrentUser).LoginName;
					bool tenantAccess = false;
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						CheckTenantAdminAccess(sourceSite, currentUser, out tenantAccess);
					});
					if (tenantAccess)
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(2478243u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Tenant admin: access granted.");
						}
						keywordQueryProperties._Properties["rankdetail"] = true;
					}
					else if (CheckFlightEnabled(ExpFeatureId.ByPassPrivilegeToRetrieveRanklog))
					{
						ULS.SendTraceTag(25247777u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ByPassPrivilegeToRetrieveRanklog is lit up. Force rankdetail property to true to retrieve rank log.");
						keywordQueryProperties._Properties["rankdetail"] = true;
						keywordQueryProperties._Properties["bypasscheckadminaccess"] = true;
					}
					break;
				}
				finally
				{
					if (sourceSite != null)
					{
						((IDisposable)sourceSite).Dispose();
					}
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static void CheckTenantAdminAccess(SPSite sourceSite, string currentUser, out bool tenantAccess)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		tenantAccess = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			try
			{
				Uri uri = new Uri(sourceSite.Url);
				string[] array = uri.Host.Split('.');
				array[0] += "-admin";
				UriBuilder uriBuilder = new UriBuilder(uri.Scheme, string.Join(".", array));
				SPSite val = new SPSite(uriBuilder.Uri.ToString());
				if ((int)val.AdministrationSiteType == 1)
				{
					tenantAccess = val.RootWeb.DoesUserHavePermissions(currentUser, (SPBasePermissions)131072);
					return;
				}
			}
			catch (UriFormatException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			IEnumerator<SPSite> typedEnumerator = ((SPBaseCollection)sourceSite.SiteSubscription.Sites).GetTypedEnumerator<SPSite>();
			while (typedEnumerator.MoveNext())
			{
				SPSite current = typedEnumerator.Current;
				try
				{
					if ((int)current.AdministrationSiteType == 1 && current.RootWeb.DoesUserHavePermissions(currentUser, (SPBasePermissions)131072))
					{
						tenantAccess = true;
						break;
					}
				}
				finally
				{
					((IDisposable)current)?.Dispose();
				}
			}
		}
		finally
		{
			stopwatch.Stop();
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6136725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, $"Checking tenant admin access took {stopwatch.ElapsedMilliseconds} ms");
			}
		}
	}

	public Microsoft.Office.Server.Search.Query.PropertyInformation[] GetProperties(QueryProperties properties)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(properties, newSnapshot, out var _);
		return DoWebServiceBackedOperation("GetProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.GetProperties(properties));
	}

	public ScopeInformation[] GetScopes(QueryProperties properties)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(properties, newSnapshot, out var _);
		return DoWebServiceBackedOperation("GetScopes", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopes(properties));
	}

	public HighlightedString HighlightStringValue(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(properties, newSnapshot, out var _);
		return DoWebServiceBackedOperation("HighlightStringValue", (ISearchServiceApplication serviceApplication) => serviceApplication.HighlightStringValue(properties, strValue, fLastTermByPrefix));
	}

	public HighlightedString HighlightStringValueQuerySuggestions(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(properties, newSnapshot, out var _);
		return DoWebServiceBackedOperation("HighlightStringValueQuerySuggestions", (ISearchServiceApplication serviceApplication) => serviceApplication.HighlightStringValueQuerySuggestions(properties, strValue, fLastTermByPrefix));
	}

	public StringCollection GetQuerySuggestions(QueryProperties properties, int iNumberOfSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(properties, newSnapshot, out var _);
		return DoWebServiceBackedOperation("GetQuerySuggestions", delegate(ISearchServiceApplication serviceApplication)
		{
			QuerySuggestionResults querySuggestionsWithResults = serviceApplication.GetQuerySuggestionsWithResults(properties, iNumberOfSuggestions, 0, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms: false);
			StringCollection stringCollection = new StringCollection();
			QuerySuggestionQuery[] queries = querySuggestionsWithResults.Queries;
			for (int i = 0; i < queries.Length; i++)
			{
				stringCollection.Add(queries[i].Query);
			}
			return stringCollection;
		});
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		//IL_0107: Expected O, but got Unknown
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties((SsaOperationFlags)3, properties, newSnapshot, out var constellationLoadBalancer);
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			return imsService.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
		if (imsQueryInternalType != null)
		{
			if (properties.RemainingDeserializationSkips == 2)
			{
				properties.RemainingDeserializationSkips = 1;
			}
			try
			{
				return imsQueryInternalType.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, constellationLoadBalancer);
			}
			catch (SPException ex)
			{
				SPException innerEx = ex;
				throw new InternalQueryErrorException((Exception)(object)innerEx);
			}
		}
		return DoImsServiceBackedOperation("GetQuerySuggestionsWithResults", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms));
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		//IL_00c2: Expected O, but got Unknown
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(SsaOperationFlags.ImsOperation, properties, newSnapshot, out var constellationLoadBalancer);
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			return imsService.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters);
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
		if (imsQueryInternalType != null)
		{
			if (properties.RemainingDeserializationSkips == 2)
			{
				properties.RemainingDeserializationSkips = 1;
			}
			try
			{
				return imsQueryInternalType.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters, constellationLoadBalancer);
			}
			catch (SPException ex)
			{
				SPException innerEx = ex;
				throw new InternalQueryErrorException((Exception)(object)innerEx);
			}
		}
		return DoImsServiceBackedOperation("GetZeroTermsQuerySuggestionsWithResults", (ISearchServiceApplication serviceApplication) => serviceApplication.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters));
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		//IL_00c2: Expected O, but got Unknown
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		UpdateQueryProperties(SsaOperationFlags.ImsOperation, properties, newSnapshot, out var constellationLoadBalancer);
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			return imsService.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition);
		}
		SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
		if (imsQueryInternalType != null)
		{
			if (properties.RemainingDeserializationSkips == 2)
			{
				properties.RemainingDeserializationSkips = 1;
			}
			try
			{
				return imsQueryInternalType.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition, constellationLoadBalancer);
			}
			catch (SPException ex)
			{
				SPException innerEx = ex;
				throw new InternalQueryErrorException((Exception)(object)innerEx);
			}
		}
		return DoImsServiceBackedOperation("GetQueryCompletions", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition));
	}

	public int[] GetClickFrequenciesForUrl(string url, DateTime referenceDate)
	{
		return DoWebServiceBackedOperation("GetClickFrequenciesForUrl", (ISearchServiceApplication serviceApplication) => serviceApplication.GetClickFrequenciesForUrl(url, referenceDate));
	}

	public string[] GetTopQueryStringsForUrl(string url, int topCount)
	{
		return DoWebServiceBackedOperation("GetTopQueryStringsForUrl", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTopQueryStringsForUrl(url, topCount));
	}

	[Obsolete("RecordPageClick should be used instead.")]
	public void RecordClick(QueryInfo Info)
	{
		DoWebServiceBackedOperation("RecordClick", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RecordClick(Info);
			return 1;
		});
	}

	public void RecordPageClick(QueryLogPageClick click, QueryLogImmediacyInfo immediacy)
	{
		DoWebServiceBackedOperation("RecordPageClick", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RecordPageClick(click, immediacy);
			return 1;
		});
	}

	public SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		return DoWebServiceBackedOperation("GetSearchServiceApplicationInfo", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchServiceApplicationInfo());
	}

	public bool RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer)
	{
		return DoWebServiceBackedOperation("RecordUIQueryDone", (ISearchServiceApplication serviceApplication) => ((ISearchHealthMonitoringServiceApplication)serviceApplication)?.RecordUIQueryDoneEvent(buffer) ?? false);
	}

	public bool RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer)
	{
		return DoWebServiceBackedOperation("RecordWebPartQueryDone", (ISearchServiceApplication serviceApplication) => ((ISearchHealthMonitoringServiceApplication)serviceApplication)?.RecordWebPartQueryDoneEvent(buffer) ?? false);
	}

	public bool RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer)
	{
		return DoWebServiceBackedOperation("RecordOMQueryDone", (ISearchServiceApplication serviceApplication) => ((ISearchHealthMonitoringServiceApplication)serviceApplication)?.RecordOMQueryDoneEvent(buffer) ?? false);
	}

	public bool RecordQueryErrorEvent(QueryErrorDataBuffer buffer)
	{
		return DoWebServiceBackedOperation("RecordQueryError", (ISearchServiceApplication serviceApplication) => ((ISearchHealthMonitoringServiceApplication)serviceApplication)?.RecordQueryErrorEvent(buffer) ?? false);
	}

	public QueryHealthMonitoringSettings GetQueryHealthMonitoringSettings(string component)
	{
		return DoWebServiceBackedOperation("GetQueryHealthMonitoringSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryHealthMonitoringSettings(component));
	}

	public Dictionary<string, QueryHealthMonitoringSettings> GetQueryHealthMonitoringSettingsForComponents(string[] components)
	{
		return DoWebServiceBackedOperation("GetQueryHealthMonitoringSettingsForComponents", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryHealthMonitoringSettingsForComponents(components));
	}

	public DataTable GetListCrawlInfo(Guid tenantId, string listUrl)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		SPSite val = new SPSite(listUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPList list = val2.GetList(listUrl);
				if (!((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					ULS.SendTraceTag(1975264u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"GetListCrawlInfo: Unauthorized Access, user has no rights to call this method. Requested Url: {listUrl}, tenantId: {tenantId}");
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return DoWebServiceBackedOperation("GetListCrawlInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetListCrawlInfo(tenantId, listUrl));
	}

	public DataTable GetCrawledUrls(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		if (!tenantId.HasValue)
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			ULS.SendTraceTag(2392467u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawledUrls: Requesting access to crawl log for all tenants as {0} with query string {1} and error level {2}", current.Name, queryString, errorLevel);
			ValidateUserInProcessGroup();
		}
		ULS.SendTraceTag(23476226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledUrls: Will use the API from search proxy");
		return DoWebServiceBackedOperation("GetCrawledUrls", (ISearchServiceApplication serviceApplication) => serviceApplication.GetCrawledUrls(tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime));
	}

	public DataTable GetCrawledUrlsEx(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime, bool appOnlyRequest)
	{
		throw new NotImplementedException();
	}

	public DataTable GetCrawledUrls(SPSite site, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime)
	{
		Guid? tenantId = null;
		if (site != null)
		{
			ref Guid? reference = ref tenantId;
			reference = SPServiceApplicationUtilities.DefaultPartitionId;
			if (site.SiteSubscription != null && site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				ref Guid? reference2 = ref tenantId;
				reference2 = site.SiteSubscription.Id.Id;
			}
		}
		bool appOnlyRequest = false;
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null && current.IsAppOnlyRequest)
		{
			if (!CheckAppContentReadAccess(site.RootWeb))
			{
				ULS.SendTraceTag(17147547u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetCrawledUrls: App only request has no tenant read access");
				throw new UnauthorizedAccessException();
			}
			appOnlyRequest = true;
		}
		if (!tenantId.HasValue)
		{
			WindowsIdentity current2 = WindowsIdentity.GetCurrent();
			ULS.SendTraceTag(17105693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawledUrlsEx: Requesting access to crawl log for all tenants as {0} with query string {1} and error level {2}", current2.Name, queryString, errorLevel);
			ValidateUserInProcessGroup();
		}
		ULS.SendTraceTag(23476229u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledUrls: Will use the API from search proxy");
		return DoWebServiceBackedOperation("GetCrawledUrlsEx", appOnlyRequest, (ISearchServiceApplication serviceApplication) => serviceApplication.GetCrawledUrlsEx(tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime, appOnlyRequest));
	}

	public List<string> RemoveDocumentsFromSearchResults(Guid tenantID, List<string> urlsToRemove)
	{
		return DoWebServiceBackedOperation("RemoveDocumentsFromSearchResults", (ISearchServiceApplication serviceApplication) => serviceApplication.RemoveDocumentsFromSearchResults(tenantID, urlsToRemove));
	}

	public List<string> CheckURLsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		return DoWebServiceBackedOperation("CheckURLsToRemove", (ISearchServiceApplication serviceApplication) => serviceApplication.CheckURLsToRemove(tenantID, urlsToRemove));
	}

	public Dictionary<int, string> GetDocIDsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		return DoWebServiceBackedOperation("GetDocIDsToRemove", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDocIDsToRemove(tenantID, urlsToRemove));
	}

	public List<int> CheckIfItemsRemoved(Guid tenantID, List<int> itemsToRemove)
	{
		return DoWebServiceBackedOperation("CheckIfItemsRemoved", (ISearchServiceApplication serviceApplication) => serviceApplication.CheckIfItemsRemoved(tenantID, itemsToRemove));
	}

	public void UpdateCrawlLogPrincipal(Guid tenantId, List<string> newUsers, List<string> deletedUsers)
	{
		if ((newUsers == null || newUsers.Count == 0) && (deletedUsers == null || deletedUsers.Count == 0))
		{
			ULS.SendTraceTag(2148053u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UpdateCrawlLogPrincipal in SSAProxy: newUsers and deletedUsers is null or empty. So not updating the crawllog permissions.");
			return;
		}
		DoWebServiceBackedOperation("UpdateCrawlLogPrincipal", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateCrawlLogPrincipal(tenantId, newUsers, deletedUsers);
			return 1;
		});
	}

	public List<string> GetCrawlLogPrincipal(Guid tenantId)
	{
		return DoWebServiceBackedOperation("Principle", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.GetCrawlLogPrincipal(tenantId));
	}

	public PopularQueriesExportResults GetPopularQueries(int startQuery, int batchSize, SearchObjectOwner webOwner, SourceRecord source, DateTime timeStamp)
	{
		return DoWebServiceBackedOperation("GetPopularQueries", (ISearchServiceApplication serviceApplication) => serviceApplication.GetPopularQueries(startQuery, batchSize, webOwner, source, timeStamp));
	}

	public int ImportPopularQueries(SearchObjectOwner webOwner, SourceRecord source, List<PopularQuery> queries, int ownerVolume)
	{
		return DoWebServiceBackedOperation("ImportPopularQueries", (ISearchServiceApplication serviceApplication) => serviceApplication.ImportPopularQueries(webOwner, source, queries, ownerVolume));
	}

	public void GetMaxNumberRefinersLimits(out int warningLimit, out int errorLimit)
	{
		int tmpSoftLimit = -1;
		int tmpHardLimit = -1;
		DoWebServiceBackedOperation("GetMaxNumberRefinersLimits", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.GetMaxNumberRefinersLimits(out tmpSoftLimit, out tmpHardLimit);
			return 1;
		});
		warningLimit = tmpSoftLimit;
		errorLimit = tmpHardLimit;
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		IImsService imsService = CreateHttpImsClient(ignoreFlighting: false);
		if (imsService != null)
		{
			return imsService.GetQueryParameterSpecification(filter);
		}
		if (CheckQueryParameterSpecificationFromQueryComponent(newSnapshot, SPContext.Current))
		{
			ULS.SendTraceTag(21848867u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Retrieving query parameters specifications from IMS");
			SearchServiceApplication._ImsQueryInternalType imsQueryInternalType = CreateImsQueryInternal();
			if (imsQueryInternalType != null)
			{
				try
				{
					GetLoadBalancer(out var constellationLoadBalancer, echoLoadBalancer: false);
					return imsQueryInternalType.GetQueryParameterSpecification(filter, constellationLoadBalancer);
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(21848896u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Uncaught exception while retrieving query parameter specification from Ims", Logs.ExceptionInfo(ex3));
				}
			}
		}
		return DoWebServiceBackedOperation("GetQueryParameterSpecification", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryParameterSpecification(filter));
	}

	public List<QueryParameterSpecification> GetUpdatedQueryParameterSpecifications(List<Guid> owners, DateTime fromTimestamp)
	{
		return DoWebServiceBackedOperation("GetUpdatedQueryParameterSpecifications", (ISearchServiceApplication serviceApplication) => serviceApplication.GetUpdatedQueryParameterSpecifications(owners, fromTimestamp));
	}

	public List<int> GetSharePointContentSources()
	{
		ValidateUserInProcessGroup();
		return DoWebServiceBackedOperation("GetSharePointContentSources", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSharePointContentSources());
	}

	public List<RankingModel> GetAllRankingModels(SearchObjectOwner searchObjectOwner, bool includeDrafts)
	{
		return DoWebServiceBackedOperationRankTuner("GetAllRankingModels", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllRankingModels(searchObjectOwner, includeDrafts));
	}

	public TunableRankingModel GetTunableModelDetails(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return DoWebServiceBackedOperationRankTuner("GetTunableModelDetails", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTunableModelDetails(searchObjectOwner, modelId));
	}

	public int SetTunableModelDetails(SearchObjectOwner searchObjectOwner, TunableRankingModel trm)
	{
		return DoWebServiceBackedOperationRankTuner("SetTunableModelDetails", (ISearchServiceApplication serviceApplication) => serviceApplication.SetTunableModelDetails(searchObjectOwner, trm));
	}

	public bool IsManuallyTunableModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return DoWebServiceBackedOperationRankTuner("IsManuallyTunableModel", (ISearchServiceApplication serviceApplication) => serviceApplication.IsManuallyTunableModel(searchObjectOwner, modelId));
	}

	public int CopyModelForTuning(SearchObjectOwner searchObjectOwner, Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		return DoWebServiceBackedOperationRankTuner("CopyModelForTuning", (ISearchServiceApplication serviceApplication) => serviceApplication.CopyModelForTuning(searchObjectOwner, baseModelId, newModelId, newDraftModelId, sourceId, newModelName, restrictToLinear));
	}

	public int SaveTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		return DoWebServiceBackedOperationRankTuner("SaveTuningModel", (ISearchServiceApplication serviceApplication) => serviceApplication.SaveTuningModel(searchObjectOwner, modelId, draftModelId, modelName, restrictToLinear));
	}

	public int CreateDraftModelForTuning(SearchObjectOwner searchObjectOwner, Guid modelId, Guid newDraftModelId, bool restrictToLinear)
	{
		return DoWebServiceBackedOperationRankTuner("CreateDraftModelForTuning", (ISearchServiceApplication serviceApplication) => serviceApplication.CreateDraftModelForTuning(searchObjectOwner, modelId, newDraftModelId, restrictToLinear));
	}

	public int DeleteDraftTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return DoWebServiceBackedOperationRankTuner("DeleteDraftTuningModel", (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteDraftTuningModel(searchObjectOwner, modelId));
	}

	public int BeginTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId)
	{
		return DoWebServiceBackedOperationRankTuner("BeginTuningSession", (ISearchServiceApplication serviceApplication) => serviceApplication.BeginTuningSession(searchObjectOwner, draftModelId));
	}

	public bool VerifyTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId, int sessionId)
	{
		return DoWebServiceBackedOperationRankTuner("VerifyTuningSession", (ISearchServiceApplication serviceApplication) => serviceApplication.VerifyTuningSession(searchObjectOwner, draftModelId, sessionId));
	}

	public int DeleteTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return DoWebServiceBackedOperationRankTuner("DeleteTuningModel", (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteTuningModel(searchObjectOwner, modelId));
	}

	public int CreateOrUpdateQuerySet(SearchObjectOwner searchObjectOwner, int querySetId, string querySetName, Guid modelId)
	{
		return DoWebServiceBackedOperationRankTuner("CreateOrUpdateQuerySet", (ISearchServiceApplication serviceApplication) => serviceApplication.CreateOrUpdateQuerySet(searchObjectOwner, querySetId, querySetName, modelId));
	}

	public int DeleteQuerySet(SearchObjectOwner searchObjectOwner, int querySetId)
	{
		return DoWebServiceBackedOperationRankTuner("DeleteQuerySet", (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteQuerySet(searchObjectOwner, querySetId));
	}

	public List<QuerySet> GetAllQuerySets(SearchObjectOwner searchObjectOwner, Guid rankingModelId)
	{
		return DoWebServiceBackedOperationRankTuner("GetAllQuerySets", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllQuerySets(searchObjectOwner, rankingModelId));
	}

	public List<StaticFeature> TunableStaticFeaturesInDB(SearchObjectOwner searchObjectOwner, bool includeExotic)
	{
		return DoWebServiceBackedOperationRankTuner("TunableStaticFeaturesInDB", (ISearchServiceApplication serviceApplication) => serviceApplication.TunableStaticFeaturesInDB(searchObjectOwner, includeExotic));
	}

	public List<DynamicFeature> TunableDynamicFeaturesInDB(SearchObjectOwner searchObjectOwner, bool includeExotic)
	{
		return DoWebServiceBackedOperationRankTuner("TunableDynamicFeaturesInDB", (ISearchServiceApplication serviceApplication) => serviceApplication.TunableDynamicFeaturesInDB(searchObjectOwner, includeExotic));
	}

	public Dictionary<int, string> PidToFriendlyNameMap(SearchObjectOwner searchObjectOwner)
	{
		return DoWebServiceBackedOperationRankTuner("PidToFriendlyNameMap", (ISearchServiceApplication serviceApplication) => serviceApplication.PidToFriendlyNameMap(searchObjectOwner));
	}

	public Dictionary<string, int> FriendlyNameToPidMap(SearchObjectOwner searchObjectOwner)
	{
		return DoWebServiceBackedOperationRankTuner("FriendlyNameToPidMap", (ISearchServiceApplication serviceApplication) => serviceApplication.FriendlyNameToPidMap(searchObjectOwner));
	}

	public List<StaticFeature> TunableStaticFeaturesInModel(SearchObjectOwner searchObjectOwner, Guid modelId, bool restrictToLinear)
	{
		return DoWebServiceBackedOperationRankTuner("TunableStaticFeaturesInModel", (ISearchServiceApplication serviceApplication) => serviceApplication.TunableStaticFeaturesInModel(searchObjectOwner, modelId, restrictToLinear));
	}

	public List<DynamicFeature> TunableDynamicFeaturesInModel(SearchObjectOwner searchObjectOwner, Guid modelId, bool restrictToLinear)
	{
		return DoWebServiceBackedOperationRankTuner("TunableDynamicFeaturesInModel", (ISearchServiceApplication serviceApplication) => serviceApplication.TunableDynamicFeaturesInModel(searchObjectOwner, modelId, restrictToLinear));
	}

	public List<TuningQuery> SampleQueriesForTuning(SearchObjectOwner searchObjectOwner, QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		return DoWebServiceBackedOperationRankTuner("SampleQueriesForTuning", (ISearchServiceApplication serviceApplication) => serviceApplication.SampleQueriesForTuning(searchObjectOwner, samplingMethod, numQueries, sourceId));
	}

	public List<TuningQuery> GetQueriesInQuerySet(SearchObjectOwner searchObjectOwner, int querySetId)
	{
		return DoWebServiceBackedOperationRankTuner("GetQueriesInQuerySet", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueriesInQuerySet(searchObjectOwner, querySetId));
	}

	public int AddQueryToQuerySet(SearchObjectOwner searchObjectOwner, int querySetId, string userQuery)
	{
		return DoWebServiceBackedOperationRankTuner("AddQueryToQuerySet", (ISearchServiceApplication serviceApplication) => serviceApplication.AddQueryToQuerySet(searchObjectOwner, querySetId, userQuery));
	}

	public int DeleteQueryFromSet(SearchObjectOwner searchObjectOwner, int querySetId, string userQuery)
	{
		return DoWebServiceBackedOperationRankTuner("DeleteQueryFromSet", (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteQueryFromSet(searchObjectOwner, querySetId, userQuery));
	}

	public int AddTuningDocument(SearchObjectOwner searchObjectOwner, string Url)
	{
		return DoWebServiceBackedOperationRankTuner("AddTuningDocument", (ISearchServiceApplication serviceApplication) => serviceApplication.AddTuningDocument(searchObjectOwner, Url));
	}

	public int AddSingleJudgementForQuery(SearchObjectOwner searchObjectOwner, string userQuery, string Url, short LabelId)
	{
		return DoWebServiceBackedOperationRankTuner("AddSingleJudgementForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.AddSingleJudgementForQuery(searchObjectOwner, userQuery, Url, LabelId));
	}

	public int AddSingleJudgementForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, int DocId, short LabelId)
	{
		return DoWebServiceBackedOperationRankTuner("AddSingleJudgementForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.AddSingleJudgementForTuningQuery(searchObjectOwner, QueryId, DocId, LabelId));
	}

	public int AddJudgementsForQuery(SearchObjectOwner searchObjectOwner, TuningQuery queryWithJudgements)
	{
		return DoWebServiceBackedOperationRankTuner("AddJudgementsForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.AddJudgementsForQuery(searchObjectOwner, queryWithJudgements));
	}

	public List<JudgedDocument> GetJudgementsForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return DoWebServiceBackedOperationRankTuner("GetJudgementsForTuningQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.GetJudgementsForTuningQuery(searchObjectOwner, QueryId));
	}

	public List<JudgedDocument> GetJudgementsForQuery(SearchObjectOwner searchObjectOwner, string query)
	{
		return DoWebServiceBackedOperationRankTuner("GetJudgementsForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.GetJudgementsForQuery(searchObjectOwner, query));
	}

	public Dictionary<int, double> GetAggregateMetricsForModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, DisplayMetrics MetricType)
	{
		return DoWebServiceBackedOperationRankTuner("GetAggregateMetricsForModel", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAggregateMetricsForModel(searchObjectOwner, rankingModelId, MetricType));
	}

	public Dictionary<int, double> GetQueryLevelMetricsForModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, int QuerySetId, DisplayMetrics MetricType)
	{
		return DoWebServiceBackedOperationRankTuner("GetQueryLevelMetricsForModel", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryLevelMetricsForModel(searchObjectOwner, rankingModelId, QuerySetId, MetricType));
	}

	public int LogEvaluation(SearchObjectOwner searchObjectOwner, Guid ModelId, int QueryId, DisplayMetrics MetricType, double Value)
	{
		return DoWebServiceBackedOperationRankTuner("LogEvaluation", (ISearchServiceApplication serviceApplication) => serviceApplication.LogEvaluation(searchObjectOwner, ModelId, QueryId, MetricType, Value));
	}

	public int LogEvaluationRun(SearchObjectOwner searchObjectOwner, Guid ModelId, int QuerySetId, DisplayMetrics MetricType, double Value)
	{
		return DoWebServiceBackedOperationRankTuner("LogEvaluationRun", (ISearchServiceApplication serviceApplication) => serviceApplication.LogEvaluationRun(searchObjectOwner, ModelId, QuerySetId, MetricType, Value));
	}

	public int CreateModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		return DoWebServiceBackedOperationRankTuner("CreateModel", (ISearchServiceApplication serviceApplication) => serviceApplication.CreateModel(searchObjectOwner, rankingModelId, modelSource, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight));
	}

	public Features SetupRequiredTuningFeatures(SearchObjectOwner searchObjectOwner, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		return DoWebServiceBackedOperationRankTuner("SetupRequiredTuningFeatures", (ISearchServiceApplication serviceApplication) => serviceApplication.SetupRequiredTuningFeatures(searchObjectOwner, staticFeatures, dynamicFeatures));
	}

	public Features GetFeaturesFromDB(SearchObjectOwner searchObjectOwner)
	{
		return DoWebServiceBackedOperationRankTuner("GetFeaturesFromDB", (ISearchServiceApplication serviceApplication) => serviceApplication.GetFeaturesFromDB(searchObjectOwner));
	}

	public Fields GetFieldsFromDB(SearchObjectOwner searchObjectOwner)
	{
		return DoWebServiceBackedOperationRankTuner("GetFieldsFromDB", (ISearchServiceApplication serviceApplication) => serviceApplication.GetFieldsFromDB(searchObjectOwner));
	}

	public int LogFeatureVectorForQDoc(SearchObjectOwner searchObjectOwner, int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		return DoWebServiceBackedOperationRankTuner("LogFeatureVectorForQDoc", (ISearchServiceApplication serviceApplication) => serviceApplication.LogFeatureVectorForQDoc(searchObjectOwner, QueryId, DocId, rankLogXML, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted));
	}

	public Dictionary<int, double> GetStaticFeaturesForDoc(SearchObjectOwner searchObjectOwner, int DocId)
	{
		return DoWebServiceBackedOperationRankTuner("GetStaticFeaturesForDoc", (ISearchServiceApplication serviceApplication) => serviceApplication.GetStaticFeaturesForDoc(searchObjectOwner, DocId));
	}

	public Dictionary<int, double> GetDynamicFeaturesForQDoc(SearchObjectOwner searchObjectOwner, int QueryId, int DocId)
	{
		return DoWebServiceBackedOperationRankTuner("GetDynamicFeaturesForQDoc", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDynamicFeaturesForQDoc(searchObjectOwner, QueryId, DocId));
	}

	public Fields SetupRequiredTuningFields(SearchObjectOwner searchObjectOwner, List<DynamicFeature> dynamicFeatures)
	{
		return DoWebServiceBackedOperationRankTuner("SetupRequiredTuningFields", (ISearchServiceApplication serviceApplication) => serviceApplication.SetupRequiredTuningFields(searchObjectOwner, dynamicFeatures));
	}

	public int GetIdForContextKey(SearchObjectOwner searchObjectOwner, string ContextName)
	{
		return DoWebServiceBackedOperationRankTuner("GetIdForContextKey", (ISearchServiceApplication serviceApplication) => serviceApplication.GetIdForContextKey(searchObjectOwner, ContextName));
	}

	public int AddContextValueFromIdForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, int ContextId, string ContextVal)
	{
		return DoWebServiceBackedOperationRankTuner("AddContextValueFromIdForTuningQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.AddContextValueFromIdForTuningQuery(searchObjectOwner, QueryId, ContextId, ContextVal));
	}

	public int AddContextValueFromKeyForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, string ContextKey, string ContextVal)
	{
		return DoWebServiceBackedOperationRankTuner("AddContextValueFromKeyForTuningQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.AddContextValueFromKeyForTuningQuery(searchObjectOwner, QueryId, ContextKey, ContextVal));
	}

	public List<TuningQueryContext> GetContextValuesForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return DoWebServiceBackedOperationRankTuner("GetContextValuesForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.GetContextValuesForTuningQuery(searchObjectOwner, QueryId));
	}

	public List<TuningQueryContext> PickContextValuesForQuery(SearchObjectOwner searchObjectOwner, string UserQuery)
	{
		return DoWebServiceBackedOperationRankTuner("PickContextValuesForQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.PickContextValuesForQuery(searchObjectOwner, UserQuery));
	}

	public TuningQuery GetTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return DoWebServiceBackedOperationRankTuner("GetTuningQuery", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTuningQuery(searchObjectOwner, QueryId));
	}

	public JudgedDocument GetTuningDocument(SearchObjectOwner searchObjectOwner, int DocId)
	{
		return DoWebServiceBackedOperationRankTuner("GetTuningDocument", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTuningDocument(searchObjectOwner, DocId));
	}

	public QuerySet AddSetForClicksOnHeadQueries(SearchObjectOwner searchObjectOwner, Guid rankingModelId, Guid sourceId)
	{
		return DoWebServiceBackedOperationRankTuner("AddSetForClicksOnHeadQueries", (ISearchServiceApplication serviceApplication) => serviceApplication.AddSetForClicksOnHeadQueries(searchObjectOwner, rankingModelId, sourceId));
	}

	public QueryRuleCollection GetQueryRules(SearchObjectFilter queryRuleFilter)
	{
		return DoWebServiceBackedOperation("GetQueryRules", delegate(ISearchServiceApplication serviceApplication)
		{
			QueryRuleCollection queryRules = serviceApplication.GetQueryRules(queryRuleFilter);
			AdjustQueryRuleCollection(queryRuleFilter, queryRules);
			return queryRules;
		});
	}

	public QueryRuleCollection GetQueryRulesBatched(SearchObjectFilter queryRuleFilter, int batchSize, int start, out int totalRules)
	{
		int totalRulesReturnValue = 0;
		QueryRuleCollection result = DoWebServiceBackedOperation("GetQueryRulesBatched", delegate(ISearchServiceApplication serviceApplication)
		{
			QueryRuleCollection queryRulesBatched = serviceApplication.GetQueryRulesBatched(queryRuleFilter, batchSize, start, out totalRulesReturnValue);
			AdjustQueryRuleCollection(queryRuleFilter, queryRulesBatched);
			return queryRulesBatched;
		});
		totalRules = totalRulesReturnValue;
		return result;
	}

	private void AdjustQueryRuleCollection(SearchObjectFilter queryRuleFilter, QueryRuleCollection queryRuleCollection)
	{
		if (queryRuleCollection == null)
		{
			return;
		}
		queryRuleCollection.IsReadOnly = queryRuleFilter.IncludeLowerLevels;
		queryRuleCollection.Manager = this;
		foreach (QueryRule item in queryRuleCollection)
		{
			item.Manager = this;
			item.ReparentChildren();
		}
	}

	public void RemoveQueryRule(QueryRule queryRule)
	{
		DoWebServiceBackedOperation("RemoveQueryRule", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveQueryRule(queryRule);
			return 1;
		});
	}

	public void UpdateQueryRuleActiveStatus(QueryRule queryRule)
	{
		DoWebServiceBackedOperation("UpdateQueryRuleActiveStatus", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateQueryRuleActiveStatus(queryRule);
			return 1;
		});
	}

	public void CommitQueryRule(ref QueryRule queryRule)
	{
		QueryRule queryRuleTmp = queryRule;
		DoWebServiceBackedOperation("CommitQueryRule", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.CommitQueryRule(ref queryRuleTmp);
			return 1;
		});
		queryRule = queryRuleTmp;
	}

	public void CommitQueryRuleGroup(ref QueryRuleGroup queryRuleGroup)
	{
		QueryRuleGroup queryRuleGroupTmp = queryRuleGroup;
		DoWebServiceBackedOperation("CommitQueryRuleGroup", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.CommitQueryRuleGroup(ref queryRuleGroupTmp);
			return 1;
		});
		queryRuleGroup = queryRuleGroupTmp;
	}

	public void RemoveQueryRuleGroup(QueryRuleGroup queryRuleGroup)
	{
		DoWebServiceBackedOperation("RemoveQueryRuleGroup", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveQueryRuleGroup(queryRuleGroup);
			return 1;
		});
	}

	public QueryRuleGroupCollection GetQueryRuleGroups(SearchObjectFilter queryRuleGroupFilter)
	{
		return DoWebServiceBackedOperation("GetQueryRuleGroups", delegate(ISearchServiceApplication serviceApplication)
		{
			QueryRuleGroupCollection queryRuleGroups = serviceApplication.GetQueryRuleGroups(queryRuleGroupFilter);
			AdjustQueryRuleGroupCollection(queryRuleGroupFilter, queryRuleGroups);
			return queryRuleGroups;
		});
	}

	public QueryRuleGroupCollection GetQueryRuleGroupsBatched(SearchObjectFilter queryRuleGroupFilter, int batchSize, int start, out int totalRuleGroups)
	{
		int totalRuleGroupsReturnValue = 0;
		QueryRuleGroupCollection result = DoWebServiceBackedOperation("GetQueryRuleGroupsBatched", delegate(ISearchServiceApplication serviceApplication)
		{
			QueryRuleGroupCollection queryRuleGroupsBatched = serviceApplication.GetQueryRuleGroupsBatched(queryRuleGroupFilter, batchSize, start, out totalRuleGroupsReturnValue);
			AdjustQueryRuleGroupCollection(queryRuleGroupFilter, queryRuleGroupsBatched);
			return queryRuleGroupsBatched;
		});
		totalRuleGroups = totalRuleGroupsReturnValue;
		return result;
	}

	private void AdjustQueryRuleGroupCollection(SearchObjectFilter queryRuleGroupFilter, QueryRuleGroupCollection queryRuleGroupCollection)
	{
		if (queryRuleGroupCollection == null)
		{
			return;
		}
		queryRuleGroupCollection.IsReadOnly = queryRuleGroupFilter.IncludeLowerLevels;
		queryRuleGroupCollection.Manager = this;
		foreach (QueryRuleGroup item in queryRuleGroupCollection)
		{
			item.Manager = this;
			item.ReparentChildren();
		}
	}

	public Microsoft.Office.Server.Search.Query.Rules.BestBetCollection GetBestBets(SearchObjectFilter bestBetFilter)
	{
		return DoWebServiceBackedOperation("GetBestBets", delegate(ISearchServiceApplication serviceApplication)
		{
			Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets = serviceApplication.GetBestBets(bestBetFilter);
			bestBets.Manager = this;
			foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet item in bestBets)
			{
				item.Manager = this;
			}
			return bestBets;
		});
	}

	public void RemoveBestBet(Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		DoWebServiceBackedOperation("RemoveBestBet", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveBestBet(bestBet);
			return 1;
		});
	}

	public void CommitBestBet(ref Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		Microsoft.Office.Server.Search.Query.Rules.BestBet bestBetpTmp = bestBet;
		DoWebServiceBackedOperation("CommitBestBet", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.CommitBestBet(ref bestBetpTmp);
			return 1;
		});
		bestBet = bestBetpTmp;
	}

	public UserSegmentCollection GetUserSegments(SearchObjectFilter userSegmentFilter)
	{
		return DoWebServiceBackedOperation("GetUserSegments", delegate(ISearchServiceApplication serviceApplication)
		{
			UserSegmentCollection userSegments = serviceApplication.GetUserSegments(userSegmentFilter);
			userSegments.Manager = this;
			foreach (UserSegment item in userSegments)
			{
				item.Manager = this;
			}
			return userSegments;
		});
	}

	public void RemoveUserSegment(UserSegment userSegment)
	{
		DoWebServiceBackedOperation("RemoveUserSegment", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveUserSegment(userSegment);
			return 1;
		});
	}

	public void CommitUserSegment(ref UserSegment userSegment)
	{
		UserSegment userSegmentTmp = userSegment;
		DoWebServiceBackedOperation("CommitUserSegment", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.CommitUserSegment(ref userSegmentTmp);
			return 1;
		});
		userSegment = userSegmentTmp;
	}

	public IEnumerable<string> GetExistingResultTableTypes(SearchObjectFilter queryRuleFilter)
	{
		return DoWebServiceBackedOperation("GetExistingResultTableTypes", (ISearchServiceApplication serviceApplication) => serviceApplication.GetExistingResultTableTypes(queryRuleFilter));
	}

	public void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters)
	{
		DoWebServiceBackedOperation("ImportQueryConfiguration", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ImportQueryConfiguration(owningScope, package, queryTemplateParameters);
			return 0;
		});
	}

	public void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		DoWebServiceBackedOperation("ImportQueryConfiguration", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			if (isFullTenantImport)
			{
				serviceApplication.ImportQueryConfigurationFull(owningScope, package, queryTemplateParameters, isFullTenantImport: true);
			}
			else
			{
				serviceApplication.ImportQueryConfiguration(owningScope, package, queryTemplateParameters);
			}
			return 0;
		});
	}

	public void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package)
	{
		DoWebServiceBackedOperation("DeleteQueryConfiguration", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteQueryConfiguration(owningScope, package);
			return 0;
		});
	}

	public void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage)
	{
		SearchQueryConfigurationSettings package = null;
		DoWebServiceBackedOperation("ExportQueryConfiguration", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ExportQueryConfiguration(owningScope, out package);
			return 0;
		});
		outPackage = package;
	}

	public bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize)
	{
		SearchQueryConfigurationSettings package = null;
		bool result = DoWebServiceBackedOperation("ExportQueryConfigurationChunk", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ExportQueryConfigurationChunk(owningScope, out package, chunkNo, chunkSize));
		outPackage = package;
		return result;
	}

	public List<ManagedPropertyInfo> GetManagedProperties()
	{
		return new List<ManagedPropertyInfo>(GetManagedProperties(null, 0, null));
	}

	public List<string> GetContentSourceNames()
	{
		return DoWebServiceBackedOperation("GetContentSourceNames", (ISearchServiceApplication serviceApplication) => serviceApplication.GetContentSourceNames());
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases)
	{
		if (owner != null)
		{
			accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		}
		ManagedPropertyInfoCollection managedPropertyInfoCollection = new ManagedPropertyInfoCollection();
		string lastPropertyName = null;
		ManagedPropertyInfoCollection managedPropertyInfoCollection2;
		do
		{
			managedPropertyInfoCollection2 = DoWebServiceBackedOperation("QueryManagedProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.QueryManagedProperties(filterString, 500, lastPropertyName, forward: true, includeMappedCrawledPropertiesNum, useFilterOnAliases, owner));
			managedPropertyInfoCollection.AddRange(managedPropertyInfoCollection2);
			lastPropertyName = managedPropertyInfoCollection2.LastItemName;
		}
		while (managedPropertyInfoCollection2.Count() == 500);
		managedPropertyInfoCollection.TotalCount = managedPropertyInfoCollection.Count();
		return managedPropertyInfoCollection;
	}

	public ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, SearchObjectOwner owner)
	{
		if (owner != null)
		{
			accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		}
		return DoWebServiceBackedOperation("QueryManagedProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.QueryManagedProperties(filterString, count, lastPropertyName, forward, includeMappedCrawledPropertiesNum, useFilterOnAliases, owner));
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner)
	{
		return GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases: false);
	}

	public ManagedPropertyInfoCollection GetManagedProperties(SearchObjectOwner owner, bool refinableManagedProperties)
	{
		if (owner != null)
		{
			accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		}
		return DoWebServiceBackedOperation("GetManagedProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.GetManagedProperties(owner, refinableManagedProperties));
	}

	public ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("CreateManagedProperty", (ISearchServiceApplication serviceApplication) => serviceApplication.CreateManagedProperty(managedPropertyName, type, owner));
	}

	public ManagedPropertyInfo GetManagedProperty(string managedPropertyName, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetManagedProperty", (ISearchServiceApplication serviceApplication) => serviceApplication.GetManagedProperty(managedPropertyName, owner));
	}

	public ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedProperty, IEnumerable<MappingInfo> mappingCollection, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("SetManagedPropertyMappings", (ISearchServiceApplication serviceApplication) => serviceApplication.SetManagedPropertyMappings(managedProperty, mappingCollection, owner));
	}

	public string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetManagedPropertyAliases", (ISearchServiceApplication serviceApplication) => serviceApplication.GetManagedPropertyAliases(managedProperty, owner));
	}

	public void SetManagedPropertyAliases(ManagedPropertyInfo managedProperty, string[] aliases, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		DoWebServiceBackedOperation("SetManagedPropertyAliases", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetManagedPropertyAliases(managedProperty, aliases, owner);
			return 1;
		});
	}

	public List<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetManagedPropertyMappings", (ISearchServiceApplication serviceApplication) => serviceApplication.GetManagedPropertyMappings(managedProperty, owner));
	}

	public void DeleteManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		DoWebServiceBackedOperation("DeleteManagedProperty", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteManagedProperty(managedProperty, owner);
			return 1;
		});
	}

	public ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("UpdateManagedProperty", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateManagedProperty(managedProperty, owner));
	}

	public CategoryInfoCollection GetAllCategories(SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetAllCategories", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllCategories(owner));
	}

	public List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findString, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("QueryCrawledProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.QueryCrawledProperties(category, findString, count, lastPropset, lastPropertyName, forward, includeManagedMappedProperties, owner));
	}

	public void DeleteCategory(CategoryInfo category, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		DoWebServiceBackedOperation("DeleteCategory", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteCategory(category, owner);
			return 1;
		});
	}

	public CategoryInfo UpdateCategory(string categoryName, CategoryInfo category, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("UpdateCategory", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateCategory(categoryName, category, owner));
	}

	public void DeleteUnmappedProperties(CategoryInfo category, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		DoWebServiceBackedOperation("DeleteUnmappedProperties", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteUnmappedProperties(category, owner);
			return 1;
		});
	}

	public List<CrawledPropertyInfo> GetAllCrawledProperties(string filterString, string categoryName, int numManagedPropertyMapping, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetAllCrawledProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllCrawledProperties(filterString, categoryName, numManagedPropertyMapping, owner));
	}

	public CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("UpdateCrawledProperty", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateCrawledProperty(crawledProperty, owner));
	}

	public List<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetMappedCrawledProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.GetMappedCrawledProperties(managedProperty, owner));
	}

	public CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetCrawledProperty", (ISearchServiceApplication serviceApplication) => serviceApplication.GetCrawledProperty(propertySet, name, includeNumSamples, includeManagedMappedProperties, owner));
	}

	public CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCrawledProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("PromoteImplicitCrawledProperty", (ISearchServiceApplication ssa) => ssa.PromoteImplicitCrawledProperty(implicitCrawledProperty, owner));
	}

	public ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetMappedManagedProperties", (ISearchServiceApplication serviceApplication) => serviceApplication.GetMappedManagedProperties(crawledProperty, owner));
	}

	public SearchSchemaConfigurationSettings ExportSchema(SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("Export", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ExportSchema(owner));
	}

	public IEnumerable<string> ImportSchema(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("Import", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ImportSchema(owner, importSchema));
	}

	public IEnumerable<string> ImportSchemaWithRestrictions(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("ImportSchemaWithRestrictions", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ImportSchemaWithRestrictions(owner, importSchema));
	}

	public IEnumerable<string> ImportSchemaMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("ImportSchemaMigration", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ImportSchemaMigration(owner, importSchema, isTenantMove));
	}

	public IEnumerable<string> ImportSchemaWithRestrictionsMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return DoWebServiceBackedOperation("ImportSchemaWithRestrictionsMigration", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.ImportSchemaWithRestrictionsMigration(owner, importSchema, isTenantMove));
	}

	public AliasInfoCollection GetAllAliases(SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetAllAliases", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllAliases(owner));
	}

	public IEnumerable<string> GetAllFullTextIndexes(SearchObjectOwner owner)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return DoWebServiceBackedOperation("GetAllFullTextIndexes", (ISearchServiceApplication ssa) => ssa.GetAllFullTextIndexes(owner));
	}

	public int GetPropertyQueryRuleCount(string propertyName, string propertyValue)
	{
		return DoWebServiceBackedOperation("GetPropertyQueryRuleCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetPropertyQueryRuleCount(propertyName, propertyValue));
	}

	public int GetUrlRuleCount(string matchString)
	{
		return DoWebServiceBackedOperation("GetUrlRuleCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetUrlRuleCount(matchString));
	}

	public int GetScopeRowCount(string scopeName, Guid consumerId)
	{
		return DoWebServiceBackedOperation("GetScopeRowCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopeRowCount(scopeName, consumerId));
	}

	public List<string> GetConsumers()
	{
		return DoWebServiceBackedOperation("GetConsumers", (ISearchServiceApplication serviceApplication) => serviceApplication.GetConsumers());
	}

	public string GetSearchApplicationDisplayName()
	{
		return DoWebServiceBackedOperation("GetSearchApplicationDisplayName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchApplicationDisplayName());
	}

	public string GetSearchAlertNotificationFormat()
	{
		return DoWebServiceBackedOperation("GetSearchAlertNotificationFormat", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchAlertNotificationFormat());
	}

	public AlertManagerInfo GetSearchAlertManagerInfo()
	{
		return DoWebServiceBackedOperation("GetSearchAlertManagerInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchAlertManagerInfo());
	}

	public int AddConsumer(string consumerName)
	{
		return DoWebServiceBackedOperation("AddConsumer", (ISearchServiceApplication serviceApplication) => serviceApplication.AddConsumer(consumerName));
	}

	public void DeleteConsumer(string consumerName)
	{
		DoWebServiceBackedOperation("DeleteConsumer", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteConsumer(consumerName);
			return 1;
		});
	}

	public ScopesManagerInfo GetScopesManagerInfo()
	{
		return DoWebServiceBackedOperation("GetScopesManagerInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopesManagerInfo());
	}

	public VolatileScopesManagerInfo GetVolatileScopesManagerInfo()
	{
		return DoWebServiceBackedOperation("GetVolatileScopesManagerInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetVolatileScopesManagerInfo());
	}

	public void SetScopesManagerInfo(ScopesManagerInfo scopesManagerInfo)
	{
		DoWebServiceBackedOperation("SetScopesManagerInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetScopesManagerInfo(scopesManagerInfo);
			return 1;
		});
	}

	public void StartScopesCompilation()
	{
		DoWebServiceBackedOperation("StartScopesCompilation", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.StartScopesCompilation();
			return 1;
		});
	}

	public int GetScopesCount()
	{
		return DoWebServiceBackedOperation("GetScopesCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopesCount());
	}

	public int GetVisibleScopesCount()
	{
		return DoWebServiceBackedOperation("GetVisibleScopesCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetVisibleScopesCount());
	}

	public List<ScopeInfo> GetScopesInfo()
	{
		return DoWebServiceBackedOperation("GetScopesInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopesInfo());
	}

	public List<ScopeInfo> GetScopesForConsumer(string consumerName)
	{
		return DoWebServiceBackedOperation("GetScopesForConsumer", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopesForConsumer(consumerName));
	}

	public List<ScopeInfo> GetUnusedScopesForConsumer(string consumerName)
	{
		return DoWebServiceBackedOperation("GetUnusedScopesForConsumer", (ISearchServiceApplication serviceApplication) => serviceApplication.GetUnusedScopesForConsumer(consumerName));
	}

	public int GetScopeIDFromName(string consumerName, string name)
	{
		return DoWebServiceBackedOperation("GetScopeIDFromName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopeIDFromName(consumerName, name));
	}

	public int GetDisplayGroupsCount()
	{
		return DoWebServiceBackedOperation("GetDisplayGroupsCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupsCount());
	}

	public List<DisplayGroupInfo> GetDisplayGroupsInfo()
	{
		return DoWebServiceBackedOperation("GetDisplayGroupsInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupsInfo());
	}

	public List<DisplayGroupInfo> GetDisplayGroupsForConsumer(string consumerName)
	{
		return DoWebServiceBackedOperation("GetDisplayGroupsForConsumer", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupsForConsumer(consumerName));
	}

	public int GetDisplayGroupIDFromName(string consumerName, string name)
	{
		return DoWebServiceBackedOperation("GetDisplayGroupIDFromName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupIDFromName(consumerName, name));
	}

	public int AddScope(ScopeInfo scopeInfo, out int statusCode)
	{
		int l_statusCode = 0;
		int result = DoWebServiceBackedOperation("AddScope", (ISearchServiceApplication serviceApplication) => serviceApplication.AddScope(scopeInfo, out l_statusCode));
		statusCode = l_statusCode;
		return result;
	}

	public void DropScope(int scopeId)
	{
		DoWebServiceBackedOperation("DropScope", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DropScope(scopeId);
			return 1;
		});
	}

	public List<int> GetContainingDisplayGroups(int scopeId)
	{
		return DoWebServiceBackedOperation("GetContainingDisplayGroups", (ISearchServiceApplication serviceApplication) => serviceApplication.GetContainingDisplayGroups(scopeId));
	}

	public ScopeInfo GetScopeInfo(int scopeId)
	{
		return DoWebServiceBackedOperation("GetScopeInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetScopeInfo(scopeId));
	}

	public ScopeInfo GetVolatileScopeInfo(int scopeId)
	{
		return DoWebServiceBackedOperation("GetVolatileScopeInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetVolatileScopeInfo(scopeId));
	}

	public void SetScopeInfo(ScopeInfo scopeInfo)
	{
		DoWebServiceBackedOperation("SetScopeInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetScopeInfo(scopeInfo);
			return 1;
		});
	}

	public int GetRulesCount(int scopeId, out int statusCode)
	{
		int l_statusCode = 0;
		int result = DoWebServiceBackedOperation("GetRulesCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRulesCount(scopeId, out l_statusCode));
		statusCode = l_statusCode;
		return result;
	}

	public List<RuleInfo> GetRulesInfo(int scopeId, out int statusCode)
	{
		int l_statusCode = 0;
		List<RuleInfo> result = DoWebServiceBackedOperation("GetRulesInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRulesInfo(scopeId, out l_statusCode));
		statusCode = l_statusCode;
		return result;
	}

	public int AddRule(RuleInfo ruleInfo, int scopeId)
	{
		return DoWebServiceBackedOperation("AddRule", (ISearchServiceApplication serviceApplication) => serviceApplication.AddRule(ruleInfo, scopeId));
	}

	public void DropRule(int ruleId)
	{
		DoWebServiceBackedOperation("DropRule", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DropRule(ruleId);
			return 1;
		});
	}

	public RuleInfo GetRuleInfo(int ruleId)
	{
		return DoWebServiceBackedOperation("GetRuleInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRuleInfo(ruleId));
	}

	public void SetRuleInfo(RuleInfo ruleInfo)
	{
		DoWebServiceBackedOperation("SetRuleInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetRuleInfo(ruleInfo);
			return 1;
		});
	}

	public int AddDisplayGroup(DisplayGroupInfo displayGroupInfo, out int statusCode)
	{
		int l_statusCode = 0;
		int result = DoWebServiceBackedOperation("AddDisplayGroup", (ISearchServiceApplication serviceApplication) => serviceApplication.AddDisplayGroup(displayGroupInfo, out l_statusCode));
		statusCode = l_statusCode;
		return result;
	}

	public void DropDisplayGroup(int displayGroupId)
	{
		DoWebServiceBackedOperation("DropDisplayGroup", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DropDisplayGroup(displayGroupId);
			return 1;
		});
	}

	public DisplayGroupInfo GetDisplayGroupInfo(int displayGroupId)
	{
		return DoWebServiceBackedOperation("GetDisplayGroupInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupInfo(displayGroupId));
	}

	public void SetDisplayGroupInfo(DisplayGroupInfo displayGroupInfo)
	{
		DoWebServiceBackedOperation("SetDisplayGroupInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetDisplayGroupInfo(displayGroupInfo);
			return 1;
		});
	}

	public List<int> GetDisplayGroupListInfo(int displayGroupId)
	{
		return DoWebServiceBackedOperation("GetDisplayGroupListInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDisplayGroupListInfo(displayGroupId));
	}

	public void SetDisplayGroupListInfo(int displayGroupId, List<int> scopeIds)
	{
		DoWebServiceBackedOperation("SetDisplayGroupListInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetDisplayGroupListInfo(displayGroupId, scopeIds);
			return 1;
		});
	}

	public List<string> GetChangedConsumers(ref long lastChangeTimeStamp)
	{
		long l_lastChangeTimeStamp = lastChangeTimeStamp;
		List<string> result = DoWebServiceBackedOperation("GetChangedConsumers", (ISearchServiceApplication serviceApplication) => serviceApplication.GetChangedConsumers(ref l_lastChangeTimeStamp));
		lastChangeTimeStamp = l_lastChangeTimeStamp;
		return result;
	}

	public ConsumerInfo GetConsumerInformation(string consumerName)
	{
		return DoWebServiceBackedOperation("GetConsumerInformation", (ISearchServiceApplication serviceApplication) => serviceApplication.GetConsumerInformation(consumerName));
	}

	public string GetSearchApplicationName()
	{
		return DoWebServiceBackedOperation("GetSearchApplicationName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchApplicationName());
	}

	public Keyword GetSpecialTerm(string term, string consumerGroupId)
	{
		string operationName = "GetSpecialTerm";
		return DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			Keyword keyword = null;
			try
			{
				return serviceApplication.GetSpecialTerm(term, consumerGroupId);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748648u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.SpecialTerm_NotFound)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.SpecialTerm_NotFound));
				}
				throw;
			}
		});
	}

	public void AddSpecialTerm(ref Keyword term, string consumerGroupId)
	{
		Keyword termClone = term.Clone();
		DoWebServiceBackedOperation("AddSpecialTerm", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddSpecialTerm(ref termClone, consumerGroupId);
			return 1;
		});
		term.id = termClone.id;
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfo(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		return DoWebServiceBackedOperation("GetSpecialTermsInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSpecialTermsInfo(view, filter, value, consumerGpId));
	}

	public int GetSpecialTermsCount(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		return DoWebServiceBackedOperation("GetSpecialTermsCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSpecialTermsCount(view, filter, value, consumerGpId));
	}

	public void DropSpecialTerm(Keyword term)
	{
		DoWebServiceBackedOperation("DropSpecialTerm", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DropSpecialTerm(term);
			return 1;
		});
	}

	public void SetSpecialTermInfo(Keyword term, string consumerGpId)
	{
		string operationName = "SetSpecialTermInfo";
		DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			try
			{
				serviceApplication.SetSpecialTermInfo(term, consumerGpId);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748653u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.SpecialTerm_DuplicateError)
				{
					throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), term.Term));
				}
				throw;
			}
			return 1;
		});
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfoForBestBet(BestBet parentBestBet)
	{
		return DoWebServiceBackedOperation("GetSpecialTermsInfoForBestBet", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSpecialTermsInfoForBestBet(parentBestBet));
	}

	public int GetSpecialTermsCountForBestBet(BestBet parentBestBet)
	{
		return DoWebServiceBackedOperation("GetSpecialTermsCountForBestBet", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSpecialTermsCountForBestBet(parentBestBet));
	}

	public BestBet GetBestBet(Uri url, string consumerGpId)
	{
		string operationName = "GetBestBet";
		return DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			BestBet bestBet = null;
			try
			{
				return serviceApplication.GetBestBet(url, consumerGpId);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748654u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.BestBet_NotFound)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
				}
				throw;
			}
		});
	}

	public BestBet GetBestBetForSpecialTerm(Uri url, Keyword parentSpecialTerm, string consumerGpId)
	{
		string operationName = "GetBestBetForSpecialTerm";
		BestBet bestBet = DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			BestBet bestBet2 = null;
			try
			{
				return serviceApplication.GetBestBetForSpecialTerm(url, parentSpecialTerm, consumerGpId);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748655u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.BestBet_NotFound)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
				}
				throw;
			}
		});
		if (bestBet != null)
		{
			if (parentSpecialTerm.parent != null || bestBet.Parent == null)
			{
				bestBet.Parent = parentSpecialTerm.parent;
			}
			if (bestBet.parentSpecialTerms == null)
			{
				bestBet.parentSpecialTerms = new KeywordCollection(bestBet);
			}
		}
		return bestBet;
	}

	public void AddNewBestBet(ref BestBet bestBet, Keyword specialTerm, int order, string consumerGpId)
	{
		string operationName = "AddNewBestBet";
		BestBet localBest = bestBet;
		DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			try
			{
				serviceApplication.AddNewBestBet(ref localBest, specialTerm, order, consumerGpId);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1714828653u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.BestBet_OrderDuplicationError)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError));
				}
				throw;
			}
			return 1;
		});
		bestBet = localBest;
	}

	public void AddBestBetLink(BestBet bestBet, Keyword parentSpecialTerm, int order)
	{
		string operationName = "AddBestBetLink";
		DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			try
			{
				serviceApplication.AddBestBetLink(bestBet, parentSpecialTerm, order);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748657u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.BestBet_OrderDuplicationError)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError));
				}
				throw;
			}
			return 1;
		});
	}

	public void RemoveBestBetLink(Keyword parentSpecialTerm, BestBet bestBet)
	{
		DoWebServiceBackedOperation("RemoveBestBetLink", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveBestBetLink(parentSpecialTerm, bestBet);
			return 1;
		});
	}

	public Dictionary<Uri, BestBet> GetBestBetsInfoForSpecialTerm(Keyword st, ref ArrayList bestBetIds)
	{
		ArrayList l_bestBetIds = bestBetIds;
		string operationName = "GetBestBetsInfoForSpecialTerm";
		Dictionary<Uri, BestBet> result = DoWebServiceBackedOperation(operationName, (ISearchServiceApplication serviceApplication) => serviceApplication.GetBestBetsInfoForSpecialTerm(st, ref l_bestBetIds));
		bestBetIds = l_bestBetIds;
		return result;
	}

	public int GetBestBetsCountForSpecialTerm(Keyword st)
	{
		return DoWebServiceBackedOperation("GetBestBetsCountForSpecialTerm", (ISearchServiceApplication serviceApplication) => serviceApplication.GetBestBetsCountForSpecialTerm(st));
	}

	public ArrayList GetBestBetsOrderInfoForSpecialTerm(Keyword st)
	{
		return DoWebServiceBackedOperation("GetBestBetsOrderInfoForSpecialTerm", (ISearchServiceApplication serviceApplication) => serviceApplication.GetBestBetsOrderInfoForSpecialTerm(st));
	}

	public Dictionary<Uri, BestBet> GetBestBetsInfo(BestBetFilter filter, string value, string consumerGpId)
	{
		return DoWebServiceBackedOperation("GetBestBetsInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetBestBetsInfo(filter, value, consumerGpId));
	}

	public int GetBestBetsCount(BestBetFilter filter, string value, string consumerGpId)
	{
		return DoWebServiceBackedOperation("GetBestBetsCount", (ISearchServiceApplication serviceApplication) => serviceApplication.GetBestBetsCount(filter, value, consumerGpId));
	}

	public void SetBestBetInfo(BestBet bestBet, string consumerGpId)
	{
		DoWebServiceBackedOperation("SetBestBetInfo", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetBestBetInfo(bestBet, consumerGpId);
			return 1;
		});
	}

	public void UpdateBestBetsOrder(Keyword parentSpecialTerm, ArrayList bestBetIds)
	{
		DoWebServiceBackedOperation("UpdateBestBetsOrder", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateBestBetsOrder(parentSpecialTerm, bestBetIds);
			return 1;
		});
	}

	public Synonym GetSynonym(string term, Keyword parentSpecialTerm)
	{
		string operationName = "GetSynonym";
		return DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			Synonym synonym = null;
			try
			{
				return serviceApplication.GetSynonym(term, parentSpecialTerm);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1684748661u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.Synonym_NotFound)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.Synonym_NotFound));
				}
				throw;
			}
		});
	}

	public int GetSynonymsCountForSpecialTerm(Keyword parentSpecialTerm)
	{
		return DoWebServiceBackedOperation("GetSynonymsCountForSpecialTerm", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSynonymsCountForSpecialTerm(parentSpecialTerm));
	}

	public void AddSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		string operationName = "AddSynonym";
		DoWebServiceBackedOperation(operationName, delegate(ISearchServiceApplication serviceApplication)
		{
			try
			{
				serviceApplication.AddSynonym(syn, parentSpecialTerm);
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1701590114u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				if (ex.Detail.FaultType == SearchServiceApplicationFaultType.SpecialTerm_DuplicateError)
				{
					throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), syn.Term));
				}
				throw;
			}
			return 1;
		});
	}

	public void DropSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		DoWebServiceBackedOperation("DropSynonym", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DropSynonym(syn, parentSpecialTerm);
			return 1;
		});
	}

	public Dictionary<string, Synonym> GetSynonymsInfoSpecialTerm(Keyword parentSpecialTerm)
	{
		return DoWebServiceBackedOperation("GetSynonymsInfoSpecialTerm", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSynonymsInfoSpecialTerm(parentSpecialTerm));
	}

	public void AddResultSource(SourceRecord source)
	{
		DoWebServiceBackedOperation("AddResultSource", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddResultSource(source);
			return 1;
		});
	}

	public void DeleteResultSource(string sourceName, SearchObjectOwner owner)
	{
		DoWebServiceBackedOperation("DeleteResultSource", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteResultSource(sourceName, owner);
			return 1;
		});
	}

	public SourceRecord UpdateResultSource(SourceRecord source)
	{
		return DoWebServiceBackedOperation("UpdateResultSource", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateResultSource(source));
	}

	public DateTime? UpdateResultSourceActiveValue(Guid sourceId, SearchObjectOwner owner, bool active)
	{
		return DoWebServiceBackedOperation("UpdateResultSourceActiveValue", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateResultSourceActiveValue(sourceId, owner, active));
	}

	public SourceRecord GetResultSourceById(Guid sourceId, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetResultSourceById", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultSourceById(sourceId, owner));
	}

	public SourceRecord GetResultSourceByName(string name, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetResultSourceByName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultSourceByName(name, owner));
	}

	public List<SourceRecord> GetResultSourceList(SearchObjectFilter filter, bool includeInactive)
	{
		return DoWebServiceBackedOperation("GetResultSourceList", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultSourceList(filter, includeInactive));
	}

	public List<SourceRecord> GetResultSourceListWithDefault(SearchObjectFilter filter, bool includeInactive, out SourceRecord defaultSource)
	{
		SourceRecord defaultSourceTemp = null;
		List<SourceRecord> result = DoWebServiceBackedOperation("GetResultSourceListWithDefault", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultSourceListWithDefault(filter, includeInactive, out defaultSourceTemp));
		defaultSource = defaultSourceTemp;
		return result;
	}

	public SourceRecord GetDefaultResultSource(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetDefaultResultSource", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDefaultResultSource(owner));
	}

	public SourceRecord UpdateDefaultResultSource(Guid sourceId, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("UpdateDefaultResultSource", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateDefaultResultSource(sourceId, owner));
	}

	public List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider> GetSearchProviderList()
	{
		return DoWebServiceBackedOperation("GetSearchProviderList", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchProviderList());
	}

	public IDictionary<Guid, string> GetResultSourceNamesByIds(IEnumerable<Guid> sourceIds)
	{
		return DoWebServiceBackedOperation("GetResultSourceNamesByIds", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultSourceNamesByIds(sourceIds));
	}

	public long GetLastLocationConfigurationUpdate(long oldUpdateStamp)
	{
		return DoWebServiceBackedOperation("GetLastLocationConfigurationUpdate", (ISearchServiceApplication serviceApplication) => serviceApplication.GetLastLocationConfigurationUpdate(oldUpdateStamp));
	}

	public string GetLocationDescription(int id)
	{
		return DoWebServiceBackedOperation("GetLocationDescription", (ISearchServiceApplication serviceApplication) => serviceApplication.GetLocationDescription(id));
	}

	public void AddNewLocationConfiguration(LocationConfiguration configuration)
	{
		DoWebServiceBackedOperation("AddNewLocationConfiguration", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddNewLocationConfiguration(configuration);
			return 1;
		});
	}

	public void UpdateLocationConfiguration(LocationConfiguration configuration)
	{
		DoWebServiceBackedOperation("UpdateLocationConfiguration", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateLocationConfiguration(configuration);
			return 1;
		});
	}

	public void PutLocationVisualization(int id, Visualization visualization, bool shouldFirstDeleteAllVisualisations)
	{
		DoWebServiceBackedOperation("PutLocationVisualization", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.PutLocationVisualization(id, visualization, shouldFirstDeleteAllVisualisations);
			return 1;
		});
	}

	public bool DeleteLocationConfiguration(int id)
	{
		return DoWebServiceBackedOperation("DeleteLocationConfiguration", (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteLocationConfiguration(id));
	}

	public Dictionary<string, Visualization> GetSharepointLocationVisualizations(int id)
	{
		return DoWebServiceBackedOperation("GetSharepointLocationVisualizations", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSharepointLocationVisualizations(id));
	}

	public Dictionary<string, Visualization> GetLocationVisualizations(int id)
	{
		return DoWebServiceBackedOperation("GetLocationVisualizations", (ISearchServiceApplication serviceApplication) => serviceApplication.GetLocationVisualizations(id));
	}

	public LocationConfiguration[] GetLocationConfigurations(out long lastUpdate, out bool useCrawlProxy)
	{
		bool l_useCrawlProxy = false;
		long l_lastUpdate = 0L;
		string operationName = "GetLocationConfigurations";
		LocationConfiguration[] array = DoWebServiceBackedOperation(operationName, (ISearchServiceApplication serviceApplication) => serviceApplication.GetLocationConfigurations(out l_lastUpdate, out l_useCrawlProxy));
		if (array != null)
		{
			for (int num = 0; num < array.Length; num++)
			{
				array[num].SearchAdmin = this;
			}
		}
		lastUpdate = l_lastUpdate;
		useCrawlProxy = l_useCrawlProxy;
		return array;
	}

	public SearchProxyInfo GetProxyInfo()
	{
		return DoWebServiceBackedOperation("GetProxyInfo", (ISearchServiceApplication serviceApplication) => serviceApplication.GetProxyInfo());
	}

	public ResultItemType AddResultItemType(ResultItemType type)
	{
		return AddResultItemType(type, wrapExceptionsForProxy: true);
	}

	public ResultItemType AddResultItemType(ResultItemType type, bool wrapExceptionsForProxy)
	{
		return DoWebServiceBackedOperation("AddResultItemType", (ISearchServiceApplication serviceApplication) => serviceApplication.AddResultItemType(type, wrapExceptionsForProxy));
	}

	public ResultItemType UpdateResultItemType(ResultItemType type)
	{
		return UpdateResultItemType(type, wrapExceptionsForProxy: true);
	}

	public ResultItemType UpdateResultItemType(ResultItemType type, bool wrapExceptionsForProxy)
	{
		return DoWebServiceBackedOperation("UpdateResultItemType", (ISearchServiceApplication serviceApplication) => serviceApplication.UpdateResultItemType(type, wrapExceptionsForProxy));
	}

	public void DeleteResultItemType(ResultItemType type)
	{
		DeleteResultItemType(type, wrapExceptionsForProxy: true);
	}

	public void DeleteResultItemType(ResultItemType type, bool wrapExceptionsForProxy)
	{
		DoWebServiceBackedOperation("DeleteResultItemType", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteResultItemType(type, wrapExceptionsForProxy);
			return 1;
		});
	}

	public ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? internalID, SearchObjectOwner owner, bool includeHigherLevel)
	{
		return GetResultItemTypes(id, internalID, owner, includeHigherLevel, wrapExceptionsForProxy: true);
	}

	public ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? internalID, SearchObjectOwner owner, bool includeHigherLevel, bool wrapExceptionsForProxy)
	{
		return DoWebServiceBackedOperation("GetResultItemTypes", (ISearchServiceApplication serviceApplication) => serviceApplication.GetResultItemTypes(id, internalID, owner, includeHigherLevel, wrapExceptionsForProxy));
	}

	private static bool CheckUserPreferenceAccess()
	{
		if (SPKillSwitch.IsActivated(TWSDenyUserPreferencesToGuestKillSwitch, "2017-10-31", "TWSDenyUserPreferencesToGuestKillSwitch") || !SearchAdminUtils.IsSpo() || SearchAdminUtils.RunningAsService())
		{
			return true;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		return SearchAdminUtils.IsRegularIntranetUser((IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null));
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelper(byte[] userID)
	{
		if (!CheckUserPreferenceAccess())
		{
			return new UserPreferenceSerializeHelper();
		}
		return DoWebServiceBackedOperation("GetUserPreferenceSerializeHelper", (ISearchServiceApplication serviceApplication) => serviceApplication.GetUserPreferenceSerializeHelper(userID));
	}

	public int SetUserPreferenceSerializeHelper(byte[] userID, UserPreferenceSerializeHelper preference)
	{
		if (!CheckUserPreferenceAccess())
		{
			ULS.SendTraceTag(25261904u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::SetUserPreferenceSerializeHelper--Invoked by anonymous or guest user (suppressed)");
			return -1;
		}
		return DoWebServiceBackedOperation("SetUserPreferenceSerializeHelper", (ISearchServiceApplication serviceApplication) => serviceApplication.SetUserPreferenceSerializeHelper(userID, preference));
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelperForTenant(Guid tenantId, byte[] userID)
	{
		if (!CheckUserPreferenceAccess())
		{
			return new UserPreferenceSerializeHelper();
		}
		return DoWebServiceBackedOperation("GetUserPreferenceSerializeHelperForTenant", (ISearchServiceApplication serviceApplication) => serviceApplication.GetUserPreferenceSerializeHelperForTenant(tenantId, userID));
	}

	public int SetUserPreferenceSerializeHelperSuggestionSettings(Guid tenantId, byte[] userID, string strUserName, bool fEnableQuerySuggestions, bool fEnablePersonalSuggestions, UserPreferenceSerializeHelper preference)
	{
		if (!CheckUserPreferenceAccess())
		{
			ULS.SendTraceTag(25261905u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::SetUserPreferenceSerializeHelperSuggestionSettings--Invoked by anonymous or guest user (suppressed)");
			return -1;
		}
		return DoWebServiceBackedOperation("SetUserPreferenceSerializeHelperSuggestionSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.SetUserPreferenceSerializeHelperSuggestionSettings(tenantId, userID, strUserName, fEnableQuerySuggestions, fEnablePersonalSuggestions, preference));
	}

	public int ClearUserClickHistory(Guid tenantId, byte[] userID, string strUserName, UserPreferenceSerializeHelper preference)
	{
		return DoWebServiceBackedOperation("ClearUserClickHistory", (ISearchServiceApplication serviceApplication) => serviceApplication.ClearUserClickHistory(tenantId, userID, strUserName, preference));
	}

	public int GetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, out SiteSettingsUpgradeStatus status)
	{
		SiteSettingsUpgradeStatus l_status = SiteSettingsUpgradeStatus.NotUpgraded;
		int result = DoWebServiceBackedOperation("GetSiteCollectionUpgradeStatus", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSiteCollectionUpgradeStatus(tenantId, spSiteId, out l_status));
		status = l_status;
		return result;
	}

	public int SetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, SiteSettingsUpgradeStatus status, int statusChangeSequence, out SiteSettingsUpgradeStatus originalStatus, out int newStatusChangeSequence)
	{
		SiteSettingsUpgradeStatus l_originalStatus = SiteSettingsUpgradeStatus.NotUpgraded;
		int l_newStatusChangeSequence = 0;
		int result = DoWebServiceBackedOperation("GetSiteCollectionUpgradeStatus", (ISearchServiceApplication serviceApplication) => serviceApplication.SetSiteCollectionUpgradeStatus(tenantId, spSiteId, status, statusChangeSequence, out l_originalStatus, out l_newStatusChangeSequence));
		originalStatus = l_originalStatus;
		newStatusChangeSequence = l_newStatusChangeSequence;
		return result;
	}

	public List<AuthorityPage> GetAuthorityPages(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetAuthorityPages", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.GetAuthorityPages(owner));
	}

	public void AddAuthorityPage(SearchObjectOwner owner, string url, int level)
	{
		DoWebServiceBackedOperation("AddAuthorityPage", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddAuthorityPage(owner, url, level);
			return 1;
		});
	}

	public void DeleteAuthorityPage(SearchObjectOwner owner, string url)
	{
		DoWebServiceBackedOperation("DeleteAuthorityPage", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteAuthorityPage(owner, url);
			return 1;
		});
	}

	public void UpdateAuthorityPageUrl(SearchObjectOwner owner, string oldUrl, string newUrl)
	{
		DoWebServiceBackedOperation("UpdateAuthorityPageUrl", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateAuthorityPageUrl(owner, oldUrl, newUrl);
			return 1;
		});
	}

	public List<DemotedSite> GetDemotedSites(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetDemotedSites", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.GetDemotedSites(owner));
	}

	public void AddDemotedSite(SearchObjectOwner owner, string url)
	{
		DoWebServiceBackedOperation("AddDemotedSite", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddDemotedSite(owner, url);
			return 1;
		});
	}

	public void DeleteDemotedSite(SearchObjectOwner owner, string url)
	{
		DoWebServiceBackedOperation("DeleteDemotedSite", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteDemotedSite(owner, url);
			return 1;
		});
	}

	public List<string> GetQuerySuggestionCandidates(SearchObjectOwner owner, Guid sourceId)
	{
		return DoWebServiceBackedOperation("GetQuerySuggestionCandidates", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQuerySuggestionCandidates(owner, sourceId));
	}

	public List<int> GetLanguageResources(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetLanguageResources", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.GetLanguageResources(owner));
	}

	public List<LanguageResourcePhrase> GetLanguagePhrases(SearchObjectOwner owner, LanguageResourceType type, CultureInfo culture)
	{
		return DoWebServiceBackedOperation("GetLanguagePhrases", (ISearchServiceApplication serviceApplication) => serviceApplication.GetLanguagePhrases(owner, type, culture));
	}

	public void AddLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		DoWebServiceBackedOperation("AddLanguageResourcePhrase", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddLanguageResourcePhrase(owner, languageResourcePhrase);
			return 1;
		});
	}

	public void RemoveLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		DoWebServiceBackedOperation("RemoveLanguageResourcePhrase", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveLanguageResourcePhrase(owner, languageResourcePhrase);
			return 1;
		});
	}

	public bool IsQuerySuggestionEnabled(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("IsQuerySuggestionEnabled", (ISearchServiceApplication serviceApplication) => serviceApplication.IsQuerySuggestionEnabled(owner));
	}

	public void SetQuerySuggestionEnabled(SearchObjectOwner owner, bool fEnabled)
	{
		DoWebServiceBackedOperation("SetQuerySuggestionEnabled", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetQuerySuggestionEnabled(owner, fEnabled);
			return 1;
		});
	}

	public List<RankingModel> GetRankingModels(SearchObjectOwner owner, RankingFilter rankingFilter)
	{
		return DoWebServiceBackedOperation("GetRankingModels", asService: false, TimeoutMaximum, TimeoutMaximum, (ISearchServiceApplication serviceApplication) => serviceApplication.GetRankingModels(owner, rankingFilter));
	}

	public void AddRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		DoWebServiceBackedOperation("AddRankingModel", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddRankingModel(owner, model);
			return 1;
		});
	}

	public void UpdateRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		DoWebServiceBackedOperation("UpdateRankingModel", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateRankingModel(owner, model);
			return 1;
		});
	}

	public void RemoveRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		DoWebServiceBackedOperation("RemoveRankingModel", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveRankingModel(owner, model);
			return 1;
		});
	}

	public void MakeDefaultRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		DoWebServiceBackedOperation("MakeDefaultRankingModel", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.MakeDefaultRankingModel(owner, model);
			return 1;
		});
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetQueryClientTypeMappings", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryClientTypeMappings(owner));
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingById(int clientTypeId, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetQueryClientTypeMappingById", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryClientTypeMappingById(clientTypeId, owner));
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingByName(string clientType, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetQueryClientTypeMappingByName", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryClientTypeMappingByName(clientType, owner));
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappingsByThrottlingTier(QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		return DoWebServiceBackedOperation("GetQueryClientTypeMappingsByThrottlingTier", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryClientTypeMappingsByThrottlingTier(tier, owner));
	}

	public void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		DoWebServiceBackedOperation("AddQueryClientTypeMapping", asService: false, TimeoutMaximum, TimeoutMaximum, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.CommitQueryClientTypeMapping(clientTypeMapping);
			return 1;
		});
	}

	public void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		DoWebServiceBackedOperation("DeleteQueryClientTypeMapping", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteQueryClientTypeMapping(clientTypeMapping);
			return 1;
		});
	}

	public bool IsQueryThrottlingEnabled()
	{
		return DoWebServiceBackedOperation("IsQueryThrottlingEnabled", (ISearchServiceApplication serviceApplication) => serviceApplication.IsQueryThrottlingEnabled());
	}

	private static bool CheckAnalyticsItemDataAccess()
	{
		if (SPKillSwitch.IsActivated(TWSDenyAnalyticsItemDataToGuestKillSwitch, "2017-10-31", "TWSDenyAnalyticsItemDataToGuestKillSwitch") || !SearchAdminUtils.IsSpo() || SearchAdminUtils.RunningAsService())
		{
			return true;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		return SearchAdminUtils.IsRegularIntranetUser((IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null));
	}

	public void SendAnalyticsUsageEventsToEventStore(IList<AnalyticsUsageEvent> entriesList)
	{
		DoWebServiceBackedOperation("SendAnalyticsUsageEventsToEventStore", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SendAnalyticsUsageEventsToEventStore(entriesList);
			return 1;
		});
	}

	public void SendAnalyticsUsageEvents(IList<AnalyticsUsageEvent> entriesList)
	{
		DoWebServiceBackedOperation("SendAnalyticsUsageEvents", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SendAnalyticsUsageEvents(entriesList);
			return 1;
		});
	}

	public void SendAnalyticsSignals(IList<AnalyticsSignal> signals)
	{
		DoWebServiceBackedOperation("SendAnalyticsSignals", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SendAnalyticsSignals(signals);
			return 1;
		});
	}

	public SignalStoreResult SendAnalyticsSignals(IList<AnalyticsSignal> signals, SignalStoreArguments arguments)
	{
		return DoWebServiceBackedOperation("SendAnalyticsSignalsWithArguments", (ISearchServiceApplication serviceApplication) => serviceApplication.SendAnalyticsSignals(signals, arguments));
	}

	public string GetQueryTermsForUser(string userName, Guid tenantId, DateTime startTime)
	{
		return DoWebServiceBackedOperation("GetQueryTermsForUser", (ISearchServiceApplication serviceApplication) => serviceApplication.GetQueryTermsForUser(userName, tenantId, startTime));
	}

	public AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
	{
		if (!CheckAnalyticsItemDataAccess())
		{
			return null;
		}
		return DoWebServiceBackedOperation("GetAnalyticsItemData", delegate(ISearchServiceApplication serviceApplication)
		{
			string itemId2 = AnalyticsUtils.RemapUrl(siteId, itemId);
			return serviceApplication.GetAnalyticsItemData(eventType, tenantId, siteId, itemId2);
		});
	}

	public IList<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds)
	{
		if (!CheckAnalyticsItemDataAccess())
		{
			return new List<AnalyticsItemData>();
		}
		return DoWebServiceBackedOperation("GetAnalyticsItemsData", delegate(ISearchServiceApplication serviceApplication)
		{
			List<string> list = new List<string>();
			foreach (string itemId in itemIds)
			{
				list.Add(AnalyticsUtils.RemapUrl(siteId, itemId));
			}
			return serviceApplication.GetAnalyticsItemsData(eventType, tenantId, siteId, list);
		});
	}

	public AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token)
	{
		if (SearchAdminUtils.IsSpo() && !SPKillSwitch.IsActivated(AnalyticsM2nSsaProxyGGAIDBKillSwitch, "01/23/2018", "TWSAnalyticsM2NSSAProxyGGAIDBKillSwitch"))
		{
			return null;
		}
		return DoWebServiceBackedOperation("GetGlobalAnalyticsItemDataBatch", (ISearchServiceApplication serviceApplication) => serviceApplication.GetGlobalAnalyticsItemDataBatch(eventType, since, batchSize, token));
	}

	public AnalyticsItemData GetRollupAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, Guid scopeId)
	{
		return DoWebServiceBackedOperation("GetRollupAnalyticsItemData", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRollupAnalyticsItemData(eventType, tenantId, siteId, scopeId));
	}

	public AnalyticsItemData GetTenantAnalyticsItemData(int eventType, Guid tenantId)
	{
		return DoWebServiceBackedOperation("GetTenantAnalyticsItemData", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTenantAnalyticsItemData(eventType, tenantId));
	}

	public IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows)
	{
		return DoWebServiceBackedOperation("GetSearchReport", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchReport(reportType, tenantId, siteId, reportDate, bDaily, maxRows));
	}

	public AnalyticsTenantSettingsData GetRawAnayticsTenantSettings(Guid tenantId)
	{
		return DoWebServiceBackedOperation("GetRawAnayticsTenantSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRawAnayticsTenantSettings(tenantId));
	}

	public void UpsertRawAnalyticsTenantSettings(AnalyticsTenantSettingsData ts)
	{
		if (!SearchAdminUtils.IsSpo() || SPKillSwitch.IsActivated(AnalyticsM2nSsaProxyKillSwitch, "01/23/2018", "TWSAnalyticsM2NSSAProxyKillSwitch"))
		{
			DoWebServiceBackedOperation("UpsertRawAnalyticsTenantSettings", delegate(ISearchServiceApplication serviceApplication)
			{
				serviceApplication.UpsertRawAnalyticsTenantSettings(ts);
				return 1;
			});
		}
	}

	public AnalyticsTenantSettingsDataBatch GetRawAnalyticsTenantSettingsBatch(int batchSize, Guid lastTenantId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		if (SearchAdminUtils.IsSpo() && !SPKillSwitch.IsActivated(AnalyticsM2nSsaProxyKillSwitch, "01/23/2018", "TWSAnalyticsM2NSSAProxyKillSwitch"))
		{
			AnalyticsTenantConfig val = new AnalyticsTenantConfig(Guid.Empty);
			AnalyticsEventTypeDefinitionCollection eventTypeDefinitions = val.EventTypeDefinitions;
			AnalyticsEventTypeDefinitionCollection.ProvisionOOBEventTypeDefinitions(eventTypeDefinitions);
			AnalyticsTenantSettingsData val2 = new AnalyticsTenantSettingsData(Guid.Empty);
			val2.Version = 1;
			val2.RawTenantId = SPServiceApplicationUtilities.DefaultPartitionId;
			AnalyticsTenantSettingsData val3 = val2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				new BinaryFormatter().Serialize(memoryStream, eventTypeDefinitions);
				val3.EventTypeDefinitions = memoryStream.ToArray();
			}
			AnalyticsTenantSettingsDataBatch val4 = new AnalyticsTenantSettingsDataBatch(val3.RawTenantId);
			val4.Settings.Add(val3);
			return val4;
		}
		return DoWebServiceBackedOperation("GetRawAnalyticsTenantSettingsBatch", (ISearchServiceApplication serviceApplication) => serviceApplication.GetRawAnalyticsTenantSettingsBatch(batchSize, lastTenantId));
	}

	public AnalyticsTenantConfig GetAnalyticsTenantConfiguration(Guid tenantId)
	{
		return DoWebServiceBackedOperation("GetAnalyticsTenantConfiguration", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAnalyticsTenantConfiguration(tenantId));
	}

	public AnalyticsEventTypeDefinition GetAnalyticsEventTypeDefinition(Guid tenantId, int eventType)
	{
		return DoWebServiceBackedOperation("GetAnalyticsEventTypeDefinition", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAnalyticsEventTypeDefinition(tenantId, eventType));
	}

	public IList<AnalyticsEventTypeDefinition> GetAnalyticsEventTypeDefinitions(Guid tenantId, AnalyticsEventTypes filter)
	{
		return DoWebServiceBackedOperation("GetAnalyticsEventTypeDefinitions", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAnalyticsEventTypeDefinitions(tenantId, filter));
	}

	public void DeleteAllUsageDataForTenant(Guid tenantId)
	{
		DoWebServiceBackedOperation("DeleteAllUsageDataForTenant", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteAllUsageDataForTenant(tenantId);
			return 1;
		});
	}

	public void DeleteRecommendationsDataForTenant(Guid tenantId)
	{
		DoWebServiceBackedOperation("DeleteRecommendationsDataForTenant", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteRecommendationsDataForTenant(tenantId);
			return 1;
		});
	}

	public void DeleteStandardEventUsageDataForTenant(Guid tenantId, int eventType)
	{
		DoWebServiceBackedOperation("DeleteStandardEventUsageDataForTenant", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteStandardEventUsageDataForTenant(tenantId, eventType);
			return 1;
		});
	}

	public void DeleteCustomEventUsageDataForTenant(Guid tenantId, Guid appEventTypeId)
	{
		DoWebServiceBackedOperation("DeleteCustomEventUsageDataForTenant", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteCustomEventUsageDataForTenant(tenantId, appEventTypeId);
			return 1;
		});
	}

	public void DeleteStandardEventUsageDataForSite(Guid tenantId, Guid siteId, int eventType)
	{
		DoWebServiceBackedOperation("DeleteStandardEventUsageDataForSite", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteStandardEventUsageDataForSite(tenantId, siteId, eventType);
			return 1;
		});
	}

	public void DeleteCustomEventUsageDataForSite(Guid tenantId, Guid siteId, Guid appEventTypeId)
	{
		DoWebServiceBackedOperation("DeleteCustomEventUsageDataForSite", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteCustomEventUsageDataForSite(tenantId, siteId, appEventTypeId);
			return 1;
		});
	}

	public static ISearchServiceApplication GetProxy(SPServiceContext ServiceContext)
	{
		if (ServiceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("SPServiceContext");
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)ServiceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchServiceApplicationProxy)
		{
			throw new SearchServiceNotFoundException();
		}
		return searchServiceApplicationProxy;
	}

	public static void EnsureDefaultTimerJobs()
	{
		SPFarm local = SPFarm.Local;
		SearchQueryAndSiteSettingsServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(24699392u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::EnsureDefaultTimerJobs. no proxies were found");
			return;
		}
		foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = item as SearchServiceApplicationProxy;
			if (!((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null) && !SPKillSwitch.IsActivated(new Guid("26688214-88c9-4faf-ab80-ffe8e77bab15"), "9/4/2017", "ProvisionSearchTaxonomyPushKillSwitch"))
			{
				QueryClassificationDictionaryPushJobDefinition.EnsureJob(searchServiceApplicationProxy);
			}
		}
	}

	private T DoImsServiceBackedOperation<T>(string operationName, WebServiceBackedOperation<T> webServiceCall)
	{
		return DoImsServiceBackedOperation(operationName, TimeoutDefault, 120000, webServiceCall);
	}

	private T DoWebServiceBackedOperationRankTuner<T>(string operationName, WebServiceBackedOperation<T> webServiceCall)
	{
		return DoWebServiceBackedOperation(operationName, asService: false, 1800000, 1800000, webServiceCall);
	}

	private T DoWebServiceBackedOperation<T>(string operationName, WebServiceBackedOperation<T> webServiceCall)
	{
		return DoWebServiceBackedOperation(operationName, asService: false, TimeoutDefault, 120000, webServiceCall);
	}

	private T DoWebServiceBackedOperation<T>(string operationName, bool asService, WebServiceBackedOperation<T> webServiceCall)
	{
		return DoWebServiceBackedOperation(operationName, asService, TimeoutDefault, 120000, webServiceCall);
	}

	private T DoImsServiceBackedOperation<T>(string operationName, int timeoutInMilliseconds, int wcfTimeoutInMilliseconds, WebServiceBackedOperation<T> webServiceCall)
	{
		return DoWebServiceBackedOperation(operationName, asService: false, timeoutInMilliseconds, wcfTimeoutInMilliseconds, webServiceCall);
	}

	private T DoWebServiceBackedOperation<T>(string operationName, bool asService, int timeoutInMilliseconds, int wcfTimeoutInMilliseconds, WebServiceBackedOperation<T> webServiceCall)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		LogInvocationSubscription(operationName);
		if (Flighting.IsFeatureEnabled("TWSSearchAdminEndpointClient", TimeSpan.FromMinutes(10.0)) && !SPKillSwitch.IsActivated(HttpSSAEndpointKillSwitch, "7/18/2017", "HttpSSAEndpointKillSwitch"))
		{
			DateTime utcNow = DateTime.UtcNow;
			if (HttpSSAProxy == null)
			{
				string text = "SearchServiceApplicationProxy::directHttpEndpointUri not set";
				ULS.SendTraceTag(24421198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			ULS.SendTraceTag(24421194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Executing query against http endpoint: [{0}] for method [{1}]", HttpSearchAdminEndpointUri, operationName);
			try
			{
				using (new ChameleonFacadeTimeout(HttpSSAProxy, TimeSpan.FromMilliseconds(timeoutInMilliseconds)))
				{
					SPMonitoredScope val = new SPMonitoredScope(operationName);
					T result;
					try
					{
						result = webServiceCall(HttpSSAProxy);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					double totalMilliseconds = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
					ULS.SendTraceTag(24421195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Got value from http endpoint in [{0}] msecs: [{1}]", totalMilliseconds.ToString(CultureInfo.InvariantCulture), result.ToString());
					return result;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24421197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::Got exception from http endpoint: [{0}], stack: {1}", ex.Message, ex.StackTrace);
				throw ex;
			}
		}
		if (DirectEndpointUri != null)
		{
			return DoDirectUriWsOp(webServiceCall, asService, timeoutInMilliseconds, wcfTimeoutInMilliseconds, DirectEndpointUri, operationName);
		}
		return DoSpLoadBalancedUriWsOp(webServiceCall, asService, timeoutInMilliseconds, wcfTimeoutInMilliseconds, operationName);
	}

	private void LogInvocationSubscription(string operationName)
	{
		if (SPKillSwitch.IsActivated(SSAProxyCallLoggingKillSwitch, "9/22/2017", "SSAProxyCallLoggingKillSwitch"))
		{
			return;
		}
		SPServiceContext current = SPServiceContext.Current;
		SPSiteSubscriptionIdentifier val = null;
		if (current != (SPServiceContext)null && current.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
		{
			val = current.SiteSubscriptionId;
		}
		if (!(val == (SPSiteSubscriptionIdentifier)null))
		{
			_ = val.Id;
			if (!(val.Id == Guid.Empty))
			{
				ULS.SendTraceTag(24946696u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SSAProxy call with SubscriptionId: [{0}]", operationName);
				return;
			}
		}
		ULS.SendTraceTag(24946694u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SSAProxy call without SubscriptionId: [{0}]", operationName);
		ULS.SendTraceTag(24946695u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, Environment.StackTrace);
	}

	private T DoDirectUriWsOp<T>(WebServiceBackedOperation<T> webServiceCall, bool asService, int timeoutInMilliseconds, int wcfTimeoutInMilliseconds, Uri serviceUri, string operationName)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(1684748665u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Proxy Name:{1} EndPoint: {2}", operationName, ((SPPersistedObject)this).Name, serviceUri.ToString());
		try
		{
			ISearchServiceApplication channel = GetChannel(serviceUri, asService);
			IContextChannel contextChannel = (IContextChannel)channel;
			contextChannel.OperationTimeout = ((wcfTimeoutInMilliseconds == 0) ? TimeSpan.MaxValue : new TimeSpan(0, 0, 0, 0, wcfTimeoutInMilliseconds));
			IChannel channel2 = (IChannel)channel;
			try
			{
				SPMonitoredScope val = new SPMonitoredScope(operationName);
				T result;
				try
				{
					result = webServiceCall(channel);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				double totalMilliseconds = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
				ULS.SendTraceTag(1684748666u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Id:{1} Elapsed Time: {2}  Proxy Name/ID: {3}/{4} EndPoint: {5}", operationName, string.Empty, totalMilliseconds.ToString(CultureInfo.InvariantCulture), ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id, serviceUri.ToString());
				channel2.Close();
				return result;
			}
			catch (FaultException<SearchServiceApplicationFault> ex)
			{
				ULS.SendTraceTag(1701602610u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
				ExceptionUtilities.ThrowBackwardCompatibleException(ex);
				ThrowGenericQueryException(operationName);
				throw;
			}
			catch (FaultException<QueryPipelineFault> ex2)
			{
				QueryPipelineErrorHandler.HandleQueryPipelineFaultInSsaProxy(ex2, operationName);
				ThrowGenericQueryException(operationName);
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684758832u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex3.ToString());
				ThrowGenericQueryException(operationName);
				throw;
			}
			finally
			{
				if (channel2.State != CommunicationState.Closed)
				{
					channel2.Abort();
				}
			}
		}
		catch (Exception ex4)
		{
			Guid guid = ULS.CorrelationGet();
			string text = ex4.ToString();
			if (text.Length > 1536)
			{
				text = text.Substring(0, 1536);
			}
			ULSEvent.eventQueryError.Send(((SPPersistedObject)this).Id.ToString(), guid.ToString(), operationName, text);
			throw;
		}
	}

	private void TimedOut(string operationName, int timeout)
	{
		ULS.SendTraceTag(3410142u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--timed out after {1} ms", operationName, timeout);
		throw new InternalQueryErrorException();
	}

	private T DoSpLoadBalancedUriWsOp<T>(WebServiceBackedOperation<T> webServiceCall, bool asService, int timeoutInMilliseconds, int wcfTimeoutInMilliseconds, string operationName)
	{
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		T result = default(T);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		bool flag4 = SPKillSwitch.IsActivated(DisableSearchFarmProbeKillSwitch, "9/23/2016", "DisableSearchFarmProbeKillSwitch");
		bool flag5 = flag4;
		HashSet<Uri> hashSet = null;
		int num = 0;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(3410143u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::{0}--timeouts={1},{2}", operationName, timeoutInMilliseconds, wcfTimeoutInMilliseconds);
		}
		if (timeoutInMilliseconds == 0)
		{
			timeoutInMilliseconds = TimeoutDefault;
		}
		if (timeoutInMilliseconds < wcfTimeoutInMilliseconds)
		{
			timeoutInMilliseconds = wcfTimeoutInMilliseconds;
		}
		if (wcfTimeoutInMilliseconds == 0)
		{
			wcfTimeoutInMilliseconds = int.MaxValue;
		}
		while (!flag)
		{
			SPServiceLoadBalancerContext val = _LoadBalancer.BeginOperation();
			try
			{
				Uri endpointAddress = val.EndpointAddress;
				string text = endpointAddress.ToString();
				ULS.SendTraceTag(1684758833u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Proxy Name:{1} EndPoint: {2}", operationName, ((SPPersistedObject)this).Name, text);
				ISearchServiceApplication channel = GetChannel(endpointAddress, asService);
				IContextChannel contextChannel = (IContextChannel)channel;
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				long num2 = timeoutInMilliseconds - elapsedMilliseconds;
				if (num2 < 0)
				{
					TimedOut(operationName, timeoutInMilliseconds);
				}
				else if (num2 > wcfTimeoutInMilliseconds)
				{
					num2 = wcfTimeoutInMilliseconds;
				}
				IChannel channel2 = (IChannel)channel;
				try
				{
					if (flag5 && ProbeTimeout < num2 && IsProbeExpired(text))
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
						{
							ULS.SendTraceTag(3483019u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::{0}--Probing endpoint: More than {1} ms since last invocation of endpoint {2}", operationName, ProbeInterval.ToString(CultureInfo.InvariantCulture), text);
						}
						SPMonitoredScope val2 = new SPMonitoredScope("ssaProbe");
						try
						{
							contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(ProbeTimeout);
							if (string.IsNullOrWhiteSpace(ProbeQuery))
							{
								channel.GetSearchApplicationName();
							}
							else
							{
								KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties(setDefaults: true);
								keywordQueryProperties.CorrelationId = ULS.CorrelationGet();
								keywordQueryProperties.QueryText = ProbeQuery;
								keywordQueryProperties.MaxKeywordQueryTextLength = 2048;
								keywordQueryProperties.StartRow = 0;
								keywordQueryProperties.RowLimit = 1;
								keywordQueryProperties.RowsPerPage = 1;
								KeywordQueryProperties properties = keywordQueryProperties;
								channel.Execute(properties);
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
						if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
						{
							ULS.SendTraceTag(3483020u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::{0}--Successful endpoint probe of {1} ({2} ms)", operationName, text, stopwatch.ElapsedMilliseconds - elapsedMilliseconds);
						}
						RecordSuccessfulInvocation(text);
					}
					flag2 = true;
					SPMonitoredScope val3 = new SPMonitoredScope(operationName);
					try
					{
						contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(num2);
						if (!flag4)
						{
							long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
							try
							{
								TimeSpan timeout = (flag3 ? TimeSpan.FromMilliseconds(ProbeTimeout) : TimeSpan.FromMilliseconds(num2));
								IAsyncResult asyncResult = contextChannel.BeginOpen(timeout, null, null);
								if (!asyncResult.AsyncWaitHandle.WaitOne(timeout))
								{
									throw new TimeoutException("Timed out while opening channel");
								}
								contextChannel.EndOpen(asyncResult);
								asyncResult.AsyncWaitHandle.Close();
							}
							finally
							{
								long elapsedMilliseconds3 = stopwatch.ElapsedMilliseconds;
								ULS.SendTraceTag(20064081u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::{0} - Open Elapsed Time: {1} Endpoint: {2}", operationName, (elapsedMilliseconds3 - elapsedMilliseconds2).ToString(CultureInfo.InvariantCulture), text);
							}
						}
						result = webServiceCall(channel);
						RecordSuccessfulInvocation(text);
						flag = true;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					long num3 = stopwatch.ElapsedMilliseconds - elapsedMilliseconds;
					ULS.SendTraceTag(1684758834u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Id:{1} Elapsed Time: {2} Proxy Name/ID: {3}/{4} EndPoint: {5}", operationName, string.Empty, num3.ToString(CultureInfo.InvariantCulture), ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id, text);
					channel2.Close();
				}
				catch (TimeoutException ex)
				{
					ULS.SendTraceTag(1684758835u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.ToString());
					if (flag2 || !flag3)
					{
						if (val != null)
						{
							val.Status = (SPServiceLoadBalancerStatus)1;
						}
						ProbeBeforeNextInvocation(text);
						ThrowGenericQueryException(operationName);
						throw;
					}
					flag3 = false;
					flag5 = false;
				}
				catch (EndpointNotFoundException ex2)
				{
					ULS.SendTraceTag(1684758836u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex2.ToString());
					if (val != null && !operationName.Equals("RecordClick", StringComparison.OrdinalIgnoreCase))
					{
						val.Status = (SPServiceLoadBalancerStatus)1;
					}
					ProbeBeforeNextInvocation(text);
					ThrowGenericQueryException(operationName);
					throw;
				}
				catch (FaultException<SearchServiceApplicationFault> ex3)
				{
					ULS.SendTraceTag(1701602611u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, Logs.ExceptionInfo((Exception)ex3));
					ProbeBeforeNextInvocation(text);
					ExceptionUtilities.ThrowBackwardCompatibleException(ex3);
					ThrowGenericQueryException(operationName);
					throw;
				}
				catch (FaultException<QueryPipelineFault> ex4)
				{
					ProbeBeforeNextInvocation(text);
					QueryPipelineErrorHandler.HandleQueryPipelineFaultInSsaProxy(ex4, operationName);
					ThrowGenericQueryException(operationName);
					throw;
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(1684758837u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, Logs.ExceptionInfo(ex5));
					if (val != null && !operationName.Equals("RecordClick", StringComparison.OrdinalIgnoreCase))
					{
						val.Status = (SPServiceLoadBalancerStatus)1;
					}
					ProbeBeforeNextInvocation(text);
					ThrowGenericQueryException(operationName);
					throw;
				}
				finally
				{
					if (channel2.State != CommunicationState.Closed)
					{
						channel2.Abort();
					}
				}
				if (flag)
				{
					continue;
				}
				long elapsedMilliseconds4 = stopwatch.ElapsedMilliseconds;
				if (elapsedMilliseconds4 > timeoutInMilliseconds)
				{
					TimedOut(operationName, timeoutInMilliseconds);
				}
				if (hashSet != null)
				{
					if (hashSet.Contains(endpointAddress))
					{
						hashSet.Clear();
						if (num == 0)
						{
							num = 100;
						}
						else
						{
							num *= 2;
							if (num > 60000)
							{
								num = 60000;
							}
						}
						if (elapsedMilliseconds4 + num > timeoutInMilliseconds)
						{
							TimedOut(operationName, timeoutInMilliseconds);
						}
						Thread.Sleep(num);
					}
				}
				else
				{
					hashSet = new HashSet<Uri>();
					num = 0;
				}
				hashSet.Add(endpointAddress);
			}
			catch (Exception ex6)
			{
				Guid guid = ULS.CorrelationGet();
				string text2 = ex6.ToString();
				if (text2.Length > 1536)
				{
					text2 = text2.Substring(0, 1536);
				}
				ULSEvent.eventQueryError.Send(((SPPersistedObject)this).Id.ToString(), guid.ToString(), operationName, text2);
				throw;
			}
			finally
			{
				if (val != null)
				{
					val.EndOperation();
				}
			}
		}
		return result;
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated)
	{
		throw new InvalidOperationException("Call InvokeDiscoveryActions that accepts SPSite");
	}

	internal DiscoveryActionStatus[] InvokeDiscoveryActions(SPSite discoveryConsole, DiscoveryAction[] actions)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		bool userInitiated = true;
		if (discoveryConsole == null)
		{
			throw new ArgumentNullException("discoveryConsole");
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			userInitiated = true;
		}
		else
		{
			userInitiated = false;
		}
		ULS.SendTraceTag(17437443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplicationProxy::InvokeDiscoveryActions-UserInitiated: {0}", userInitiated);
		SPAudit audit = discoveryConsole.Audit;
		audit.UseAuditFlagCache = true;
		if ((audit.AuditFlags & 0x2000) != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < actions.Length; i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "CaseId='{0}';FederationId='{1}';ContainerId='{2}';ActionType='{3}'", actions[i].CaseId.ToString(), actions[i].FederationId.ToString(), actions[i].ContainerId, actions[i].ActionType);
			}
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				audit.WriteAuditEvent(StringResourceManager.GetString(LocStringId.Discovery_AuditEventInvokeDiscoveryActions), StringResourceManager.GetString(LocStringId.Discovery_AuditSourceInvokeDiscoveryActions), ((SPMember)SPContext.Current.Web.CurrentUser).ID, stringBuilder.ToString());
			}
			else
			{
				audit.WriteAuditEvent(StringResourceManager.GetString(LocStringId.Discovery_AuditEventInvokeDiscoveryActions), StringResourceManager.GetString(LocStringId.Discovery_AuditSourceInvokeDiscoveryActions), stringBuilder.ToString());
			}
		}
		Guid rawPartitionId = GetRawPartitionId(discoveryConsole);
		return DoWebServiceBackedOperation("InvokeDiscoveryActions", (ISearchServiceApplication serviceApplication) => serviceApplication.InvokeDiscoveryActions(discoveryConsole.ID, rawPartitionId, actions, userInitiated));
	}

	public DiscoverySource[] ValidateSources(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, string filter, Dictionary<string, string> properties)
	{
		return DoWebServiceBackedOperation("ValidateSources", (ISearchServiceApplication serviceApplication) => serviceApplication.ValidateSources(discoveryConsoleId, rawPartitionId, sourceType, filter, properties));
	}

	public DiscoverySource[] ValidateSources(SPSite discoveryConsole, string sourceType, string filter, Dictionary<string, string> properties)
	{
		if (discoveryConsole == null)
		{
			throw new ArgumentNullException("discoveryConsole");
		}
		return ValidateSources(discoveryConsole.ID, GetRawPartitionId(discoveryConsole), sourceType, filter, properties);
	}

	public DiscoverySource[] GetHoldStatus(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> properties)
	{
		return DoWebServiceBackedOperation("GetHoldStatus", (ISearchServiceApplication serviceApplication) => serviceApplication.GetHoldStatus(discoveryConsoleId, rawPartitionId, sourceType, holdId, properties));
	}

	public DiscoverySource[] GetHoldStatus(SPSite discoveryConsole, string sourceType, Guid holdId, Dictionary<string, string> properties)
	{
		if (discoveryConsole == null)
		{
			throw new ArgumentNullException("discoveryConsole");
		}
		return GetHoldStatus(discoveryConsole.ID, GetRawPartitionId(discoveryConsole), sourceType, holdId, properties);
	}

	public DiscoveryAction[] GetDiscoveryActions(Guid rawPartitionId)
	{
		return DoWebServiceBackedOperation("GetDiscoveryActions", (ISearchServiceApplication serviceApplication) => serviceApplication.GetDiscoveryActions(rawPartitionId));
	}

	public DiscoveryAction[] GetDiscoveryActions()
	{
		return GetDiscoveryActions(Guid.Empty);
	}

	public void ReportDiscoveryActionStatus(Guid rawPartitionId, DiscoveryActionStatus[] status)
	{
		DoWebServiceBackedOperation("ReportDiscoveryActionStatus", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ReportDiscoveryActionStatus(rawPartitionId, status);
			return 1;
		});
	}

	public void ReportDiscoveryActionStatus(DiscoveryActionStatus[] status)
	{
		ReportDiscoveryActionStatus(Guid.Empty, status);
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid rawPartitionId)
	{
		return DoWebServiceBackedOperation("GetAllStatus", (ISearchServiceApplication serviceApplication) => serviceApplication.GetAllStatus(rawPartitionId));
	}

	public DiscoveryActionStatus[] GetAllStatus()
	{
		return GetAllStatus(Guid.Empty);
	}

	public void ClearDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds)
	{
		throw new InvalidOperationException("Call ClearDiscoveryActions that accepts SPSite");
	}

	public void ClearDiscoveryActions(SPSite discoveryConsole, Guid[] actionIds)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (discoveryConsole == null)
		{
			throw new ArgumentNullException("discoveryConsole");
		}
		SPAudit audit = discoveryConsole.Audit;
		audit.UseAuditFlagCache = true;
		int num = 3950;
		if ((audit.AuditFlags & 0x2000) != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < actionIds.Length; i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "actionId='{0}'", new object[1] { actionIds[i].ToString() });
				if (stringBuilder.Length > num)
				{
					WriteAuditData(audit, stringBuilder.ToString());
					stringBuilder.Length = 0;
				}
			}
			if (stringBuilder.Length > 0)
			{
				WriteAuditData(audit, stringBuilder.ToString());
			}
		}
		Guid rawPartitionId = GetRawPartitionId(discoveryConsole);
		DoWebServiceBackedOperation("ClearDiscoveryActions", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ClearDiscoveryActions(discoveryConsole.ID, rawPartitionId, actionIds);
			return 1;
		});
	}

	private void WriteAuditData(SPAudit audit, string auditData)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			audit.WriteAuditEvent(StringResourceManager.GetString(LocStringId.Discovery_AuditEventClearDiscoveryActions), StringResourceManager.GetString(LocStringId.Discovery_AuditSourceClearDiscoveryActions), ((SPMember)SPContext.Current.Web.CurrentUser).ID, auditData);
		}
		else
		{
			audit.WriteAuditEvent(StringResourceManager.GetString(LocStringId.Discovery_AuditEventClearDiscoveryActions), StringResourceManager.GetString(LocStringId.Discovery_AuditSourceClearDiscoveryActions), auditData);
		}
	}

	public void ClearOldDiscoveryActions()
	{
		DoWebServiceBackedOperation("ClearOldDiscoveryActions", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ClearOldDiscoveryActions();
			return 1;
		});
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(Guid partitionId, Guid discoveryConsoleId, string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		return DoWebServiceBackedOperation("GetNonIndexableItemStatistics", (ISearchServiceApplication serviceApplication) => serviceApplication.GetNonIndexableItemStatistics(partitionId, discoveryConsoleId, mailboxes, federationSettings));
	}

	internal Dictionary<string, long> GetNonIndexableItemStatistics(SPSite discoveryConsole, string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		if (discoveryConsole == null)
		{
			throw new ArgumentNullException("discoveryConsole");
		}
		return GetNonIndexableItemStatistics(GetRawPartitionId(discoveryConsole), discoveryConsole.ID, mailboxes, federationSettings);
	}

	private Guid GetRawPartitionId(SPSite site)
	{
		Guid siteSubscriptionId = Guid.Empty;
		if (site.SiteSubscription != null)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id);
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)this, siteSubscriptionId);
	}

	private FederationConfig CreateExchangeConfig()
	{
		SourceRecord sourceRecord = null;
		try
		{
			SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPSite, SPContext.Current.Web);
			sourceRecord = new SourceRecord();
			sourceRecord.Active = true;
			sourceRecord.ConnectionUrlTemplate = "";
			sourceRecord.Name = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderName;
			sourceRecord.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderGuid;
			sourceRecord.MaximumResponseLength = int.MaxValue;
			sourceRecord.Owner = owner;
			sourceRecord.ConnectionTimeout = 100000;
			sourceRecord.CreatedDate = DateTime.UtcNow;
			sourceRecord.LastModifiedDate = DateTime.UtcNow;
			AddResultSource(sourceRecord);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365078u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryManager--Exception when creating Exchange source: {0}", ex.ToString());
			return null;
		}
		return GetFederationConfigFromSource(sourceRecord);
	}

	private static FederationConfig GetFederationConfigFromSource(SourceRecord source)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FederationConfig val = new FederationConfig();
		val.Id = source.Id;
		val.Type = DiscoveryFederationConstants.ExchangeFederationType;
		val.WebserviceUrl = source.ConnectionUrlTemplate;
		return val;
	}

	public List<Uri> GetCtsEndpointAddresses()
	{
		return DoWebServiceBackedOperation("GetCtsEndpointAddresses", (ISearchServiceApplication serviceApplication) => serviceApplication.GetCtsEndpointAddresses());
	}

	internal void InvokeSubmitDocumentPreviewMetadata(Guid tenantId, Guid documentId, long searchDocId, PreviewMetadataInfo previewMetadataInfo)
	{
		DoWebServiceBackedOperation("SubmitDocumentPreviewMetadata", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SubmitDocumentPreviewMetadata(tenantId, documentId, searchDocId, previewMetadataInfo);
			return 0;
		});
	}

	internal void InvokeSubmitDocumentPreviewMetadataEx(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocId, PreviewMetadataInfo previewMetadataInfo)
	{
		DoWebServiceBackedOperation("SubmitDocumentPreviewMetadataEx", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SubmitDocumentPreviewMetadataEx(tenantId, documentId, webId, siteId, listId, crawlUrl, searchDocId, previewMetadataInfo);
			return 0;
		});
	}

	public void SubmitDocumentPreviewMetadata(Guid tenantId, Guid documentId, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		InvokeSubmitDocumentPreviewMetadata(tenantId, documentId, searchDocumentId, previewMetadataInfo);
	}

	public void SubmitDocumentPreviewMetadataEx(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		InvokeSubmitDocumentPreviewMetadataEx(tenantId, documentId, webId, siteId, listId, crawlUrl, searchDocumentId, previewMetadataInfo);
	}

	public IEnumerable<byte[]> ValidContentEncryptionCertificates(Guid tenantId)
	{
		ULS.SendTraceTag(7124246u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push encryption (proxy): Getting certificates for tenant {0} with user '{1}'", tenantId, SearchServiceApplication.GetCurrentUserString());
		return DoWebServiceBackedOperation("ValidContentEncryptionCertificates", asService: true, delegate(ISearchServiceApplication serviceApplication)
		{
			List<byte[]> list = serviceApplication.ValidContentEncryptionCertificates(tenantId).ToList();
			ULS.SendTraceTag(7124247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push encryption (proxy): Found {0} certificates for tenant {1} with user '{2}'", list.Count(), tenantId, SearchServiceApplication.GetCurrentUserString());
			return list;
		});
	}

	public List<string> GetEmailDigestRecipients(Guid? tenantId)
	{
		return DoWebServiceBackedOperation("GetEmailDigestRecipients", (ISearchServiceApplication serviceApplication) => serviceApplication.GetEmailDigestRecipients(tenantId));
	}

	public void UpdateEmailDigestSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		DoWebServiceBackedOperation("UpdateEmailDigestSentTime", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateEmailDigestSentTime(updatedPeople, tenantId);
			return 0;
		});
	}

	public List<ViralNotificationRecipient> GetViralNotificationRecipients(Guid? tenantId)
	{
		return DoWebServiceBackedOperation("GetViralNotificationRecipients", (ISearchServiceApplication serviceApplication) => serviceApplication.GetViralNotificationRecipients(tenantId));
	}

	public void UpdateViralNotificationSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		DoWebServiceBackedOperation("UpdateViralNotificationSentTime", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateViralNotificationSentTime(updatedPeople, tenantId);
			return 0;
		});
	}

	internal bool CheckAdminAccess()
	{
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null)
		{
			bool flag = false;
			SPServiceContext current2 = SPServiceContext.Current;
			if (current2 != (SPServiceContext)null)
			{
				if (current.HasFullControl(current2))
				{
					SPAppPrincipal appPrincipal = current.GetAppPrincipal(current2);
					ULS.SendTraceTag(7082452u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Manage push tenant: admin access granted for full control app: appId={0}, clientId={1}, appOnly={2}, appPrincipal={3}", current.AppIdentifier, current.ClientId, current.IsAppOnlyRequest, (appPrincipal == null) ? "(null)" : appPrincipal.DisplayName);
					flag = true;
				}
				if (!flag)
				{
					SPAppPrincipal appPrincipal2 = current.GetAppPrincipal(current2);
					if (appPrincipal2 != null && SPContext.Current != null)
					{
						SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
						SPAppPrincipalPermissionKind appPrincipalSiteSubscriptionContentPermission = val.GetAppPrincipalSiteSubscriptionContentPermission(appPrincipal2);
						flag = (int)appPrincipalSiteSubscriptionContentPermission == 4 || (int)appPrincipalSiteSubscriptionContentPermission == 5;
						ULS.SendTraceTag(8239324u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Manage push tenant: admin access granted for app with tenant manage/full control permission: appId={0}, clientId={1}, appOnly={2}, appPrincipal={3}", current.AppIdentifier, current.ClientId, current.IsAppOnlyRequest, appPrincipal2.DisplayName);
					}
					else
					{
						ULS.SendTraceTag(23668895u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "appPrincipal or SPContext.Current is set to null");
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			if (current.IsAppOnlyRequest)
			{
				return true;
			}
		}
		bool isTenantAdmin = false;
		SPContext current3 = SPContext.Current;
		if (current3 != null)
		{
			SPSite currentSite = current3.Site;
			if (current3.Site != null && current3.Site.RootWeb != null)
			{
				string currentUser = ((SPPrincipal)current3.Site.RootWeb.CurrentUser).LoginName;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					CheckTenantAdminAccess(currentSite, currentUser, out isTenantAdmin);
				});
				ULS.SendTraceTag(7082453u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Manage push tenant: admin access for user {0} based on access rights to tenant admin page: {1}", currentUser, isTenantAdmin ? "granted" : "denied");
			}
			else
			{
				ULS.SendTraceTag(23668896u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site or RootWeb value is set to null ");
			}
		}
		else
		{
			ULS.SendTraceTag(23668897u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SPContext value for the thread {0} is null", Thread.CurrentThread.ManagedThreadId);
		}
		return isTenantAdmin;
	}

	internal bool CheckAppContentReadAccess(SPWeb web)
	{
		return CheckAppContentReadAccess(web, throwIfUnauthorized: false);
	}

	internal bool CheckAppContentReadAccess(SPWeb web, bool throwIfUnauthorized)
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		SPServiceContext current2 = SPServiceContext.Current;
		if (current == null || current2 == (SPServiceContext)null || !current.IsAppOnlyRequest)
		{
			ULS.SendTraceTag(17147548u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CheckAppContentReadAccess: No read access, appContext is {0}, serviceContext is {1}, app only {2}.", (current == null) ? "null" : "not null", (current2 == (SPServiceContext)null) ? "null" : "not null", (current == null) ? "null" : current.IsAppOnlyRequest.ToString());
			return false;
		}
		SPAppPrincipal appPrincipal = current.GetAppPrincipal(current2);
		if (current.HasFullControl(current2))
		{
			ULS.SendTraceTag(17147549u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CheckAppContentReadAccess: Read access granted for full control app: appId={0}, clientId={1}, appOnly={2}, appPrincipal={3}", current.AppIdentifier, current.ClientId, current.IsAppOnlyRequest, (appPrincipal == null) ? "(null)" : appPrincipal.DisplayName);
			return true;
		}
		if (web == null)
		{
			ULS.SendTraceTag(17147550u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CheckAppContentReadAccess: No read access, web is null");
			return false;
		}
		bool flag = AppPermissionProvider.HasTenantReadPermission(current2, current);
		ULS.SendTraceTag(17147551u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CheckAppContentReadAccess: Read access {0} for AppPrincipal {1}", flag ? "granted" : "denied", appPrincipal.NameIdentifier);
		if (!flag && throwIfUnauthorized)
		{
			throw new UnauthorizedAccessException("Application does not have administrative permissions in tenant");
		}
		return flag;
	}

	private static bool IsFarmAdmin()
	{
		return SPFarm.Local.CurrentUserIsAdministrator();
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public void PreparePushTenant(PushTenantInformation tenantInfo)
	{
		throw new NotImplementedException();
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public PushTenantInformation GetPushTenantInfo(Guid siteSubscriptionId)
	{
		throw new NotImplementedException();
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public HybridOnboardingInformation GetHybridOnboardingInformation(Guid siteSubscriptionId)
	{
		throw new NotImplementedException();
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public void OnboardCloudHybridSearchTenant(HybridOnboardingInformation onboardingInfo)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchHybridOnboarding, "3/7/2016", "Scs_HybridOnboarding"))
		{
			if (!CheckAdminAccess())
			{
				throw new UnauthorizedAccessException("Onboarding must be performed by tenant admin.");
			}
			OnboardCloudHybridSearchTenantInternal(onboardingInfo);
			return;
		}
		throw new NotImplementedException();
	}

	internal void OnboardCloudHybridSearchTenantInternal(HybridOnboardingInformation onboardingInfo)
	{
		try
		{
			DoWebServiceBackedOperation("OnboardCloudHybridSearchTenant", asService: true, delegate(ISearchServiceApplication serviceApplication)
			{
				serviceApplication.OnboardCloudHybridSearchTenant(onboardingInfo);
				return 0;
			});
		}
		catch (Exception)
		{
			PushTenantInformation tenantInfo = onboardingInfo.ToPushTenantInformation();
			DoWebServiceBackedOperation("PreparePushTenant", asService: true, delegate(ISearchServiceApplication serviceApplication)
			{
				serviceApplication.PreparePushTenant(tenantInfo);
				return 0;
			});
		}
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public PushTenantServiceInfo GetPushServiceInfo(Guid siteSubscriptionId)
	{
		return DoWebServiceBackedOperation("GetPushServiceInfo", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetPushServiceInfo(siteSubscriptionId));
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public ArrayList GetScsEndPointInfo()
	{
		if (!IsFarmAdmin() && !CheckAdminAccess())
		{
			throw new UnauthorizedAccessException("GetScsEndPointInfo can only be performed by farm or tenant admin");
		}
		return DoWebServiceBackedOperation("GetScsEndPointInfo", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetScsEndPointInfo());
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public long DeleteAllHybridContentForTenant(Guid siteSubscriptionId)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchHybridPurge, "3/7/2016", "Scs_HybridPurge"))
		{
			if (!CheckAdminAccess())
			{
				throw new UnauthorizedAccessException("Hybrid content deletion can only be performed by tenant admin.");
			}
			return DoWebServiceBackedOperation("DeleteAllHybridContentForTenant", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.DeleteAllHybridContentForTenant(siteSubscriptionId));
		}
		throw new NotImplementedException();
	}

	public HybridTenantInformation RefeedAllHybridContentForTenants(List<Guid> siteSubscriptionIds)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchHybridRefeed, "01/08/2018", "Scs_HybridRefeed"))
		{
			return DoWebServiceBackedOperation("RefeedAllHybridContentForTenant", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.RefeedAllHybridContentForTenants(siteSubscriptionIds));
		}
		throw new NotImplementedException();
	}

	public List<RefeedTenantInformation> GetTenantsWithHybridContent(Guid? siteSubscriptionId)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchHybridRefeed, "01/08/2018", "Scs_HybridRefeed"))
		{
			return DoWebServiceBackedOperation("GetTenantsWithHybridContent", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetTenantsWithHybridContent(siteSubscriptionId));
		}
		throw new NotImplementedException();
	}

	public HybridTenantInformation RefeedAllHybridContentForTenant(Guid siteSubscription)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchRefeedAllHybridContentForTenant, "01/08/2018", "Scs_RefeedAllHybridContentForTenant"))
		{
			HybridTenantInformation hybridTenantInformation = new HybridTenantInformation();
			List<RefeedTenantInformation> tenantsWithHybridContent = GetTenantsWithHybridContent(siteSubscription);
			if (tenantsWithHybridContent != null && tenantsWithHybridContent.Count > 0)
			{
				RefeedTenantInformation refeedTenantInformation = tenantsWithHybridContent.FirstOrDefault();
				if (refeedTenantInformation.Documents > 0)
				{
					List<Guid> list = new List<Guid>();
					list.Add(new Guid(refeedTenantInformation.TenantId));
					List<Guid> list2 = list;
					if (list2.Count > 0)
					{
						hybridTenantInformation = RefeedAllHybridContentForTenants(list2);
						if (hybridTenantInformation.TaskId != 0)
						{
							foreach (RefeedTenantInformation refeedTenant in hybridTenantInformation.RefeedTenants)
							{
								if (refeedTenantInformation.TenantId.Equals(refeedTenant.TenantId, StringComparison.InvariantCultureIgnoreCase))
								{
									refeedTenant.Documents = refeedTenantInformation.Documents;
									break;
								}
							}
						}
					}
					else
					{
						hybridTenantInformation.TaskId = 1L;
					}
				}
				else
				{
					hybridTenantInformation.TaskId = 1L;
				}
			}
			return hybridTenantInformation;
		}
		throw new NotImplementedException();
	}

	public long GetHybridRefeedStatus(long taskId)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchHybridRefeed, "01/08/2018", "Scs_GetHybridRefeedStatus"))
		{
			return DoWebServiceBackedOperation("GetHybridRefeedStatus", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetHybridRefeedStatus(taskId));
		}
		throw new NotImplementedException();
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public void SaveCustomSensitiveTypeDefinition(Guid tenantId, string definition)
	{
		if (definition == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (string.IsNullOrWhiteSpace(definition))
		{
			throw new ArgumentException("defition cannot be empty.");
		}
		if (!IsFarmAdmin() && !CheckAdminAccess())
		{
			throw new UnauthorizedAccessException("Custom sensitive type definition can only be updated by tenant admin.");
		}
		DoWebServiceBackedOperation("SaveCustomSensitiveTypeDefinition", asService: true, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SaveCustomSensitiveTypeDefinition(tenantId, definition);
			return 0;
		});
	}

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	public void DeleteCustomSensitiveTypeDefinition(Guid tenantId)
	{
		if (!IsFarmAdmin() && !CheckAdminAccess())
		{
			throw new UnauthorizedAccessException("Custom sensitive type definition can only be deleted by tenant admin.");
		}
		DoWebServiceBackedOperation("DeleteCustomSensitiveTypeDefinition", asService: true, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteCustomSensitiveTypeDefinition(tenantId);
			return 0;
		});
	}

	public TenantClassificationConfiguration GetTenantClassificationConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		if (!IsFarmAdmin() && !CheckAdminAccess())
		{
			throw new UnauthorizedAccessException("Tenant classification configuration can only be updated by tenant admin.");
		}
		return DoWebServiceBackedOperation("DeleteCustomSensitiveTypeDefinition", asService: true, (ISearchServiceApplication serviceApplication) => serviceApplication.GetTenantClassificationConfiguration(tenantId, siteSubscriptionId));
	}

	public void UpdateTenantClassification(TenantClassificationConfiguration classificationConfig)
	{
		if (classificationConfig == null)
		{
			throw new ArgumentNullException("classificationConfig");
		}
		if (!IsFarmAdmin() && !CheckAdminAccess())
		{
			throw new UnauthorizedAccessException("Tenant classification configuration can only be updated by tenant admin.");
		}
		DoWebServiceBackedOperation("DeleteCustomSensitiveTypeDefinition", asService: true, delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpdateTenantClassification(classificationConfig);
			return 0;
		});
	}

	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		DoWebServiceBackedOperation("AddSearchSubscriptionSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.AddSearchSubscriptionSettings(tenantId, settings);
			return 0;
		});
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		DoWebServiceBackedOperation("RemoveSearchSubscriptionSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveSearchSubscriptionSettings(tenantId, forceRemove);
			return 0;
		});
	}

	public SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		return DoWebServiceBackedOperation("ExportSearchSubscriptionSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.ExportSearchSubscriptionSettings(owningScope));
	}

	public void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings)
	{
		DoWebServiceBackedOperation("ImportSearchSubscriptionSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ImportSearchSubscriptionSettings(owningScope, searchSubscriptionSettingsConfigurationSettings);
			return 0;
		});
	}

	public void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		DoWebServiceBackedOperation("DeleteSearchSubscriptionSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.DeleteSearchSubscriptionSettings(owningScope);
			return 0;
		});
	}

	public void InitializeTenant(Guid tenantId, Guid realmId)
	{
		DoWebServiceBackedOperation("InitializeTenant", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.InitializeTenant(tenantId, realmId);
			return 0;
		});
	}

	public void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		DoWebServiceBackedOperation("UpsertSearchTenantSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.UpsertSearchTenantSettings(tenantId, settings);
			return 0;
		});
	}

	public void SetSearchTenantActive(Guid tenantId)
	{
		DoWebServiceBackedOperation("SetSearchTenantActive", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetSearchTenantActive(tenantId);
			return 0;
		});
	}

	public void SetSearchTenantInactive(Guid tenantId)
	{
		DoWebServiceBackedOperation("SetSearchTenantInactive", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetSearchTenantInactive(tenantId);
			return 0;
		});
	}

	public void SetSearchTenantReadonly(Guid tenantId)
	{
		DoWebServiceBackedOperation("SetSearchTenantReadonly", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetSearchTenantReadonly(tenantId);
			return 0;
		});
	}

	public void SetSearchTenantReadWrite(Guid tenantId)
	{
		DoWebServiceBackedOperation("SetSearchTenantReadWrite", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetSearchTenantReadWrite(tenantId);
			return 0;
		});
	}

	public void RemoveSearchTenantSettingsProperties(Guid tenantId, IEnumerable<string> properties)
	{
		DoWebServiceBackedOperation("RemoveSearchTenantSettingsProperties", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveSearchTenantSettingsProperties(tenantId, properties);
			return 0;
		});
	}

	public void ImportSearchTenantSettings(SearchTenantSettings settings)
	{
		DoWebServiceBackedOperation("ImportSearchTenantSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.ImportSearchTenantSettings(settings);
			return 0;
		});
	}

	public SearchTenantSettings ExportSearchTenantSettings(Guid tenantId)
	{
		return DoWebServiceBackedOperation("ExportSearchTenantSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.ExportSearchTenantSettings(tenantId));
	}

	public SearchTaxonomySets GetSearchTaxonomySets()
	{
		return DoWebServiceBackedOperation("GetSearchTaxonomySets", (ISearchServiceApplication serviceApplication) => serviceApplication.GetSearchTaxonomySets());
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId = false)
	{
		DoWebServiceBackedOperation("SetTenantRoutingSettings", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.SetTenantRoutingSettings(tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId);
			return 0;
		});
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId = false)
	{
		return DoWebServiceBackedOperation("GetTenantRoutingSettings", (ISearchServiceApplication serviceApplication) => serviceApplication.GetTenantRoutingSettings(tenantId, realmIdInsteadOfTenantId));
	}

	public void PushSearchTaxonomyUpdate(IEnumerable<SearchTaxonomyUpdate> updates)
	{
		DoWebServiceBackedOperation("PushSearchTaxonomyUpdate", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.PushSearchTaxonomyUpdate(updates);
			return 0;
		});
	}

	public void RemoveOldTaxonomyTerms()
	{
		DoWebServiceBackedOperation("RemoveOldTaxonomyterms", delegate(ISearchServiceApplication serviceApplication)
		{
			serviceApplication.RemoveOldTaxonomyTerms();
			return 0;
		});
	}

	public bool IsSPSearchPropertySet(string propertyName)
	{
		SPSearchConfig val = null;
		try
		{
			val = SPSearchConfig.Instance;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23476230u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IsSPSearchPropertySet: Caught exception when getting the SPSearchConfig (ArgumentNullEx expected if config object is not created). {0}", ex);
			return false;
		}
		try
		{
			string text = (((SPPersistedObject)(object)val != (SPPersistedObject)null) ? val.GetProperty(propertyName) : null);
			ULS.SendTraceTag(23476231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IsSPSearchPropertySet: Value for {1} is {0}", text ?? "empty", propertyName);
			if (text != null && text.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(23476232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IsSPSearchPropertySet: SPSearchConfig property {0} found and it can be used", propertyName);
				return true;
			}
			ULS.SendTraceTag(23476233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IsSPSearchPropertySet: {0} property not set to true - will return false", propertyName);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23476234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IsSPSearchPropertySet: Caught exception when getting the SPSearchConfig property {0}, {1}", propertyName, ex2);
		}
		return false;
	}

	private void ConvertCrawlLogToBackCompatible(DataTable dt)
	{
		dt.Columns.Add("URLID", typeof(long));
		dt.Columns.Add("ContentSourceID", typeof(int));
		dt.Columns.Add("PartitionID", typeof(int));
		dt.Columns.Add("HostID", typeof(int));
		dt.Columns.Add("ErrorID", typeof(int));
		dt.Columns.Add("LogLevel", typeof(int));
		dt.Columns.Add("ExclusionReason", typeof(int));
		dt.Columns.Add("ErrorLevel", typeof(int));
		dt.Columns.Add("LastRepositoryModifiedTime", typeof(long));
		dt.Columns.Add("StatusMessage", typeof(string));
		DataColumn dataColumn = new DataColumn("TimeStampUtc", typeof(DateTime));
		dataColumn.DateTimeMode = DataSetDateTime.Utc;
		dt.Columns.Add(dataColumn);
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				int num = 0;
				if ((int)row["ErrorCode"] < 0)
				{
					num = 2;
				}
				int num2 = 0;
				if ((string)row["AccessData"] == "Site" || (string)row["AccessData"] == "Web")
				{
					num2 = 3;
				}
				else if ((string)row["AccessData"] == "ContentDatabase")
				{
					num2 = 2;
				}
				row["URLID"] = (long)row["DocID"];
				row["ContentSourceID"] = 1;
				row["PartitionID"] = 1;
				row["HostID"] = 1;
				row["ErrorID"] = (int)row["ErrorCode"];
				row["LogLevel"] = num2;
				row["ExclusionReason"] = 0;
				row["ErrorLevel"] = num;
				row["LastRepositoryModifiedTime"] = ((row["SPItemModifiedTime"] == DBNull.Value) ? 0 : ((DateTime)row["SPItemModifiedTime"]).ToFileTime());
				row["StatusMessage"] = "";
				row["TimeStampUtc"] = (DateTime)row["TimeStamp"];
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23675034u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ConvertCrawlLogToBackCompatible: Caught exception when adding data for columns for backcompat. Will return the current state. {0}", ex);
		}
	}

	private void LogUrlType(string displayUrl)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		string text = displayUrl;
		try
		{
			string uriString = (displayUrl.EndsWith("*") ? displayUrl.Substring(0, displayUrl.Length - 1) : displayUrl);
			Uri uri = new Uri(uriString);
			displayUrl = uri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
			if (uri.Segments.Length == 1 && uri.Segments[0].Equals("/") && displayUrl.IndexOf('?') == -1)
			{
				displayUrl = displayUrl.Substring(0, displayUrl.Length - 1);
			}
			SPSite val = new SPSite(displayUrl);
			try
			{
				if (val == null)
				{
					ULS.SendTraceTag(23708802u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: Unable to find the site for {0}. This is not expected.", text);
					return;
				}
				Uri uri2 = new Uri(val.Url);
				if (uri.AbsolutePath == "/")
				{
					ULS.SendTraceTag(23708803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: Tenant root site collection was provided, {0}", text);
				}
				else if (val.Url.Equals(displayUrl, StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(23708804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: A non-root site collection was provided, {0}", text);
				}
				else if (uri2.AbsolutePath == "/")
				{
					ULS.SendTraceTag(23708805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: A path inside the tenant root site collection was provided, {0}", text);
				}
				else
				{
					ULS.SendTraceTag(23708806u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: A path inside a non root site collection was provided, {0}", text);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23708807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCrawledURLs: Caught exception when logging the URL type for {0}; will ignore the exception {1}", text, ex);
		}
	}
}
