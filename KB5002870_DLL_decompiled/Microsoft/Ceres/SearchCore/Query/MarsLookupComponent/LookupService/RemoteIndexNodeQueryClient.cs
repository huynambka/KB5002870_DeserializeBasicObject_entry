using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class RemoteIndexNodeQueryClient : RemoteQueryBase<IIndexNodeQueryClient>, IIndexNodeQueryClient
{
	public Guid ClientId => DoRemoteOperation("ClientId", (IIndexNodeQueryClient x) => x.ClientId);

	public RemoteIndexNodeQueryClient(string clientEndpoint, IWcfTransportConfigurator transportConfigurator)
		: base(clientEndpoint, transportConfigurator, "QueryDispatchClient")
	{
	}

	public void QueryExecutionCompleted(List<IIndexNodeQueryResult> results)
	{
		DoRemoteOperation("QueryExecutionCompleted", delegate(IIndexNodeQueryClient x)
		{
			x.QueryExecutionCompleted(results);
		});
	}

	public void QueryExecutionFailed(IIndexNodeQueryRequest request, Exception failCause)
	{
		DoRemoteOperation("QueryExecutionFailed", delegate(IIndexNodeQueryClient x)
		{
			x.QueryExecutionFailed(request, failCause);
		});
	}

	public void IndexStateUpdated(IEnumerable<CellStatus> cellStatuses)
	{
		DoRemoteOperation("IndexStateUpdated", delegate(IIndexNodeQueryClient x)
		{
			x.IndexStateUpdated(cellStatuses);
		});
	}
}
