namespace Microsoft.SharePoint.Diagnostics;

internal class ULSCat : ULSCatBase
{
	private static ULSCat _msoulscat_Unknown;

	private static ULSCat _msoulscatUnknown;

	private static ULSCat _msoulscat_SEARCH_Admin;

	private static ULSCat _msoulscat_SEARCH_Backup;

	private static ULSCat _msoulscat_SEARCH_CB;

	private static ULSCat _msoulscat_SEARCH_DSSLogin;

	private static ULSCat _msoulscat_SEARCH_EventLog;

	private static ULSCat _msoulscat_SEARCH_FeatureExtractorPlugin;

	private static ULSCat _msoulscat_SEARCH_Featurization;

	private static ULSCat _msoulscat_SEARCH_FTE;

	private static ULSCat _msoulscat_SEARCH_IDXPIChunkBuffer;

	private static ULSCat _msoulscat_SEARCH_IDXPIDestruction;

	private static ULSCat _msoulscat_SEARCH_IDXPIEventLog;

	private static ULSCat _msoulscat_SEARCH_IDXPIFTECursor;

	private static ULSCat _msoulscat_SEARCH_IDXPIGlobalObjectManager;

	private static ULSCat _msoulscat_SEARCH_IDXPIPerfCntr;

	private static ULSCat _msoulscat_SEARCH_IDXPIPlugin;

	private static ULSCat _msoulscat_SEARCH_IDXPIPropMapper;

	private static ULSCat _msoulscat_SEARCH_IDXPIUpgrade;

	private static ULSCat _msoulscat_SEARCH_IDXPIWords;

	private static ULSCat _msoulscat_SEARCH_PerfCounter_Common;

	private static ULSCat _msoulscat_SEARCH_PerfCounter_FaultInjection;

	private static ULSCat _msoulscat_SEARCH_Query;

	private static ULSCat _msoulscat_SEARCH_Query_Processor;

	private static ULSCat _msoulscat_SEARCH_RetailAdmin;

	private static ULSCat _msoulscat_SEARCH_RetailComponentSelection;

	private static ULSCat _msoulscat_SEARCH_RetailExceptions;

	private static ULSCat _msoulscat_SEARCH_RetailFiles;

	private static ULSCat _msoulscat_SEARCH_RetailFilter;

	private static ULSCat _msoulscat_SEARCH_RetailIndexingMaps;

	private static ULSCat _msoulscat_SEARCH_RetailNoiseWords;

	private static ULSCat _msoulscat_SEARCH_RetailPHInternal;

	private static ULSCat _msoulscat_SEARCH_RetailPHOutput;

	private static ULSCat _msoulscat_SEARCH_RetailQuery;

	private static ULSCat _msoulscat_SEARCH_RetailQueryComponentSelection;

	private static ULSCat _msoulscat_SEARCH_RetailQueryNoise;

	private static ULSCat _msoulscat_SEARCH_RetailQueryQP;

	private static ULSCat _msoulscat_SEARCH_RetailQueryRange;

	private static ULSCat _msoulscat_SEARCH_RetailQueryRank;

	private static ULSCat _msoulscat_SEARCH_RetailQueryThesaurus;

	private static ULSCat _msoulscat_SEARCH_RetailQueryWords;

	private static ULSCat _msoulscat_SEARCH_RetailWordSink;

	private static ULSCat _msoulscat_SEARCH_RichErrorReporting;

	private static ULSCat _msoulscat_SEARCH_ScopesCompilation;

	private static ULSCat _msoulscat_SEARCH_ScopesPlugin;

	private static ULSCat _msoulscat_SEARCH_ScopesQuery;

	private static ULSCat _msoulscat_SEARCH_Trace;

	private static ULSCat _msoulscat_SEARCH_Tripoli_BigTable;

	private static ULSCat _msoulscat_SEARCH_Tripoli_BitStm;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Cat;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Content_Index;

	private static ULSCat _msoulscat_SEARCH_Tripoli_CU;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Cursor;

	private static ULSCat _msoulscat_SEARCH_Tripoli_DocSum;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Exceptions;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Falloc;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Filter;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Filter_Registration;

	private static ULSCat _msoulscat_SEARCH_Tripoli_FilterWids;

	private static ULSCat _msoulscat_SEARCH_Tripoli_FindFirst;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Fresh_List;

	private static ULSCat _msoulscat_SEARCH_Tripoli_FSNotify;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Heap;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Key_Maker;

	private static ULSCat _msoulscat_SEARCH_Tripoli_KeyList;

	private static ULSCat _msoulscat_SEARCH_Tripoli_MergeLog;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Noise;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Normalize;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Parse;

	private static ULSCat _msoulscat_SEARCH_Tripoli_PComp;

	private static ULSCat _msoulscat_SEARCH_Tripoli_PDir;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Pending;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Perf;

	private static ULSCat _msoulscat_SEARCH_Tripoli_PidTable;

	private static ULSCat _msoulscat_SEARCH_Tripoli_PropStore;

	private static ULSCat _msoulscat_SEARCH_Tripoli_PropTime;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Proxy;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Query;

	private static ULSCat _msoulscat_SEARCH_Tripoli_QUtil;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Range_Query;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Regex;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Results;

	private static ULSCat _msoulscat_SEARCH_Tripoli_RowTime;

	private static ULSCat _msoulscat_SEARCH_Tripoli_SecStore;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Srch;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Thesaurus;

	private static ULSCat _msoulscat_SEARCH_Tripoli_VA;

	private static ULSCat _msoulscat_SEARCH_Tripoli_WidList;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Words;

	private static ULSCat _msoulscat_SEARCH_Tripoli_Workids;

	private static ULSCat _msoulscat_SEARCH_Tripoli_YACC;

	private static ULSCat _msoulscat_SEARCH_TripoliBufferCache;

	private static ULSCat _msoulscat_SEARCH_Used_Component;

	private static ULSCat _msoulscat_SEARCH_Events;

	private static ULSCat _msoulscat_SEARCH_Indexer_Events;

	private static ULSCat _msoulscat_SEARCH_QueryProcessor_Events;

	private static ULSCat _msoulscat_SEARCH_RetailTimeTrace;

	private static ULSCat _msoulscat_SEARCH_HealthRule_Events;

	private static ULSCat _msoulscat_SEARCH_AdminAudit_Events;

	private static ULSCat _msoulscat_SEARCH_Analytics;

	private static ULSCat _SearchFoundationCommonTask;

	private static ULSCat _msoulscat_SEARCH_AppModel;

	private static ULSCat _msoulscat_SEARCH_QueryCache;

	private static ULSCat _msoulscat_SEARCH_QueryThrottling;

	private static ULSCat _msoulscat_SEARCH_ExchangeIntegration;

	private static ULSCat _msoulscat_SEARCH_Discovery;

	private static ULSCat _msoulscat_SEARCH_DelveMiddleTier;

	private static ULSCat _msoulscat_SEARCH_Common;

	private static ULSCat _msoulscat_SEARCH_GatherPI;

	private static ULSCat _msoulscat_SEARCH_GatherSvc;

	private static ULSCat _msoulscat_SEARCH_ContentPI;

	private static ULSCat _msoulscat_SEARCH_FilterDaemon;

	private static ULSCat _msoulscat_SEARCH_AzurePI;

	private static ULSCat _msoulscat_SEARCH_PHFile;

	private static ULSCat _msoulscat_SEARCH_PHHttp;

	private static ULSCat _msoulscat_SEARCH_PHMatrix;

	private static ULSCat _msoulscat_SEARCH_PHNotes;

	private static ULSCat _msoulscat_SEARCH_PHRemoteExchangeStore;

	private static ULSCat _msoulscat_SEARCH_PHSts;

	private static ULSCat _msoulscat_SEARCH_ConnectorFramework;

	private static ULSCat _msoulscat_WSS_Backup_Restore;

	private static ULSCat _msoulscat_WSS_Configuration;

	private static ULSCat _msoulscat_WSS_Database;

	private static ULSCat _msoulscat_WSS_Email;

	private static ULSCat _msoulscat_WSS_FeaturesInfrastructure;

	private static ULSCat _msoulscat_WSS_Fields;

	private static ULSCat _msoulscat_WSS_General;

	private static ULSCat _msoulscat_WSS_Health;

	private static ULSCat _msoulscat_WSS_IRM;

	private static ULSCat _msoulscat_WSS_Runtime;

	private static ULSCat _msoulscat_WSS_ServerHelp;

	private static ULSCat _msoulscat_WSS_Timer;

	private static ULSCat _msoulscat_WSS_Topology;

	private static ULSCat _msoulscat_WSS_Upgrade;

	private static ULSCat _msoulscat_WSS_WebControls;

	private static ULSCat _msoulscat_WSS_WebParts;

	private static ULSCat _msoulscat_WSS_Workflow;

	private static ULSCat _msoulscat_WSS_Throttle;

	private static ULSCat _msoulscat_WSS_Usage;

	private static ULSCat _msoulscat_WSS_BusinessData;

	private static ULSCat _msoulscat_WSS_PowerShell;

	private static ULSCat _msoulscat_WSS_SiteSubscription;

	private static ULSCat _msoulscat_DocConv_Communication;

	private static ULSCat _msoulscat_DocConv_Timer;

	private static ULSCat _msoulscat_ACCSRV14_Expression;

	private static ULSCat _msoulscat_WSS_SPDataSource;

	private static ULSCat _msoulscat_WSS_DatabaseExtensions;

	private static ULSCat _msoulscat_WSS_UserCode;

	private static ULSCat _msoulscat_WSS_LookupRelationships;

	private static ULSCat _msoulscat_WSS_ListUniqueness;

	private static ULSCat _msoulscat_WSS_AppDeployment;

	private static ULSCat _msoulscat_WSS_ObjectCache;

	private static ULSCat _msoulscat_WSS_ClaimsAuthentication;

	private static ULSCat _msoulscat_WSS_Monitoring;

	private static ULSCat _msoulscat_WSS_Performance;

	private static ULSCat _msoulscat_Csi_General;

	private static ULSCat _msoulscat_WSS_SPRequest;

	private static ULSCat _msoulscat_WSS_Migration;

	private static ULSCat _msoulscat_WSS_StackTrace;

	private static ULSCat _msoulscat_WSS_Alerts;

	private static ULSCat _msoulscat_WSS_TemplateCache;

	private static ULSCat _msoulscat_ULS_BSQM;

	private static ULSCat _msoulscat_WSS_ServiceConnections;

	private static ULSCat _msoulscat_WSS_OfficeParser;

	private static ULSCat _msoulscat_WSS_DistributedCache;

	private static ULSCat _msoulscat_WSS_RequestManagement;

	private static ULSCat _msoulscat_WSS_AppManagement;

	private static ULSCat _msoulscat_WSS_AppMarketplace;

	private static ULSCat _msoulscat_WSS_Cobalt;

	private static ULSCat _msoulscat_WS_Workflow;

	private static ULSCat _msoulscat_WSS_ApplicationAuthentication;

	private static ULSCat _msoulscat_WSS_AzureAccessControl;

	private static ULSCat _msoulscat_WSS_Files;

	private static ULSCat _msoulscat_WSS_Auth;

