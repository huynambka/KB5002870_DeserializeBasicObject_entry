using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class PreemptionException : Exception
{
	public PreemptionException(string msg)
		: base(msg)
	{
	}
}
