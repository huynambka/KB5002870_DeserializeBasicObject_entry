using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base.Collections;

public class SerializedSortedArray<TKey, TValue> : ISortedDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TKey : IComparable<TKey>
{
	private readonly SerializedArray<TKey> _keys;

	private readonly SerializedArray<TValue> _values;

	private readonly Comparer<TKey> _keyComparer;

	public int Count => _keys.Count;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			int num = IndexOfKey(key);
			if (num < 0)
			{
				throw new KeyNotFoundException();
			}
			return _values[num];
		}
		set
		{
			int num = IndexOfKey(key);
			if (num >= 0)
			{
				_values[num] = value;
				return;
			}
			int num2 = ~num;
			if (num2 > Count)
			{
				throw new ShipAssertFailedException();
			}
			_keys.Insert(num2, key);
			_values.Insert(num2, value);
		}
	}

	public ICollection<TKey> Keys => _keys;

	public ICollection<TValue> Values => _values;

	public int SearchCompares { get; private set; }

	public event EventHandler<EventArgs> UpdateEvent;

	public SerializedSortedArray(int keyLength, int valueLength, Comparer<TKey> keyComparer, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		_keyComparer = keyComparer;
		_keys = new SerializedArray<TKey>(keyLength, keySerializer);
		_values = new SerializedArray<TValue>(valueLength, valueSerializer);
		SerializedArray<TValue> values = _values;
		EventHandler<EventArgs> value = delegate
		{
			RaiseUpdateEvent();
		};
		values.UpdateEvent += value;
	}

	public SerializedSortedArray(int keyLength, int valueLength, IEnumerable<KeyValuePair<TKey, TValue>> items, Comparer<TKey> keyComparer, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		_keyComparer = keyComparer;
		_keys = new SerializedArray<TKey>(keyLength, items.Select((KeyValuePair<TKey, TValue> x) => x.Key).EnsureSorted<TKey, ArgumentException>(allowDuplicates: false), keySerializer);
		_values = new SerializedArray<TValue>(valueLength, items.Select((KeyValuePair<TKey, TValue> x) => x.Value).EnsureSorted<TValue, ArgumentException>(allowDuplicates: false), valueSerializer);
		_values.UpdateEvent += delegate
		{
			RaiseUpdateEvent();
		};
	}

	public SerializedSortedArray(int keyLength, int valueLength, Atom data, Comparer<TKey> keyComparer, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		SerializedSortedListSerialization serializedSortedListSerialization = CobaltSerializable.Deserialize<SerializedSortedListSerialization>(data);
		_keyComparer = keyComparer;
		_keys = new SerializedArray<TKey>(keyLength, serializedSortedListSerialization.Keys, keySerializer);
		_values = new SerializedArray<TValue>(valueLength, serializedSortedListSerialization.Values, valueSerializer);
		if (_keys.Count != _values.Count)
		{
			throw new ErrorExceptionTag(23942657u, ErrorValue.InvalidSerialization);
		}
		_values.UpdateEvent += delegate
		{
			RaiseUpdateEvent();
		};
	}

	public SerializedSortedArray(Atom data, Comparer<TKey> keyComparer, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		SerializedSortedListSerialization serializedSortedListSerialization = CobaltSerializable.Deserialize<SerializedSortedListSerialization>(data);
		_keyComparer = keyComparer;
		_keys = new SerializedArray<TKey>(serializedSortedListSerialization.Keys, keySerializer);
		_values = new SerializedArray<TValue>(serializedSortedListSerialization.Values, valueSerializer);
		if (_keys.Count != _values.Count)
		{
			throw new ErrorExceptionTag(24160066u, ErrorValue.InvalidSerialization);
		}
		_values.UpdateEvent += delegate
		{
			RaiseUpdateEvent();
		};
	}

	private SerializedSortedArray(SerializedSortedArray<TKey, TValue> source)
	{
		_keyComparer = source._keyComparer;
		_keys = source._keys.Clone();
		_values = source._values.Clone();
		SerializedArray<TValue> values = _values;
		EventHandler<EventArgs> value = delegate
		{
			RaiseUpdateEvent();
		};
		values.UpdateEvent += value;
	}

	public static void GetMetricsFromSerialization(Atom data, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer, out SerializedArrayMetrics keyMetrics, out SerializedArrayMetrics valueMetrics)
	{
		SerializedSortedListSerialization serializedSortedListSerialization = CobaltSerializable.Deserialize<SerializedSortedListSerialization>(data);
		ImmutableSerializedArray<TKey> immutableSerializedArray = new ImmutableSerializedArray<TKey>(serializedSortedListSerialization.Keys, keySerializer);
		ImmutableSerializedArray<TValue> immutableSerializedArray2 = new ImmutableSerializedArray<TValue>(serializedSortedListSerialization.Values, valueSerializer);
		if (immutableSerializedArray.Count != immutableSerializedArray2.Count)
		{
			throw new ErrorExceptionTag(24160067u, ErrorValue.InvalidSerialization);
		}
		keyMetrics = immutableSerializedArray.GetMetrics();
		valueMetrics = immutableSerializedArray2.GetMetrics();
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_keys.GetHashCode(), _values.GetHashCode());
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _keys.Zip(_values, (TKey k, TValue v) => new KeyValuePair<TKey, TValue>(k, v)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_keys.Clear();
		_values.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(value, item.Value);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		if (!EqualityComparer<TValue>.Default.Equals(value, item.Value))
		{
			return false;
		}
		Remove(item.Key);
		return true;
	}

	public bool ContainsKey(TKey key)
	{
		int num = IndexOfKey(key);
		return num >= 0;
	}

	public void Add(TKey key, TValue value)
	{
		int num = IndexOfKey(key);
		if (num >= 0)
		{
			throw new ArgumentException("An element with the same key already exists");
		}
		int num2 = ~num;
		if (num2 > Count)
		{
			throw new ShipAssertFailedException();
		}
		_keys.Insert(num2, key);
		_values.Insert(num2, value);
	}

	public bool Remove(TKey key)
	{
		int num = IndexOfKey(key);
		if (num < 0)
		{
			return false;
		}
		_keys.RemoveAt(num);
		_values.RemoveAt(num);
		return true;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		int num = IndexOfKey(key);
		if (num < 0)
		{
			value = default(TValue);
			return false;
		}
		value = _values[num];
		return true;
	}

	public KeyValuePair<TKey, TValue> GetAtIndex(int index)
	{
		return new KeyValuePair<TKey, TValue>(_keys[index], _values[index]);
	}

	public void SetAtIndex(int index, TValue value)
	{
		_values[index] = value;
	}

	public int IndexOfKey(TKey key)
	{
		int compares;
		int result = _keys.BinarySearch(key, _keyComparer, out compares);
		checked
		{
			SearchCompares += compares;
			return result;
		}
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key)
	{
		int index = IndexOfKey(key);
		if (index < 0)
		{
			index = ~index;
		}
		for (; index < Count; index = checked(index + 1))
		{
			yield return new KeyValuePair<TKey, TValue>(_keys[index], _values[index]);
		}
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key)
	{
		int index = IndexOfKey(key);
		checked
		{
			if (index < 0)
			{
				index = ~index;
				index--;
			}
			while (index >= 0)
			{
				yield return new KeyValuePair<TKey, TValue>(_keys[index], _values[index]);
				index--;
			}
		}
	}

	public void RemoveAt(int index)
	{
		_keys.RemoveAt(index);
		_values.RemoveAt(index);
	}

	public Atom Serialize()
	{
		SerializedSortedListSerialization serializedSortedListSerialization = new SerializedSortedListSerialization();
		serializedSortedListSerialization.Keys = _keys.Serialize();
		serializedSortedListSerialization.Values = _values.Serialize();
		return CobaltSerializable.Serialize(serializedSortedListSerialization);
	}

	public bool IsOversizeByKey(TKey key)
	{
		int index = IndexOfKey(key);
		if (!_keys.IsOversize(index))
		{
			return _values.IsOversize(index);
		}
		return true;
	}

	protected void RaiseUpdateEvent()
	{
		if (this.UpdateEvent != null)
		{
			this.UpdateEvent(this, EventArgs.Empty);
		}
	}

	public SerializedSortedArray<TKey, TValue> Clone()
	{
		return new SerializedSortedArray<TKey, TValue>(this);
	}
}
