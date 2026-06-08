using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPVolatileCache<K, V> : SPCache<K, V>
{
	private ConcurrentDictionary<K, V> m_Cache = new ConcurrentDictionary<K, V>();

	public int Count => m_Cache.Count;

	public K[] Keys
	{
		get
		{
			ICollection<K> keys = m_Cache.Keys;
			K[] array = new K[keys.Count];
			keys.CopyTo(array, 0);
			return array;
		}
	}

	public V[] Values
	{
		get
		{
			ICollection<V> values = m_Cache.Values;
			V[] array = new V[values.Count];
			values.CopyTo(array, 0);
			return array;
		}
	}

	public SPVolatileCache()
		: this((string)null)
	{
	}

	public SPVolatileCache(string cacheName)
	{
		Enabled = true;
	}

	public bool ContainsKey(K key)
	{
		return m_Cache.ContainsKey(key);
	}

	protected override V GetValue(K key)
	{
		if (m_Cache.TryGetValue(key, out var value))
		{
			return value;
		}
		return default(V);
	}

	protected override void SetValue(K key, V value)
	{
		m_Cache[key] = value;
	}

	internal bool FindAndAddValue(K key, V value)
	{
		return m_Cache.TryAdd(key, value);
	}

	internal bool Remove(K key, out V value)
	{
		value = default(V);
		if (!Enabled)
		{
			return false;
		}
		return m_Cache.TryRemove(key, out value);
	}

	protected override bool RemoveByKey(K key)
	{
		V value;
		return m_Cache.TryRemove(key, out value);
	}

	internal override bool Invalidate(K key)
	{
		return Remove(key);
	}

	internal void Clear()
	{
		m_Cache = new ConcurrentDictionary<K, V>();
	}

	internal bool TryGetValue(K key, out V retval)
	{
		return m_Cache.TryGetValue(key, out retval);
	}

	internal bool TryGetValueOrFetchDummyValue(K key, Func<V> fetchDummyValueDelegate, out V retval)
	{
		bool flag = TryGetValue(key, out retval);
		if (!flag && fetchDummyValueDelegate != null)
		{
			flag = m_Cache.TryGetValue(key, out retval);
			if (!flag)
			{
				retval = fetchDummyValueDelegate();
				m_Cache[key] = retval;
			}
		}
		return flag;
	}

	internal V[] GetAllValuesAndClear()
	{
		ICollection<V> values = m_Cache.Values;
		V[] array = new V[values.Count];
		values.CopyTo(array, 0);
		Clear();
		return array;
	}
}