	private static ULSCat _msoulscat_WSS_UserSettingsProvider;

	private static ULSCat _msoulscat_WSS_Security;

	private static ULSCat _msoulscat_WSS_Auditing;

	private static ULSCat _msoulscat_WSS_OfficialFile;

	private static ULSCat _msoulscat_WSS_NetworkUsage;

	private static ULSCat _msoulscat_WSS_WOPI;

	private static ULSCat _msoulscat_WSS_BECWebService;

	private static ULSCat _msoulscat_WSS_RelatedItems;

	private static ULSCat _msoulscat_WSS_DocumentSharing;

	private static ULSCat _msoulscat_WSS_Csom;

	private static ULSCat _msoulscat_WSS_CsomApi;

	private static ULSCat _msoulscat_WSS_RESTfulListData;

	private static ULSCat _msoulscat_WSS_DocumentMove;

	private static ULSCat _msoulscat_WSS_MarketplaceWebService;

	private static ULSCat _msoulscat_WSS_DevEvents;

	private static ULSCat _msoulscat_WSS_AppSiteContexts;

	private static ULSCat _msoulscat_WSS_AppHostingQuotaManagement;

	private static ULSCat _msoulscat_WSS_AppMonitoring;

	private static ULSCat _msoulscat_WSS_Audit;

	private static ULSCat _msoulscat_WSS_SolutionExporter;

	private static ULSCat _msoulscat_WSS_AppAuth;

	private static ULSCat _msoulscat_WSS_AspRuntime;

	private static ULSCat _msoulscat_WSS_OnlineAppPrincipal;

	private static ULSCat _msoulscat_WSS_TWS;

	private static ULSCat _msoulscat_WSS_Flighting;

	private static ULSCat _msoulscat_WSS_SkySync;

	private static ULSCat _msoulscat_WSS_AuditOptics;

	private static ULSCat _msoulscat_WSS_Migrate;

	private static ULSCat _msoulscat_WSS_Abs;

	private static ULSCat _msoulscat_WSS_MountPoint;

	private static ULSCat _msoulscat_WSS_Search;

	private static ULSCat _msoulscat_WSS_Resolve;

	private static ULSCat _msoulscat_WSS_UserKey;

	private static ULSCat _msoulscat_WSS_SiteMaster;

	private static ULSCat _msoulscat_WSS_SiteCache;

	private static ULSCat _msoulscat_WSS_SiteMap;

	private static ULSCat _msoulscat_WSS_UnifiedAudit;

	private static ULSCat _msoulscat_WSS_ConfigCache;

	private static ULSCat _msoulscat_WSS_ConfigDB;

	private static ULSCat _msoulscat_WSS_ODL;

	private static ULSCat _msoulscat_WSS_StaticConfiguration;

	private static ULSCat _msoulscat_WSS_NetworkTelemetry;

	private static ULSCat _msoulscat_WSS_SPFederatedDirectory;

	private static ULSCat _msoulscat_WSS_AudienceValidation;

	private static ULSCat _msoulscat_WSS_KillSwitch;

	private static ULSCat _msoulscat_WSS_CloudDns;

	private static ULSCat _msoulscat_WSS_ComplianceSettings;

	private static ULSCat _msoulscat_WSS_MicroServices;

	private static ULSCat _msoulscat_WSS_SecurityTokenService;

	private static ULSCat _msoulscat_WSS_PolicyEnforcement;

	private static ULSCat _msoulscat_WSS_DynamicClaims;

	private static ULSCat _msoulscat_WSS_TenantRouting;

	private static ULSCat _msoulscat_WSS_CDN;

	private static ULSCat _msoulscat_wss_ABSPreDrain;

	private static ULSCat _msoulscat_WSS_Token;

	private static ULSCat _msoulscat_WSS_TenantAdmin;

	private static ULSCat _msoulscat_WSS_MultiGeo;

	private static ULSCat _msoulscat_WSS_SecurityTokenHandler;

	private static ULSCat _msoulscat_WSS_SecurityTokenServiceCaller;

	private static ULSCat _msoulscat_WSS_TokenBinding;

	private static ULSCat _msoulscat_WSS_Cookies;

	private static ULSCat _msoulscat_ULS;

	private static ULSCat _msoulscat_ULS_Correlation;

	private static ULSCat _msoulscat_ULS_SQM;

	private static ULSCat _msoulscat_ULS_MicroTrace;

	private static ULSCat _msoulscat_ULS_Controller;

	private static ULSCat _msoulscat_SPS_BusinessData;

	private static ULSCat _msoulscat_Osi_BUls;

	private static ULSCat _msoulscat_Osi_BUlsBeacon;

	private static ULSCat _msoulscat_Osi_BUlsUploader;

	private static ULSCat _msoulscat_Osi_BUlsCachingHost;

	private static ULSCat _msoulscat_Osi_BUlsClientCore;

	private static ULSCat _msoulscat_Osi_BUlsListener;

	private static ULSCat _msoulscat_Osi_MsoSpLogging;

	private static ULSCat _msoulscat_Osi_MsoSpLogSanitizer;

	private static ULSCat _msoulscat_Osi_MsoSpBrowserError;

	private static ULSCat _msoulscat_Osi_MsoSpDebugAssert;

	private static ULSCat _msoulscat_Osi_MsoSpConfiguration;

	private static ULSCat _msoulscat_Osi_MsoSpServiceInstanceFinder;

	private static ULSCat _msoulscat_Osi_MsoSpHealthMonitoring;

	private static ULSCat _msoulscat_Osi_MsoSpPerfMetrics;

	private static ULSCat _msoulscat_Osi_MsoSpGlobalization;

	private static ULSCat _msoulscat_Osi_MsoSpPortableLoggingUnclassified;

	private static ULSCat _msoulscat_Osi_MsoSpIdentity;

	public new static ULSCat msoulscat_Unknown
	{
		get
		{
			if (_msoulscat_Unknown == null)
			{
				_msoulscat_Unknown = new ULSCat(0u);
			}
			return _msoulscat_Unknown;
		}
	}

	public static ULSCat msoulscatUnknown
	{
		get
		{
			if (_msoulscatUnknown == null)
			{
				_msoulscatUnknown = new ULSCat(0u);
			}
			return _msoulscatUnknown;
		}
	}

	public static ULSCat msoulscat_SEARCH_Admin
	{
		get
		{
			if (_msoulscat_SEARCH_Admin == null)
			{
				_msoulscat_SEARCH_Admin = new ULSCat(29626369u);
			}
			return _msoulscat_SEARCH_Admin;
		}
	}

	public static ULSCat msoulscat_SEARCH_Backup
	{
		get
		{
			if (_msoulscat_SEARCH_Backup == null)
			{
				_msoulscat_SEARCH_Backup = new ULSCat(29626372u);
			}
			return _msoulscat_SEARCH_Backup;
		}
	}

	public static ULSCat msoulscat_SEARCH_CB
	{
		get
		{
			if (_msoulscat_SEARCH_CB == null)
			{
				_msoulscat_SEARCH_CB = new ULSCat(29626373u);
			}
			return _msoulscat_SEARCH_CB;
		}
	}

	public static ULSCat msoulscat_SEARCH_DSSLogin
	{
		get
		{
			if (_msoulscat_SEARCH_DSSLogin == null)
			{
				_msoulscat_SEARCH_DSSLogin = new ULSCat(29626395u);
			}
			return _msoulscat_SEARCH_DSSLogin;
		}
	}

	public static ULSCat msoulscat_SEARCH_EventLog
	{
		get
		{
			if (_msoulscat_SEARCH_EventLog == null)
			{
				_msoulscat_SEARCH_EventLog = new ULSCat(29626399u);
			}
			return _msoulscat_SEARCH_EventLog;
		}
	}

	public static ULSCat msoulscat_SEARCH_FeatureExtractorPlugin
	{
		get
		{
			if (_msoulscat_SEARCH_FeatureExtractorPlugin == null)
			{
				_msoulscat_SEARCH_FeatureExtractorPlugin = new ULSCat(29626400u);
			}
			return _msoulscat_SEARCH_FeatureExtractorPlugin;
		}
	}

	public static ULSCat msoulscat_SEARCH_Featurization
	{
		get
		{
			if (_msoulscat_SEARCH_Featurization == null)
			{
				_msoulscat_SEARCH_Featurization = new ULSCat(29626401u);
			}
			return _msoulscat_SEARCH_Featurization;
		}
	}

