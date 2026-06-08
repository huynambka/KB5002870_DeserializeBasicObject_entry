using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public interface ISortedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	KeyValuePair<TKey, TValue> GetAtIndex(int index);

	void SetAtIndex(int index, TValue value);

	int IndexOfKey(TKey key);

	IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key);

	IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key);
}
