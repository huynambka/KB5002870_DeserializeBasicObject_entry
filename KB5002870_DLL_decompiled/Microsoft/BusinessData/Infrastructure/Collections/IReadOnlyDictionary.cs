using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure.Collections;

public interface IReadOnlyDictionary<TKey, TValue> : IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	ICollection<TKey> Keys { get; }

	ICollection<TValue> Values { get; }

	TValue this[TKey key] { get; }

	bool ContainsKey(TKey key);

	bool TryGetValue(TKey key, out TValue value);
}
