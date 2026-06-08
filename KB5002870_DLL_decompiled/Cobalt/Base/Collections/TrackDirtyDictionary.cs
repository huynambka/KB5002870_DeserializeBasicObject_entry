using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class TrackDirtyDictionary<TKey, TValue> : DictionaryBase<TKey, TValue> where TValue : class
{
	private HashSet<TKey> _tombstones;

	private readonly Dictionary<TKey, TrackDirty<TValue>> _dictionary = new Dictionary<TKey, TrackDirty<TValue>>();

	public override int Count => _dictionary.Count;

	public override bool IsReadOnly => false;

	public override TValue this[TKey key]
	{
		get
		{
			if (!_dictionary.TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException();
			}
			return value.Value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			_dictionary[key] = new TrackDirty<TValue>(value, dirty: true);
			RemoveTombstone(key);
		}
	}

	public override ICollection<TKey> Keys => _dictionary.Keys;

	public override ICollection<TValue> Values
	{
		get
		{
			throw new NotSupportedException("Use normal enumeration of keyvalues instead");
		}
	}

	public bool IsDirty
	{
		get
		{
			if (!_dictionary.Values.Any((TrackDirty<TValue> value) => value.Dirty))
			{
				return _tombstones != null;
			}
			return true;
		}
	}

	public IEnumerable<ValueTuple<TKey, TrackDirty<TValue>>> Entries
	{
		get
		{
			if (_tombstones == null)
			{
				return _dictionary.Select((KeyValuePair<TKey, TrackDirty<TValue>> kv) => new ValueTuple<TKey, TrackDirty<TValue>>(kv.Key, kv.Value));
			}
			return _dictionary.Select((KeyValuePair<TKey, TrackDirty<TValue>> kv) => new ValueTuple<TKey, TrackDirty<TValue>>(kv.Key, kv.Value)).Concat(_tombstones.Select((TKey key) => new ValueTuple<TKey, TrackDirty<TValue>>(key, new TrackDirty<TValue>(null, dirty: true))));
		}
	}

	public override IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.Select((KeyValuePair<TKey, TrackDirty<TValue>> kv) => new KeyValuePair<TKey, TValue>(kv.Key, kv.Value.Value)).GetEnumerator();
	}

	public override void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public override void Clear()
	{
		Clear(dirtyAfterClear: true);
	}

	public override bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return ContainsKey(item.Key);
	}

	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public override bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return Remove(item.Key);
	}

	public override bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public override void Add(TKey key, TValue value)
	{
		Add(key, value, dirty: true);
	}

	public override bool Remove(TKey key)
	{
		if (!_dictionary.TryGetValue(key, out var _))
		{
			return false;
		}
		_dictionary.Remove(key);
		AddTombstone(key);
		return true;
	}

	public override bool TryGetValue(TKey key, out TValue value)
	{
		if (!_dictionary.TryGetValue(key, out var value2))
		{
			value = null;
			return false;
		}
		value = value2.Value;
		return true;
	}

	public void Add(TKey key, TValue value, bool dirty, bool okIfExists = false)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (_dictionary.TryGetValue(key, out var _) && !okIfExists)
		{
			throw new ArgumentException("Key already exists");
		}
		_dictionary[key] = new TrackDirty<TValue>(value, dirty);
		RemoveTombstone(key);
	}

	public void Clear(bool dirtyAfterClear)
	{
		if (dirtyAfterClear)
		{
			foreach (TKey key in _dictionary.Keys)
			{
				AddTombstone(key);
			}
			_dictionary.Clear();
		}
		else
		{
			_dictionary.Clear();
			_tombstones = null;
		}
	}

	public void ClearDirty()
	{
		KeyValuePair<TKey, TrackDirty<TValue>>[] array = _dictionary.Where((KeyValuePair<TKey, TrackDirty<TValue>> kv) => kv.Value.Dirty).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			KeyValuePair<TKey, TrackDirty<TValue>> keyValuePair = array[num];
			_dictionary[keyValuePair.Key] = new TrackDirty<TValue>(keyValuePair.Value.Value, dirty: false);
		}
		_tombstones = null;
	}

	private void AddTombstone(TKey key)
	{
		if (_tombstones == null)
		{
			_tombstones = new HashSet<TKey>();
		}
		_tombstones.Add(key);
	}

	private bool IsTombstoned(TKey key)
	{
		if (_tombstones != null)
		{
			return _tombstones.Contains(key);
		}
		return false;
	}

	private void RemoveTombstone(TKey key)
	{
		if (_tombstones != null)
		{
			_tombstones.Remove(key);
			if (_tombstones.Count == 0)
			{
				_tombstones = null;
			}
		}
	}
}
