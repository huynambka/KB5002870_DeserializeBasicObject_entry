using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.GenerationController;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchTopologyManager
{
	IPersistenceLayer Storage { get; }

	ApplicationAdminLayer Admin { get; }

	ICollection<SearchTopology> Topologies { get; }

	SearchTopology ActiveDefaultTopology { get; }

	SearchTopology ActiveTopology { get; }

	IEnumerable<SearchTopology> ActiveTopologies { get; }

	SearchServiceApplication SearchApplication { get; }

	IInternalSearchServiceApplication InternalSearchApplication { get; }

	ISearchServiceApplicationAccessor SearchApplicationAccessor { get; }

	AbstractSystemClient SystemManager { get; }

	SearchApi SettingsSearchApi { get; }

	bool IsAnyTopologyActivationInProgress { get; }

	bool IsRemoveAllNodesInProgress { get; }

	IDbSession SqlSession { get; }

	string SearchAdminDatabaseConnectionString { get; }

	string SystemName { get; }

	string ConstellationNameForRemoveAllNodesInProgress { get; }

	bool IsTopologyActivationInProgress(string constellationName);

	IIndexControllerManagementAgent GetIndexControllerManagementAgent(string adminAgentName);

	IIndexClusterManagementAgent GetIndexClusterManagementAgent(string adminAgentName);

	IGenerationControllerAgent GetGenerationControllerAgent();

	bool IsRollbackPending(string constellationName);

	bool IsSearchTopologyOperationFinished(Guid operationId, string constellationName);

	ISearchTopology Create();

	ISearchTopology Create(ConstellationTypes constellationType);

	ISearchTopology Create(ConstellationTypes constellationType, bool activate);

	ISearchTopology Create(ISearchTopology existing);

	ISearchTopology CreateDefaultTopology(string serverName);

	SystemClient GetSystemClient();

	SystemClient GetSystemClient(string ConstellationName);

	SearchTopology GetTopology(Guid topologyId);

	SearchTopology GetActiveTopology(string constellationName);

	void Activate(ISearchTopology topology);

	IEnumerable<ISearchTopologyHandler> CreateTopologyHandlers(SearchTopology searchTopology);

	void SetTopologyState(SearchTopology previousTopology, SearchTopology activatingTopology, SearchTopologyStateActions action);

	void Reconnect();
}
