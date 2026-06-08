namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSCat : ULSCatBase
{
	private static ULSCat _msoulscat_Unknown;

	private static ULSCat _msoulscatUnknown;

	private static ULSCat _msoulscat_PS_ActiveCache;

	private static ULSCat _msoulscat_PS_ActiveCacheEntResLoad;

	private static ULSCat _msoulscat_PS_ActiveCacheLoad;

	private static ULSCat _msoulscat_PS_ActiveCacheSave;

	private static ULSCat _msoulscat_PS_ADSync;

	private static ULSCat _msoulscat_PS_PortfolioStrategyDrivers;

	private static ULSCat _msoulscat_PS_PortfolioStrategyOptimizer;

	private static ULSCat _msoulscat_PS_PortfolioStrategyPlanner;

	private static ULSCat _msoulscat_PS_ProjectArchiveRestore;

	private static ULSCat _msoulscat_PS_ProjectCalendars;

	private static ULSCat _msoulscat_PS_ProjectCubeBuilding;

	private static ULSCat _msoulscat_PS_ProjectGlobal;

	private static ULSCat _msoulscat_PS_ProjectNotifications;

	private static ULSCat _msoulscat_PS_ProjectOperations;

	private static ULSCat _msoulscat_PS_ProjectReporting;

	private static ULSCat _msoulscat_PS_ProjectResource;

	private static ULSCat _msoulscat_PS_ProjectSecurity;

	private static ULSCat _msoulscat_PS_ProjectServerGeneral;

	private static ULSCat _msoulscat_PS_ProjectServerProvisioning;

	private static ULSCat _msoulscat_PS_ProjectServerQueue;

	private static ULSCat _msoulscat_PS_ProjectServerSideEvents;

	private static ULSCat _msoulscat_PS_ProjectSharepointIntegration;

	private static ULSCat _msoulscat_PS_ProjectStatus;

	private static ULSCat _msoulscat_PS_ProjectStatusReports;

	private static ULSCat _msoulscat_PS_ProjectSummaryResourceAssignments;

	private static ULSCat _msoulscat_PS_ProjectTimesheet;

	private static ULSCat _msoulscat_PS_ProjectWebAccess;

	private static ULSCat _msoulscat_PS_PWAWorkflow;

	private static ULSCat _msoulscat_PS_ProjectExchangeSync;

	private static ULSCat _msoulscat_PS_ServerBI;

	private static ULSCat _msoulscat_PS_Administration;

	private static ULSCat _msoulscat_PS_ServerCache;

	private static ULSCat _msoulscat_OSRV_General;

	private static ULSCat _msoulscat_WSS_Database;

	private static ULSCat _msoulscat_OSRV_SharedServices;

	private static ULSCat _msoulscat_PS_OData;

	private static ULSCat _msoulscat_PS_ProjectCalcService;

	private static ULSCat _msoulscat_WorkManagementService;

	private static ULSCat _msoulscat_PS_Database;

	private static ULSCat _msoulscat_PS_Database_SQLBatch;

	private static ULSCat _msoulscat_PS_ProjectServerTimeline;

	private static ULSCat _msoulscat_PS_InProcessServiceHost;

	private static ULSCat _msoulscat_PS_ProjectServerUpgrade;

	private static ULSCat _msoulscat_PS_ProjectCalcServiceNative;

	private static ULSCat _msoulscat_PS_QueueJobHandler;

	private static ULSCat _msoulscat_PS_BackendCommunication;

	private static ULSCat _msoulscat_PS_ProjectServerAnalytics;

	private static ULSCat _msoulscat_PS_Engagements;

	private static ULSCat _msoulscat_ULS;

	private static ULSCat _msoulscat_ULS_Correlation;

	private static ULSCat _msoulscat_ULS_SQM;

	private static ULSCat _msoulscat_ULS_MicroTrace;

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

	public static ULSCat msoulscat_PS_ActiveCache
	{
		get
		{
			if (_msoulscat_PS_ActiveCache == null)
			{
				_msoulscat_PS_ActiveCache = new ULSCat(186740737u);
			}
			return _msoulscat_PS_ActiveCache;
		}
	}

	public static ULSCat msoulscat_PS_ActiveCacheEntResLoad
	{
		get
		{
			if (_msoulscat_PS_ActiveCacheEntResLoad == null)
			{
				_msoulscat_PS_ActiveCacheEntResLoad = new ULSCat(186740738u);
			}
			return _msoulscat_PS_ActiveCacheEntResLoad;
		}
	}

	public static ULSCat msoulscat_PS_ActiveCacheLoad
	{
		get
		{
			if (_msoulscat_PS_ActiveCacheLoad == null)
			{
				_msoulscat_PS_ActiveCacheLoad = new ULSCat(186740739u);
			}
			return _msoulscat_PS_ActiveCacheLoad;
		}
	}

	public static ULSCat msoulscat_PS_ActiveCacheSave
	{
		get
		{
			if (_msoulscat_PS_ActiveCacheSave == null)
			{
				_msoulscat_PS_ActiveCacheSave = new ULSCat(186740740u);
			}
			return _msoulscat_PS_ActiveCacheSave;
		}
	}

	public static ULSCat msoulscat_PS_ADSync
	{
		get
		{
			if (_msoulscat_PS_ADSync == null)
			{
				_msoulscat_PS_ADSync = new ULSCat(186740741u);
			}
			return _msoulscat_PS_ADSync;
		}
	}

	public static ULSCat msoulscat_PS_PortfolioStrategyDrivers
	{
		get
		{
			if (_msoulscat_PS_PortfolioStrategyDrivers == null)
			{
				_msoulscat_PS_PortfolioStrategyDrivers = new ULSCat(186740742u);
			}
			return _msoulscat_PS_PortfolioStrategyDrivers;
		}
	}

	public static ULSCat msoulscat_PS_PortfolioStrategyOptimizer
	{
		get
		{
			if (_msoulscat_PS_PortfolioStrategyOptimizer == null)
			{
				_msoulscat_PS_PortfolioStrategyOptimizer = new ULSCat(186740743u);
			}
			return _msoulscat_PS_PortfolioStrategyOptimizer;
		}
	}

	public static ULSCat msoulscat_PS_PortfolioStrategyPlanner
	{
		get
		{
			if (_msoulscat_PS_PortfolioStrategyPlanner == null)
			{
				_msoulscat_PS_PortfolioStrategyPlanner = new ULSCat(186740744u);
			}
			return _msoulscat_PS_PortfolioStrategyPlanner;
		}
	}

	public static ULSCat msoulscat_PS_ProjectArchiveRestore
	{
		get
		{
			if (_msoulscat_PS_ProjectArchiveRestore == null)
			{
				_msoulscat_PS_ProjectArchiveRestore = new ULSCat(186740745u);
			}
			return _msoulscat_PS_ProjectArchiveRestore;
		}
	}

	public static ULSCat msoulscat_PS_ProjectCalendars
	{
		get
		{
			if (_msoulscat_PS_ProjectCalendars == null)
			{
				_msoulscat_PS_ProjectCalendars = new ULSCat(186740746u);
			}
			return _msoulscat_PS_ProjectCalendars;
		}
	}

	public static ULSCat msoulscat_PS_ProjectCubeBuilding
	{
		get
		{
			if (_msoulscat_PS_ProjectCubeBuilding == null)
			{
				_msoulscat_PS_ProjectCubeBuilding = new ULSCat(186740747u);
			}
			return _msoulscat_PS_ProjectCubeBuilding;
		}
	}

	public static ULSCat msoulscat_PS_ProjectGlobal
	{
		get
		{
			if (_msoulscat_PS_ProjectGlobal == null)
			{
				_msoulscat_PS_ProjectGlobal = new ULSCat(186740748u);
			}
			return _msoulscat_PS_ProjectGlobal;
		}
	}

	public static ULSCat msoulscat_PS_ProjectNotifications
	{
		get
		{
			if (_msoulscat_PS_ProjectNotifications == null)
			{
				_msoulscat_PS_ProjectNotifications = new ULSCat(186740749u);
			}
			return _msoulscat_PS_ProjectNotifications;
		}
	}

	public static ULSCat msoulscat_PS_ProjectOperations
	{
		get
		{
			if (_msoulscat_PS_ProjectOperations == null)
			{
				_msoulscat_PS_ProjectOperations = new ULSCat(186740750u);
			}
			return _msoulscat_PS_ProjectOperations;
		}
	}

	public static ULSCat msoulscat_PS_ProjectReporting
	{
		get
		{
			if (_msoulscat_PS_ProjectReporting == null)
			{
				_msoulscat_PS_ProjectReporting = new ULSCat(186740752u);
			}
			return _msoulscat_PS_ProjectReporting;
		}
	}

	public static ULSCat msoulscat_PS_ProjectResource
	{
		get
		{
			if (_msoulscat_PS_ProjectResource == null)
			{
				_msoulscat_PS_ProjectResource = new ULSCat(186740753u);
			}
			return _msoulscat_PS_ProjectResource;
		}
	}

	public static ULSCat msoulscat_PS_ProjectSecurity
	{
		get
		{
			if (_msoulscat_PS_ProjectSecurity == null)
			{
				_msoulscat_PS_ProjectSecurity = new ULSCat(186740754u);
			}
			return _msoulscat_PS_ProjectSecurity;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerGeneral
	{
		get
		{
			if (_msoulscat_PS_ProjectServerGeneral == null)
			{
				_msoulscat_PS_ProjectServerGeneral = new ULSCat(186740755u);
			}
			return _msoulscat_PS_ProjectServerGeneral;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerProvisioning
	{
		get
		{
			if (_msoulscat_PS_ProjectServerProvisioning == null)
			{
				_msoulscat_PS_ProjectServerProvisioning = new ULSCat(186740756u);
			}
			return _msoulscat_PS_ProjectServerProvisioning;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerQueue
	{
		get
		{
			if (_msoulscat_PS_ProjectServerQueue == null)
			{
				_msoulscat_PS_ProjectServerQueue = new ULSCat(186740757u);
			}
			return _msoulscat_PS_ProjectServerQueue;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerSideEvents
	{
		get
		{
			if (_msoulscat_PS_ProjectServerSideEvents == null)
			{
				_msoulscat_PS_ProjectServerSideEvents = new ULSCat(186740758u);
			}
			return _msoulscat_PS_ProjectServerSideEvents;
		}
	}

	public static ULSCat msoulscat_PS_ProjectSharepointIntegration
	{
		get
		{
			if (_msoulscat_PS_ProjectSharepointIntegration == null)
			{
				_msoulscat_PS_ProjectSharepointIntegration = new ULSCat(186740759u);
			}
			return _msoulscat_PS_ProjectSharepointIntegration;
		}
	}

	public static ULSCat msoulscat_PS_ProjectStatus
	{
		get
		{
			if (_msoulscat_PS_ProjectStatus == null)
			{
				_msoulscat_PS_ProjectStatus = new ULSCat(186740760u);
			}
			return _msoulscat_PS_ProjectStatus;
		}
	}

	public static ULSCat msoulscat_PS_ProjectStatusReports
	{
		get
		{
			if (_msoulscat_PS_ProjectStatusReports == null)
			{
				_msoulscat_PS_ProjectStatusReports = new ULSCat(186740761u);
			}
			return _msoulscat_PS_ProjectStatusReports;
		}
	}

	public static ULSCat msoulscat_PS_ProjectSummaryResourceAssignments
	{
		get
		{
			if (_msoulscat_PS_ProjectSummaryResourceAssignments == null)
			{
				_msoulscat_PS_ProjectSummaryResourceAssignments = new ULSCat(186740762u);
			}
			return _msoulscat_PS_ProjectSummaryResourceAssignments;
		}
	}

	public static ULSCat msoulscat_PS_ProjectTimesheet
	{
		get
		{
			if (_msoulscat_PS_ProjectTimesheet == null)
			{
				_msoulscat_PS_ProjectTimesheet = new ULSCat(186740763u);
			}
			return _msoulscat_PS_ProjectTimesheet;
		}
	}

	public static ULSCat msoulscat_PS_ProjectWebAccess
	{
		get
		{
			if (_msoulscat_PS_ProjectWebAccess == null)
			{
				_msoulscat_PS_ProjectWebAccess = new ULSCat(186740764u);
			}
			return _msoulscat_PS_ProjectWebAccess;
		}
	}

	public static ULSCat msoulscat_PS_PWAWorkflow
	{
		get
		{
			if (_msoulscat_PS_PWAWorkflow == null)
			{
				_msoulscat_PS_PWAWorkflow = new ULSCat(186740765u);
			}
			return _msoulscat_PS_PWAWorkflow;
		}
	}

	public static ULSCat msoulscat_PS_ProjectExchangeSync
	{
		get
		{
			if (_msoulscat_PS_ProjectExchangeSync == null)
			{
				_msoulscat_PS_ProjectExchangeSync = new ULSCat(186740766u);
			}
			return _msoulscat_PS_ProjectExchangeSync;
		}
	}

	public static ULSCat msoulscat_PS_ServerBI
	{
		get
		{
			if (_msoulscat_PS_ServerBI == null)
			{
				_msoulscat_PS_ServerBI = new ULSCat(186740767u);
			}
			return _msoulscat_PS_ServerBI;
		}
	}

	public static ULSCat msoulscat_PS_Administration
	{
		get
		{
			if (_msoulscat_PS_Administration == null)
			{
				_msoulscat_PS_Administration = new ULSCat(186740768u);
			}
			return _msoulscat_PS_Administration;
		}
	}

	public static ULSCat msoulscat_PS_ServerCache
	{
		get
		{
			if (_msoulscat_PS_ServerCache == null)
			{
				_msoulscat_PS_ServerCache = new ULSCat(186740769u);
			}
			return _msoulscat_PS_ServerCache;
		}
	}

	public static ULSCat msoulscat_OSRV_General
	{
		get
		{
			if (_msoulscat_OSRV_General == null)
			{
				_msoulscat_OSRV_General = new ULSCat(186740770u);
			}
			return _msoulscat_OSRV_General;
		}
	}

	public static ULSCat msoulscat_WSS_Database
	{
		get
		{
			if (_msoulscat_WSS_Database == null)
			{
				_msoulscat_WSS_Database = new ULSCat(186740771u);
			}
			return _msoulscat_WSS_Database;
		}
	}

	public static ULSCat msoulscat_OSRV_SharedServices
	{
		get
		{
			if (_msoulscat_OSRV_SharedServices == null)
			{
				_msoulscat_OSRV_SharedServices = new ULSCat(186740772u);
			}
			return _msoulscat_OSRV_SharedServices;
		}
	}

	public static ULSCat msoulscat_PS_OData
	{
		get
		{
			if (_msoulscat_PS_OData == null)
			{
				_msoulscat_PS_OData = new ULSCat(186740773u);
			}
			return _msoulscat_PS_OData;
		}
	}

	public static ULSCat msoulscat_PS_ProjectCalcService
	{
		get
		{
			if (_msoulscat_PS_ProjectCalcService == null)
			{
				_msoulscat_PS_ProjectCalcService = new ULSCat(186740774u);
			}
			return _msoulscat_PS_ProjectCalcService;
		}
	}

	public static ULSCat msoulscat_WorkManagementService
	{
		get
		{
			if (_msoulscat_WorkManagementService == null)
			{
				_msoulscat_WorkManagementService = new ULSCat(186740775u);
			}
			return _msoulscat_WorkManagementService;
		}
	}

	public static ULSCat msoulscat_PS_Database
	{
		get
		{
			if (_msoulscat_PS_Database == null)
			{
				_msoulscat_PS_Database = new ULSCat(186740776u);
			}
			return _msoulscat_PS_Database;
		}
	}

	public static ULSCat msoulscat_PS_Database_SQLBatch
	{
		get
		{
			if (_msoulscat_PS_Database_SQLBatch == null)
			{
				_msoulscat_PS_Database_SQLBatch = new ULSCat(186740777u);
			}
			return _msoulscat_PS_Database_SQLBatch;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerTimeline
	{
		get
		{
			if (_msoulscat_PS_ProjectServerTimeline == null)
			{
				_msoulscat_PS_ProjectServerTimeline = new ULSCat(186740778u);
			}
			return _msoulscat_PS_ProjectServerTimeline;
		}
	}

	public static ULSCat msoulscat_PS_InProcessServiceHost
	{
		get
		{
			if (_msoulscat_PS_InProcessServiceHost == null)
			{
				_msoulscat_PS_InProcessServiceHost = new ULSCat(186740779u);
			}
			return _msoulscat_PS_InProcessServiceHost;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerUpgrade
	{
		get
		{
			if (_msoulscat_PS_ProjectServerUpgrade == null)
			{
				_msoulscat_PS_ProjectServerUpgrade = new ULSCat(186740780u);
			}
			return _msoulscat_PS_ProjectServerUpgrade;
		}
	}

	public static ULSCat msoulscat_PS_ProjectCalcServiceNative
	{
		get
		{
			if (_msoulscat_PS_ProjectCalcServiceNative == null)
			{
				_msoulscat_PS_ProjectCalcServiceNative = new ULSCat(186740781u);
			}
			return _msoulscat_PS_ProjectCalcServiceNative;
		}
	}

	public static ULSCat msoulscat_PS_QueueJobHandler
	{
		get
		{
			if (_msoulscat_PS_QueueJobHandler == null)
			{
				_msoulscat_PS_QueueJobHandler = new ULSCat(186740782u);
			}
			return _msoulscat_PS_QueueJobHandler;
		}
	}

	public static ULSCat msoulscat_PS_BackendCommunication
	{
		get
		{
			if (_msoulscat_PS_BackendCommunication == null)
			{
				_msoulscat_PS_BackendCommunication = new ULSCat(186740783u);
			}
			return _msoulscat_PS_BackendCommunication;
		}
	}

	public static ULSCat msoulscat_PS_ProjectServerAnalytics
	{
		get
		{
			if (_msoulscat_PS_ProjectServerAnalytics == null)
			{
				_msoulscat_PS_ProjectServerAnalytics = new ULSCat(186740784u);
			}
			return _msoulscat_PS_ProjectServerAnalytics;
		}
	}

	public static ULSCat msoulscat_PS_Engagements
	{
		get
		{
			if (_msoulscat_PS_Engagements == null)
			{
				_msoulscat_PS_Engagements = new ULSCat(186740785u);
			}
			return _msoulscat_PS_Engagements;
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

	private ULSCat(uint value)
		: base(value)
	{
	}
}
