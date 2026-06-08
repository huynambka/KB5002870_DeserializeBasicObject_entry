using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class ExpiringCache<TKey, TValue> : IDisposable
{
	private class CacheEntry
	{
		public TValue Value { get; set; }

		public DateTime ExpiresTime { get; set; }
	}

	private Timer _expiryTimer;

	private readonly ReaderWriterLockSlim _cacheLock = new ReaderWriterLockSlim();

	private readonly object _expiryLock = new object();

	private readonly Dictionary<TKey, CacheEntry> _cache;

	private bool _disposed;

	private TimeSpan _expiryInterval;

	private DateTime _nextExpectedRun;

	private long _cacheHits;

	private long _cacheMisses;

	private long _cachePuts;

	public long CacheHits => _cacheHits;

	public long CacheMisses => _cacheMisses;

	public long CachePuts => _cachePuts;

	public TimeSpan ExpiryInterval
	{
		get
		{
			return _expiryInterval;
		}
		set
		{
			if (value < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value", "Must be a positive timespan");
			}
			if (value != _expiryInterval)
			{
				lock (_expiryLock)
				{
					_expiryInterval = value;
					AdjustTimer();
				}
			}
		}
	}

	public ExpiringCache()
		: this((IEqualityComparer<TKey>)null, TimeSpan.Zero)
	{
	}

	public ExpiringCache(TimeSpan expiryInterval)
		: this((IEqualityComparer<TKey>)null, expiryInterval)
	{
	}

	public ExpiringCache(int capacity)
		: this(capacity, (IEqualityComparer<TKey>)null, TimeSpan.Zero)
	{
	}

	public ExpiringCache(int capacity, TimeSpan expiryInterval)
		: this(capacity, (IEqualityComparer<TKey>)null, expiryInterval)
	{
	}

	public ExpiringCache(IEqualityComparer<TKey> comparer)
		: this(comparer, TimeSpan.Zero)
	{
	}

	public ExpiringCache(IEqualityComparer<TKey> comparer, TimeSpan expiryInterval)
	{
		_cache = new Dictionary<TKey, CacheEntry>(comparer);
		ExpiryInterval = expiryInterval;
	}

	public ExpiringCache(int capacity, IEqualityComparer<TKey> comparer)
		: this(capacity, comparer, TimeSpan.Zero)
	{
	}

	public ExpiringCache(int capacity, IEqualityComparer<TKey> comparer, TimeSpan expiryInterval)
	{
		_cache = new Dictionary<TKey, CacheEntry>(capacity, comparer);
		ExpiryInterval = expiryInterval;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_disposed)
		{
			throw new ObjectDisposedException("Cache disposed");
		}
		_cacheLock.EnterReadLock();
		value = default(TValue);
		try
		{
			if (_cache.TryGetValue(key, out var value2) && value2.ExpiresTime > DateTime.UtcNow)
			{
				value = value2.Value;
				Interlocked.Increment(ref _cacheHits);
				return true;
			}
		}
		finally
		{
			_cacheLock.ExitReadLock();
		}
		Interlocked.Increment(ref _cacheMisses);
		return false;
	}

	public void Add(TKey key, TValue value, TimeSpan expiresInterval)
	{
		Add(key, value, DateTime.UtcNow + expiresInterval);
	}

	public void Add(TKey key, TValue value, DateTime expiresTime)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_disposed)
		{
			throw new ObjectDisposedException("Cache disposed");
		}
		expiresTime = expiresTime.ToUniversalTime();
		if (expiresTime > DateTime.UtcNow)
		{
			_cacheLock.EnterWriteLock();
			try
			{
				_cache[key] = new CacheEntry
				{
					ExpiresTime = expiresTime,
					Value = value
				};
				Interlocked.Increment(ref _cachePuts);
			}
			finally
			{
				_cacheLock.ExitWriteLock();
			}
			EnsureTimer();
		}
	}

	public bool Remove(TKey key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_disposed)
		{
			throw new ObjectDisposedException("Cache disposed");
		}
		_cacheLock.EnterWriteLock();
		try
		{
			if (_cache.TryGetValue(key, out var value))
			{
				_cache.Remove(key);
				return value.ExpiresTime < DateTime.UtcNow;
			}
		}
		finally
		{
			_cacheLock.ExitWriteLock();
		}
		return false;
	}

	private void AdjustTimer()
	{
		lock (_expiryLock)
		{
			if (_expiryInterval > TimeSpan.Zero)
			{
				if (_expiryTimer == null)
				{
					_cacheLock.EnterReadLock();
					try
					{
						if (_cache.Count > 0)
						{
							_expiryTimer = new Timer(ExpirationCallback, null, _expiryInterval, _expiryInterval);
						}
						return;
					}
					finally
					{
						_cacheLock.ExitReadLock();
					}
				}
				TimeSpan timeSpan = _nextExpectedRun - DateTime.UtcNow;
				if (timeSpan > _expiryInterval || timeSpan < TimeSpan.Zero)
				{
					timeSpan = _expiryInterval;
				}
				_expiryTimer.Change(timeSpan, _expiryInterval);
			}
			else if (_expiryTimer != null)
			{
				_expiryTimer.Dispose();
				_expiryTimer = null;
			}
		}
	}

	public void PerformExpiration()
	{
		_cacheLock.EnterWriteLock();
		try
		{
			List<TKey> list = new List<TKey>(_cache.Count);
			DateTime utcNow = DateTime.UtcNow;
			foreach (KeyValuePair<TKey, CacheEntry> item in _cache)
			{
				if (item.Value.ExpiresTime < utcNow)
				{
					list.Add(item.Key);
				}
			}
			foreach (TKey item2 in list)
			{
				_cache.Remove(item2);
			}
		}
		finally
		{
			_cacheLock.ExitWriteLock();
		}
	}

	private void ExpirationCallback(object state)
	{
		lock (_expiryLock)
		{
			_nextExpectedRun = DateTime.UtcNow + _expiryInterval;
			PerformExpiration();
		}
	}

	private void EnsureTimer()
	{
		lock (_expiryLock)
		{
			if (_expiryTimer == null && _expiryInterval > TimeSpan.Zero)
			{
				AdjustTimer();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_disposed = true;
			_expiryTimer.Dispose();
			_cacheLock.Dispose();
			_cache.Clear();
		}
	}
}
