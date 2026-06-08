using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Tools.Management.SystemController;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.CoreServices.Utils.Azure.TenantRouting;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.StorageComponent;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class IndexTopologyHandler : CeresTopologyHandler
{
	private class ActivationInfoFactory : ISearchTopologyActivationInfoFactory
	{
		private readonly ISearchTopologyManager manager;

		public ActivationInfoFactory(ISearchTopologyManager manager)
		{
			this.manager = manager;
		}

		public ISearchTopologyActivationInfo Create(string constellationName)
		{
			return SearchSynchronizationProxy.GetInstance(manager.SearchApplication, constellationName);
		}
	}

	private class IndexTopologyHandlerMutex
	{
	}

	private class ClusterAgentWrapper : IIndexClusterManagementAgent
	{
		private readonly SearchTopology topology;

		private readonly ISearchTopologyManager manager;

		private readonly TimeSpan defaultRetryTimeout = TimeSpan.FromSeconds(3.0);

		private readonly TimeSpan defaultConstSleepTime = TimeSpan.FromMilliseconds(100.0);

		private readonly TimeSpan defaultMaxSleepTime = TimeSpan.FromMilliseconds(1000.0);

		public IEnumerable<string> Clusters => RetryWhileNoEndPoint((IIndexClusterManagementAgent agent) => agent.Clusters);

		public ClusterAgentWrapper(SearchTopology topology, ISearchTopologyManager manager)
		{
			this.topology = topology;
			this.manager = manager;
		}

		private T RetryWhileNoEndPoint<T>(Func<IIndexClusterManagementAgent, T> action)
		{
			//IL_0072: Expected O, but got Unknown
			Exception ex = null;
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = defaultConstSleepTime;
			int num = 1;
			while (DateTime.UtcNow - utcNow < defaultRetryTimeout)
			{
				try
				{
					SystemClient systemClient = topology.GetSystemClient();
					try
					{
						IEnumerable<IndexComponent> source = topology.Components.OfType<IndexComponent>();
						string adminAgentName = source.First().AdminAgentName;
						IIndexClusterManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexClusterManagementAgent>(((AbstractSystemClient)systemClient).NodeName, adminAgentName);
						return action(managementAgentClient);
					}
					finally
					{
						((IDisposable)systemClient)?.Dispose();
					}
				}
				catch (ControllerException ex2)
				{
					ControllerException ex3 = ex2;
					ex = (Exception)(object)ex3;
				}
				catch (EndpointNotFoundException ex4)
				{
					ex = ex4;
				}
				catch (ServerTooBusyException ex5)
				{
					ex = ex5;
				}
				catch (InvalidOperationException ex6)
				{
					ex = ex6;
				}
				catch (TimeoutException ex7)
				{
					ex = ex7;
				}
				catch (FaultException ex8)
				{
					throw Extensions.PreserveStackTrace((Exception)ex8);
				}
				catch (CommunicationException ex9)
				{
					ex = ex9;
				}
				timeSpan += defaultConstSleepTime;
				if (timeSpan > defaultMaxSleepTime)
				{
					timeSpan = defaultMaxSleepTime;
				}
				ULS.SendTraceTag(2115795u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Connection problems with index controller. Sleeping {0} ms before next retry.", new object[1] { timeSpan }));
				ULS.SendTraceTag(2115796u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Exception from WCF connection/call: {0}.", new object[1] { ex.Message }));
				Thread.Sleep(timeSpan);
				num++;
			}
			throw Extensions.PreserveStackTrace(ex);
		}

		public bool ClusterIsReadyForFeed(string cluster)
		{
			return RetryWhileNoEndPoint((IIndexClusterManagementAgent agent) => agent.ClusterIsReadyForFeed(cluster));
		}

		public IEnumerable<IndexClusterMemberInfo> Members(string cluster)
		{
			return RetryWhileNoEndPoint((IIndexClusterManagementAgent agent) => agent.Members(cluster));
		}

		public string Primary(string cluster)
		{
			return RetryWhileNoEndPoint((IIndexClusterManagementAgent agent) => agent.Primary(cluster));
		}

		public void SetClusterMembersNotPreferredAsPrimary(IEnumerable<string> hostNames, TimeSpan period)
		{
			RetryWhileNoEndPoint(delegate(IIndexClusterManagementAgent agent)
			{
				agent.SetClusterMembersNotPreferredAsPrimary(hostNames, period);
				return true;
			});
		}
	}

	private static readonly Guid QueryRoutingWriteEndpointsToAzureKillSwitch = new Guid("2a6992e0-cd74-45e4-b7c4-f6d2982ab5ee");

	private static readonly TimeSpan MinWaitIntervalAgentOperations = TimeSpan.FromMilliseconds(50.0);

	private static readonly TimeSpan MaxWaitIntervalAgentOperations = TimeSpan.FromSeconds(5.0);

	private static StaticState tenantPartitioningState;

	private static StaticState tenantRoutingState;

	private readonly IndexTopologyHandlerMutex mutex = new IndexTopologyHandlerMutex();

	private readonly ITopologyConfiguration config;

	private readonly IIndexSystemModelFactory indexSystemModelFactory;

	private readonly ISearchTopologyActivationInfoFactory activationInfoFactory;

	private readonly IIndexSystemRepository indexSystemRepository;

	private readonly ITenantDatabaseRepository tenantDatabase;

	private readonly ISearchSchemaDatabase searchSchemaDatabase;

	private readonly bool rethrowExceptions;

	internal IRepartitionInfo RepartitionInfoOverride { private get; set; }

	internal long? LastIndexConfigChangeTimeOverride { private get; set; }

	internal DateTime? LastSchemaChangeTimeOverride { private get; set; }

	private IRepartitionInfo RepartitionInfo => RepartitionInfoOverride ?? SearchSynchronizationProxy.GetInstance(Manager.SearchApplication, base.ConstellationName);

	private long LastIndexConfigChangeTime
	{
		get
		{
			if (LastIndexConfigChangeTimeOverride.HasValue)
			{
				return LastIndexConfigChangeTimeOverride.Value;
			}
			return new Schema(Manager.SearchApplication).LastForceIndexConfigUpdateTime.Ticks;
		}
	}

	private DateTime LastSchemaChangeTime
	{
		get
		{
			if (LastSchemaChangeTimeOverride.HasValue)
			{
				return LastSchemaChangeTimeOverride.Value;
			}
			return new Schema(Manager.SearchApplication).LastChangeTime;
		}
	}

	public IndexTopologyHandler(ISearchTopologyManager manager, ITopologyConfiguration config, SearchTopology topology)
		: this(manager, config, new IndexSystemModelFactoryWrapper(manager.SearchApplication), new ActivationInfoFactory(manager), null, (IIndexSystemRepository)new CachingIndexSystemRepository((IIndexSystemRepository)(object)new IndexSystemRepository(manager.SearchApplicationAccessor, topology.ConstellationName), (IClock)new SystemClock(), config.TenantPartitioningClientCacheTTL), new SearchSchemaDatabase(manager.SqlSession), rethrowExceptions: false, topology)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		tenantDatabase = (ITenantDatabaseRepository)(object)new TenantDatabaseRepository(Manager.SearchApplicationAccessor, indexSystemRepository, config);
	}

	internal IndexTopologyHandler(ISearchTopologyManager manager, ITopologyConfiguration config, IIndexSystemModelFactory indexSystemModelFactory, ISearchTopologyActivationInfoFactory activationInfoFactory, ITenantDatabaseRepository tenantDatabase, IIndexSystemRepository indexSystemRepository, ISearchSchemaDatabase searchSchemaDatabase, bool rethrowExceptions, SearchTopology topology)
		: base(manager, typeof(IndexComponent), topology)
	{
		this.config = config;
		this.indexSystemModelFactory = indexSystemModelFactory;
		this.rethrowExceptions = rethrowExceptions;
		this.activationInfoFactory = activationInfoFactory;
		this.indexSystemRepository = indexSystemRepository;
		this.tenantDatabase = tenantDatabase;
		this.searchSchemaDatabase = searchSchemaDatabase;
	}

	protected virtual void Sleep(TimeSpan time)
	{
		Thread.Sleep(time);
	}

	public override void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
		base.Validate(previousTopology, newTopology);
		if (previousTopology != null && previousTopology.ComponentCount > 0)
		{
			lock (mutex)
			{
				new IndexTopologyValidator(previousTopology, newTopology, GetIndexControllerManagementAgent(newTopology)).Validate();
			}
		}
	}

	public override void ReadyComponents(IEnumerable<Component> components)
	{
		base.ReadyComponents(components);
		ULS.SendTraceTag(1677510u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ready components with {0} components.", components.Count());
	}

	private IList<SearchIndexSystemInfo> GenerateDefaults(ISearchTopology topology)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (topology == null || topology.ComponentCount == 0)
		{
			ULS.SendTraceTag(18449749u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler.GenerateDefaults returns empty list of index systems since topology is empty or not set", topology);
			return new List<SearchIndexSystemInfo>();
		}
		return new IndexSystemGenerator(Manager.SearchApplicationAccessor.ApplicationName, DatabaseHelper.GetPartitions(topology), config).Generate().ToList();
	}

	private List<SearchIndexSystemInfo> GenerateIndexSystems(ISearchTopology topology)
	{
		List<SearchIndexSystemInfo> list = indexSystemRepository.GetAll().ToList();
		if (!list.Any())
		{
			ULS.SendTraceTag(18449750u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler got no index systems from MSSIndexSystemData, generating based on topology {0}", topology);
			list = GenerateDefaults(topology).ToList();
			ULS.SendTraceTag(18449751u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IndexTopologyHandler generated defaults based on topology: {0}", string.Join(",", list));
			foreach (SearchIndexSystemInfo item in list)
			{
				indexSystemRepository.Add(item);
			}
		}
		return list;
	}

	public override void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		ULS.SendTraceTag(2495323u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting to execute Index RedistributeData method, constellation {0}.", base.ConstellationName);
		if (Manager.SearchApplication.FullConstellationScaleoutState == FullConstellationState.Transitioning && newTopology.ConstellationType == ConstellationTypes.Full && previousTopology != null)
		{
			ScaleOutIndexTopology(previousTopology, newTopology);
			return;
		}
		lock (mutex)
		{
			Lazy<IndexSystemSchema> schema = new Lazy<IndexSystemSchema>(indexSystemModelFactory.CreateSchema);
			UpdateSchemaConfiguration(schema);
			List<SearchIndexSystemInfo> list = GenerateIndexSystems(previousTopology);
			IIndexClusterManagementAgent indexClusterManagementAgent = GetIndexClusterManagementAgent(newTopology);
			IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(newTopology);
			IndexSystemMerger val = new IndexSystemMerger((IIndexSystemChecker)new IndexSystemChecker(indexClusterManagementAgent, indexControllerManagementAgent), IndexSystemGenerator.DefaultIndexSystemName(Manager.SearchApplicationAccessor.ApplicationName, (IndexSystemIndexType)1), !VariantConfiguration.IsFeatureEnabled((ExpFeatureId)86));
			List<SearchIndexSystemInfo> list2 = val.Merge(GenerateDefaults(newTopology), (IList<SearchIndexSystemInfo>)list, DatabaseHelper.GetPartitions(newTopology)).ToList();
			RepartitionInfo.ResetCancelingRepartitioning();
			long lastIndexConfigChangeTime = LastIndexConfigChangeTime;
			DeleteIndexSystems(indexControllerManagementAgent, list2, newTopology);
			IndexStatusChangeRequest indexStatusChangeRequest = Manager.SettingsSearchApi.GetIndexStatusChangeRequest();
			ULS.SendTraceTag(2115782u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "after db call, the parameters are: updatePause={0}, pauseVal={1}, updateMaintainSnapshots={2}, maintainSnapshotsVal={3}, resetIndex={4}, constellation={5}", indexStatusChangeRequest.updatePause, indexStatusChangeRequest.pauseVal, indexStatusChangeRequest.updateMaintainSnapshots, indexStatusChangeRequest.maintainSnapshotsVal, indexStatusChangeRequest.resetIndex, base.ConstellationName);
			List<string> list3 = FindIndexSystemsToRepartition(indexControllerManagementAgent, list, list2);
			if (indexStatusChangeRequest.resetIndex)
			{
				ResetIndexSystems(indexControllerManagementAgent, list2, newTopology);
			}
			try
			{
				if (RepartitionInfo.IsRepartitioningOngoing)
				{
					CompleteRepartitioning(newTopology, list2, indexStatusChangeRequest, schema);
				}
				List<string> list4 = CreateMissingIndexSystems(indexControllerManagementAgent, newTopology, list2, indexStatusChangeRequest, schema);
				HashSet<string> hashSet = new HashSet<string>();
				CollectionUtils.AddAll<string, string>((ICollection<string>)hashSet, (IEnumerable<string>)list4);
				CollectionUtils.AddAll<string, string>((ICollection<string>)hashSet, (IEnumerable<string>)list3);
				UpdateIndexSystems(indexControllerManagementAgent, previousTopology, newTopology, list2, list, indexStatusChangeRequest, lastIndexConfigChangeTime, hashSet, schema);
				val.ApplyChanges(indexSystemRepository, (IList<SearchIndexSystemInfo>)list2);
			}
			catch (Exception ex)
			{
				if (rethrowExceptions)
				{
					throw;
				}
				ULS.SendTraceTag(2142484u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Problem when updating index: {0} with stacktrace: {1}, constellation {2}", ex.Message, ex.StackTrace, base.ConstellationName);
			}
			CheckPauseCompletion(indexControllerManagementAgent, list2);
			foreach (SearchIndexSystemInfo item in list2)
			{
				if (list3.Contains(item.IndexSystemName))
				{
					Repartition(indexControllerManagementAgent, previousTopology, newTopology, item, indexStatusChangeRequest, schema);
				}
			}
			using (TenantMappingAdminComponents tenantMappingAdminComponents = new TenantMappingAdminComponents(Manager.SearchApplicationAccessor, newTopology, tenantDatabase, config, indexSystemRepository))
			{
				tenantPartitioningState = TenantPartitioningSynchronizeTasks.DoIteration((IAdminComponents)(object)tenantMappingAdminComponents, tenantPartitioningState);
			}
			RegisterQueryEndpoints(previousTopology != null);
		}
		ULS.SendTraceTag(20739093u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Finished execution Index RedistributeData method, constellation {0}.", base.ConstellationName);
	}

	private void ScaleOutIndexTopology(SearchTopology previousTopology, SearchTopology newTopology)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		ULS.SendTraceTag(24261065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting to execute ScaleIndexTopology method, constellation {0}.", base.ConstellationName);
		if (Flighting.IsFeatureEnabled("TWSNoPauseScaleOut"))
		{
			ULS.SendTraceTag(25809347u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "TWSNoPauseScaleOut enabled, skipping pause state check");
		}
		else
		{
			ULS.SendTraceTag(25809348u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "TWSNoPauseScaleOut is not enabled, checking pause state");
			if (!Manager.SettingsSearchApi.IsIndexPauseCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 128))
			{
				throw new SystemException("Index system is unpaused when initiating index scaleout, must be paused for external request.");
			}
		}
		lock (mutex)
		{
			Lazy<IndexSystemSchema> schema = new Lazy<IndexSystemSchema>(indexSystemModelFactory.CreateSchema);
			UpdateSchemaConfiguration(schema);
			List<SearchIndexSystemInfo> list = GenerateIndexSystems(previousTopology);
			IIndexClusterManagementAgent indexClusterManagementAgent = GetIndexClusterManagementAgent(newTopology);
			IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(newTopology);
			IndexSystemMerger val = new IndexSystemMerger((IIndexSystemChecker)new IndexSystemChecker(indexClusterManagementAgent, indexControllerManagementAgent), IndexSystemGenerator.DefaultIndexSystemName(Manager.SearchApplicationAccessor.ApplicationName, (IndexSystemIndexType)1), !VariantConfiguration.IsFeatureEnabled((ExpFeatureId)86));
			List<SearchIndexSystemInfo> list2 = val.Merge(GenerateDefaults(newTopology), (IList<SearchIndexSystemInfo>)list, DatabaseHelper.GetPartitions(newTopology)).ToList();
			long lastIndexConfigChangeTime = LastIndexConfigChangeTime;
			DeleteIndexSystems(indexControllerManagementAgent, list2, newTopology);
			IndexStatusChangeRequest indexStatusChangeRequest = Manager.SettingsSearchApi.GetIndexStatusChangeRequest();
			ULS.SendTraceTag(24261067u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "after db call, the parameters are: updatePause={0}, pauseVal={1}, updateMaintainSnapshots={2}, maintainSnapshotsVal={3}, resetIndex={4}, constellation={5}", indexStatusChangeRequest.updatePause, indexStatusChangeRequest.pauseVal, indexStatusChangeRequest.updateMaintainSnapshots, indexStatusChangeRequest.maintainSnapshotsVal, indexStatusChangeRequest.resetIndex, base.ConstellationName);
			try
			{
				List<string> list3 = CreateMissingIndexSystems(indexControllerManagementAgent, newTopology, list2, indexStatusChangeRequest, schema);
				HashSet<string> hashSet = new HashSet<string>();
				CollectionUtils.AddAll<string, string>((ICollection<string>)hashSet, (IEnumerable<string>)list3);
				UpdateIndexSystems(indexControllerManagementAgent, previousTopology, newTopology, list2, list, indexStatusChangeRequest, lastIndexConfigChangeTime, hashSet, schema);
				val.ApplyChanges(indexSystemRepository, (IList<SearchIndexSystemInfo>)list2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24261068u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Problem when updating index: {0} with stacktrace: {1}, constellation {2}", ex.Message, ex.StackTrace, base.ConstellationName);
				if (rethrowExceptions)
				{
					throw;
				}
			}
			RegisterQueryEndpoints(previousTopology != null);
			Manager.SearchApplication.FullConstellationScaleoutState = FullConstellationState.Transitioned;
			((SPPersistedObject)Manager.SearchApplication).Update();
		}
		ULS.SendTraceTag(24261069u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Finished execution ScaleIndexTopology method, constellation {0}.", base.ConstellationName);
	}

	private void RegisterQueryEndpoints(bool forceRun)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(QueryRoutingWriteEndpointsToAzureKillSwitch, "3/3/2016", "FAST_QueryRoutingWriteEndpointsToAzure"))
		{
			ULS.SendTraceTag(18360010u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FAST_QueryRoutingWriteEndpointsToAzure kill switch ({0}) has been activated, skipping upload of query endpoints to Azure", QueryRoutingWriteEndpointsToAzureKillSwitch);
		}
		else
		{
			if (!SearchAdminUtils.IsSpo())
			{
				return;
			}
			tenantRoutingState = (StaticState)((!forceRun) ? (((object)tenantRoutingState) ?? ((object)new StaticState())) : ((object)new StaticState()));
			if (!tenantRoutingState.ShouldRun((IClock)new SystemClock(), TimeSpan.FromMinutes(30.0)))
			{
				return;
			}
			TenantRoutingClient val = TenantRoutingClient.CreateTenantRoutingClient(Manager.SearchApplication.GetAzureApiConfiguration(local: true), (IAzureCredentialsService)(object)new AzureCredentialsService(), Manager.SystemManager.NodeName, (Func<IAzureApiConfiguration>)null);
			try
			{
				if (val == null)
				{
					return;
				}
				List<EndpointConfiguration> list = new List<EndpointConfiguration>();
				foreach (ISearchTopology activeTopology in Manager.SearchApplication.ActiveTopologies)
				{
					EndpointConfiguration val2 = new EndpointConfiguration();
					val2.ConstellationName = activeTopology.ConstellationName;
					EndpointConfiguration val3 = val2;
					QueryProcessingTopologyHandler.GetImsAddresses(activeTopology.ConstellationName, activeTopology, val3.QueryEndpoints, new List<string>());
					list.Add(val3);
				}
				val.RegisterEndpointConfigurations((IList<EndpointConfiguration>)list);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void UpdateSchemaConfiguration(Lazy<IndexSystemSchema> schema)
	{
		DateTime lastSchemaChangeTime = LastSchemaChangeTime;
		DateTime lastModifiedTime = searchSchemaDatabase.GetLastModifiedTime();
		if (lastModifiedTime < lastSchemaChangeTime)
		{
			ULS.SendTraceTag(6328918u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Schema has changed, will trigger update. Timestamp in schema DB is {0} ({1}), timestamp in schema configuration table is {2} ({3})", lastSchemaChangeTime, lastSchemaChangeTime.Ticks, lastModifiedTime, lastModifiedTime.Ticks);
			WriteSchemaToDatabase(schema.Value, lastSchemaChangeTime);
		}
		else
		{
			ULS.SendTraceTag(6328919u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Schema has NOT changed. Timestamp in schema DB is {0} ({1}), timestamp in schema configuration table is {2} ({3}), constellation {4}", lastSchemaChangeTime, lastSchemaChangeTime.Ticks, lastModifiedTime, lastModifiedTime.Ticks, base.ConstellationName);
		}
	}

	private void DeleteIndexSystems(IIndexControllerManagementAgent agent, IList<SearchIndexSystemInfo> indexSystems, ISearchTopology topology)
	{
		if (indexSystems == null || !indexSystems.Any())
		{
			ULS.SendTraceTag(18449752u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IndexTopologyHandler not considering deleting any index systems, since list of expected index systems is empty.");
			return;
		}
		IEnumerable<string> indexSystemNames = ((IIndexManagement)agent).IndexSystemNames;
		IList<string> list = new List<string>();
		foreach (string item in indexSystemNames)
		{
			if (ShouldDeleteIndexSystem(item, indexSystems))
			{
				ULS.SendTraceTag(18449753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler will delete index system {0}", item);
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(18449754u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler.DeleteIndexSystems calling agent to delete index systems: {0}", string.Join(",", list));
			int handle = ((IIndexManagement)agent).DeleteIndexSystems(list.ToArray());
			WaitForHandle(agent, handle);
			ULS.SendTraceTag(18449755u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler.DeleteIndexSystems: agent done deleting index systems, activating topology update now.");
			ActivateUpdates(topology);
			ULS.SendTraceTag(18449756u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "IndexTopologyHandler.DeleteIndexSystems: Updates activated.");
		}
	}

	internal void ResetIndexSystems(IIndexControllerManagementAgent agent, IEnumerable<SearchIndexSystemInfo> indexSystemInfos, SearchTopology topology)
	{
		IList<string> list = new List<string>();
		ITenantDatabaseRepository tenantDatabaseRepository = topology.TenantDatabaseRepository;
		List<string> source = ((IIndexManagement)agent).IndexSystemNames.ToList();
		foreach (SearchIndexSystemInfo indexSystemInfo in indexSystemInfos)
		{
			Func<string, bool> predicate = (string x) => x.Equals(indexSystemInfo.IndexSystemName);
			if (source.Any(predicate))
			{
				ULS.SendTraceTag(2212320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[IndexSystem: {0}] Resetting index in synchronizer.", indexSystemInfo.IndexSystemName);
				list.Add(indexSystemInfo.IndexSystemName);
			}
		}
		try
		{
			int handle = ((IIndexManagement)agent).ResetIndexSystems(list.ToArray());
			WaitForHandle(agent, handle);
			ActivateUpdates((ISearchTopology)topology);
			ULS.SendTraceTag(2212322u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting the reset index is done in the synchronizer, constellation {0}.", base.ConstellationName);
			Manager.SearchApplicationAccessor.SettingsSearchApi.IndexResetRequestCompleted();
			tenantDatabaseRepository[(IndexSystemIndexType)1].Clear();
			tenantDatabaseRepository[(IndexSystemIndexType)2].Clear();
		}
		catch (Exception ex)
		{
			if (rethrowExceptions)
			{
				throw;
			}
			ULS.SendTraceTag(2212321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystems: {0}] Attempt at resetting indexes failed with message: {1}, constellation {2}", string.Join(", ", list), ex.Message, base.ConstellationName);
		}
	}

	private void CompleteRepartitioning(SearchTopology newTopology, List<SearchIndexSystemInfo> indexSystemInfos, IndexStatusChangeRequest indexStatus, Lazy<IndexSystemSchema> schema)
	{
		ULS.SendTraceTag(2488162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completing configuration update for a previously completed/failed repartitioning operation, constellation {0}", base.ConstellationName);
		IndexSystemModel[] array = (IndexSystemModel[])(object)new IndexSystemModel[indexSystemInfos.Count];
		for (int i = 0; i < indexSystemInfos.Count; i++)
		{
			SearchIndexSystemInfo indexSystemInfo = indexSystemInfos[i];
			array[i] = GetModel(indexSystemInfo, schema, newTopology, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0);
		}
		PostCommitOperations(array, newTopology);
	}

	private List<string> CreateMissingIndexSystems(IIndexControllerManagementAgent agent, SearchTopology newTopology, IEnumerable<SearchIndexSystemInfo> indexSystemInfos, IndexStatusChangeRequest indexStatus, Lazy<IndexSystemSchema> schema)
	{
		IList<IndexSystemModel> list = new List<IndexSystemModel>();
		List<string> source = ((IIndexManagement)agent).IndexSystemNames.ToList();
		foreach (SearchIndexSystemInfo indexSystemInfo in indexSystemInfos)
		{
			Func<string, bool> predicate = (string x) => x.Equals(indexSystemInfo.IndexSystemName);
			if (!source.Any(predicate))
			{
				ULS.SendTraceTag(2115788u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystem: {0}] Not found. Creating new model", indexSystemInfo.IndexSystemName);
				list.Add(GetModel(indexSystemInfo, schema, newTopology, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0));
			}
		}
		if (list.Count > 0)
		{
			int num = ((IIndexManagement)agent).CreateIndexSystems(list.ToArray(), (string)null);
			WaitForHandle(agent, num);
			((IAsyncOperations)agent).GetBoolReturnValue(num);
			ActivateUpdates((ISearchTopology)newTopology);
		}
		return list.Select((IndexSystemModel m) => m.Name).ToList();
	}

	private void UpdateIndexSystems(IIndexControllerManagementAgent agent, SearchTopology previousTopology, SearchTopology newTopology, List<SearchIndexSystemInfo> indexSystemInfos, List<SearchIndexSystemInfo> previousIndexSystemInfos, IndexStatusChangeRequest indexStatus, long lastChangeTime, HashSet<string> indexSystemsToIgnore, Lazy<IndexSystemSchema> schema)
	{
		ULS.SendTraceTag(2115785u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking whether index systems need to be updated (time={0}, maintainSnapshots={1}, paused={2}, connectionString={3}), constellation {4}", lastChangeTime, indexStatus.maintainSnapshotsVal, indexStatus.pauseVal, SqlSession.GetConnectionStringForLogging(Manager.SearchAdminDatabaseConnectionString), base.ConstellationName);
		IList<string> list = ((IIndexManagement)agent).NeedUpdateForIndexSystems((IList<IndexSystemUpdateState>)((IEnumerable<SearchIndexSystemInfo>)indexSystemInfos).Select((Func<SearchIndexSystemInfo, IndexSystemUpdateState>)((SearchIndexSystemInfo i) => new IndexSystemUpdateState(i.IndexSystemName, lastChangeTime, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0, Manager.SearchAdminDatabaseConnectionString))).ToList());
		List<IndexSystemModel> list2 = new List<IndexSystemModel>();
		foreach (SearchIndexSystemInfo indexSystemInfo in indexSystemInfos.Where((SearchIndexSystemInfo i) => !indexSystemsToIgnore.Contains(i.IndexSystemName)))
		{
			IndexSystemModel model = GetModel(indexSystemInfo, schema, newTopology, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0);
			if (list.Contains(indexSystemInfo.IndexSystemName))
			{
				ULS.SendTraceTag(6423757u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Index system {0} needs update because lastChangeTime/maintainSnapshots/pause/connectionString has changed, constellation {1}", indexSystemInfo.IndexSystemName, base.ConstellationName);
				model.LastUpdated = lastChangeTime;
				list2.Add(model);
			}
			else if (previousTopology != null)
			{
				IndexSystemModel obj = null;
				SearchIndexSystemInfo val = previousIndexSystemInfos.FirstOrDefault((SearchIndexSystemInfo x) => x.IndexSystemName.Equals(indexSystemInfo.IndexSystemName));
				if (val != null)
				{
					obj = GetModel(val, schema, previousTopology, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0);
				}
				else
				{
					ULS.SendTraceTag(6651914u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Index system {0} was not found in previous topology, marking for update", indexSystemInfo.IndexSystemName);
				}
				if (!((object)model).Equals((object)obj))
				{
					ULS.SendTraceTag(6423758u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Index system {0} needs update because the index system model has changed", indexSystemInfo.IndexSystemName);
					list2.Add(model);
				}
			}
		}
		ULS.SendTraceTag(2115786u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Index systems that need update: [{0}], constellation {1}", string.Join(", ", list2.Select((IndexSystemModel m) => m.Name)), base.ConstellationName);
		if (list2.Count > 0)
		{
			int num = ((IIndexManagement)agent).UpdateIndexSystems(list2.ToArray());
			WaitForHandle(agent, num);
			if (((IAsyncOperations)agent).GetBoolReturnValue(num))
			{
				ActivateUpdates((ISearchTopology)newTopology);
			}
		}
		ULS.SendTraceTag(2115789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting that pause is applied with maintainsnapshotsVal={0} and pauseVal={1}", indexStatus.maintainSnapshotsVal, indexStatus.pauseVal);
		Manager.SettingsSearchApi.IndexPauseChangeRequestApplied(indexStatus.maintainSnapshotsVal, indexStatus.pauseVal);
	}

	private void CheckPauseCompletion(IIndexControllerManagementAgent agent, IEnumerable<SearchIndexSystemInfo> indexSystemInfos)
	{
		IsPausingCompletionExpected isPausingCompletionExpected = Manager.SettingsSearchApi.IndexIsPauseCompletionExpected();
		ULS.SendTraceTag(2115790u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Checked whether pause is expected. Return values are: isMaintainSnapshotCompletionExpected={0}, isMaintainSnapshoting={1}, isPauseCompletionExpected={2}, isPausing={3}, currentPauseReasong={4}, constellation {5}", isPausingCompletionExpected.isMaintainSnapshotsCompletionExpected, isPausingCompletionExpected.isMaintainSnapshoting, isPausingCompletionExpected.isPauseCompletionExpected, isPausingCompletionExpected.isPausing, isPausingCompletionExpected.currentPauseReasons, base.ConstellationName);
		if (isPausingCompletionExpected.isMaintainSnapshotsCompletionExpected)
		{
			if (isPausingCompletionExpected.isMaintainSnapshoting)
			{
				if (indexSystemInfos.All((SearchIndexSystemInfo x) => ((IIndexBackupRestore)agent).IsMaintainSnapshots(x.IndexSystemName)))
				{
					Manager.SettingsSearchApi.IndexPauseChangeRequestCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE);
					ULS.SendTraceTag(2115793u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The synchronizer is now done processing the maintain snapshots request.");
				}
			}
			else if (indexSystemInfos.All((SearchIndexSystemInfo x) => ((IIndexBackupRestore)agent).IsReleaseSnapshots(x.IndexSystemName)))
			{
				Manager.SettingsSearchApi.IndexPauseChangeRequestCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE);
				ULS.SendTraceTag(2115794u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The synchronizer is now done processing the release snapshots request.");
			}
		}
		if (!isPausingCompletionExpected.isPauseCompletionExpected)
		{
			return;
		}
		if (isPausingCompletionExpected.isPausing)
		{
			if ((isPausingCompletionExpected.currentPauseReasons == 2) ? indexSystemInfos.All((SearchIndexSystemInfo x) => ((IIndexBackupRestore)agent).IsPausedForBackup(x.IndexSystemName)) : indexSystemInfos.All((SearchIndexSystemInfo x) => ((IIndexBackupRestore)agent).IsPaused(x.IndexSystemName)))
			{
				Manager.SearchApplicationAccessor.SettingsSearchApi.IndexPauseChangeRequestCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS);
				ULS.SendTraceTag(2115791u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The synchronizer is now done processing the pause request.");
			}
		}
		else if (indexSystemInfos.All((SearchIndexSystemInfo x) => ((IIndexBackupRestore)agent).IsResumed(x.IndexSystemName)))
		{
			Manager.SearchApplicationAccessor.SettingsSearchApi.IndexPauseChangeRequestCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS);
			ULS.SendTraceTag(2115792u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The synchronizer is now done processing the resume request.");
		}
	}

	private bool NeedRepartitioning(IIndexControllerManagementAgent agent, SearchIndexSystemInfo indexSystem, IEnumerable<SearchIndexSystemInfo> existingIndexSystems)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (SearchIndexSystemInfo existingIndexSystem in existingIndexSystems)
			{
				if (existingIndexSystem.Ordinal == indexSystem.Ordinal && existingIndexSystem.Type == indexSystem.Type && existingIndexSystem.IndexPartitions.Count < indexSystem.IndexPartitions.Count)
				{
					return !((IIndexRepartitioning)agent).IsEmptyIndex(existingIndexSystem.IndexSystemName);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4468825u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Concat("Failed: ", ex, " Constellation ", base.ConstellationName));
		}
		return false;
	}

	private List<string> FindIndexSystemsToRepartition(IIndexControllerManagementAgent agent, List<SearchIndexSystemInfo> previousIndexSystems, List<SearchIndexSystemInfo> newIndexSystems)
	{
		List<string> list = new List<string>();
		foreach (SearchIndexSystemInfo newIndexSystem in newIndexSystems)
		{
			try
			{
				if (NeedRepartitioning(agent, newIndexSystem, previousIndexSystems))
				{
					list.Add(newIndexSystem.IndexSystemName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2454753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "[IndexSystem: {0}] Got exception while checking for repartitioning: {1} with stacktrace: {2}, constellation {3}", newIndexSystem.IndexSystemName, ex.Message, ex.StackTrace, base.ConstellationName);
				throw;
			}
		}
		return list;
	}

	private void Repartition(IIndexControllerManagementAgent agent, SearchTopology previousTopology, SearchTopology newTopology, SearchIndexSystemInfo indexSystemInfo, IndexStatusChangeRequest indexStatus, Lazy<IndexSystemSchema> schema)
	{
		if (!Manager.SettingsSearchApi.IsIndexPauseCompleted(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 512))
		{
			throw new SystemException("[IndexSystem: {0}] System is unpaused when initiating index repartitioning.");
		}
		IndexSystemModel model = GetModel(indexSystemInfo, schema, newTopology, indexStatus.maintainSnapshotsVal > 0, pause: true);
		ULS.SendTraceTag(2168330u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystem: {0}] Initiating index data repartitioning", model.Name);
		RepartitionInfo.ResetCancelingRepartitioning();
		ISearchTopologyActivationInfo searchTopologyActivationInfo = activationInfoFactory.Create(base.ConstellationName);
		searchTopologyActivationInfo.SetActivationMarker(SearchTopologyActivationMarkers.IndexRedistributeDataStarted);
		RepartitionInfo.SetOngoingRepartitioning();
		int handle = ((IIndexRepartitioning)agent).InitiateRepartitioning(model);
		WaitForHandle(agent, handle);
		ActivateUpdates((ISearchTopology)newTopology);
		int num = WaitForRepartitioningToComplete(previousTopology, newTopology, model.Name);
		indexStatus = Manager.SettingsSearchApi.GetIndexStatusChangeRequest();
		IndexSystemModel model2 = GetModel(indexSystemInfo, schema, newTopology, indexStatus.maintainSnapshotsVal > 0, indexStatus.pauseVal > 0);
		switch (num)
		{
		case 100:
			ULS.SendTraceTag(2168333u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystem: {0}] Index data repartitioning completed in the index components for index system ", model2.Name);
			PostCommitOperations((IndexSystemModel[])(object)new IndexSystemModel[1] { model2 }, newTopology);
			break;
		case -1:
			ULS.SendTraceTag(2168334u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystem: {0}] Index data repartitioning failed for index system ", model2.Name);
			AbortStep(model2, newTopology);
			throw new SystemException($"[IndexSystem: {indexSystemInfo.IndexSystemName}] Redistribution of data failed for Index components.");
		case -2:
			ULS.SendTraceTag(2168335u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexSystem: {0}] Index data repartitioning failed", indexSystemInfo.IndexSystemName);
			AbortStep(model2, newTopology);
			throw new SystemException($"[IndexSystem: {indexSystemInfo.IndexSystemName}] Redistribution of data failed due to internal problem in the index controller.");
		}
	}

	private void AbortStep(IndexSystemModel model, SearchTopology topology)
	{
		ISearchTopologyActivationInfo searchTopologyActivationInfo = activationInfoFactory.Create(base.ConstellationName);
		if (searchTopologyActivationInfo.ActivationFailurePoint >= SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady)
		{
			PostCommitOperations((IndexSystemModel[])(object)new IndexSystemModel[1] { model }, topology);
			return;
		}
		IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(topology);
		int handle = ((IIndexRepartitioning)indexControllerManagementAgent).AbortRepartitioning(model.Name);
		WaitForHandle(indexControllerManagementAgent, handle);
		ActivateUpdates((ISearchTopology)topology);
		RepartitionInfo.ResetOngoingRepartitioning();
	}

	private void PostCommitOperations(IndexSystemModel[] models, SearchTopology topology)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			try
			{
				SystemClient systemClient = topology.GetSystemClient();
				try
				{
					IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(topology);
					foreach (IndexSystemModel val in models)
					{
						((IIndexRepartitioning)indexControllerManagementAgent).RepartitioningComplete(val);
					}
					int handle = ((IIndexManagement)indexControllerManagementAgent).UpdateIndexSystems(models);
					WaitForHandle(indexControllerManagementAgent, handle);
					ActivateUpdates((AbstractSystemClient)(object)systemClient);
					RepartitionInfo.ResetOngoingRepartitioning();
					break;
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception)
			{
				if (rethrowExceptions)
				{
					throw;
				}
				ULS.SendTraceTag(2488192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failure in performing configuration update after repartitioning completed on Index components, retrying in 10 seconds");
				if (stopwatch.ElapsedMilliseconds > 600000)
				{
					ULS.SendTraceTag(2488193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed performing configuration update after repartitioning completed on Index components after trying for 10 minutes, will be retried again later, constellation {0}", base.ConstellationName);
					break;
				}
			}
			Sleep(TimeSpan.FromSeconds(10.0));
		}
	}

	private int WaitForRepartitioningToComplete(SearchTopology previousTopology, SearchTopology newTopology, string indexSystemName)
	{
		Sleep(TimeSpan.FromSeconds(10.0));
		while (true)
		{
			int currentRepartitionState = GetCurrentRepartitionState(newTopology, indexSystemName);
			switch (currentRepartitionState)
			{
			case 1:
			{
				ULS.SendTraceTag(2488194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Index data repartitioning is about to start a irreversible commit, constellation {0}", base.ConstellationName);
				if (RepartitionInfo.IsRepartitioningCanceling)
				{
					ULS.SendTraceTag(2488195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cancelling repartitioning because of a previously placed request, constellation {0}", base.ConstellationName);
					return -1;
				}
				IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(newTopology);
				ISearchTopologyActivationInfo searchTopologyActivationInfo = activationInfoFactory.Create(base.ConstellationName);
				searchTopologyActivationInfo.SetActivationMarker(SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady);
				ULS.SendTraceTag(2488196u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Signaling the repartitioning process to start the commit phase, constellation {0}", base.ConstellationName);
				((IIndexRepartitioning)indexControllerManagementAgent).StartRepartitionCommitPhase(indexSystemName);
				Sleep(TimeSpan.FromMinutes(1.0));
				break;
			}
			default:
				return currentRepartitionState;
			case 0:
				ULS.SendTraceTag(2168336u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Index data repartitioning in progress. Will continue polling. Constellation {0}", base.ConstellationName);
				Sleep(TimeSpan.FromMinutes(1.0));
				break;
			}
		}
	}

	private int GetCurrentRepartitionState(SearchTopology topology, string indexSystemName)
	{
		Exception ex = null;
		int num = 20;
		for (int i = 1; i <= num; i++)
		{
			try
			{
				IIndexControllerManagementAgent indexControllerManagementAgent = GetIndexControllerManagementAgent(topology);
				int repartitioningState = ((IIndexRepartitioning)indexControllerManagementAgent).GetRepartitioningState(indexSystemName);
				if (repartitioningState != -2)
				{
					return repartitioningState;
				}
				if (repartitioningState == -2 && i == num)
				{
					return -2;
				}
			}
			catch (Exception ex2)
			{
				if (rethrowExceptions)
				{
					throw;
				}
				ex = ex2;
			}
			Sleep(TimeSpan.FromSeconds(30.0));
		}
		throw Extensions.PreserveStackTrace(ex);
	}

	internal void WaitForHandle(IIndexControllerManagementAgent agent, int handle)
	{
		TimeSpan timeSpan = MinWaitIntervalAgentOperations;
		do
		{
			Sleep(timeSpan);
			timeSpan += timeSpan;
			if (timeSpan > MaxWaitIntervalAgentOperations)
			{
				timeSpan = MaxWaitIntervalAgentOperations;
			}
		}
		while (!((IAsyncOperations)agent).IsFinished(handle));
	}

	internal IndexSystemModel GetModel(SearchIndexSystemInfo indexSystemInfo, Lazy<IndexSystemSchema> schema, ISearchTopology topology, bool maintainSnapshots, bool pause)
	{
		IndexSystemModel val = indexSystemModelFactory.CreateModel(indexSystemInfo, maintainSnapshots, pause);
		IEnumerable<IIndexComponent> indexComponents = topology.GetComponents().OfType<IIndexComponent>();
		val.Topology = (IIndexSystemTopology)(object)IndexTopologyBuilder.BuildRowColumnTopology(indexSystemInfo, indexComponents);
		val.NodeOptions = IndexTopologyBuilder.GetNodeOptions(indexSystemInfo, indexComponents);
		val.Schema = null;
		val.CompressedSchema = null;
		val.SearchAdminDatabaseConnectionString = Manager.SearchAdminDatabaseConnectionString;
		ULS.SendTraceTag(6324291u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting SearchAdminDatabaseConnectionString for index system {0}: {1}", indexSystemInfo.IndexSystemName, SqlSession.GetConnectionStringForLogging(val.SearchAdminDatabaseConnectionString));
		return val;
	}

	internal IIndexClusterManagementAgent GetIndexClusterManagementAgent(SearchTopology topology)
	{
		return (IIndexClusterManagementAgent)(object)new ClusterAgentWrapper(topology, Manager);
	}

	internal IIndexControllerManagementAgent GetIndexControllerManagementAgent(SearchTopology topology)
	{
		return (IIndexControllerManagementAgent)(object)new IndexControllerManagementAgentWrapper(topology, Manager);
	}

	private bool ShouldDeleteIndexSystem(string indexSystem, IEnumerable<SearchIndexSystemInfo> newIndexSystems)
	{
		return !newIndexSystems.Any((SearchIndexSystemInfo x) => x.IndexSystemName.Equals(indexSystem));
	}

	private void WriteSchemaToDatabase(IndexSystemSchema schema, DateTime lastModifiedTime)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(5298010u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Write schema, called from " + Environment.StackTrace);
		}
		byte[] array = SchemaCompressor.CompressSchemaBytes<IndexSystemSchema>(schema);
		int maxVersionsToKeep = (int)Manager.InternalSearchApplication.GetSetting("Schema:" + SearchSetting.Setting_SchemaCatalog_VersionsToKeep);
		ULS.SendTraceTag(5298011u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Storing schema configuration in database, {0} bytes, last modified {1} ({2})", array.Length, lastModifiedTime, lastModifiedTime.Ticks);
		DateTime utcNow = DateTime.UtcNow;
		searchSchemaDatabase.SetSchema(array, lastModifiedTime, maxVersionsToKeep);
		ULS.SendTraceTag(5298012u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Storing schema configuration in database took {0} ms", (int)(DateTime.UtcNow - utcNow).TotalMilliseconds);
	}
}
