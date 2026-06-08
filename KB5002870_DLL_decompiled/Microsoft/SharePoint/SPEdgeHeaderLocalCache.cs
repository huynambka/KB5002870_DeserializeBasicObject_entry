using System;
using System.Collections.Concurrent;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderLocalCache : ConcurrentDictionary<string, DateTimeOffset>
{
	internal static SPEdgeHeaderLocalCache Cache => SPEdgeHeaderLocalCacheInitializer.Cache;

	internal SPEdgeHeaderLocalCache()
	{
	}

	public static bool TryIsExpired(string cacheEntryKey)
	{
		DateTimeOffset value = DateTimeOffset.MinValue;
		bool result = true;
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(20256079u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache TryIsInCache called with null or empty cacheEntryKey; returning default expired.");
			return true;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(20256080u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderLocalCache is null inside of TryIsExpired; returning default expired.");
				return true;
			}
			if (Cache.TryGetValue(cacheEntryKey, out value))
			{
				result = SPEdgeHeaderCacheHelper.IsTimeExpired(value);
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256081u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache exception: {0}", ex.ToString());
			return true;
		}
	}

	public static bool TryExtendExpiration(string cacheEntryKey, DateTimeOffset expirationTime)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(20256082u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache TryExtendExpiration called with null or empty cacheEntryKey; returning failure.");
			return false;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(20256083u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderLocalCache is null inside of TryExtendExpiration; returning failure.");
				return false;
			}
			Cache.AddOrUpdate(cacheEntryKey, expirationTime, (string key, DateTimeOffset oldValue) => expirationTime);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256084u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache exception: {0}", ex.ToString());
			return false;
		}
	}
}
