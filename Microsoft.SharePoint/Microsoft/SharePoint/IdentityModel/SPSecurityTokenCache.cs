using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B6A RID: 7018
	internal sealed class SPSecurityTokenCache
	{
		// Token: 0x06011729 RID: 71465 RVA: 0x006C8AE8 File Offset: 0x006C6CE8
		public SPSecurityTokenCache(string name, int strongReferenceCapacity, int weakReferenceCapacity, TimeSpan minimumTokenExpirationWindow, SPSecurityTokenCacheOptions options)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (strongReferenceCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("strongReferenceCapacity");
			}
			if (weakReferenceCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("weakReferenceCapacity");
			}
			this.m_Name = name;
			this.m_StrongCache = new KeyValuePair<string, SPTokenCacheEntry>[strongReferenceCapacity];
			this.m_WeakCache = new SPWeakReferenceDictionary<string, SPTokenCacheEntry>(weakReferenceCapacity);
			this.m_MinimumTokenExpirationWindowTicks = minimumTokenExpirationWindow.Ticks;
			this.m_Options = options;
		}

		// Token: 0x0601172A RID: 71466 RVA: 0x006C8B68 File Offset: 0x006C6D68
		public bool TryGetValue(string key, out SPTokenCacheEntry entry)
		{
			if (!SPKillSwitch.IsActivated(SPSecurityTokenCache.UseLookupOptionsKillSwitch, "9/18/2017", "Token cache lookup options kill switch."))
			{
				entry = null;
				return this.TryGetValue(key, SPSecurityTokenCacheLookupOptions.None, out entry);
			}
			if (key == null)
			{
				entry = null;
				return false;
			}
			bool flag = this.m_WeakCache.TryGetValue(key, out entry);
			if (flag && (entry == null || entry.Token == null || entry.Token.ValidTo.Ticks - DateTime.UtcNow.Ticks < this.m_MinimumTokenExpirationWindowTicks))
			{
				flag = false;
				entry = null;
				ULS.SendTraceTag(2429390U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "security token '{0}' is found in the local cache, but it is expired. Returing Null..", new object[] { key });
			}
			return flag;
		}

		// Token: 0x0601172B RID: 71467 RVA: 0x006C8C10 File Offset: 0x006C6E10
		internal bool TryGetValue(string key, SPSecurityTokenCacheLookupOptions lookupOptions, out SPTokenCacheEntry entry)
		{
			entry = null;
			bool flag;
			if (key == null)
			{
				ULS.SendTraceTag(24962439U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The token lookup key is null.");
				flag = false;
				entry = null;
			}
			else if (!this.m_WeakCache.TryGetValue(key, out entry))
			{
				ULS.SendTraceTag(24962440U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No matching token cache entry found. Key: '{0}'.", new object[] { key });
				flag = false;
				entry = null;
			}
			else if (entry == null)
			{
				ULS.SendTraceTag(24962441U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it is null. Key: '{0}'.", new object[] { key });
				flag = false;
				entry = null;
			}
			else if (entry.Token == null)
			{
				ULS.SendTraceTag(24962442U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it's token is null. Key: '{0}'.", new object[] { key });
				flag = false;
				entry = null;
			}
			else if (entry.Token.ValidTo.Ticks - DateTime.UtcNow.Ticks < this.m_MinimumTokenExpirationWindowTicks)
			{
				if ((lookupOptions & SPSecurityTokenCacheLookupOptions.DoNotLogExpiredItemAsMonitorable) != SPSecurityTokenCacheLookupOptions.None)
				{
					ULS.SendTraceTag(24962443U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found matching token cache entry but it's token is expired. Key: '{0}', Options: '{1}'.", new object[] { key, lookupOptions });
				}
				else
				{
					ULS.SendTraceTag(24962444U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it's token is expired. Key: '{0}'.", new object[] { key });
				}
				flag = false;
				entry = null;
			}
			else
			{
				ULS.SendTraceTag(24962445U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found matching token cache entry and it is valid. Key: '{0}'.", new object[] { key });
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601172C RID: 71468 RVA: 0x006C8D9C File Offset: 0x006C6F9C
		public bool TryGetValue(string key, out SecurityToken token)
		{
			token = null;
			SPTokenCacheEntry sptokenCacheEntry = null;
			if (this.TryGetValue(key, out sptokenCacheEntry))
			{
				token = sptokenCacheEntry.Token;
				return true;
			}
			return false;
		}

		// Token: 0x0601172D RID: 71469 RVA: 0x006C8DC4 File Offset: 0x006C6FC4
		internal bool TryGetValue(string key, SPSecurityTokenCacheLookupOptions lookupOptions, out SecurityToken token)
		{
			SPTokenCacheEntry sptokenCacheEntry = null;
			token = null;
			bool flag;
			if (!this.TryGetValue(key, lookupOptions, out sptokenCacheEntry))
			{
				flag = false;
			}
			else
			{
				token = sptokenCacheEntry.Token;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601172E RID: 71470 RVA: 0x006C8DF4 File Offset: 0x006C6FF4
		public void Add(string key, SPTokenCacheEntry entry)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1731226993U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Inserting security token '{0}' into cache '{1}'", new object[] { key, this.m_Name });
			}
			if (SPSecurityTokenCacheOptions.EnableHttpContextCache == (this.m_Options & SPSecurityTokenCacheOptions.EnableHttpContextCache) && this.m_WeakCache.Capacity > 0)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					httpContext.Items[entry] = key;
				}
			}
			lock (this.m_WriteLock)
			{
				if (this.m_StrongCache.Length > 0)
				{
					this.m_StrongCache[this.m_StrongCacheIndex++] = new KeyValuePair<string, SPTokenCacheEntry>(key, entry);
					if (this.m_StrongCacheIndex >= this.m_StrongCache.Length)
					{
						this.m_StrongCacheIndex = 0;
					}
				}
				if (this.m_WeakCache.Capacity > 0)
				{
					if (this.m_WeakCache.Count < this.m_WeakCache.Capacity)
					{
						this.m_WeakCache.Add(key, entry);
					}
					else
					{
						ULS.SendTraceTag(1731226994U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Trimming security token cache '{0}'", new object[] { this.m_Name });
						using (new SPMonitoredScope("TrimSecurityTokenCache:" + this.m_Name))
						{
							SPWeakReferenceDictionary<string, SPTokenCacheEntry> spweakReferenceDictionary = new SPWeakReferenceDictionary<string, SPTokenCacheEntry>(this.m_WeakCache.Capacity);
							int num = this.m_StrongCacheIndex;
							int i = 0;
							while (i < this.m_StrongCache.Length)
							{
								if (num >= this.m_StrongCache.Length)
								{
									num = 0;
								}
								KeyValuePair<string, SPTokenCacheEntry> keyValuePair = this.m_StrongCache[num];
								if (keyValuePair.Key != null)
								{
									spweakReferenceDictionary.Add(keyValuePair.Key, keyValuePair.Value);
								}
								i++;
								num++;
							}
							if (this.m_StrongCache.Length == 0)
							{
								this.m_WeakCache.Add(key, entry);
							}
							this.m_WeakCache = spweakReferenceDictionary;
						}
					}
				}
			}
		}

		// Token: 0x0601172F RID: 71471 RVA: 0x006C9048 File Offset: 0x006C7248
		public void Add(string key, SecurityToken token)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			SPTokenCacheEntry sptokenCacheEntry = new SPTokenCacheEntry(token, null);
			this.Add(key, sptokenCacheEntry);
		}

		// Token: 0x0400B7A6 RID: 47014
		internal static readonly Guid UseLookupOptionsKillSwitch = new Guid("86AA87E2-BA1B-4B96-B58B-7F6C8EA6439E");

		// Token: 0x0400B7A7 RID: 47015
		private string m_Name;

		// Token: 0x0400B7A8 RID: 47016
		private long m_MinimumTokenExpirationWindowTicks;

		// Token: 0x0400B7A9 RID: 47017
		private SPSecurityTokenCacheOptions m_Options;

		// Token: 0x0400B7AA RID: 47018
		private SPWeakReferenceDictionary<string, SPTokenCacheEntry> m_WeakCache;

		// Token: 0x0400B7AB RID: 47019
		private KeyValuePair<string, SPTokenCacheEntry>[] m_StrongCache;

		// Token: 0x0400B7AC RID: 47020
		private int m_StrongCacheIndex;

		// Token: 0x0400B7AD RID: 47021
		private readonly object m_WriteLock = new object();
	}
}
