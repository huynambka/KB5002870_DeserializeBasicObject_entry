using System;
using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QueryServiceStatus
{
	private readonly LogContext log = new LogContext(typeof(QueryServiceStatus));

	private readonly ConcurrentDictionary<Guid, IQueryTask> activeQueryTasks = new ConcurrentDictionary<Guid, IQueryTask>();

	private readonly Guid serviceId;

	public QueryServiceStatus(Guid id)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		serviceId = id;
	}

	public void Register(IQueryTask task)
	{
		task.QueryServiceId = serviceId;
		if (!activeQueryTasks.TryAdd(task.QueryRequestId, task))
		{
			ULS.SendTraceTag(2401236u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not register active query task {0} to query service {1}.", new object[2] { task.QueryRequestId, serviceId }));
		}
		else if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(2401237u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Query task {0} registered for service {1}", new object[2] { task.QueryRequestId, serviceId }));
		}
	}

	public void Unregister(IQueryTask task)
	{
		if (!activeQueryTasks.TryRemove(task.QueryRequestId, out var value))
		{
			ULS.SendTraceTag(2401238u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not remove active query task {0} to query service {1}.", new object[2] { task.QueryRequestId, serviceId }));
			return;
		}
		if (value != task)
		{
			ULS.SendTraceTag(2401239u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Unregister task {0} for service {1} is not the correct instance", new object[2] { task.QueryRequestId, serviceId }));
			return;
		}
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(2401240u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Query task {0} completed for service {1}", new object[2] { task.QueryRequestId, serviceId }));
		}
		task.QueryServiceId = Guid.Empty;
	}

	public void ServiceRetracted()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		StaleServiceReferenceException exception = new StaleServiceReferenceException(string.Format(CultureInfo.InvariantCulture, "Query service {0} is not available.", new object[1] { serviceId }));
		foreach (Guid key in activeQueryTasks.Keys)
		{
			if (activeQueryTasks.TryRemove(key, out var value))
			{
				value.Failed((Exception)(object)exception);
				ULS.SendTraceTag(2401241u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Failing query task {0} since the IIndexNodeQueryService was retracted.", new object[1] { key }));
			}
		}
	}
}
