using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Clustering;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.SystemManager;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;
using Microsoft.Ceres.SearchCore.Services.GenerationController;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTopology : ISearchTopology
{
	internal delegate List<Component> ComponentValueProviderDelegate(Guid topologyId);

	private class FINComponent
	{
		public string Name { get; private set; }

		public bool IsPrimary { get; private set; }

		public FINComponent(string name, bool isPrimary)
		{
			Name = name;
			IsPrimary = isPrimary;
		}
	}

	private class IndexPartition : List<FINComponent>
	{
		public uint Partition { get; private set; }

		public IndexPartition(uint partition)
		{
			Partition = partition;
		}

		public FINComponent GetPrimary()
		{
			return this.FirstOrDefault((FINComponent i) => i.IsPrimary);
		}

		public override string ToString()
		{
			List<FINComponent> list = this.ToList();
			string text = "";
			foreach (FINComponent item in list)
			{
				string text2 = text;
				text = text2 + "[" + item.Name + (item.IsPrimary ? ",PRIMARY" : "") + "]";
			}
			return text;
		}
	}

	private class IndexSystem : SortedDictionary<uint, IndexPartition>
	{
		private IndexPartition unknownPartition = new IndexPartition(0u);

		public IndexPartition UnknownPartition => unknownPartition;

		private void AddIndexComponent(uint partitionOrdinal, string name, bool isPrimary)
		{
			if (!TryGetValue(partitionOrdinal, out var value))
			{
				value = new IndexPartition(partitionOrdinal);
				Add(partitionOrdinal, value);
			}
			value.Add(new FINComponent(name, isPrimary));
		}

		private void AddUnknownIndexComponent(string name, bool isPrimary)
		{
			UnknownPartition.Add(new FINComponent(name, isPrimary));
		}

		public static IndexSystem Build(SystemClient systemClient)
		{
			IndexSystem indexSystem = new IndexSystem();
			try
			{
				IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
				IEnumerable<HealthCheckInfo> enumerable = managementAgentClient.SystemInfo();
				foreach (HealthCheckInfo item in enumerable)
				{
					if (item.Name.StartsWith("IndexComponent"))
					{
						bool isPrimary = false;
						if (item.Details.TryGetValue("Primary", out var value))
						{
							isPrimary = value.Equals("True");
						}
						if (TryGetIndexComponentPartition(item.Details, out var partition))
						{
							indexSystem.AddIndexComponent(partition, item.Name, isPrimary);
							continue;
						}
						indexSystem.AddUnknownIndexComponent(item.Name, isPrimary);
						DumpIndexComponentDetails(item.Name, item.Details);
					}
				}
				return indexSystem;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(33817222u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed in GetIndexSystem");
				throw;
			}
		}

		public void Dump()
		{
			try
			{
				using (Enumerator enumerator = GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<uint, IndexPartition> current = enumerator.Current;
						ULS.SendTraceTag(33817223u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Partition " + current.Key + ": " + current.Value);
					}
				}
				if (unknownPartition.Any())
				{
					ULS.SendTraceTag(33817224u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Partition Unknown: " + unknownPartition);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(33817225u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed in IndexSystem.Dump(). Swallowing exception");
			}
		}
	}

	internal static readonly Guid LazyLoadingKillSwitch = new Guid("02c4ebe2-ffc5-4c0e-8c6a-f683ed1456e2");

	internal static readonly Guid TolerateOrphanKillSwitch = new Guid("be4a7874-6f18-4222-b161-2415141e76f7");

	private Uri systemManagerLocation;

	private string constellationName;

	private ComponentValueProviderDelegate componentValueProvider;

	private bool isComponentListCached;

	private List<Component> componentList = new List<Component>();

	private ITopologyConfiguration settings;

	private readonly ISearchTopologyManager manager;

	private ISearchTopologyActivationInfo activationInfo;

	private IRepartitionInfo repartInfo;

	internal static readonly object StaticMutex = new object();

	public Guid TopologyId { get; internal set; }

	public DateTime CreationDate { get; internal set; }

	public Uri SystemManagerLocation
	{
		get
		{
			Lease val = ((!SPKillSwitch.IsActivated(LeasePersistenceLayser.LeaseOutageKillSwitch, "2016-09-01", "FASTSFX_LeaseOutage")) ? LeasePersistenceLayser.GetCurrentLeaseFailoverSession(manager.SearchApplication.SearchAdminDatabase.FailoverSqlSession, "SystemManager", ConstellationName) : LeasePersistenceLayser.GetCurrentLease(manager.SearchApplication.SearchAdminDatabase.SqlSession, "SystemManager", ConstellationName));
			if (val == null)
			{
				ULS.SendTraceTag(17129699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Lease null for constellation {0}, returning previous SystemManagerLocation", ConstellationName);
				return systemManagerLocation;
			}
			string uriString = val.MemberName.Replace("Services/InvokerService", "Management");
			systemManagerLocation = new Uri(uriString);
			ULS.SendTraceTag(17129728u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SystemManagerLocation {0} for constellation {1}", systemManagerLocation, ConstellationName);
			return systemManagerLocation;
		}
	}

	public string ConstellationName
	{
		get
		{
			return constellationName;
		}
		set
		{
			constellationName = value ?? manager.SystemName;
		}
	}

	public ConstellationTypes ConstellationType { get; internal set; }

	internal List<Component> Components
	{
		get
		{
			lock (componentList)
			{
				if (TopologyId != default(Guid) && componentValueProvider != null && !isComponentListCached)
				{
					ULS.SendTraceTag(19416906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LazyLoading components for topology id={0}", TopologyId);
					componentList.AddRange(componentValueProvider(TopologyId));
					isComponentListCached = true;
				}
			}
			return componentList;
		}
		set
		{
			lock (componentList)
			{
				componentList = value;
				isComponentListCached = true;
			}
		}
	}

	internal ITenantDatabaseRepository TenantDatabaseRepository { get; set; }

	internal ITopologyConfiguration Settings
	{
		get
		{
			if (settings == null)
			{
				settings = GetSettings(manager.SearchApplicationAccessor, this);
			}
			return settings;
		}
		set
		{
			settings = value;
		}
	}

	public bool QueryGraph
	{
		get
		{
			if (manager.SearchApplicationAccessor.QueryGraph)
			{
				return ConstellationType == ConstellationTypes.Full;
			}
			return false;
		}
		set
		{
			if (ConstellationType != ConstellationTypes.Full)
			{
				throw new UnsupportedFeatureException("QueryGraph is not supported in non-Full constellations.");
			}
			if (SearchAdminUtils.IsSpo())
			{
				manager.SearchApplicationAccessor.QueryGraph = value;
				return;
			}
			throw new UnsupportedFeatureException("QueryGraph is not supported in on-prem configuration.");
		}
	}

	public List<string> ExcludedOperationsHosts
	{
		get
		{
			SearchServiceApplication searchApplication = manager.SearchApplication;
			ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(searchApplication, ConstellationName);
			return instance.ExcludedHosts;
		}
	}

	public SearchTopologyState State { get; internal set; }

	public int ComponentCount => Components.Count;

	internal SearchTopology(ISearchTopologyManager manager)
		: this(manager, ConstellationTypes.Full)
	{
		ULS.SendTraceTag(16807894u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[ConstellationName] Using SearchTopology constructor without constellationType for systemName={0}", manager.SystemName);
	}

	internal SearchTopology(ISearchTopologyManager manager, ConstellationTypes constellationType)
	{
		this.manager = manager;
		CreationDate = DateTime.Now;
		State = SearchTopologyState.Inactive;
		ConstellationType = constellationType;
		ConstellationName = DetermineConstellationName(constellationType);
	}

	internal SearchTopology(ISearchTopologyManager manager, ConstellationTypes constellationType, ComponentValueProviderDelegate componentValueProvider)
		: this(manager, constellationType)
	{
		this.componentValueProvider = componentValueProvider;
	}

	internal SearchTopology(ISearchTopologyManager manager, ConstellationTypes constellationType, ComponentValueProviderDelegate componentValueProvider, Guid topologyId, string constellationName, DateTime creationDate, SearchTopologyState state)
	{
		this.manager = manager;
		this.componentValueProvider = componentValueProvider;
		TopologyId = topologyId;
		ConstellationType = constellationType;
		ConstellationName = constellationName;
		CreationDate = creationDate;
		State = state;
	}

	internal string DetermineConstellationName(ConstellationTypes constellationType)
	{
		if (constellationType == ConstellationTypes.Full)
		{
			return manager.SystemName;
		}
		List<string> allConstellationNamesInFarm = GetAllConstellationNamesInFarm();
		for (int i = 0; i < 10; i++)
		{
			string text = SearchTopologyUtils.GenerateSystemName(Guid.NewGuid().ToString());
			text = "i" + text.Substring(1);
			if (!allConstellationNamesInFarm.Contains(text))
			{
				return text;
			}
			ULS.SendTraceTag(9279425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Constellation name {0} is already used for a Search topology, retrying", text);
		}
		ULS.SendTraceTag(9279426u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to create unique constellation name for Index topology");
		throw new InvalidOperationException("Failed to create unique constellation name for Index topology");
	}

	private List<string> GetAllConstellationNamesInFarm()
	{
		SearchService service = SearchService.GetService(((SPPersistedObject)manager.SearchApplication).Farm);
		List<string> list = new List<string>();
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Failed to locate Search Service in Farm");
		}
		foreach (SearchServiceApplication searchServiceApplication in service.SearchServiceApplications)
		{
			List<string> list2 = searchServiceApplication.SearchTopologyManager.Storage.LoadAllConstellationNames();
			CollectionUtils.AddAll<string, string>((ICollection<string>)list, (IEnumerable<string>)list2);
		}
		return list;
	}

	public void Delete()
	{
		RefreshState();
		ValidateSku();
		DeleteWithoutSkuValidation();
	}

	internal void DeleteWithoutSkuValidation()
	{
		ThrowIfTopologyInNotModifiableState();
		StoreWithoutSkuValidation();
		manager.Storage.DeleteTopology(this);
	}

	[Obsolete("Avoid calling this method.")]
	public void Synchronize()
	{
		ULS.SendTraceTag(1664332u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Synchronizing Search Topology with constellation {0} for application '{1}' with active topology '{2}'", ConstellationName, ((SPPersistedObject)manager.SearchApplication).DisplayName, this);
		ULS.SendTraceTag(1861538u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Search Topology Synchronize - Trying to acquire lock [SearchTopology.StaticMutex]");
		lock (StaticMutex)
		{
			ULS.SendTraceTag(1861539u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Search Topology Synchronize - Got the lock [SearchTopology.StaticMutex]");
			RefreshState();
			if (State != SearchTopologyState.Active)
			{
				ULS.SendMappedEventTag(3437967u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologySynchronizeFailed, new object[3]
				{
					TopologyId.ToString(),
					((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
					"Cannot synchronize non-activated topology."
				});
				throw new InvalidOperationException("Cannot synchronize non-activated topology.");
			}
			ActivateComponents(null);
		}
		ULS.SendTraceTag(1861568u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Search Topology Synchronize - Released the lock [SearchTopology.StaticMutex]");
	}

	public void Activate()
	{
		RefreshState();
		ValidateSku();
		ThrowIfSearchServiceApplicationIsPaused();
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			RequestAndWaitForActivation();
		}
		else
		{
			ActivateSilently();
		}
	}

	internal void RequestAndWaitForActivation()
	{
		Guid activationOpId = InternalRequestActivation(string.Empty);
		SharepointJobUtilities.RunOperationWithRetries($"Waiting for RequestedTopologyActivation-{activationOpId}", () => manager.IsSearchTopologyOperationFinished(activationOpId, ConstellationName), TimeSpan.MaxValue, TimeSpan.FromSeconds(10.0));
		RefreshTopologyStateWithRetries();
		if (State == SearchTopologyState.Inactive)
		{
			throw new SearchTopologyActivationException("Topology activation failed. " + SearchTopologyMainJobData.GetInstance(manager.SearchApplication, JobOperationType.TopologyActivation, ConstellationName).InternalException);
		}
		if (State == SearchTopologyState.Activating)
		{
			throw new SearchTopologyActivationException("Topology activation job died prematurely, the topology already is in Activating state.");
		}
	}

	internal void ActivateSilently()
	{
		SearchTopologyActivationJobDefinition sharepointJob = InternalBeginActivateSilently();
		((SPJobDefinition)(object)sharepointJob).WaitForSharepointJob();
		RefreshTopologyStateWithRetries();
		if (State == SearchTopologyState.Inactive)
		{
			throw new SearchTopologyActivationException("Topology activation failed. " + SearchTopologyActivationExceptionData.GetInstance(manager.SearchApplication, ConstellationName).Message);
		}
		if (State == SearchTopologyState.Activating)
		{
			throw new SearchTopologyActivationException("Topology activation job died prematurely, the topology already is in Activating state.");
		}
	}

	private void RefreshTopologyStateWithRetries()
	{
		if (!SharepointJobUtilities.RunOperationWithRetries("Refresh topology state", RefreshTopologyState, TimeSpan.FromMinutes(5.0), TimeSpan.FromSeconds(30.0)))
		{
			throw new SearchTopologyActivationException("Topology activation finished. Due to some connectivity issue with the database, we are unable to get the updated status.");
		}
	}

	private bool RefreshTopologyState()
	{
		bool result = true;
		try
		{
			RefreshState();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			result = false;
			ULS.SendTraceTag(2472071u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to fetch the Topology state from DB. Will retrying again. Constellation {0}. Exception {1}", ConstellationName, ex3);
		}
		return result;
	}

	public void BeginActivate()
	{
		ULS.SendTraceTag(22320909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Beginning activation of topology [{0}]", TopologyId);
		ValidateSku();
		BeginActivateSilently();
	}

	public Guid RequestActivation(string hostname)
	{
		ValidateSku();
		ThrowIfTopologyInNotModifiableState();
		return InternalRequestActivation(hostname);
	}

	internal void BeginActivateSilently()
	{
		InternalBeginActivateSilently();
	}

	internal Guid InternalRequestActivation(string hostname)
	{
		StoreWithoutSkuValidation();
		Validate();
		StoreWithoutSkuValidation();
		PreActivationChecks();
		PrepareAddedComponentServers();
		SearchTopologyActivationOperation searchTopologyActivationOperation = new SearchTopologyActivationOperation(this, hostname);
		ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(manager.SearchApplication, ConstellationName);
		if (!instance.EnqueueOperation(searchTopologyActivationOperation))
		{
			ULS.SendTraceTag(20739098u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ActivationOperation was not added to the queue {0}", instance.QueueName);
			throw new InvalidTopologyOperationException($"ActivationOperation was not added to the queue {instance.QueueName}. It is likely that such operation already exists in the queue.");
		}
		return searchTopologyActivationOperation.OperationId;
	}

	public Guid RequestRemoval(string hostname)
	{
		SearchTopologyRemovalOperation searchTopologyRemovalOperation = new SearchTopologyRemovalOperation(this, hostname);
		ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(manager.SearchApplication, ConstellationName);
		if (!instance.EnqueueOperation(searchTopologyRemovalOperation))
		{
			ULS.SendTraceTag(20739099u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RemovalOperation was not added to the queue {0}", instance.QueueName);
			throw new InvalidTopologyOperationException($"RemovalOperation was not added to the queue {instance.QueueName}. It is likely that such operation already exists in the queue.");
		}
		return searchTopologyRemovalOperation.OperationId;
	}

	private IEnumerable<Component> GetAddedComponents()
	{
		SearchTopology activeTopology = manager.GetActiveTopology(ConstellationName);
		if (activeTopology != null)
		{
			return SearchTopologyUtils.GetDiff(this, activeTopology);
		}
		return GetComponents().Cast<Component>();
	}

	private void PreActivationChecks()
	{
		ULS.SendTraceTag(2101708u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Validating topology before activation for constellation {0}", ConstellationName);
		activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
		if (!SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			if (manager.IsTopologyActivationInProgress(ConstellationName))
			{
				string arg = ((!(activationInfo.ActivatingTopology is SearchTopology searchTopology)) ? "N/A" : searchTopology.ConstellationName);
				string text = $"The search topology is in an Activating mode for constellation {arg}. Cannot start Activation of another topology now for constellation {ConstellationName}.";
				ULS.SendMappedEventTag(3437970u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
				{
					TopologyId.ToString(),
					((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
					text
				});
				throw new InvalidTopologyOperationException(text);
			}
			if (manager.IsRemoveAllNodesInProgress)
			{
				string text2 = $"Remove All Nodes is in progress for constellation {manager.ConstellationNameForRemoveAllNodesInProgress}. Cannot start Activation of another topology now for constellation {ConstellationName}.";
				ULS.SendMappedEventTag(3437971u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
				{
					TopologyId.ToString(),
					((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
					text2
				});
				throw new InvalidOperationException(text2);
			}
		}
		if (manager.SearchApplication.RestoreIsRunning || manager.SearchApplication.BackupIsRunning)
		{
			ULS.SendMappedEventTag(3437969u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
				"A backup or restore operation is in progress when activating constellation " + ConstellationName
			});
			throw new InvalidTopologyOperationException($"SearchServiceApplication '{((SPPersistedObject)manager.SearchApplication).Name}' is in restore/backup state. Topology Activation is not possible in this state for constellation {ConstellationName}");
		}
		if (manager.IsRollbackPending(ConstellationName))
		{
			string arg2 = ((!(activationInfo.PreviousTopology is SearchTopology searchTopology2)) ? "N/A" : searchTopology2.ConstellationName);
			string text3 = $"Rollback pending due to the last activation failure in constellation {arg2}. Cannot start Activation of another topology now for constellation {ConstellationName}";
			ULS.SendMappedEventTag(18384896u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
				text3
			});
			throw new SearchTopologyActivationException(text3);
		}
	}

	private void PrepareAddedComponentServers()
	{
		IEnumerable<Component> addedComponents = GetAddedComponents();
		IEnumerable<string> enumerable = addedComponents.Select((Component x) => x.ServerName).Distinct();
		foreach (string item in enumerable)
		{
			ULS.SendTraceTag(2101709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking for required services on server {0} to ensure components can be deployed in this box for constellation {1}.", item, ConstellationName);
			SearchAdminUtils.StartSearchServiceInstanceOnServer(item);
			if (!ApplicationAdminLayer.IsHostControllerRunningOnServer(item))
			{
				ApplicationAdminLayer.StartHostControllerOnServer(item, force: true);
				if (!ApplicationAdminLayer.IsHostControllerRunningOnServer(item))
				{
					ULS.SendMappedEventTag(3437972u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
					{
						TopologyId.ToString(),
						((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
						"Could not connect to the HostController service on server " + item + " Topology Activation could not be started for constellation " + ConstellationName
					});
					throw new InvalidTopologyException("Could not connect to the HostController service on server " + item + " Topology Activation could not be started for constellation " + ConstellationName);
				}
			}
		}
	}

	private SearchTopologyActivationJobDefinition InternalBeginActivateSilently()
	{
		ThrowIfTopologyInNotModifiableState();
		StoreWithoutSkuValidation();
		Validate();
		StoreWithoutSkuValidation();
		PreActivationChecks();
		PrepareAddedComponentServers();
		Microsoft.Office.Server.Search.Administration.AdminComponent adminComponent = manager.SearchApplication.AdminComponent;
		SPServer server = (((SPPersistedObject)(object)adminComponent.Server != (SPPersistedObject)null) ? ((SPServiceInstance)adminComponent.Server).Server : SPServer.Local);
		SearchTopologyActivationJobDefinition searchTopologyActivationJobDefinition = new SearchTopologyActivationJobDefinition(manager.SearchApplication, server, TopologyId, ConstellationName);
		((SPJobDefinition)searchTopologyActivationJobDefinition).RunNow();
		return searchTopologyActivationJobDefinition;
	}

	internal void RefreshState()
	{
		if (TopologyId != Guid.Empty)
		{
			State = manager.GetTopology(TopologyId).State;
		}
	}

	public void Store()
	{
		RefreshState();
		ValidateSku();
		StoreWithoutSkuValidation();
	}

	internal void StoreWithoutSkuValidation()
	{
		ThrowIfTopologyInNotModifiableState();
		SearchTopologyUtils.ValidateMultipleConstellationNameAndType(ConstellationName, ConstellationType);
		manager.Storage.StoreTopology(this);
	}

	internal void RunActivate(Guid operationId)
	{
		try
		{
			ISearchTopologyOperationStatus instance = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
			if (instance.OperationState != TopologyOperationState.None)
			{
				ULS.SendTraceTag(20739100u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Activation could not be started as previous operation was not finished correctly. Will schedule topology synchronization first. Topology ID : {0}, constellation {1}", TopologyId, ConstellationName);
			}
			else
			{
				instance.UpdateOperationState(TopologyOperationState.InProgress, operationId);
				RunActivate();
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20739101u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Activation failed for Topology ID : {0}, constellation {1}. Re-throw Exception : {3}", TopologyId, ConstellationName, ex3);
			throw;
		}
		finally
		{
			ISearchTopologyOperationStatus instance2 = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
			instance2.ClearOperation();
			SearchTopologySyncOperation operationToAdd = new SearchTopologySyncOperation(this, SPServer.Local.Address);
			ISearchTopologyOperationsQueue instance3 = SearchTopologyOperationsQueue.GetInstance(manager.SearchApplication, ConstellationName);
			instance3.RequeueOperation(operationId, operationToAdd, overrideExistingOperation: true);
		}
	}

	internal void RunActivate()
	{
		SearchTopology searchTopology = null;
		activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
		bool flag = false;
		BootstrapReliabilityMonitor val = SearchTopologyDescriptiveMonitoringUtil.GetActivateScenario().StartMonitor();
		try
		{
			try
			{
				activationInfo.SetActivationMarker(SearchTopologyActivationMarkers.ActivationStarted);
				ULS.SendTraceTag(1413458u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Activation started. Topology ID : {0}, constellation {1}", TopologyId, ConstellationName);
				searchTopology = manager.GetActiveTopology(ConstellationName);
				if (searchTopology == null)
				{
					if (ConstellationType == ConstellationTypes.Full)
					{
						throw new SearchTopologyActivationException("Topology activation failed. Unable to retrieve the active topology in the system. Constellation " + ConstellationName);
					}
					ULS.SendTraceTag(16831114u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Previous topology with constellation name {0} was null.", ConstellationName);
				}
				SaveTopologyActivationInfo(searchTopology);
				if (manager.SearchApplication.RestoreIsRunning || manager.SearchApplication.BackupIsRunning)
				{
					ULS.SendMappedEventTag(3437973u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationFailed, new object[3]
					{
						string.Concat(((SPPersistedObject)manager.SearchApplication).Id, " ", ((SPPersistedObject)manager.SearchApplication).Name),
						"A backup or restore operation is in progress when attempting to activate constellation " + ConstellationName,
						TopologyId.ToString()
					});
					throw new InvalidTopologyOperationException(string.Format(StringResourceManager.GetString(LocStringId.SearchTopology_CannotActivateWhileBackupOrRestore), ((SPPersistedObject)manager.SearchApplication).Name));
				}
				ULS.SendTraceTag(2472066u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Activation started. Topology ID : {0}, constellation {1}", TopologyId, ConstellationName);
				ULS.SendTraceTag(1413459u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensuring synchronization of topology is not running concurrently with activate");
				ULS.SendTraceTag(1861569u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "SearchTopologyActivation - Trying to acquire lock [SearchTopology.StaticMutex]");
				lock (StaticMutex)
				{
					ULS.SendTraceTag(1861570u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "SearchTopologyActivation - Got the lock [SearchTopology.StaticMutex]");
					manager.SetTopologyState(searchTopology, this, SearchTopologyStateActions.Transition);
				}
				ULS.SendTraceTag(1861571u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "SearchTopologyActivation - Released the lock [SearchTopology.StaticMutex]");
				ActivateComponents(searchTopology);
				if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.None)
				{
					flag = true;
					activationInfo.Clear();
				}
				manager.SetTopologyState(searchTopology, this, SearchTopologyStateActions.Success);
			}
			catch (Exception ex)
			{
				if (activationInfo.ActivationFailurePoint >= SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady)
				{
					manager.SetTopologyState(searchTopology, this, SearchTopologyStateActions.Success);
					SearchTopologyDescriptiveMonitoringUtil.SetActivationResult(manager, val, SearchTopologyDescriptiveMonitoringUtil.IndexRedistributeDataCommitReady);
					return;
				}
				ULS.SendExceptionTag(2472067u, ULSCat.msoulscat_SEARCH_Admin, ex, "Topology activation failed for constellation {0}.", ConstellationName);
				val.UnexpectedFailure(ex);
				throw;
			}
			ULS.SendTraceTag(16831115u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology activation completed for constellation {0} successfully: {1}.", ConstellationName, flag);
			SearchTopologyDescriptiveMonitoringUtil.SetActivationResult(manager, val, SearchTopologyDescriptiveMonitoringUtil.ActivationCompleted);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void RetryPendingRollback()
	{
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled || !manager.IsTopologyActivationInProgress(ConstellationName))
		{
			lock (StaticMutex)
			{
				Rollback();
				return;
			}
		}
		ULS.SendTraceTag(2446039u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Topology - Rollback needed, but not possible now as there might be a topology activation in progress. Will Retry again, constellation {0}.", ConstellationName);
	}

	public void CancelTopologyActivation()
	{
		ULS.SendTraceTag(2488197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CancelTopologyActivation Entered.");
		RefreshState();
		if (State != SearchTopologyState.Activating)
		{
			throw new InvalidOperationException("Topology is not in Activating state.");
		}
		activationInfo = SearchSynchronizationProxy.GetInstanceFromCache(manager.SearchApplication, ConstellationName);
		repartInfo = SearchSynchronizationProxy.GetInstanceFromCache(manager.SearchApplication, ConstellationName);
		if (activationInfo.ActivationFailurePoint < SearchTopologyActivationMarkers.IndexRedistributeDataStarted)
		{
			throw new InvalidOperationException("Cancelling Topology Activation is only supported during index repartitioning stage which has not started yet. Please try again.");
		}
		if (activationInfo.ActivationFailurePoint > SearchTopologyActivationMarkers.IndexRedistributeDataStarted)
		{
			throw new InvalidOperationException("Cancelling Topology Activation is only supported during index repartitioning stage.");
		}
		ULS.SendTraceTag(2488198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CancelTopologyActivation started.");
		repartInfo.SetCancelingRepartitioning();
		Thread.Sleep(15000);
		activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
		if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady)
		{
			throw new InvalidOperationException("Cancelling Topology Activation is only supported during index repartitioning stage.");
		}
		IEnumerable<Component> source = Components.Where((Component component) => component.GetType() == typeof(IndexComponent));
		IEnumerable<Component> enumerable = source.Where((Component indexComponent) => indexComponent.Properties["IndexPartitionOrdinal"] == "0");
		foreach (Component item in enumerable)
		{
			ULS.SendTraceTag(2488199u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Killing index component {0} to restart.", item.Name);
			manager.Admin.RestartComponent(item, ConstellationName);
		}
		while (manager.IsTopologyActivationInProgress(ConstellationName))
		{
			Thread.Sleep(30000);
			ULS.SendTraceTag(2488200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CancelTopologyActivation waiting until topology activation stops.");
		}
		RefreshState();
		if (State == SearchTopologyState.Active)
		{
			throw new SearchTopologyException("Topology activation cancel did not succeed.");
		}
	}

	internal void Rollback()
	{
		SearchSynchronizationProxy searchSynchronizationProxy = (SearchSynchronizationProxy)(activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName));
		if (!manager.IsRollbackPending(ConstellationName))
		{
			ULS.SendTraceTag(2446040u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Topology - Rollback not needed, constellation {0}.", ConstellationName);
			return;
		}
		if (!searchSynchronizationProxy.IsTopologyRollbackAllowed(ConstellationName))
		{
			ULS.SendTraceTag(19416907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback is not allowed. Rollback is required for constellation {0} but is running against constellation {1} ", searchSynchronizationProxy.ActivatingTopology.ConstellationName, ConstellationName);
			return;
		}
		BootstrapReliabilityMonitor val = SearchTopologyDescriptiveMonitoringUtil.GetRollbackScenario().StartMonitor();
		try
		{
			activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
			ULS.SendTraceTag(18384904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback: Activation Failure Point {0}. Constellation {1}", activationInfo.ActivationFailurePoint, ConstellationName);
			SearchTopology searchTopology = activationInfo.ActivatingTopology as SearchTopology;
			SearchTopology searchTopology2 = activationInfo.PreviousTopology as SearchTopology;
			if (searchTopology == null)
			{
				ULS.SendTraceTag(18384905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback: ActivationInfo.ActivatingTopology is null. Constellation {0}", ConstellationName);
			}
			else
			{
				string text = ((searchTopology.TopologyId == default(Guid)) ? "null" : searchTopology.TopologyId.ToString());
				string text2 = (string.IsNullOrEmpty(searchTopology.ConstellationName) ? "null" : searchTopology.ConstellationName);
				ULS.SendTraceTag(18384906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback: ActivationInfo.ActivatingTopology Constellation {0}. Id {1}", text2, text);
			}
			if (searchTopology2 == null)
			{
				ULS.SendTraceTag(18384907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback: ActivationInfo.PreviousTopology is null. Constellation {0}", ConstellationName);
			}
			else
			{
				string text3 = ((searchTopology2.TopologyId == default(Guid)) ? "null" : searchTopology2.TopologyId.ToString());
				string text4 = (string.IsNullOrEmpty(searchTopology2.ConstellationName) ? "null" : searchTopology2.ConstellationName);
				ULS.SendTraceTag(18384908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback: ActivationInfo.PreviousTopology Constellation {0}. Id {1}", text4, text3);
			}
			if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.ActivationStarted)
			{
				activationInfo.Clear();
				if (searchTopology != null && searchTopology2 != null)
				{
					manager.SetTopologyState(searchTopology2, searchTopology, SearchTopologyStateActions.Revert);
				}
				ULS.SendTraceTag(17610909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback complete. Constellation {0}", ConstellationName);
				val.Success(SearchTopologyDescriptiveMonitoringUtil.NoChange);
				return;
			}
			if (searchTopology == null || searchTopology2 == null)
			{
				string text5 = $"ActivatingTopology information could not be fetched from SearchTopologyActivationInfo. Constellation {ConstellationName}";
				ULS.SendTraceTag(18384909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text5);
				val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SearchTopologyActivationInfoMissing);
				throw new InvalidOperationException(text5);
			}
			if (searchTopology.ConstellationName != searchTopology2.ConstellationName)
			{
				string text6 = $"Cannot roll back between constellations with different names: previous {searchTopology2.ConstellationName}, activating {searchTopology.ConstellationName}";
				ULS.SendTraceTag(18384910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text6);
				val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.ConstellationNamesDiffer);
				throw new InvalidOperationException(text6);
			}
			ULS.SendTraceTag(17610910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting rollback of constellation {0}.", searchTopology.ConstellationName);
			if (searchTopology2.ComponentCount <= 0)
			{
				RollbackToCleanSystem(searchTopology);
			}
			else
			{
				if (!manager.Admin.ValidateSystemClientConnection(searchTopology2.ConstellationName))
				{
					ULS.SendTraceTag(17610911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Rollback could not connect to system client in constellation {0}. Will have to retry later.", searchTopology2.ConstellationName);
					val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SystemClientOffline);
					return;
				}
				if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.AddComponentsStarted)
				{
					RollbackAddedComponents(searchTopology2, searchTopology);
				}
				else if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.RedistributeDataStarted || activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.IndexRedistributeDataStarted)
				{
					RollbackAddedComponents(searchTopology2, searchTopology);
					RollbackAnalyticsRedistributeData(searchTopology2, searchTopology);
				}
				else if (activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady || activationInfo.ActivationFailurePoint == SearchTopologyActivationMarkers.RemoveComponentsStarted)
				{
					RemoveComponentsFromPreviousTopology(searchTopology2, searchTopology);
				}
			}
			if (activationInfo.ActivatingTopology.State != SearchTopologyState.Active)
			{
				manager.SetTopologyState(searchTopology2, searchTopology, SearchTopologyStateActions.Revert);
			}
			activationInfo.Clear();
			ULS.SendTraceTag(20739103u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback complete, constellation {0}.", ConstellationName);
			val.Success(SearchTopologyDescriptiveMonitoringUtil.RollbackInfoCleared);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void ActivateComponents(SearchTopology previousTopology)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		ULS.SendTraceTag(594848u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activating components in constellation {0}. Previous topology: {1}  ---  New Topology: {2}", ConstellationName, previousTopology, this);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			try
			{
				ActivateComponentsInner(previousTopology);
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				if (previousTopology != null)
				{
					throw;
				}
				ULS.SendTraceTag(2495324u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "An error occurred during topology synchronize in constellation {0}. Exception : {1}", ConstellationName, ex3);
			}
			finally
			{
				manager.Admin.Disconnect();
			}
		});
	}

	private void ActivateComponentsInner(SearchTopology previousTopology)
	{
		activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
		SaveTopologyActivationInfo(previousTopology);
		IEnumerable<ISearchTopologyHandler> enumerable = manager.CreateTopologyHandlers(this);
		Initialize(Components.OfType<AdminComponent>());
		Validate(previousTopology);
		ULS.SendTraceTag(2412680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Adding components, constellation {0}.", ConstellationName);
		TopologyRollbackMarker(previousTopology, SearchTopologyActivationMarkers.AddComponentsStarted);
		List<Component> source = Components;
		if (previousTopology != null)
		{
			source = SearchTopologyUtils.GetDiff(this, previousTopology).ToList();
		}
		List<Component> list = new List<Component>();
		foreach (ISearchTopologyHandler item in enumerable)
		{
			Type componentType = item.ComponentType;
			foreach (Component item2 in source.Where((Component x) => x.GetType() == componentType))
			{
				ULS.SendTraceTag(17040839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting to Add Component {0} in server {1}, constellation {2}.", item2, item2.ServerName, ConstellationName);
				try
				{
					if (item.AddComponent(item2))
					{
						ULS.SendTraceTag(919617u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Added component: {0}, constellation {1}.", item2, ConstellationName);
						list.Add(item2);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2446043u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to Add Component {0} in server {1}, constellation {2}. Exception : {3}", item2, item2.ServerName, ConstellationName, ex);
					if (previousTopology != null)
					{
						throw;
					}
				}
			}
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(919618u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Added {0} components, constellation {1}. Activating updates.", list.Count, ConstellationName);
			foreach (ISearchTopologyHandler item3 in enumerable)
			{
				Type componentType2 = item3.ComponentType;
				item3.ReadyComponents(list.Where((Component x) => x.GetType() == componentType2));
			}
		}
		TopologyRollbackMarker(previousTopology, SearchTopologyActivationMarkers.RedistributeDataStarted);
		ULS.SendTraceTag(2412683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Calling RedistributeData Handlers, constellation {0}.", ConstellationName);
		foreach (ISearchTopologyHandler item4 in enumerable)
		{
			item4.RedistributeData(previousTopology, this);
		}
		activationInfo = SearchSynchronizationProxy.GetInstance(manager.SearchApplication, ConstellationName);
		TopologyRollbackMarker(previousTopology, SearchTopologyActivationMarkers.RemoveComponentsStarted);
		ULS.SendTraceTag(2412684u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Calling ActivateTopology Handler, constellation {0}.", ConstellationName);
		foreach (ISearchTopologyHandler item5 in enumerable)
		{
			item5.ActivateTopology(this);
		}
		SearchTopologyUtils.EnsureSearchQueryAndSiteSettingsServiceInstanceRunsOnHosts(source.OfType<AdminComponent>());
		try
		{
			RemoveComponentsFromPreviousTopology(previousTopology, this);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2446044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Removing components from previous topology failed, constellation {0}. It will be retried later by Rollback. Exception : {1}", ConstellationName, ex2);
			return;
		}
		TopologyRollbackMarker(previousTopology, SearchTopologyActivationMarkers.None);
		ULS.SendTraceTag(18384911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - ActivateComponentsInner completed for constellation {0}", ConstellationName);
	}

	public void AddComponent(ISearchComponent component)
	{
		ValidateSku();
		AddComponentWithoutSkuValidation(component);
	}

	internal void AddComponentWithoutSkuValidation(ISearchComponent component)
	{
		ThrowIfTopologyInNotModifiableState();
		if (!(component is Component component2))
		{
			throw new NotSupportedException("Do not support other implementations than Component");
		}
		if (TopologyId != Guid.Empty)
		{
			component2.TopologyId = TopologyId;
		}
		if (component2.Name == null)
		{
			component2.Name = GenerateNextComponentName(component2.GetType());
		}
		Components.Add(component2);
	}

	public IEnumerable<ISearchComponent> GetComponents()
	{
		foreach (Component component in Components)
		{
			yield return component;
		}
	}

	public IEnumerable<ISearchComponent> GetExperimentalComponents()
	{
		return new List<ISearchComponent>();
	}

	public bool IsIndexComponentActive(IndexComponent indexComponent, IList<QueryProcessingComponent> inactiveQueryProcessingComponents)
	{
		SystemClient systemClient = GetSystemClient();
		try
		{
			Guid correlation = ULS.CorrelationGet();
			return (from component in Components.AsParallel().OfType<QueryProcessingComponent>()
				where !inactiveQueryProcessingComponents.Contains(component)
				select component).Select(delegate(QueryProcessingComponent component)
			{
				try
				{
					ULS.CorrelationStart(correlation);
					IMarsLookupAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IMarsLookupAgent>(component.Name, "Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.MarsLookupComponent");
					return managementAgentClient.IsIndexComponentActive(indexComponent.Name);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22131803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Error checking if {0} is active on {1}: {2}", indexComponent.Name, component.Name, ex);
					return false;
				}
			}).Aggregate(seed: true, (bool x, bool y) => x && y);
		}
		finally
		{
			if (systemClient != null)
			{
				((IDisposable)systemClient).Dispose();
			}
		}
	}

	public ISearchTopology Clone()
	{
		ValidateSku();
		return CloneWithoutSkuValidation();
	}

	internal ISearchTopology CloneWithoutSkuValidation()
	{
		SearchTopology searchTopology = new SearchTopology(manager, ConstellationType);
		searchTopology.ConstellationName = ConstellationName;
		searchTopology.isComponentListCached = isComponentListCached;
		SearchTopology searchTopology2 = searchTopology;
		foreach (Component component in Components)
		{
			searchTopology2.AddComponentWithoutSkuValidation(component.Clone());
		}
		return searchTopology2;
	}

	public void RemoveComponent(ISearchComponent component)
	{
		ValidateSku();
		RemoveComponentWithoutSkuValidation(component);
	}

	private void RemoveComponentWithoutSkuValidation(ISearchComponent component)
	{
		ThrowIfTopologyInNotModifiableState();
		Components.Remove((Component)component);
	}

	public void Validate()
	{
		Validate(null);
	}

	private void Validate(SearchTopology previousTopology)
	{
		if (TopologyId == Guid.Empty)
		{
			string text = "A topology must be stored to be validated. ConstellationName:" + ConstellationName;
			ULS.SendMappedEventTag(3437974u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyValidationFailed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id,
				text
			});
			throw new InvalidTopologyException(text);
		}
		List<Component> list = Components;
		if (previousTopology != null)
		{
			list = SearchTopologyUtils.GetDiff(this, previousTopology).ToList();
		}
		foreach (Component item in list)
		{
			ULS.SendTraceTag(22320910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Validating component {0} [{1}]", item.Name, item.ComponentId);
			item.Validate();
		}
		IEnumerable<Guid> enumerable = list.Select((Component x) => x.ServerId).Distinct();
		foreach (Guid item2 in enumerable)
		{
			SPServer sPServer = SearchAdminUtils.GetSPServer(item2);
			if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
			{
				string text2 = "Could not find a valid Server in the farm matching server Id : " + item2;
				ULS.SendMappedEventTag(3437975u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyValidationFailed, new object[3]
				{
					TopologyId.ToString(),
					((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id,
					text2
				});
				if (SPKillSwitch.IsActivated(TolerateOrphanKillSwitch, "6/3/2017", "TWSSBC_TolerateOrphan"))
				{
					throw new InvalidTopologyException(text2);
				}
			}
		}
		foreach (ISearchTopologyHandler item3 in manager.CreateTopologyHandlers(this))
		{
			item3.Validate(previousTopology, this);
		}
	}

	public void RecoverAdminComponent(AdminComponent adminComponent, string serverName)
	{
		ULS.SendTraceTag(2127642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting recovery of {0} to {1}, constellation {2}.", adminComponent.Name, serverName, ConstellationName);
		adminComponent.ServerName = serverName;
		SharePointConfigurationPersistenceLayer sharePointConfigurationPersistenceLayer = new SharePointConfigurationPersistenceLayer(manager.SearchApplication.ApplicationName, ConstellationName);
		long highestVersionNumber = sharePointConfigurationPersistenceLayer.GetHighestVersionNumber("AdminComponent", "Constellation");
		SystemClient val = ((highestVersionNumber != 0) ? manager.Admin.BootstrapAdminService(adminComponent, writeBootstrapConfig: false, ConstellationName, ConstellationType) : manager.Admin.BootstrapAdminService(adminComponent, writeBootstrapConfig: true, ConstellationName, ConstellationType));
		ISystemManagerManagementAgent managementAgentClient = ((AbstractSystemClient)val).GetManagementAgentClient<ISystemManagerManagementAgent>(adminComponent.Name, "SystemManager");
		managementAgentClient.SetConstellationVersion(highestVersionNumber);
		managementAgentClient.ApplyConstellationVersion(highestVersionNumber);
		ULS.SendTraceTag(2127643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating recovered {0}'s server name to database - {1}, constellation {2}.", adminComponent.Name, serverName, ConstellationName);
		manager.Storage.StoreComponent(adminComponent);
		ULS.SendTraceTag(2127644u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Finished recovery of {0} to {1}, constellation {2}.", adminComponent.Name, serverName, ConstellationName);
	}

	private void Initialize(IEnumerable<Component> adminComponents)
	{
		if (!manager.Admin.ValidateSystemClientConnection(ConstellationName))
		{
			if (!(SystemManagerLocation == null))
			{
				throw new SearchTopologyActivationException("Unable to connect to primary system manager in constellation " + ConstellationName);
			}
			Component component = adminComponents.First();
			ULS.SendTraceTag(17129729u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "BootStrapping the Admin Component {0} on server {1} with constellation {2}.", component, component.ServerName, ConstellationName);
			SystemClient val = manager.Admin.BootstrapAdminService(component, writeBootstrapConfig: true, ConstellationName, ConstellationType);
			try
			{
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		foreach (Component adminComponent in adminComponents)
		{
			ChameleonProvisionJobDefinition.EnsureJob(manager.SearchApplication, SearchAdminUtils.GetSPServer(adminComponent.ServerId));
		}
	}

	public SystemClient GetSystemClient()
	{
		return manager.GetSystemClient(constellationName);
	}

	public void SetClusterMembersNotPreferredAsPrimary(IEnumerable<string> hostNames, TimeSpan period)
	{
		List<IndexComponent> source = GetComponents().OfType<IndexComponent>().ToList();
		if (source.Any())
		{
			IIndexClusterManagementAgent indexClusterManagementAgent = manager.GetIndexClusterManagementAgent(source.First().AdminAgentName);
			indexClusterManagementAgent.SetClusterMembersNotPreferredAsPrimary(hostNames, period);
		}
	}

	public void SetBundledGenerationControllerRestart(IEnumerable<string> hostNames, TimeSpan period)
	{
		IGenerationControllerAgent generationControllerAgent = manager.GetGenerationControllerAgent();
		generationControllerAgent.SetBundledRestart(hostNames, period);
	}

	private void RollbackToCleanSystem(SearchTopology activatingTopology)
	{
		ULS.SendTraceTag(19011218u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Rollback - Deleting All Juno Nodes, constellation {0}", activatingTopology.ConstellationName);
		IEnumerable<SPServer> searchTopologyServers = SearchTopologyUtils.GetSearchTopologyServers(manager.SearchApplication, activatingTopology.ConstellationName);
		if (!SearchTopologyUtils.RemoveAllNodes(searchTopologyServers, activatingTopology.constellationName))
		{
			ULS.SendTraceTag(19011219u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Remove all Juno nodes operation was not successful for constellation ({0})", activatingTopology.constellationName);
		}
		ULS.SendTraceTag(2446045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Rollback - Resetting System Manager Locations, constellation {0}", activatingTopology.ConstellationName);
		if (activatingTopology.ConstellationType == ConstellationTypes.Full)
		{
			manager.SearchApplication.ResetSystemManagerLocations();
		}
		else if (SPKillSwitch.IsActivated(LeasePersistenceLayser.LeaseOutageKillSwitch, "2016-09-01", "FASTSFX_LeaseOutage"))
		{
			LeasePersistenceLayser.CleanupLease(manager.SearchApplication.SearchAdminDatabase.SqlSession, activatingTopology.ConstellationName);
		}
		else
		{
			LeasePersistenceLayser.CleanupLeaseFailoverSession(manager.SearchApplication.SearchAdminDatabase.FailoverSqlSession, activatingTopology.ConstellationName);
		}
		ULS.SendTraceTag(2446046u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Rollback - Cleaning up constellation data, constellation {0}.", activatingTopology.ConstellationName);
		SharePointConfigurationPersistenceLayer sharePointConfigurationPersistenceLayer = new SharePointConfigurationPersistenceLayer(manager.SearchApplication.ApplicationName, activatingTopology.ConstellationName);
		sharePointConfigurationPersistenceLayer.CleanTables();
		ULS.SendTraceTag(2446047u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology Rollback - Removing all Crawl Components, constellation {0}.", activatingTopology.ConstellationName);
		if (activatingTopology.ConstellationType != ConstellationTypes.Full)
		{
			return;
		}
		IEnumerable<CrawlComponent> enumerable = activatingTopology.GetComponents().OfType<CrawlComponent>();
		CrawlTopologyHandler crawlTopologyHandler = new CrawlTopologyHandler(manager, activatingTopology);
		foreach (CrawlComponent item in enumerable)
		{
			crawlTopologyHandler.RemoveComponent(item);
		}
	}

	private void RemoveComponentsFromPreviousTopology(ISearchTopology previousTopology, ISearchTopology activatingTopology)
	{
		if (previousTopology != null)
		{
			IEnumerable<Component> diff = SearchTopologyUtils.GetDiff(previousTopology, activatingTopology);
			ULS.SendTraceTag(2446048u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Removing components from previous topology, constellation {0}.", previousTopology.ConstellationName);
			RemoveComponentsFromSystem(diff, previousTopology);
		}
	}

	private void RollbackAddedComponents(ISearchTopology previousTopology, ISearchTopology activatingTopology)
	{
		IEnumerable<Component> diff = SearchTopologyUtils.GetDiff(activatingTopology, previousTopology);
		if (diff.Count() <= 0)
		{
			ULS.SendTraceTag(2446049u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - No components to rollback, constellation {0}.", previousTopology.ConstellationName);
			return;
		}
		ULS.SendTraceTag(2446050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback Components [ Count : {0} ] - [ {1} ], constellation {2}.", diff.Count(), string.Join(",", diff), previousTopology.ConstellationName);
		RemoveComponentsFromSystem(diff, previousTopology);
		ULS.SendTraceTag(2446051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback of added components completed, constellation {0}.", previousTopology.ConstellationName);
	}

	private void RemoveComponentsFromSystem(IEnumerable<Component> componentsToRemove, ISearchTopology topology)
	{
		IEnumerable<ISearchTopologyHandler> enumerable = manager.CreateTopologyHandlers(topology as SearchTopology);
		if (componentsToRemove == null || componentsToRemove.Count() <= 0)
		{
			ULS.SendTraceTag(2446080u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No components to remove, constellation {0}.", topology.ConstellationName);
			return;
		}
		List<Component> list = new List<Component>();
		foreach (ISearchTopologyHandler item in enumerable)
		{
			ISearchTopologyHandler handler1 = item;
			foreach (Component item2 in componentsToRemove.Where((Component x) => x.GetType() == handler1.ComponentType))
			{
				if (handler1.RemoveComponent(item2))
				{
					ULS.SendTraceTag(919620u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing component: {0}, constellation {1}.", item2, topology.ConstellationName);
					list.Add(item2);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(919621u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removed {0} components. Activating updates, constellation {1}.", list.Count, topology.ConstellationName);
		foreach (ISearchTopologyHandler item3 in enumerable)
		{
			ISearchTopologyHandler handler2 = item3;
			item3.ReadyComponents(list.Where((Component x) => x.GetType() == handler2.ComponentType));
		}
	}

	private void TopologyRollbackMarker(ISearchTopology previousTopology, SearchTopologyActivationMarkers marker)
	{
		if (previousTopology != null)
		{
			ULS.SendTraceTag(2446081u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology RollbackInfo Marker set to : [ {0} ], constellation {1}.", marker, previousTopology.ConstellationName);
			activationInfo.SetActivationMarker(marker);
		}
	}

	private void SaveTopologyActivationInfo(ISearchTopology previousTopology)
	{
		if (previousTopology != null)
		{
			activationInfo.SetTopologyRollBackInfo(previousTopology.TopologyId, TopologyId);
			ULS.SendTraceTag(2446082u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Saved Topology RollbackInfo - State {0} - ActivatingTopology [ {1}: {2} ] - PreviousTopology [ {3}: {4} ]", activationInfo.ActivationFailurePoint, activationInfo.ActivatingTopology.ConstellationName, activationInfo.ActivatingTopology, activationInfo.PreviousTopology.ConstellationName, activationInfo.PreviousTopology);
		}
	}

	private void RollbackAnalyticsRedistributeData(SearchTopology previousTopology, SearchTopology activatingTopology)
	{
		ULS.SendTraceTag(2446083u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology - Rollback of Analytics Processing Component RedistributeData, constellation {0}.", previousTopology.ConstellationName);
		AnalyticsProcessingTopologyHandler analyticsProcessingTopologyHandler = new AnalyticsProcessingTopologyHandler(manager, activatingTopology);
		analyticsProcessingTopologyHandler.RedistributeData(activatingTopology, previousTopology);
	}

	private void ValidateSku()
	{
		ThrowIfSpfSkuTryToModifyTopology();
		ThrowIfMossStandaloneSkuTryToModifyTopology();
	}

	private void ThrowIfSpfSkuTryToModifyTopology()
	{
		if (SearchAdminUtils.IsSPFSKU())
		{
			ULS.SendMappedEventTag(3437976u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyModificationNotAllowed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
				"Access to this functionality requires a SharePoint Server Client Access License."
			});
			throw new InvalidTopologyOperationException("Access to this functionality requires a SharePoint Server Client Access License.");
		}
	}

	private void ThrowIfSearchServiceApplicationIsPaused()
	{
		int num = manager.SearchApplication.IsPaused();
		if (num != 0 && 512 != num && 2048 != num && 2560 != num)
		{
			ULS.SendMappedEventTag(3437977u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyModificationNotAllowed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Name + " " + ((SPPersistedObject)manager.SearchApplication).Id.ToString(),
				"Topology modification is not possible. SearchServiceApplication is paused."
			});
			throw new InvalidTopologyOperationException(string.Format(CultureInfo.InvariantCulture, "Topology modification is not possible. SearchServiceApplication '{0}' is paused for with reason(s) other than Index Repartitioning or Standby Mode or Index Repartitioning and Standby Mode", new object[1] { ((SPPersistedObject)manager.SearchApplication).Name }));
		}
	}

	private void ThrowIfTopologyInNotModifiableState()
	{
		if (State != SearchTopologyState.Inactive)
		{
			throw new InvalidTopologyException(string.Concat("Cannot make changes to topology in : ", State, " state"));
		}
	}

	private void ThrowIfMossStandaloneSkuTryToModifyTopology()
	{
		if (SearchAdminUtils.IsMOSSSKUStandalone())
		{
			ULS.SendMappedEventTag(3437978u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyModificationNotAllowed, new object[3]
			{
				TopologyId.ToString(),
				((SPPersistedObject)manager.SearchApplication).Id.ToString() + " " + ((SPPersistedObject)manager.SearchApplication).Name,
				"The Operation is not allowed when you have a Standalone Installation."
			});
			throw new InvalidTopologyException("The Operation is not allowed when you have a Standalone Installation.");
		}
	}

	internal string GenerateNextComponentName(Type componentType)
	{
		IEnumerable<Component> source = Components.Where((Component c) => c.Name.StartsWith(componentType.Name));
		int num = ((source.Count() != 0) ? source.Max((Component c) => Convert.ToInt32(c.Name.Substring(componentType.Name.Length))) : 0);
		return componentType.Name + (num + 1);
	}

	public override string ToString()
	{
		return string.Format("TopologyId: {0}, ConstellationName: {1}, CreationDate: {2}, State: {3}, Components: {4}, QueryGraph: {5}", TopologyId, ConstellationName, CreationDate, State, string.Join(", ", Components), QueryGraph);
	}

	internal static ITopologyConfiguration GetSettings(ISearchServiceApplicationAccessor ssa)
	{
		return (ITopologyConfiguration)(object)new FlightingTopologyConfiguration(ssa.QueryGraph, ssa.SearchSettings);
	}

	internal static ITopologyConfiguration GetSettings(ISearchServiceApplicationAccessor ssa, SearchTopology topology)
	{
		return (ITopologyConfiguration)(object)new FlightingTopologyConfiguration(topology.QueryGraph, ssa.SearchSettings);
	}

	public void FailoverIndexComponents(IEnumerable<string> failoverServerNames)
	{
		IEnumerable<string> indexComponents = from ic in GetComponents().OfType<IndexComponent>()
			select ic.ServerName.ToUpper();
		List<string> list = (from c in failoverServerNames
			where indexComponents.Contains(c.ToUpper())
			select c.ToUpper()).ToList();
		ULS.SendTraceTag(36560905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failing over constellation {0} index components [{1}]", ConstellationName, string.Join(",", list));
		if (list.Any())
		{
			TimeSpan period = TimeSpan.FromMinutes(2.0);
			SetBundledGenerationControllerRestart(list, period);
			SetClusterMembersNotPreferredAsPrimary(list, period);
		}
	}

	private static void DumpIndexComponentDetails(string name, Dictionary<string, string> details)
	{
		foreach (KeyValuePair<string, string> detail in details)
		{
			ULS.SendTraceTag(33817221u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetIndexSystem: Details for Index Component {0}:{1}", name, detail.Key, detail.Value);
		}
	}

	private static bool TryGetIndexComponentPartition(Dictionary<string, string> details, out uint partition)
	{
		if (details.TryGetValue("Partition", out var value) && uint.TryParse(value, out partition))
		{
			return true;
		}
		partition = 0u;
		return false;
	}

	private bool VerifyStateOfIndexComponent(SystemClient systemClient, string name, bool shouldBePaused)
	{
		bool flag = false;
		string text = string.Format(CultureInfo.InvariantCulture, "{0}.HealthReport", new object[1] { name });
		IHealthReporterManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IHealthReporterManagementAgent>(name, text);
		if (managementAgentClient.HealthStatusOk)
		{
			HealthReportItem val = managementAgentClient.HealthStatus.First((HealthReportItem item) => item.Id.StartsWith("merging_paused"));
			flag = (shouldBePaused && val.Message.Equals("True")) || (!shouldBePaused && val.Message.Equals("False"));
			ULS.SendTraceTag(33817226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "indexcomponent state test {5} : [{0}] [{1}] [{2}] Actual pause state: [{3}] Expected pause state: [{4}]", ConstellationName, name, val.Id, val.Message, shouldBePaused, flag ? "OK" : "FAILED");
		}
		else
		{
			ULS.SendTraceTag(33817227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ManagementAgentClient Health status not OK: {0}, {1}, {2}.", ConstellationName, name, text);
			flag = false;
		}
		return flag;
	}

	private bool VerifyStateofIndexPartition(SystemClient systemClient, IndexPartition partition, bool shouldBePaused, bool checkAllComponents)
	{
		bool flag = true;
		FINComponent primary = partition.GetPrimary();
		if (primary == null)
		{
			ULS.SendTraceTag(33817228u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Partition {0} in constellation {1} doesn't have a primary index component", partition.Partition, ConstellationName);
			flag = false;
		}
		if (checkAllComponents)
		{
			foreach (FINComponent item in partition)
			{
				flag &= VerifyStateOfIndexComponent(systemClient, item.Name, shouldBePaused);
			}
		}
		else if (flag)
		{
			flag &= VerifyStateOfIndexComponent(systemClient, primary.Name, shouldBePaused);
		}
		return flag;
	}

	public bool VerifyStateOfIndexComponents(bool shouldBePaused, bool checkAllComponents)
	{
		bool flag = true;
		ULS.SendTraceTag(33817229u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Constellation [{0}]: Checking index components", ConstellationName);
		SortedSet<uint> sortedSet = new SortedSet<uint>();
		foreach (IndexComponent item in Components.OfType<IndexComponent>())
		{
			sortedSet.Add(item.IndexPartitionOrdinal);
		}
		SystemClient systemClient = GetSystemClient();
		try
		{
			IndexSystem indexSystem = IndexSystem.Build(systemClient);
			indexSystem.Dump();
			foreach (KeyValuePair<uint, IndexPartition> item2 in indexSystem)
			{
				try
				{
					bool flag2 = VerifyStateofIndexPartition(systemClient, item2.Value, shouldBePaused, checkAllComponents);
					if (flag2)
					{
						sortedSet.Remove(item2.Key);
					}
					flag = flag && flag2;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(33817230u, ULSCat.msoulscat_SEARCH_Admin, ex, "VerifyStateOfIndexComponents failed: [{0}]", ConstellationName);
					flag = false;
				}
			}
			if (sortedSet.Any())
			{
				ULS.SendTraceTag(33817231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Partition(s) {0} in constellation [{1}] failed test. Either didn't have any index components or pause state was not as expected", string.Join(",", sortedSet.ToArray()), ConstellationName);
				flag = false;
			}
			foreach (FINComponent fin in indexSystem.UnknownPartition)
			{
				IEnumerable<IndexComponent> source = Components.OfType<IndexComponent>();
				Func<IndexComponent, bool> predicate = (IndexComponent f) => f.Name.Equals(fin.Name);
				IndexComponent indexComponent = source.FirstOrDefault(predicate);
				string text = ((indexComponent != null) ? (" Expected index component to be in partition " + indexComponent.IndexPartitionOrdinal) : "Not expected in the constellation");
				ULS.SendTraceTag(33817232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Index component {0} in constellation [{1}] didn't belong to any partition.{2}", fin.Name, ConstellationName, text);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(33817233u, ULSCat.msoulscat_SEARCH_Admin, ex2, "VerifyStateOfIndexComponents failed: [{0}]", ConstellationName);
			flag = false;
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
		return flag;
	}

	public bool VerifyIfSynchronizeShouldExecute()
	{
		if (State == SearchTopologyState.Active)
		{
			return ComponentCount != 0;
		}
		return true;
	}

	public bool VerifyPauseStateOfComponents(bool paused, DateTime endWaitTimeUTC)
	{
		while (DateTime.UtcNow < endWaitTimeUTC)
		{
			if (VerifyPauseStateOfComponentsInner(paused))
			{
				return true;
			}
			Thread.Sleep(TimeSpan.FromSeconds(10.0));
		}
		ULS.SendTraceTag(33817234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Constellation [{0}]: At least one index component is not in the expected state [{1}]", ConstellationName, paused);
		return false;
	}

	private bool VerifyPauseStateOfComponentsInner(bool paused)
	{
		SystemClient systemClient = GetSystemClient();
		try
		{
			foreach (IndexComponent item in Components.OfType<IndexComponent>())
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}.HealthReport", new object[1] { item.Name });
				try
				{
					IHealthReporterManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IHealthReporterManagementAgent>(item.Name, text);
					if (managementAgentClient.HealthStatusOk)
					{
						HealthReportItem val = managementAgentClient.HealthStatus.First((HealthReportItem item) => item.Id.StartsWith("merging_paused"));
						if ((paused && !val.Message.Equals("True")) || (!paused && !val.Message.Equals("False")))
						{
							ULS.SendTraceTag(33817235u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "indexcomponent state FAIL: [{0}] [{1}] [{2}] Actual: [{3}] Expected: [{4}]", ConstellationName, item.Name, val.Id, val.Message, paused);
							return false;
						}
						ULS.SendTraceTag(33817236u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "indexcomponent state OK: [{0}] [{1}] [{2}] Actual: [{3}] Expected: [{4}]", ConstellationName, item.Name, val.Id, val.Message, paused);
						continue;
					}
					ULS.SendTraceTag(33817237u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ManagementAgentClient Health status not OK: {0}, {1}, {2}.", ConstellationName, item.Name, text);
					return false;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(33817238u, ULSCat.msoulscat_SEARCH_Admin, ex, "GetManagementAgentClient failed: [{0}] [{1}] [{2}]", ConstellationName, item.Name, text);
					return false;
				}
			}
			return true;
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}
}
