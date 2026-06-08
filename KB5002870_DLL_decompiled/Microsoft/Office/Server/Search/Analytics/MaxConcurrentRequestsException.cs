using System;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class MaxConcurrentRequestsException : Exception
{
	internal const string ExceptionMessageFormat = "[S2O] Failed due to throttling. Maximum number of concurrent tasks '{0}' has been reached.";

	internal int MaxConcurrentRequests;

	internal MaxConcurrentRequestsException(int maxConcurrentRequests)
		: base($"[S2O] Failed due to throttling. Maximum number of concurrent tasks '{maxConcurrentRequests}' has been reached.")
	{
		MaxConcurrentRequests = maxConcurrentRequests;
	}
}
