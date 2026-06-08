using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

internal class ReadOnlyDictionary<TKey, TValue> : DictionaryBase<TKey, TValue>
{
	private readonly IDictionary<TKey, TValue> _dictionary;

	public override int Count => _dictionary.Count;

	public override TValue this[TKey key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			throw new NotSupportedException("Collection is R/O");
		}
	}

	public override ICollection<TKey> Keys => _dictionary.Keys.AsReadOnlyCollection();

	public override ICollection<TValue> Values => _dictionary.Values.AsReadOnlyCollection();

	public ReadOnlyDictionary(IDictionary<TKey, TValue> dictionary)
	{
		_dictionary = dictionary;
	}

	public override IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	public override bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.Contains(item);
	}

	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		_dictionary.CopyTo(array, arrayIndex);
	}

	public override bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public override bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}
}
