using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

[Serializable]
public class DoNotUseThisImmutableDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public class Builder
	{
		private Dictionary<TKey, TValue> _dictionary;

		public int Count => _dictionary.Count;

		public TValue this[TKey key]
		{
			get
			{
				return _dictionary[key];
			}
			set
			{
				_dictionary[key] = value;
			}
		}

		public Builder(DoNotUseThisImmutableDictionary<TKey, TValue> from = null)
		{
			if (from != null)
			{
				_dictionary = from._dictionary.ToDictionary((KeyValuePair<TKey, TValue> x) => x.Key, (KeyValuePair<TKey, TValue> x) => x.Value);
			}
			else
			{
				_dictionary = new Dictionary<TKey, TValue>();
			}
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _dictionary.TryGetValue(key, out value);
		}

		public void Add(TKey key, TValue value)
		{
			_dictionary.Add(key, value);
		}

		public void SetItem(TKey key, TValue value)
		{
			_dictionary[key] = value;
		}

		public void Remove(TKey key)
		{
			_dictionary.Remove(key);
		}

		public bool ContainsKey(TKey key)
		{
			return _dictionary.ContainsKey(key);
		}

		public DoNotUseThisImmutableDictionary<TKey, TValue> ToImmutable()
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			_dictionary = null;
			return new DoNotUseThisImmutableDictionary<TKey, TValue>(dictionary);
		}
	}

	public static readonly DoNotUseThisImmutableDictionary<TKey, TValue> Empty = new DoNotUseThisImmutableDictionary<TKey, TValue>();

	private readonly Dictionary<TKey, TValue> _dictionary;

	public int Count => _dictionary.Count;

	public bool IsReadOnly => true;

	public TValue this[TKey key] => _dictionary[key];

	public ICollection<TKey> Keys => _dictionary.Keys;

	public ICollection<TValue> Values => _dictionary.Values;

	private DoNotUseThisImmutableDictionary()
	{
		_dictionary = new Dictionary<TKey, TValue>();
	}

	private DoNotUseThisImmutableDictionary(Dictionary<TKey, TValue> dictionary)
	{
		_dictionary = dictionary;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_dictionary).GetEnumerator();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.Contains(item);
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public Builder ToBuilder()
	{
		return new Builder(this);
	}

	public DoNotUseThisImmutableDictionary<TKey, TValue> SetItemX(TKey key, TValue value)
	{
		Builder builder = new Builder(this);
		builder.SetItem(key, value);
		return builder.ToImmutable();
	}

	public DoNotUseThisImmutableDictionary<TKey, TValue> AddX(TKey key, TValue value)
	{
		Builder builder = new Builder(this);
		builder.Add(key, value);
		return builder.ToImmutable();
	}

	public DoNotUseThisImmutableDictionary<TKey, TValue> RemoveX(TKey key)
	{
		Builder builder = new Builder(this);
		builder.Remove(key);
		return builder.ToImmutable();
	}
}
