using System;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class CacheItem<TKey>
{
	public TKey Value { get; set; }

	public DateTime LastAddValueTime { get; set; }
}
