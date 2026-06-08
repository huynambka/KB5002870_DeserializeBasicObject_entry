using System;
using System.Web;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class CatalogUrlCache
{
	private static ThreadSafeDictionary<string, UsageAnalyticsInfo> cachedUrls = new ThreadSafeDictionary<string, UsageAnalyticsInfo>();

	internal static bool Add(string key, UsageAnalyticsInfo info)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		string key2 = key.ToUpperInvariant();
		cachedUrls[key2] = info;
		return true;
	}

	internal static UsageAnalyticsInfo TryGetCachedAnalyticsInfo(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			string key2 = key.ToUpperInvariant();
			if (cachedUrls.TryGetValue(key2, out var value))
			{
				return value;
			}
		}
		return null;
	}

	internal static string GetFriendlyUrlCacheKeyFromContext()
	{
		string result = string.Empty;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			Uri uri = new Uri(CommonUtilities.CurrentUri, HttpContext.Current.Request.RawUrl);
			result = HttpUtility.UrlDecode(uri.AbsoluteUri).Trim();
		}
		return result;
	}
}
