using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Utilities;

internal class ThreadSafeDictionary<TKey, TValue> : ThreadSafeCollection<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	protected IDictionary<TKey, TValue> Dictionary => (IDictionary<TKey, TValue>)base.Collection;

	public TValue this[TKey key]
	{
		get
		{
			TValue value = default(TValue);
			PerformReadOperation(delegate
			{
				value = Dictionary[key];
			});
			return value;
		}
		set
		{
			PerformWriteOperation(delegate
			{
				Dictionary[key] = value;
			});
		}
	}

	public ICollection<TKey> Keys
	{
		get
		{
			ICollection<TKey> keys = null;
			PerformReadOperation(delegate
			{
				keys = Dictionary.Keys;
			});
			return keys;
		}
	}

	public ICollection<TValue> Values
	{
		get
		{
			ICollection<TValue> values = null;
			PerformReadOperation(delegate
			{
				values = Dictionary.Values;
			});
			return values;
		}
	}

	public ThreadSafeDictionary()
		: this(0)
	{
	}

	public ThreadSafeDictionary(int capacity)
		: this(capacity, (IEqualityComparer<TKey>)null)
	{
	}

	public ThreadSafeDictionary(int capacity, IEqualityComparer<TKey> comparer)
		: this(capacity, comparer, -1)
	{
	}

	public ThreadSafeDictionary(int capacity, IEqualityComparer<TKey> comparer, int timeOut)
		: base((ICollection<KeyValuePair<TKey, TValue>>)new Dictionary<TKey, TValue>(capacity, comparer), timeOut)
	{
	}

	public ThreadSafeDictionary(IDictionary<TKey, TValue> dictionary)
		: this(dictionary, -1)
	{
	}

	public ThreadSafeDictionary(IDictionary<TKey, TValue> dictionary, int timeOut)
		: base((ICollection<KeyValuePair<TKey, TValue>>)dictionary, timeOut)
	{
	}

	public void Add(TKey key, TValue value)
	{
		PerformWriteOperation(delegate
		{
			Dictionary.Add(key, value);
		});
	}

	public bool ContainsKey(TKey key)
	{
		bool fContains = false;
		PerformReadOperation(delegate
		{
			fContains = Dictionary.ContainsKey(key);
		});
		return fContains;
	}

	public bool Remove(TKey key)
	{
		bool fRemoved = false;
		PerformWriteOperation(delegate
		{
			fRemoved = Dictionary.Remove(key);
		});
		return fRemoved;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		bool fFound = false;
		TValue _value = default(TValue);
		PerformReadOperation(delegate
		{
			fFound = Dictionary.TryGetValue(key, out _value);
		});
		value = _value;
		return fFound;
	}
}
