using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedObjectFactoryUtils
{
	internal delegate R SuppressUnauthorizedAccessCommand<R>();

	internal const string SuperReaderSiteContextKey = "SuperReaderSite";

	internal const string SuperUserSiteContextKey = "SuperUserSite";

	internal const string CheckedOutCachedListItemRequestCacheKey = "CachedObjectWrapper_checkedOutVersion";

	public static void DisposeOfContextSiteIfNecessary(SPSite site)
	{
		if (HttpContext.Current == null && site != null)
		{
			site.Close();
		}
	}

	public static void DisposeOfWebIfNecessary(SPWeb web)
	{
		if (!CacheManagerFactory.ObjectCachePerRequestEnabled() && web != null)
		{
			string key = web.ID.ToString() + web.Site.ID.ToString();
			if (HttpContext.Current == null || ((!CachedObjectFactory.SuperReaderSiteWebHashtableForRequest.ContainsKey(key) || CachedObjectFactory.SuperReaderSiteWebHashtableForRequest[key] != web) && (!CachedObjectFactory.SuperUserSiteWebHashtableForRequest.ContainsKey(key) || CachedObjectFactory.SuperUserSiteWebHashtableForRequest[key] != web)))
			{
				web.Close();
			}
		}
	}

	[PoundPercentUnsafe("Use GetNormalizedPathFromLegacyUrl or just use raw SPResourcePath (preferred) instead.", "76F40809-E0C8-4DB3-9930-63A0CF507B58")]
	internal static string NormalizeUrl(string url)
	{
		url = SPHttpUtility.UrlPathDecode(url, true);
		return RemoveQueryStringAndFragment(url);
	}

	private static string RemoveQueryStringAndFragment(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		int num = url.IndexOf('?');
		if (num >= 0)
		{
			url = url.Substring(0, num);
		}
		int num2 = url.IndexOf('#');
		if (num2 >= 0)
		{
			url = url.Substring(0, num2);
		}
		return url;
	}

	internal static SPResourcePath GetNormalizedPathFromLegacyUrl(string url)
	{
		return SPResourcePath.FromLegacyUrl(RemoveQueryStringAndFragment(url));
	}

	internal static void FlushCurrentItemCachedState()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		CacheManagerUtils.SPContext.ResetItem();
		string text = NormalizeUrl(SPContext.Current.ListItemServerRelativeUrl);
		if (current.Items.Contains("CachedObjectWrapper_checkedOutVersion" + text))
		{
			current.Items.Remove("CachedObjectWrapper_checkedOutVersion" + text);
		}
		if (current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.Path))
		{
			string text2 = NormalizeUrl(HttpContext.Current.Request.Path);
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			if (!string.IsNullOrEmpty(text2) && managerForContextSite != null && managerForContextSite.ObjectFactory != null)
			{
				managerForContextSite.ObjectFactory.FlushItem(text2);
			}
		}
		if (current.Items.Contains("currentVisibilityStates"))
		{
			current.Items.Remove("currentVisibilityStates");
		}
	}

	internal static T IgnoreUnauthorizedAccessException<T>(SuppressUnauthorizedAccessCommand<T> command) where T : class
	{
		return IgnoreUnauthorizedAccessException(command, null);
	}

	internal static T IgnoreUnauthorizedAccessException<T>(SuppressUnauthorizedAccessCommand<T> command, T defaultValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			return command();
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceWithCallStackTag(8221141u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "UnauthorizedAccessException while fetching data");
			return defaultValue;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
