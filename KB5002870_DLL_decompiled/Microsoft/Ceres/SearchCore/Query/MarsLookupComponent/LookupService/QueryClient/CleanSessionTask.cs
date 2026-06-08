using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class CleanSessionTask
{
	public QuerySession Session { get; private set; }

	public bool Recycle { get; private set; }

	public TimeSpan Timeout { get; private set; }

	public CleanSessionTask(QuerySession session, bool recycle, TimeSpan timeout)
	{
		Session = session;
		Recycle = recycle;
		Timeout = timeout;
	}
}
