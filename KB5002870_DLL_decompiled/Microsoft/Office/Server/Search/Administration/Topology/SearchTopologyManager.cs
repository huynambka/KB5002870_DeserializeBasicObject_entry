using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.GenerationController;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTopologyManager : ISearchTopologyManager
{
	private string systemName;

	public IPersistenceLayer Storage { get; private set; }

	public ApplicationAdminLayer Admin { get; private set; }

	public ICollection<SearchTopology> Topologies => Storage.LoadAllTopologies();

	public SearchTopology ActiveTopology => GetActiveTopology();

	public SearchTopology ActiveDefaultTopology => Storage.GetActiveTopology();

	public IEnumerable<SearchTopology> ActiveTopologies => GetActiveTopologies();

	public SearchServiceApplication SearchApplication { get; private set; }

	public IInternalSearchServiceApplication InternalSearchApplication { get; private set; }

	public ISearchServiceApplicationAccessor SearchApplicationAccessor { get; private set; }

	public AbstractSystemClient SystemManager
	{
		get
		{
			if (Admin.SystemManager == null && !Admin.Reconnect())
			{
				throw new InvalidOperationException("Unable to connect to the system manager");
			}
			ULS.SendTraceTag(17040840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Returning SystemClient for constellation {0} from TopologyManager", systemName);
			return (AbstractSystemClient)(object)Admin.SystemManager;
		}
	}

	public SearchApi SettingsSearchApi => SearchApplication.SettingsSearchApi;

	public string SearchAdminDatabaseConnectionString => SearchApplication.SearchAdminDatabaseConnectionString;

	public bool IsAnyTopologyActivationInProgress
	{
		get
		{
			if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
			{
				return Storage.GetActiveTopologies().Any(delegate(SearchTopology x)
				{
					SearchTopologyOperation searchTopologyOperation = SearchTopologyOperationsQueue.GetInstance(SearchApplication, x.ConstellationName).PeekOperation();
					return searchTopologyOperation != null && searchTopologyOperation.OperationType == JobOperationType.TopologyActivation;
				});
			}
			return (SPPersistedObject)(object)GetActivationJob(SearchTopologyActivationJobDefinition.GetJobName(SearchApplication)) != (SPPersistedObject)null;
		}
	}

	public bool IsRemoveAllNodesInProgress => IsRemoveAllNodesInProgressInner();

	public IDbSession SqlSession => new FailoverSqlSession(SearchApplication.SearchAdminDatabase.SqlSession);

	public string SystemName => systemName ?? (systemName = SearchTopologyUtils.GenerateSystemName(SearchApplication.ApplicationName));

	public string ConstellationNameForRemoveAllNodesInProgress
	{
		get
		{
			if (IsRemoveAllNodesInProgress)
			{
				SearchTopology searchTopology = Storage.GetActiveTopologies().Find((SearchTopology x) => (SPPersistedObject)(object)SearchTopologyRemoveAllNodesJobDefinition.GetJob(x.ConstellationName) != (SPPersistedObject)null);
				if (searchTopology != null)
				{
					return searchTopology.ConstellationName;
				}
			}
			return null;
		}
	}

	public bool IsTopologyActivationInProgress(string constellationName)
	{
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			SearchTopologyOperation searchTopologyOperation = SearchTopologyOperationsQueue.GetInstance(SearchApplication, constellationName).PeekOperation();
			if (searchTopologyOperation != null)
			{
				return searchTopologyOperation.OperationType == JobOperationType.TopologyActivation;
			}
			return false;
		}
		return (SPPersistedObject)(object)GetActivationJob(SearchTopologyActivationJobDefinition.GetJobName(SearchApplication)) != (SPPersistedObject)null;
	}

	public bool IsSearchTopologyOperationFinished(Guid operationId, string constellationName)
	{
		ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(SearchApplication, constellationName);
		bool flag = instance.GetOperation(operationId) == null;
		ULS.SendTraceTag(20739152u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "IsSearchTopologyOperationFinished. Operation finished = {0}. Total number of operations {1} in the queue", flag, instance.Count);
		return flag;
	}

	public IIndexControllerManagementAgent GetIndexControllerManagementAgent(string adminAgentName)
	{
		return SystemManager.GetManagementAgentClient<IIndexControllerManagementAgent>(SystemManager.NodeName, adminAgentName);
	}

	public IIndexClusterManagementAgent GetIndexClusterManagementAgent(string adminAgentName)
	{
		return SystemManager.GetManagementAgentClient<IIndexClusterManagementAgent>(SystemManager.NodeName, adminAgentName);
	}

	public IGenerationControllerAgent GetGenerationControllerAgent()
	{
		return SystemManager.GetManagementAgentClient<IGenerationControllerAgent>(SystemManager.NodeName, SystemManager.NodeName + ".GenerationController");
	}

	public SystemClient GetSystemClient()
	{
		return SearchApplication.GetSystemClient();
	}

	public SystemClient GetSystemClient(string constellationName)
	{
		return Admin.GetSystemClient(constellationName);
	}

	public bool IsRollbackPending(string constellationName)
	{
		return SearchSynchronizationProxy.GetInstance(SearchApplication, constellationName).ActivationFailurePoint != SearchTopologyActivationMarkers.None;
	}

	public SearchTopologyManager(SearchServiceApplication ssa)
	{
		SearchApplication = ssa;
		InternalSearchApplication = ssa;
		SearchApplicationAccessor = new SearchServiceApplicationAccessor(ssa);
		Admin = new ApplicationAdminLayer(this);
		Storage = new PersistenceLayer(this);
	}

	public ISearchTopology Create()
	{
		return Create(ConstellationTypes.Full);
	}

	public ISearchTopology Create(ConstellationTypes constellationType)
	{
		return Create(constellationType, activate: false);
	}

	public ISearchTopology Create(ConstellationTypes constellationType, bool activate)
	{
		SearchTopology searchTopology = new SearchTopology(this, constellationType);
		if (activate)
		{
			searchTopology.State = SearchTopologyState.Active;
			Storage.StoreTopology(searchTopology);
		}
		else
		{
			searchTopology.StoreWithoutSkuValidation();
		}
		return searchTopology;
	}

	public ISearchTopology Create(ISearchTopology existing)
	{
		ISearchTopology searchTopology = ((SearchTopology)existing).CloneWithoutSkuValidation();
		((SearchTopology)searchTopology).StoreWithoutSkuValidation();
		return searchTopology;
	}

	public ISearchTopology CreateDefaultTopology(string serverName)
	{
		SearchTopology searchTopology = new SearchTopology(this, ConstellationTypes.Full);
		AdminComponent component = new AdminComponent(serverName);
		searchTopology.AddComponentWithoutSkuValidation(component);
		ContentProcessingComponent component2 = new ContentProcessingComponent(serverName);
		searchTopology.AddComponentWithoutSkuValidation(component2);
		QueryProcessingComponent component3 = new QueryProcessingComponent(serverName);
		searchTopology.AddComponentWithoutSkuValidation(component3);
		IndexComponent component4 = new IndexComponent(serverName, 0u);
		searchTopology.AddComponentWithoutSkuValidation(component4);
		AnalyticsProcessingComponent component5 = new AnalyticsProcessingComponent(serverName);
		searchTopology.AddComponentWithoutSkuValidation(component5);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady))
		{
			ULS.SendTraceTag(25179296u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skip deploying CrawlComponent because flight CrawlWCSReady is enabled");
		}
		else
		{
			CrawlComponent component6 = new CrawlComponent(serverName);
			searchTopology.AddComponentWithoutSkuValidation(component6);
		}
		searchTopology.StoreWithoutSkuValidation();
		return searchTopology;
	}

	public SearchTopology GetTopology(Guid topologyId)
	{
		return Storage.LoadTopology(topologyId);
	}

	public SearchTopology GetActiveTopology(string constellationName)
	{
		List<SearchTopology> activeTopologies = Storage.GetActiveTopologies();
		foreach (SearchTopology item in activeTopologies)
		{
			if (item.ConstellationName == constellationName)
			{
				return item;
			}
		}
		return null;
	}

	private SearchTopology GetActiveTopology()
	{
		return GetActiveTopology(SearchTopologyUtils.GenerateSystemName(SearchApplication.ApplicationName));
	}

	private List<SearchTopology> GetActiveTopologies()
	{
		return Storage.GetActiveTopologies();
	}

	private bool IsRemoveAllNodesInProgressInner()
	{
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			return Storage.GetActiveTopologies().Exists(delegate(SearchTopology x)
			{
				SearchTopologyOperation searchTopologyOperation = SearchTopologyOperationsQueue.GetInstance(SearchApplication, x.ConstellationName).PeekOperation();
				return searchTopologyOperation != null && searchTopologyOperation.OperationType == JobOperationType.TopologyRemoveAllNodes;
			});
		}
		return Storage.GetActiveTopologies().Exists((SearchTopology x) => (SPPersistedObject)(object)SearchTopologyRemoveAllNodesJobDefinition.GetJob(x.ConstellationName) != (SPPersistedObject)null);
	}

	public void Activate(ISearchTopology topology)
	{
		((SearchTopology)topology).ActivateSilently();
	}

	public IEnumerable<ISearchTopologyHandler> CreateTopologyHandlers(SearchTopology searchTopology)
	{
		ULS.SendTraceTag(17040841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating Topology Handlers for Topology: {0}", searchTopology);
		if (searchTopology == null)
		{
			ULS.SendTraceTag(17040842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchTopology is NULL!!");
		}
		List<ISearchTopologyHandler> list = new List<ISearchTopologyHandler>();
		list.Add(new AdminTopologyHandler(this, searchTopology));
		list.Add(new QueryProcessingTopologyHandler(this, searchTopology));
		list.Add(new ContentProcessingTopologyHandler(this, searchTopology));
		List<ISearchTopologyHandler> list2 = list;
		if (searchTopology.ConstellationType == ConstellationTypes.Full)
		{
			list2.Add(new AnalyticsProcessingTopologyHandler(this, searchTopology));
			list2.Add(new CrawlTopologyHandler(this, searchTopology));
		}
		list2.Add(new IndexTopologyHandler(this, SearchTopology.GetSettings(SearchApplicationAccessor, searchTopology), searchTopology));
		return list2;
	}

	public static SearchTopologyActivationJobDefinition GetActivationJob(string jobName)
	{
		SearchTopologyActivationJobDefinition searchTopologyActivationJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SearchService.Service).JobDefinitions).GetValue<SearchTopologyActivationJobDefinition>(jobName);
		if ((SPPersistedObject)(object)searchTopologyActivationJobDefinition != (SPPersistedObject)null)
		{
			searchTopologyActivationJobDefinition = ((SPPersistedObject)searchTopologyActivationJobDefinition).Clone() as SearchTopologyActivationJobDefinition;
		}
		return searchTopologyActivationJobDefinition;
	}

	public static SearchTopologyActivationJobDefinition GetActivationJob(SearchServiceApplication SearchApplication)
	{
		string jobName = SearchTopologyActivationJobDefinition.GetJobName(SearchApplication);
		return GetActivationJob(jobName);
	}

	public static void KillActivationJob(string jobName)
	{
		SearchTopologyActivationJobDefinition activationJob = GetActivationJob(jobName);
		if ((SPPersistedObject)(object)activationJob == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(17319515u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology activation job was not running");
			return;
		}
		ULS.SendTraceTag(17319516u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology activation is in progress. Forcefully killing the search topology activation timer job");
		activationJob.DeleteJob();
	}

	public static void KillSearchTopologyMainJob(SearchServiceApplication application, string constellationName)
	{
		SearchTopologyMainJobDefinition existingJob = SearchTopologyMainJobDefinition.GetExistingJob(application, constellationName);
		if ((SPPersistedObject)(object)existingJob != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(20739153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} is in progress. Forcefully killing the job.", ((SPJobDefinition)existingJob).Title);
			existingJob.DeleteJob();
		}
		else
		{
			ULS.SendTraceTag(20739154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Main job for ({0}) was not running", constellationName);
		}
	}

	public static void DeleteTopologyQueue(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		SearchTopologyOperationsQueue searchTopologyOperationsQueue = SearchTopologyOperationsQueue.GetInstance(searchServiceApplication, constellationName) as SearchTopologyOperationsQueue;
		if ((SPPersistedObject)(object)searchTopologyOperationsQueue != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(20739155u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting {0} object", searchTopologyOperationsQueue.QueueName);
			((SPPersistedObject)(object)searchTopologyOperationsQueue).DeleteExistingObject();
		}
		else
		{
			ULS.SendTraceTag(20739156u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "DeleteTopologyQueue: Queue object for constellationName {0} was not found", constellationName);
		}
	}

	public static void DeleteAllMainJobDataObjects(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		List<JobOperationType> list = new List<JobOperationType>();
		list.Add(JobOperationType.TopologyActivation);
		list.Add(JobOperationType.TopologyRemoveAllNodes);
		list.Add(JobOperationType.TopologySynchronization);
		List<JobOperationType> list2 = list;
		list2.ForEach(delegate(JobOperationType operation)
		{
			SearchTopologyMainJobData instance = SearchTopologyMainJobData.GetInstance(searchServiceApplication, operation, constellationName);
			if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(20739157u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting {0} object", ((SPPersistedObject)instance).Name);
				((SPPersistedObject)(object)instance).DeleteExistingObject();
			}
			else
			{
				ULS.SendTraceTag(20739158u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "DeleteAllMainJobDataObjects: Object for constellationName {0} was not found", constellationName);
			}
		});
	}

	public void DeactivateTopology(SearchTopology topology)
	{
		if (topology == null)
		{
			ULS.SendTraceTag(17319517u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Given topology was null. Can't deactivate.");
			return;
		}
		ULS.SendTraceTag(17319518u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting topology [name={0}] to Inactive.", topology.ConstellationName);
		topology.State = SearchTopologyState.Inactive;
		Storage.StoreTopology(topology);
	}

	public void SetTopologyState(SearchTopology previousTopology, SearchTopology activatingTopology, SearchTopologyStateActions action)
	{
		if (previousTopology != null)
		{
			switch (action)
			{
			case SearchTopologyStateActions.Success:
				activatingTopology.State = SearchTopologyState.Active;
				previousTopology.State = SearchTopologyState.Inactive;
				break;
			case SearchTopologyStateActions.Transition:
				activatingTopology.State = SearchTopologyState.Activating;
				previousTopology.State = SearchTopologyState.Deactivating;
				break;
			case SearchTopologyStateActions.Revert:
				activatingTopology.State = SearchTopologyState.Inactive;
				previousTopology.State = SearchTopologyState.Active;
				break;
			}
			Storage.StoreTopology(activatingTopology);
			Storage.StoreTopology(previousTopology);
		}
		else
		{
			switch (action)
			{
			case SearchTopologyStateActions.Success:
				activatingTopology.State = SearchTopologyState.Active;
				break;
			case SearchTopologyStateActions.Transition:
				activatingTopology.State = SearchTopologyState.Activating;
				break;
			case SearchTopologyStateActions.Revert:
				activatingTopology.State = SearchTopologyState.Inactive;
				break;
			}
			Storage.StoreTopology(activatingTopology);
		}
	}

	public void Reconnect()
	{
		if (!Admin.Reconnect())
		{
			throw new InvalidOperationException("Unable to connect to the system manager");
		}
	}
}
