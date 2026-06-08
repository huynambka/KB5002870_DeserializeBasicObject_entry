using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true, ConcurrencyMode = ConcurrencyMode.Multiple)]
internal sealed class IndexNodeQueryClient : IIndexNodeQueryClient
{
	private readonly LogContext log = new LogContext(typeof(IndexNodeQueryClient));

	private readonly Guid clientId;

	private readonly QuerySessions querySessions;

	private MarsLookupComponent component;

	public Guid ClientId => clientId;

	public IndexNodeQueryClient(Guid clientId, QuerySessions querySessions, MarsLookupComponent component)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.clientId = clientId;
		this.querySessions = querySessions;
		this.component = component;
	}

	public void QueryExecutionCompleted(List<IIndexNodeQueryResult> results)
	{
		foreach (IIndexNodeQueryResult result in results)
		{
			querySessions.QueryCompleted(result);
		}
	}

	public void QueryExecutionFailed(IIndexNodeQueryRequest failedRequest, Exception failCause)
	{
		querySessions.QueryFailed(failedRequest, failCause);
	}

	public void IndexStateUpdated(IEnumerable<CellStatus> cellStatuses)
	{
		component.UpdateIndexCellStatuses(cellStatuses);
	}
}
