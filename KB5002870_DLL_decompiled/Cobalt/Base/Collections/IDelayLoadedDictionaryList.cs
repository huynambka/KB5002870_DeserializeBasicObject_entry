using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public interface IDelayLoadedDictionaryList<TKey, TElement, TId> : IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	ICollection<TKey> Keys { get; }

	ICollection<KeyValuePair<TKey, TId>> KeysAndIds { get; }

	TId GetElementId(TKey key);

	bool TryGetElementId(TKey key, out TId id);

	TKey GetElementKey(int index);

	TKey GetElementKey(TElement element);

	IEnumerable<KeyValuePair<TKey, ValueTuple<TId, TElement>>> EnumerateGreaterThanOrEqual(TKey key);

	IEnumerable<KeyValuePair<TKey, ValueTuple<TId, TElement>>> EnumerateLessThanOrEqual(TKey key);

	bool ContainsKey(TKey key);

	TElement GetLoadedElement(TKey key, bool nullIfNotExist);

	bool IsLoaded(TKey key);

	void SetLoaded(TKey key, TElement element);

	void Add(TKey key, TElement element);

	void RemoveAt(TKey key);

	IDelayLoadedDictionaryList<TKey, TElement, TId> Clone2();
}
