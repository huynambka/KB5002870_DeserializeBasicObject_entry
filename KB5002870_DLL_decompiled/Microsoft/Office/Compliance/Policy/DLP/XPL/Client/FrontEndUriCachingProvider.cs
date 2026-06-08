using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Caching;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class FrontEndUriCachingProvider : IDisposable
{
	private const string LogCategory = "FrontEndUriCachingProvider";

	private static readonly string FrontEndUriKey = typeof(FrontEndUriCachingProvider).FullName;

	private readonly MemoryCache _memoryCache;

	private readonly CacheEntryUpdateCallback _updateCallback;

	private readonly IClientLoggingService ULS;

	private bool _disposed;

	public FrontEndUriCachingProvider(CacheEntryUpdateCallback updateCallback, IClientLoggingService logging)
	{
		_memoryCache = MemoryCache.Default;
		_updateCallback = updateCallback;
		ULS = logging;
	}

	public Uri GetItem()
	{
		return _memoryCache.Get(FrontEndUriKey) as Uri;
	}

	public void SetItem(Uri frontEndUri, int timeoutInMsec)
	{
		if (_memoryCache.PollingInterval.TotalMilliseconds > (double)timeoutInMsec)
		{
			throw new DLPExpressLaneException(string.Format(CultureInfo.InvariantCulture, "Timeout for front end uri cache should not be smaller than the polling inverval of the default memory cache, which is '{0} msec'", new object[1] { _memoryCache.PollingInterval.TotalMilliseconds }));
		}
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.UpdateCallback = _updateCallback;
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddMilliseconds(timeoutInMsec);
		CacheItemPolicy policy = cacheItemPolicy;
		_memoryCache.Set(FrontEndUriKey, frontEndUri, policy);
		ULS.SendTraceTag(17642000u, "FrontEndUriCachingProvider", TraceEventType.Verbose, "Set front end uri {0} in cache for {1} msec", frontEndUri, timeoutInMsec);
	}

	public virtual void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			if (_memoryCache.Get(FrontEndUriKey) != null)
			{
				_memoryCache.Remove(FrontEndUriKey);
			}
		}
	}
}
