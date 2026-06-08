using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal interface IBag<TKey, TValue> : IEnumerable<KeyValuePair<TKey, ICollection<TValue>>>, IEnumerable
{
	ICollection<TKey> Keys { get; }

	IEnumerable<TValue> Values { get; }

	ICollection<TValue> this[TKey key] { get; }

	void Add(TKey key, TValue value);

	bool ContainsKey(TKey key);

	bool Remove(TKey key, TValue value);

	bool RemoveKey(TKey key);

	bool TryGetValue(TKey key, out ICollection<TValue> value);
}
