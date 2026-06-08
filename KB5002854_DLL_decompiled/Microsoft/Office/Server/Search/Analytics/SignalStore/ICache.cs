using System;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal interface ICache<TKey, TValue>
{
	int NumberOfItems { get; }

	TValue Lookup(TKey key, Func<TKey, TValue> addValueOnCacheMiss, bool invalidate = false, TimeSpan? timeToInvalidateLimit = null);
}
