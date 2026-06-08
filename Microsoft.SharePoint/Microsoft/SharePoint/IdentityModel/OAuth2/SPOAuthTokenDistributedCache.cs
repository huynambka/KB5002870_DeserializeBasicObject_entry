using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D58 RID: 7512
	internal class SPOAuthTokenDistributedCache : SPDistributedCache
	{
		// Token: 0x06012955 RID: 76117 RVA: 0x00721AC5 File Offset: 0x0071FCC5
		internal SPOAuthTokenDistributedCache()
			: base("SPOAuthTokenDistributedCache", TimeSpan.FromSeconds(3600.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedSPOAuthTokenCache), true)
		{
		}

		// Token: 0x17005A24 RID: 23076
		// (get) Token: 0x06012956 RID: 76118 RVA: 0x00721AE8 File Offset: 0x0071FCE8
		internal static SPOAuthTokenDistributedCache Cache
		{
			get
			{
				if (!SPOAuthTokenDistributedCacheInitializer.IsInitialized)
				{
					ULS.SendTraceTag(24446931U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPOAuthTokenDistributedCache is not initialized!");
					return null;
				}
				return SPOAuthTokenDistributedCacheInitializer.Cache;
			}
		}

		// Token: 0x06012957 RID: 76119 RVA: 0x00721B10 File Offset: 0x0071FD10
		private static bool TryPut(string cacheEntryKey, object value)
		{
			try
			{
				if (SPOAuthTokenDistributedCache.Cache == null)
				{
					ULS.SendTraceTag(24446932U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of TryPut; returning failure.");
					return false;
				}
				SPOAuthTokenDistributedCache.Cache.Put(cacheEntryKey, value);
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24446933U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache exception: {0}", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06012958 RID: 76120 RVA: 0x00721B8C File Offset: 0x0071FD8C
		private static bool TryRemove(string cacheEntryKey)
		{
			try
			{
				if (SPOAuthTokenDistributedCache.Cache == null)
				{
					ULS.SendTraceTag(24446934U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of TryPut; returning failure.");
					return false;
				}
				return SPOAuthTokenDistributedCache.Cache.Remove(cacheEntryKey);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24446935U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache exception: {0}", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06012959 RID: 76121 RVA: 0x00721C08 File Offset: 0x0071FE08
		private static RawDistributedSecurityToken GetCacheObject(string cacheEntryKey)
		{
			if (SPOAuthTokenDistributedCache.Cache == null)
			{
				ULS.SendTraceTag(24446936U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPOAuthTokenDistributedCache is null inside of GetCacheObject; returning null.");
				return null;
			}
			RawDistributedSecurityToken rawDistributedSecurityToken = null;
			try
			{
				rawDistributedSecurityToken = SPOAuthTokenDistributedCache.Cache.GetObject<RawDistributedSecurityToken>(cacheEntryKey);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24446937U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPOAuthTokenDistributedCache GetCacheObject exception: {0}", new object[] { ex.ToString() });
			}
			return rawDistributedSecurityToken;
		}

		// Token: 0x0601295A RID: 76122 RVA: 0x00721C80 File Offset: 0x0071FE80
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
			RawDistributedSecurityToken rawDistributedSecurityToken = new RawDistributedSecurityToken(rawActorToken.Value, DateTime.UtcNow, validTo);
			if (SPOAuthTokenDistributedCache.TryPut(cacheKey, rawDistributedSecurityToken))
			{
				ULS.SendTraceTag(24446938U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Successfully added item in Distributed Cache");
				return;
			}
			ULS.SendTraceTag(24446939U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Not able to add item in Distributed Cache");
		}

		// Token: 0x0601295B RID: 76123 RVA: 0x00721CF8 File Offset: 0x0071FEF8
		public static bool GetCacheObject(string cacheKey, out SPOAuth2SecurityTokenManager.RawSecurityToken rawActorToken)
		{
			rawActorToken = null;
			if (string.IsNullOrEmpty(cacheKey))
			{
				throw new ArgumentNullException("cacheKey");
			}
			RawDistributedSecurityToken cacheObject = SPOAuthTokenDistributedCache.GetCacheObject(cacheKey);
			if (cacheObject == null)
			{
				ULS.SendTraceTag(24446941U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Token not found in Distributed Cache");
				return false;
			}
			ULS.SendTraceTag(24446940U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found token in Distributed Cache. Expiration Time: {0}", new object[] { cacheObject.ValidTo.ToString() });
			if (cacheObject.ValidTo <= DateTime.UtcNow)
			{
				SPOAuthTokenDistributedCache.TryRemove(cacheKey);
				return false;
			}
			rawActorToken = new SPOAuth2SecurityTokenManager.RawSecurityToken(cacheObject.Value, cacheObject.ValidFrom, cacheObject.ValidTo);
			return true;
		}

		// Token: 0x17005A25 RID: 23077
		// (get) Token: 0x0601295C RID: 76124 RVA: 0x00721DA7 File Offset: 0x0071FFA7
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}

		// Token: 0x0400C3C0 RID: 50112
		private const uint CacheTTL = 3600U;
	}
}
