using System;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal class IndexedGetter<TKey, TValue> : IIndexedGetter<TKey, TValue>
{
	private Func<TKey, TValue> get;

	public TValue this[TKey key] => get(key);

	public IndexedGetter(Func<TKey, TValue> getCallback)
	{
		get = getCallback;
	}
}
