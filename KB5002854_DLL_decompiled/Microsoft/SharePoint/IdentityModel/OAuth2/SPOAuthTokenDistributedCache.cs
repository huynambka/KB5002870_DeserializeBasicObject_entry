using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal class SPOAuthTokenDistributedCache : SPDistributedCache
{
	private const uint CacheTTL = 3600u;

	internal static SPOAuthTokenDistributedCache Cache
	{
		get
		{
			if (!SPOAuthTokenDistributedCacheInitializer.IsInitialized)
			{
				ULS.SendTraceTag(24446931u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPOAuthTokenDistributedCache is not initialized!");
				return null;
			}
			return SPOAuthTokenDistributedCacheInitializer.Cache;
		}
	}

	internal override Type ClassType => GetType();

	internal SPOAuthTokenDistributedCache()
		: base("SPOAuthTokenDistributedCache", TimeSpan.FromSeconds(3600.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedSPOAuthTokenCache), encryptData: true)
	{
	}

	private static bool TryPut(string cacheEntryKey, object value)
	{
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(24446932u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of TryPut; returning failure.");
				return false;
			}
			Cache.Put(cacheEntryKey, value);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24446933u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache exception: {0}", ex.ToString());
		}
		return false;
	}

	private static bool TryRemove(string cacheEntryKey)
	{
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(24446934u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of TryPut; returning failure.");
				return false;
			}
			return Cache.Remove(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24446935u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache exception: {0}", ex.ToString());
		}
		return false;
	}

	private static RawDistributedSecurityToken GetCacheObject(string cacheEntryKey)
	{
		if (Cache == null)
		{
			ULS.SendTraceTag(24446936u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of GetCacheObject; returning null.");
			return null;
		}
		RawDistributedSecurityToken result = null;
		try
		{
			result = Cache.GetObject<RawDistributedSecurityToken>(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24446937u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache GetCacheObject exception: {0}", ex.ToString());
		}
		return result;
	}

	public static void TryPut(string cacheKey, SPOAuth2SecurityTokenManager.RawSecurityToken rawActorToken, DateTime validTo)
	{
		if (string.IsNullOrEmpty(cacheKey))
		{
			throw new ArgumentNullException("cacheKey");
		}
		if (rawActorToken == null)
		{
			throw new ArgumentNullException("rawActorToken");
		}
		RawDistributedSecurityToken value = new RawDistributedSecurityToken(rawActorToken.Value, DateTime.UtcNow, validTo);
		if (TryPut(cacheKey, value))
		{
			ULS.SendTraceTag(24446938u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Successfully added item in Distributed Cache");
		}
		else
		{
			ULS.SendTraceTag(24446939u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Not able to add item in Distributed Cache");
		}
	}

	public static bool GetCacheObject(string cacheKey, out SPOAuth2SecurityTokenManager.RawSecurityToken rawActorToken)
	{
		rawActorToken = null;
		if (string.IsNullOrEmpty(cacheKey))
		{
			throw new ArgumentNullException("cacheKey");
		}
		RawDistributedSecurityToken cacheObject = GetCacheObject(cacheKey);
		if (cacheObject != null)
		{
			ULS.SendTraceTag(24446940u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found token in Distributed Cache. Expiration Time: {0}", cacheObject.ValidTo.ToString());
			if (cacheObject.ValidTo <= DateTime.UtcNow)
			{
				TryRemove(cacheKey);
				return false;
			}
			rawActorToken = new SPOAuth2SecurityTokenManager.RawSecurityToken(cacheObject.Value, cacheObject.ValidFrom, cacheObject.ValidTo);
			return true;
		}
		ULS.SendTraceTag(24446941u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Token not found in Distributed Cache");
		return false;
	}
}
