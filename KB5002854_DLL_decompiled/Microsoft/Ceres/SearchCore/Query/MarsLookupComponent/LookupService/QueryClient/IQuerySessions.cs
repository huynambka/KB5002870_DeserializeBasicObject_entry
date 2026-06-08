using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public interface IQuerySessions
{
	void AssignQueryRequestId(IQueryTask task);

	void RegisterTaskWithService(IQueryTask task, Guid serviceId);

	void ServiceRetracted(Guid serviceId);
}
