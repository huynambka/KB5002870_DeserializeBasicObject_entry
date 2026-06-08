using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public interface IQuerySession
{
	RequestLoadMap LoadMap { get; }

	int Iteration { get; }

	void RequestCompleted(IQueryTask task);

	void IssuingRequest(IQueryTask task);

	Guid? TrySetWinner(Guid groupId, IQueryTask task);
}
