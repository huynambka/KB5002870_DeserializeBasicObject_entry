using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchTopologyOperationsQueue
{
	string QueueName { get; }

	int Count { get; }

	List<string> ExcludedHosts { get; }

	List<SearchTopologyOperation> GetAllOperations();

	bool EnqueueOperation(SearchTopologyOperation operation);

	SearchTopologyOperation PeekAndAddSyncIfEmpty();

	bool RemoveOperation(Guid operationId);

	bool IsNextOperationHostname(string hostname);

	SearchTopologyOperation PeekOperation();

	SearchTopologyOperation GetOperation(Guid operationId);

	void RequeueOperation(Guid operationIdToRemove, SearchTopologyOperation operationToAdd, bool overrideExistingOperation = false);

	void ClearExcludedHosts();

	void ExcludeHost(string hostname);

	void RemoveExcludedHost(string hostname);
}
