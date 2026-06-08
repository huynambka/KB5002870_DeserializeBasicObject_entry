using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.ServiceInfrastructure;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class BaseDocumentCache : IDisposable, IBaseDocumentCache
{
	private static BaseDocumentCache _baseDocumentCache;

	private Dictionary<CheckedBaseDocumentKey, CheckedBaseDocumentValue> _cache;

	private volatile int _cacheTimeOutInSec;

	private volatile Timer _timer;

	private bool _disposed;

	private static readonly ReaderWriterLock _readerWriterLock = new ReaderWriterLock();

	private const int _readerLockTimeout = 1000;

	private const int _writerLockTimeout = 1000;

	private int _maxEntries;

	public static IBaseDocumentCache Instance
	{
		get
		{
			if (_baseDocumentCache == null)
			{
				_readerWriterLock.AcquireWriterLock(int.MaxValue);
				try
				{
					if (_baseDocumentCache == null)
					{
						_baseDocumentCache = new BaseDocumentCache();
					}
				}
				finally
				{
					_readerWriterLock.ReleaseWriterLock();
				}
			}
			return _baseDocumentCache;
		}
	}

	private bool CheckFailureCacheEnabled => Config.GetClusterSpecificValueWithFallback("CheckFailureCacheIsEnabled", defaultValue: false);

	public BaseDocumentCache()
	{
		_cache = new Dictionary<CheckedBaseDocumentKey, CheckedBaseDocumentValue>();
		_timer = new Timer(OnBaseDocumentCacheTimer, null, -1, -1);
		Config.SettingsUpdated += delegate
		{
			UpdateSettings();
		};
		UpdateSettings();
	}

	private void UpdateSettings()
	{
		_maxEntries = Config.GetClusterSpecificValueWithFallback("BaseDocumentCacheSize", 6000);
		_cacheTimeOutInSec = checked((int)PlatformSettings.Instance.BaseDocumentCacheTimeOut.CurrentValue.TotalSeconds);
		int num = checked(_cacheTimeOutInSec * 1000) / 2;
		num = ((num > 0) ? num : 150000);
		_timer.Change(0, num);
		Log.TraceTag(6825427u, (LogCategory)385, Log.Level.Verbose, "BaseDocumentCache.UpdateSettings: Set values [CacheTimeOutInSec: {0}] [MaxEntries: {1}]", _cacheTimeOutInSec, _maxEntries);
	}

	public void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		CheckBaseDocumentInternal(baseDoc, user, requiresVersion, null, checkCanary: false, fUseCacheLookup: true);
	}

	public void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, bool useCacheLookup)
	{
		CheckBaseDocumentInternal(baseDoc, user, requiresVersion, null, checkCanary: false, useCacheLookup);
	}

	public void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary)
	{
		CheckBaseDocumentInternal(baseDoc, user, requiresVersion, canary, checkCanary: true, fUseCacheLookup: true);
	}

	public void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool useCacheLookup)
	{
		CheckBaseDocumentInternal(baseDoc, user, requiresVersion, canary, checkCanary: true, useCacheLookup);
	}

	public Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		return CheckBaseDocumentInternalAsync(baseDoc, user, requiresVersion, null, checkCanary: false, fUseCacheLookup: true);
	}

	public Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, bool useCacheLookup)
	{
		return CheckBaseDocumentInternalAsync(baseDoc, user, requiresVersion, null, checkCanary: false, useCacheLookup);
	}

	public Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary)
	{
		return CheckBaseDocumentInternalAsync(baseDoc, user, requiresVersion, canary, checkCanary: true, fUseCacheLookup: true);
	}

	public Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool useCacheLookup)
	{
		return CheckBaseDocumentInternalAsync(baseDoc, user, requiresVersion, canary, checkCanary: true, useCacheLookup);
	}

	public void CacheCheckedBaseDocument(BaseDocument baseDoc)
	{
		if (baseDoc == null)
		{
			throw new ArgumentNullException("baseDoc");
		}
		if (baseDoc.PinnedUser == null)
		{
			throw new NoPinnedUserException();
		}
		if (!baseDoc.IsChecked)
		{
			throw new CheckFileNeverCalledException();
		}
		UpdateCheckedFileInfoInternal(baseDoc, baseDoc.PinnedUser, requiresVersion: false);
	}

	private void CheckBaseDocumentInternal(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool checkCanary, bool fUseCacheLookup)
	{
		if (TryGetCheckedBaseDocFromCacheOrPrepareForCheckCallIfNotFound(baseDoc, user, requiresVersion, canary, checkCanary, fUseCacheLookup, "CheckBaseDocumentInternal"))
		{
			return;
		}
		int clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("CheckDocumentInfoMaximumRetryCount", 2);
		int count = 0;
		while (count <= clusterSpecificValueWithFallback)
		{
			try
			{
				if (checkCanary)
				{
					HostEnvironment.MainStorage.CheckDocumentInfo(baseDoc, canary);
				}
				else
				{
					HostEnvironment.MainStorage.CheckDocumentInfo(baseDoc);
				}
			}
			catch (Exception ex)
			{
				if (!HandleCheckDocumentInfoException(ex, baseDoc, user, clusterSpecificValueWithFallback, ref count))
				{
					throw;
				}
				continue;
			}
			break;
		}
		if (CheckFailureCacheEnabled)
		{
			CheckFailureCache.Instance.ClearCheckFailureCount(baseDoc, user);
		}
		UpdateCheckedBaseDocInCache(baseDoc, user, requiresVersion);
	}

	private async Task CheckBaseDocumentInternalAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool checkCanary, bool fUseCacheLookup)
	{
		if (TryGetCheckedBaseDocFromCacheOrPrepareForCheckCallIfNotFound(baseDoc, user, requiresVersion, canary, checkCanary, fUseCacheLookup, "CheckBaseDocumentInternalAsync"))
		{
			return;
		}
		int maxRetryCount = Config.GetClusterSpecificValueWithFallback("CheckDocumentInfoMaximumRetryCount", 2);
		int count = 0;
		while (count <= maxRetryCount)
		{
			try
			{
				if (!checkCanary)
				{
					await HostEnvironment.MainStorage.CheckDocumentInfoAsync(baseDoc);
				}
				else
				{
					await HostEnvironment.MainStorage.CheckDocumentInfoAsync(baseDoc, canary);
				}
			}
			catch (Exception ex)
			{
				if (!HandleCheckDocumentInfoException(ex, baseDoc, user, maxRetryCount, ref count))
				{
					throw;
				}
				continue;
			}
			break;
		}
		if (CheckFailureCacheEnabled)
		{
			CheckFailureCache.Instance.ClearCheckFailureCount(baseDoc, user);
		}
		UpdateCheckedBaseDocInCache(baseDoc, user, requiresVersion);
	}

	private bool TryGetCheckedBaseDocFromCacheOrPrepareForCheckCallIfNotFound(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool checkCanary, bool fUseCacheLookup, [CallerMemberName] string caller = null)
	{
		if (baseDoc == null)
		{
			throw new ArgumentNullException("baseDoc");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "UserLogString", "IREDACTED" },
			{ "RequiresVersion", requiresVersion },
			{ "fUserCacheLookup", fUseCacheLookup }
		};
		try
		{
			if (checkCanary)
			{
				BehaviorInjectionUtils.InjectException("InvalidHostCanaryExceptionRate", delegate
				{
					throw new InvalidHostCanaryException();
				});
			}
			if (fUseCacheLookup)
			{
				BaseDocument baseDocument = TryGetCachedBaseDoc(baseDoc, user, requiresVersion);
				dictionary.Add("BaseDocumentCache", baseDocument != null);
				if (baseDocument != null)
				{
					Log.ShipAssertTag(1650669105u, (LogCategory)385, baseDocument.IsChecked || baseDocument.IsMiniChecked, "{0}: Found an unchecked document in the base document cache", caller);
					if (baseDocument.IsChecked)
					{
						dictionary.Add("IsChecked", baseDocument.IsChecked);
						dictionary.Add("IsMiniChecked", baseDocument.IsMiniChecked);
						baseDoc.CloneCheckedInfo(baseDocument);
						if (checkCanary)
						{
							HostEnvironment.MainStorage.ValidateCanary(baseDoc, canary);
						}
						return true;
					}
				}
			}
		}
		finally
		{
			Log.TraceTag(7454984u, (LogCategory)385, Log.Level.Info, DataMiningLoggingUtils.FormatValues(caller, dictionary));
		}
		HostEnvironment.MainStorage.PinUser(baseDoc, user);
		if (CheckFailureCacheEnabled)
		{
			int clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("MaxFailedCheckCount", 20);
			int recentFailedCheckCount = CheckFailureCache.Instance.GetRecentFailedCheckCount(baseDoc, user);
			if (recentFailedCheckCount > clusterSpecificValueWithFallback)
			{
				Log.TraceTag(6115491u, (LogCategory)670, Log.Level.Info, "{0}: MaxFailedCheckCount {1} exceeded. Count: {2}, Doc: {3} User: {4}", caller, clusterSpecificValueWithFallback, recentFailedCheckCount, baseDoc.LogId, "IREDACTED");
				throw new TooManyCheckFailuresException();
			}
		}
		return false;
	}

	private bool HandleCheckDocumentInfoException(Exception ex, BaseDocument baseDoc, BaseUser user, int maxRetryCount, ref int count)
	{
		if (ExceptionUtils.IsFatalException(ex))
		{
			return false;
		}
		if (CheckFailureCacheEnabled)
		{
			CheckFailureCache.Instance.IncrementCheckFailureCount(baseDoc, user);
		}
		checked
		{
			if (ShouldRetryCheckDocumentInfo(ex))
			{
				count++;
				if (count > maxRetryCount)
				{
					Log.TraceTag(20726594u, (LogCategory)670, Log.Level.Info, "CheckDocumentInfo failed {0} times, will throw the exception {1}. ", count, ex);
					return false;
				}
				Log.TraceTag(20726595u, (LogCategory)670, Log.Level.Warning, DataMiningLoggingUtils.FormatValues("CheckDocumentInfo failed, will try again. ", new Dictionary<string, object>
				{
					{ "RetryCount", count },
					{ "MaxRetries", maxRetryCount },
					{
						"ExceptionType",
						ex.GetType().ToString()
					},
					{
						"Exception",
						ex.ToString()
					}
				}));
				return true;
			}
			return false;
		}
	}

	private bool ShouldRetryCheckDocumentInfo(Exception ex)
	{
		if (ex is IStorageException)
		{
			return Config.GetClusterSpecificValueWithFallback("CheckDocumentInfoWithRetries", defaultValue: false);
		}
		return false;
	}

	public void MiniCheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		if (baseDoc == null)
		{
			throw new ArgumentNullException("baseDoc");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!Config.GetClusterSpecificValueWithFallback("MiniCheckIsEnabled", defaultValue: false))
		{
			CheckBaseDocument(baseDoc, user, requiresVersion);
			return;
		}
		BaseDocument baseDocument = TryGetCachedBaseDoc(baseDoc, user, requiresVersion);
		Log.TraceTag(5022276u, (LogCategory)385, Log.Level.Verbose, "MiniCheckBaseDocument [requiresVersion: {0}] [Base Document Cached: {1}]", requiresVersion, baseDocument != null);
		bool flag = false;
		if (baseDocument != null)
		{
			Log.ShipAssertTag(5022277u, (LogCategory)385, baseDocument.IsChecked || baseDocument.IsMiniChecked, "Found an unchecked document in the base document cache");
			if (baseDocument.IsChecked || baseDocument.IsMiniChecked)
			{
				Log.TraceTag(5022278u, (LogCategory)385, Log.Level.Verbose, "MiniCheckBaseDocument [IsChecked:{0}, IsMiniChecked:{1}]", baseDocument.IsChecked, baseDocument.IsMiniChecked);
				baseDoc.CloneCheckedInfo(baseDocument);
				flag = true;
			}
		}
		if (!flag)
		{
			HostEnvironment.MainStorage.PinUser(baseDoc, user);
			HostEnvironment.MainStorage.CheckDocumentInfo(baseDoc);
			UpdateCheckedBaseDocInCache(baseDoc, user, requiresVersion);
		}
		if (baseDoc.IsChecked)
		{
			baseDoc.ReduceCheckedToMiniChecked();
			Log.TraceTag(5022279u, (LogCategory)385, Log.Level.Verbose, "MiniCheckBaseDocument: set checked to false.");
		}
	}

	public void UpdateCheckedBaseDocInCache(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		UpdateCheckedFileInfoInternal(baseDoc, user, requiresVersion);
		if (requiresVersion)
		{
			UpdateCheckedFileInfoInternal(baseDoc, user, requiresVersion: false);
		}
	}

	private BaseDocument TryGetCachedBaseDoc(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		string text = string.Empty;
		if (requiresVersion)
		{
			try
			{
				text = baseDoc.QuerySignatureWithVersion;
			}
			catch (CheckFileNeverCalledException)
			{
				Log.TraceTag(1650669104u, (LogCategory)385, Log.Level.Verbose, "Version required GetCheckedBaseDocument called without knowing version...normal");
			}
		}
		else
		{
			text = baseDoc.QuerySignatureWithoutVersion;
		}
		if (!string.IsNullOrEmpty(text))
		{
			CheckedBaseDocumentKey key = new CheckedBaseDocumentKey(text, user);
			BaseDocument baseDocument = GetBaseDocument(key);
			Log.TraceTag(5022280u, (LogCategory)385, Log.Level.Verbose, "TryGetCachedBaseDoc [Base Document Cached: {0}]", baseDocument != null);
			return baseDocument;
		}
		return null;
	}

	private void UpdateCheckedFileInfoInternal(BaseDocument baseDoc, BaseUser user, bool requiresVersion)
	{
		if (Config.GetValue("SkipCacheZeroByteCheckedBaseDoc", defaultValue: false) && baseDoc.IsEmpty)
		{
			Log.TraceTag(25274138u, (LogCategory)385, Log.Level.Verbose, "Don't need to cache zero-byte checked basedoc.");
			return;
		}
		string querySignature = ((!requiresVersion) ? baseDoc.QuerySignatureWithoutVersion : baseDoc.QuerySignatureWithVersion);
		Log.TraceTag(4466507u, (LogCategory)385, Log.Level.Verbose, "Try to update BaseDocument cache [RequiresVersion:{0}, LogId:{1}]", requiresVersion, baseDoc.LogId);
		BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromQuerySignature(querySignature);
		baseDocument.CloneCheckedInfo(baseDoc);
		CheckedBaseDocumentKey key = new CheckedBaseDocumentKey(querySignature, user);
		CheckedBaseDocumentValue checkedBaseDocumentValue = new CheckedBaseDocumentValue(baseDocument);
		checkedBaseDocumentValue.CheckInfoTimeStamp = DateTime.Now;
		try
		{
			_readerWriterLock.AcquireWriterLock(1000);
		}
		catch (ApplicationException)
		{
			Log.ShipAssertTag(963865652u, (LogCategory)385, condition: false, "writer lock timeout");
			return;
		}
		try
		{
			bool flag = _cache.ContainsKey(key);
			InsertBaseDocumentIntoCache(key, checkedBaseDocumentValue);
			Log.TraceTag(4466508u, (LogCategory)385, Log.Level.Info, "Update BaseDocument cache completed [RequiresVersion:{0}, LogId:{1}, IsUpdate:{2}, CacheCount:{3}]", requiresVersion, baseDoc.LogId, flag, _cache.Count);
		}
		finally
		{
			_readerWriterLock.ReleaseWriterLock();
		}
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
			if (disposing)
			{
				_timer.Dispose();
			}
			_disposed = true;
		}
	}

	private bool IsExpired(CheckedBaseDocumentValue value)
	{
		return (DateTime.Now - value.CheckInfoTimeStamp).TotalSeconds > (double)_cacheTimeOutInSec;
	}

	private void InsertBaseDocumentIntoCache(CheckedBaseDocumentKey key, CheckedBaseDocumentValue value)
	{
		if (_cache.Count >= _maxEntries)
		{
			PerfCounter.Increment(WacPerfCounters.WacBaseDocumentCacheFull);
			Log.TraceTag(1667379576u, (LogCategory)385, Log.Level.Warning, "CheckedBaseDocument Cache full. [MaxEntries: {0}] [CacheTimeOutInSec: {1}]", _maxEntries, _cacheTimeOutInSec);
		}
		else
		{
			_cache[key] = value;
			PerfCounter.Set(WacPerfCounters.WacBaseDocumentCacheItemsCount, _cache.Count);
		}
	}

	private BaseDocument GetBaseDocument(CheckedBaseDocumentKey key)
	{
		try
		{
			_readerWriterLock.AcquireReaderLock(1000);
		}
		catch (ApplicationException)
		{
			Log.ShipAssertTag(963865654u, (LogCategory)385, condition: false, "reader lock timeout");
			throw;
		}
		try
		{
			CheckedBaseDocumentValue value = null;
			_cache.TryGetValue(key, out value);
			if (value == null)
			{
				return null;
			}
			if (IsExpired(value))
			{
				return null;
			}
			return value.BaseDocument;
		}
		finally
		{
			_readerWriterLock.ReleaseReaderLock();
		}
	}

	private void OnBaseDocumentCacheTimer(object state)
	{
		List<CheckedBaseDocumentKey> list = new List<CheckedBaseDocumentKey>();
		try
		{
			_readerWriterLock.AcquireWriterLock(1000);
		}
		catch (ApplicationException)
		{
			Log.ShipAssertTag(964060728u, (LogCategory)385, condition: false, "writer lock timeout");
			return;
		}
		try
		{
			foreach (KeyValuePair<CheckedBaseDocumentKey, CheckedBaseDocumentValue> item in _cache)
			{
				if (IsExpired(item.Value))
				{
					list.Add(item.Key);
				}
			}
			foreach (CheckedBaseDocumentKey item2 in list)
			{
				_cache.Remove(item2);
			}
		}
		finally
		{
			_readerWriterLock.ReleaseWriterLock();
		}
		Log.TraceTag(6825428u, (LogCategory)385, Log.Level.Info, "OnBaseDocumentCacheTimer Removed {0} BaseDocument(s) from the cache. [CacheCount: {1}]", list.Count, _cache.Count);
	}
}
