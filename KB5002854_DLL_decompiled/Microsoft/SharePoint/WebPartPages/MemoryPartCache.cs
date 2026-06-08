using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Caching;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class MemoryPartCache : PartCache
{
	private const string dependKeyPrefix = "Depend_String";

	private const string dependKeyPerUserPrefix = "Depend_String_Per_User";

	private string partKeyAll;

	private string dependStringKey;

	private string dependStringPerUserKey;

	private Cache cache;

	private string userId = string.Empty;

	private WebPartType _webPartType;

	internal MemoryPartCache(WebPart wp)
		: base(wp)
	{
		if (_page != null)
		{
			cache = _page.Cache;
		}
		else
		{
			cache = HttpContext.Current.Cache;
		}
		_webPartType = SPWebPartManager.GetSPWebPartType(wp);
		BuildDependsKeys(wp.Web.Site.ID, wp, out partKeyAll, out dependStringKey, out dependStringPerUserKey);
		EnsureDependsKeyValid(allUsers: true);
		EnsureDependsKeyValid(allUsers: false);
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	internal string GetTotalPartKey(bool allUsers, bool outputCache, string userkey)
	{
		string text = partKeyAll;
		if (!allUsers)
		{
			SPWeb web = _webpart.Web;
			if (web == null)
			{
				throw new InvalidOperationException();
			}
			if (userId == string.Empty)
			{
				if (web.CurrentUser != null)
				{
					byte[] binaryId = web.CurrentUser.GetBinaryId();
					StringBuilder stringBuilder = new StringBuilder("0x");
					for (int i = 0; i < binaryId.Length; i++)
					{
						stringBuilder.AppendFormat("{0:X2}", binaryId[i]);
					}
					userId = stringBuilder.ToString();
				}
				else
				{
					userId = null;
				}
			}
			if (userId == null)
			{
				return null;
			}
			text += userId;
		}
		return text + "?" + userkey;
	}

	internal override void Add(string key, object data, TimeSpan timeout, bool allUsers)
	{
		if (_webPartType == WebPartType.Shared && !allUsers)
		{
			return;
		}
		if (data == null)
		{
			Invalidate(key, allUsers);
			return;
		}
		ULS.SendTraceTag(943285348u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AddWithFile:{0}={1}", key, data.ToString());
		string totalPartKey = GetTotalPartKey(allUsers, outputCache: false, key);
		if (totalPartKey == null)
		{
			return;
		}
		string text = (allUsers ? dependStringKey : dependStringPerUserKey);
		string text2 = cache.Get(text) as string;
		if (text2 == null)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				text2 = cache.Get(text) as string;
				if (text2 == null)
				{
					cache.Add(text, GetDependencyKeyHash(), null, DateTime.MaxValue, TimeSpan.Zero, CacheItemPriority.Normal, null);
				}
			}
		}
		CacheDependency dependencies = new CacheDependency(null, new string[1] { text });
		DateTime absoluteExpiration;
		if (timeout >= TimeSpan.MaxValue)
		{
			absoluteExpiration = DateTime.MaxValue;
		}
		else
		{
			try
			{
				absoluteExpiration = DateTime.Now + timeout;
			}
			catch (OverflowException)
			{
				absoluteExpiration = DateTime.MaxValue;
			}
			catch (ArgumentOutOfRangeException)
			{
				absoluteExpiration = DateTime.MaxValue;
			}
		}
		cache.Insert(totalPartKey, data, dependencies, absoluteExpiration, TimeSpan.Zero, CacheItemPriority.Normal, null);
	}

	internal override object Get(string key, bool allUsers)
	{
		if (_webPartType == WebPartType.Shared && !allUsers)
		{
			return null;
		}
		string totalPartKey = GetTotalPartKey(allUsers, outputCache: false, key);
		if (totalPartKey == null)
		{
			return null;
		}
		return cache.Get(totalPartKey);
	}

	internal override void InvalidateAll(bool allUsers)
	{
		ULS.SendTraceTag(943285351u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "InvalidateAll");
		cache.Remove(allUsers ? dependStringKey : dependStringPerUserKey);
	}

	internal override void Invalidate(string key, bool allUsers)
	{
		ULS.SendTraceTag(943285352u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Invalidate:{0}", key);
		string totalPartKey = GetTotalPartKey(allUsers, outputCache: false, key);
		if (totalPartKey != null)
		{
			cache.Remove(totalPartKey);
		}
	}

	internal override void ClearCachedData(bool allUsers)
	{
		InvalidateAll(allUsers);
	}

	internal static void ClearCachedData(HttpContext context, Guid siteID, WebPart wp)
	{
		CacheType configCacheType = PartCache.GetConfigCacheType();
		if (CacheType.CacheObject == configCacheType && context != null)
		{
			Cache cache = context.Cache;
			if (cache != null)
			{
				BuildDependsKeys(siteID, wp, out var _, out var key, out var key2);
				cache.Remove(key);
				cache.Remove(key2);
			}
		}
	}

	private static void BuildDependsKeys(Guid siteID, WebPart wp, out string partKeyAll, out string dependStringKey, out string dependStringPerUserKey)
	{
		if (wp.StorageKey != Guid.Empty)
		{
			partKeyAll = string.Concat(siteID, wp.StorageKey.ToString(), '|', wp._cacheFileHash);
		}
		else
		{
			partKeyAll = string.Concat(siteID, wp._docId.ToString(), wp.UniqueID, '|', wp._cacheFileHash);
		}
		dependStringKey = "Depend_String" + partKeyAll;
		dependStringPerUserKey = "Depend_String_Per_User" + partKeyAll;
	}

	private void EnsureDependsKeyValid(bool allUsers)
	{
		string key = (allUsers ? dependStringKey : dependStringPerUserKey);
		if (cache.Get(key) is string text && text != GetDependencyKeyHash())
		{
			InvalidateAll(allUsers);
		}
	}

	private string GetDependencyKeyHash()
	{
		return _webpart.Version.ToString(CultureInfo.InvariantCulture);
	}
}
