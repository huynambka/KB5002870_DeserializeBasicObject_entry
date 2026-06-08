using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchTopologyOperationStatus
{
	Guid OperationId { get; }

	TopologyOperationState OperationState { get; }

	DateTime OperationLastChangeUtc { get; }

	void ClearOperation();

	void UpdateOperationState(TopologyOperationState state, Guid operationId, bool force = false);
}
