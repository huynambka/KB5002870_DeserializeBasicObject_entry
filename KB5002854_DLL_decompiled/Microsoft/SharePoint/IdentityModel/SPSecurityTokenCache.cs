using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSecurityTokenCache
{
	internal static readonly Guid UseLookupOptionsKillSwitch = new Guid("86AA87E2-BA1B-4B96-B58B-7F6C8EA6439E");

	private string m_Name;

	private long m_MinimumTokenExpirationWindowTicks;

	private SPSecurityTokenCacheOptions m_Options;

	private SPWeakReferenceDictionary<string, SPTokenCacheEntry> m_WeakCache;

	private KeyValuePair<string, SPTokenCacheEntry>[] m_StrongCache;

	private int m_StrongCacheIndex;

	private readonly object m_WriteLock = new object();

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
		m_Name = name;
		m_StrongCache = new KeyValuePair<string, SPTokenCacheEntry>[strongReferenceCapacity];
		m_WeakCache = new SPWeakReferenceDictionary<string, SPTokenCacheEntry>(weakReferenceCapacity);
		m_MinimumTokenExpirationWindowTicks = minimumTokenExpirationWindow.Ticks;
		m_Options = options;
	}

	public bool TryGetValue(string key, out SPTokenCacheEntry entry)
	{
		if (!SPKillSwitch.IsActivated(UseLookupOptionsKillSwitch, "9/18/2017", "Token cache lookup options kill switch."))
		{
			entry = null;
			return TryGetValue(key, SPSecurityTokenCacheLookupOptions.None, out entry);
		}
		if (key == null)
		{
			entry = null;
			return false;
		}
		bool flag = m_WeakCache.TryGetValue(key, out entry);
		if (flag && (entry == null || entry.Token == null || entry.Token.ValidTo.Ticks - DateTime.UtcNow.Ticks < m_MinimumTokenExpirationWindowTicks))
		{
			flag = false;
			entry = null;
			ULS.SendTraceTag(2429390u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "security token '{0}' is found in the local cache, but it is expired. Returing Null..", key);
		}
		return flag;
	}

	internal bool TryGetValue(string key, SPSecurityTokenCacheLookupOptions lookupOptions, out SPTokenCacheEntry entry)
	{
		bool flag = false;
		entry = null;
		if (key == null)
		{
			ULS.SendTraceTag(24962439u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The token lookup key is null.");
			flag = false;
			entry = null;
		}
		else if (!m_WeakCache.TryGetValue(key, out entry))
		{
			ULS.SendTraceTag(24962440u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No matching token cache entry found. Key: '{0}'.", key);
			flag = false;
			entry = null;
		}
		else if (entry == null)
		{
			ULS.SendTraceTag(24962441u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it is null. Key: '{0}'.", key);
			flag = false;
			entry = null;
		}
		else if (entry.Token == null)
		{
			ULS.SendTraceTag(24962442u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it's token is null. Key: '{0}'.", key);
			flag = false;
			entry = null;
		}
		else if (entry.Token.ValidTo.Ticks - DateTime.UtcNow.Ticks < m_MinimumTokenExpirationWindowTicks)
		{
			if ((lookupOptions & SPSecurityTokenCacheLookupOptions.DoNotLogExpiredItemAsMonitorable) != SPSecurityTokenCacheLookupOptions.None)
			{
				ULS.SendTraceTag(24962443u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found matching token cache entry but it's token is expired. Key: '{0}', Options: '{1}'.", key, lookupOptions);
			}
			else
			{
				ULS.SendTraceTag(24962444u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "Found matching token cache entry but it's token is expired. Key: '{0}'.", key);
			}
			flag = false;
			entry = null;
		}
		else
		{
			ULS.SendTraceTag(24962445u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found matching token cache entry and it is valid. Key: '{0}'.", key);
			flag = true;
		}
		return flag;
	}

	public bool TryGetValue(string key, out SecurityToken token)
	{
		token = null;
		SPTokenCacheEntry entry = null;
		if (TryGetValue(key, out entry))
		{
			token = entry.Token;
			return true;
		}
		return false;
	}

	internal bool TryGetValue(string key, SPSecurityTokenCacheLookupOptions lookupOptions, out SecurityToken token)
	{
		bool flag = false;
		SPTokenCacheEntry entry = null;
		token = null;
		if (!TryGetValue(key, lookupOptions, out entry))
		{
			return false;
		}
		token = entry.Token;
		return true;
	}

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
			ULS.SendTraceTag(1731226993u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Inserting security token '{0}' into cache '{1}'", key, m_Name);
		}
		if (SPSecurityTokenCacheOptions.EnableHttpContextCache == (m_Options & SPSecurityTokenCacheOptions.EnableHttpContextCache) && m_WeakCache.Capacity > 0)
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				current.Items[entry] = key;
			}
		}
		lock (m_WriteLock)
		{
			if (m_StrongCache.Length > 0)
			{
				ref KeyValuePair<string, SPTokenCacheEntry> reference = ref m_StrongCache[m_StrongCacheIndex++];
				reference = new KeyValuePair<string, SPTokenCacheEntry>(key, entry);
				if (m_StrongCacheIndex >= m_StrongCache.Length)
				{
					m_StrongCacheIndex = 0;
				}
			}
			if (m_WeakCache.Capacity <= 0)
			{
				return;
			}
			if (m_WeakCache.Count < m_WeakCache.Capacity)
			{
				m_WeakCache.Add(key, entry);
				return;
			}
			ULS.SendTraceTag(1731226994u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Trimming security token cache '{0}'", m_Name);
			using (new SPMonitoredScope("TrimSecurityTokenCache:" + m_Name))
			{
				SPWeakReferenceDictionary<string, SPTokenCacheEntry> sPWeakReferenceDictionary = new SPWeakReferenceDictionary<string, SPTokenCacheEntry>(m_WeakCache.Capacity);
				int num = m_StrongCacheIndex;
				int num2 = 0;
				while (num2 < m_StrongCache.Length)
				{
					if (num >= m_StrongCache.Length)
					{
						num = 0;
					}
					KeyValuePair<string, SPTokenCacheEntry> keyValuePair = m_StrongCache[num];
					if (keyValuePair.Key != null)
					{
						sPWeakReferenceDictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
					num2++;
					num++;
				}
				if (m_StrongCache.Length == 0)
				{
					m_WeakCache.Add(key, entry);
				}
				m_WeakCache = sPWeakReferenceDictionary;
			}
		}
	}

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
		SPTokenCacheEntry entry = new SPTokenCacheEntry(token, null);
		Add(key, entry);
	}
}
