using System;
using System.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPIdentityProofTokenCache
{
	private const string CacheName = "IdentityProofTokenCache";

	private const int CacheMinimumCapacity = 10;

	private const int CacheMaximumCapacity = 100;

	private static SPWeakReferenceMruCache<OAuth2EndpointIdentity, SPProofTokenCacheItem> s_Cache = new SPWeakReferenceMruCache<OAuth2EndpointIdentity, SPProofTokenCacheItem>("IdentityProofTokenCache", 10, 100);

	private static SPIdentityProofTokenCache s_Local;

	private static readonly object SyncObject = new object();

	private static readonly OAuth2EndpointIdentity s_LocalIssuerCacheKey = OAuth2EndpointIdentity.Create("*", "00000003-0000-0ff1-ce00-000000000000", (Uri)null);

	public static SPIdentityProofTokenCache Local
	{
		get
		{
			EnsureLocal();
			return s_Local;
		}
	}

	public SPProofTokenCacheItem this[OAuth2EndpointIdentity cacheKey]
	{
		get
		{
			return Get(cacheKey);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (cacheKey == s_LocalIssuerCacheKey)
			{
				throw new InvalidOperationException("cacheKey == localIssuerCacheKey");
			}
			s_Cache.Add(cacheKey, value, value.Expiry);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4546908u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SPIdentityProofTokenCache: Successfully cached item with CacheKey:'{0}'. Cached item: {1}", new object[2]
				{
					((object)cacheKey).ToString(),
					value.ToString()
				});
			}
		}
	}

	internal SPProofTokenCacheItem Get(OAuth2EndpointIdentity cacheKey)
	{
		if ((OAuth2EndpointIdentity)null == cacheKey)
		{
			throw new ArgumentNullException("cacheKey");
		}
		if (cacheKey == s_LocalIssuerCacheKey)
		{
			throw new InvalidOperationException("cacheKey == localIssuerCacheKey");
		}
		SPProofTokenCacheItem sPProofTokenCacheItem = default(SPProofTokenCacheItem);
		if (!s_Cache.TryGetValue(cacheKey, ref sPProofTokenCacheItem))
		{
			ULS.SendTraceTag(4546909u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SPIdentityProofTokenCache: Couldn't find a cached item with cachekey '{0}'.", new object[1] { ((object)cacheKey).ToString() });
			throw new SPProofTokenCacheItemNotFoundException();
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4546910u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SPIdentityProofTokenCache: Successfully retrieved a cached item with cachekey '{0}'. Cached item: {1}", new object[2]
			{
				((object)cacheKey).ToString(),
				sPProofTokenCacheItem.ToString()
			});
		}
		return sPProofTokenCacheItem;
	}

	public bool ContainsKey(OAuth2EndpointIdentity cacheKey)
	{
		if ((OAuth2EndpointIdentity)null == cacheKey)
		{
			throw new ArgumentNullException("cacheKey");
		}
		SPProofTokenCacheItem sPProofTokenCacheItem = default(SPProofTokenCacheItem);
		return s_Cache.TryGetValue(cacheKey, ref sPProofTokenCacheItem);
	}

	internal SPProofTokenCacheItem GetSelfIssued()
	{
		SPProofTokenCacheItem result = default(SPProofTokenCacheItem);
		if (!s_Cache.TryGetValue(s_LocalIssuerCacheKey, ref result))
		{
			throw new SPProofTokenCacheItemNotFoundException();
		}
		return result;
	}

	internal void SetSelfIssued(string proofTokenString, SymmetricSecurityKey securityKey, DateTime expiry)
	{
		SPProofTokenCacheItem sPProofTokenCacheItem = SPProofTokenCacheItem.Create(proofTokenString, securityKey, expiry);
		s_Cache.Add(s_LocalIssuerCacheKey, sPProofTokenCacheItem, sPProofTokenCacheItem.Expiry);
	}

	private static void EnsureLocal()
	{
		if (s_Local != null)
		{
			return;
		}
		lock (SyncObject)
		{
			if (s_Local == null)
			{
				s_Local = new SPIdentityProofTokenCache();
			}
		}
	}
}
