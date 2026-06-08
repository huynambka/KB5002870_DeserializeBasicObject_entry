using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Monitoring;
using Microsoft.Ceres.Monitoring.SearchTopology;
using Microsoft.Ceres.Monitoring.SearchTopology.Log;
using Microsoft.Ceres.Monitoring.SearchTopology.Reliability;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Fast.DescriptiveMonitoring.Events;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyDescriptiveMonitoringUtil
{
	private static SearchTopologyMonitoringContext instance;

	private static object syncRoot = new object();

	private static int counter = 0;

	private static readonly string MonitoringAccount = "FastSpo";

	private static Dictionary<SearchAdminUtils.SearchApplicationPauseReason, string> SAPRStringDict = new Dictionary<SearchAdminUtils.SearchApplicationPauseReason, string>
	{
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_CRAWL_TOPOLOGY_CHANGE,
			"CrawlTopologyChange"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE,
			"BackupResore"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_VSS_BACKUP,
			"VSSBackup"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_QUERY_SERVER_UNAVAILABLE,
			"QServerUnavailable"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_REFACTORING,
			"Refactoring"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPS_PAUSE_FOR_LINK_REFACTORING,
			"LinkRefactoring"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST,
			"ExternalRequest"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_RESET,
			"IndexReset"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_REPARTITIONING,
			"IndexRepartitioning"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_SEARCH_SETTINGS_TOPOLOGY_CHANGE,
			"SSTopologyChange"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE,
			"StandbyMode"
		},
		{
			SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_ALL_REASONS,
			"AllReasons"
		}
	};

	internal static readonly string ActivationInProgress = "ActivationInProgress";

	internal static readonly string ActivationCompleted = "ActivationCompleted";

	internal static readonly string ConstellationNamesDiffer = "ConstellationNamesDiffer";

	internal static readonly string IndexRedistributeDataCommitReady = "IndexRedistributeDataCommitReady";

	internal static readonly string IsNull = "IsNull";

	internal static readonly string NoChange = "NoChange";

	internal static readonly string NoComponents = "NoComponents";

	internal static readonly string NotActive = "NotActive";

	internal static readonly string RollbackInfoCleared = "RollbackInfoCleared";

	internal static readonly string SearchServiceInstance = "SearchServiceInstance";

	internal static readonly string SearchTopologyActivationInfoMissing = "SearchTopologyActivationInfoMissing";

	internal static readonly string SynchronizeActivate = "SynchronizeActivate";

	internal static readonly string SynchronizeApplication = "SynchronizeApplication";

	internal static readonly string SynchronizeCleanupOrphanNode = "SynchronizeCleanupOrphanNode";

	internal static readonly string SynchronizeCrawlstore = "SynchronizeCrawlstore";

	internal static readonly string SynchronizeRollback = "SynchronizeRollback";

	internal static readonly string SystemClientOffline = "SystemClientOffline";

	internal static readonly string UnexpectedNumberOfFullConstellations = "UnexpectedNumberOfFullConstellations";

	internal static SearchTopologyMonitoringContext Instance
	{
		get
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Expected O, but got Unknown
			lock (syncRoot)
			{
				if (instance == null)
				{
					try
					{
						SPFarm local = SPFarm.Local;
						string text = ((SPPersistedObject)local).Properties["FarmLabel"] as string;
						int value = local.InitializationSettings.GetValue<int>("GridFarmId");
						string text2 = null;
						if (!string.IsNullOrEmpty(text) && text.EndsWith("_FederatedSearch"))
						{
							text2 = text.Substring(0, text.Length - "_FederatedSearch".Length);
						}
						if (SearchAdminUtils.IsSpo() && text2 != null && value > 0)
						{
							KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[2]
							{
								new KeyValuePair<string, string>("FarmLabel", text),
								new KeyValuePair<string, string>("FarmId", value.ToString())
							};
							CeresMonitoringConfig val = new CeresMonitoringConfig(MonitoringAccount, text2, Environment.MachineName.Substring(0, 3), Environment.MachineName, array);
							CeresMonitoringContextFactory.Init(val);
						}
						ULS.SendTraceTag(20043854u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTopology monitoring context created: {0}", ++counter);
						instance = CeresMonitoringContextFactory.GetContext<SearchTopologyMonitoringContext>();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20043855u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Caught exception while initializing SearchTopology monitoring context. Message: {0}. Trace: {1}", ex.Message, ex.StackTrace);
						throw;
					}
				}
			}
			return instance;
		}
	}

	internal static BootstrapReliabilityScenario SSAPauseScenario => ((CeresMonitoringContextBase<SearchTopologyReliabilityCategory>)(object)Instance).Reliability.SSAPauseScenario;

	internal static BootstrapReliabilityScenario SSAResumeScenario => ((CeresMonitoringContextBase<SearchTopologyReliabilityCategory>)(object)Instance).Reliability.SSAResumeScenario;

	private SearchTopologyDescriptiveMonitoringUtil()
	{
	}

	internal static BootstrapReliabilityScenario GetActivateScenario()
	{
		return ((CeresMonitoringContextBase<SearchTopologyReliabilityCategory>)(object)Instance).Reliability.ActivateConstellationScenario;
	}

	internal static BootstrapReliabilityScenario GetRollbackScenario()
	{
		return ((CeresMonitoringContextBase<SearchTopologyReliabilityCategory>)(object)Instance).Reliability.RollbackConstellationScenario;
	}

	internal static BootstrapReliabilityScenario GetSynchronizeScenario()
	{
		return ((CeresMonitoringContextBase<SearchTopologyReliabilityCategory>)(object)Instance).Reliability.SynchronizeConstellationScenario;
	}

	internal static SearchTopologyEvent CreateSearchTopologyEvent(SearchTopology searchTopology, int ssaState = 0, int appState = 0, string correlationId = null, SearchServiceInstance ssi = null)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		return new SearchTopologyEvent((searchTopology == null) ? "unknown" : searchTopology.ConstellationName, (int)(searchTopology?.ConstellationType ?? ConstellationTypes.Full), (int)(searchTopology?.State ?? SearchTopologyState.Inactive), ssaState, appState, correlationId, ((SPPersistedObject)(object)ssi == (SPPersistedObject)null) ? "unknown" : ((SPPersistedObject)ssi).Name, (!((SPPersistedObject)(object)ssi == (SPPersistedObject)null)) ? ((int)((SPPersistedObject)ssi).Status) : 0);
	}

	internal static void Success(BootstrapReliabilityMonitor monitor, SearchTopologyEvent searchTopologyMonitorEvent, SearchTopology searchTopology = null, int ssaState = 0, int appState = 0, SearchServiceInstance ssi = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		searchTopologyMonitorEvent.ConstellationStateEnd = (int)(searchTopology?.State ?? SearchTopologyState.Inactive);
		searchTopologyMonitorEvent.SSAStateEnd = ssaState;
		searchTopologyMonitorEvent.AppStateEnd = appState;
		searchTopologyMonitorEvent.NodeStatusEnd = ((!((SPPersistedObject)(object)ssi == (SPPersistedObject)null)) ? ((int)((SPPersistedObject)ssi).Status) : 0);
		((EventEmitter<SearchTopologyEvent>)(object)instance.SearchTopologyLog).EmitEvent(searchTopologyMonitorEvent);
		monitor.Success((string)null);
	}

	internal static void UnexpectedFailure(BootstrapReliabilityMonitor monitor, SearchTopologyEvent searchTopologyMonitorEvent, string error, SearchTopology searchTopology = null, int ssaState = 0, int appState = 0, SearchServiceInstance ssi = null, string errorMessage = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		searchTopologyMonitorEvent.ConstellationStateEnd = (int)(searchTopology?.State ?? SearchTopologyState.Inactive);
		searchTopologyMonitorEvent.SSAStateEnd = ssaState;
		searchTopologyMonitorEvent.AppStateEnd = appState;
		searchTopologyMonitorEvent.NodeStatusEnd = ((!((SPPersistedObject)(object)ssi == (SPPersistedObject)null)) ? ((int)((SPPersistedObject)ssi).Status) : 0);
		searchTopologyMonitorEvent.Error = error;
		searchTopologyMonitorEvent.ErrorMessage = errorMessage;
		((EventEmitter<SearchTopologyEvent>)(object)instance.SearchTopologyLog).EmitEvent(searchTopologyMonitorEvent);
		monitor.UnexpectedFailure(error);
	}

	internal static void SetActivationResult(ISearchTopologyManager manager, BootstrapReliabilityMonitor monitor, string successMessage)
	{
		int num = manager.ActiveTopologies.Where((SearchTopology topology) => topology.ConstellationType.Equals(ConstellationTypes.Full)).Count();
		if (num == 1)
		{
			monitor.Success(successMessage);
		}
		else
		{
			monitor.UnexpectedFailure(UnexpectedNumberOfFullConstellations);
		}
	}

	internal static string TranslateSAPR(SearchAdminUtils.SearchApplicationPauseReason sapr)
	{
		string value = "";
		if (SAPRStringDict.TryGetValue(sapr, out value))
		{
			return value;
		}
		return "UnknownPauseReason";
	}
}