	public static ULSCat msoulscat_SEARCH_FTE
	{
		get
		{
			if (_msoulscat_SEARCH_FTE == null)
			{
				_msoulscat_SEARCH_FTE = new ULSCat(29626403u);
			}
			return _msoulscat_SEARCH_FTE;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIChunkBuffer
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIChunkBuffer == null)
			{
				_msoulscat_SEARCH_IDXPIChunkBuffer = new ULSCat(29626418u);
			}
			return _msoulscat_SEARCH_IDXPIChunkBuffer;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIDestruction
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIDestruction == null)
			{
				_msoulscat_SEARCH_IDXPIDestruction = new ULSCat(29626419u);
			}
			return _msoulscat_SEARCH_IDXPIDestruction;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIEventLog
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIEventLog == null)
			{
				_msoulscat_SEARCH_IDXPIEventLog = new ULSCat(29626420u);
			}
			return _msoulscat_SEARCH_IDXPIEventLog;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIFTECursor
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIFTECursor == null)
			{
				_msoulscat_SEARCH_IDXPIFTECursor = new ULSCat(29626421u);
			}
			return _msoulscat_SEARCH_IDXPIFTECursor;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIGlobalObjectManager
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIGlobalObjectManager == null)
			{
				_msoulscat_SEARCH_IDXPIGlobalObjectManager = new ULSCat(29626422u);
			}
			return _msoulscat_SEARCH_IDXPIGlobalObjectManager;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIPerfCntr
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIPerfCntr == null)
			{
				_msoulscat_SEARCH_IDXPIPerfCntr = new ULSCat(29626423u);
			}
			return _msoulscat_SEARCH_IDXPIPerfCntr;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIPlugin
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIPlugin == null)
			{
				_msoulscat_SEARCH_IDXPIPlugin = new ULSCat(29626424u);
			}
			return _msoulscat_SEARCH_IDXPIPlugin;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIPropMapper
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIPropMapper == null)
			{
				_msoulscat_SEARCH_IDXPIPropMapper = new ULSCat(29626425u);
			}
			return _msoulscat_SEARCH_IDXPIPropMapper;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIUpgrade
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIUpgrade == null)
			{
				_msoulscat_SEARCH_IDXPIUpgrade = new ULSCat(29626426u);
			}
			return _msoulscat_SEARCH_IDXPIUpgrade;
		}
	}

	public static ULSCat msoulscat_SEARCH_IDXPIWords
	{
		get
		{
			if (_msoulscat_SEARCH_IDXPIWords == null)
			{
				_msoulscat_SEARCH_IDXPIWords = new ULSCat(29626427u);
			}
			return _msoulscat_SEARCH_IDXPIWords;
		}
	}

	public static ULSCat msoulscat_SEARCH_PerfCounter_Common
	{
		get
		{
			if (_msoulscat_SEARCH_PerfCounter_Common == null)
			{
				_msoulscat_SEARCH_PerfCounter_Common = new ULSCat(29626438u);
			}
			return _msoulscat_SEARCH_PerfCounter_Common;
		}
	}

	public static ULSCat msoulscat_SEARCH_PerfCounter_FaultInjection
	{
		get
		{
			if (_msoulscat_SEARCH_PerfCounter_FaultInjection == null)
			{
				_msoulscat_SEARCH_PerfCounter_FaultInjection = new ULSCat(29626439u);
			}
			return _msoulscat_SEARCH_PerfCounter_FaultInjection;
		}
	}

	public static ULSCat msoulscat_SEARCH_Query
	{
		get
		{
			if (_msoulscat_SEARCH_Query == null)
			{
				_msoulscat_SEARCH_Query = new ULSCat(29626443u);
			}
			return _msoulscat_SEARCH_Query;
		}
	}

	public static ULSCat msoulscat_SEARCH_Query_Processor
	{
		get
		{
			if (_msoulscat_SEARCH_Query_Processor == null)
			{
				_msoulscat_SEARCH_Query_Processor = new ULSCat(29626444u);
			}
			return _msoulscat_SEARCH_Query_Processor;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailAdmin
	{
		get
		{
			if (_msoulscat_SEARCH_RetailAdmin == null)
			{
				_msoulscat_SEARCH_RetailAdmin = new ULSCat(29626445u);
			}
			return _msoulscat_SEARCH_RetailAdmin;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailComponentSelection
	{
		get
		{
			if (_msoulscat_SEARCH_RetailComponentSelection == null)
			{
				_msoulscat_SEARCH_RetailComponentSelection = new ULSCat(29626446u);
			}
			return _msoulscat_SEARCH_RetailComponentSelection;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailExceptions
	{
		get
		{
			if (_msoulscat_SEARCH_RetailExceptions == null)
			{
				_msoulscat_SEARCH_RetailExceptions = new ULSCat(29626447u);
			}
			return _msoulscat_SEARCH_RetailExceptions;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailFiles
	{
		get
		{
			if (_msoulscat_SEARCH_RetailFiles == null)
			{
				_msoulscat_SEARCH_RetailFiles = new ULSCat(29626448u);
			}
			return _msoulscat_SEARCH_RetailFiles;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailFilter
	{
		get
		{
			if (_msoulscat_SEARCH_RetailFilter == null)
			{
				_msoulscat_SEARCH_RetailFilter = new ULSCat(29626449u);
			}
			return _msoulscat_SEARCH_RetailFilter;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailIndexingMaps
	{
		get
		{
			if (_msoulscat_SEARCH_RetailIndexingMaps == null)
			{
				_msoulscat_SEARCH_RetailIndexingMaps = new ULSCat(29626450u);
			}
			return _msoulscat_SEARCH_RetailIndexingMaps;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailNoiseWords
	{
		get
		{
			if (_msoulscat_SEARCH_RetailNoiseWords == null)
			{
				_msoulscat_SEARCH_RetailNoiseWords = new ULSCat(29626451u);
			}
			return _msoulscat_SEARCH_RetailNoiseWords;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailPHInternal
	{
		get
		{
			if (_msoulscat_SEARCH_RetailPHInternal == null)
			{
				_msoulscat_SEARCH_RetailPHInternal = new ULSCat(29626452u);
			}
			return _msoulscat_SEARCH_RetailPHInternal;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailPHOutput
	{
		get
		{
			if (_msoulscat_SEARCH_RetailPHOutput == null)
			{
				_msoulscat_SEARCH_RetailPHOutput = new ULSCat(29626453u);
			}
			return _msoulscat_SEARCH_RetailPHOutput;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQuery
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQuery == null)
			{
				_msoulscat_SEARCH_RetailQuery = new ULSCat(29626454u);
			}
			return _msoulscat_SEARCH_RetailQuery;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryComponentSelection
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryComponentSelection == null)
			{
				_msoulscat_SEARCH_RetailQueryComponentSelection = new ULSCat(29626455u);
			}
			return _msoulscat_SEARCH_RetailQueryComponentSelection;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryNoise
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryNoise == null)
			{
				_msoulscat_SEARCH_RetailQueryNoise = new ULSCat(29626456u);
			}
			return _msoulscat_SEARCH_RetailQueryNoise;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryQP
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryQP == null)
			{
				_msoulscat_SEARCH_RetailQueryQP = new ULSCat(29626457u);
			}
			return _msoulscat_SEARCH_RetailQueryQP;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryRange
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryRange == null)
			{
				_msoulscat_SEARCH_RetailQueryRange = new ULSCat(29626458u);
			}
			return _msoulscat_SEARCH_RetailQueryRange;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryRank
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryRank == null)
			{
				_msoulscat_SEARCH_RetailQueryRank = new ULSCat(29626459u);
			}
			return _msoulscat_SEARCH_RetailQueryRank;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryThesaurus
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryThesaurus == null)
			{
				_msoulscat_SEARCH_RetailQueryThesaurus = new ULSCat(29626460u);
			}
			return _msoulscat_SEARCH_RetailQueryThesaurus;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailQueryWords
	{
		get
		{
			if (_msoulscat_SEARCH_RetailQueryWords == null)
			{
				_msoulscat_SEARCH_RetailQueryWords = new ULSCat(29626461u);
			}
			return _msoulscat_SEARCH_RetailQueryWords;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailWordSink
	{
		get
		{
			if (_msoulscat_SEARCH_RetailWordSink == null)
			{
				_msoulscat_SEARCH_RetailWordSink = new ULSCat(29626462u);
			}
			return _msoulscat_SEARCH_RetailWordSink;
		}
	}

	public static ULSCat msoulscat_SEARCH_RichErrorReporting
	{
		get
		{
			if (_msoulscat_SEARCH_RichErrorReporting == null)
			{
				_msoulscat_SEARCH_RichErrorReporting = new ULSCat(29626463u);
			}
			return _msoulscat_SEARCH_RichErrorReporting;
		}
	}

	public static ULSCat msoulscat_SEARCH_ScopesCompilation
	{
		get
		{
			if (_msoulscat_SEARCH_ScopesCompilation == null)
			{
				_msoulscat_SEARCH_ScopesCompilation = new ULSCat(29626466u);
			}
			return _msoulscat_SEARCH_ScopesCompilation;
		}
	}

	public static ULSCat msoulscat_SEARCH_ScopesPlugin
	{
		get
		{
			if (_msoulscat_SEARCH_ScopesPlugin == null)
			{
				_msoulscat_SEARCH_ScopesPlugin = new ULSCat(29626467u);
			}
			return _msoulscat_SEARCH_ScopesPlugin;
		}
	}

	public static ULSCat msoulscat_SEARCH_ScopesQuery
	{
		get
		{
			if (_msoulscat_SEARCH_ScopesQuery == null)
			{
				_msoulscat_SEARCH_ScopesQuery = new ULSCat(29626468u);
			}
			return _msoulscat_SEARCH_ScopesQuery;
		}
	}

	public static ULSCat msoulscat_SEARCH_Trace
	{
		get
		{
			if (_msoulscat_SEARCH_Trace == null)
			{
				_msoulscat_SEARCH_Trace = new ULSCat(29626473u);
			}
			return _msoulscat_SEARCH_Trace;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_BigTable
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_BigTable == null)
			{
				_msoulscat_SEARCH_Tripoli_BigTable = new ULSCat(29626475u);
			}
			return _msoulscat_SEARCH_Tripoli_BigTable;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_BitStm
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_BitStm == null)
			{
				_msoulscat_SEARCH_Tripoli_BitStm = new ULSCat(29626476u);
			}
			return _msoulscat_SEARCH_Tripoli_BitStm;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Cat
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Cat == null)
			{
				_msoulscat_SEARCH_Tripoli_Cat = new ULSCat(29626477u);
			}
			return _msoulscat_SEARCH_Tripoli_Cat;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Content_Index
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Content_Index == null)
			{
				_msoulscat_SEARCH_Tripoli_Content_Index = new ULSCat(29626478u);
			}
			return _msoulscat_SEARCH_Tripoli_Content_Index;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_CU
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_CU == null)
			{
				_msoulscat_SEARCH_Tripoli_CU = new ULSCat(29626479u);
			}
			return _msoulscat_SEARCH_Tripoli_CU;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Cursor
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Cursor == null)
			{
				_msoulscat_SEARCH_Tripoli_Cursor = new ULSCat(29626480u);
			}
			return _msoulscat_SEARCH_Tripoli_Cursor;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_DocSum
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_DocSum == null)
			{
				_msoulscat_SEARCH_Tripoli_DocSum = new ULSCat(29626481u);
			}
			return _msoulscat_SEARCH_Tripoli_DocSum;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Exceptions
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Exceptions == null)
			{
				_msoulscat_SEARCH_Tripoli_Exceptions = new ULSCat(29626482u);
			}
			return _msoulscat_SEARCH_Tripoli_Exceptions;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Falloc
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Falloc == null)
			{
				_msoulscat_SEARCH_Tripoli_Falloc = new ULSCat(29626483u);
			}
			return _msoulscat_SEARCH_Tripoli_Falloc;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Filter
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Filter == null)
			{
				_msoulscat_SEARCH_Tripoli_Filter = new ULSCat(29626484u);
			}
			return _msoulscat_SEARCH_Tripoli_Filter;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Filter_Registration
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Filter_Registration == null)
			{
				_msoulscat_SEARCH_Tripoli_Filter_Registration = new ULSCat(29626485u);
			}
			return _msoulscat_SEARCH_Tripoli_Filter_Registration;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_FilterWids
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_FilterWids == null)
			{
				_msoulscat_SEARCH_Tripoli_FilterWids = new ULSCat(29626486u);
			}
			return _msoulscat_SEARCH_Tripoli_FilterWids;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_FindFirst
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_FindFirst == null)
			{
				_msoulscat_SEARCH_Tripoli_FindFirst = new ULSCat(29626487u);
			}
			return _msoulscat_SEARCH_Tripoli_FindFirst;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Fresh_List
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Fresh_List == null)
			{
				_msoulscat_SEARCH_Tripoli_Fresh_List = new ULSCat(29626489u);
			}
			return _msoulscat_SEARCH_Tripoli_Fresh_List;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_FSNotify
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_FSNotify == null)
			{
				_msoulscat_SEARCH_Tripoli_FSNotify = new ULSCat(29626490u);
			}
			return _msoulscat_SEARCH_Tripoli_FSNotify;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Heap
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Heap == null)
			{
				_msoulscat_SEARCH_Tripoli_Heap = new ULSCat(29626491u);
			}
			return _msoulscat_SEARCH_Tripoli_Heap;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Key_Maker
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Key_Maker == null)
			{
				_msoulscat_SEARCH_Tripoli_Key_Maker = new ULSCat(29626493u);
			}
			return _msoulscat_SEARCH_Tripoli_Key_Maker;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_KeyList
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_KeyList == null)
			{
				_msoulscat_SEARCH_Tripoli_KeyList = new ULSCat(29626494u);
			}
			return _msoulscat_SEARCH_Tripoli_KeyList;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_MergeLog
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_MergeLog == null)
			{
				_msoulscat_SEARCH_Tripoli_MergeLog = new ULSCat(29626495u);
			}
			return _msoulscat_SEARCH_Tripoli_MergeLog;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Noise
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Noise == null)
			{
				_msoulscat_SEARCH_Tripoli_Noise = new ULSCat(29626496u);
			}
			return _msoulscat_SEARCH_Tripoli_Noise;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Normalize
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Normalize == null)
			{
				_msoulscat_SEARCH_Tripoli_Normalize = new ULSCat(29626497u);
			}
			return _msoulscat_SEARCH_Tripoli_Normalize;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Parse
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Parse == null)
			{
				_msoulscat_SEARCH_Tripoli_Parse = new ULSCat(29626498u);
			}
			return _msoulscat_SEARCH_Tripoli_Parse;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_PComp
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_PComp == null)
			{
				_msoulscat_SEARCH_Tripoli_PComp = new ULSCat(29626499u);
			}
			return _msoulscat_SEARCH_Tripoli_PComp;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_PDir
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_PDir == null)
			{
				_msoulscat_SEARCH_Tripoli_PDir = new ULSCat(29626500u);
			}
			return _msoulscat_SEARCH_Tripoli_PDir;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Pending
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Pending == null)
			{
				_msoulscat_SEARCH_Tripoli_Pending = new ULSCat(29626501u);
			}
			return _msoulscat_SEARCH_Tripoli_Pending;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Perf
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Perf == null)
			{
				_msoulscat_SEARCH_Tripoli_Perf = new ULSCat(29626502u);
			}
			return _msoulscat_SEARCH_Tripoli_Perf;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_PidTable
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_PidTable == null)
			{
				_msoulscat_SEARCH_Tripoli_PidTable = new ULSCat(29626503u);
			}
			return _msoulscat_SEARCH_Tripoli_PidTable;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_PropStore
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_PropStore == null)
			{
				_msoulscat_SEARCH_Tripoli_PropStore = new ULSCat(29626504u);
			}
			return _msoulscat_SEARCH_Tripoli_PropStore;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_PropTime
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_PropTime == null)
			{
				_msoulscat_SEARCH_Tripoli_PropTime = new ULSCat(29626505u);
			}
			return _msoulscat_SEARCH_Tripoli_PropTime;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Proxy
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Proxy == null)
			{
				_msoulscat_SEARCH_Tripoli_Proxy = new ULSCat(29626506u);
			}
			return _msoulscat_SEARCH_Tripoli_Proxy;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Query
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Query == null)
			{
				_msoulscat_SEARCH_Tripoli_Query = new ULSCat(29626507u);
			}
			return _msoulscat_SEARCH_Tripoli_Query;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_QUtil
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_QUtil == null)
			{
				_msoulscat_SEARCH_Tripoli_QUtil = new ULSCat(29626508u);
			}
			return _msoulscat_SEARCH_Tripoli_QUtil;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Range_Query
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Range_Query == null)
			{
				_msoulscat_SEARCH_Tripoli_Range_Query = new ULSCat(29626509u);
			}
			return _msoulscat_SEARCH_Tripoli_Range_Query;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Regex
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Regex == null)
			{
				_msoulscat_SEARCH_Tripoli_Regex = new ULSCat(29626510u);
			}
			return _msoulscat_SEARCH_Tripoli_Regex;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Results
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Results == null)
			{
				_msoulscat_SEARCH_Tripoli_Results = new ULSCat(29626511u);
			}
			return _msoulscat_SEARCH_Tripoli_Results;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_RowTime
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_RowTime == null)
			{
				_msoulscat_SEARCH_Tripoli_RowTime = new ULSCat(29626512u);
			}
			return _msoulscat_SEARCH_Tripoli_RowTime;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_SecStore
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_SecStore == null)
			{
				_msoulscat_SEARCH_Tripoli_SecStore = new ULSCat(29626513u);
			}
			return _msoulscat_SEARCH_Tripoli_SecStore;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Srch
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Srch == null)
			{
				_msoulscat_SEARCH_Tripoli_Srch = new ULSCat(29626514u);
			}
			return _msoulscat_SEARCH_Tripoli_Srch;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Thesaurus
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Thesaurus == null)
			{
				_msoulscat_SEARCH_Tripoli_Thesaurus = new ULSCat(29626515u);
			}
			return _msoulscat_SEARCH_Tripoli_Thesaurus;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_VA
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_VA == null)
			{
				_msoulscat_SEARCH_Tripoli_VA = new ULSCat(29626517u);
			}
			return _msoulscat_SEARCH_Tripoli_VA;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_WidList
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_WidList == null)
			{
				_msoulscat_SEARCH_Tripoli_WidList = new ULSCat(29626518u);
			}
			return _msoulscat_SEARCH_Tripoli_WidList;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Words
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Words == null)
			{
				_msoulscat_SEARCH_Tripoli_Words = new ULSCat(29626519u);
			}
			return _msoulscat_SEARCH_Tripoli_Words;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_Workids
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_Workids == null)
			{
				_msoulscat_SEARCH_Tripoli_Workids = new ULSCat(29626520u);
			}
			return _msoulscat_SEARCH_Tripoli_Workids;
		}
	}

	public static ULSCat msoulscat_SEARCH_Tripoli_YACC
	{
		get
		{
			if (_msoulscat_SEARCH_Tripoli_YACC == null)
			{
				_msoulscat_SEARCH_Tripoli_YACC = new ULSCat(29626521u);
			}
			return _msoulscat_SEARCH_Tripoli_YACC;
		}
	}

	public static ULSCat msoulscat_SEARCH_TripoliBufferCache
	{
		get
		{
			if (_msoulscat_SEARCH_TripoliBufferCache == null)
			{
				_msoulscat_SEARCH_TripoliBufferCache = new ULSCat(29626522u);
			}
			return _msoulscat_SEARCH_TripoliBufferCache;
		}
	}

	public static ULSCat msoulscat_SEARCH_Used_Component
	{
		get
		{
			if (_msoulscat_SEARCH_Used_Component == null)
			{
				_msoulscat_SEARCH_Used_Component = new ULSCat(29626523u);
			}
			return _msoulscat_SEARCH_Used_Component;
		}
	}

	public static ULSCat msoulscat_SEARCH_Events
	{
		get
		{
			if (_msoulscat_SEARCH_Events == null)
			{
				_msoulscat_SEARCH_Events = new ULSCat(29626541u);
			}
			return _msoulscat_SEARCH_Events;
		}
	}

	public static ULSCat msoulscat_SEARCH_Indexer_Events
	{
		get
		{
			if (_msoulscat_SEARCH_Indexer_Events == null)
			{
				_msoulscat_SEARCH_Indexer_Events = new ULSCat(29626543u);
			}
			return _msoulscat_SEARCH_Indexer_Events;
		}
	}

	public static ULSCat msoulscat_SEARCH_QueryProcessor_Events
	{
		get
		{
			if (_msoulscat_SEARCH_QueryProcessor_Events == null)
			{
				_msoulscat_SEARCH_QueryProcessor_Events = new ULSCat(29626546u);
			}
			return _msoulscat_SEARCH_QueryProcessor_Events;
		}
	}

	public static ULSCat msoulscat_SEARCH_RetailTimeTrace
	{
		get
		{
			if (_msoulscat_SEARCH_RetailTimeTrace == null)
			{
				_msoulscat_SEARCH_RetailTimeTrace = new ULSCat(29626554u);
			}
			return _msoulscat_SEARCH_RetailTimeTrace;
		}
	}

	public static ULSCat msoulscat_SEARCH_HealthRule_Events
	{
		get
		{
			if (_msoulscat_SEARCH_HealthRule_Events == null)
			{
				_msoulscat_SEARCH_HealthRule_Events = new ULSCat(29626565u);
			}
			return _msoulscat_SEARCH_HealthRule_Events;
		}
	}

	public static ULSCat msoulscat_SEARCH_AdminAudit_Events
	{
		get
		{
			if (_msoulscat_SEARCH_AdminAudit_Events == null)
			{
				_msoulscat_SEARCH_AdminAudit_Events = new ULSCat(29626566u);
			}
			return _msoulscat_SEARCH_AdminAudit_Events;
		}
	}

	public static ULSCat msoulscat_SEARCH_Analytics
	{
		get
		{
			if (_msoulscat_SEARCH_Analytics == null)
			{
				_msoulscat_SEARCH_Analytics = new ULSCat(29626568u);
			}
			return _msoulscat_SEARCH_Analytics;
		}
	}

	public static ULSCat SearchFoundationCommonTask
	{
		get
		{
			if (_SearchFoundationCommonTask == null)
			{
				_SearchFoundationCommonTask = new ULSCat(29626571u);
			}
			return _SearchFoundationCommonTask;
		}
	}

	public static ULSCat msoulscat_SEARCH_AppModel
	{
		get
		{
			if (_msoulscat_SEARCH_AppModel == null)
			{
				_msoulscat_SEARCH_AppModel = new ULSCat(29626576u);
			}
			return _msoulscat_SEARCH_AppModel;
		}
	}

	public static ULSCat msoulscat_SEARCH_QueryCache
	{
		get
		{
			if (_msoulscat_SEARCH_QueryCache == null)
			{
				_msoulscat_SEARCH_QueryCache = new ULSCat(29626580u);
			}
			return _msoulscat_SEARCH_QueryCache;
		}
	}

	public static ULSCat msoulscat_SEARCH_QueryThrottling
	{
		get
		{
			if (_msoulscat_SEARCH_QueryThrottling == null)
			{
				_msoulscat_SEARCH_QueryThrottling = new ULSCat(29626584u);
			}
			return _msoulscat_SEARCH_QueryThrottling;
		}
	}

	public static ULSCat msoulscat_SEARCH_ExchangeIntegration
	{
		get
		{
			if (_msoulscat_SEARCH_ExchangeIntegration == null)
			{
				_msoulscat_SEARCH_ExchangeIntegration = new ULSCat(29626586u);
			}
			return _msoulscat_SEARCH_ExchangeIntegration;
		}
	}

	public static ULSCat msoulscat_SEARCH_Discovery
	{
		get
		{
			if (_msoulscat_SEARCH_Discovery == null)
			{
				_msoulscat_SEARCH_Discovery = new ULSCat(29626587u);
			}
			return _msoulscat_SEARCH_Discovery;
		}
	}

	public static ULSCat msoulscat_SEARCH_DelveMiddleTier
	{
		get
		{
			if (_msoulscat_SEARCH_DelveMiddleTier == null)
			{
				_msoulscat_SEARCH_DelveMiddleTier = new ULSCat(29626588u);
			}
			return _msoulscat_SEARCH_DelveMiddleTier;
		}
	}

	public static ULSCat msoulscat_SEARCH_Common
	{
		get
		{
			if (_msoulscat_SEARCH_Common == null)
			{
				_msoulscat_SEARCH_Common = new ULSCat(29627569u);
			}
			return _msoulscat_SEARCH_Common;
		}
	}

	public static ULSCat msoulscat_SEARCH_GatherPI
	{
		get
		{
			if (_msoulscat_SEARCH_GatherPI == null)
			{
				_msoulscat_SEARCH_GatherPI = new ULSCat(29627570u);
			}
			return _msoulscat_SEARCH_GatherPI;
		}
	}

	public static ULSCat msoulscat_SEARCH_GatherSvc
	{
		get
		{
			if (_msoulscat_SEARCH_GatherSvc == null)
			{
				_msoulscat_SEARCH_GatherSvc = new ULSCat(29627571u);
			}
			return _msoulscat_SEARCH_GatherSvc;
		}
	}

	public static ULSCat msoulscat_SEARCH_ContentPI
	{
		get
		{
			if (_msoulscat_SEARCH_ContentPI == null)
			{
				_msoulscat_SEARCH_ContentPI = new ULSCat(29627572u);
			}
			return _msoulscat_SEARCH_ContentPI;
		}
	}

	public static ULSCat msoulscat_SEARCH_FilterDaemon
	{
		get
		{
			if (_msoulscat_SEARCH_FilterDaemon == null)
			{
				_msoulscat_SEARCH_FilterDaemon = new ULSCat(29627573u);
			}
			return _msoulscat_SEARCH_FilterDaemon;
		}
	}

	public static ULSCat msoulscat_SEARCH_AzurePI
	{
		get
		{
			if (_msoulscat_SEARCH_AzurePI == null)
			{
				_msoulscat_SEARCH_AzurePI = new ULSCat(29627574u);
			}
			return _msoulscat_SEARCH_AzurePI;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHFile
	{
		get
		{
			if (_msoulscat_SEARCH_PHFile == null)
			{
				_msoulscat_SEARCH_PHFile = new ULSCat(29627669u);
			}
			return _msoulscat_SEARCH_PHFile;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHHttp
	{
		get
		{
			if (_msoulscat_SEARCH_PHHttp == null)
			{
				_msoulscat_SEARCH_PHHttp = new ULSCat(29627670u);
			}
			return _msoulscat_SEARCH_PHHttp;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHMatrix
	{
		get
		{
			if (_msoulscat_SEARCH_PHMatrix == null)
			{
				_msoulscat_SEARCH_PHMatrix = new ULSCat(29627671u);
			}
			return _msoulscat_SEARCH_PHMatrix;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHNotes
	{
		get
		{
			if (_msoulscat_SEARCH_PHNotes == null)
			{
				_msoulscat_SEARCH_PHNotes = new ULSCat(29627672u);
			}
			return _msoulscat_SEARCH_PHNotes;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHRemoteExchangeStore
	{
		get
		{
			if (_msoulscat_SEARCH_PHRemoteExchangeStore == null)
			{
				_msoulscat_SEARCH_PHRemoteExchangeStore = new ULSCat(29627673u);
			}
			return _msoulscat_SEARCH_PHRemoteExchangeStore;
		}
	}

	public static ULSCat msoulscat_SEARCH_PHSts
	{
		get
		{
			if (_msoulscat_SEARCH_PHSts == null)
			{
				_msoulscat_SEARCH_PHSts = new ULSCat(29627674u);
			}
			return _msoulscat_SEARCH_PHSts;
		}
	}

	public static ULSCat msoulscat_SEARCH_ConnectorFramework
	{
		get
		{
			if (_msoulscat_SEARCH_ConnectorFramework == null)
			{
				_msoulscat_SEARCH_ConnectorFramework = new ULSCat(29627675u);
			}
			return _msoulscat_SEARCH_ConnectorFramework;
		}
	}

	public static ULSCat msoulscat_WSS_Backup_Restore
	{
		get
		{
			if (_msoulscat_WSS_Backup_Restore == null)
			{
				_msoulscat_WSS_Backup_Restore = new ULSCat(117141505u);
			}
			return _msoulscat_WSS_Backup_Restore;
		}
	}

	public static ULSCat msoulscat_WSS_Configuration
	{
		get
		{
			if (_msoulscat_WSS_Configuration == null)
			{
				_msoulscat_WSS_Configuration = new ULSCat(117141506u);
			}
			return _msoulscat_WSS_Configuration;
		}
	}

	public static ULSCat msoulscat_WSS_Database
	{
		get
		{
			if (_msoulscat_WSS_Database == null)
			{
				_msoulscat_WSS_Database = new ULSCat(117141507u);
			}
			return _msoulscat_WSS_Database;
		}
	}

	public static ULSCat msoulscat_WSS_Email
	{
		get
		{
			if (_msoulscat_WSS_Email == null)
			{
				_msoulscat_WSS_Email = new ULSCat(117141508u);
			}
			return _msoulscat_WSS_Email;
		}
	}

	public static ULSCat msoulscat_WSS_FeaturesInfrastructure
	{
		get
		{
			if (_msoulscat_WSS_FeaturesInfrastructure == null)
			{
				_msoulscat_WSS_FeaturesInfrastructure = new ULSCat(117141509u);
			}
			return _msoulscat_WSS_FeaturesInfrastructure;
		}
	}

	public static ULSCat msoulscat_WSS_Fields
	{
		get
		{
			if (_msoulscat_WSS_Fields == null)
			{
				_msoulscat_WSS_Fields = new ULSCat(117141510u);
			}
			return _msoulscat_WSS_Fields;
		}
	}

	public static ULSCat msoulscat_WSS_General
	{
		get
		{
			if (_msoulscat_WSS_General == null)
			{
				_msoulscat_WSS_General = new ULSCat(117141511u);
			}
			return _msoulscat_WSS_General;
		}
	}

	public static ULSCat msoulscat_WSS_Health
	{
		get
		{
			if (_msoulscat_WSS_Health == null)
			{
				_msoulscat_WSS_Health = new ULSCat(117141512u);
			}
			return _msoulscat_WSS_Health;
		}
	}

	public static ULSCat msoulscat_WSS_IRM
	{
		get
		{
			if (_msoulscat_WSS_IRM == null)
			{
				_msoulscat_WSS_IRM = new ULSCat(117141513u);
			}
			return _msoulscat_WSS_IRM;
		}
	}

	public static ULSCat msoulscat_WSS_Runtime
	{
		get
		{
			if (_msoulscat_WSS_Runtime == null)
			{
				_msoulscat_WSS_Runtime = new ULSCat(117141514u);
			}
			return _msoulscat_WSS_Runtime;
		}
	}

	public static ULSCat msoulscat_WSS_ServerHelp
	{
		get
		{
			if (_msoulscat_WSS_ServerHelp == null)
			{
				_msoulscat_WSS_ServerHelp = new ULSCat(117141515u);
			}
			return _msoulscat_WSS_ServerHelp;
		}
	}

	public static ULSCat msoulscat_WSS_Timer
	{
		get
		{
			if (_msoulscat_WSS_Timer == null)
			{
				_msoulscat_WSS_Timer = new ULSCat(117141516u);
			}
			return _msoulscat_WSS_Timer;
		}
	}

	public static ULSCat msoulscat_WSS_Topology
	{
		get
		{
			if (_msoulscat_WSS_Topology == null)
			{
				_msoulscat_WSS_Topology = new ULSCat(117141517u);
			}
			return _msoulscat_WSS_Topology;
		}
	}

	public static ULSCat msoulscat_WSS_Upgrade
	{
		get
		{
			if (_msoulscat_WSS_Upgrade == null)
			{
				_msoulscat_WSS_Upgrade = new ULSCat(117141518u);
			}
			return _msoulscat_WSS_Upgrade;
		}
	}

	public static ULSCat msoulscat_WSS_WebControls
	{
		get
		{
			if (_msoulscat_WSS_WebControls == null)
			{
				_msoulscat_WSS_WebControls = new ULSCat(117141519u);
			}
			return _msoulscat_WSS_WebControls;
		}
	}

	public static ULSCat msoulscat_WSS_WebParts
	{
		get
		{
			if (_msoulscat_WSS_WebParts == null)
			{
				_msoulscat_WSS_WebParts = new ULSCat(117141520u);
			}
			return _msoulscat_WSS_WebParts;
		}
	}

	public static ULSCat msoulscat_WSS_Workflow
	{
		get
		{
			if (_msoulscat_WSS_Workflow == null)
			{
				_msoulscat_WSS_Workflow = new ULSCat(117141521u);
			}
			return _msoulscat_WSS_Workflow;
		}
	}

	public static ULSCat msoulscat_WSS_Throttle
	{
		get
		{
			if (_msoulscat_WSS_Throttle == null)
			{
				_msoulscat_WSS_Throttle = new ULSCat(117141522u);
			}
			return _msoulscat_WSS_Throttle;
		}
	}

	public static ULSCat msoulscat_WSS_Usage
	{
		get
		{
			if (_msoulscat_WSS_Usage == null)
			{
				_msoulscat_WSS_Usage = new ULSCat(117141523u);
			}
			return _msoulscat_WSS_Usage;
		}
	}

	public static ULSCat msoulscat_WSS_BusinessData
	{
		get
		{
			if (_msoulscat_WSS_BusinessData == null)
			{
				_msoulscat_WSS_BusinessData = new ULSCat(117141524u);
			}
			return _msoulscat_WSS_BusinessData;
		}
	}

	public static ULSCat msoulscat_WSS_PowerShell
	{
		get
		{
			if (_msoulscat_WSS_PowerShell == null)
			{
				_msoulscat_WSS_PowerShell = new ULSCat(117141525u);
			}
			return _msoulscat_WSS_PowerShell;
		}
	}

	public static ULSCat msoulscat_WSS_SiteSubscription
	{
		get
		{
			if (_msoulscat_WSS_SiteSubscription == null)
			{
				_msoulscat_WSS_SiteSubscription = new ULSCat(117141526u);
			}
			return _msoulscat_WSS_SiteSubscription;
		}
	}

	public static ULSCat msoulscat_DocConv_Communication
	{
		get
		{
			if (_msoulscat_DocConv_Communication == null)
			{
				_msoulscat_DocConv_Communication = new ULSCat(117141527u);
			}
			return _msoulscat_DocConv_Communication;
		}
	}

	public static ULSCat msoulscat_DocConv_Timer
	{
		get
		{
			if (_msoulscat_DocConv_Timer == null)
			{
				_msoulscat_DocConv_Timer = new ULSCat(117141528u);
			}
			return _msoulscat_DocConv_Timer;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Expression
	{
		get
		{
			if (_msoulscat_ACCSRV14_Expression == null)
			{
				_msoulscat_ACCSRV14_Expression = new ULSCat(117141529u);
			}
			return _msoulscat_ACCSRV14_Expression;
		}
	}

	public static ULSCat msoulscat_WSS_SPDataSource
	{
		get
		{
			if (_msoulscat_WSS_SPDataSource == null)
			{
				_msoulscat_WSS_SPDataSource = new ULSCat(117141530u);
			}
			return _msoulscat_WSS_SPDataSource;
		}
	}

	public static ULSCat msoulscat_WSS_DatabaseExtensions
	{
		get
		{
			if (_msoulscat_WSS_DatabaseExtensions == null)
			{
				_msoulscat_WSS_DatabaseExtensions = new ULSCat(117141539u);
			}
			return _msoulscat_WSS_DatabaseExtensions;
		}
	}

	public static ULSCat msoulscat_WSS_UserCode
	{
		get
		{
			if (_msoulscat_WSS_UserCode == null)
			{
				_msoulscat_WSS_UserCode = new ULSCat(117141542u);
			}
			return _msoulscat_WSS_UserCode;
		}
	}

	public static ULSCat msoulscat_WSS_LookupRelationships
	{
		get
		{
			if (_msoulscat_WSS_LookupRelationships == null)
			{
				_msoulscat_WSS_LookupRelationships = new ULSCat(117141547u);
			}
			return _msoulscat_WSS_LookupRelationships;
		}
	}

	public static ULSCat msoulscat_WSS_ListUniqueness
	{
		get
		{
			if (_msoulscat_WSS_ListUniqueness == null)
			{
				_msoulscat_WSS_ListUniqueness = new ULSCat(117141548u);
			}
			return _msoulscat_WSS_ListUniqueness;
		}
	}

	public static ULSCat msoulscat_WSS_AppDeployment
	{
		get
		{
			if (_msoulscat_WSS_AppDeployment == null)
			{
				_msoulscat_WSS_AppDeployment = new ULSCat(117141549u);
			}
			return _msoulscat_WSS_AppDeployment;
		}
	}

	public static ULSCat msoulscat_WSS_ObjectCache
	{
		get
		{
			if (_msoulscat_WSS_ObjectCache == null)
			{
				_msoulscat_WSS_ObjectCache = new ULSCat(117141550u);
			}
			return _msoulscat_WSS_ObjectCache;
		}
	}

	public static ULSCat msoulscat_WSS_ClaimsAuthentication
	{
		get
		{
			if (_msoulscat_WSS_ClaimsAuthentication == null)
			{
				_msoulscat_WSS_ClaimsAuthentication = new ULSCat(117141551u);
			}
			return _msoulscat_WSS_ClaimsAuthentication;
		}
	}

	public static ULSCat msoulscat_WSS_Monitoring
	{
		get
		{
			if (_msoulscat_WSS_Monitoring == null)
			{
				_msoulscat_WSS_Monitoring = new ULSCat(117141552u);
			}
			return _msoulscat_WSS_Monitoring;
		}
	}

	public static ULSCat msoulscat_WSS_Performance
	{
		get
		{
			if (_msoulscat_WSS_Performance == null)
			{
				_msoulscat_WSS_Performance = new ULSCat(117141553u);
			}
			return _msoulscat_WSS_Performance;
		}
	}

	public static ULSCat msoulscat_Csi_General
	{
		get
		{
			if (_msoulscat_Csi_General == null)
			{
				_msoulscat_Csi_General = new ULSCat(117141554u);
			}
			return _msoulscat_Csi_General;
		}
	}

	public static ULSCat msoulscat_WSS_SPRequest
	{
		get
		{
			if (_msoulscat_WSS_SPRequest == null)
			{
				_msoulscat_WSS_SPRequest = new ULSCat(117141555u);
			}
			return _msoulscat_WSS_SPRequest;
		}
	}

	public static ULSCat msoulscat_WSS_Migration
	{
		get
		{
			if (_msoulscat_WSS_Migration == null)
			{
				_msoulscat_WSS_Migration = new ULSCat(117141556u);
			}
			return _msoulscat_WSS_Migration;
		}
	}

	public static ULSCat msoulscat_WSS_StackTrace
	{
		get
		{
			if (_msoulscat_WSS_StackTrace == null)
			{
				_msoulscat_WSS_StackTrace = new ULSCat(117141557u);
			}
			return _msoulscat_WSS_StackTrace;
		}
	}

	public static ULSCat msoulscat_WSS_Alerts
	{
		get
		{
			if (_msoulscat_WSS_Alerts == null)
			{
				_msoulscat_WSS_Alerts = new ULSCat(117141558u);
			}
			return _msoulscat_WSS_Alerts;
		}
	}

	public static ULSCat msoulscat_WSS_TemplateCache
	{
		get
		{
			if (_msoulscat_WSS_TemplateCache == null)
			{
				_msoulscat_WSS_TemplateCache = new ULSCat(117141559u);
			}
			return _msoulscat_WSS_TemplateCache;
		}
	}

	public static ULSCat msoulscat_ULS_BSQM
	{
		get
		{
			if (_msoulscat_ULS_BSQM == null)
			{
				_msoulscat_ULS_BSQM = new ULSCat(117141560u);
			}
			return _msoulscat_ULS_BSQM;
		}
	}

	public static ULSCat msoulscat_WSS_ServiceConnections
	{
		get
		{
			if (_msoulscat_WSS_ServiceConnections == null)
			{
				_msoulscat_WSS_ServiceConnections = new ULSCat(117141561u);
			}
			return _msoulscat_WSS_ServiceConnections;
		}
	}

	public static ULSCat msoulscat_WSS_OfficeParser
	{
		get
		{
			if (_msoulscat_WSS_OfficeParser == null)
			{
				_msoulscat_WSS_OfficeParser = new ULSCat(117141562u);
			}
			return _msoulscat_WSS_OfficeParser;
		}
	}

	public static ULSCat msoulscat_WSS_DistributedCache
	{
		get
		{
			if (_msoulscat_WSS_DistributedCache == null)
			{
				_msoulscat_WSS_DistributedCache = new ULSCat(117141563u);
			}
			return _msoulscat_WSS_DistributedCache;
		}
	}

	public static ULSCat msoulscat_WSS_RequestManagement
	{
		get
		{
			if (_msoulscat_WSS_RequestManagement == null)
			{
				_msoulscat_WSS_RequestManagement = new ULSCat(117141564u);
			}
			return _msoulscat_WSS_RequestManagement;
		}
	}

	public static ULSCat msoulscat_WSS_AppManagement
	{
		get
		{
			if (_msoulscat_WSS_AppManagement == null)
			{
				_msoulscat_WSS_AppManagement = new ULSCat(117141565u);
			}
			return _msoulscat_WSS_AppManagement;
		}
	}

	public static ULSCat msoulscat_WSS_AppMarketplace
	{
		get
		{
			if (_msoulscat_WSS_AppMarketplace == null)
			{
				_msoulscat_WSS_AppMarketplace = new ULSCat(117141566u);
			}
			return _msoulscat_WSS_AppMarketplace;
		}
	}

	public static ULSCat msoulscat_WSS_Cobalt
	{
		get
		{
			if (_msoulscat_WSS_Cobalt == null)
			{
				_msoulscat_WSS_Cobalt = new ULSCat(117141567u);
			}
			return _msoulscat_WSS_Cobalt;
		}
	}

	public static ULSCat msoulscat_WS_Workflow
	{
		get
		{
			if (_msoulscat_WS_Workflow == null)
			{
				_msoulscat_WS_Workflow = new ULSCat(117141568u);
			}
			return _msoulscat_WS_Workflow;
		}
	}

	public static ULSCat msoulscat_WSS_ApplicationAuthentication
	{
		get
		{
			if (_msoulscat_WSS_ApplicationAuthentication == null)
			{
				_msoulscat_WSS_ApplicationAuthentication = new ULSCat(117141569u);
			}
			return _msoulscat_WSS_ApplicationAuthentication;
		}
	}

	public static ULSCat msoulscat_WSS_AzureAccessControl
	{
		get
		{
			if (_msoulscat_WSS_AzureAccessControl == null)
			{
				_msoulscat_WSS_AzureAccessControl = new ULSCat(117141570u);
			}
			return _msoulscat_WSS_AzureAccessControl;
		}
	}

	public static ULSCat msoulscat_WSS_Files
	{
		get
		{
			if (_msoulscat_WSS_Files == null)
			{
				_msoulscat_WSS_Files = new ULSCat(117141571u);
			}
			return _msoulscat_WSS_Files;
		}
	}

	public static ULSCat msoulscat_WSS_Auth
	{
		get
		{
			if (_msoulscat_WSS_Auth == null)
			{
				_msoulscat_WSS_Auth = new ULSCat(117141572u);
			}
			return _msoulscat_WSS_Auth;
		}
	}

	public static ULSCat msoulscat_WSS_UserSettingsProvider
	{
		get
		{
			if (_msoulscat_WSS_UserSettingsProvider == null)
			{
				_msoulscat_WSS_UserSettingsProvider = new ULSCat(117141573u);
			}
			return _msoulscat_WSS_UserSettingsProvider;
		}
	}

	public static ULSCat msoulscat_WSS_Security
	{
		get
		{
			if (_msoulscat_WSS_Security == null)
			{
				_msoulscat_WSS_Security = new ULSCat(117141574u);
			}
			return _msoulscat_WSS_Security;
		}
	}

	public static ULSCat msoulscat_WSS_Auditing
	{
		get
		{
			if (_msoulscat_WSS_Auditing == null)
			{
				_msoulscat_WSS_Auditing = new ULSCat(117141575u);
			}
			return _msoulscat_WSS_Auditing;
		}
	}

	public static ULSCat msoulscat_WSS_OfficialFile
	{
		get
		{
			if (_msoulscat_WSS_OfficialFile == null)
			{
				_msoulscat_WSS_OfficialFile = new ULSCat(117141576u);
			}
			return _msoulscat_WSS_OfficialFile;
		}
	}

	public static ULSCat msoulscat_WSS_NetworkUsage
	{
		get
		{
			if (_msoulscat_WSS_NetworkUsage == null)
			{
				_msoulscat_WSS_NetworkUsage = new ULSCat(117141577u);
			}
			return _msoulscat_WSS_NetworkUsage;
		}
	}

	public static ULSCat msoulscat_WSS_WOPI
	{
		get
		{
			if (_msoulscat_WSS_WOPI == null)
			{
				_msoulscat_WSS_WOPI = new ULSCat(117141578u);
			}
			return _msoulscat_WSS_WOPI;
		}
	}

	public static ULSCat msoulscat_WSS_BECWebService
	{
		get
		{
			if (_msoulscat_WSS_BECWebService == null)
			{
				_msoulscat_WSS_BECWebService = new ULSCat(117141579u);
			}
			return _msoulscat_WSS_BECWebService;
		}
	}

	public static ULSCat msoulscat_WSS_RelatedItems
	{
		get
		{
			if (_msoulscat_WSS_RelatedItems == null)
			{
				_msoulscat_WSS_RelatedItems = new ULSCat(117141580u);
			}
			return _msoulscat_WSS_RelatedItems;
		}
	}

	public static ULSCat msoulscat_WSS_DocumentSharing
	{
		get
		{
			if (_msoulscat_WSS_DocumentSharing == null)
			{
				_msoulscat_WSS_DocumentSharing = new ULSCat(117141581u);
			}
			return _msoulscat_WSS_DocumentSharing;
		}
	}

	public static ULSCat msoulscat_WSS_Csom
	{
		get
		{
			if (_msoulscat_WSS_Csom == null)
			{
				_msoulscat_WSS_Csom = new ULSCat(117141582u);
			}
			return _msoulscat_WSS_Csom;
		}
	}

	public static ULSCat msoulscat_WSS_CsomApi
	{
		get
		{
			if (_msoulscat_WSS_CsomApi == null)
			{
				_msoulscat_WSS_CsomApi = new ULSCat(117141583u);
			}
			return _msoulscat_WSS_CsomApi;
		}
	}

	public static ULSCat msoulscat_WSS_RESTfulListData
	{
		get
		{
			if (_msoulscat_WSS_RESTfulListData == null)
			{
				_msoulscat_WSS_RESTfulListData = new ULSCat(117141584u);
			}
			return _msoulscat_WSS_RESTfulListData;
		}
	}

	public static ULSCat msoulscat_WSS_DocumentMove
	{
		get
		{
			if (_msoulscat_WSS_DocumentMove == null)
			{
				_msoulscat_WSS_DocumentMove = new ULSCat(117141585u);
			}
			return _msoulscat_WSS_DocumentMove;
		}
	}

	public static ULSCat msoulscat_WSS_MarketplaceWebService
	{
		get
		{
			if (_msoulscat_WSS_MarketplaceWebService == null)
			{
				_msoulscat_WSS_MarketplaceWebService = new ULSCat(117141586u);
			}
			return _msoulscat_WSS_MarketplaceWebService;
		}
	}

	public static ULSCat msoulscat_WSS_DevEvents
	{
		get
		{
			if (_msoulscat_WSS_DevEvents == null)
			{
				_msoulscat_WSS_DevEvents = new ULSCat(117141587u);
			}
			return _msoulscat_WSS_DevEvents;
		}
	}

	public static ULSCat msoulscat_WSS_AppSiteContexts
	{
		get
		{
			if (_msoulscat_WSS_AppSiteContexts == null)
			{
				_msoulscat_WSS_AppSiteContexts = new ULSCat(117141588u);
			}
			return _msoulscat_WSS_AppSiteContexts;
		}
	}

	public static ULSCat msoulscat_WSS_AppHostingQuotaManagement
	{
		get
		{
			if (_msoulscat_WSS_AppHostingQuotaManagement == null)
			{
				_msoulscat_WSS_AppHostingQuotaManagement = new ULSCat(117141589u);
			}
			return _msoulscat_WSS_AppHostingQuotaManagement;
		}
	}

	public static ULSCat msoulscat_WSS_AppMonitoring
	{
		get
		{
			if (_msoulscat_WSS_AppMonitoring == null)
			{
				_msoulscat_WSS_AppMonitoring = new ULSCat(117141590u);
			}
			return _msoulscat_WSS_AppMonitoring;
		}
	}

	public static ULSCat msoulscat_WSS_Audit
	{
		get
		{
			if (_msoulscat_WSS_Audit == null)
			{
				_msoulscat_WSS_Audit = new ULSCat(117141591u);
			}
			return _msoulscat_WSS_Audit;
		}
	}

	public static ULSCat msoulscat_WSS_SolutionExporter
	{
		get
		{
			if (_msoulscat_WSS_SolutionExporter == null)
			{
				_msoulscat_WSS_SolutionExporter = new ULSCat(117141592u);
			}
			return _msoulscat_WSS_SolutionExporter;
		}
	}

	public static ULSCat msoulscat_WSS_AppAuth
	{
		get
		{
			if (_msoulscat_WSS_AppAuth == null)
			{
				_msoulscat_WSS_AppAuth = new ULSCat(117141593u);
			}
			return _msoulscat_WSS_AppAuth;
		}
	}

	public static ULSCat msoulscat_WSS_AspRuntime
	{
		get
		{
			if (_msoulscat_WSS_AspRuntime == null)
			{
				_msoulscat_WSS_AspRuntime = new ULSCat(117141594u);
			}
			return _msoulscat_WSS_AspRuntime;
		}
	}

	public static ULSCat msoulscat_WSS_OnlineAppPrincipal
	{
		get
		{
			if (_msoulscat_WSS_OnlineAppPrincipal == null)
			{
				_msoulscat_WSS_OnlineAppPrincipal = new ULSCat(117141595u);
			}
			return _msoulscat_WSS_OnlineAppPrincipal;
		}
	}

	public static ULSCat msoulscat_WSS_TWS
	{
		get
		{
			if (_msoulscat_WSS_TWS == null)
			{
				_msoulscat_WSS_TWS = new ULSCat(117141596u);
			}
			return _msoulscat_WSS_TWS;
		}
	}

	public static ULSCat msoulscat_WSS_Flighting
	{
		get
		{
			if (_msoulscat_WSS_Flighting == null)
			{
				_msoulscat_WSS_Flighting = new ULSCat(117141597u);
			}
			return _msoulscat_WSS_Flighting;
		}
	}

	public static ULSCat msoulscat_WSS_SkySync
	{
		get
		{
			if (_msoulscat_WSS_SkySync == null)
			{
				_msoulscat_WSS_SkySync = new ULSCat(117141598u);
			}
			return _msoulscat_WSS_SkySync;
		}
	}

	public static ULSCat msoulscat_WSS_AuditOptics
	{
		get
		{
			if (_msoulscat_WSS_AuditOptics == null)
			{
				_msoulscat_WSS_AuditOptics = new ULSCat(117141599u);
			}
			return _msoulscat_WSS_AuditOptics;
		}
	}

	public static ULSCat msoulscat_WSS_Migrate
	{
		get
		{
			if (_msoulscat_WSS_Migrate == null)
			{
				_msoulscat_WSS_Migrate = new ULSCat(117141600u);
			}
			return _msoulscat_WSS_Migrate;
		}
	}

	public static ULSCat msoulscat_WSS_Abs
	{
		get
		{
			if (_msoulscat_WSS_Abs == null)
			{
				_msoulscat_WSS_Abs = new ULSCat(117141601u);
			}
			return _msoulscat_WSS_Abs;
		}
	}

	public static ULSCat msoulscat_WSS_MountPoint
	{
		get
		{
			if (_msoulscat_WSS_MountPoint == null)
			{
				_msoulscat_WSS_MountPoint = new ULSCat(117141602u);
			}
			return _msoulscat_WSS_MountPoint;
		}
	}

	public static ULSCat msoulscat_WSS_Search
	{
		get
		{
			if (_msoulscat_WSS_Search == null)
			{
				_msoulscat_WSS_Search = new ULSCat(117141603u);
			}
			return _msoulscat_WSS_Search;
		}
	}

	public static ULSCat msoulscat_WSS_Resolve
	{
		get
		{
			if (_msoulscat_WSS_Resolve == null)
			{
				_msoulscat_WSS_Resolve = new ULSCat(117141604u);
			}
			return _msoulscat_WSS_Resolve;
		}
	}

	public static ULSCat msoulscat_WSS_UserKey
	{
		get
		{
			if (_msoulscat_WSS_UserKey == null)
			{
				_msoulscat_WSS_UserKey = new ULSCat(117141606u);
			}
			return _msoulscat_WSS_UserKey;
		}
	}

	public static ULSCat msoulscat_WSS_SiteMaster
	{
		get
		{
			if (_msoulscat_WSS_SiteMaster == null)
			{
				_msoulscat_WSS_SiteMaster = new ULSCat(117141607u);
			}
			return _msoulscat_WSS_SiteMaster;
		}
	}

	public static ULSCat msoulscat_WSS_SiteCache
	{
		get
		{
			if (_msoulscat_WSS_SiteCache == null)
			{
				_msoulscat_WSS_SiteCache = new ULSCat(117141608u);
			}
			return _msoulscat_WSS_SiteCache;
		}
	}

	public static ULSCat msoulscat_WSS_SiteMap
	{
		get
		{
			if (_msoulscat_WSS_SiteMap == null)
			{
				_msoulscat_WSS_SiteMap = new ULSCat(117141609u);
			}
			return _msoulscat_WSS_SiteMap;
		}
	}

	public static ULSCat msoulscat_WSS_UnifiedAudit
	{
		get
		{
			if (_msoulscat_WSS_UnifiedAudit == null)
			{
				_msoulscat_WSS_UnifiedAudit = new ULSCat(117141610u);
			}
			return _msoulscat_WSS_UnifiedAudit;
		}
	}

	public static ULSCat msoulscat_WSS_ConfigCache
	{
		get
		{
			if (_msoulscat_WSS_ConfigCache == null)
			{
				_msoulscat_WSS_ConfigCache = new ULSCat(117141611u);
			}
			return _msoulscat_WSS_ConfigCache;
		}
	}

	public static ULSCat msoulscat_WSS_ConfigDB
	{
		get
		{
			if (_msoulscat_WSS_ConfigDB == null)
			{
				_msoulscat_WSS_ConfigDB = new ULSCat(117141612u);
			}
			return _msoulscat_WSS_ConfigDB;
		}
	}

	public static ULSCat msoulscat_WSS_ODL
	{
		get
		{
			if (_msoulscat_WSS_ODL == null)
			{
				_msoulscat_WSS_ODL = new ULSCat(117141613u);
			}
			return _msoulscat_WSS_ODL;
		}
	}

	public static ULSCat msoulscat_WSS_StaticConfiguration
	{
		get
		{
			if (_msoulscat_WSS_StaticConfiguration == null)
			{
				_msoulscat_WSS_StaticConfiguration = new ULSCat(117141614u);
			}
			return _msoulscat_WSS_StaticConfiguration;
		}
	}

	public static ULSCat msoulscat_WSS_NetworkTelemetry
	{
		get
		{
			if (_msoulscat_WSS_NetworkTelemetry == null)
			{
				_msoulscat_WSS_NetworkTelemetry = new ULSCat(117141615u);
			}
			return _msoulscat_WSS_NetworkTelemetry;
		}
	}

	public static ULSCat msoulscat_WSS_SPFederatedDirectory
	{
		get
		{
			if (_msoulscat_WSS_SPFederatedDirectory == null)
			{
				_msoulscat_WSS_SPFederatedDirectory = new ULSCat(117141616u);
			}
			return _msoulscat_WSS_SPFederatedDirectory;
		}
	}

	public static ULSCat msoulscat_WSS_AudienceValidation
	{
		get
		{
			if (_msoulscat_WSS_AudienceValidation == null)
			{
				_msoulscat_WSS_AudienceValidation = new ULSCat(117141617u);
			}
			return _msoulscat_WSS_AudienceValidation;
		}
	}

	public static ULSCat msoulscat_WSS_KillSwitch
	{
		get
		{
			if (_msoulscat_WSS_KillSwitch == null)
			{
				_msoulscat_WSS_KillSwitch = new ULSCat(117141618u);
			}
			return _msoulscat_WSS_KillSwitch;
		}
	}

	public static ULSCat msoulscat_WSS_CloudDns
	{
		get
		{
			if (_msoulscat_WSS_CloudDns == null)
			{
				_msoulscat_WSS_CloudDns = new ULSCat(117141619u);
			}
			return _msoulscat_WSS_CloudDns;
		}
	}

	public static ULSCat msoulscat_WSS_ComplianceSettings
	{
		get
		{
			if (_msoulscat_WSS_ComplianceSettings == null)
			{
				_msoulscat_WSS_ComplianceSettings = new ULSCat(117141620u);
			}
			return _msoulscat_WSS_ComplianceSettings;
		}
	}

	public static ULSCat msoulscat_WSS_MicroServices
	{
		get
		{
			if (_msoulscat_WSS_MicroServices == null)
			{
				_msoulscat_WSS_MicroServices = new ULSCat(117141621u);
			}
			return _msoulscat_WSS_MicroServices;
		}
	}

	public static ULSCat msoulscat_WSS_SecurityTokenService
	{
		get
		{
			if (_msoulscat_WSS_SecurityTokenService == null)
			{
				_msoulscat_WSS_SecurityTokenService = new ULSCat(117141622u);
			}
			return _msoulscat_WSS_SecurityTokenService;
		}
	}

	public static ULSCat msoulscat_WSS_PolicyEnforcement
	{
		get
		{
			if (_msoulscat_WSS_PolicyEnforcement == null)
			{
				_msoulscat_WSS_PolicyEnforcement = new ULSCat(117141623u);
			}
			return _msoulscat_WSS_PolicyEnforcement;
		}
	}

	public static ULSCat msoulscat_WSS_DynamicClaims
	{
		get
		{
			if (_msoulscat_WSS_DynamicClaims == null)
			{
				_msoulscat_WSS_DynamicClaims = new ULSCat(117141624u);
			}
			return _msoulscat_WSS_DynamicClaims;
		}
	}

	public static ULSCat msoulscat_WSS_TenantRouting
	{
		get
		{
			if (_msoulscat_WSS_TenantRouting == null)
			{
				_msoulscat_WSS_TenantRouting = new ULSCat(117141625u);
			}
			return _msoulscat_WSS_TenantRouting;
		}
	}

	public static ULSCat msoulscat_WSS_CDN
	{
		get
		{
			if (_msoulscat_WSS_CDN == null)
			{
				_msoulscat_WSS_CDN = new ULSCat(117141626u);
			}
			return _msoulscat_WSS_CDN;
		}
	}

	public static ULSCat msoulscat_wss_ABSPreDrain
	{
		get
		{
			if (_msoulscat_wss_ABSPreDrain == null)
			{
				_msoulscat_wss_ABSPreDrain = new ULSCat(117141627u);
			}
			return _msoulscat_wss_ABSPreDrain;
		}
	}

	public static ULSCat msoulscat_WSS_Token
	{
		get
		{
			if (_msoulscat_WSS_Token == null)
			{
				_msoulscat_WSS_Token = new ULSCat(117141628u);
			}
			return _msoulscat_WSS_Token;
		}
	}

	public static ULSCat msoulscat_WSS_TenantAdmin
	{
		get
		{
			if (_msoulscat_WSS_TenantAdmin == null)
			{
				_msoulscat_WSS_TenantAdmin = new ULSCat(117141629u);
			}
			return _msoulscat_WSS_TenantAdmin;
		}
	}

	public static ULSCat msoulscat_WSS_MultiGeo
	{
		get
		{
			if (_msoulscat_WSS_MultiGeo == null)
			{
				_msoulscat_WSS_MultiGeo = new ULSCat(117141630u);
			}
			return _msoulscat_WSS_MultiGeo;
		}
	}

	public static ULSCat msoulscat_WSS_SecurityTokenHandler
	{
		get
		{
			if (_msoulscat_WSS_SecurityTokenHandler == null)
			{
				_msoulscat_WSS_SecurityTokenHandler = new ULSCat(117141631u);
			}
			return _msoulscat_WSS_SecurityTokenHandler;
		}
	}

	public static ULSCat msoulscat_WSS_SecurityTokenServiceCaller
	{
		get
		{
			if (_msoulscat_WSS_SecurityTokenServiceCaller == null)
			{
				_msoulscat_WSS_SecurityTokenServiceCaller = new ULSCat(117141632u);
			}
			return _msoulscat_WSS_SecurityTokenServiceCaller;
		}
	}

	public static ULSCat msoulscat_WSS_TokenBinding
	{
		get
		{
			if (_msoulscat_WSS_TokenBinding == null)
			{
				_msoulscat_WSS_TokenBinding = new ULSCat(117141633u);
			}
			return _msoulscat_WSS_TokenBinding;
		}
	}

	public static ULSCat msoulscat_WSS_Cookies
	{
		get
		{
			if (_msoulscat_WSS_Cookies == null)
			{
				_msoulscat_WSS_Cookies = new ULSCat(117141641u);
			}
			return _msoulscat_WSS_Cookies;
		}
	}

	public static ULSCat msoulscat_ULS
	{
		get
		{
			if (_msoulscat_ULS == null)
			{
				_msoulscat_ULS = new ULSCat(71729153u);
			}
			return _msoulscat_ULS;
		}
	}

	public static ULSCat msoulscat_ULS_Correlation
	{
		get
		{
			if (_msoulscat_ULS_Correlation == null)
			{
				_msoulscat_ULS_Correlation = new ULSCat(71729154u);
			}
			return _msoulscat_ULS_Correlation;
		}
	}

	public static ULSCat msoulscat_ULS_SQM
	{
		get
		{
			if (_msoulscat_ULS_SQM == null)
			{
				_msoulscat_ULS_SQM = new ULSCat(71729155u);
			}
			return _msoulscat_ULS_SQM;
		}
	}

	public static ULSCat msoulscat_ULS_MicroTrace
	{
		get
		{
			if (_msoulscat_ULS_MicroTrace == null)
			{
				_msoulscat_ULS_MicroTrace = new ULSCat(71729156u);
			}
			return _msoulscat_ULS_MicroTrace;
		}
	}

	public static ULSCat msoulscat_ULS_Controller
	{
		get
		{
			if (_msoulscat_ULS_Controller == null)
			{
				_msoulscat_ULS_Controller = new ULSCat(71729157u);
			}
			return _msoulscat_ULS_Controller;
		}
	}

	public static ULSCat msoulscat_SPS_BusinessData
	{
		get
		{
			if (_msoulscat_SPS_BusinessData == null)
			{
				_msoulscat_SPS_BusinessData = new ULSCat(38973460u);
			}
			return _msoulscat_SPS_BusinessData;
		}
	}

	public static ULSCat msoulscat_Osi_BUls
	{
		get
		{
			if (_msoulscat_Osi_BUls == null)
			{
				_msoulscat_Osi_BUls = new ULSCat(83046401u);
			}
			return _msoulscat_Osi_BUls;
		}
	}

	public static ULSCat msoulscat_Osi_BUlsBeacon
	{
		get
		{
			if (_msoulscat_Osi_BUlsBeacon == null)
			{
				_msoulscat_Osi_BUlsBeacon = new ULSCat(83046402u);
			}
			return _msoulscat_Osi_BUlsBeacon;
		}
	}

	public static ULSCat msoulscat_Osi_BUlsUploader
	{
		get
		{
			if (_msoulscat_Osi_BUlsUploader == null)
			{
				_msoulscat_Osi_BUlsUploader = new ULSCat(83046403u);
			}
			return _msoulscat_Osi_BUlsUploader;
		}
	}

	public static ULSCat msoulscat_Osi_BUlsCachingHost
	{
		get
		{
			if (_msoulscat_Osi_BUlsCachingHost == null)
			{
				_msoulscat_Osi_BUlsCachingHost = new ULSCat(83046404u);
			}
			return _msoulscat_Osi_BUlsCachingHost;
		}
	}

	public static ULSCat msoulscat_Osi_BUlsClientCore
	{
		get
		{
			if (_msoulscat_Osi_BUlsClientCore == null)
			{
				_msoulscat_Osi_BUlsClientCore = new ULSCat(83046405u);
			}
			return _msoulscat_Osi_BUlsClientCore;
		}
	}

	public static ULSCat msoulscat_Osi_BUlsListener
	{
		get
		{
			if (_msoulscat_Osi_BUlsListener == null)
			{
				_msoulscat_Osi_BUlsListener = new ULSCat(83046406u);
			}
			return _msoulscat_Osi_BUlsListener;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpLogging
	{
		get
		{
			if (_msoulscat_Osi_MsoSpLogging == null)
			{
				_msoulscat_Osi_MsoSpLogging = new ULSCat(83046407u);
			}
			return _msoulscat_Osi_MsoSpLogging;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpLogSanitizer
	{
		get
		{
			if (_msoulscat_Osi_MsoSpLogSanitizer == null)
			{
				_msoulscat_Osi_MsoSpLogSanitizer = new ULSCat(83046408u);
			}
			return _msoulscat_Osi_MsoSpLogSanitizer;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpBrowserError
	{
		get
		{
			if (_msoulscat_Osi_MsoSpBrowserError == null)
			{
				_msoulscat_Osi_MsoSpBrowserError = new ULSCat(83046409u);
			}
			return _msoulscat_Osi_MsoSpBrowserError;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpDebugAssert
	{
		get
		{
			if (_msoulscat_Osi_MsoSpDebugAssert == null)
			{
				_msoulscat_Osi_MsoSpDebugAssert = new ULSCat(83046410u);
			}
			return _msoulscat_Osi_MsoSpDebugAssert;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpConfiguration
	{
		get
		{
			if (_msoulscat_Osi_MsoSpConfiguration == null)
			{
				_msoulscat_Osi_MsoSpConfiguration = new ULSCat(83046411u);
			}
			return _msoulscat_Osi_MsoSpConfiguration;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpServiceInstanceFinder
	{
		get
		{
			if (_msoulscat_Osi_MsoSpServiceInstanceFinder == null)
			{
				_msoulscat_Osi_MsoSpServiceInstanceFinder = new ULSCat(83046412u);
			}
			return _msoulscat_Osi_MsoSpServiceInstanceFinder;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpHealthMonitoring
	{
		get
		{
			if (_msoulscat_Osi_MsoSpHealthMonitoring == null)
			{
				_msoulscat_Osi_MsoSpHealthMonitoring = new ULSCat(83046413u);
			}
			return _msoulscat_Osi_MsoSpHealthMonitoring;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpPerfMetrics
	{
		get
		{
			if (_msoulscat_Osi_MsoSpPerfMetrics == null)
			{
				_msoulscat_Osi_MsoSpPerfMetrics = new ULSCat(83046414u);
			}
			return _msoulscat_Osi_MsoSpPerfMetrics;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpGlobalization
	{
		get
		{
			if (_msoulscat_Osi_MsoSpGlobalization == null)
			{
				_msoulscat_Osi_MsoSpGlobalization = new ULSCat(83046415u);
			}
			return _msoulscat_Osi_MsoSpGlobalization;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpPortableLoggingUnclassified
	{
		get
		{
			if (_msoulscat_Osi_MsoSpPortableLoggingUnclassified == null)
			{
				_msoulscat_Osi_MsoSpPortableLoggingUnclassified = new ULSCat(83046416u);
			}
			return _msoulscat_Osi_MsoSpPortableLoggingUnclassified;
		}
	}

	public static ULSCat msoulscat_Osi_MsoSpIdentity
	{
		get
		{
			if (_msoulscat_Osi_MsoSpIdentity == null)
			{
				_msoulscat_Osi_MsoSpIdentity = new ULSCat(83046417u);
			}
			return _msoulscat_Osi_MsoSpIdentity;
		}
	}

	private ULSCat(uint value)
		: base(value)
	{
	}
}
