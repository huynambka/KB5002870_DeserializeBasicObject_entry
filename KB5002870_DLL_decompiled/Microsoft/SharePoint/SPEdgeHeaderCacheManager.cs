using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderCacheManager
{
	internal static SPEdgeHeaderCacheManager Cache => SPEdgeHeaderCacheManagerInitializer.Cache;

	public static bool TryIsExpired(string cacheEntryKey)
	{
		_ = DateTimeOffset.MinValue;
		bool flag = true;
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(20256023u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager TryIsInCache called with null or empty cacheEntryKey; returning default expired.");
			return true;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(20256024u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderCacheManager is null inside of TryIsExpired; returning default expired.");
				return true;
			}
			return SPEdgeHeaderLocalCache.TryIsExpired(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256026u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager exception: {0}", ex.ToString());
			return true;
		}
	}

	public static bool TryExtendExpiration(string cacheEntryKey, DateTimeOffset expirationTime)
	{
		bool result = false;
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(20256027u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager TryPutThrough called with null or empty cacheEntryKey; returning failure.");
			return false;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(20256028u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderCacheManager is null inside of TryPutThrough; returning failure.");
				return false;
			}
			if (SPEdgeHeaderLocalCache.TryExtendExpiration(cacheEntryKey, expirationTime))
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256029u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager exception: {0}", ex.ToString());
			result = false;
		}
		return result;
	}
}
