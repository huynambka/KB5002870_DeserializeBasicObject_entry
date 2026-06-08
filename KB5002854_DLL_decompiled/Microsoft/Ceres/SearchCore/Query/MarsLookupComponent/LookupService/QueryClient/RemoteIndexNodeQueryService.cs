using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class RemoteIndexNodeQueryService : RemoteQueryBase<IIndexNodeQueryService>, IIndexNodeQueryService
{
	public RemoteIndexNodeQueryService(string endpoint, IWcfTransportConfigurator transportConfigurator)
		: base(endpoint, transportConfigurator, "QueryDispatchService")
	{
	}

	public void BeginExecuteQuery(List<IIndexNodeQueryRequest> requests)
	{
		DoRemoteOperation("BeginExecuteQuery", delegate(IIndexNodeQueryService x)
		{
			x.BeginExecuteQuery(requests);
		});
	}

	public void RequestAllStatuses(Guid id)
	{
		DoRemoteOperation("RequestAllStatuses", delegate(IIndexNodeQueryService x)
		{
			x.RequestAllStatuses(id);
		});
	}
}
