using System;

namespace Microsoft.AnalysisServices.Streaming.Azure;

internal interface IInMemoryCache<T> : IDisposable
{
	T AddOrGetExisting(string key, Func<T> calculateValueToAdd, TimeSpan expirationDuration);
}
