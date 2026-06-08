using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPAsyncCache<K, V>
{
	private class CacheRecord<T>
	{
		public DateTime Expires { get; set; }

		public T Value { get; set; }
	}

	private struct WaitCallbackParams
	{
		public K Key { get; set; }

		public SPAsyncCache<K, V> Cache { get; set; }

		public bool RefreshAll { get; set; }
	}

	public delegate V RefreshCallback(K key);

	public delegate IEnumerator<KeyValuePair<K, V>> RefreshAllCallback();

	private DateTime RefreshAllTimeStamp = DateTime.MinValue;

	private object RefreshAllLock = new object();

	private SPVolatileCache<K, CacheRecord<V>> m_Cache;

	internal static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;

	private RefreshCallback RefreshDelegate { get; set; }

	private RefreshAllCallback RefreshAllDelegate { get; set; }

	public V this[K key] => GetValue(key, asynchronous: true);

	public string Name { get; set; }

	public TimeSpan CacheDuration { get; set; }

	public int RetryCount { get; set; }

	public SPAsyncCache(string name, RefreshCallback refreshDelegate)
		: this(name, refreshDelegate, (RefreshAllCallback)null)
	{
	}

	public SPAsyncCache(string name, RefreshCallback refreshDelegate, RefreshAllCallback refreshAllDelegate)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (refreshDelegate == null)
		{
			throw new ArgumentNullException("refreshDelegate");
		}
		ULS.SendTraceTag(1872707u, UlsCategory, ULSTraceLevel.Medium, "Constructed a new async cache named {0}", name);
		Name = name;
		RefreshDelegate = refreshDelegate;
		RefreshAllDelegate = refreshAllDelegate;
		m_Cache = new SPVolatileCache<K, CacheRecord<V>>(name);
		CacheDuration = new TimeSpan(1, 0, 0, 0);
		RetryCount = 1;
	}

	public void PreFetch(bool asynchronous)
	{
		if (RefreshAllDelegate == null)
		{
			throw new InvalidOperationException();
		}
		if (asynchronous)
		{
			QueueUserWorkItemForRefreshAll();
		}
		else
		{
			GetAllValuesNow();
		}
	}

	public V GetValue(K key, bool asynchronous)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		ULS.SendTraceTag(1872708u, UlsCategory, ULSTraceLevel.Verbose, "Looking for a cached value matching {0} in the {1} cache.", key, Name);
		if (!m_Cache.TryGetValueOrFetchDummyValue(key, GetDefaultCacheRecord, out var retval))
		{
			ULS.SendTraceTag(1872709u, UlsCategory, ULSTraceLevel.Verbose, "Cache miss.  The default value will be returned and the cache will be refreshed in the background.");
			if (asynchronous)
			{
				QueueUserWorkItem(key);
				return default(V);
			}
			return GetValueNow(key);
		}
		if (retval.Expires < DateTime.Now)
		{
			ULS.SendTraceTag(1872710u, UlsCategory, ULSTraceLevel.Verbose, "Cache hit (expired).  The stale value will be returned and the cache will be refreshed in the background.  CacheDuration = {0}", CacheDuration);
			retval.Expires = DateTime.Now + CacheDuration;
			if (RefreshAllDelegate == null || !QueueUserWorkItemForRefreshAll())
			{
				QueueUserWorkItem(key);
			}
		}
		else
		{
			ULS.SendTraceTag(1872711u, UlsCategory, ULSTraceLevel.Verbose, "Cache hit.");
		}
		return retval.Value;
	}

	public V PeekValue(K key)
	{
		if (m_Cache.TryGetValue(key, out var retval))
		{
			return retval.Value;
		}
		return default(V);
	}

	public bool Remove(K key)
	{
		return m_Cache.Remove(key);
	}

	private CacheRecord<V> GetDefaultCacheRecord()
	{
		CacheRecord<V> cacheRecord = new CacheRecord<V>();
		cacheRecord.Value = default(V);
		cacheRecord.Expires = DateTime.Now + CacheDuration;
		return cacheRecord;
	}

	private void SetValue(K key, V value)
	{
		ULS.SendTraceTag(1872712u, UlsCategory, ULSTraceLevel.Verbose, "Updating the {0} cache ({1} = {2}).", Name, key, value);
		CacheRecord<V> cacheRecord = new CacheRecord<V>();
		cacheRecord.Value = value;
		cacheRecord.Expires = DateTime.Now + CacheDuration;
		m_Cache[key] = cacheRecord;
	}

	private bool QueueUserWorkItemForRefreshAll()
	{
		lock (RefreshAllLock)
		{
			DateTime now = DateTime.Now;
			if (!(RefreshAllTimeStamp < now - CacheDuration))
			{
				return false;
			}
			RefreshAllTimeStamp = now;
		}
		QueueUserWorkItem(new WaitCallbackParams
		{
			Cache = this,
			RefreshAll = true
		});
		return true;
	}

	private void QueueUserWorkItem(K key)
	{
		QueueUserWorkItem(new WaitCallbackParams
		{
			Key = key,
			Cache = this
		});
	}

	private void QueueUserWorkItem(WaitCallbackParams waitCallbackParams)
	{
		if (!ThreadPool.QueueUserWorkItem(Callback, waitCallbackParams))
		{
			ULS.SendTraceTag(1872713u, UlsCategory, ULSTraceLevel.Unexpected, "A background thread to refresh the {0} key in the {1} cache failed to initialize.", waitCallbackParams.RefreshAll ? "(all)" : waitCallbackParams.Key.ToString(), Name);
		}
	}

	private V GetValueNow(K key)
	{
		ULS.SendTraceTag(1872714u, UlsCategory, ULSTraceLevel.Verbose, "Invoking the refresh callback for the {0} cache (key = {1}).", Name, key);
		V val = RefreshDelegate(key);
		SetValue(key, val);
		return val;
	}

	private void GetAllValuesNow()
	{
		ULS.SendTraceTag(1872715u, UlsCategory, ULSTraceLevel.Verbose, "Invoking the refresh all callback for the {0} cache.", Name);
		IEnumerator<KeyValuePair<K, V>> enumerator = RefreshAllDelegate();
		if (enumerator != null)
		{
			while (enumerator.MoveNext())
			{
				SetValue(enumerator.Current.Key, enumerator.Current.Value);
			}
		}
	}

	private static void Callback(object state)
	{
		try
		{
			bool flag = false;
			WaitCallbackParams waitCallbackParams = (WaitCallbackParams)state;
			K key = waitCallbackParams.Key;
			SPAsyncCache<K, V> cache = waitCallbackParams.Cache;
			for (int i = 0; i < cache.RetryCount; i++)
			{
				if (flag)
				{
					break;
				}
				try
				{
					if (waitCallbackParams.RefreshAll)
					{
						cache.GetAllValuesNow();
					}
					else
					{
						cache.GetValueNow(key);
					}
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1872716u, UlsCategory, ULSTraceLevel.High, ex.ToString());
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1872717u, UlsCategory, ULSTraceLevel.High, ex2.ToString());
		}
	}
}
