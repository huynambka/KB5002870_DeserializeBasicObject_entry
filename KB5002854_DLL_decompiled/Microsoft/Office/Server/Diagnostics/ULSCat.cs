namespace Microsoft.Office.Server.Diagnostics;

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

	private static ULSCat _msoulscat_OSRV_General;

	private static ULSCat _msoulscat_OSRV_SetupUpgrade;

	private static ULSCat _msoulscat_OSRV_SharedServices;

	private static ULSCat _msoulscat_OSRV_Taxonomy;

	private static ULSCat _msoulscat_OSRV_OpenXml;

	private static ULSCat _msoulscat_featurepushdownmanager_cs;

	private static ULSCat _msoulscat_jobhandler_cs;

	private static ULSCat _msoulscat_setuplicensing_cs;

	private static ULSCat _msoulscat_audit_cs;

	private static ULSCat _msoulscat_commandbase_cs;

	private static ULSCat _msoulscat_validators_cs;

	private static ULSCat _msoulscat_ups_cs;

	private static ULSCat _msoulscat_httpencodingutility_cs;

	private static ULSCat _msoulscat_preparetomove_cs;

	private static ULSCat _msoulscat_synccommands_cs;

	private static ULSCat _msoulscat_userprofile_cs;

	private static ULSCat _msoulscat_userprofilemanager_cs;

	private static ULSCat _msoulscat_sessionstateservice;

	private static ULSCat _msoulscat_MOSS_SocialData;

	private static ULSCat _msoulscat_WSS_Database;

	private static ULSCat _msoulscat_WSS_Topology;

	private static ULSCat _msoulscat_stateservice;

	private static ULSCat _msoulscat_spcache_cs;

	private static ULSCat _msoulscat_spcacheconfig_cs;

	private static ULSCat _msoulscat_WS_Workflow;

	private static ULSCat _msoulscat_WSS_DistributedCache;

	private static ULSCat _msoulscat_FederatedDirectoryCore;

	private static ULSCat _msoulscat_FederatedDirectoryAdapter;

	private static ULSCat _msoulscat_MySiteProvisioning;

	private static ULSCat _msoulscat_SiteProvisioning;

	private static ULSCat _msoulscat_userprofilemonitor_cs;

	private static ULSCat _msoulscat_ULS;

	private static ULSCat _msoulscat_ULS_Correlation;

	private static ULSCat _msoulscat_ULS_SQM;

	private static ULSCat _msoulscat_ULS_MicroTrace;

	private static ULSCat _msoulscat_ACCSRV_Test;

	private static ULSCat _msoulscat_ACCSRV_Data;

	private static ULSCat _msoulscat_ACCSRV_Publish;

	private static ULSCat _msoulscat_ACCSRV_Macro;

	private static ULSCat _msoulscat_ACCSRV_Query;

	private static ULSCat _msoulscat_ACCSRV_UI;

	private static ULSCat _msoulscat_ACCSRV_Administration;

	private static ULSCat _msoulscat_ACCSRV_Unknown;

	private static ULSCat _msoulscat_ACCSRV_WFE;

	private static ULSCat _msoulscat_ACCSRV_Expression;

	private static ULSCat _msoulscat_ACCSRV_Design;

	private static ULSCat _msoulscat_ACCSRV_Database;

	private static ULSCat _msoulscat_ACCSRV_Host;

	private static ULSCat _msoulscat_ACCSRV_ExternalData;

	private static ULSCat _msoulscat_ACCSRV_DataPipeline;

	private static ULSCat _msoulscat_ACCSRV14_Data;

	private static ULSCat _msoulscat_ACCSRV14_Publish;

	private static ULSCat _msoulscat_ACCSRV14_Macro;

	private static ULSCat _msoulscat_ACCSRV14_Query;

	private static ULSCat _msoulscat_ACCSRV14_UI;

	private static ULSCat _msoulscat_ACCSRV14_Administration;

	private static ULSCat _msoulscat_ACCSRV14_Unknown;

	private static ULSCat _msoulscat_ACCSRV14_WFE;

	private static ULSCat _msoulscat_ACCSRV14_Expression;

	private static ULSCat _msoulscat_ACCSRV14_Design;

	private static ULSCat _msoulscat_ACCSRV14_Database;

	private static ULSCat _msoulscat_CMS_Caching;

	private static ULSCat _msoulscat_CMS_ContentPropagation;

	private static ULSCat _msoulscat_CMS_Migration;

	private static ULSCat _msoulscat_CMS_Provisioning;

	private static ULSCat _msoulscat_CMS_Publishing;

	private static ULSCat _msoulscat_CMS_SiteManagement;

	private static ULSCat _msoulscat_CMS_AssetLibrary;

	private static ULSCat _msoulscat_CMIS_Connectors;

	private static ULSCat _msoulscat_cs_general;

	private static ULSCat _msoulscat_cs_doc_conv;

	private static ULSCat _msoulscat_DLC_DM;

	private static ULSCat _msoulscat_DLC_OfficialFile;

	private static ULSCat _msoulscat_DLC_Policy;

	private static ULSCat _msoulscat_DLC_Workflow;

	private static ULSCat _msoulscat_DLC_Reporting;

	private static ULSCat _msoulscat_DLC_DocumentSets;

	private static ULSCat _msoulscat_DLC_Routing;

	private static ULSCat _msoulscat_DLC_DocumentTransforms;

	private static ULSCat _msoulscat_DLC_Holds;

	private static ULSCat _msoulscat_DLC_Discovery;

	private static ULSCat _msoulscat_DLC_IrmProtector;

	private static ULSCat _msoulscat_DLC_UsageOptics;

	private static ULSCat _msoulscat_DLC_PerfOptics;

	private static ULSCat _msoulscat_DLC_ErrorOptics;

	private static ULSCat _msoulscat_DLC_UnifiedPolicySync;

	private static ULSCat _msoulscat_DLC_UnifiedDlpPolicyApplication;

	private static ULSCat _msoulscat_DLC_TaskGenerator;

	private static ULSCat _msoulscat_docconv_launcher;

	private static ULSCat _msoulscat_docconv_loadbalancer;

	private static ULSCat _msoulscat_docconv_spservices;

	private static ULSCat _msoulscat_EAWF_EGPagecode;

	private static ULSCat _msoulscat_EAWF_Lib;

	private static ULSCat _msoulscat_EAWF_Schedules;

	private static ULSCat _msoulscat_EAWF_SOAP;

	private static ULSCat _msoulscat_EDU_DataAccessLayer;

	private static ULSCat _msoulscat_EDU_DataAggregator;

	private static ULSCat _msoulscat_EDU_LyncIntegration;

	private static ULSCat _msoulscat_EDU_ExchangeIntegration;

	private static ULSCat _msoulscat_EDU_Notifications;

	private static ULSCat _msoulscat_EDU_Provisioning;

	private static ULSCat _msoulscat_EDU_OperationalDataStore;

	private static ULSCat _msoulscat_EDU_DigitalBookstore;

	private static ULSCat _msoulscat_EDU_Quiz;

	private static ULSCat _msoulscat_EDU_Administration;

	private static ULSCat _msoulscat_EDU_PresentationLayer;

	private static ULSCat _msoulscat_EDU_ChangePuller;

	private static ULSCat _msoulscat_formservices_administration;

	private static ULSCat _msoulscat_formservices_deployment;

	private static ULSCat _msoulscat_formservices_runtime;

	private static ULSCat _msoulscat_formservices_runtime_businesslogic;

	private static ULSCat _msoulscat_formservices_runtime_dataconnections;

	private static ULSCat _msoulscat_formservices_runtime_stateservice;

	private static ULSCat _msoulscat_formservices_maintenance;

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

	private static ULSCat _msoulscat_PPS_MonitoringAndAnalytics;

	private static ULSCat _msoulscat_TranslationServices_General;

	private static ULSCat _msoulscat_TranslationServices_TimerJob;

	private static ULSCat _msoulscat_TranslationServices_ObjectModel;

	private static ULSCat _msoulscat_TranslationServices_DocSave;

	private static ULSCat _msoulscat_TranslationServices_ServiceInit;

	private static ULSCat _msoulscat_TranslationServices_DatabaseInteraction;

	private static ULSCat _msoulscat_TranslationServices_BackupRestore;

	private static ULSCat _msoulscat_TranslationServices_PowerShell;

	private static ULSCat _msoulscat_TranslationServices_AdminUI;

	private static ULSCat _msoulscat_TranslationServices_DocumentParsing;

	private static ULSCat _msoulscat_TranslationServices_MachineTranslation;

	private static ULSCat _msoulscat_TranslationServices_SyncJob;

	private static ULSCat _msoulscat_SMS_Translation;

	private static ULSCat _msoulscat_SPS_Administration;

	private static ULSCat _msoulscat_SPS_AdministrationV2;

	private static ULSCat _msoulscat_SPS_BackwardCompatOM;

	private static ULSCat _msoulscat_SPS_BusinessData;

	private static ULSCat _msoulscat_SPS_Runtime;

	private static ULSCat _msoulscat_SPS_SiteDirectory;

	private static ULSCat _msoulscat_SPS_UserProfiles;

	private static ULSCat _msoulscat_SPS_WebParts;

	private static ULSCat _msoulscat_abstractentityinstance_cs;

	private static ULSCat _msoulscat_applicationregistry_cs;

	private static ULSCat _msoulscat_linkscheckerjobcommandline_cs;

	private static ULSCat _msoulscat_safeeventlog_cs;

	private static ULSCat _msoulscat_longrunningoperation;

	private static ULSCat _msoulscat_personalsites_aspx_cs;

	private static ULSCat _msoulscat_businessdatafield_cs;

	private static ULSCat _msoulscat_businessdatafieldcontrol_cs;

	private static ULSCat _msoulscat_businessdatasynchronizerjob_cs;

	private static ULSCat _msoulscat_categorydetail_cs;

	private static ULSCat _msoulscat_excelprofilepage_cs;

	private static ULSCat _msoulscat_scorecardfiltertoolpart_cs;

	private static ULSCat _msoulscat_usercontextfiltertoolpart_cs;

	private static ULSCat _msoulscat_groupdetailwebpart_cs;

	private static ULSCat _msoulscat_memberswebpart_cs;

	private static ULSCat _msoulscat_relatedgroupswebpart_cs;

	private static ULSCat _msoulscat_cacheablewebpart_cs;

	private static ULSCat _msoulscat_sitedirectoryutil_cs;

	private static ULSCat _msoulscat_mypersonalspace_cs;

	private static ULSCat _msoulscat_portalapi_cs;

	private static ULSCat _msoulscat_quicklinks_cs;

	private static ULSCat _msoulscat_webpart_cs;

	private static ULSCat _msoulscat_searchboxex_cs;

	private static ULSCat _msoulscat_categorywebparttoolbar_cs;

	private static ULSCat _msoulscat_personalpages_cs;

	private static ULSCat _msoulscat_webpartpage_cs;

	private static ULSCat _msoulscat_tasksandtools_cs;

	private static ULSCat _msoulscat_profileimagepicker_cs;

	private static ULSCat _msoulscat_profilepropertyloader_cs;

	private static ULSCat _msoulscat_siteupgradeutils_cs;

	private static ULSCat _msoulscat_itempicker_cs;

	private static ULSCat _msoulscat_soapserverexception_cs;

	private static ULSCat _msoulscat_spscrawl_asmx_cs;

	private static ULSCat _msoulscat_toolbar_cs_pp;

	private static ULSCat _msoulscat_SPS_People;

	private static ULSCat _msoulscat_SPS_ClaimsAuthentication;

	private static ULSCat _msoulscat_SPS_ExchangeNotification;

	private static ULSCat _msoulscat_SPS_Communities;

	private static ULSCat _msoulscat_SPS_ProjectDiscovery;

	private static ULSCat _msoulscat_SPS_CollaborationMailbox;

	private static ULSCat _msoulscat_SPS_Microfeeds;

	private static ULSCat _msoulscat_SPS_MySiteDocumentLibrary;

	private static ULSCat _msoulscat_SPS_PersonalSiteInstantiation;

	private static ULSCat _msoulscat_SPS_FeedCache;

	private static ULSCat _msoulscat_SPS_PersonalSiteUpgrade;

	private static ULSCat _msoulscat_SPS_ContentFollowing;

	private static ULSCat _msoulscat_WorkManagementExchangeSync;

	private static ULSCat _msoulscat_WorkManagementService;

	private static ULSCat _msoulscat_WorkManagementDataModel;

	private static ULSCat _msoulscat_WorkManagementTasksDashboard;

	private static ULSCat _msoulscat_SPS_AnnouncementTiles;

	private static ULSCat _msoulscat_SPS_Group;

	private static ULSCat _msoulscat_MyProjects;

	private static ULSCat _msoulscat_SPS_PointPublishing;

	private static ULSCat _msoulscat_SPS_PublicCdn;

	private static ULSCat _msoulscat_SPS_PersonalCache;

	private static ULSCat _msoulscat_spx_general;

	private static ULSCat _msoulscat_spx_website;

	private static ULSCat _msoulscat_SPS_SecureStoreService;

	private static ULSCat _msoulscat_VSRV_Administration;

	private static ULSCat _msoulscat_VSRV_DataConnection;

	private static ULSCat _msoulscat_VSRV_FileHandler;

	private static ULSCat _msoulscat_VSRV_Refresh;

	private static ULSCat _msoulscat_VSRV_VisioGraphicsService;

	private static ULSCat _msoulscat_VSRV_VisioWebAccess;

	private static ULSCat _msoulscat_VSRV_RDM;

	private static ULSCat _msoulscat_VSRV_Model;

	private static ULSCat _msoulscat_VSRV_Recalc;

	private static ULSCat _msoulscat_VSRV_Parser;

	private static ULSCat _msoulscat_Wac_Hosting;

	private static ULSCat _msoulscat_Wac_CacheStorage;

	private static ULSCat _msoulscat_Wac_CollabServiceInnerLoop;

	private static ULSCat _msoulscat_Wac_CollabServiceOuterLoop;

	private static ULSCat _msoulscat_Wac_CollabServiceOuterLoopWorker;

	private static ULSCat _msoulscat_Wac_WacOcsProxy;

	private static ULSCat _msoulscat_Wac_WacWordOcs;

	private static ULSCat _msoulscat_Wac_Conversion;

	private static ULSCat _msoulscat_Wac_WacFrontEnd;

	private static ULSCat _msoulscat_Wac_WacSampleService;

	private static ULSCat _msoulscat_Wac_WacSampleWatchdog;

	private static ULSCat _msoulscat_Wac_WacLoadBalancer;

	private static ULSCat _msoulscat_Wac_WacServerSideRender;

	private static ULSCat _msoulscat_Wac_OneNoteMerge;

	private static ULSCat _msoulscat_Wac_OneNoteS2SCommon;

	private static ULSCat _msoulscat_Wac_OneNoteSearch;

	private static ULSCat _msoulscat_Wac_OneNoteWacToCapSectionGroup;

	private static ULSCat _msoulscat_Wac_OneNoteStorage;

	private static ULSCat _msoulscat_Wac_OneNoteWacModernSync;

	private static ULSCat _msoulscat_Wac_WordViewer;

	private static ULSCat _msoulscat_Wac_MsoServer;

	private static ULSCat _msoulscat_Wac_MsoServerException;

	private static ULSCat _msoulscat_Wac_WordOpen;

	private static ULSCat _msoulscat_Wac_WordSave;

	private static ULSCat _msoulscat_Wac_WordInit;

	private static ULSCat _msoulscat_Wac_WordRender;

	private static ULSCat _msoulscat_Wac_WordConversion;

	private static ULSCat _msoulscat_Wac_Proofing;

	private static ULSCat _msoulscat_Wac_PptCMS;

	private static ULSCat _msoulscat_Wac_PptServer;

	private static ULSCat _msoulscat_Wac_PptFE;

	private static ULSCat _msoulscat_Wac_PptWebServices;

	private static ULSCat _msoulscat_Wac_PptInit;

	private static ULSCat _msoulscat_Wac_PptDocument;

	private static ULSCat _msoulscat_Wac_PptLoadSlide;

	private static ULSCat _msoulscat_Wac_PptRender;

	private static ULSCat _msoulscat_Wac_PptFileManager;

	private static ULSCat _msoulscat_Wac_PptEditing;

	private static ULSCat _msoulscat_Wac_PptViewer;

	private static ULSCat _msoulscat_Wac_PptStatic;

	private static ULSCat _msoulscat_Wac_PptAdministration;

	private static ULSCat _msoulscat_Wac_MwacPptViewer;

	private static ULSCat _msoulscat_Wac_MwacWordViewer;

	private static ULSCat _msoulscat_Wac_Throttling;

	private static ULSCat _msoulscat_Wac_WacCellStorage;

	private static ULSCat _msoulscat_Wac_MsoSpSandbox;

	private static ULSCat _msoulscat_Wac_BrowserSqm;

	private static ULSCat _msoulscat_Wac_ServiceTestHostWeb;

	private static ULSCat _msoulscat_Wac_ServiceTestHostWshi;

	private static ULSCat _msoulscat_Wac_WacCsiTraces;

	private static ULSCat _msoulscat_Wac_WacCsiDebugOutput;

	private static ULSCat _msoulscat_Wac_WacCsiLogFileOutput;

	private static ULSCat _msoulscat_Wac_Commenting;

	private static ULSCat _msoulscat_Wac_MwacInfrastructure;

	private static ULSCat _msoulscat_Wac_MsoSpShowPageStats;

	private static ULSCat _msoulscat_Wac_MsoClipService;

	private static ULSCat _msoulscat_Wac_SqmQoSService;

	private static ULSCat _msoulscat_Wac_SqmQoSServiceWatchdog;

	private static ULSCat _msoulscat_Wac_Broadcast;

	private static ULSCat _msoulscat_Wac_BroadcastWebServices;

	private static ULSCat _msoulscat_Wac_BroadcastBackend;

	private static ULSCat _msoulscat_Wac_BroadcastUI;

	private static ULSCat _msoulscat_Wac_BroadcastWLS;

	private static ULSCat _msoulscat_Wac_BroadcastHealthMonitoring;

	private static ULSCat _msoulscat_Wac_Ofc;

	private static ULSCat _msoulscat_Wac_WacPageStats;

	private static ULSCat _msoulscat_Wac_WacSecurityContext;

	private static ULSCat _msoulscat_Wac_WacEditorsTable;

	private static ULSCat _msoulscat_Wac_WordFileLocking;

	private static ULSCat _msoulscat_Wac_WordCoauth;

	private static ULSCat _msoulscat_Wac_WordExit;

	private static ULSCat _msoulscat_Wac_WordCommon;

	private static ULSCat _msoulscat_Wac_WordMerge;

	private static ULSCat _msoulscat_Wac_WordPresence;

	private static ULSCat _msoulscat_Wac_MobileRedirection;

	private static ULSCat _msoulscat_Wac_IgxCommands;

	private static ULSCat _msoulscat_Wac_MmcfPart;

	private static ULSCat _msoulscat_Wac_MmcfLibrary;

	private static ULSCat _msoulscat_Wac_MmcfRelationship;

	private static ULSCat _msoulscat_Wac_OARTCommands;

	private static ULSCat _msoulscat_Wac_OARTText;

	private static ULSCat _msoulscat_Wac_PptCommands;

	private static ULSCat _msoulscat_Wac_PptDocModel;

	private static ULSCat _msoulscat_Wac_PptTelemetry;

	private static ULSCat _msoulscat_WordServices_General;

	private static ULSCat _msoulscat_WordServices_TimerJob;

	private static ULSCat _msoulscat_WordServices_ObjectModel;

	private static ULSCat _msoulscat_WordServices_DocSave;

	private static ULSCat _msoulscat_WordServices_ServiceInit;

	private static ULSCat _msoulscat_WordServices_DatabaseInteraction;

	private static ULSCat _msoulscat_WordServices_BackupRestore;

	private static ULSCat _msoulscat_WordServices_PowerShell;

	private static ULSCat _msoulscat_WordServices_AdminUI;

	private static ULSCat _msoulscat_WordServices_SyncJob;

	private static ULSCat _msoulscat_ES_API;

	private static ULSCat _msoulscat_ES_ECS_ExcelCalculationServer;

	private static ULSCat _msoulscat_ES_ECS_ExternalData;

	private static ULSCat _msoulscat_ES_ECS_Persistence;

	private static ULSCat _msoulscat_ES_ECS_Session;

	private static ULSCat _msoulscat_ES_EWR;

	private static ULSCat _msoulscat_ES_Management;

	private static ULSCat _msoulscat_ES_WFE;

	private static ULSCat _msoulscat_ES_MobileEwa;

	private static ULSCat _msoulscat_ES_ECS_SSPM;

	private static ULSCat _msoulscat_ES_ECS_Revisions;

	private static ULSCat _msoulscat_ES_ChartLayout;

	private static ULSCat _msoulscat_ES_EWAJS;

	private static ULSCat _msoulscat_ES_EWAJS_Grid;

	private static ULSCat _msoulscat_ES_EWAJS_HeaderResize;

	private static ULSCat _msoulscat_ES_EWAJS_Keyboard;

	private static ULSCat _msoulscat_ES_EWAJS_Test;

	private static ULSCat _msoulscat_ES_EWAJS_FloatingObjects;

	private static ULSCat _msoulscat_ES_EWAJS_Chart;

	private static ULSCat _msoulscat_ES_EWAJS_BIExplore;

	private static ULSCat _msoulscat_ES_EWAJS_Nov;

	private static ULSCat _msoulscat_ES_EWAJS_ExcelEverywhere;

	private static ULSCat _msoulscat_ES_EWAJS_Tp;

	private static ULSCat _msoulscat_ES_EWAJS_Comment;

	private static ULSCat _msoulscat_ES_ECS_OCSIntegration;

	private static ULSCat _msoulscat_ES_ECS_Cobalt;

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

	public static ULSCat msoulscat_OSRV_General
	{
		get
		{
			if (_msoulscat_OSRV_General == null)
			{
				_msoulscat_OSRV_General = new ULSCat(204713985u);
			}
			return _msoulscat_OSRV_General;
		}
	}

	public static ULSCat msoulscat_OSRV_SetupUpgrade
	{
		get
		{
			if (_msoulscat_OSRV_SetupUpgrade == null)
			{
				_msoulscat_OSRV_SetupUpgrade = new ULSCat(204713986u);
			}
			return _msoulscat_OSRV_SetupUpgrade;
		}
	}

	public static ULSCat msoulscat_OSRV_SharedServices
	{
		get
		{
			if (_msoulscat_OSRV_SharedServices == null)
			{
				_msoulscat_OSRV_SharedServices = new ULSCat(204713987u);
			}
			return _msoulscat_OSRV_SharedServices;
		}
	}

	public static ULSCat msoulscat_OSRV_Taxonomy
	{
		get
		{
			if (_msoulscat_OSRV_Taxonomy == null)
			{
				_msoulscat_OSRV_Taxonomy = new ULSCat(204713988u);
			}
			return _msoulscat_OSRV_Taxonomy;
		}
	}

	public static ULSCat msoulscat_OSRV_OpenXml
	{
		get
		{
			if (_msoulscat_OSRV_OpenXml == null)
			{
				_msoulscat_OSRV_OpenXml = new ULSCat(204713989u);
			}
			return _msoulscat_OSRV_OpenXml;
		}
	}

	public static ULSCat msoulscat_featurepushdownmanager_cs
	{
		get
		{
			if (_msoulscat_featurepushdownmanager_cs == null)
			{
				_msoulscat_featurepushdownmanager_cs = new ULSCat(204713990u);
			}
			return _msoulscat_featurepushdownmanager_cs;
		}
	}

	public static ULSCat msoulscat_jobhandler_cs
	{
		get
		{
			if (_msoulscat_jobhandler_cs == null)
			{
				_msoulscat_jobhandler_cs = new ULSCat(204713991u);
			}
			return _msoulscat_jobhandler_cs;
		}
	}

	public static ULSCat msoulscat_setuplicensing_cs
	{
		get
		{
			if (_msoulscat_setuplicensing_cs == null)
			{
				_msoulscat_setuplicensing_cs = new ULSCat(204713992u);
			}
			return _msoulscat_setuplicensing_cs;
		}
	}

	public static ULSCat msoulscat_audit_cs
	{
		get
		{
			if (_msoulscat_audit_cs == null)
			{
				_msoulscat_audit_cs = new ULSCat(204713994u);
			}
			return _msoulscat_audit_cs;
		}
	}

	public static ULSCat msoulscat_commandbase_cs
	{
		get
		{
			if (_msoulscat_commandbase_cs == null)
			{
				_msoulscat_commandbase_cs = new ULSCat(204713995u);
			}
			return _msoulscat_commandbase_cs;
		}
	}

	public static ULSCat msoulscat_validators_cs
	{
		get
		{
			if (_msoulscat_validators_cs == null)
			{
				_msoulscat_validators_cs = new ULSCat(204713996u);
			}
			return _msoulscat_validators_cs;
		}
	}

	public static ULSCat msoulscat_ups_cs
	{
		get
		{
			if (_msoulscat_ups_cs == null)
			{
				_msoulscat_ups_cs = new ULSCat(204713998u);
			}
			return _msoulscat_ups_cs;
		}
	}

	public static ULSCat msoulscat_httpencodingutility_cs
	{
		get
		{
			if (_msoulscat_httpencodingutility_cs == null)
			{
				_msoulscat_httpencodingutility_cs = new ULSCat(204713999u);
			}
			return _msoulscat_httpencodingutility_cs;
		}
	}

	public static ULSCat msoulscat_preparetomove_cs
	{
		get
		{
			if (_msoulscat_preparetomove_cs == null)
			{
				_msoulscat_preparetomove_cs = new ULSCat(204714003u);
			}
			return _msoulscat_preparetomove_cs;
		}
	}

	public static ULSCat msoulscat_synccommands_cs
	{
		get
		{
			if (_msoulscat_synccommands_cs == null)
			{
				_msoulscat_synccommands_cs = new ULSCat(204714004u);
			}
			return _msoulscat_synccommands_cs;
		}
	}

	public static ULSCat msoulscat_userprofile_cs
	{
		get
		{
			if (_msoulscat_userprofile_cs == null)
			{
				_msoulscat_userprofile_cs = new ULSCat(204714006u);
			}
			return _msoulscat_userprofile_cs;
		}
	}

	public static ULSCat msoulscat_userprofilemanager_cs
	{
		get
		{
			if (_msoulscat_userprofilemanager_cs == null)
			{
				_msoulscat_userprofilemanager_cs = new ULSCat(204714007u);
			}
			return _msoulscat_userprofilemanager_cs;
		}
	}

	public static ULSCat msoulscat_sessionstateservice
	{
		get
		{
			if (_msoulscat_sessionstateservice == null)
			{
				_msoulscat_sessionstateservice = new ULSCat(204714008u);
			}
			return _msoulscat_sessionstateservice;
		}
	}

	public static ULSCat msoulscat_MOSS_SocialData
	{
		get
		{
			if (_msoulscat_MOSS_SocialData == null)
			{
				_msoulscat_MOSS_SocialData = new ULSCat(204714009u);
			}
			return _msoulscat_MOSS_SocialData;
		}
	}

	public static ULSCat msoulscat_WSS_Database
	{
		get
		{
			if (_msoulscat_WSS_Database == null)
			{
				_msoulscat_WSS_Database = new ULSCat(204714010u);
			}
			return _msoulscat_WSS_Database;
		}
	}

	public static ULSCat msoulscat_WSS_Topology
	{
		get
		{
			if (_msoulscat_WSS_Topology == null)
			{
				_msoulscat_WSS_Topology = new ULSCat(204714011u);
			}
			return _msoulscat_WSS_Topology;
		}
	}

	public static ULSCat msoulscat_stateservice
	{
		get
		{
			if (_msoulscat_stateservice == null)
			{
				_msoulscat_stateservice = new ULSCat(204714012u);
			}
			return _msoulscat_stateservice;
		}
	}

	public static ULSCat msoulscat_spcache_cs
	{
		get
		{
			if (_msoulscat_spcache_cs == null)
			{
				_msoulscat_spcache_cs = new ULSCat(204714013u);
			}
			return _msoulscat_spcache_cs;
		}
	}

	public static ULSCat msoulscat_spcacheconfig_cs
	{
		get
		{
			if (_msoulscat_spcacheconfig_cs == null)
			{
				_msoulscat_spcacheconfig_cs = new ULSCat(204714014u);
			}
			return _msoulscat_spcacheconfig_cs;
		}
	}

	public static ULSCat msoulscat_WS_Workflow
	{
		get
		{
			if (_msoulscat_WS_Workflow == null)
			{
				_msoulscat_WS_Workflow = new ULSCat(204714015u);
			}
			return _msoulscat_WS_Workflow;
		}
	}

	public static ULSCat msoulscat_WSS_DistributedCache
	{
		get
		{
			if (_msoulscat_WSS_DistributedCache == null)
			{
				_msoulscat_WSS_DistributedCache = new ULSCat(204714016u);
			}
			return _msoulscat_WSS_DistributedCache;
		}
	}

	public static ULSCat msoulscat_FederatedDirectoryCore
	{
		get
		{
			if (_msoulscat_FederatedDirectoryCore == null)
			{
				_msoulscat_FederatedDirectoryCore = new ULSCat(204714017u);
			}
			return _msoulscat_FederatedDirectoryCore;
		}
	}

	public static ULSCat msoulscat_FederatedDirectoryAdapter
	{
		get
		{
			if (_msoulscat_FederatedDirectoryAdapter == null)
			{
				_msoulscat_FederatedDirectoryAdapter = new ULSCat(204714018u);
			}
			return _msoulscat_FederatedDirectoryAdapter;
		}
	}

	public static ULSCat msoulscat_MySiteProvisioning
	{
		get
		{
			if (_msoulscat_MySiteProvisioning == null)
			{
				_msoulscat_MySiteProvisioning = new ULSCat(204714019u);
			}
			return _msoulscat_MySiteProvisioning;
		}
	}

	public static ULSCat msoulscat_SiteProvisioning
	{
		get
		{
			if (_msoulscat_SiteProvisioning == null)
			{
				_msoulscat_SiteProvisioning = new ULSCat(204714020u);
			}
			return _msoulscat_SiteProvisioning;
		}
	}

	public static ULSCat msoulscat_userprofilemonitor_cs
	{
		get
		{
			if (_msoulscat_userprofilemonitor_cs == null)
			{
				_msoulscat_userprofilemonitor_cs = new ULSCat(204714021u);
			}
			return _msoulscat_userprofilemonitor_cs;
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

	public static ULSCat msoulscat_ACCSRV_Test
	{
		get
		{
			if (_msoulscat_ACCSRV_Test == null)
			{
				_msoulscat_ACCSRV_Test = new ULSCat(87101441u);
			}
			return _msoulscat_ACCSRV_Test;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Data
	{
		get
		{
			if (_msoulscat_ACCSRV_Data == null)
			{
				_msoulscat_ACCSRV_Data = new ULSCat(87101442u);
			}
			return _msoulscat_ACCSRV_Data;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Publish
	{
		get
		{
			if (_msoulscat_ACCSRV_Publish == null)
			{
				_msoulscat_ACCSRV_Publish = new ULSCat(87101443u);
			}
			return _msoulscat_ACCSRV_Publish;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Macro
	{
		get
		{
			if (_msoulscat_ACCSRV_Macro == null)
			{
				_msoulscat_ACCSRV_Macro = new ULSCat(87101444u);
			}
			return _msoulscat_ACCSRV_Macro;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Query
	{
		get
		{
			if (_msoulscat_ACCSRV_Query == null)
			{
				_msoulscat_ACCSRV_Query = new ULSCat(87101445u);
			}
			return _msoulscat_ACCSRV_Query;
		}
	}

	public static ULSCat msoulscat_ACCSRV_UI
	{
		get
		{
			if (_msoulscat_ACCSRV_UI == null)
			{
				_msoulscat_ACCSRV_UI = new ULSCat(87101446u);
			}
			return _msoulscat_ACCSRV_UI;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Administration
	{
		get
		{
			if (_msoulscat_ACCSRV_Administration == null)
			{
				_msoulscat_ACCSRV_Administration = new ULSCat(87101447u);
			}
			return _msoulscat_ACCSRV_Administration;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Unknown
	{
		get
		{
			if (_msoulscat_ACCSRV_Unknown == null)
			{
				_msoulscat_ACCSRV_Unknown = new ULSCat(87101448u);
			}
			return _msoulscat_ACCSRV_Unknown;
		}
	}

	public static ULSCat msoulscat_ACCSRV_WFE
	{
		get
		{
			if (_msoulscat_ACCSRV_WFE == null)
			{
				_msoulscat_ACCSRV_WFE = new ULSCat(87101449u);
			}
			return _msoulscat_ACCSRV_WFE;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Expression
	{
		get
		{
			if (_msoulscat_ACCSRV_Expression == null)
			{
				_msoulscat_ACCSRV_Expression = new ULSCat(87101450u);
			}
			return _msoulscat_ACCSRV_Expression;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Design
	{
		get
		{
			if (_msoulscat_ACCSRV_Design == null)
			{
				_msoulscat_ACCSRV_Design = new ULSCat(87101451u);
			}
			return _msoulscat_ACCSRV_Design;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Database
	{
		get
		{
			if (_msoulscat_ACCSRV_Database == null)
			{
				_msoulscat_ACCSRV_Database = new ULSCat(87101452u);
			}
			return _msoulscat_ACCSRV_Database;
		}
	}

	public static ULSCat msoulscat_ACCSRV_Host
	{
		get
		{
			if (_msoulscat_ACCSRV_Host == null)
			{
				_msoulscat_ACCSRV_Host = new ULSCat(87101453u);
			}
			return _msoulscat_ACCSRV_Host;
		}
	}

	public static ULSCat msoulscat_ACCSRV_ExternalData
	{
		get
		{
			if (_msoulscat_ACCSRV_ExternalData == null)
			{
				_msoulscat_ACCSRV_ExternalData = new ULSCat(87101454u);
			}
			return _msoulscat_ACCSRV_ExternalData;
		}
	}

	public static ULSCat msoulscat_ACCSRV_DataPipeline
	{
		get
		{
			if (_msoulscat_ACCSRV_DataPipeline == null)
			{
				_msoulscat_ACCSRV_DataPipeline = new ULSCat(87101455u);
			}
			return _msoulscat_ACCSRV_DataPipeline;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Data
	{
		get
		{
			if (_msoulscat_ACCSRV14_Data == null)
			{
				_msoulscat_ACCSRV14_Data = new ULSCat(80412674u);
			}
			return _msoulscat_ACCSRV14_Data;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Publish
	{
		get
		{
			if (_msoulscat_ACCSRV14_Publish == null)
			{
				_msoulscat_ACCSRV14_Publish = new ULSCat(80412675u);
			}
			return _msoulscat_ACCSRV14_Publish;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Macro
	{
		get
		{
			if (_msoulscat_ACCSRV14_Macro == null)
			{
				_msoulscat_ACCSRV14_Macro = new ULSCat(80412676u);
			}
			return _msoulscat_ACCSRV14_Macro;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Query
	{
		get
		{
			if (_msoulscat_ACCSRV14_Query == null)
			{
				_msoulscat_ACCSRV14_Query = new ULSCat(80412677u);
			}
			return _msoulscat_ACCSRV14_Query;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_UI
	{
		get
		{
			if (_msoulscat_ACCSRV14_UI == null)
			{
				_msoulscat_ACCSRV14_UI = new ULSCat(80412678u);
			}
			return _msoulscat_ACCSRV14_UI;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Administration
	{
		get
		{
			if (_msoulscat_ACCSRV14_Administration == null)
			{
				_msoulscat_ACCSRV14_Administration = new ULSCat(80412679u);
			}
			return _msoulscat_ACCSRV14_Administration;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Unknown
	{
		get
		{
			if (_msoulscat_ACCSRV14_Unknown == null)
			{
				_msoulscat_ACCSRV14_Unknown = new ULSCat(80412680u);
			}
			return _msoulscat_ACCSRV14_Unknown;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_WFE
	{
		get
		{
			if (_msoulscat_ACCSRV14_WFE == null)
			{
				_msoulscat_ACCSRV14_WFE = new ULSCat(80412681u);
			}
			return _msoulscat_ACCSRV14_WFE;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Expression
	{
		get
		{
			if (_msoulscat_ACCSRV14_Expression == null)
			{
				_msoulscat_ACCSRV14_Expression = new ULSCat(80412682u);
			}
			return _msoulscat_ACCSRV14_Expression;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Design
	{
		get
		{
			if (_msoulscat_ACCSRV14_Design == null)
			{
				_msoulscat_ACCSRV14_Design = new ULSCat(80412683u);
			}
			return _msoulscat_ACCSRV14_Design;
		}
	}

	public static ULSCat msoulscat_ACCSRV14_Database
	{
		get
		{
			if (_msoulscat_ACCSRV14_Database == null)
			{
				_msoulscat_ACCSRV14_Database = new ULSCat(80412684u);
			}
			return _msoulscat_ACCSRV14_Database;
		}
	}

	public static ULSCat msoulscat_CMS_Caching
	{
		get
		{
			if (_msoulscat_CMS_Caching == null)
			{
				_msoulscat_CMS_Caching = new ULSCat(1150977u);
			}
			return _msoulscat_CMS_Caching;
		}
	}

	public static ULSCat msoulscat_CMS_ContentPropagation
	{
		get
		{
			if (_msoulscat_CMS_ContentPropagation == null)
			{
				_msoulscat_CMS_ContentPropagation = new ULSCat(1150978u);
			}
			return _msoulscat_CMS_ContentPropagation;
		}
	}

	public static ULSCat msoulscat_CMS_Migration
	{
		get
		{
			if (_msoulscat_CMS_Migration == null)
			{
				_msoulscat_CMS_Migration = new ULSCat(1150979u);
			}
			return _msoulscat_CMS_Migration;
		}
	}

	public static ULSCat msoulscat_CMS_Provisioning
	{
		get
		{
			if (_msoulscat_CMS_Provisioning == null)
			{
				_msoulscat_CMS_Provisioning = new ULSCat(1150980u);
			}
			return _msoulscat_CMS_Provisioning;
		}
	}

	public static ULSCat msoulscat_CMS_Publishing
	{
		get
		{
			if (_msoulscat_CMS_Publishing == null)
			{
				_msoulscat_CMS_Publishing = new ULSCat(1150981u);
			}
			return _msoulscat_CMS_Publishing;
		}
	}

	public static ULSCat msoulscat_CMS_SiteManagement
	{
		get
		{
			if (_msoulscat_CMS_SiteManagement == null)
			{
				_msoulscat_CMS_SiteManagement = new ULSCat(1150982u);
			}
			return _msoulscat_CMS_SiteManagement;
		}
	}

	public static ULSCat msoulscat_CMS_AssetLibrary
	{
		get
		{
			if (_msoulscat_CMS_AssetLibrary == null)
			{
				_msoulscat_CMS_AssetLibrary = new ULSCat(1150983u);
			}
			return _msoulscat_CMS_AssetLibrary;
		}
	}

	public static ULSCat msoulscat_CMIS_Connectors
	{
		get
		{
			if (_msoulscat_CMIS_Connectors == null)
			{
				_msoulscat_CMIS_Connectors = new ULSCat(1150984u);
			}
			return _msoulscat_CMIS_Connectors;
		}
	}

	public static ULSCat msoulscat_cs_general
	{
		get
		{
			if (_msoulscat_cs_general == null)
			{
				_msoulscat_cs_general = new ULSCat(143826945u);
			}
			return _msoulscat_cs_general;
		}
	}

	public static ULSCat msoulscat_cs_doc_conv
	{
		get
		{
			if (_msoulscat_cs_doc_conv == null)
			{
				_msoulscat_cs_doc_conv = new ULSCat(143826946u);
			}
			return _msoulscat_cs_doc_conv;
		}
	}

	public static ULSCat msoulscat_DLC_DM
	{
		get
		{
			if (_msoulscat_DLC_DM == null)
			{
				_msoulscat_DLC_DM = new ULSCat(259575809u);
			}
			return _msoulscat_DLC_DM;
		}
	}

	public static ULSCat msoulscat_DLC_OfficialFile
	{
		get
		{
			if (_msoulscat_DLC_OfficialFile == null)
			{
				_msoulscat_DLC_OfficialFile = new ULSCat(259575810u);
			}
			return _msoulscat_DLC_OfficialFile;
		}
	}

	public static ULSCat msoulscat_DLC_Policy
	{
		get
		{
			if (_msoulscat_DLC_Policy == null)
			{
				_msoulscat_DLC_Policy = new ULSCat(259575811u);
			}
			return _msoulscat_DLC_Policy;
		}
	}

	public static ULSCat msoulscat_DLC_Workflow
	{
		get
		{
			if (_msoulscat_DLC_Workflow == null)
			{
				_msoulscat_DLC_Workflow = new ULSCat(259575812u);
			}
			return _msoulscat_DLC_Workflow;
		}
	}

	public static ULSCat msoulscat_DLC_Reporting
	{
		get
		{
			if (_msoulscat_DLC_Reporting == null)
			{
				_msoulscat_DLC_Reporting = new ULSCat(259575813u);
			}
			return _msoulscat_DLC_Reporting;
		}
	}

	public static ULSCat msoulscat_DLC_DocumentSets
	{
		get
		{
			if (_msoulscat_DLC_DocumentSets == null)
			{
				_msoulscat_DLC_DocumentSets = new ULSCat(259575814u);
			}
			return _msoulscat_DLC_DocumentSets;
		}
	}

	public static ULSCat msoulscat_DLC_Routing
	{
		get
		{
			if (_msoulscat_DLC_Routing == null)
			{
				_msoulscat_DLC_Routing = new ULSCat(259575815u);
			}
			return _msoulscat_DLC_Routing;
		}
	}

	public static ULSCat msoulscat_DLC_DocumentTransforms
	{
		get
		{
			if (_msoulscat_DLC_DocumentTransforms == null)
			{
				_msoulscat_DLC_DocumentTransforms = new ULSCat(259575816u);
			}
			return _msoulscat_DLC_DocumentTransforms;
		}
	}

	public static ULSCat msoulscat_DLC_Holds
	{
		get
		{
			if (_msoulscat_DLC_Holds == null)
			{
				_msoulscat_DLC_Holds = new ULSCat(259575817u);
			}
			return _msoulscat_DLC_Holds;
		}
	}

	public static ULSCat msoulscat_DLC_Discovery
	{
		get
		{
			if (_msoulscat_DLC_Discovery == null)
			{
				_msoulscat_DLC_Discovery = new ULSCat(259575818u);
			}
			return _msoulscat_DLC_Discovery;
		}
	}

	public static ULSCat msoulscat_DLC_IrmProtector
	{
		get
		{
			if (_msoulscat_DLC_IrmProtector == null)
			{
				_msoulscat_DLC_IrmProtector = new ULSCat(259575819u);
			}
			return _msoulscat_DLC_IrmProtector;
		}
	}

	public static ULSCat msoulscat_DLC_UsageOptics
	{
		get
		{
			if (_msoulscat_DLC_UsageOptics == null)
			{
				_msoulscat_DLC_UsageOptics = new ULSCat(259575820u);
			}
			return _msoulscat_DLC_UsageOptics;
		}
	}

	public static ULSCat msoulscat_DLC_PerfOptics
	{
		get
		{
			if (_msoulscat_DLC_PerfOptics == null)
			{
				_msoulscat_DLC_PerfOptics = new ULSCat(259575821u);
			}
			return _msoulscat_DLC_PerfOptics;
		}
	}

	public static ULSCat msoulscat_DLC_ErrorOptics
	{
		get
		{
			if (_msoulscat_DLC_ErrorOptics == null)
			{
				_msoulscat_DLC_ErrorOptics = new ULSCat(259575822u);
			}
			return _msoulscat_DLC_ErrorOptics;
		}
	}

	public static ULSCat msoulscat_DLC_UnifiedPolicySync
	{
		get
		{
			if (_msoulscat_DLC_UnifiedPolicySync == null)
			{
				_msoulscat_DLC_UnifiedPolicySync = new ULSCat(259575823u);
			}
			return _msoulscat_DLC_UnifiedPolicySync;
		}
	}

	public static ULSCat msoulscat_DLC_UnifiedDlpPolicyApplication
	{
		get
		{
			if (_msoulscat_DLC_UnifiedDlpPolicyApplication == null)
			{
				_msoulscat_DLC_UnifiedDlpPolicyApplication = new ULSCat(259575824u);
			}
			return _msoulscat_DLC_UnifiedDlpPolicyApplication;
		}
	}

	public static ULSCat msoulscat_DLC_TaskGenerator
	{
		get
		{
			if (_msoulscat_DLC_TaskGenerator == null)
			{
				_msoulscat_DLC_TaskGenerator = new ULSCat(259575825u);
			}
			return _msoulscat_DLC_TaskGenerator;
		}
	}

	public static ULSCat msoulscat_docconv_launcher
	{
		get
		{
			if (_msoulscat_docconv_launcher == null)
			{
				_msoulscat_docconv_launcher = new ULSCat(117116930u);
			}
			return _msoulscat_docconv_launcher;
		}
	}

	public static ULSCat msoulscat_docconv_loadbalancer
	{
		get
		{
			if (_msoulscat_docconv_loadbalancer == null)
			{
				_msoulscat_docconv_loadbalancer = new ULSCat(117116931u);
			}
			return _msoulscat_docconv_loadbalancer;
		}
	}

	public static ULSCat msoulscat_docconv_spservices
	{
		get
		{
			if (_msoulscat_docconv_spservices == null)
			{
				_msoulscat_docconv_spservices = new ULSCat(117116932u);
			}
			return _msoulscat_docconv_spservices;
		}
	}

	public static ULSCat msoulscat_EAWF_EGPagecode
	{
		get
		{
			if (_msoulscat_EAWF_EGPagecode == null)
			{
				_msoulscat_EAWF_EGPagecode = new ULSCat(235823106u);
			}
			return _msoulscat_EAWF_EGPagecode;
		}
	}

	public static ULSCat msoulscat_EAWF_Lib
	{
		get
		{
			if (_msoulscat_EAWF_Lib == null)
			{
				_msoulscat_EAWF_Lib = new ULSCat(235823107u);
			}
			return _msoulscat_EAWF_Lib;
		}
	}

	public static ULSCat msoulscat_EAWF_Schedules
	{
		get
		{
			if (_msoulscat_EAWF_Schedules == null)
			{
				_msoulscat_EAWF_Schedules = new ULSCat(235823109u);
			}
			return _msoulscat_EAWF_Schedules;
		}
	}

	public static ULSCat msoulscat_EAWF_SOAP
	{
		get
		{
			if (_msoulscat_EAWF_SOAP == null)
			{
				_msoulscat_EAWF_SOAP = new ULSCat(235823110u);
			}
			return _msoulscat_EAWF_SOAP;
		}
	}

	public static ULSCat msoulscat_EDU_DataAccessLayer
	{
		get
		{
			if (_msoulscat_EDU_DataAccessLayer == null)
			{
				_msoulscat_EDU_DataAccessLayer = new ULSCat(194285569u);
			}
			return _msoulscat_EDU_DataAccessLayer;
		}
	}

	public static ULSCat msoulscat_EDU_DataAggregator
	{
		get
		{
			if (_msoulscat_EDU_DataAggregator == null)
			{
				_msoulscat_EDU_DataAggregator = new ULSCat(194285570u);
			}
			return _msoulscat_EDU_DataAggregator;
		}
	}

	public static ULSCat msoulscat_EDU_LyncIntegration
	{
		get
		{
			if (_msoulscat_EDU_LyncIntegration == null)
			{
				_msoulscat_EDU_LyncIntegration = new ULSCat(194285572u);
			}
			return _msoulscat_EDU_LyncIntegration;
		}
	}

	public static ULSCat msoulscat_EDU_ExchangeIntegration
	{
		get
		{
			if (_msoulscat_EDU_ExchangeIntegration == null)
			{
				_msoulscat_EDU_ExchangeIntegration = new ULSCat(194285573u);
			}
			return _msoulscat_EDU_ExchangeIntegration;
		}
	}

	public static ULSCat msoulscat_EDU_Notifications
	{
		get
		{
			if (_msoulscat_EDU_Notifications == null)
			{
				_msoulscat_EDU_Notifications = new ULSCat(194285574u);
			}
			return _msoulscat_EDU_Notifications;
		}
	}

	public static ULSCat msoulscat_EDU_Provisioning
	{
		get
		{
			if (_msoulscat_EDU_Provisioning == null)
			{
				_msoulscat_EDU_Provisioning = new ULSCat(194285575u);
			}
			return _msoulscat_EDU_Provisioning;
		}
	}

	public static ULSCat msoulscat_EDU_OperationalDataStore
	{
		get
		{
			if (_msoulscat_EDU_OperationalDataStore == null)
			{
				_msoulscat_EDU_OperationalDataStore = new ULSCat(194285576u);
			}
			return _msoulscat_EDU_OperationalDataStore;
		}
	}

	public static ULSCat msoulscat_EDU_DigitalBookstore
	{
		get
		{
			if (_msoulscat_EDU_DigitalBookstore == null)
			{
				_msoulscat_EDU_DigitalBookstore = new ULSCat(194285577u);
			}
			return _msoulscat_EDU_DigitalBookstore;
		}
	}

	public static ULSCat msoulscat_EDU_Quiz
	{
		get
		{
			if (_msoulscat_EDU_Quiz == null)
			{
				_msoulscat_EDU_Quiz = new ULSCat(194285578u);
			}
			return _msoulscat_EDU_Quiz;
		}
	}

	public static ULSCat msoulscat_EDU_Administration
	{
		get
		{
			if (_msoulscat_EDU_Administration == null)
			{
				_msoulscat_EDU_Administration = new ULSCat(194285579u);
			}
			return _msoulscat_EDU_Administration;
		}
	}

	public static ULSCat msoulscat_EDU_PresentationLayer
	{
		get
		{
			if (_msoulscat_EDU_PresentationLayer == null)
			{
				_msoulscat_EDU_PresentationLayer = new ULSCat(194285580u);
			}
			return _msoulscat_EDU_PresentationLayer;
		}
	}

	public static ULSCat msoulscat_EDU_ChangePuller
	{
		get
		{
			if (_msoulscat_EDU_ChangePuller == null)
			{
				_msoulscat_EDU_ChangePuller = new ULSCat(194285581u);
			}
			return _msoulscat_EDU_ChangePuller;
		}
	}

	public static ULSCat msoulscat_formservices_administration
	{
		get
		{
			if (_msoulscat_formservices_administration == null)
			{
				_msoulscat_formservices_administration = new ULSCat(171216897u);
			}
			return _msoulscat_formservices_administration;
		}
	}

	public static ULSCat msoulscat_formservices_deployment
	{
		get
		{
			if (_msoulscat_formservices_deployment == null)
			{
				_msoulscat_formservices_deployment = new ULSCat(171216898u);
			}
			return _msoulscat_formservices_deployment;
		}
	}

	public static ULSCat msoulscat_formservices_runtime
	{
		get
		{
			if (_msoulscat_formservices_runtime == null)
			{
				_msoulscat_formservices_runtime = new ULSCat(171216899u);
			}
			return _msoulscat_formservices_runtime;
		}
	}

	public static ULSCat msoulscat_formservices_runtime_businesslogic
	{
		get
		{
			if (_msoulscat_formservices_runtime_businesslogic == null)
			{
				_msoulscat_formservices_runtime_businesslogic = new ULSCat(171216900u);
			}
			return _msoulscat_formservices_runtime_businesslogic;
		}
	}

	public static ULSCat msoulscat_formservices_runtime_dataconnections
	{
		get
		{
			if (_msoulscat_formservices_runtime_dataconnections == null)
			{
				_msoulscat_formservices_runtime_dataconnections = new ULSCat(171216901u);
			}
			return _msoulscat_formservices_runtime_dataconnections;
		}
	}

	public static ULSCat msoulscat_formservices_runtime_stateservice
	{
		get
		{
			if (_msoulscat_formservices_runtime_stateservice == null)
			{
				_msoulscat_formservices_runtime_stateservice = new ULSCat(171216902u);
			}
			return _msoulscat_formservices_runtime_stateservice;
		}
	}

	public static ULSCat msoulscat_formservices_maintenance
	{
		get
		{
			if (_msoulscat_formservices_maintenance == null)
			{
				_msoulscat_formservices_maintenance = new ULSCat(171216911u);
			}
			return _msoulscat_formservices_maintenance;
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

	public static ULSCat msoulscat_PPS_MonitoringAndAnalytics
	{
		get
		{
			if (_msoulscat_PPS_MonitoringAndAnalytics == null)
			{
				_msoulscat_PPS_MonitoringAndAnalytics = new ULSCat(175951873u);
			}
			return _msoulscat_PPS_MonitoringAndAnalytics;
		}
	}

	public static ULSCat msoulscat_TranslationServices_General
	{
		get
		{
			if (_msoulscat_TranslationServices_General == null)
			{
				_msoulscat_TranslationServices_General = new ULSCat(210407425u);
			}
			return _msoulscat_TranslationServices_General;
		}
	}

	public static ULSCat msoulscat_TranslationServices_TimerJob
	{
		get
		{
			if (_msoulscat_TranslationServices_TimerJob == null)
			{
				_msoulscat_TranslationServices_TimerJob = new ULSCat(210407426u);
			}
			return _msoulscat_TranslationServices_TimerJob;
		}
	}

	public static ULSCat msoulscat_TranslationServices_ObjectModel
	{
		get
		{
			if (_msoulscat_TranslationServices_ObjectModel == null)
			{
				_msoulscat_TranslationServices_ObjectModel = new ULSCat(210407427u);
			}
			return _msoulscat_TranslationServices_ObjectModel;
		}
	}

	public static ULSCat msoulscat_TranslationServices_DocSave
	{
		get
		{
			if (_msoulscat_TranslationServices_DocSave == null)
			{
				_msoulscat_TranslationServices_DocSave = new ULSCat(210407428u);
			}
			return _msoulscat_TranslationServices_DocSave;
		}
	}

	public static ULSCat msoulscat_TranslationServices_ServiceInit
	{
		get
		{
			if (_msoulscat_TranslationServices_ServiceInit == null)
			{
				_msoulscat_TranslationServices_ServiceInit = new ULSCat(210407429u);
			}
			return _msoulscat_TranslationServices_ServiceInit;
		}
	}

	public static ULSCat msoulscat_TranslationServices_DatabaseInteraction
	{
		get
		{
			if (_msoulscat_TranslationServices_DatabaseInteraction == null)
			{
				_msoulscat_TranslationServices_DatabaseInteraction = new ULSCat(210407430u);
			}
			return _msoulscat_TranslationServices_DatabaseInteraction;
		}
	}

	public static ULSCat msoulscat_TranslationServices_BackupRestore
	{
		get
		{
			if (_msoulscat_TranslationServices_BackupRestore == null)
			{
				_msoulscat_TranslationServices_BackupRestore = new ULSCat(210407431u);
			}
			return _msoulscat_TranslationServices_BackupRestore;
		}
	}

	public static ULSCat msoulscat_TranslationServices_PowerShell
	{
		get
		{
			if (_msoulscat_TranslationServices_PowerShell == null)
			{
				_msoulscat_TranslationServices_PowerShell = new ULSCat(210407432u);
			}
			return _msoulscat_TranslationServices_PowerShell;
		}
	}

	public static ULSCat msoulscat_TranslationServices_AdminUI
	{
		get
		{
			if (_msoulscat_TranslationServices_AdminUI == null)
			{
				_msoulscat_TranslationServices_AdminUI = new ULSCat(210407433u);
			}
			return _msoulscat_TranslationServices_AdminUI;
		}
	}

	public static ULSCat msoulscat_TranslationServices_DocumentParsing
	{
		get
		{
			if (_msoulscat_TranslationServices_DocumentParsing == null)
			{
				_msoulscat_TranslationServices_DocumentParsing = new ULSCat(210407434u);
			}
			return _msoulscat_TranslationServices_DocumentParsing;
		}
	}

	public static ULSCat msoulscat_TranslationServices_MachineTranslation
	{
		get
		{
			if (_msoulscat_TranslationServices_MachineTranslation == null)
			{
				_msoulscat_TranslationServices_MachineTranslation = new ULSCat(210407435u);
			}
			return _msoulscat_TranslationServices_MachineTranslation;
		}
	}

	public static ULSCat msoulscat_TranslationServices_SyncJob
	{
		get
		{
			if (_msoulscat_TranslationServices_SyncJob == null)
			{
				_msoulscat_TranslationServices_SyncJob = new ULSCat(210407436u);
			}
			return _msoulscat_TranslationServices_SyncJob;
		}
	}

	public static ULSCat msoulscat_SMS_Translation
	{
		get
		{
			if (_msoulscat_SMS_Translation == null)
			{
				_msoulscat_SMS_Translation = new ULSCat(210407437u);
			}
			return _msoulscat_SMS_Translation;
		}
	}

	public static ULSCat msoulscat_SPS_Administration
	{
		get
		{
			if (_msoulscat_SPS_Administration == null)
			{
				_msoulscat_SPS_Administration = new ULSCat(146001921u);
			}
			return _msoulscat_SPS_Administration;
		}
	}

	public static ULSCat msoulscat_SPS_AdministrationV2
	{
		get
		{
			if (_msoulscat_SPS_AdministrationV2 == null)
			{
				_msoulscat_SPS_AdministrationV2 = new ULSCat(146001922u);
			}
			return _msoulscat_SPS_AdministrationV2;
		}
	}

	public static ULSCat msoulscat_SPS_BackwardCompatOM
	{
		get
		{
			if (_msoulscat_SPS_BackwardCompatOM == null)
			{
				_msoulscat_SPS_BackwardCompatOM = new ULSCat(146001923u);
			}
			return _msoulscat_SPS_BackwardCompatOM;
		}
	}

	public static ULSCat msoulscat_SPS_BusinessData
	{
		get
		{
			if (_msoulscat_SPS_BusinessData == null)
			{
				_msoulscat_SPS_BusinessData = new ULSCat(146001924u);
			}
			return _msoulscat_SPS_BusinessData;
		}
	}

	public static ULSCat msoulscat_SPS_Runtime
	{
		get
		{
			if (_msoulscat_SPS_Runtime == null)
			{
				_msoulscat_SPS_Runtime = new ULSCat(146001925u);
			}
			return _msoulscat_SPS_Runtime;
		}
	}

	public static ULSCat msoulscat_SPS_SiteDirectory
	{
		get
		{
			if (_msoulscat_SPS_SiteDirectory == null)
			{
				_msoulscat_SPS_SiteDirectory = new ULSCat(146001927u);
			}
			return _msoulscat_SPS_SiteDirectory;
		}
	}

	public static ULSCat msoulscat_SPS_UserProfiles
	{
		get
		{
			if (_msoulscat_SPS_UserProfiles == null)
			{
				_msoulscat_SPS_UserProfiles = new ULSCat(146001928u);
			}
			return _msoulscat_SPS_UserProfiles;
		}
	}

	public static ULSCat msoulscat_SPS_WebParts
	{
		get
		{
			if (_msoulscat_SPS_WebParts == null)
			{
				_msoulscat_SPS_WebParts = new ULSCat(146001929u);
			}
			return _msoulscat_SPS_WebParts;
		}
	}

	public static ULSCat msoulscat_abstractentityinstance_cs
	{
		get
		{
			if (_msoulscat_abstractentityinstance_cs == null)
			{
				_msoulscat_abstractentityinstance_cs = new ULSCat(146001931u);
			}
			return _msoulscat_abstractentityinstance_cs;
		}
	}

	public static ULSCat msoulscat_applicationregistry_cs
	{
		get
		{
			if (_msoulscat_applicationregistry_cs == null)
			{
				_msoulscat_applicationregistry_cs = new ULSCat(146001933u);
			}
			return _msoulscat_applicationregistry_cs;
		}
	}

	public static ULSCat msoulscat_linkscheckerjobcommandline_cs
	{
		get
		{
			if (_msoulscat_linkscheckerjobcommandline_cs == null)
			{
				_msoulscat_linkscheckerjobcommandline_cs = new ULSCat(146001934u);
			}
			return _msoulscat_linkscheckerjobcommandline_cs;
		}
	}

	public static ULSCat msoulscat_safeeventlog_cs
	{
		get
		{
			if (_msoulscat_safeeventlog_cs == null)
			{
				_msoulscat_safeeventlog_cs = new ULSCat(146001941u);
			}
			return _msoulscat_safeeventlog_cs;
		}
	}

	public static ULSCat msoulscat_longrunningoperation
	{
		get
		{
			if (_msoulscat_longrunningoperation == null)
			{
				_msoulscat_longrunningoperation = new ULSCat(146001942u);
			}
			return _msoulscat_longrunningoperation;
		}
	}

	public static ULSCat msoulscat_personalsites_aspx_cs
	{
		get
		{
			if (_msoulscat_personalsites_aspx_cs == null)
			{
				_msoulscat_personalsites_aspx_cs = new ULSCat(146001948u);
			}
			return _msoulscat_personalsites_aspx_cs;
		}
	}

	public static ULSCat msoulscat_businessdatafield_cs
	{
		get
		{
			if (_msoulscat_businessdatafield_cs == null)
			{
				_msoulscat_businessdatafield_cs = new ULSCat(146001949u);
			}
			return _msoulscat_businessdatafield_cs;
		}
	}

	public static ULSCat msoulscat_businessdatafieldcontrol_cs
	{
		get
		{
			if (_msoulscat_businessdatafieldcontrol_cs == null)
			{
				_msoulscat_businessdatafieldcontrol_cs = new ULSCat(146001950u);
			}
			return _msoulscat_businessdatafieldcontrol_cs;
		}
	}

	public static ULSCat msoulscat_businessdatasynchronizerjob_cs
	{
		get
		{
			if (_msoulscat_businessdatasynchronizerjob_cs == null)
			{
				_msoulscat_businessdatasynchronizerjob_cs = new ULSCat(146001951u);
			}
			return _msoulscat_businessdatasynchronizerjob_cs;
		}
	}

	public static ULSCat msoulscat_categorydetail_cs
	{
		get
		{
			if (_msoulscat_categorydetail_cs == null)
			{
				_msoulscat_categorydetail_cs = new ULSCat(146001953u);
			}
			return _msoulscat_categorydetail_cs;
		}
	}

	public static ULSCat msoulscat_excelprofilepage_cs
	{
		get
		{
			if (_msoulscat_excelprofilepage_cs == null)
			{
				_msoulscat_excelprofilepage_cs = new ULSCat(146001954u);
			}
			return _msoulscat_excelprofilepage_cs;
		}
	}

	public static ULSCat msoulscat_scorecardfiltertoolpart_cs
	{
		get
		{
			if (_msoulscat_scorecardfiltertoolpart_cs == null)
			{
				_msoulscat_scorecardfiltertoolpart_cs = new ULSCat(146001956u);
			}
			return _msoulscat_scorecardfiltertoolpart_cs;
		}
	}

	public static ULSCat msoulscat_usercontextfiltertoolpart_cs
	{
		get
		{
			if (_msoulscat_usercontextfiltertoolpart_cs == null)
			{
				_msoulscat_usercontextfiltertoolpart_cs = new ULSCat(146001957u);
			}
			return _msoulscat_usercontextfiltertoolpart_cs;
		}
	}

	public static ULSCat msoulscat_groupdetailwebpart_cs
	{
		get
		{
			if (_msoulscat_groupdetailwebpart_cs == null)
			{
				_msoulscat_groupdetailwebpart_cs = new ULSCat(146001958u);
			}
			return _msoulscat_groupdetailwebpart_cs;
		}
	}

	public static ULSCat msoulscat_memberswebpart_cs
	{
		get
		{
			if (_msoulscat_memberswebpart_cs == null)
			{
				_msoulscat_memberswebpart_cs = new ULSCat(146001959u);
			}
			return _msoulscat_memberswebpart_cs;
		}
	}

	public static ULSCat msoulscat_relatedgroupswebpart_cs
	{
		get
		{
			if (_msoulscat_relatedgroupswebpart_cs == null)
			{
				_msoulscat_relatedgroupswebpart_cs = new ULSCat(146001960u);
			}
			return _msoulscat_relatedgroupswebpart_cs;
		}
	}

	public static ULSCat msoulscat_cacheablewebpart_cs
	{
		get
		{
			if (_msoulscat_cacheablewebpart_cs == null)
			{
				_msoulscat_cacheablewebpart_cs = new ULSCat(146001961u);
			}
			return _msoulscat_cacheablewebpart_cs;
		}
	}

	public static ULSCat msoulscat_sitedirectoryutil_cs
	{
		get
		{
			if (_msoulscat_sitedirectoryutil_cs == null)
			{
				_msoulscat_sitedirectoryutil_cs = new ULSCat(146001962u);
			}
			return _msoulscat_sitedirectoryutil_cs;
		}
	}

	public static ULSCat msoulscat_mypersonalspace_cs
	{
		get
		{
			if (_msoulscat_mypersonalspace_cs == null)
			{
				_msoulscat_mypersonalspace_cs = new ULSCat(146001963u);
			}
			return _msoulscat_mypersonalspace_cs;
		}
	}

	public static ULSCat msoulscat_portalapi_cs
	{
		get
		{
			if (_msoulscat_portalapi_cs == null)
			{
				_msoulscat_portalapi_cs = new ULSCat(146001965u);
			}
			return _msoulscat_portalapi_cs;
		}
	}

	public static ULSCat msoulscat_quicklinks_cs
	{
		get
		{
			if (_msoulscat_quicklinks_cs == null)
			{
				_msoulscat_quicklinks_cs = new ULSCat(146001966u);
			}
			return _msoulscat_quicklinks_cs;
		}
	}

	public static ULSCat msoulscat_webpart_cs
	{
		get
		{
			if (_msoulscat_webpart_cs == null)
			{
				_msoulscat_webpart_cs = new ULSCat(146001967u);
			}
			return _msoulscat_webpart_cs;
		}
	}

	public static ULSCat msoulscat_searchboxex_cs
	{
		get
		{
			if (_msoulscat_searchboxex_cs == null)
			{
				_msoulscat_searchboxex_cs = new ULSCat(146001968u);
			}
			return _msoulscat_searchboxex_cs;
		}
	}

	public static ULSCat msoulscat_categorywebparttoolbar_cs
	{
		get
		{
			if (_msoulscat_categorywebparttoolbar_cs == null)
			{
				_msoulscat_categorywebparttoolbar_cs = new ULSCat(146001969u);
			}
			return _msoulscat_categorywebparttoolbar_cs;
		}
	}

	public static ULSCat msoulscat_personalpages_cs
	{
		get
		{
			if (_msoulscat_personalpages_cs == null)
			{
				_msoulscat_personalpages_cs = new ULSCat(146001970u);
			}
			return _msoulscat_personalpages_cs;
		}
	}

	public static ULSCat msoulscat_webpartpage_cs
	{
		get
		{
			if (_msoulscat_webpartpage_cs == null)
			{
				_msoulscat_webpartpage_cs = new ULSCat(146001972u);
			}
			return _msoulscat_webpartpage_cs;
		}
	}

	public static ULSCat msoulscat_tasksandtools_cs
	{
		get
		{
			if (_msoulscat_tasksandtools_cs == null)
			{
				_msoulscat_tasksandtools_cs = new ULSCat(146001973u);
			}
			return _msoulscat_tasksandtools_cs;
		}
	}

	public static ULSCat msoulscat_profileimagepicker_cs
	{
		get
		{
			if (_msoulscat_profileimagepicker_cs == null)
			{
				_msoulscat_profileimagepicker_cs = new ULSCat(146001974u);
			}
			return _msoulscat_profileimagepicker_cs;
		}
	}

	public static ULSCat msoulscat_profilepropertyloader_cs
	{
		get
		{
			if (_msoulscat_profilepropertyloader_cs == null)
			{
				_msoulscat_profilepropertyloader_cs = new ULSCat(146001975u);
			}
			return _msoulscat_profilepropertyloader_cs;
		}
	}

	public static ULSCat msoulscat_siteupgradeutils_cs
	{
		get
		{
			if (_msoulscat_siteupgradeutils_cs == null)
			{
				_msoulscat_siteupgradeutils_cs = new ULSCat(146001976u);
			}
			return _msoulscat_siteupgradeutils_cs;
		}
	}

	public static ULSCat msoulscat_itempicker_cs
	{
		get
		{
			if (_msoulscat_itempicker_cs == null)
			{
				_msoulscat_itempicker_cs = new ULSCat(146001977u);
			}
			return _msoulscat_itempicker_cs;
		}
	}

	public static ULSCat msoulscat_soapserverexception_cs
	{
		get
		{
			if (_msoulscat_soapserverexception_cs == null)
			{
				_msoulscat_soapserverexception_cs = new ULSCat(146001978u);
			}
			return _msoulscat_soapserverexception_cs;
		}
	}

	public static ULSCat msoulscat_spscrawl_asmx_cs
	{
		get
		{
			if (_msoulscat_spscrawl_asmx_cs == null)
			{
				_msoulscat_spscrawl_asmx_cs = new ULSCat(146001979u);
			}
			return _msoulscat_spscrawl_asmx_cs;
		}
	}

	public static ULSCat msoulscat_toolbar_cs_pp
	{
		get
		{
			if (_msoulscat_toolbar_cs_pp == null)
			{
				_msoulscat_toolbar_cs_pp = new ULSCat(146001980u);
			}
			return _msoulscat_toolbar_cs_pp;
		}
	}

	public static ULSCat msoulscat_SPS_People
	{
		get
		{
			if (_msoulscat_SPS_People == null)
			{
				_msoulscat_SPS_People = new ULSCat(146001981u);
			}
			return _msoulscat_SPS_People;
		}
	}

	public static ULSCat msoulscat_SPS_ClaimsAuthentication
	{
		get
		{
			if (_msoulscat_SPS_ClaimsAuthentication == null)
			{
				_msoulscat_SPS_ClaimsAuthentication = new ULSCat(146001983u);
			}
			return _msoulscat_SPS_ClaimsAuthentication;
		}
	}

	public static ULSCat msoulscat_SPS_ExchangeNotification
	{
		get
		{
			if (_msoulscat_SPS_ExchangeNotification == null)
			{
				_msoulscat_SPS_ExchangeNotification = new ULSCat(146001984u);
			}
			return _msoulscat_SPS_ExchangeNotification;
		}
	}

	public static ULSCat msoulscat_SPS_Communities
	{
		get
		{
			if (_msoulscat_SPS_Communities == null)
			{
				_msoulscat_SPS_Communities = new ULSCat(146001985u);
			}
			return _msoulscat_SPS_Communities;
		}
	}

	public static ULSCat msoulscat_SPS_ProjectDiscovery
	{
		get
		{
			if (_msoulscat_SPS_ProjectDiscovery == null)
			{
				_msoulscat_SPS_ProjectDiscovery = new ULSCat(146001987u);
			}
			return _msoulscat_SPS_ProjectDiscovery;
		}
	}

	public static ULSCat msoulscat_SPS_CollaborationMailbox
	{
		get
		{
			if (_msoulscat_SPS_CollaborationMailbox == null)
			{
				_msoulscat_SPS_CollaborationMailbox = new ULSCat(146001988u);
			}
			return _msoulscat_SPS_CollaborationMailbox;
		}
	}

	public static ULSCat msoulscat_SPS_Microfeeds
	{
		get
		{
			if (_msoulscat_SPS_Microfeeds == null)
			{
				_msoulscat_SPS_Microfeeds = new ULSCat(146001989u);
			}
			return _msoulscat_SPS_Microfeeds;
		}
	}

	public static ULSCat msoulscat_SPS_MySiteDocumentLibrary
	{
		get
		{
			if (_msoulscat_SPS_MySiteDocumentLibrary == null)
			{
				_msoulscat_SPS_MySiteDocumentLibrary = new ULSCat(146001990u);
			}
			return _msoulscat_SPS_MySiteDocumentLibrary;
		}
	}

	public static ULSCat msoulscat_SPS_PersonalSiteInstantiation
	{
		get
		{
			if (_msoulscat_SPS_PersonalSiteInstantiation == null)
			{
				_msoulscat_SPS_PersonalSiteInstantiation = new ULSCat(146001992u);
			}
			return _msoulscat_SPS_PersonalSiteInstantiation;
		}
	}

	public static ULSCat msoulscat_SPS_FeedCache
	{
		get
		{
			if (_msoulscat_SPS_FeedCache == null)
			{
				_msoulscat_SPS_FeedCache = new ULSCat(146001993u);
			}
			return _msoulscat_SPS_FeedCache;
		}
	}

	public static ULSCat msoulscat_SPS_PersonalSiteUpgrade
	{
		get
		{
			if (_msoulscat_SPS_PersonalSiteUpgrade == null)
			{
				_msoulscat_SPS_PersonalSiteUpgrade = new ULSCat(146001994u);
			}
			return _msoulscat_SPS_PersonalSiteUpgrade;
		}
	}

	public static ULSCat msoulscat_SPS_ContentFollowing
	{
		get
		{
			if (_msoulscat_SPS_ContentFollowing == null)
			{
				_msoulscat_SPS_ContentFollowing = new ULSCat(146001995u);
			}
			return _msoulscat_SPS_ContentFollowing;
		}
	}

	public static ULSCat msoulscat_WorkManagementExchangeSync
	{
		get
		{
			if (_msoulscat_WorkManagementExchangeSync == null)
			{
				_msoulscat_WorkManagementExchangeSync = new ULSCat(146001996u);
			}
			return _msoulscat_WorkManagementExchangeSync;
		}
	}

	public static ULSCat msoulscat_WorkManagementService
	{
		get
		{
			if (_msoulscat_WorkManagementService == null)
			{
				_msoulscat_WorkManagementService = new ULSCat(146001997u);
			}
			return _msoulscat_WorkManagementService;
		}
	}

	public static ULSCat msoulscat_WorkManagementDataModel
	{
		get
		{
			if (_msoulscat_WorkManagementDataModel == null)
			{
				_msoulscat_WorkManagementDataModel = new ULSCat(146001998u);
			}
			return _msoulscat_WorkManagementDataModel;
		}
	}

	public static ULSCat msoulscat_WorkManagementTasksDashboard
	{
		get
		{
			if (_msoulscat_WorkManagementTasksDashboard == null)
			{
				_msoulscat_WorkManagementTasksDashboard = new ULSCat(146001999u);
			}
			return _msoulscat_WorkManagementTasksDashboard;
		}
	}

	public static ULSCat msoulscat_SPS_AnnouncementTiles
	{
		get
		{
			if (_msoulscat_SPS_AnnouncementTiles == null)
			{
				_msoulscat_SPS_AnnouncementTiles = new ULSCat(146002000u);
			}
			return _msoulscat_SPS_AnnouncementTiles;
		}
	}

	public static ULSCat msoulscat_SPS_Group
	{
		get
		{
			if (_msoulscat_SPS_Group == null)
			{
				_msoulscat_SPS_Group = new ULSCat(146002001u);
			}
			return _msoulscat_SPS_Group;
		}
	}

	public static ULSCat msoulscat_MyProjects
	{
		get
		{
			if (_msoulscat_MyProjects == null)
			{
				_msoulscat_MyProjects = new ULSCat(146002002u);
			}
			return _msoulscat_MyProjects;
		}
	}

	public static ULSCat msoulscat_SPS_PointPublishing
	{
		get
		{
			if (_msoulscat_SPS_PointPublishing == null)
			{
				_msoulscat_SPS_PointPublishing = new ULSCat(146002003u);
			}
			return _msoulscat_SPS_PointPublishing;
		}
	}

	public static ULSCat msoulscat_SPS_PublicCdn
	{
		get
		{
			if (_msoulscat_SPS_PublicCdn == null)
			{
				_msoulscat_SPS_PublicCdn = new ULSCat(146002004u);
			}
			return _msoulscat_SPS_PublicCdn;
		}
	}

	public static ULSCat msoulscat_SPS_PersonalCache
	{
		get
		{
			if (_msoulscat_SPS_PersonalCache == null)
			{
				_msoulscat_SPS_PersonalCache = new ULSCat(146002005u);
			}
			return _msoulscat_SPS_PersonalCache;
		}
	}

	public static ULSCat msoulscat_spx_general
	{
		get
		{
			if (_msoulscat_spx_general == null)
			{
				_msoulscat_spx_general = new ULSCat(219746305u);
			}
			return _msoulscat_spx_general;
		}
	}

	public static ULSCat msoulscat_spx_website
	{
		get
		{
			if (_msoulscat_spx_website == null)
			{
				_msoulscat_spx_website = new ULSCat(219746306u);
			}
			return _msoulscat_spx_website;
		}
	}

	public static ULSCat msoulscat_SPS_SecureStoreService
	{
		get
		{
			if (_msoulscat_SPS_SecureStoreService == null)
			{
				_msoulscat_SPS_SecureStoreService = new ULSCat(120930305u);
			}
			return _msoulscat_SPS_SecureStoreService;
		}
	}

	public static ULSCat msoulscat_VSRV_Administration
	{
		get
		{
			if (_msoulscat_VSRV_Administration == null)
			{
				_msoulscat_VSRV_Administration = new ULSCat(59486209u);
			}
			return _msoulscat_VSRV_Administration;
		}
	}

	public static ULSCat msoulscat_VSRV_DataConnection
	{
		get
		{
			if (_msoulscat_VSRV_DataConnection == null)
			{
				_msoulscat_VSRV_DataConnection = new ULSCat(59486210u);
			}
			return _msoulscat_VSRV_DataConnection;
		}
	}

	public static ULSCat msoulscat_VSRV_FileHandler
	{
		get
		{
			if (_msoulscat_VSRV_FileHandler == null)
			{
				_msoulscat_VSRV_FileHandler = new ULSCat(59486211u);
			}
			return _msoulscat_VSRV_FileHandler;
		}
	}

	public static ULSCat msoulscat_VSRV_Refresh
	{
		get
		{
			if (_msoulscat_VSRV_Refresh == null)
			{
				_msoulscat_VSRV_Refresh = new ULSCat(59486213u);
			}
			return _msoulscat_VSRV_Refresh;
		}
	}

	public static ULSCat msoulscat_VSRV_VisioGraphicsService
	{
		get
		{
			if (_msoulscat_VSRV_VisioGraphicsService == null)
			{
				_msoulscat_VSRV_VisioGraphicsService = new ULSCat(59486215u);
			}
			return _msoulscat_VSRV_VisioGraphicsService;
		}
	}

	public static ULSCat msoulscat_VSRV_VisioWebAccess
	{
		get
		{
			if (_msoulscat_VSRV_VisioWebAccess == null)
			{
				_msoulscat_VSRV_VisioWebAccess = new ULSCat(59486216u);
			}
			return _msoulscat_VSRV_VisioWebAccess;
		}
	}

	public static ULSCat msoulscat_VSRV_RDM
	{
		get
		{
			if (_msoulscat_VSRV_RDM == null)
			{
				_msoulscat_VSRV_RDM = new ULSCat(59486217u);
			}
			return _msoulscat_VSRV_RDM;
		}
	}

	public static ULSCat msoulscat_VSRV_Model
	{
		get
		{
			if (_msoulscat_VSRV_Model == null)
			{
				_msoulscat_VSRV_Model = new ULSCat(59486218u);
			}
			return _msoulscat_VSRV_Model;
		}
	}

	public static ULSCat msoulscat_VSRV_Recalc
	{
		get
		{
			if (_msoulscat_VSRV_Recalc == null)
			{
				_msoulscat_VSRV_Recalc = new ULSCat(59486219u);
			}
			return _msoulscat_VSRV_Recalc;
		}
	}

	public static ULSCat msoulscat_VSRV_Parser
	{
		get
		{
			if (_msoulscat_VSRV_Parser == null)
			{
				_msoulscat_VSRV_Parser = new ULSCat(59486220u);
			}
			return _msoulscat_VSRV_Parser;
		}
	}

	public static ULSCat msoulscat_Wac_Hosting
	{
		get
		{
			if (_msoulscat_Wac_Hosting == null)
			{
				_msoulscat_Wac_Hosting = new ULSCat(20434945u);
			}
			return _msoulscat_Wac_Hosting;
		}
	}

	public static ULSCat msoulscat_Wac_CacheStorage
	{
		get
		{
			if (_msoulscat_Wac_CacheStorage == null)
			{
				_msoulscat_Wac_CacheStorage = new ULSCat(20434946u);
			}
			return _msoulscat_Wac_CacheStorage;
		}
	}

	public static ULSCat msoulscat_Wac_CollabServiceInnerLoop
	{
		get
		{
			if (_msoulscat_Wac_CollabServiceInnerLoop == null)
			{
				_msoulscat_Wac_CollabServiceInnerLoop = new ULSCat(20434947u);
			}
			return _msoulscat_Wac_CollabServiceInnerLoop;
		}
	}

	public static ULSCat msoulscat_Wac_CollabServiceOuterLoop
	{
		get
		{
			if (_msoulscat_Wac_CollabServiceOuterLoop == null)
			{
				_msoulscat_Wac_CollabServiceOuterLoop = new ULSCat(20434948u);
			}
			return _msoulscat_Wac_CollabServiceOuterLoop;
		}
	}

	public static ULSCat msoulscat_Wac_CollabServiceOuterLoopWorker
	{
		get
		{
			if (_msoulscat_Wac_CollabServiceOuterLoopWorker == null)
			{
				_msoulscat_Wac_CollabServiceOuterLoopWorker = new ULSCat(20434949u);
			}
			return _msoulscat_Wac_CollabServiceOuterLoopWorker;
		}
	}

	public static ULSCat msoulscat_Wac_WacOcsProxy
	{
		get
		{
			if (_msoulscat_Wac_WacOcsProxy == null)
			{
				_msoulscat_Wac_WacOcsProxy = new ULSCat(20434950u);
			}
			return _msoulscat_Wac_WacOcsProxy;
		}
	}

	public static ULSCat msoulscat_Wac_WacWordOcs
	{
		get
		{
			if (_msoulscat_Wac_WacWordOcs == null)
			{
				_msoulscat_Wac_WacWordOcs = new ULSCat(20434951u);
			}
			return _msoulscat_Wac_WacWordOcs;
		}
	}

	public static ULSCat msoulscat_Wac_Conversion
	{
		get
		{
			if (_msoulscat_Wac_Conversion == null)
			{
				_msoulscat_Wac_Conversion = new ULSCat(20434952u);
			}
			return _msoulscat_Wac_Conversion;
		}
	}

	public static ULSCat msoulscat_Wac_WacFrontEnd
	{
		get
		{
			if (_msoulscat_Wac_WacFrontEnd == null)
			{
				_msoulscat_Wac_WacFrontEnd = new ULSCat(20434953u);
			}
			return _msoulscat_Wac_WacFrontEnd;
		}
	}

	public static ULSCat msoulscat_Wac_WacSampleService
	{
		get
		{
			if (_msoulscat_Wac_WacSampleService == null)
			{
				_msoulscat_Wac_WacSampleService = new ULSCat(20434954u);
			}
			return _msoulscat_Wac_WacSampleService;
		}
	}

	public static ULSCat msoulscat_Wac_WacSampleWatchdog
	{
		get
		{
			if (_msoulscat_Wac_WacSampleWatchdog == null)
			{
				_msoulscat_Wac_WacSampleWatchdog = new ULSCat(20434955u);
			}
			return _msoulscat_Wac_WacSampleWatchdog;
		}
	}

	public static ULSCat msoulscat_Wac_WacLoadBalancer
	{
		get
		{
			if (_msoulscat_Wac_WacLoadBalancer == null)
			{
				_msoulscat_Wac_WacLoadBalancer = new ULSCat(20434956u);
			}
			return _msoulscat_Wac_WacLoadBalancer;
		}
	}

	public static ULSCat msoulscat_Wac_WacServerSideRender
	{
		get
		{
			if (_msoulscat_Wac_WacServerSideRender == null)
			{
				_msoulscat_Wac_WacServerSideRender = new ULSCat(20434957u);
			}
			return _msoulscat_Wac_WacServerSideRender;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteMerge
	{
		get
		{
			if (_msoulscat_Wac_OneNoteMerge == null)
			{
				_msoulscat_Wac_OneNoteMerge = new ULSCat(20434958u);
			}
			return _msoulscat_Wac_OneNoteMerge;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteS2SCommon
	{
		get
		{
			if (_msoulscat_Wac_OneNoteS2SCommon == null)
			{
				_msoulscat_Wac_OneNoteS2SCommon = new ULSCat(20434959u);
			}
			return _msoulscat_Wac_OneNoteS2SCommon;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteSearch
	{
		get
		{
			if (_msoulscat_Wac_OneNoteSearch == null)
			{
				_msoulscat_Wac_OneNoteSearch = new ULSCat(20434960u);
			}
			return _msoulscat_Wac_OneNoteSearch;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteWacToCapSectionGroup
	{
		get
		{
			if (_msoulscat_Wac_OneNoteWacToCapSectionGroup == null)
			{
				_msoulscat_Wac_OneNoteWacToCapSectionGroup = new ULSCat(20434961u);
			}
			return _msoulscat_Wac_OneNoteWacToCapSectionGroup;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteStorage
	{
		get
		{
			if (_msoulscat_Wac_OneNoteStorage == null)
			{
				_msoulscat_Wac_OneNoteStorage = new ULSCat(20434962u);
			}
			return _msoulscat_Wac_OneNoteStorage;
		}
	}

	public static ULSCat msoulscat_Wac_OneNoteWacModernSync
	{
		get
		{
			if (_msoulscat_Wac_OneNoteWacModernSync == null)
			{
				_msoulscat_Wac_OneNoteWacModernSync = new ULSCat(20434963u);
			}
			return _msoulscat_Wac_OneNoteWacModernSync;
		}
	}

	public static ULSCat msoulscat_Wac_WordViewer
	{
		get
		{
			if (_msoulscat_Wac_WordViewer == null)
			{
				_msoulscat_Wac_WordViewer = new ULSCat(20434964u);
			}
			return _msoulscat_Wac_WordViewer;
		}
	}

	public static ULSCat msoulscat_Wac_MsoServer
	{
		get
		{
			if (_msoulscat_Wac_MsoServer == null)
			{
				_msoulscat_Wac_MsoServer = new ULSCat(20434965u);
			}
			return _msoulscat_Wac_MsoServer;
		}
	}

	public static ULSCat msoulscat_Wac_MsoServerException
	{
		get
		{
			if (_msoulscat_Wac_MsoServerException == null)
			{
				_msoulscat_Wac_MsoServerException = new ULSCat(20434966u);
			}
			return _msoulscat_Wac_MsoServerException;
		}
	}

	public static ULSCat msoulscat_Wac_WordOpen
	{
		get
		{
			if (_msoulscat_Wac_WordOpen == null)
			{
				_msoulscat_Wac_WordOpen = new ULSCat(20434967u);
			}
			return _msoulscat_Wac_WordOpen;
		}
	}

	public static ULSCat msoulscat_Wac_WordSave
	{
		get
		{
			if (_msoulscat_Wac_WordSave == null)
			{
				_msoulscat_Wac_WordSave = new ULSCat(20434968u);
			}
			return _msoulscat_Wac_WordSave;
		}
	}

	public static ULSCat msoulscat_Wac_WordInit
	{
		get
		{
			if (_msoulscat_Wac_WordInit == null)
			{
				_msoulscat_Wac_WordInit = new ULSCat(20434969u);
			}
			return _msoulscat_Wac_WordInit;
		}
	}

	public static ULSCat msoulscat_Wac_WordRender
	{
		get
		{
			if (_msoulscat_Wac_WordRender == null)
			{
				_msoulscat_Wac_WordRender = new ULSCat(20434970u);
			}
			return _msoulscat_Wac_WordRender;
		}
	}

	public static ULSCat msoulscat_Wac_WordConversion
	{
		get
		{
			if (_msoulscat_Wac_WordConversion == null)
			{
				_msoulscat_Wac_WordConversion = new ULSCat(20434971u);
			}
			return _msoulscat_Wac_WordConversion;
		}
	}

	public static ULSCat msoulscat_Wac_Proofing
	{
		get
		{
			if (_msoulscat_Wac_Proofing == null)
			{
				_msoulscat_Wac_Proofing = new ULSCat(20434972u);
			}
			return _msoulscat_Wac_Proofing;
		}
	}

	public static ULSCat msoulscat_Wac_PptCMS
	{
		get
		{
			if (_msoulscat_Wac_PptCMS == null)
			{
				_msoulscat_Wac_PptCMS = new ULSCat(20434973u);
			}
			return _msoulscat_Wac_PptCMS;
		}
	}

	public static ULSCat msoulscat_Wac_PptServer
	{
		get
		{
			if (_msoulscat_Wac_PptServer == null)
			{
				_msoulscat_Wac_PptServer = new ULSCat(20434974u);
			}
			return _msoulscat_Wac_PptServer;
		}
	}

	public static ULSCat msoulscat_Wac_PptFE
	{
		get
		{
			if (_msoulscat_Wac_PptFE == null)
			{
				_msoulscat_Wac_PptFE = new ULSCat(20434975u);
			}
			return _msoulscat_Wac_PptFE;
		}
	}

	public static ULSCat msoulscat_Wac_PptWebServices
	{
		get
		{
			if (_msoulscat_Wac_PptWebServices == null)
			{
				_msoulscat_Wac_PptWebServices = new ULSCat(20434976u);
			}
			return _msoulscat_Wac_PptWebServices;
		}
	}

	public static ULSCat msoulscat_Wac_PptInit
	{
		get
		{
			if (_msoulscat_Wac_PptInit == null)
			{
				_msoulscat_Wac_PptInit = new ULSCat(20434977u);
			}
			return _msoulscat_Wac_PptInit;
		}
	}

	public static ULSCat msoulscat_Wac_PptDocument
	{
		get
		{
			if (_msoulscat_Wac_PptDocument == null)
			{
				_msoulscat_Wac_PptDocument = new ULSCat(20434978u);
			}
			return _msoulscat_Wac_PptDocument;
		}
	}

	public static ULSCat msoulscat_Wac_PptLoadSlide
	{
		get
		{
			if (_msoulscat_Wac_PptLoadSlide == null)
			{
				_msoulscat_Wac_PptLoadSlide = new ULSCat(20434979u);
			}
			return _msoulscat_Wac_PptLoadSlide;
		}
	}

	public static ULSCat msoulscat_Wac_PptRender
	{
		get
		{
			if (_msoulscat_Wac_PptRender == null)
			{
				_msoulscat_Wac_PptRender = new ULSCat(20434980u);
			}
			return _msoulscat_Wac_PptRender;
		}
	}

	public static ULSCat msoulscat_Wac_PptFileManager
	{
		get
		{
			if (_msoulscat_Wac_PptFileManager == null)
			{
				_msoulscat_Wac_PptFileManager = new ULSCat(20434981u);
			}
			return _msoulscat_Wac_PptFileManager;
		}
	}

	public static ULSCat msoulscat_Wac_PptEditing
	{
		get
		{
			if (_msoulscat_Wac_PptEditing == null)
			{
				_msoulscat_Wac_PptEditing = new ULSCat(20434982u);
			}
			return _msoulscat_Wac_PptEditing;
		}
	}

	public static ULSCat msoulscat_Wac_PptViewer
	{
		get
		{
			if (_msoulscat_Wac_PptViewer == null)
			{
				_msoulscat_Wac_PptViewer = new ULSCat(20434983u);
			}
			return _msoulscat_Wac_PptViewer;
		}
	}

	public static ULSCat msoulscat_Wac_PptStatic
	{
		get
		{
			if (_msoulscat_Wac_PptStatic == null)
			{
				_msoulscat_Wac_PptStatic = new ULSCat(20434984u);
			}
			return _msoulscat_Wac_PptStatic;
		}
	}

	public static ULSCat msoulscat_Wac_PptAdministration
	{
		get
		{
			if (_msoulscat_Wac_PptAdministration == null)
			{
				_msoulscat_Wac_PptAdministration = new ULSCat(20434985u);
			}
			return _msoulscat_Wac_PptAdministration;
		}
	}

	public static ULSCat msoulscat_Wac_MwacPptViewer
	{
		get
		{
			if (_msoulscat_Wac_MwacPptViewer == null)
			{
				_msoulscat_Wac_MwacPptViewer = new ULSCat(20434986u);
			}
			return _msoulscat_Wac_MwacPptViewer;
		}
	}

	public static ULSCat msoulscat_Wac_MwacWordViewer
	{
		get
		{
			if (_msoulscat_Wac_MwacWordViewer == null)
			{
				_msoulscat_Wac_MwacWordViewer = new ULSCat(20434987u);
			}
			return _msoulscat_Wac_MwacWordViewer;
		}
	}

	public static ULSCat msoulscat_Wac_Throttling
	{
		get
		{
			if (_msoulscat_Wac_Throttling == null)
			{
				_msoulscat_Wac_Throttling = new ULSCat(20434988u);
			}
			return _msoulscat_Wac_Throttling;
		}
	}

	public static ULSCat msoulscat_Wac_WacCellStorage
	{
		get
		{
			if (_msoulscat_Wac_WacCellStorage == null)
			{
				_msoulscat_Wac_WacCellStorage = new ULSCat(20434989u);
			}
			return _msoulscat_Wac_WacCellStorage;
		}
	}

	public static ULSCat msoulscat_Wac_MsoSpSandbox
	{
		get
		{
			if (_msoulscat_Wac_MsoSpSandbox == null)
			{
				_msoulscat_Wac_MsoSpSandbox = new ULSCat(20434990u);
			}
			return _msoulscat_Wac_MsoSpSandbox;
		}
	}

	public static ULSCat msoulscat_Wac_BrowserSqm
	{
		get
		{
			if (_msoulscat_Wac_BrowserSqm == null)
			{
				_msoulscat_Wac_BrowserSqm = new ULSCat(20434991u);
			}
			return _msoulscat_Wac_BrowserSqm;
		}
	}

	public static ULSCat msoulscat_Wac_ServiceTestHostWeb
	{
		get
		{
			if (_msoulscat_Wac_ServiceTestHostWeb == null)
			{
				_msoulscat_Wac_ServiceTestHostWeb = new ULSCat(20434992u);
			}
			return _msoulscat_Wac_ServiceTestHostWeb;
		}
	}

	public static ULSCat msoulscat_Wac_ServiceTestHostWshi
	{
		get
		{
			if (_msoulscat_Wac_ServiceTestHostWshi == null)
			{
				_msoulscat_Wac_ServiceTestHostWshi = new ULSCat(20434993u);
			}
			return _msoulscat_Wac_ServiceTestHostWshi;
		}
	}

	public static ULSCat msoulscat_Wac_WacCsiTraces
	{
		get
		{
			if (_msoulscat_Wac_WacCsiTraces == null)
			{
				_msoulscat_Wac_WacCsiTraces = new ULSCat(20434994u);
			}
			return _msoulscat_Wac_WacCsiTraces;
		}
	}

	public static ULSCat msoulscat_Wac_WacCsiDebugOutput
	{
		get
		{
			if (_msoulscat_Wac_WacCsiDebugOutput == null)
			{
				_msoulscat_Wac_WacCsiDebugOutput = new ULSCat(20434995u);
			}
			return _msoulscat_Wac_WacCsiDebugOutput;
		}
	}

	public static ULSCat msoulscat_Wac_WacCsiLogFileOutput
	{
		get
		{
			if (_msoulscat_Wac_WacCsiLogFileOutput == null)
			{
				_msoulscat_Wac_WacCsiLogFileOutput = new ULSCat(20434996u);
			}
			return _msoulscat_Wac_WacCsiLogFileOutput;
		}
	}

	public static ULSCat msoulscat_Wac_Commenting
	{
		get
		{
			if (_msoulscat_Wac_Commenting == null)
			{
				_msoulscat_Wac_Commenting = new ULSCat(20434997u);
			}
			return _msoulscat_Wac_Commenting;
		}
	}

	public static ULSCat msoulscat_Wac_MwacInfrastructure
	{
		get
		{
			if (_msoulscat_Wac_MwacInfrastructure == null)
			{
				_msoulscat_Wac_MwacInfrastructure = new ULSCat(20434998u);
			}
			return _msoulscat_Wac_MwacInfrastructure;
		}
	}

	public static ULSCat msoulscat_Wac_MsoSpShowPageStats
	{
		get
		{
			if (_msoulscat_Wac_MsoSpShowPageStats == null)
			{
				_msoulscat_Wac_MsoSpShowPageStats = new ULSCat(20434999u);
			}
			return _msoulscat_Wac_MsoSpShowPageStats;
		}
	}

	public static ULSCat msoulscat_Wac_MsoClipService
	{
		get
		{
			if (_msoulscat_Wac_MsoClipService == null)
			{
				_msoulscat_Wac_MsoClipService = new ULSCat(20435000u);
			}
			return _msoulscat_Wac_MsoClipService;
		}
	}

	public static ULSCat msoulscat_Wac_SqmQoSService
	{
		get
		{
			if (_msoulscat_Wac_SqmQoSService == null)
			{
				_msoulscat_Wac_SqmQoSService = new ULSCat(20435001u);
			}
			return _msoulscat_Wac_SqmQoSService;
		}
	}

	public static ULSCat msoulscat_Wac_SqmQoSServiceWatchdog
	{
		get
		{
			if (_msoulscat_Wac_SqmQoSServiceWatchdog == null)
			{
				_msoulscat_Wac_SqmQoSServiceWatchdog = new ULSCat(20435002u);
			}
			return _msoulscat_Wac_SqmQoSServiceWatchdog;
		}
	}

	public static ULSCat msoulscat_Wac_Broadcast
	{
		get
		{
			if (_msoulscat_Wac_Broadcast == null)
			{
				_msoulscat_Wac_Broadcast = new ULSCat(20435003u);
			}
			return _msoulscat_Wac_Broadcast;
		}
	}

	public static ULSCat msoulscat_Wac_BroadcastWebServices
	{
		get
		{
			if (_msoulscat_Wac_BroadcastWebServices == null)
			{
				_msoulscat_Wac_BroadcastWebServices = new ULSCat(20435004u);
			}
			return _msoulscat_Wac_BroadcastWebServices;
		}
	}

	public static ULSCat msoulscat_Wac_BroadcastBackend
	{
		get
		{
			if (_msoulscat_Wac_BroadcastBackend == null)
			{
				_msoulscat_Wac_BroadcastBackend = new ULSCat(20435005u);
			}
			return _msoulscat_Wac_BroadcastBackend;
		}
	}

	public static ULSCat msoulscat_Wac_BroadcastUI
	{
		get
		{
			if (_msoulscat_Wac_BroadcastUI == null)
			{
				_msoulscat_Wac_BroadcastUI = new ULSCat(20435006u);
			}
			return _msoulscat_Wac_BroadcastUI;
		}
	}

	public static ULSCat msoulscat_Wac_BroadcastWLS
	{
		get
		{
			if (_msoulscat_Wac_BroadcastWLS == null)
			{
				_msoulscat_Wac_BroadcastWLS = new ULSCat(20435007u);
			}
			return _msoulscat_Wac_BroadcastWLS;
		}
	}

	public static ULSCat msoulscat_Wac_BroadcastHealthMonitoring
	{
		get
		{
			if (_msoulscat_Wac_BroadcastHealthMonitoring == null)
			{
				_msoulscat_Wac_BroadcastHealthMonitoring = new ULSCat(20435008u);
			}
			return _msoulscat_Wac_BroadcastHealthMonitoring;
		}
	}

	public static ULSCat msoulscat_Wac_Ofc
	{
		get
		{
			if (_msoulscat_Wac_Ofc == null)
			{
				_msoulscat_Wac_Ofc = new ULSCat(20435009u);
			}
			return _msoulscat_Wac_Ofc;
		}
	}

	public static ULSCat msoulscat_Wac_WacPageStats
	{
		get
		{
			if (_msoulscat_Wac_WacPageStats == null)
			{
				_msoulscat_Wac_WacPageStats = new ULSCat(20435010u);
			}
			return _msoulscat_Wac_WacPageStats;
		}
	}

	public static ULSCat msoulscat_Wac_WacSecurityContext
	{
		get
		{
			if (_msoulscat_Wac_WacSecurityContext == null)
			{
				_msoulscat_Wac_WacSecurityContext = new ULSCat(20435011u);
			}
			return _msoulscat_Wac_WacSecurityContext;
		}
	}

	public static ULSCat msoulscat_Wac_WacEditorsTable
	{
		get
		{
			if (_msoulscat_Wac_WacEditorsTable == null)
			{
				_msoulscat_Wac_WacEditorsTable = new ULSCat(20435012u);
			}
			return _msoulscat_Wac_WacEditorsTable;
		}
	}

	public static ULSCat msoulscat_Wac_WordFileLocking
	{
		get
		{
			if (_msoulscat_Wac_WordFileLocking == null)
			{
				_msoulscat_Wac_WordFileLocking = new ULSCat(20435013u);
			}
			return _msoulscat_Wac_WordFileLocking;
		}
	}

	public static ULSCat msoulscat_Wac_WordCoauth
	{
		get
		{
			if (_msoulscat_Wac_WordCoauth == null)
			{
				_msoulscat_Wac_WordCoauth = new ULSCat(20435014u);
			}
			return _msoulscat_Wac_WordCoauth;
		}
	}

	public static ULSCat msoulscat_Wac_WordExit
	{
		get
		{
			if (_msoulscat_Wac_WordExit == null)
			{
				_msoulscat_Wac_WordExit = new ULSCat(20435015u);
			}
			return _msoulscat_Wac_WordExit;
		}
	}

	public static ULSCat msoulscat_Wac_WordCommon
	{
		get
		{
			if (_msoulscat_Wac_WordCommon == null)
			{
				_msoulscat_Wac_WordCommon = new ULSCat(20435016u);
			}
			return _msoulscat_Wac_WordCommon;
		}
	}

	public static ULSCat msoulscat_Wac_WordMerge
	{
		get
		{
			if (_msoulscat_Wac_WordMerge == null)
			{
				_msoulscat_Wac_WordMerge = new ULSCat(20435017u);
			}
			return _msoulscat_Wac_WordMerge;
		}
	}

	public static ULSCat msoulscat_Wac_WordPresence
	{
		get
		{
			if (_msoulscat_Wac_WordPresence == null)
			{
				_msoulscat_Wac_WordPresence = new ULSCat(20435018u);
			}
			return _msoulscat_Wac_WordPresence;
		}
	}

	public static ULSCat msoulscat_Wac_MobileRedirection
	{
		get
		{
			if (_msoulscat_Wac_MobileRedirection == null)
			{
				_msoulscat_Wac_MobileRedirection = new ULSCat(20435019u);
			}
			return _msoulscat_Wac_MobileRedirection;
		}
	}

	public static ULSCat msoulscat_Wac_IgxCommands
	{
		get
		{
			if (_msoulscat_Wac_IgxCommands == null)
			{
				_msoulscat_Wac_IgxCommands = new ULSCat(20435020u);
			}
			return _msoulscat_Wac_IgxCommands;
		}
	}

	public static ULSCat msoulscat_Wac_MmcfPart
	{
		get
		{
			if (_msoulscat_Wac_MmcfPart == null)
			{
				_msoulscat_Wac_MmcfPart = new ULSCat(20435021u);
			}
			return _msoulscat_Wac_MmcfPart;
		}
	}

	public static ULSCat msoulscat_Wac_MmcfLibrary
	{
		get
		{
			if (_msoulscat_Wac_MmcfLibrary == null)
			{
				_msoulscat_Wac_MmcfLibrary = new ULSCat(20435022u);
			}
			return _msoulscat_Wac_MmcfLibrary;
		}
	}

	public static ULSCat msoulscat_Wac_MmcfRelationship
	{
		get
		{
			if (_msoulscat_Wac_MmcfRelationship == null)
			{
				_msoulscat_Wac_MmcfRelationship = new ULSCat(20435023u);
			}
			return _msoulscat_Wac_MmcfRelationship;
		}
	}

	public static ULSCat msoulscat_Wac_OARTCommands
	{
		get
		{
			if (_msoulscat_Wac_OARTCommands == null)
			{
				_msoulscat_Wac_OARTCommands = new ULSCat(20435024u);
			}
			return _msoulscat_Wac_OARTCommands;
		}
	}

	public static ULSCat msoulscat_Wac_OARTText
	{
		get
		{
			if (_msoulscat_Wac_OARTText == null)
			{
				_msoulscat_Wac_OARTText = new ULSCat(20435025u);
			}
			return _msoulscat_Wac_OARTText;
		}
	}

	public static ULSCat msoulscat_Wac_PptCommands
	{
		get
		{
			if (_msoulscat_Wac_PptCommands == null)
			{
				_msoulscat_Wac_PptCommands = new ULSCat(20435026u);
			}
			return _msoulscat_Wac_PptCommands;
		}
	}

	public static ULSCat msoulscat_Wac_PptDocModel
	{
		get
		{
			if (_msoulscat_Wac_PptDocModel == null)
			{
				_msoulscat_Wac_PptDocModel = new ULSCat(20435027u);
			}
			return _msoulscat_Wac_PptDocModel;
		}
	}

	public static ULSCat msoulscat_Wac_PptTelemetry
	{
		get
		{
			if (_msoulscat_Wac_PptTelemetry == null)
			{
				_msoulscat_Wac_PptTelemetry = new ULSCat(20435028u);
			}
			return _msoulscat_Wac_PptTelemetry;
		}
	}

	public static ULSCat msoulscat_WordServices_General
	{
		get
		{
			if (_msoulscat_WordServices_General == null)
			{
				_msoulscat_WordServices_General = new ULSCat(206848001u);
			}
			return _msoulscat_WordServices_General;
		}
	}

	public static ULSCat msoulscat_WordServices_TimerJob
	{
		get
		{
			if (_msoulscat_WordServices_TimerJob == null)
			{
				_msoulscat_WordServices_TimerJob = new ULSCat(206848002u);
			}
			return _msoulscat_WordServices_TimerJob;
		}
	}

	public static ULSCat msoulscat_WordServices_ObjectModel
	{
		get
		{
			if (_msoulscat_WordServices_ObjectModel == null)
			{
				_msoulscat_WordServices_ObjectModel = new ULSCat(206848003u);
			}
			return _msoulscat_WordServices_ObjectModel;
		}
	}

	public static ULSCat msoulscat_WordServices_DocSave
	{
		get
		{
			if (_msoulscat_WordServices_DocSave == null)
			{
				_msoulscat_WordServices_DocSave = new ULSCat(206848004u);
			}
			return _msoulscat_WordServices_DocSave;
		}
	}

	public static ULSCat msoulscat_WordServices_ServiceInit
	{
		get
		{
			if (_msoulscat_WordServices_ServiceInit == null)
			{
				_msoulscat_WordServices_ServiceInit = new ULSCat(206848005u);
			}
			return _msoulscat_WordServices_ServiceInit;
		}
	}

	public static ULSCat msoulscat_WordServices_DatabaseInteraction
	{
		get
		{
			if (_msoulscat_WordServices_DatabaseInteraction == null)
			{
				_msoulscat_WordServices_DatabaseInteraction = new ULSCat(206848006u);
			}
			return _msoulscat_WordServices_DatabaseInteraction;
		}
	}

	public static ULSCat msoulscat_WordServices_BackupRestore
	{
		get
		{
			if (_msoulscat_WordServices_BackupRestore == null)
			{
				_msoulscat_WordServices_BackupRestore = new ULSCat(206848007u);
			}
			return _msoulscat_WordServices_BackupRestore;
		}
	}

	public static ULSCat msoulscat_WordServices_PowerShell
	{
		get
		{
			if (_msoulscat_WordServices_PowerShell == null)
			{
				_msoulscat_WordServices_PowerShell = new ULSCat(206848008u);
			}
			return _msoulscat_WordServices_PowerShell;
		}
	}

	public static ULSCat msoulscat_WordServices_AdminUI
	{
		get
		{
			if (_msoulscat_WordServices_AdminUI == null)
			{
				_msoulscat_WordServices_AdminUI = new ULSCat(206848009u);
			}
			return _msoulscat_WordServices_AdminUI;
		}
	}

	public static ULSCat msoulscat_WordServices_SyncJob
	{
		get
		{
			if (_msoulscat_WordServices_SyncJob == null)
			{
				_msoulscat_WordServices_SyncJob = new ULSCat(206848010u);
			}
			return _msoulscat_WordServices_SyncJob;
		}
	}

	public static ULSCat msoulscat_ES_API
	{
		get
		{
			if (_msoulscat_ES_API == null)
			{
				_msoulscat_ES_API = new ULSCat(41476097u);
			}
			return _msoulscat_ES_API;
		}
	}

	public static ULSCat msoulscat_ES_ECS_ExcelCalculationServer
	{
		get
		{
			if (_msoulscat_ES_ECS_ExcelCalculationServer == null)
			{
				_msoulscat_ES_ECS_ExcelCalculationServer = new ULSCat(41476098u);
			}
			return _msoulscat_ES_ECS_ExcelCalculationServer;
		}
	}

	public static ULSCat msoulscat_ES_ECS_ExternalData
	{
		get
		{
			if (_msoulscat_ES_ECS_ExternalData == null)
			{
				_msoulscat_ES_ECS_ExternalData = new ULSCat(41476099u);
			}
			return _msoulscat_ES_ECS_ExternalData;
		}
	}

	public static ULSCat msoulscat_ES_ECS_Persistence
	{
		get
		{
			if (_msoulscat_ES_ECS_Persistence == null)
			{
				_msoulscat_ES_ECS_Persistence = new ULSCat(41476100u);
			}
			return _msoulscat_ES_ECS_Persistence;
		}
	}

	public static ULSCat msoulscat_ES_ECS_Session
	{
		get
		{
			if (_msoulscat_ES_ECS_Session == null)
			{
				_msoulscat_ES_ECS_Session = new ULSCat(41476101u);
			}
			return _msoulscat_ES_ECS_Session;
		}
	}

	public static ULSCat msoulscat_ES_EWR
	{
		get
		{
			if (_msoulscat_ES_EWR == null)
			{
				_msoulscat_ES_EWR = new ULSCat(41476102u);
			}
			return _msoulscat_ES_EWR;
		}
	}

	public static ULSCat msoulscat_ES_Management
	{
		get
		{
			if (_msoulscat_ES_Management == null)
			{
				_msoulscat_ES_Management = new ULSCat(41476103u);
			}
			return _msoulscat_ES_Management;
		}
	}

	public static ULSCat msoulscat_ES_WFE
	{
		get
		{
			if (_msoulscat_ES_WFE == null)
			{
				_msoulscat_ES_WFE = new ULSCat(41476104u);
			}
			return _msoulscat_ES_WFE;
		}
	}

	public static ULSCat msoulscat_ES_MobileEwa
	{
		get
		{
			if (_msoulscat_ES_MobileEwa == null)
			{
				_msoulscat_ES_MobileEwa = new ULSCat(41476105u);
			}
			return _msoulscat_ES_MobileEwa;
		}
	}

	public static ULSCat msoulscat_ES_ECS_SSPM
	{
		get
		{
			if (_msoulscat_ES_ECS_SSPM == null)
			{
				_msoulscat_ES_ECS_SSPM = new ULSCat(41476106u);
			}
			return _msoulscat_ES_ECS_SSPM;
		}
	}

	public static ULSCat msoulscat_ES_ECS_Revisions
	{
		get
		{
			if (_msoulscat_ES_ECS_Revisions == null)
			{
				_msoulscat_ES_ECS_Revisions = new ULSCat(41476107u);
			}
			return _msoulscat_ES_ECS_Revisions;
		}
	}

	public static ULSCat msoulscat_ES_ChartLayout
	{
		get
		{
			if (_msoulscat_ES_ChartLayout == null)
			{
				_msoulscat_ES_ChartLayout = new ULSCat(41476108u);
			}
			return _msoulscat_ES_ChartLayout;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS
	{
		get
		{
			if (_msoulscat_ES_EWAJS == null)
			{
				_msoulscat_ES_EWAJS = new ULSCat(41476109u);
			}
			return _msoulscat_ES_EWAJS;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Grid
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Grid == null)
			{
				_msoulscat_ES_EWAJS_Grid = new ULSCat(41476110u);
			}
			return _msoulscat_ES_EWAJS_Grid;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_HeaderResize
	{
		get
		{
			if (_msoulscat_ES_EWAJS_HeaderResize == null)
			{
				_msoulscat_ES_EWAJS_HeaderResize = new ULSCat(41476111u);
			}
			return _msoulscat_ES_EWAJS_HeaderResize;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Keyboard
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Keyboard == null)
			{
				_msoulscat_ES_EWAJS_Keyboard = new ULSCat(41476112u);
			}
			return _msoulscat_ES_EWAJS_Keyboard;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Test
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Test == null)
			{
				_msoulscat_ES_EWAJS_Test = new ULSCat(41476113u);
			}
			return _msoulscat_ES_EWAJS_Test;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_FloatingObjects
	{
		get
		{
			if (_msoulscat_ES_EWAJS_FloatingObjects == null)
			{
				_msoulscat_ES_EWAJS_FloatingObjects = new ULSCat(41476114u);
			}
			return _msoulscat_ES_EWAJS_FloatingObjects;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Chart
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Chart == null)
			{
				_msoulscat_ES_EWAJS_Chart = new ULSCat(41476115u);
			}
			return _msoulscat_ES_EWAJS_Chart;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_BIExplore
	{
		get
		{
			if (_msoulscat_ES_EWAJS_BIExplore == null)
			{
				_msoulscat_ES_EWAJS_BIExplore = new ULSCat(41476116u);
			}
			return _msoulscat_ES_EWAJS_BIExplore;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Nov
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Nov == null)
			{
				_msoulscat_ES_EWAJS_Nov = new ULSCat(41476117u);
			}
			return _msoulscat_ES_EWAJS_Nov;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_ExcelEverywhere
	{
		get
		{
			if (_msoulscat_ES_EWAJS_ExcelEverywhere == null)
			{
				_msoulscat_ES_EWAJS_ExcelEverywhere = new ULSCat(41476118u);
			}
			return _msoulscat_ES_EWAJS_ExcelEverywhere;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Tp
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Tp == null)
			{
				_msoulscat_ES_EWAJS_Tp = new ULSCat(41476119u);
			}
			return _msoulscat_ES_EWAJS_Tp;
		}
	}

	public static ULSCat msoulscat_ES_EWAJS_Comment
	{
		get
		{
			if (_msoulscat_ES_EWAJS_Comment == null)
			{
				_msoulscat_ES_EWAJS_Comment = new ULSCat(41476120u);
			}
			return _msoulscat_ES_EWAJS_Comment;
		}
	}

	public static ULSCat msoulscat_ES_ECS_OCSIntegration
	{
		get
		{
			if (_msoulscat_ES_ECS_OCSIntegration == null)
			{
				_msoulscat_ES_ECS_OCSIntegration = new ULSCat(41476121u);
			}
			return _msoulscat_ES_ECS_OCSIntegration;
		}
	}

	public static ULSCat msoulscat_ES_ECS_Cobalt
	{
		get
		{
			if (_msoulscat_ES_ECS_Cobalt == null)
			{
				_msoulscat_ES_ECS_Cobalt = new ULSCat(41476122u);
			}
			return _msoulscat_ES_ECS_Cobalt;
		}
	}

	private ULSCat(uint value)
		: base(value)
	{
	}
}
