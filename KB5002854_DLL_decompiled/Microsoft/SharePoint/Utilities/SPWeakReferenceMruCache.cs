using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPWeakReferenceMruCache<TKey, TValue> where TValue : class
{
	private sealed class CacheItem
	{
		public TKey Key;

		public TValue Value;

		public int Generation;

		public long ExpiresAfterUtcTicks;

		public CacheItem(TKey key, TValue value, long expiresAfterUtcTicks)
		{
			Key = key;
			Value = value;
			Generation = 0;
			ExpiresAfterUtcTicks = expiresAfterUtcTicks;
		}
	}

	private sealed class MruCacheItemsList
	{
		private int _index;

		private CacheItem[] _items;

		private int _generation;

		public bool IsFull => _index >= _items.Length;

		public MruCacheItemsList(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			_items = new CacheItem[capacity];
		}

		public void Add(CacheItem cacheItem)
		{
			if (IsFull)
			{
				throw new InvalidOperationException("The list is full.");
			}
			_items[_index++] = cacheItem;
			cacheItem.Generation = _generation;
		}

		public void Reset(int generation)
		{
			_index = 0;
			_generation = generation;
		}

		public void CopyTo(SPWeakReferenceDictionary<TKey, CacheItem> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			for (int i = 0; i < _index; i++)
			{
				CacheItem cacheItem = _items[i];
				if (cacheItem != null)
				{
					dictionary.Add(cacheItem.Key, cacheItem);
				}
			}
		}
	}

	private const int InitialGeneration = 0;

	private string _name;

	private int _currentGeneration;

	private SPWeakReferenceDictionary<TKey, CacheItem> m_WeakCache;

	private int _strongReferenceCapacity;

	private MruCacheItemsList _currentMruList;

	private MruCacheItemsList _mruList1;

	private MruCacheItemsList _mruList2;

	private readonly object m_WriteLock = new object();

	public SPWeakReferenceMruCache(string name, int minimumCapacity, int maximumCapacity)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (minimumCapacity < 0)
		{
			throw new ArgumentOutOfRangeException("minimumCapacity");
		}
		if (maximumCapacity < minimumCapacity)
		{
			throw new ArgumentOutOfRangeException("maximumCapacity");
		}
		if (minimumCapacity > 0)
		{
			maximumCapacity = Math.Max(maximumCapacity, 5 * minimumCapacity / 2);
		}
		_name = name;
		_currentGeneration = 0;
		_strongReferenceCapacity = minimumCapacity;
		if (_strongReferenceCapacity > 0)
		{
			_mruList1 = new MruCacheItemsList(_strongReferenceCapacity);
			_mruList2 = new MruCacheItemsList(_strongReferenceCapacity);
			_currentMruList = _mruList1;
		}
		m_WeakCache = new SPWeakReferenceDictionary<TKey, CacheItem>(maximumCapacity);
	}

	public virtual bool TryGetValue(TKey key, out TValue value)
	{
		if (key == null)
		{
			value = null;
			return false;
		}
		CacheItem value2;
		bool flag = m_WeakCache.TryGetValue(key, out value2);
		if (flag && IsValid(value2))
		{
			value = value2.Value;
			if (value2.Generation != _currentGeneration)
			{
				lock (m_WriteLock)
				{
					if (value2.Generation != _currentGeneration)
					{
						AddStrongReference(value2);
					}
				}
			}
		}
		else
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
			{
				if (flag)
				{
					ULS.SendTraceTag(4546911u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Item is found but has expired.");
				}
				else
				{
					ULS.SendTraceTag(4546912u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Item is not found.");
				}
			}
			flag = false;
			value = null;
		}
		return flag;
	}

	public virtual void Add(TKey key, TValue value, DateTime expiresAfter)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(886281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Inserting item '{0}' into MRU cache '{1}'", key, _name);
		}
		CacheItem cacheItem = new CacheItem(key, value, expiresAfter.ToUniversalTime().Ticks);
		lock (m_WriteLock)
		{
			AddStrongReference(cacheItem);
			AddWeakReference(cacheItem);
		}
	}

	private bool IsValid(CacheItem item)
	{
		return DateTime.UtcNow.Ticks <= item.ExpiresAfterUtcTicks;
	}

	private void AddStrongReference(CacheItem cacheItem)
	{
		if (_strongReferenceCapacity <= 0)
		{
			return;
		}
		if (_currentMruList.IsFull)
		{
			if (_currentGeneration == int.MaxValue)
			{
				_currentGeneration = 0;
			}
			else
			{
				_currentGeneration++;
			}
			_currentMruList = ((_currentMruList == _mruList1) ? _mruList2 : _mruList1);
			_currentMruList.Reset(_currentGeneration);
		}
		_currentMruList.Add(cacheItem);
	}

	private void AddWeakReference(CacheItem cacheItem)
	{
		if (m_WeakCache.Capacity > 0)
		{
			if (m_WeakCache.Count >= m_WeakCache.Capacity)
			{
				Trim();
			}
			m_WeakCache.Add(cacheItem.Key, cacheItem);
		}
	}

	private void Trim()
	{
		ULS.SendTraceTag(886282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Trimming cache '{0}'", _name);
		using (new SPMonitoredScope("TrimMruCache:" + _name))
		{
			SPWeakReferenceDictionary<TKey, CacheItem> sPWeakReferenceDictionary = new SPWeakReferenceDictionary<TKey, CacheItem>(m_WeakCache.Capacity);
			if (_strongReferenceCapacity > 0)
			{
				MruCacheItemsList mruCacheItemsList = ((_currentMruList == _mruList1) ? _mruList2 : _mruList1);
				mruCacheItemsList.CopyTo(sPWeakReferenceDictionary);
				_currentMruList.CopyTo(sPWeakReferenceDictionary);
			}
			m_WeakCache = sPWeakReferenceDictionary;
		}
	}
}
