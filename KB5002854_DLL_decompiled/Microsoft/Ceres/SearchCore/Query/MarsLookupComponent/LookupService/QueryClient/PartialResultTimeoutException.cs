using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class PartialResultTimeoutException : Exception
{
	public PartialResultTimeoutException(string msg)
		: base(msg)
	{
	}
}
