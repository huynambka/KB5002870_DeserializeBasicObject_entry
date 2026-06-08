using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Timers;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class UserContextCache : IDisposable
{
	private static long CLEANUP_TIMER_MS = 60000L;

	private readonly Dictionary<string, UserContextPropertiesItem> cache;

	private ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

	private System.Timers.Timer cleanupTimer;

	private double defaultCacheItemExpirationInMilliSeconds;

	private object isCleaning = new object();

	private long cacheHits;

	private long cacheMisses;

	internal long CacheHits => Interlocked.Read(ref cacheHits);

	internal long CacheMisses => Interlocked.Read(ref cacheMisses);

	internal double DefaultCacheItemExpirationInMilliSeconds
	{
		set
		{
			if (defaultCacheItemExpirationInMilliSeconds < 0.0)
			{
				defaultCacheItemExpirationInMilliSeconds = CLEANUP_TIMER_MS;
			}
			else
			{
				defaultCacheItemExpirationInMilliSeconds = value;
			}
		}
	}

	public int Count => cache.Count;

	public object this[string key]
	{
		get
		{
			return Get(key);
		}
		set
		{
			Insert(key, value, 0.0);
		}
	}

	public UserContextCache(double defaultCacheItemExpirationInMilliSeconds)
	{
		DefaultCacheItemExpirationInMilliSeconds = defaultCacheItemExpirationInMilliSeconds;
		cache = new Dictionary<string, UserContextPropertiesItem>();
	}

	public void Clear()
	{
		try
		{
			rwLock.EnterWriteLock();
			try
			{
				cache.Clear();
				Interlocked.Exchange(ref cacheMisses, 0L);
				Interlocked.Exchange(ref cacheHits, 0L);
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
		}
		catch (ApplicationException ex)
		{
			ULS.SendExceptionTag(1719034421u, ULSCat.msoulscat_SEARCH_Query, ex);
		}
	}

	public void Add(string key, object value)
	{
		Insert(key, value, 0.0);
	}

	public void Add(string key, object value, double expirationTime)
	{
		Insert(key, value, expirationTime);
	}

	public string Get(string key)
	{
		object obj = GetObject(key);
		string text = obj as string;
		if (obj != null && text == null)
		{
			throw new ArgumentOutOfRangeException("key");
		}
		return text;
	}

	public object GetObject(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		UserContextPropertiesItem value = null;
		try
		{
			rwLock.EnterUpgradeableReadLock();
			try
			{
				if (!cache.TryGetValue(key, out value) || value == null)
				{
					Interlocked.Increment(ref cacheMisses);
					return null;
				}
				if (DateTime.Compare(DateTime.Now, value.Expiration) > 0)
				{
					Remove(key);
					Interlocked.Increment(ref cacheMisses);
					return null;
				}
				Interlocked.Increment(ref cacheHits);
				return value.Value;
			}
			finally
			{
				rwLock.ExitUpgradeableReadLock();
			}
		}
		catch (ApplicationException ex)
		{
			ULS.SendExceptionTag(1719034422u, ULSCat.msoulscat_SEARCH_Query, ex);
		}
		return null;
	}

	private void Insert(string key, object value, double expirationInMilliSeconds)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (expirationInMilliSeconds < 0.0)
		{
			throw new ArgumentOutOfRangeException("expirationInMilliSeconds", expirationInMilliSeconds, string.Empty);
		}
		if (expirationInMilliSeconds == 0.0)
		{
			expirationInMilliSeconds = defaultCacheItemExpirationInMilliSeconds;
		}
		DateTime expiration;
		try
		{
			expiration = DateTime.Now.AddMilliseconds(expirationInMilliSeconds);
		}
		catch (ArgumentOutOfRangeException ex)
		{
			ULS.SendTraceTag(1731487843u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "UserContextCache::Insert--Cache expiration invalid. Ex: {0}", ex);
			try
			{
				expiration = DateTime.Now.AddMilliseconds(defaultCacheItemExpirationInMilliSeconds);
			}
			catch (ArgumentOutOfRangeException ex2)
			{
				ULS.SendTraceTag(1731487844u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "UserContextCache::Insert--Default cache expiration invalid. Ex: {0}", ex2);
				expiration = DateTime.Now.AddMilliseconds(CLEANUP_TIMER_MS);
			}
		}
		UserContextPropertiesItem userContextPropertiesItem = new UserContextPropertiesItem();
		userContextPropertiesItem.Value = value;
		userContextPropertiesItem.Key = key;
		userContextPropertiesItem.Expiration = expiration;
		try
		{
			rwLock.EnterWriteLock();
			try
			{
				cache[key] = userContextPropertiesItem;
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
		}
		catch (ApplicationException ex3)
		{
			ULS.SendExceptionTag(1719034423u, ULSCat.msoulscat_SEARCH_Query, ex3);
		}
		if (cleanupTimer == null)
		{
			cleanupTimer = new System.Timers.Timer(CLEANUP_TIMER_MS);
			cleanupTimer.Elapsed += CleanupTimer_Elapsed;
		}
	}

	private void CleanupTimer_Elapsed(object sender, ElapsedEventArgs e)
	{
		CleanExpiredEntries();
	}

	internal void CleanExpiredEntries()
	{
		CleanExpiredEntries(cleanAllEntries: false);
	}

	internal void CleanExpiredEntries(bool cleanAllEntries)
	{
		Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		if (!Monitor.TryEnter(isCleaning))
		{
			return;
		}
		try
		{
			List<UserContextPropertiesItem> allValuesFromCache = GetAllValuesFromCache();
			if (allValuesFromCache == null)
			{
				return;
			}
			DateTime now = DateTime.Now;
			foreach (UserContextPropertiesItem item in allValuesFromCache)
			{
				if (cleanAllEntries || DateTime.Compare(now, item.Expiration) > 0)
				{
					Remove(item.Key);
				}
			}
		}
		finally
		{
			Monitor.Exit(isCleaning);
		}
	}

	internal List<UserContextPropertiesItem> GetAllValuesFromCache()
	{
		List<UserContextPropertiesItem> list = new List<UserContextPropertiesItem>(cache.Count);
		try
		{
			try
			{
				rwLock.EnterReadLock();
				if (cache.Count == 0)
				{
					if (cleanupTimer != null)
					{
						cleanupTimer.Dispose();
						cleanupTimer = null;
					}
					return null;
				}
				list.AddRange(cache.Values);
			}
			finally
			{
				rwLock.ExitReadLock();
			}
		}
		catch (ApplicationException ex)
		{
			ULS.SendExceptionTag(1719034424u, ULSCat.msoulscat_SEARCH_Query, ex);
		}
		return list;
	}

	private void Remove(string key)
	{
		try
		{
			try
			{
				rwLock.EnterWriteLock();
				if (cache.ContainsKey(key))
				{
					cache.Remove(key);
				}
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
		}
		catch (ApplicationException ex)
		{
			ULS.SendExceptionTag(1719034425u, ULSCat.msoulscat_SEARCH_Query, ex);
		}
	}

	public void Dispose()
	{
		if (cleanupTimer != null)
		{
			cleanupTimer.Dispose();
			cleanupTimer = null;
		}
		if (rwLock != null)
		{
			rwLock.Dispose();
		}
	}
}
