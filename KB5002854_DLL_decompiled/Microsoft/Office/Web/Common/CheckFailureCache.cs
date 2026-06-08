using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class CheckFailureCache : IDisposable
{
	private ConcurrentDictionary<string, CheckFailureValue> _cache;

	private Timer _timer;

	private bool _disposed;

	private static Lazy<CheckFailureCache> _instance = new Lazy<CheckFailureCache>(() => new CheckFailureCache());

	private int TimerTimeOut => Config.GetValue("CheckFailureCacheTimerIntervalInMilliseconds", 600000);

	public static CheckFailureCache Instance => _instance.Value;

	internal CheckFailureCache()
	{
		_cache = new ConcurrentDictionary<string, CheckFailureValue>();
		_timer = new Timer(OnCheckFailureCacheTimer, null, TimerTimeOut, TimerTimeOut);
		Config.SettingsUpdated += UpdateTimerTimout;
	}

	public int GetRecentFailedCheckCount(BaseDocument baseDoc, BaseUser user)
	{
		string key = GetKey(baseDoc, user);
		if (_cache.TryGetValue(key, out var value))
		{
			int failureCount = value.FailureCount;
			Log.TraceTag(6115520u, (LogCategory)670, Log.Level.Info, "CheckFailureCache.GetRecentFailedCheckCount cache hit. Current count is {0}. Doc: {1} User: {2}", failureCount, baseDoc.LogId, "IREDACTED");
			return failureCount;
		}
		return 0;
	}

	public void IncrementCheckFailureCount(BaseDocument baseDoc, BaseUser user)
	{
		Log.TraceTag(6115521u, (LogCategory)670, Log.Level.Info, "CheckFailureCache.IncrementCheckFailureCount  Doc: {0} User: {1}", baseDoc.LogId, "IREDACTED");
		string key = GetKey(baseDoc, user);
		int clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("CheckFailureCacheSize", 6000);
		int count = _cache.Count;
		CheckFailureValue value2;
		if (count < clusterSpecificValueWithFallback)
		{
			CheckFailureValue value = new CheckFailureValue
			{
				FirstHitTimeStamp = DateTime.UtcNow
			};
			_cache.GetOrAdd(key, value).IncrementFailureCount();
		}
		else if (_cache.TryGetValue(key, out value2))
		{
			value2.IncrementFailureCount();
		}
		else
		{
			Log.TraceTag(6115522u, (LogCategory)670, Log.Level.Warning, "CheckFailureCache full. Current {0} Limit {1}", count, clusterSpecificValueWithFallback);
		}
	}

	public void ClearCheckFailureCount(BaseDocument baseDoc, BaseUser user)
	{
		string key = GetKey(baseDoc, user);
		if (_cache.TryRemove(key, out var value))
		{
			Log.TraceTag(6115523u, (LogCategory)670, Log.Level.Info, "CheckFailureCache clearing check failure count. Doc: {0} User: {1} FirstHitTimeStamp: {2} Current count: {3}", baseDoc.LogId, "IREDACTED", value.FirstHitTimeStamp, value.FailureCount);
		}
	}

	internal string GetKey(BaseDocument baseDoc, BaseUser user)
	{
		if (baseDoc == null)
		{
			throw new ArgumentNullException("baseDoc");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		return baseDoc.QuerySignatureWithoutVersion + ';' + user.UserString;
	}

	internal void OnCheckFailureCacheTimer(object state)
	{
		Log.TraceTag(6115524u, (LogCategory)670, Log.Level.Info, "CheckFailureCache.OnCheckFailureCacheTimer: Removing expired entries. Current cache size: {0}", _cache.Count);
		DateTime dateTime = DateTime.UtcNow.Subtract(new TimeSpan(0, 0, Config.GetValue("CheckFailureCacheTimeOutInSeconds", 600)));
		List<string> list = new List<string>();
		foreach (string key in _cache.Keys)
		{
			if (_cache.TryGetValue(key, out var value) && value.FirstHitTimeStamp <= dateTime)
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			_cache.TryRemove(item, out var _);
		}
		Log.TraceTag(6115525u, (LogCategory)670, Log.Level.Info, "CheckFailureCache.OnCheckFailureCacheTimer: Expired entries removed. Current cache size: {0}", _cache.Count);
	}

	private void UpdateTimerTimout(object sender, EventArgs e)
	{
		_timer.Change(TimerTimeOut, TimerTimeOut);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _timer != null)
			{
				_timer.Dispose();
			}
			_disposed = true;
		}
	}
}
